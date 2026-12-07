using ClosedXML.Excel;
using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using InstituteManagement.Domain.Entities;
using InstituteManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InstituteManagement.Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly IDbContextFactory<InstituteDbContext> _dbFactory;
    private readonly IAdminGovernanceService _adminService;

    public StudentService(IDbContextFactory<InstituteDbContext> dbFactory, IAdminGovernanceService adminService)
    {
        _dbFactory = dbFactory;
        _adminService = adminService;
    }

    public async Task<PagedResult<StudentListDto>> GetStudentsAsync(StudentFilterQuery query, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var q = db.Students.AsNoTracking()
            .Include(s => s.Department)
            .Where(s => !s.IsDeleted);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var sTerm = query.Search.Trim();
            q = q.Where(s =>
                s.Name.Contains(sTerm) ||
                s.StudentCode.Contains(sTerm) ||
                (s.NationalId != null && s.NationalId.Contains(sTerm)) ||
                (s.Phone != null && s.Phone.Contains(sTerm)));
        }

        if (query.DeptId.HasValue)
            q = q.Where(s => s.DeptId == query.DeptId.Value);

        if (query.AcademicYear.HasValue)
            q = q.Where(s => s.AcademicYear == query.AcademicYear.Value);

        if (!string.IsNullOrWhiteSpace(query.Status))
            q = q.Where(s => s.Status == query.Status);

        if (!string.IsNullOrWhiteSpace(query.StudyStage))
            q = q.Where(s => s.StudyStage == query.StudyStage);

        q = query.SortBy switch
        {
            "code" => query.SortDescending ? q.OrderByDescending(s => s.StudentCode) : q.OrderBy(s => s.StudentCode),
            "year" => query.SortDescending ? q.OrderByDescending(s => s.AcademicYear) : q.OrderBy(s => s.AcademicYear),
            "admission" => query.SortDescending ? q.OrderByDescending(s => s.AdmissionDate) : q.OrderBy(s => s.AdmissionDate),
            "status" => query.SortDescending ? q.OrderByDescending(s => s.Status) : q.OrderBy(s => s.Status),
            _ => query.SortDescending ? q.OrderByDescending(s => s.Name) : q.OrderBy(s => s.Name)
        };

        var total = await q.CountAsync(ct);
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 200);

        var items = await q
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StudentListDto
            {
                StudentId = s.StudentId,
                DeptId = s.DeptId,
                DeptName = s.Department != null ? s.Department.DeptName : string.Empty,
                StudentCode = s.StudentCode,
                NationalId = s.NationalId,
                Name = s.Name,
                Phone = s.Phone,
                Email = s.Email,
                AcademicYear = s.AcademicYear,
                StudyStage = s.StudyStage,
                Status = s.Status,
                AdmissionDate = s.AdmissionDate,
                ProfilePicturePath = s.ProfilePicturePath
            })
            .ToListAsync(ct);

        return new PagedResult<StudentListDto>
        {
            Items = items,
            TotalCount = total,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<StudentDetailDto?> GetStudentDetailAsync(int studentId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var s = await db.Students.AsNoTracking()
            .Include(x => x.Department)
            .Include(x => x.Guardians)
            .Include(x => x.Documents)
            .Include(x => x.Payments)
            .Include(x => x.Fees)
            .Include(x => x.Transfers)
            .Include(x => x.DisciplinaryRecords)
            .Include(x => x.Enrollments).ThenInclude(e => e.CourseSection)!.ThenInclude(cs => cs!.Course)
            .Include(x => x.Enrollments).ThenInclude(e => e.CourseSection)!.ThenInclude(cs => cs!.AcademicTerm)
            .Include(x => x.Enrollments).ThenInclude(e => e.CourseSection)!.ThenInclude(cs => cs!.AcademicStaff)
            .Include(x => x.Enrollments).ThenInclude(e => e.Attendances)
            .Include(x => x.Results).ThenInclude(r => r.Exam)!.ThenInclude(ex => ex!.CourseSection)!.ThenInclude(cs => cs!.Course)
            .FirstOrDefaultAsync(x => x.StudentId == studentId && !x.IsDeleted, ct);

        if (s is null) return null;

        var depts = await db.Departments.AsNoTracking().ToDictionaryAsync(d => d.DeptId, d => d.DeptName, ct);
        var allAttendances = s.Enrollments.SelectMany(e => e.Attendances).ToList();
        var presentCount = allAttendances.Count(a => a.AttendanceStatus == "Present" || a.AttendanceStatus == "Late");

        return new StudentDetailDto
        {
            StudentId = s.StudentId,
            DeptId = s.DeptId,
            DeptName = s.Department?.DeptName ?? string.Empty,
            StudentCode = s.StudentCode,
            NationalId = s.NationalId,
            Name = s.Name,
            BirthDate = s.BirthDate,
            Gender = s.Gender,
            Phone = s.Phone,
            Email = s.Email,
            Address = s.Address,
            AdmissionDate = s.AdmissionDate,
            AcademicYear = s.AcademicYear,
            StudyStage = s.StudyStage,
            Status = s.Status,
            ProfilePicturePath = s.ProfilePicturePath,
            UserId = s.UserId,
            TotalPaid = s.Payments.Where(p => p.PaymentStatus == "Paid").Sum(p => p.Amount),
            TotalPendingFees = s.Fees.Where(f => f.FeeStatus == "Pending" || f.FeeStatus == "Partial").Sum(f => Math.Max(0, f.TotalAmount - f.PaidAmount)),
            AttendanceRate = allAttendances.Count == 0 ? 100 : Math.Round((double)presentCount / allAttendances.Count * 100, 1),
            Guardians = s.Guardians.Select(g => new StudentGuardianDto
            {
                GuardianId = g.GuardianId,
                StudentId = g.StudentId,
                FullName = g.FullName,
                Relationship = g.Relationship,
                Phone = g.Phone,
                NationalId = g.NationalId,
                Occupation = g.Occupation,
                Address = g.Address
            }).ToList(),
            Documents = s.Documents.OrderByDescending(d => d.UploadDate).Select(d => new StudentDocumentDto
            {
                DocumentId = d.DocumentId,
                StudentId = d.StudentId,
                DocumentType = d.DocumentType,
                FileName = d.FileName,
                FilePath = d.FilePath,
                UploadDate = d.UploadDate,
                DocumentStatus = d.DocumentStatus
            }).ToList(),
            Payments = s.Payments.OrderByDescending(p => p.PaymentDate).Select(p => new StudentPaymentSummaryItemDto
            {
                PaymentId = p.PaymentId,
                PaymentDate = p.PaymentDate,
                Amount = p.Amount,
                PaymentType = p.PaymentType,
                PaymentMethod = p.PaymentMethod,
                PaymentStatus = p.PaymentStatus,
                ReceiptNumber = p.ReceiptNumber
            }).ToList(),
            Fees = s.Fees.Select(f => new StudentFeeItemDto
            {
                FeeId = f.FeeId,
                FeeTitle = f.FeeTitle,
                TotalAmount = f.TotalAmount,
                PaidAmount = f.PaidAmount,
                DueDate = f.DueDate,
                FeeStatus = f.FeeStatus
            }).ToList(),
            Enrollments = s.Enrollments.Select(e => new StudentEnrollmentHistoryDto
            {
                EnrollmentId = e.EnrollmentId,
                CourseCode = e.CourseSection?.Course?.CourseCode ?? "",
                CourseName = e.CourseSection?.Course?.CourseName ?? "",
                TermLabel = e.CourseSection?.AcademicTerm != null
                    ? $"{e.CourseSection.AcademicTerm.AcademicYearLabel} - {e.CourseSection.AcademicTerm.SemesterName}"
                    : "",
                InstructorName = e.CourseSection?.AcademicStaff?.Name ?? "",
                EnrollmentStatus = e.EnrollmentStatus,
                EnrollmentDate = e.EnrollmentDate
            }).ToList(),
            ExamResults = s.Results.Select(r => new StudentExamResultItemDto
            {
                ResultId = r.ResultId,
                CourseName = r.Exam?.CourseSection?.Course?.CourseName ?? "",
                ExamType = r.Exam?.ExamType ?? "",
                ExamDate = r.Exam?.ExamDate ?? DateOnly.MinValue,
                MaxMark = r.Exam?.MaxMark ?? 100,
                PracticalMark = r.PracticalMark,
                TheoreticalMark = r.TheoreticalMark,
                Mark = r.Mark,
                Grade = r.Grade,
                ResultStatus = r.ResultStatus,
                IsPublished = r.Exam?.IsPublished ?? false
            }).ToList(),
            Transfers = s.Transfers.Select(t => new StudentTransferDto
            {
                TransferId = t.TransferId,
                StudentId = t.StudentId,
                StudentName = s.Name,
                FromDeptId = t.FromDeptId,
                FromDeptName = t.FromDeptId.HasValue && depts.TryGetValue(t.FromDeptId.Value, out var fn) ? fn : null,
                ToDeptId = t.ToDeptId,
                ToDeptName = t.ToDeptId.HasValue && depts.TryGetValue(t.ToDeptId.Value, out var tn) ? tn : null,
                ExternalInstitute = t.ExternalInstitute,
                TransferType = t.TransferType,
                TransferDate = t.TransferDate,
                Reason = t.Reason,
                ApprovalStatus = t.ApprovalStatus
            }).ToList(),
            DisciplinaryRecords = s.DisciplinaryRecords.Select(d => new StudentDisciplinaryDto
            {
                RecordId = d.RecordId,
                StudentId = d.StudentId,
                IncidentDate = d.IncidentDate,
                ViolationType = d.ViolationType,
                Penalty = d.Penalty,
                Notes = d.Notes
            }).ToList(),
            Timetables = await db.Timetables.AsNoTracking()
                .Include(t => t.Room)
                .Include(t => t.CourseSection)!.ThenInclude(cs => cs!.Course)
                .Include(t => t.CourseSection)!.ThenInclude(cs => cs!.AcademicStaff)
                .Where(t => t.CourseSection!.Enrollments.Any(e => e.StudentId == studentId && e.EnrollmentStatus == "Enrolled"))
                .OrderBy(t => t.DayOfWeek).ThenBy(t => t.StartTime)
                .Select(t => new TimetableDto
                {
                    TimetableId = t.TimetableId,
                    SectionId = t.SectionId,
                    CourseName = t.CourseSection != null && t.CourseSection.Course != null
                        ? $"{t.CourseSection.Course.CourseName} - شعبة {t.CourseSection.SectionNumber}"
                        : "",
                    InstructorName = t.CourseSection != null && t.CourseSection.AcademicStaff != null
                        ? t.CourseSection.AcademicStaff.Name
                        : "",
                    DayOfWeek = t.DayOfWeek,
                    StartTime = t.StartTime,
                    EndTime = t.EndTime,
                    RoomId = t.RoomId,
                    RoomNumber = t.Room != null ? t.Room.RoomNumber : null
                })
                .ToListAsync(ct),
            Attendances = await db.Attendances.AsNoTracking()
                .Include(a => a.Enrollment)!.ThenInclude(e => e!.CourseSection)!.ThenInclude(cs => cs!.Course)
                .Where(a => a.Enrollment!.StudentId == studentId)
                .OrderByDescending(a => a.AttendanceDate)
                .Select(a => new AttendanceRecordDto
                {
                    AttendanceId = a.AttendanceId,
                    EnrollmentId = a.EnrollmentId,
                    StudentCode = s.StudentCode,
                    StudentName = s.Name,
                    CourseName = a.Enrollment != null && a.Enrollment.CourseSection != null && a.Enrollment.CourseSection.Course != null
                        ? a.Enrollment.CourseSection.Course.CourseName
                        : "",
                    AttendanceDate = a.AttendanceDate,
                    AttendanceStatus = a.AttendanceStatus,
                    Notes = a.Notes
                })
                .ToListAsync(ct),
            Borrowings = await db.StudentBorrowings.AsNoTracking()
                .Include(b => b.BookCopy)!.ThenInclude(c => c!.Book)
                .Where(b => b.StudentId == studentId)
                .OrderByDescending(b => b.BorrowId)
                .Select(b => new BorrowingDto
                {
                    BorrowId = b.BorrowId,
                    StudentId = b.StudentId,
                    StudentCode = s.StudentCode,
                    StudentName = s.Name,
                    CopyId = b.CopyId,
                    BookTitle = b.BookCopy != null && b.BookCopy.Book != null ? b.BookCopy.Book.Title : "",
                    BorrowDate = b.BorrowDate,
                    DueDate = b.DueDate,
                    ReturnDate = b.ReturnDate,
                    BorrowStatus = b.BorrowStatus
                })
                .ToListAsync(ct)
        };
    }

    public async Task<StudentDetailDto?> GetStudentByUserIdAsync(string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var studentId = await db.Students.AsNoTracking()
            .Where(s => s.UserId == userId && !s.IsDeleted)
            .OrderBy(s => s.StudentId)
            .Select(s => (int?)s.StudentId)
            .FirstOrDefaultAsync(ct);
        return studentId.HasValue ? await GetStudentDetailAsync(studentId.Value, ct) : null;
    }

    public async Task<int> CreateStudentAsync(StudentSaveDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);

        var student = new Student
        {
            DeptId = dto.DeptId,
            StudentCode = dto.StudentCode.Trim(),
            NationalId = string.IsNullOrWhiteSpace(dto.NationalId) ? null : dto.NationalId.Trim(),
            Name = dto.Name.Trim(),
            BirthDate = dto.BirthDate,
            Gender = dto.Gender,
            Phone = dto.Phone,
            Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
            Address = dto.Address,
            AdmissionDate = dto.AdmissionDate,
            AcademicYear = dto.AcademicYear,
            StudyStage = dto.StudyStage,
            Status = dto.Status,
            ProfilePicturePath = dto.ProfilePicturePath,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        if (!string.IsNullOrWhiteSpace(dto.GuardianName) && !string.IsNullOrWhiteSpace(dto.GuardianPhone))
        {
            student.Guardians.Add(new StudentGuardian
            {
                FullName = dto.GuardianName.Trim(),
                Relationship = string.IsNullOrWhiteSpace(dto.GuardianRelationship) ? "ولي الأمر" : dto.GuardianRelationship,
                Phone = dto.GuardianPhone.Trim()
            });
        }

        db.Students.Add(student);
        await db.SaveChangesAsync(ct);

        await _adminService.LogAuditAsync(actorUserId, actorName, "Create", "Student", student.StudentId.ToString(),
            $"Added student {student.StudentCode} - {student.Name}", ct);

        return student.StudentId;
    }

    public async Task UpdateStudentAsync(StudentSaveDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var student = await db.Students.Include(s => s.Guardians).FirstOrDefaultAsync(s => s.StudentId == dto.StudentId, ct);
        if (student is null) throw new InvalidOperationException("الطالب غير موجود.");

        student.DeptId = dto.DeptId;
        student.StudentCode = dto.StudentCode.Trim();
        student.NationalId = string.IsNullOrWhiteSpace(dto.NationalId) ? null : dto.NationalId.Trim();
        student.Name = dto.Name.Trim();
        student.BirthDate = dto.BirthDate;
        student.Gender = dto.Gender;
        student.Phone = dto.Phone;
        student.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
        student.Address = dto.Address;
        student.AdmissionDate = dto.AdmissionDate;
        student.AcademicYear = dto.AcademicYear;
        student.StudyStage = dto.StudyStage;
        student.Status = dto.Status;
        if (!string.IsNullOrWhiteSpace(dto.ProfilePicturePath))
            student.ProfilePicturePath = dto.ProfilePicturePath;
        student.UpdatedAt = DateTime.UtcNow;

        if (!string.IsNullOrWhiteSpace(dto.GuardianName) && !string.IsNullOrWhiteSpace(dto.GuardianPhone))
        {
            var g = student.Guardians.FirstOrDefault();
            if (g is null)
            {
                student.Guardians.Add(new StudentGuardian
                {
                    FullName = dto.GuardianName.Trim(),
                    Relationship = dto.GuardianRelationship ?? "ولي الأمر",
                    Phone = dto.GuardianPhone.Trim()
                });
            }
            else
            {
                g.FullName = dto.GuardianName.Trim();
                g.Relationship = dto.GuardianRelationship ?? g.Relationship;
                g.Phone = dto.GuardianPhone.Trim();
            }
        }

        await db.SaveChangesAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, "Update", "Student", student.StudentId.ToString(),
            $"Updated student {student.StudentCode}", ct);
    }

    public async Task ArchiveStudentAsync(int studentId, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var student = await db.Students.FindAsync(new object[] { studentId }, ct);
        if (student is null) return;
        student.IsDeleted = true;
        student.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, "Archive", "Student", studentId.ToString(),
            $"Archived student {student.StudentCode}", ct);
    }

    public async Task AddDocumentAsync(int studentId, string documentType, string fileName, string filePath, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        db.StudentDocuments.Add(new StudentDocument
        {
            StudentId = studentId,
            DocumentType = documentType,
            FileName = fileName,
            FilePath = filePath,
            UploadDate = DateOnly.FromDateTime(DateTime.Today),
            DocumentStatus = "Submitted"
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task AddTransferAsync(StudentTransferDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        db.StudentTransfers.Add(new StudentTransfer
        {
            StudentId = dto.StudentId,
            FromDeptId = dto.FromDeptId,
            ToDeptId = dto.ToDeptId,
            ExternalInstitute = dto.ExternalInstitute,
            TransferType = dto.TransferType,
            TransferDate = dto.TransferDate,
            Reason = dto.Reason,
            ApprovalStatus = dto.ApprovalStatus
        });

        if (dto.ApprovalStatus == "Approved" && dto.ToDeptId.HasValue)
        {
            var student = await db.Students.FindAsync(new object[] { dto.StudentId }, ct);
            if (student is not null)
            {
                student.DeptId = dto.ToDeptId.Value;
                student.UpdatedAt = DateTime.UtcNow;
            }
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task AddDisciplinaryRecordAsync(StudentDisciplinaryDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        db.StudentDisciplinaryRecords.Add(new StudentDisciplinaryRecord
        {
            StudentId = dto.StudentId,
            IncidentDate = dto.IncidentDate,
            ViolationType = dto.ViolationType,
            Penalty = dto.Penalty,
            Notes = dto.Notes
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteDocumentAsync(int documentId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var doc = await db.StudentDocuments.FindAsync(new object[] { documentId }, ct);
        if (doc is null) return;
        db.StudentDocuments.Remove(doc);
        await db.SaveChangesAsync(ct);
    }

    public async Task SaveGuardianAsync(StudentGuardianDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.GuardianId == 0)
        {
            var entity = new StudentGuardian
            {
                StudentId = dto.StudentId,
                FullName = dto.FullName.Trim(),
                Relationship = dto.Relationship.Trim(),
                Phone = dto.Phone.Trim(),
                NationalId = string.IsNullOrWhiteSpace(dto.NationalId) ? null : dto.NationalId.Trim(),
                Occupation = dto.Occupation,
                Address = dto.Address
            };
            db.StudentGuardians.Add(entity);
            await db.SaveChangesAsync(ct);
        }
        else
        {
            var entity = await db.StudentGuardians.FindAsync(new object[] { dto.GuardianId }, ct)
                ?? throw new InvalidOperationException("بيانات ولي الأمر غير موجودة.");
            entity.FullName = dto.FullName.Trim();
            entity.Relationship = dto.Relationship.Trim();
            entity.Phone = dto.Phone.Trim();
            entity.NationalId = string.IsNullOrWhiteSpace(dto.NationalId) ? null : dto.NationalId.Trim();
            entity.Occupation = dto.Occupation;
            entity.Address = dto.Address;
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task DeleteGuardianAsync(int guardianId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.StudentGuardians.FindAsync(new object[] { guardianId }, ct);
        if (entity is null) return;
        db.StudentGuardians.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<int> ImportStudentsFromExcelAsync(Stream excelStream, CancellationToken ct = default)
    {
        var preview = await PreviewStudentsFromExcelAsync(excelStream, ct);
        return await CommitStudentImportAsync(preview.Rows, ct: ct);
    }

    public async Task<StudentImportPreviewDto> PreviewStudentsFromExcelAsync(Stream excelStream, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var departments = await db.Departments.AsNoTracking().Where(d => !d.IsDeleted).ToListAsync(ct);
        var existing = await db.Students.AsNoTracking().Where(s => !s.IsDeleted)
            .Select(s => new { s.StudentCode, s.NationalId }).ToListAsync(ct);
        using var workbook = new XLWorkbook(excelStream);
        var sheet = workbook.Worksheets.FirstOrDefault() ?? throw new InvalidOperationException("ملف Excel لا يحتوي على ورقة بيانات.");
        var preview = new StudentImportPreviewDto();
        var seenCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenNationalIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in sheet.RowsUsed().Where(r => r.RowNumber() > 1))
        {
            var code = row.Cell(1).GetString().Trim();
            var name = row.Cell(2).GetString().Trim();
            if (string.IsNullOrWhiteSpace(code) && string.IsNullOrWhiteSpace(name)) continue;
            var item = new StudentImportRowDto
            {
                RowNumber = row.RowNumber(),
                StudentCode = code,
                Name = name,
                DepartmentReference = row.Cell(3).GetString().Trim(),
                NationalId = NullIfEmpty(row.Cell(4).GetString()),
                Phone = NullIfEmpty(row.Cell(5).GetString())
            };
            var yearText = row.Cell(6).GetString().Trim();
            if (!byte.TryParse(yearText, out var year) || year is < 1 or > 4)
                item.Error = "الفرقة مطلوبة ويجب أن تكون من الأولى إلى الرابعة (1–4).";
            else item.AcademicYear = year;
            if (string.IsNullOrWhiteSpace(item.StudentCode) || string.IsNullOrWhiteSpace(item.Name))
                item.Error = "كود الطالب والاسم مطلوبان.";
            var matchedDepartment = departments.FirstOrDefault(d =>
                string.Equals(d.DeptCode, item.DepartmentReference, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(d.DeptName, item.DepartmentReference, StringComparison.OrdinalIgnoreCase));
            if (matchedDepartment is null)
                item.Error = string.IsNullOrWhiteSpace(item.DepartmentReference) ? "القسم العلمي مطلوب." : "القسم غير موجود؛ استخدم كود القسم أو اسمه المسجل.";
            else item.DepartmentId = matchedDepartment.DeptId;
            if (!string.IsNullOrWhiteSpace(item.NationalId) && (item.NationalId.Length != 14 || !item.NationalId.All(char.IsDigit)))
                item.Error = "الرقم القومي يجب أن يتكون من 14 رقماً.";
            var duplicateCode = !string.IsNullOrWhiteSpace(code) && (!seenCodes.Add(code) || existing.Any(s => string.Equals(s.StudentCode, code, StringComparison.OrdinalIgnoreCase)));
            var duplicateNationalId = !string.IsNullOrWhiteSpace(item.NationalId) && (!seenNationalIds.Add(item.NationalId) || existing.Any(s => string.Equals(s.NationalId, item.NationalId, StringComparison.OrdinalIgnoreCase)));
            if (duplicateCode || duplicateNationalId)
            {
                item.Status = "مكرر";
                item.Error = duplicateCode ? "كود الطالب مسجل مسبقاً أو مكرر في الملف." : "الرقم القومي مسجل مسبقاً أو مكرر في الملف.";
            }
            else if (!string.IsNullOrWhiteSpace(item.Error)) item.Status = "غير صالح";
            preview.Rows.Add(item);
        }
        if (preview.Rows.Count == 0) throw new InvalidOperationException("لم يتم العثور على صفوف بيانات بعد صف العناوين.");
        return preview;
    }

    public async Task<int> CommitStudentImportAsync(IReadOnlyCollection<StudentImportRowDto> rows, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var imported = 0;
        foreach (var row in rows.Where(r => r.IsValid))
        {
            if (await db.Students.AnyAsync(s => !s.IsDeleted && (s.StudentCode == row.StudentCode || (row.NationalId != null && s.NationalId == row.NationalId)), ct))
                throw new InvalidOperationException($"ظهر تعارض للسجل في صف Excel رقم {row.RowNumber}. أعد معاينة الملف.");
            db.Students.Add(new Student
            {
                StudentCode = row.StudentCode.Trim(), Name = row.Name.Trim(), DeptId = row.DepartmentId!.Value,
                NationalId = row.NationalId, Phone = row.Phone, AcademicYear = row.AcademicYear,
                StudyStage = row.AcademicYear <= 2 ? "First Stage" : "Second Stage",
                AdmissionDate = DateOnly.FromDateTime(DateTime.Today), Status = "Active"
            });
            imported++;
        }
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, "StudentExcelImport", "Student", null, $"Imported {imported} students after preview confirmation.", ct);
        return imported;
    }

    private static string? NullIfEmpty(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public class AcademicService : IAcademicService
{
    private readonly IDbContextFactory<InstituteDbContext> _dbFactory;

    public AcademicService(IDbContextFactory<InstituteDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
    }

    public async Task<List<DepartmentDto>> GetDepartmentsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Departments.AsNoTracking()
            .Where(d => !d.IsDeleted)
            .OrderBy(d => d.DeptId)
            .Select(d => new DepartmentDto
            {
                DeptId = d.DeptId,
                InstituteId = d.InstituteId,
                DeptCode = d.DeptCode,
                DeptName = d.DeptName,
                DeptNameEn = d.DeptNameEn,
                Description = d.Description,
                StudentCount = d.Students.Count(s => !s.IsDeleted),
                CourseCount = d.Courses.Count(c => !c.IsDeleted),
                StaffCount = d.AcademicStaff.Count(a => !a.IsDeleted)
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveDepartmentAsync(DepartmentDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var instId = dto.InstituteId > 0 ? dto.InstituteId : await db.Institutes.OrderBy(i => i.InstituteId).Select(i => i.InstituteId).FirstAsync(ct);
        if (dto.DeptId == 0)
        {
            var entity = new Department
            {
                InstituteId = instId,
                DeptCode = dto.DeptCode,
                DeptName = dto.DeptName.Trim(),
                DeptNameEn = dto.DeptNameEn,
                Description = dto.Description
            };
            db.Departments.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.DeptId;
        }
        else
        {
            var entity = await db.Departments.FindAsync(new object[] { dto.DeptId }, ct)
                ?? throw new InvalidOperationException("القسم غير موجود");
            entity.DeptCode = dto.DeptCode;
            entity.DeptName = dto.DeptName.Trim();
            entity.DeptNameEn = dto.DeptNameEn;
            entity.Description = dto.Description;
            entity.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return entity.DeptId;
        }
    }

    public async Task ArchiveDepartmentAsync(int deptId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.Departments.FindAsync(new object[] { deptId }, ct);
        if (entity is null) return;
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<CourseDto>> GetCoursesAsync(int? deptId = null, string? search = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Courses.AsNoTracking().Include(c => c.Department).Where(c => !c.IsDeleted);
        if (deptId.HasValue) q = q.Where(c => c.DeptId == deptId.Value);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(c => c.CourseName.Contains(search) || c.CourseCode.Contains(search));

        return await q.OrderBy(c => c.CourseCode)
            .Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                DeptId = c.DeptId,
                DeptName = c.Department != null ? c.Department.DeptName : "",
                CourseCode = c.CourseCode,
                CourseName = c.CourseName,
                Credits = c.Credits,
                AcademicYear = c.AcademicYear,
                Description = c.Description
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveCourseAsync(CourseDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.CourseId == 0)
        {
            var entity = new Course
            {
                DeptId = dto.DeptId,
                CourseCode = dto.CourseCode.Trim(),
                CourseName = dto.CourseName.Trim(),
                Credits = dto.Credits,
                AcademicYear = dto.AcademicYear,
                Description = dto.Description
            };
            db.Courses.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.CourseId;
        }
        else
        {
            var entity = await db.Courses.FindAsync(new object[] { dto.CourseId }, ct) ?? throw new InvalidOperationException();
            entity.DeptId = dto.DeptId;
            entity.CourseCode = dto.CourseCode.Trim();
            entity.CourseName = dto.CourseName.Trim();
            entity.Credits = dto.Credits;
            entity.AcademicYear = dto.AcademicYear;
            entity.Description = dto.Description;
            await db.SaveChangesAsync(ct);
            return entity.CourseId;
        }
    }

    public async Task ArchiveCourseAsync(int courseId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.Courses.FindAsync(new object[] { courseId }, ct);
        if (entity is null) return;
        entity.IsDeleted = true;
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<AcademicTermDto>> GetTermsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AcademicTerms.AsNoTracking()
            .OrderByDescending(t => t.IsCurrent).ThenByDescending(t => t.TermId)
            .Select(t => new AcademicTermDto
            {
                TermId = t.TermId,
                InstituteId = t.InstituteId,
                AcademicYearLabel = t.AcademicYearLabel,
                SemesterName = t.SemesterName,
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                IsCurrent = t.IsCurrent
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveTermAsync(AcademicTermDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var instId = dto.InstituteId > 0 ? dto.InstituteId : await db.Institutes.Select(i => i.InstituteId).FirstAsync(ct);

        if (dto.IsCurrent)
        {
            var currentTerms = await db.AcademicTerms.Where(t => t.IsCurrent && t.TermId != dto.TermId).ToListAsync(ct);
            foreach (var ctTerm in currentTerms) ctTerm.IsCurrent = false;
        }

        if (dto.TermId == 0)
        {
            var entity = new AcademicTerm
            {
                InstituteId = instId,
                AcademicYearLabel = dto.AcademicYearLabel.Trim(),
                SemesterName = dto.SemesterName,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsCurrent = dto.IsCurrent
            };
            db.AcademicTerms.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.TermId;
        }
        else
        {
            var entity = await db.AcademicTerms.FindAsync(new object[] { dto.TermId }, ct) ?? throw new InvalidOperationException();
            entity.AcademicYearLabel = dto.AcademicYearLabel.Trim();
            entity.SemesterName = dto.SemesterName;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.IsCurrent = dto.IsCurrent;
            await db.SaveChangesAsync(ct);
            return entity.TermId;
        }
    }

    public async Task<List<RoomDto>> GetRoomsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Rooms.AsNoTracking()
            .OrderBy(r => r.RoomNumber)
            .Select(r => new RoomDto
            {
                RoomId = r.RoomId,
                InstituteId = r.InstituteId,
                RoomNumber = r.RoomNumber,
                RoomType = r.RoomType,
                Capacity = r.Capacity
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveRoomAsync(RoomDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var instId = dto.InstituteId > 0 ? dto.InstituteId : await db.Institutes.Select(i => i.InstituteId).FirstAsync(ct);
        if (dto.RoomId == 0)
        {
            var entity = new Room
            {
                InstituteId = instId,
                RoomNumber = dto.RoomNumber.Trim(),
                RoomType = dto.RoomType,
                Capacity = dto.Capacity
            };
            db.Rooms.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.RoomId;
        }
        else
        {
            var entity = await db.Rooms.FindAsync(new object[] { dto.RoomId }, ct) ?? throw new InvalidOperationException();
            entity.RoomNumber = dto.RoomNumber.Trim();
            entity.RoomType = dto.RoomType;
            entity.Capacity = dto.Capacity;
            await db.SaveChangesAsync(ct);
            return entity.RoomId;
        }
    }

    public async Task<List<AcademicStaffDto>> GetAcademicStaffAsync(int? deptId = null, string? search = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.AcademicStaff.AsNoTracking().Include(a => a.Department).Where(a => !a.IsDeleted);
        if (deptId.HasValue) q = q.Where(a => a.DeptId == deptId.Value);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(a => a.Name.Contains(search) || (a.Specialization != null && a.Specialization.Contains(search)));

        return await q.OrderBy(a => a.Name)
            .Select(a => new AcademicStaffDto
            {
                AcademicStaffId = a.AcademicStaffId,
                InstituteId = a.InstituteId,
                DeptId = a.DeptId,
                DeptName = a.Department != null ? a.Department.DeptName : "",
                AdministrationId = a.AdministrationId,
                Name = a.Name,
                Email = a.Email,
                Phone = a.Phone,
                Salary = a.Salary,
                HireDate = a.HireDate,
                AcademicRank = a.AcademicRank,
                Specialization = a.Specialization
            })
            .ToListAsync(ct);
    }

    public async Task<AcademicStaffDto?> GetAcademicStaffByUserIdAsync(string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AcademicStaff.AsNoTracking().Where(s => s.UserId == userId && !s.IsDeleted)
            .Select(s => new AcademicStaffDto { AcademicStaffId = s.AcademicStaffId, InstituteId = s.InstituteId, DeptId = s.DeptId, DeptName = s.Department!.DeptName, Name = s.Name, Email = s.Email, Phone = s.Phone, AcademicRank = s.AcademicRank, Specialization = s.Specialization })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<int> SaveAcademicStaffAsync(AcademicStaffDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var instId = dto.InstituteId > 0 ? dto.InstituteId : await db.Institutes.Select(i => i.InstituteId).FirstAsync(ct);
        if (dto.AcademicStaffId == 0)
        {
            var entity = new AcademicStaff
            {
                InstituteId = instId,
                DeptId = dto.DeptId,
                AdministrationId = dto.AdministrationId,
                Name = dto.Name.Trim(),
                Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
                Phone = dto.Phone,
                Salary = dto.Salary,
                HireDate = dto.HireDate,
                AcademicRank = dto.AcademicRank,
                Specialization = dto.Specialization
            };
            db.AcademicStaff.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.AcademicStaffId;
        }
        else
        {
            var entity = await db.AcademicStaff.FindAsync(new object[] { dto.AcademicStaffId }, ct) ?? throw new InvalidOperationException();
            entity.DeptId = dto.DeptId;
            entity.Name = dto.Name.Trim();
            entity.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
            entity.Phone = dto.Phone;
            entity.Salary = dto.Salary;
            entity.HireDate = dto.HireDate;
            entity.AcademicRank = dto.AcademicRank;
            entity.Specialization = dto.Specialization;
            entity.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return entity.AcademicStaffId;
        }
    }

    public async Task<List<CourseSectionDto>> GetSectionsAsync(int? termId = null, int? staffId = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.CourseSections.AsNoTracking()
            .Include(s => s.Course)
            .Include(s => s.AcademicTerm)
            .Include(s => s.AcademicStaff)
            .Include(s => s.Room)
            .AsQueryable();

        if (termId.HasValue) q = q.Where(s => s.TermId == termId.Value);
        if (staffId.HasValue) q = q.Where(s => s.AcademicStaffId == staffId.Value);

        return await q.OrderByDescending(s => s.SectionId)
            .Select(s => new CourseSectionDto
            {
                SectionId = s.SectionId,
                CourseId = s.CourseId,
                CourseCode = s.Course != null ? s.Course.CourseCode : "",
                CourseName = s.Course != null ? s.Course.CourseName : "",
                TermId = s.TermId,
                TermLabel = s.AcademicTerm != null ? $"{s.AcademicTerm.AcademicYearLabel} ({s.AcademicTerm.SemesterName})" : "",
                AcademicStaffId = s.AcademicStaffId,
                StaffName = s.AcademicStaff != null ? s.AcademicStaff.Name : "",
                RoomId = s.RoomId,
                RoomNumber = s.Room != null ? s.Room.RoomNumber : null,
                SectionNumber = s.SectionNumber,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                Duration = s.Duration,
                Degree = s.Degree,
                EnrolledCount = s.Enrollments.Count
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveSectionAsync(CourseSectionDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.SectionId == 0)
        {
            var entity = new CourseSection
            {
                CourseId = dto.CourseId,
                TermId = dto.TermId,
                AcademicStaffId = dto.AcademicStaffId,
                RoomId = dto.RoomId,
                SectionNumber = dto.SectionNumber.Trim(),
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Duration = dto.Duration,
                Degree = dto.Degree
            };
            db.CourseSections.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.SectionId;
        }
        else
        {
            var entity = await db.CourseSections.FindAsync(new object[] { dto.SectionId }, ct) ?? throw new InvalidOperationException();
            entity.CourseId = dto.CourseId;
            entity.TermId = dto.TermId;
            entity.AcademicStaffId = dto.AcademicStaffId;
            entity.RoomId = dto.RoomId;
            entity.SectionNumber = dto.SectionNumber.Trim();
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.Duration = dto.Duration;
            entity.Degree = dto.Degree;
            await db.SaveChangesAsync(ct);
            return entity.SectionId;
        }
    }

    public async Task<List<EnrollmentDto>> GetEnrollmentsAsync(int? sectionId = null, int? studentId = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.StudentEnrollments.AsNoTracking()
            .Include(e => e.Student)
            .Include(e => e.CourseSection)!.ThenInclude(cs => cs!.Course)
            .AsQueryable();

        if (sectionId.HasValue) q = q.Where(e => e.SectionId == sectionId.Value);
        if (studentId.HasValue) q = q.Where(e => e.StudentId == studentId.Value);

        return await q.OrderByDescending(e => e.EnrollmentId)
            .Select(e => new EnrollmentDto
            {
                EnrollmentId = e.EnrollmentId,
                StudentId = e.StudentId,
                StudentCode = e.Student != null ? e.Student.StudentCode : "",
                StudentName = e.Student != null ? e.Student.Name : "",
                SectionId = e.SectionId,
                SectionDisplay = e.CourseSection != null && e.CourseSection.Course != null
                    ? $"{e.CourseSection.Course.CourseName} - شعبة {e.CourseSection.SectionNumber}"
                    : "",
                EnrollmentDate = e.EnrollmentDate,
                EnrollmentStatus = e.EnrollmentStatus
            })
            .ToListAsync(ct);
    }

    public async Task<int> EnrollStudentAsync(int studentId, int sectionId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var existing = await db.StudentEnrollments
            .OrderBy(e => e.EnrollmentId)
            .FirstOrDefaultAsync(e => e.StudentId == studentId && e.SectionId == sectionId, ct);
        if (existing is not null) return existing.EnrollmentId;

        var entity = new StudentEnrollment
        {
            StudentId = studentId,
            SectionId = sectionId,
            EnrollmentDate = DateOnly.FromDateTime(DateTime.Today),
            EnrollmentStatus = "Enrolled"
        };
        db.StudentEnrollments.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity.EnrollmentId;
    }

    public async Task UpdateEnrollmentStatusAsync(int enrollmentId, string status, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.StudentEnrollments.FindAsync(new object[] { enrollmentId }, ct);
        if (entity is not null)
        {
            entity.EnrollmentStatus = status;
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task<List<AttendanceRecordDto>> GetAttendanceAsync(int? sectionId = null, DateOnly? date = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Attendances.AsNoTracking()
            .Include(a => a.Enrollment)!.ThenInclude(e => e!.Student)
            .Include(a => a.Enrollment)!.ThenInclude(e => e!.CourseSection)!.ThenInclude(cs => cs!.Course)
            .AsQueryable();

        if (sectionId.HasValue) q = q.Where(a => a.Enrollment!.SectionId == sectionId.Value);
        if (date.HasValue) q = q.Where(a => a.AttendanceDate == date.Value);

        return await q.OrderByDescending(a => a.AttendanceDate)
            .Select(a => new AttendanceRecordDto
            {
                AttendanceId = a.AttendanceId,
                EnrollmentId = a.EnrollmentId,
                StudentCode = a.Enrollment != null && a.Enrollment.Student != null ? a.Enrollment.Student.StudentCode : "",
                StudentName = a.Enrollment != null && a.Enrollment.Student != null ? a.Enrollment.Student.Name : "",
                CourseName = a.Enrollment != null && a.Enrollment.CourseSection != null && a.Enrollment.CourseSection.Course != null
                    ? a.Enrollment.CourseSection.Course.CourseName
                    : "",
                AttendanceDate = a.AttendanceDate,
                AttendanceStatus = a.AttendanceStatus,
                Notes = a.Notes
            })
            .ToListAsync(ct);
    }

    public async Task SaveAttendanceForStaffAsync(int enrollmentId, DateOnly date, string status, string? notes, string userId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var enrollment = await db.StudentEnrollments.Include(e => e.CourseSection).ThenInclude(s => s!.AcademicStaff)
            .FirstOrDefaultAsync(e => e.EnrollmentId == enrollmentId, ct);
        if (enrollment?.CourseSection?.AcademicStaff?.UserId != userId)
            throw new UnauthorizedAccessException("لا تملك صلاحية تسجيل الحضور لهذه الشعبة.");
        var existing = await db.Attendances.FirstOrDefaultAsync(a => a.EnrollmentId == enrollmentId && a.AttendanceDate == date, ct);
        if (existing is null) db.Attendances.Add(new Attendance { EnrollmentId = enrollmentId, AttendanceDate = date, AttendanceStatus = status, Notes = notes });
        else { existing.AttendanceStatus = status; existing.Notes = notes; }
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<AttendanceRecordDto>> GetAttendanceForStaffAsync(string userId, int? sectionId = null, DateOnly? date = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var staffId = await db.AcademicStaff.AsNoTracking().Where(s => s.UserId == userId && !s.IsDeleted)
            .Select(s => (int?)s.AcademicStaffId).FirstOrDefaultAsync(ct);
        if (!staffId.HasValue) throw new UnauthorizedAccessException("حساب عضو هيئة التدريس غير مرتبط بسجل أكاديمي.");
        var sections = db.CourseSections.AsNoTracking().Where(s => s.AcademicStaffId == staffId.Value);
        if (sectionId.HasValue) sections = sections.Where(s => s.SectionId == sectionId.Value);
        var sectionIds = await sections.Select(s => s.SectionId).ToListAsync(ct);
        if (sectionId.HasValue && sectionIds.Count == 0) throw new UnauthorizedAccessException("لا تملك صلاحية عرض هذه الشعبة.");
        var result = new List<AttendanceRecordDto>();
        foreach (var id in sectionIds)
            result.AddRange(await GetAttendanceAsync(id, date, ct));
        return result;
    }

    public async Task SaveAttendanceAsync(int enrollmentId, DateOnly date, string status, string? notes, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var existing = await db.Attendances
            .OrderBy(a => a.AttendanceId)
            .FirstOrDefaultAsync(a => a.EnrollmentId == enrollmentId && a.AttendanceDate == date, ct);
        if (existing is null)
        {
            db.Attendances.Add(new Attendance
            {
                EnrollmentId = enrollmentId,
                AttendanceDate = date,
                AttendanceStatus = status,
                Notes = notes
            });
        }
        else
        {
            existing.AttendanceStatus = status;
            existing.Notes = notes;
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<TimetableDto>> GetTimetablesAsync(int? sectionId = null, CancellationToken ct = default, int? staffId = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Timetables.AsNoTracking()
            .Include(t => t.CourseSection)!.ThenInclude(cs => cs!.Course)
            .Include(t => t.CourseSection)!.ThenInclude(cs => cs!.AcademicStaff)
            .Include(t => t.Room)
            .AsQueryable();

        if (sectionId.HasValue) q = q.Where(t => t.SectionId == sectionId.Value);
        if (staffId.HasValue) q = q.Where(t => t.CourseSection!.AcademicStaffId == staffId.Value);

        return await q.OrderBy(t => t.DayOfWeek).ThenBy(t => t.StartTime)
            .Select(t => new TimetableDto
            {
                TimetableId = t.TimetableId,
                SectionId = t.SectionId,
                CourseName = t.CourseSection != null && t.CourseSection.Course != null ? t.CourseSection.Course.CourseName : "",
                InstructorName = t.CourseSection != null && t.CourseSection.AcademicStaff != null ? t.CourseSection.AcademicStaff.Name : "",
                DayOfWeek = t.DayOfWeek,
                StartTime = t.StartTime,
                EndTime = t.EndTime,
                RoomId = t.RoomId,
                RoomNumber = t.Room != null ? t.Room.RoomNumber : null
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveTimetableAsync(TimetableDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.TimetableId == 0)
        {
            var entity = new Timetable
            {
                SectionId = dto.SectionId,
                DayOfWeek = dto.DayOfWeek,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                RoomId = dto.RoomId
            };
            db.Timetables.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.TimetableId;
        }
        else
        {
            var entity = await db.Timetables.FindAsync(new object[] { dto.TimetableId }, ct)
                ?? throw new InvalidOperationException("موعد المحاضرة غير موجود.");
            entity.SectionId = dto.SectionId;
            entity.DayOfWeek = dto.DayOfWeek;
            entity.StartTime = dto.StartTime;
            entity.EndTime = dto.EndTime;
            entity.RoomId = dto.RoomId;
            await db.SaveChangesAsync(ct);
            return entity.TimetableId;
        }
    }

    public async Task<List<TrainingDto>> GetTrainingsAsync(CancellationToken ct = default, int? supervisorId = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Trainings.AsNoTracking().AsQueryable();
        if (supervisorId.HasValue) q = q.Where(t => t.SupervisorId == supervisorId.Value);
        return await q
            .Include(t => t.Student)
            .Include(t => t.Department)
            .Include(t => t.Supervisor)
            .OrderByDescending(t => t.TrainingId)
            .Select(t => new TrainingDto
            {
                TrainingId = t.TrainingId,
                StudentId = t.StudentId,
                StudentName = t.Student != null ? t.Student.Name : "",
                DeptId = t.DeptId,
                DeptName = t.Department != null ? t.Department.DeptName : "",
                SupervisorId = t.SupervisorId,
                SupervisorName = t.Supervisor != null ? t.Supervisor.Name : null,
                TrainingName = t.TrainingName,
                TrainingProvider = t.TrainingProvider,
                StartDate = t.StartDate,
                EndDate = t.EndDate,
                TrainingStatus = t.TrainingStatus
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveTrainingAsync(TrainingDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.TrainingId == 0)
        {
            var entity = new Training
            {
                StudentId = dto.StudentId,
                DeptId = dto.DeptId,
                SupervisorId = dto.SupervisorId,
                TrainingName = dto.TrainingName,
                TrainingProvider = dto.TrainingProvider,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                TrainingStatus = dto.TrainingStatus
            };
            db.Trainings.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.TrainingId;
        }
        else
        {
            var entity = await db.Trainings.FindAsync(new object[] { dto.TrainingId }, ct) ?? throw new InvalidOperationException();
            entity.TrainingName = dto.TrainingName;
            entity.TrainingProvider = dto.TrainingProvider;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.TrainingStatus = dto.TrainingStatus;
            await db.SaveChangesAsync(ct);
            return entity.TrainingId;
        }
    }

    public async Task DeleteTermAsync(int termId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.CourseSections.AnyAsync(s => s.TermId == termId, ct) ||
            await db.StudentFees.AnyAsync(f => f.TermId == termId, ct) ||
            await db.ExamCommittees.AnyAsync(c => c.TermId == termId, ct))
            throw new InvalidOperationException("لا يمكن حذف الفصل الدراسي لارتباطه بشعب أو رسوم أو لجان امتحانية.");

        var entity = await db.AcademicTerms.FindAsync(new object[] { termId }, ct);
        if (entity is null) return;
        db.AcademicTerms.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteRoomAsync(int roomId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.CourseSections.AnyAsync(s => s.RoomId == roomId, ct) ||
            await db.Timetables.AnyAsync(t => t.RoomId == roomId, ct) ||
            await db.ExamSchedules.AnyAsync(e => e.RoomId == roomId, ct) ||
            await db.Laboratories.AnyAsync(l => l.RoomId == roomId, ct))
            throw new InvalidOperationException("لا يمكن حذف القاعة لارتباطها بجداول أو معامل.");

        var entity = await db.Rooms.FindAsync(new object[] { roomId }, ct);
        if (entity is null) return;
        db.Rooms.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task ArchiveAcademicStaffAsync(int staffId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.AcademicStaff.FindAsync(new object[] { staffId }, ct);
        if (entity is null) return;
        entity.IsDeleted = true;
        entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteSectionAsync(int sectionId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.StudentEnrollments.AnyAsync(e => e.SectionId == sectionId, ct) ||
            await db.ExamResults.AnyAsync(x => x.SectionId == sectionId, ct) ||
            await db.Timetables.AnyAsync(t => t.SectionId == sectionId, ct))
            throw new InvalidOperationException("لا يمكن حذف الشعبة لوجود طلاب مسجلين أو جداول/امتحانات مرتبطة بها.");

        var entity = await db.CourseSections.FindAsync(new object[] { sectionId }, ct);
        if (entity is null) return;
        db.CourseSections.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteTimetableAsync(int timetableId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.Timetables.FindAsync(new object[] { timetableId }, ct);
        if (entity is null) return;
        db.Timetables.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteTrainingAsync(int trainingId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.Trainings.FindAsync(new object[] { trainingId }, ct);
        if (entity is null) return;
        db.Trainings.Remove(entity);
        await db.SaveChangesAsync(ct);
    }
}
