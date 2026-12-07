using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using InstituteManagement.Domain.Entities;
using InstituteManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InstituteManagement.Infrastructure.Services;

public class FinanceService : IFinanceService
{
    private readonly IDbContextFactory<InstituteDbContext> _dbFactory;
    private readonly IAdminGovernanceService _adminService;

    public FinanceService(IDbContextFactory<InstituteDbContext> dbFactory, IAdminGovernanceService adminService)
    {
        _dbFactory = dbFactory;
        _adminService = adminService;
    }

    public async Task<FinancialSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var yearStart = new DateOnly(today.Year, 1, 1);

        var totalBilled = await db.StudentFees.AsNoTracking()
            .Where(f => f.FeeStatus != "Cancelled")
            .SumAsync(f => (decimal?)f.TotalAmount, ct) ?? 0m;

        var totalCollected = await db.StudentPayments.AsNoTracking()
            .Where(p => p.PaymentStatus == "Paid")
            .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m;

        var totalRefunded = await db.StudentPayments.AsNoTracking()
            .Where(p => p.PaymentStatus == "Refunded")
            .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m;

        var feePending = await db.StudentFees.AsNoTracking()
            .Where(f => f.FeeStatus == "Pending" || f.FeeStatus == "Partial")
            .SumAsync(f => (decimal?)(f.TotalAmount - f.PaidAmount), ct) ?? 0m;

        var directPending = await db.StudentPayments.AsNoTracking()
            .Where(p => p.PaymentStatus == "Pending")
            .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m;

        var totalPending = feePending + directPending;
        var denominator = totalCollected + totalPending;

        return new FinancialSummaryDto
        {
            TotalBilled = totalBilled,
            TotalCollected = totalCollected,
            TotalPending = totalPending,
            TotalRefunded = totalRefunded,
            CollectionPercentage = denominator <= 0 ? 0 : Math.Round((double)(totalCollected / denominator * 100m), 1),
            TodayCollected = await db.StudentPayments.AsNoTracking()
                .Where(p => p.PaymentStatus == "Paid" && p.PaymentDate == today)
                .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m,
            MonthCollected = await db.StudentPayments.AsNoTracking()
                .Where(p => p.PaymentStatus == "Paid" && p.PaymentDate >= monthStart)
                .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m,
            YearCollected = await db.StudentPayments.AsNoTracking()
                .Where(p => p.PaymentStatus == "Paid" && p.PaymentDate >= yearStart)
                .SumAsync(p => (decimal?)p.Amount, ct) ?? 0m
        };
    }

    public async Task<List<StudentFeeDto>> GetFeesAsync(string? studentSearch = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.StudentFees.AsNoTracking()
            .Include(f => f.Student)
            .Include(f => f.AcademicTerm)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(studentSearch))
            q = q.Where(f => f.Student!.StudentCode.Contains(studentSearch) || f.Student.Name.Contains(studentSearch));

        return await q.OrderByDescending(f => f.FeeId)
            .Select(f => new StudentFeeDto
            {
                FeeId = f.FeeId,
                StudentId = f.StudentId,
                StudentCode = f.Student != null ? f.Student.StudentCode : "",
                StudentName = f.Student != null ? f.Student.Name : "",
                TermId = f.TermId,
                TermLabel = f.AcademicTerm != null ? $"{f.AcademicTerm.AcademicYearLabel} - {f.AcademicTerm.SemesterName}" : null,
                FeeTitle = f.FeeTitle,
                TotalAmount = f.TotalAmount,
                PaidAmount = f.PaidAmount,
                DueDate = f.DueDate,
                FeeStatus = f.FeeStatus
            })
            .ToListAsync(ct);
    }

    public async Task<int> CreateFeeAsync(StudentFeeDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = new StudentFee
        {
            StudentId = dto.StudentId,
            TermId = dto.TermId,
            FeeTitle = dto.FeeTitle.Trim(),
            TotalAmount = dto.TotalAmount,
            PaidAmount = 0,
            DueDate = dto.DueDate,
            FeeStatus = "Pending"
        };
        db.StudentFees.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity.FeeId;
    }

    public async Task CreateInstallmentsAsync(int studentId, int? termId, string titlePrefix, decimal totalAmount, int installmentsCount, DateOnly firstDueDate, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var count = Math.Clamp(installmentsCount, 1, 24);
        var perAmount = Math.Round(totalAmount / count, 2);

        for (int i = 0; i < count; i++)
        {
            var amount = (i == count - 1) ? totalAmount - (perAmount * (count - 1)) : perAmount;
            db.StudentFees.Add(new StudentFee
            {
                StudentId = studentId,
                TermId = termId,
                FeeTitle = $"{titlePrefix.Trim()} - قسط {i + 1}/{count}",
                TotalAmount = amount,
                PaidAmount = 0,
                DueDate = firstDueDate.AddMonths(i),
                FeeStatus = "Pending"
            });
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteFeeAsync(int feeId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.StudentPayments.AnyAsync(p => p.FeeId == feeId, ct))
            throw new InvalidOperationException("لا يمكن حذف رسم مالي مرتبط بمدفوعات مسجلة.");

        var fee = await db.StudentFees.FindAsync(new object[] { feeId }, ct);
        if (fee is null) return;
        db.StudentFees.Remove(fee);
        await db.SaveChangesAsync(ct);
    }

    public async Task<PagedResult<StudentPaymentDto>> GetPaymentsAsync(PagedQuery query, string? statusFilter = null, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.StudentPayments.AsNoTracking()
            .Include(p => p.Student)!.ThenInclude(s => s!.Department)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            q = q.Where(p =>
                p.Student!.StudentCode.Contains(term) ||
                p.Student.Name.Contains(term) ||
                (p.ReceiptNumber != null && p.ReceiptNumber.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(statusFilter))
            q = q.Where(p => p.PaymentStatus == statusFilter);
        if (fromDate.HasValue)
            q = q.Where(p => p.PaymentDate >= fromDate.Value);
        if (toDate.HasValue)
            q = q.Where(p => p.PaymentDate <= toDate.Value);

        var total = await q.CountAsync(ct);
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 200);

        var items = await q.OrderByDescending(p => p.PaymentDate).ThenByDescending(p => p.PaymentId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new StudentPaymentDto
            {
                PaymentId = p.PaymentId,
                StudentId = p.StudentId,
                StudentCode = p.Student != null ? p.Student.StudentCode : "",
                StudentName = p.Student != null ? p.Student.Name : "",
                DeptName = p.Student != null && p.Student.Department != null ? p.Student.Department.DeptName : "",
                FeeId = p.FeeId,
                PaymentDate = p.PaymentDate,
                Amount = p.Amount,
                PaymentType = p.PaymentType,
                PaymentMethod = p.PaymentMethod,
                PaymentStatus = p.PaymentStatus,
                ReceiptNumber = p.ReceiptNumber,
                Notes = p.Notes
            })
            .ToListAsync(ct);

        return new PagedResult<StudentPaymentDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<int> RecordPaymentAsync(StudentPaymentDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        if (dto.Amount <= 0) throw new ArgumentException("المبلغ يجب أن يكون أكبر من صفر.");

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var financialId = await db.FinancialAffairs.OrderBy(f => f.FinancialId).Select(f => (int?)f.FinancialId).FirstOrDefaultAsync(ct);
        var receipt = string.IsNullOrWhiteSpace(dto.ReceiptNumber)
            ? $"HTI-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}"
            : dto.ReceiptNumber.Trim();

        var payment = new StudentPayment
        {
            StudentId = dto.StudentId,
            FinancialId = financialId,
            FeeId = dto.FeeId,
            PaymentDate = dto.PaymentDate,
            Amount = dto.Amount,
            PaymentType = dto.PaymentType,
            PaymentMethod = dto.PaymentMethod,
            PaymentStatus = dto.PaymentStatus,
            ReceiptNumber = receipt,
            Notes = dto.Notes,
            RecordedByUserId = actorUserId
        };

        db.StudentPayments.Add(payment);

        if (dto.FeeId.HasValue && dto.PaymentStatus == "Paid")
        {
            var fee = await db.StudentFees.FirstOrDefaultAsync(f => f.FeeId == dto.FeeId.Value && f.StudentId == dto.StudentId, ct);
            if (fee is not null)
            {
                fee.PaidAmount += dto.Amount;
                fee.FeeStatus = fee.PaidAmount >= fee.TotalAmount ? "Paid" : "Partial";
            }
        }

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        await _adminService.LogAuditAsync(actorUserId, actorName, "Payment", "StudentPayment", payment.PaymentId.ToString(),
            $"Recorded {payment.PaymentStatus} payment {payment.Amount:N2} EGP (Receipt: {receipt})", ct);

        return payment.PaymentId;
    }

    public async Task RefundPaymentAsync(int paymentId, string? reason, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var payment = await db.StudentPayments.FindAsync(new object[] { paymentId }, ct);
        if (payment is null || payment.PaymentStatus == "Refunded") return;

        var wasPaid = payment.PaymentStatus == "Paid";
        payment.PaymentStatus = "Refunded";
        if (!string.IsNullOrWhiteSpace(reason))
            payment.Notes = string.IsNullOrWhiteSpace(payment.Notes) ? $"Refund: {reason}" : $"{payment.Notes} | Refund: {reason}";

        if (wasPaid && payment.FeeId.HasValue)
        {
            var fee = await db.StudentFees.FindAsync(new object[] { payment.FeeId.Value }, ct);
            if (fee is not null)
            {
                fee.PaidAmount = Math.Max(0, fee.PaidAmount - payment.Amount);
                fee.FeeStatus = fee.PaidAmount == 0 ? "Pending" : fee.PaidAmount >= fee.TotalAmount ? "Paid" : "Partial";
            }
        }

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);

        await _adminService.LogAuditAsync(actorUserId, actorName, "Refund", "StudentPayment", paymentId.ToString(),
            $"Refunded payment {payment.ReceiptNumber}: {reason}", ct);
    }

    public async Task<StudentPaymentDto?> GetPaymentByIdAsync(int paymentId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var p = await db.StudentPayments.AsNoTracking()
            .Include(x => x.Student)!.ThenInclude(s => s!.Department)
            .FirstOrDefaultAsync(x => x.PaymentId == paymentId, ct);
        if (p is null) return null;

        return new StudentPaymentDto
        {
            PaymentId = p.PaymentId,
            StudentId = p.StudentId,
            StudentCode = p.Student?.StudentCode ?? "",
            StudentName = p.Student?.Name ?? "",
            DeptName = p.Student?.Department?.DeptName ?? "",
            FeeId = p.FeeId,
            PaymentDate = p.PaymentDate,
            Amount = p.Amount,
            PaymentType = p.PaymentType,
            PaymentMethod = p.PaymentMethod,
            PaymentStatus = p.PaymentStatus,
            ReceiptNumber = p.ReceiptNumber,
            Notes = p.Notes
        };
    }
}

public class ExamControlService : IExamControlService
{
    private readonly IDbContextFactory<InstituteDbContext> _dbFactory;
    private readonly IAdminGovernanceService _adminService;

    public ExamControlService(IDbContextFactory<InstituteDbContext> dbFactory, IAdminGovernanceService adminService)
    {
        _dbFactory = dbFactory;
        _adminService = adminService;
    }

    public async Task<List<ExamCommitteeDto>> GetCommitteesAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.ExamCommittees.AsNoTracking()
            .Include(c => c.AcademicTerm)
            .Include(c => c.HeadStaff)
            .OrderByDescending(c => c.CommitteeId)
            .Select(c => new ExamCommitteeDto
            {
                CommitteeId = c.CommitteeId,
                TermId = c.TermId,
                TermLabel = c.AcademicTerm != null ? $"{c.AcademicTerm.AcademicYearLabel} - {c.AcademicTerm.SemesterName}" : "",
                CommitteeName = c.CommitteeName,
                HeadStaffId = c.HeadStaffId,
                HeadStaffName = c.HeadStaff != null ? c.HeadStaff.Name : null,
                Location = c.Location,
                Notes = c.Notes
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveCommitteeAsync(ExamCommitteeDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.CommitteeId == 0)
        {
            var entity = new ExamCommittee
            {
                TermId = dto.TermId,
                CommitteeName = dto.CommitteeName.Trim(),
                HeadStaffId = dto.HeadStaffId,
                Location = dto.Location,
                Notes = dto.Notes
            };
            db.ExamCommittees.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.CommitteeId;
        }
        else
        {
            var entity = await db.ExamCommittees.FindAsync(new object[] { dto.CommitteeId }, ct) ?? throw new InvalidOperationException();
            entity.TermId = dto.TermId;
            entity.CommitteeName = dto.CommitteeName.Trim();
            entity.HeadStaffId = dto.HeadStaffId;
            entity.Location = dto.Location;
            entity.Notes = dto.Notes;
            await db.SaveChangesAsync(ct);
            return entity.CommitteeId;
        }
    }

    public async Task DeleteCommitteeAsync(int committeeId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.ExamResults.AnyAsync(e => e.CommitteeId == committeeId, ct))
            throw new InvalidOperationException("لا يمكن حذف لجنة مرتبطة بامتحانات مسجلة.");

        var entity = await db.ExamCommittees.FindAsync(new object[] { committeeId }, ct);
        if (entity is null) return;
        db.ExamCommittees.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<ExamDto>> GetExamsAsync(int? sectionId = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.ExamResults.AsNoTracking()
            .Include(e => e.CourseSection)!.ThenInclude(cs => cs!.Course)
            .Include(e => e.Committee)
            .AsQueryable();

        if (sectionId.HasValue) q = q.Where(e => e.SectionId == sectionId.Value);

        return await q.OrderByDescending(e => e.ExamDate)
            .Select(e => new ExamDto
            {
                ExamId = e.ExamId,
                SectionId = e.SectionId,
                CourseCode = e.CourseSection != null && e.CourseSection.Course != null ? e.CourseSection.Course.CourseCode : "",
                CourseName = e.CourseSection != null && e.CourseSection.Course != null ? e.CourseSection.Course.CourseName : "",
                SectionNumber = e.CourseSection != null ? e.CourseSection.SectionNumber : "",
                CommitteeId = e.CommitteeId,
                CommitteeName = e.Committee != null ? e.Committee.CommitteeName : null,
                ExamDate = e.ExamDate,
                MaxMark = e.MaxMark,
                ExamType = e.ExamType,
                IsPublished = e.IsPublished,
                PublishedAt = e.PublishedAt,
                ResultsCount = e.StudentResults.Count
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveExamAsync(ExamDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.ExamId == 0)
        {
            var entity = new ExamResult
            {
                SectionId = dto.SectionId,
                CommitteeId = dto.CommitteeId,
                ExamDate = dto.ExamDate,
                MaxMark = dto.MaxMark,
                ExamType = dto.ExamType,
                IsPublished = false
            };
            db.ExamResults.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.ExamId;
        }
        else
        {
            var entity = await db.ExamResults.FindAsync(new object[] { dto.ExamId }, ct) ?? throw new InvalidOperationException();
            entity.SectionId = dto.SectionId;
            entity.CommitteeId = dto.CommitteeId;
            entity.ExamDate = dto.ExamDate;
            entity.MaxMark = dto.MaxMark;
            entity.ExamType = dto.ExamType;
            await db.SaveChangesAsync(ct);
            return entity.ExamId;
        }
    }

    public async Task DeleteExamAsync(int examId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.StudentResults.AnyAsync(r => r.ExamId == examId, ct) ||
            await db.ExamSchedules.AnyAsync(s => s.ExamId == examId, ct))
            throw new InvalidOperationException("لا يمكن حذف الامتحان لوجود درجات أو جدول مواعيد مرتبط به.");

        var entity = await db.ExamResults.FindAsync(new object[] { examId }, ct);
        if (entity is null) return;
        db.ExamResults.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<ExamScheduleDto>> GetSchedulesAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.ExamSchedules.AsNoTracking()
            .Include(s => s.Exam)!.ThenInclude(e => e!.CourseSection)!.ThenInclude(cs => cs!.Course)
            .Include(s => s.Room)
            .OrderBy(s => s.ExamDate).ThenBy(s => s.StartTime)
            .Select(s => new ExamScheduleDto
            {
                ScheduleId = s.ScheduleId,
                ExamId = s.ExamId,
                ExamLabel = s.Exam != null && s.Exam.CourseSection != null && s.Exam.CourseSection.Course != null
                    ? $"{s.Exam.CourseSection.Course.CourseName} ({s.Exam.ExamType})"
                    : "",
                RoomId = s.RoomId,
                RoomNumber = s.Room != null ? s.Room.RoomNumber : null,
                ExamDate = s.ExamDate,
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                InvigilatorName = s.InvigilatorName
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveScheduleAsync(ExamScheduleDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.ScheduleId == 0)
        {
            var entity = new ExamSchedule
            {
                ExamId = dto.ExamId,
                RoomId = dto.RoomId,
                ExamDate = dto.ExamDate,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                InvigilatorName = dto.InvigilatorName
            };
            db.ExamSchedules.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.ScheduleId;
        }
        else
        {
            var entity = await db.ExamSchedules.FindAsync(new object[] { dto.ScheduleId }, ct) ?? throw new InvalidOperationException();
            entity.ExamId = dto.ExamId;
            entity.RoomId = dto.RoomId;
            entity.ExamDate = dto.ExamDate;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.InvigilatorName = dto.InvigilatorName;
            await db.SaveChangesAsync(ct);
            return entity.ScheduleId;
        }
    }

    public async Task DeleteScheduleAsync(int scheduleId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.ExamSchedules.FindAsync(new object[] { scheduleId }, ct);
        if (entity is null) return;
        db.ExamSchedules.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<ExamResultEntryDto>> GetResultsAsync(int? examId = null, string? studentCodeSearch = null, bool publishedOnly = false, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.StudentResults.AsNoTracking()
            .Include(r => r.Student)
            .Include(r => r.Exam)!.ThenInclude(e => e!.CourseSection)!.ThenInclude(cs => cs!.Course)
            .AsQueryable();

        if (examId.HasValue) q = q.Where(r => r.ExamId == examId.Value);
        if (publishedOnly) q = q.Where(r => r.Exam!.IsPublished);
        if (!string.IsNullOrWhiteSpace(studentCodeSearch))
        {
            var term = studentCodeSearch.Trim();
            q = q.Where(r => r.Student!.StudentCode.Contains(term) || r.Student.Name.Contains(term));
        }

        return await q.OrderBy(r => r.Student!.StudentCode)
            .Select(r => new ExamResultEntryDto
            {
                ResultId = r.ResultId,
                ExamId = r.ExamId,
                StudentId = r.StudentId,
                StudentCode = r.Student != null ? r.Student.StudentCode : "",
                StudentName = r.Student != null ? r.Student.Name : "",
                CourseName = r.Exam != null && r.Exam.CourseSection != null && r.Exam.CourseSection.Course != null
                    ? r.Exam.CourseSection.Course.CourseName : "",
                ExamType = r.Exam != null ? r.Exam.ExamType : "",
                MaxMark = r.Exam != null ? r.Exam.MaxMark : 100,
                PracticalMark = r.PracticalMark,
                TheoreticalMark = r.TheoreticalMark,
                Mark = r.Mark,
                Grade = r.Grade,
                ResultStatus = r.ResultStatus,
                IsPublished = r.Exam != null && r.Exam.IsPublished
            })
            .ToListAsync(ct);
    }

    public async Task SaveStudentResultAsync(ExamResultEntryDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var exam = await db.ExamResults.FindAsync(new object[] { dto.ExamId }, ct)
            ?? throw new InvalidOperationException("الامتحان غير موجود.");

        decimal totalMark = dto.ResultStatus == "Absent"
            ? 0
            : (dto.PracticalMark + dto.TheoreticalMark > 0 ? dto.PracticalMark + dto.TheoreticalMark : dto.Mark);

        if (totalMark > exam.MaxMark)
            throw new InvalidOperationException($"إجمالي الدرجة ({totalMark}) يتجاوز النهاية العظمى ({exam.MaxMark}).");

        var pct = exam.MaxMark > 0 ? (totalMark / exam.MaxMark) * 100m : 0m;
        var (grade, status) = dto.ResultStatus == "Absent"
            ? ("غائب", "Absent")
            : CalculateGradeAndStatus(pct);

        var existing = await db.StudentResults.FirstOrDefaultAsync(r => r.ExamId == dto.ExamId && r.StudentId == dto.StudentId, ct);
        if (existing is null)
        {
            db.StudentResults.Add(new StudentResult
            {
                ExamId = dto.ExamId,
                StudentId = dto.StudentId,
                PracticalMark = dto.PracticalMark,
                TheoreticalMark = dto.TheoreticalMark,
                Mark = totalMark,
                Grade = grade,
                ResultStatus = status
            });
        }
        else
        {
            existing.PracticalMark = dto.PracticalMark;
            existing.TheoreticalMark = dto.TheoreticalMark;
            existing.Mark = totalMark;
            existing.Grade = grade;
            existing.ResultStatus = status;
        }

        await db.SaveChangesAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, "GradeEntry", "StudentResult", $"{dto.ExamId}:{dto.StudentId}",
            $"Saved mark {totalMark}/{exam.MaxMark} ({grade} - {status})", ct);
    }

    public async Task PublishExamAsync(int examId, bool publish, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var exam = await db.ExamResults.FindAsync(new object[] { examId }, ct);
        if (exam is null) return;

        exam.IsPublished = publish;
        exam.PublishedAt = publish ? DateTime.UtcNow : null;
        exam.PublishedByUserId = publish ? actorUserId : null;
        await db.SaveChangesAsync(ct);

        await _adminService.LogAuditAsync(actorUserId, actorName, publish ? "PublishExam" : "UnpublishExam",
            "ExamResult", examId.ToString(), $"Published={publish}", ct);
    }

    public async Task<ExamAnalyticsDto> GetExamAnalyticsAsync(int? examId = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.StudentResults.AsNoTracking();
        if (examId.HasValue) q = q.Where(r => r.ExamId == examId.Value);

        var rows = await q.Select(r => new { r.ResultStatus, r.Grade }).ToListAsync(ct);
        return new ExamAnalyticsDto
        {
            TotalResults = rows.Count,
            PassCount = rows.Count(r => r.ResultStatus == "Pass"),
            FailCount = rows.Count(r => r.ResultStatus == "Fail"),
            AbsentCount = rows.Count(r => r.ResultStatus == "Absent"),
            GradeDistribution = rows
                .GroupBy(r => string.IsNullOrWhiteSpace(r.Grade) ? "غير محدد" : r.Grade!)
                .Select(g => new GradeDistributionDto { Grade = g.Key, Count = g.Count() })
                .OrderByDescending(g => g.Count)
                .ToList()
        };
    }

    private static (string Grade, string Status) CalculateGradeAndStatus(decimal percentage)
    {
        if (percentage >= 85m) return ("امتياز (A)", "Pass");
        if (percentage >= 75m) return ("جيد جداً (B)", "Pass");
        if (percentage >= 65m) return ("جيد (C)", "Pass");
        if (percentage >= 50m) return ("مقبول (D)", "Pass");
        return ("راسب (F)", "Fail");
    }
}
