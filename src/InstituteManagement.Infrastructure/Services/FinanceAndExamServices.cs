using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using InstituteManagement.Domain.Entities;
using InstituteManagement.Infrastructure.Persistence;
using InstituteManagement.Application.Validation;
using ClosedXML.Excel;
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

    public async Task<PagedResult<StudentPaymentDto>> GetPaymentsAsync(PagedQuery query, string? statusFilter = null, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken ct = default, int? departmentId = null, byte? academicYear = null, string? paymentMethod = null, string? paymentType = null)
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
        if (departmentId.HasValue) q = q.Where(p => p.Student!.DeptId == departmentId.Value);
        if (academicYear.HasValue) q = q.Where(p => p.Student!.AcademicYear == academicYear.Value);
        if (!string.IsNullOrWhiteSpace(paymentMethod)) q = q.Where(p => p.PaymentMethod == paymentMethod);
        if (!string.IsNullOrWhiteSpace(paymentType)) q = q.Where(p => p.PaymentType.Contains(paymentType.Trim()));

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
        if (!SystemValidationRules.IsValidPositiveAmount(dto.Amount)) throw new ArgumentException("المبلغ يجب أن يكون أكبر من صفر.");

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

    public async Task<List<ExpenseCategoryDto>> GetExpenseCategoriesAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.ExpenseCategories.AsNoTracking().OrderBy(c => c.Name)
            .Select(c => new ExpenseCategoryDto { ExpenseCategoryId = c.ExpenseCategoryId, Name = c.Name, IsActive = c.IsActive }).ToListAsync(ct);
    }

    public async Task<int> SaveExpenseCategoryAsync(ExpenseCategoryDto dto, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        var name = dto.Name.Trim();
        if (string.IsNullOrWhiteSpace(name)) throw new InvalidOperationException("اسم بند المصروف مطلوب.");
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.ExpenseCategories.AnyAsync(c => c.ExpenseCategoryId != dto.ExpenseCategoryId && c.Name == name, ct))
            throw new InvalidOperationException("اسم بند المصروف مستخدم بالفعل.");
        var category = dto.ExpenseCategoryId == 0 ? new ExpenseCategory() :
            await db.ExpenseCategories.FindAsync(new object[] { dto.ExpenseCategoryId }, ct) ?? throw new InvalidOperationException("بند المصروف غير موجود.");
        category.Name = name;
        category.IsActive = dto.IsActive;
        if (dto.ExpenseCategoryId == 0) db.ExpenseCategories.Add(category);
        await db.SaveChangesAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, dto.ExpenseCategoryId == 0 ? "CreateExpenseCategory" : "UpdateExpenseCategory", "ExpenseCategory", category.ExpenseCategoryId.ToString(), category.Name, ct);
        return category.ExpenseCategoryId;
    }

    public async Task<List<InstituteExpenseDto>> GetExpensesAsync(string? search = null, int? categoryId = null, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.InstituteExpenses.AsNoTracking().Include(e => e.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            q = q.Where(e => e.TransactionNumber.Contains(term) || e.Description.Contains(term) || (e.Beneficiary != null && e.Beneficiary.Contains(term)));
        }
        if (categoryId.HasValue) q = q.Where(e => e.ExpenseCategoryId == categoryId.Value);
        if (fromDate.HasValue) q = q.Where(e => e.ExpenseDate >= fromDate.Value);
        if (toDate.HasValue) q = q.Where(e => e.ExpenseDate <= toDate.Value);
        return await q.OrderByDescending(e => e.ExpenseDate).ThenByDescending(e => e.ExpenseId)
            .Select(e => new InstituteExpenseDto
            {
                ExpenseId = e.ExpenseId,
                TransactionNumber = e.TransactionNumber,
                Description = e.Description,
                Amount = e.Amount,
                ExpenseCategoryId = e.ExpenseCategoryId,
                CategoryName = e.Category!.Name,
                ExpenseDate = e.ExpenseDate,
                PaymentMethod = e.PaymentMethod,
                ResponsibleUserId = e.ResponsibleUserId,
                ResponsibleName = db.Users.Where(u => u.Id == e.ResponsibleUserId).Select(u => u.FullName).FirstOrDefault(),
                Beneficiary = e.Beneficiary,
                AttachmentPath = e.AttachmentPath,
                Notes = e.Notes,
                Status = e.Status,
                CreatedAt = e.CreatedAt
            }).ToListAsync(ct);
    }

    public async Task<ExpenseSummaryDto> GetExpenseSummaryAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var expenses = db.InstituteExpenses.AsNoTracking().Where(e => e.Status != "Cancelled");
        var categoryRows = await expenses.Include(e => e.Category).Select(e => new { Category = e.Category!.Name, e.Amount }).ToListAsync(ct);
        return new ExpenseSummaryDto
        {
            TotalExpenses = await expenses.SumAsync(e => (decimal?)e.Amount, ct) ?? 0,
            MonthExpenses = await expenses.Where(e => e.ExpenseDate >= monthStart && e.ExpenseDate <= today).SumAsync(e => (decimal?)e.Amount, ct) ?? 0,
            TodayExpenses = await expenses.Where(e => e.ExpenseDate == today).SumAsync(e => (decimal?)e.Amount, ct) ?? 0,
            TransactionCount = await expenses.CountAsync(ct),
            ByCategory = categoryRows.GroupBy(e => e.Category).Select(g => (g.Key, g.Sum(e => e.Amount))).ToList()
        };
    }

    public async Task<int> SaveExpenseAsync(InstituteExpenseDto dto, string? actorUserId, string? actorName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Description) || !SystemValidationRules.IsValidPositiveAmount(dto.Amount) || dto.ExpenseCategoryId <= 0)
            throw new InvalidOperationException("الوصف وبند المصروف ومبلغ أكبر من صفر حقول مطلوبة.");
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (!await db.ExpenseCategories.AnyAsync(c => c.ExpenseCategoryId == dto.ExpenseCategoryId && c.IsActive, ct))
            throw new InvalidOperationException("بند المصروف غير موجود أو غير نشط.");
        InstituteExpense expense;
        var action = "CreateExpense";
        if (dto.ExpenseId == 0)
        {
            expense = new InstituteExpense
            {
                TransactionNumber = $"EXP-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..25],
                CreatedByUserId = actorUserId,
                CreatedAt = DateTime.UtcNow
            };
            db.InstituteExpenses.Add(expense);
        }
        else
        {
            expense = await db.InstituteExpenses.FindAsync(new object[] { dto.ExpenseId }, ct) ?? throw new InvalidOperationException("المصروف غير موجود.");
            if (expense.Status == "Cancelled") throw new InvalidOperationException("لا يمكن تعديل مصروف ملغى.");
            action = "UpdateExpense";
        }
        expense.Description = dto.Description.Trim();
        expense.Amount = dto.Amount;
        expense.ExpenseCategoryId = dto.ExpenseCategoryId;
        expense.ExpenseDate = dto.ExpenseDate;
        expense.PaymentMethod = dto.PaymentMethod;
        expense.ResponsibleUserId = string.IsNullOrWhiteSpace(dto.ResponsibleUserId) ? actorUserId : dto.ResponsibleUserId;
        expense.Beneficiary = string.IsNullOrWhiteSpace(dto.Beneficiary) ? null : dto.Beneficiary.Trim();
        expense.AttachmentPath = dto.AttachmentPath;
        expense.Notes = string.IsNullOrWhiteSpace(dto.Notes) ? null : dto.Notes.Trim();
        expense.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, action, "InstituteExpense", expense.ExpenseId.ToString(), $"{expense.TransactionNumber}; {expense.Amount:0.00}", ct);
        return expense.ExpenseId;
    }

    public async Task CancelExpenseAsync(int expenseId, string? actorUserId, string? actorName, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var expense = await db.InstituteExpenses.FindAsync(new object[] { expenseId }, ct) ?? throw new InvalidOperationException("المصروف غير موجود.");
        if (expense.Status == "Cancelled") return;
        expense.Status = "Cancelled";
        expense.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, "CancelExpense", "InstituteExpense", expenseId.ToString(), expense.TransactionNumber, ct);
    }

    public async Task<List<OtherRevenueCategoryDto>> GetOtherRevenueCategoriesAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.OtherRevenueCategories.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new OtherRevenueCategoryDto { OtherRevenueCategoryId = x.OtherRevenueCategoryId, Name = x.Name, IsActive = x.IsActive }).ToListAsync(ct);
    }

    public async Task<int> SaveOtherRevenueCategoryAsync(OtherRevenueCategoryDto dto, string? actorUserId, string? actorName, CancellationToken ct = default)
    {
        var name = dto.Name.Trim();
        if (name.Length is < 2 or > 120) throw new InvalidOperationException("اسم بند الإيراد يجب أن يكون بين حرفين و120 حرفاً.");
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.OtherRevenueCategories.AnyAsync(x => x.OtherRevenueCategoryId != dto.OtherRevenueCategoryId && x.Name == name, ct))
            throw new InvalidOperationException("اسم بند الإيراد مستخدم بالفعل.");
        var category = dto.OtherRevenueCategoryId == 0 ? new OtherRevenueCategory() :
            await db.OtherRevenueCategories.FindAsync([dto.OtherRevenueCategoryId], ct) ?? throw new InvalidOperationException("بند الإيراد غير موجود.");
        category.Name = name; category.IsActive = dto.IsActive;
        if (dto.OtherRevenueCategoryId == 0) db.OtherRevenueCategories.Add(category);
        await db.SaveChangesAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, dto.OtherRevenueCategoryId == 0 ? "CreateRevenueCategory" : "UpdateRevenueCategory", "OtherRevenueCategory", category.OtherRevenueCategoryId.ToString(), name, ct);
        return category.OtherRevenueCategoryId;
    }

    public async Task<List<OtherRevenueTransactionDto>> GetOtherRevenueAsync(string? search = null, int? categoryId = null, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var query = db.OtherRevenueTransactions.AsNoTracking().Include(x => x.Category).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search)) { var term = search.Trim(); query = query.Where(x => x.TransactionNumber.Contains(term) || x.Description.Contains(term) || (x.PayerName != null && x.PayerName.Contains(term)) || (x.ReferenceNumber != null && x.ReferenceNumber.Contains(term))); }
        if (categoryId.HasValue) query = query.Where(x => x.CategoryId == categoryId.Value);
        if (fromDate.HasValue) query = query.Where(x => x.TransactionDate >= fromDate.Value);
        if (toDate.HasValue) query = query.Where(x => x.TransactionDate <= toDate.Value);
        return await query.OrderByDescending(x => x.TransactionDate).ThenByDescending(x => x.OtherRevenueTransactionId).Take(1000)
            .Select(x => new OtherRevenueTransactionDto { OtherRevenueTransactionId = x.OtherRevenueTransactionId, TransactionNumber = x.TransactionNumber, Description = x.Description, Amount = x.Amount, CategoryId = x.CategoryId, CategoryName = x.Category!.Name, TransactionDate = x.TransactionDate, PaymentMethod = x.PaymentMethod, PayerName = x.PayerName, ReferenceNumber = x.ReferenceNumber, Status = x.Status })
            .ToListAsync(ct);
    }

    public async Task<int> SaveOtherRevenueAsync(OtherRevenueTransactionDto dto, string? actorUserId, string? actorName, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Description) || dto.Description.Trim().Length > 300 || !SystemValidationRules.IsValidPositiveAmount(dto.Amount) || dto.CategoryId <= 0)
            throw new InvalidOperationException("الوصف والتصنيف والمبلغ الأكبر من صفر مطلوبة.");
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (!await db.OtherRevenueCategories.AnyAsync(x => x.OtherRevenueCategoryId == dto.CategoryId && x.IsActive, ct))
            throw new InvalidOperationException("تصنيف الإيراد غير موجود أو غير نشط.");
        OtherRevenueTransaction item;
        var action = "CreateOtherRevenue";
        if (dto.OtherRevenueTransactionId == 0)
        {
            item = new OtherRevenueTransaction { TransactionNumber = $"REV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..25], CreatedByUserId = actorUserId };
            db.OtherRevenueTransactions.Add(item);
        }
        else
        {
            item = await db.OtherRevenueTransactions.FindAsync([dto.OtherRevenueTransactionId], ct) ?? throw new InvalidOperationException("الإيراد غير موجود.");
            if (item.Status == "Cancelled") throw new InvalidOperationException("لا يمكن تعديل إيراد ملغى.");
            action = "UpdateOtherRevenue";
        }
        item.Description = dto.Description.Trim(); item.Amount = dto.Amount; item.CategoryId = dto.CategoryId;
        item.TransactionDate = dto.TransactionDate; item.PaymentMethod = dto.PaymentMethod.Trim();
        item.PayerName = string.IsNullOrWhiteSpace(dto.PayerName) ? null : dto.PayerName.Trim();
        item.ReferenceNumber = string.IsNullOrWhiteSpace(dto.ReferenceNumber) ? null : dto.ReferenceNumber.Trim();
        item.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, action, "OtherRevenueTransaction", item.OtherRevenueTransactionId.ToString(), $"{item.TransactionNumber}; {item.Amount:0.00}", ct);
        return item.OtherRevenueTransactionId;
    }

    public async Task CancelOtherRevenueAsync(int transactionId, string? actorUserId, string? actorName, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var item = await db.OtherRevenueTransactions.FindAsync([transactionId], ct) ?? throw new InvalidOperationException("الإيراد غير موجود.");
        if (item.Status == "Cancelled") return;
        item.Status = "Cancelled"; item.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, "CancelOtherRevenue", "OtherRevenueTransaction", transactionId.ToString(), item.TransactionNumber, ct);
    }

    public async Task<FinancialReportDto> GetFinancialReportAsync(FinancialReportRequest request, CancellationToken ct = default)
    {
        if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate > request.ToDate)
            throw new ArgumentException("تاريخ البداية يجب ألا يتجاوز تاريخ النهاية.");
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var payments = db.StudentPayments.AsNoTracking().Include(x => x.Student).ThenInclude(x => x!.Department).AsQueryable();
        if (request.FromDate.HasValue) payments = payments.Where(x => x.PaymentDate >= request.FromDate.Value);
        if (request.ToDate.HasValue) payments = payments.Where(x => x.PaymentDate <= request.ToDate.Value);
        if (request.DepartmentId.HasValue) payments = payments.Where(x => x.Student!.DeptId == request.DepartmentId.Value);
        if (request.AcademicYear.HasValue) payments = payments.Where(x => x.Student!.AcademicYear == request.AcademicYear.Value);
        var refunds = await payments.Where(x => x.PaymentStatus == "Refunded").SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
        var paidStudentRevenue = await payments.Where(x => x.PaymentStatus == "Paid").SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
        var studentRevenue = paidStudentRevenue + refunds;

        var fees = db.StudentFees.AsNoTracking().Where(x => x.FeeStatus == "Pending" || x.FeeStatus == "Partial");
        if (request.DepartmentId.HasValue) fees = fees.Where(x => x.Student!.DeptId == request.DepartmentId.Value);
        if (request.AcademicYear.HasValue) fees = fees.Where(x => x.Student!.AcademicYear == request.AcademicYear.Value);
        var outstanding = await fees.SumAsync(x => (decimal?)(x.TotalAmount - x.PaidAmount), ct) ?? 0m;

        var otherRevenue = db.OtherRevenueTransactions.AsNoTracking().Where(x => x.Status == "Paid");
        var expenses = db.InstituteExpenses.AsNoTracking().Where(x => x.Status != "Cancelled");
        if (request.FromDate.HasValue) { otherRevenue = otherRevenue.Where(x => x.TransactionDate >= request.FromDate.Value); expenses = expenses.Where(x => x.ExpenseDate >= request.FromDate.Value); }
        if (request.ToDate.HasValue) { otherRevenue = otherRevenue.Where(x => x.TransactionDate <= request.ToDate.Value); expenses = expenses.Where(x => x.ExpenseDate <= request.ToDate.Value); }
        var nonStudentRevenue = request.DepartmentId.HasValue || request.AcademicYear.HasValue ? 0m : await otherRevenue.SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
        var expenseTotal = request.DepartmentId.HasValue || request.AcademicYear.HasValue ? 0m : await expenses.SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
        var report = new FinancialReportDto
        {
            StudentRevenue = studentRevenue, OtherRevenue = nonStudentRevenue, RefundedStudentPayments = refunds,
            Expenses = expenseTotal, OutstandingStudentFees = outstanding, FromDate = request.FromDate, ToDate = request.ToDate,
            GeneratedAt = DateTime.UtcNow,
            ScopeNote = request.DepartmentId.HasValue || request.AcademicYear.HasValue
                ? "عند التصفية بالقسم أو الفرقة، تُعرض تحصيلات ومستحقات الطلاب فقط؛ فالإيرادات الأخرى والمصروفات لا تحتوي حالياً على ربط بالقسم أو الفرقة."
                : "لا تُضاف قيمة الرسوم المستحقة إلى الإيراد؛ الإيراد الطلابي محسوب من سجل الدفعات المدفوعة مرة واحدة."
        };
        var lines = new List<FinancialReportLineDto>();
        var studentByType = await payments.Where(x => x.PaymentStatus == "Paid" || x.PaymentStatus == "Refunded").GroupBy(x => x.PaymentType)
            .Select(g => new { Name = g.Key, Amount = g.Sum(x => x.Amount) }).ToListAsync(ct);
        lines.AddRange(studentByType.Select(x => new FinancialReportLineDto { Category = $"طلاب · {x.Name}", Revenue = x.Amount }));
        if (!request.DepartmentId.HasValue && !request.AcademicYear.HasValue)
        {
            var otherByCategory = await otherRevenue.Include(x => x.Category).GroupBy(x => x.Category!.Name)
                .Select(g => new { Name = g.Key, Amount = g.Sum(x => x.Amount) }).ToListAsync(ct);
            lines.AddRange(otherByCategory.Select(x => new FinancialReportLineDto { Category = $"إيرادات · {x.Name}", Revenue = x.Amount }));
            var expenseByCategory = await expenses.Include(x => x.Category).GroupBy(x => x.Category!.Name)
                .Select(g => new { Name = g.Key, Amount = g.Sum(x => x.Amount) }).ToListAsync(ct);
            lines.AddRange(expenseByCategory.Select(x => new FinancialReportLineDto { Category = $"مصروفات · {x.Name}", Expense = x.Amount }));
        }
        report.ByCategory = lines.OrderBy(x => x.Category).ToList();
        return report;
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
                ExamName = e.ExamName ?? string.Empty,
                SectionId = e.SectionId,
                DeptId = e.CourseSection != null && e.CourseSection.Course != null ? e.CourseSection.Course.DeptId : 0,
                DepartmentName = e.CourseSection != null && e.CourseSection.Course != null && e.CourseSection.Course.Department != null ? e.CourseSection.Course.Department.DeptName : "",
                AcademicYear = e.CourseSection != null && e.CourseSection.Course != null ? e.CourseSection.Course.AcademicYear : null,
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
        if (dto.ExamId == 0 && string.IsNullOrWhiteSpace(dto.ExamName))
            throw new InvalidOperationException("اسم الامتحان مطلوب.");
        if (dto.ExamName?.Length > 200) throw new InvalidOperationException("اسم الامتحان يتجاوز الحد المسموح.");
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.ExamId == 0)
        {
            var entity = new ExamResult
            {
                SectionId = dto.SectionId,
                ExamName = string.IsNullOrWhiteSpace(dto.ExamName) ? null : dto.ExamName.Trim(),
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
            entity.ExamName = string.IsNullOrWhiteSpace(dto.ExamName) ? null : dto.ExamName.Trim();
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

    public byte[] CreateGradeImportTemplate(int examId)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("الدرجات");
        sheet.Cell(1, 1).Value = "ExamId";
        sheet.Cell(1, 2).Value = examId;
        sheet.Cell(3, 1).Value = "StudentCode";
        sheet.Cell(3, 2).Value = "PracticalMark";
        sheet.Cell(3, 3).Value = "TheoreticalMark";
        sheet.Range(3, 1, 3, 3).Style.Font.Bold = true;
        sheet.Columns().AdjustToContents();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<GradeImportPreviewDto> PreviewGradeImportAsync(int examId, Stream workbookStream, CancellationToken ct = default)
    {
        using var workbook = new XLWorkbook(workbookStream);
        var sheet = workbook.Worksheet(1);
        if (!int.TryParse(sheet.Cell(1, 2).GetString(), out var workbookExamId) || workbookExamId != examId)
            throw new InvalidOperationException("ملف الدرجات لا يطابق الامتحان المحدد. نزّل القالب الخاص بهذا الامتحان.");
        if (!string.Equals(sheet.Cell(3, 1).GetString(), "StudentCode", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(sheet.Cell(3, 2).GetString(), "PracticalMark", StringComparison.OrdinalIgnoreCase) ||
            !string.Equals(sheet.Cell(3, 3).GetString(), "TheoreticalMark", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("عناوين الأعمدة غير مطابقة لقالب الدرجات.");

        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var exam = await db.ExamResults.AsNoTracking().Include(e => e.CourseSection).ThenInclude(s => s!.Course)
            .FirstOrDefaultAsync(e => e.ExamId == examId, ct) ?? throw new InvalidOperationException("الامتحان غير موجود.");
        var preview = new GradeImportPreviewDto { ExamId = examId };
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var row in sheet.RowsUsed().Where(r => r.RowNumber() >= 4))
        {
            var code = row.Cell(1).GetString().Trim();
            if (string.IsNullOrWhiteSpace(code)) continue;
            var item = new GradeImportRowDto { RowNumber = row.RowNumber(), StudentCode = code };
            if (!seen.Add(code)) item.Error = "كود الطالب مكرر داخل الملف.";
            var practical = 0m;
            var theoretical = 0m;
            if (!decimal.TryParse(row.Cell(2).GetString(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out practical) ||
                !decimal.TryParse(row.Cell(3).GetString(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out theoretical))
                item.Error = "درجتا العملي والنظري يجب أن تكونا أرقاماً.";
            item.PracticalMark = practical;
            item.TheoreticalMark = theoretical;
            if (item.IsValid && !SystemValidationRules.AreValidGradeMarks(practical, theoretical, exam.MaxMark))
                item.Error = $"مجموع الدرجات يجب أن يكون بين صفر و{exam.MaxMark}.";
            if (item.IsValid)
            {
                var student = await db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.StudentCode == code && !s.IsDeleted, ct);
                if (student is null) item.Error = "كود الطالب غير موجود أو أن سجله مؤرشف.";
                else if (student.DeptId != exam.CourseSection!.Course!.DeptId ||
                         (student.AcademicYear.HasValue && exam.CourseSection.Course.AcademicYear.HasValue && student.AcademicYear != exam.CourseSection.Course.AcademicYear))
                    item.Error = "الطالب لا يطابق القسم أو الفرقة الخاصة بالمقرر.";
                else if (!await db.StudentEnrollments.AnyAsync(e => e.StudentId == student.StudentId && e.SectionId == exam.SectionId, ct))
                    item.Error = "الطالب غير مسجل في الشعبة المرتبطة بالامتحان.";
                else
                {
                    item.StudentName = student.Name;
                    item.HasExistingGrade = await db.StudentResults.AnyAsync(r => r.ExamId == examId && r.StudentId == student.StudentId, ct);
                }
            }
            preview.Rows.Add(item);
        }
        if (preview.Rows.Count == 0) throw new InvalidOperationException("لا توجد درجات في الملف.");
        return preview;
    }

    public async Task<GradeImportBatchDto> CommitGradeImportAsync(int examId, string fileName, IReadOnlyCollection<GradeImportRowDto> rows, bool overwriteExisting, string? actorUserId = null, string? actorName = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var exam = await db.ExamResults.Include(e => e.CourseSection).ThenInclude(s => s!.Course)
            .FirstOrDefaultAsync(e => e.ExamId == examId, ct) ?? throw new InvalidOperationException("الامتحان غير موجود.");
        var batch = new GradeImportBatch
        {
            ExamId = examId,
            FileName = Path.GetFileName(fileName),
            UploadedByUserId = actorUserId,
            UploadedAt = DateTime.UtcNow,
            TotalRows = rows.Count
        };
        db.GradeImportBatches.Add(batch);
        var inserted = 0;
        var updated = 0;
        var skipped = 0;
        var failed = 0;
        foreach (var row in rows)
        {
            var record = new GradeImportBatchRow
            {
                RowNumber = row.RowNumber,
                StudentCode = row.StudentCode,
                PracticalMark = row.PracticalMark,
                TheoreticalMark = row.TheoreticalMark
            };
            batch.Rows.Add(record);
            if (!row.IsValid)
            {
                record.Status = "Failed";
                record.ErrorDetails = row.Error;
                failed++;
                continue;
            }
            var student = await db.Students.FirstOrDefaultAsync(s => s.StudentCode == row.StudentCode && !s.IsDeleted, ct);
            if (student is null || student.DeptId != exam.CourseSection!.Course!.DeptId ||
                (student.AcademicYear.HasValue && exam.CourseSection.Course.AcademicYear.HasValue && student.AcademicYear != exam.CourseSection.Course.AcademicYear) ||
                !await db.StudentEnrollments.AnyAsync(e => e.StudentId == student.StudentId && e.SectionId == exam.SectionId, ct))
                throw new InvalidOperationException($"تغيرت أهلية الطالب ذي الكود {row.StudentCode} بعد المعاينة. أعد معاينة الملف.");
            record.StudentId = student.StudentId;
            var existing = await db.StudentResults.FirstOrDefaultAsync(r => r.ExamId == examId && r.StudentId == student.StudentId, ct);
            if (existing is not null && !overwriteExisting)
            {
                record.StudentResultId = existing.ResultId;
                record.Status = "Skipped";
                record.ErrorDetails = "توجد درجة سابقة؛ لم يتم استبدالها.";
                skipped++;
                continue;
            }
            if (!SystemValidationRules.AreValidGradeMarks(row.PracticalMark, row.TheoreticalMark, exam.MaxMark))
                throw new InvalidOperationException($"الدرجة في الصف {row.RowNumber} لم تعد صالحة. أعد معاينة الملف.");
            var total = row.PracticalMark + row.TheoreticalMark;
            var (grade, status) = CalculateGradeAndStatus(exam.MaxMark == 0 ? 0 : total / exam.MaxMark * 100m);
            if (existing is null)
            {
                existing = new StudentResult { ExamId = examId, StudentId = student.StudentId };
                db.StudentResults.Add(existing);
                inserted++;
                record.Status = "Imported";
            }
            else { updated++; record.Status = "Updated"; }
            existing.PracticalMark = row.PracticalMark;
            existing.TheoreticalMark = row.TheoreticalMark;
            existing.Mark = total;
            existing.Grade = grade;
            existing.ResultStatus = status;
            record.StudentResult = existing;
        }
        batch.SuccessfulRows = inserted;
        batch.UpdatedRows = updated;
        batch.SkippedRows = skipped;
        batch.FailedRows = failed;
        batch.Status = failed == 0 && skipped == 0 ? "Completed" : "CompletedWithIssues";
        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
        await _adminService.LogAuditAsync(actorUserId, actorName, "GradeExcelImport", "GradeImportBatch", batch.GradeImportBatchId.ToString(), $"Imported {inserted}, updated {updated}, skipped {skipped}, failed {failed} rows.", ct);
        return new GradeImportBatchDto
        {
            GradeImportBatchId = batch.GradeImportBatchId,
            ExamId = exam.ExamId,
            ExamName = exam.ExamName ?? exam.CourseSection?.Course?.CourseName ?? string.Empty,
            FileName = batch.FileName,
            UploadedByUserId = actorUserId,
            UploadedByName = actorName,
            UploadedAt = batch.UploadedAt,
            TotalRows = batch.TotalRows,
            SuccessfulRows = batch.SuccessfulRows,
            FailedRows = batch.FailedRows,
            SkippedRows = batch.SkippedRows,
            UpdatedRows = batch.UpdatedRows,
            Status = batch.Status
        };
    }

    public async Task<List<GradeImportBatchDto>> GetGradeImportBatchesAsync(string? search = null, int? examId = null, DateOnly? fromDate = null, DateOnly? toDate = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.GradeImportBatches.AsNoTracking().Include(b => b.Exam)!.ThenInclude(e => e!.CourseSection)!.ThenInclude(s => s!.Course)
            .AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            q = q.Where(b => b.FileName.Contains(term)
                || (b.UploadedByUserId != null && b.UploadedByUserId.Contains(term))
                || db.Users.Any(u => u.Id == b.UploadedByUserId && u.FullName.Contains(term)));
        }
        if (examId.HasValue) q = q.Where(b => b.ExamId == examId.Value);
        if (fromDate.HasValue) q = q.Where(b => b.UploadedAt >= fromDate.Value.ToDateTime(TimeOnly.MinValue));
        if (toDate.HasValue) q = q.Where(b => b.UploadedAt < toDate.Value.AddDays(1).ToDateTime(TimeOnly.MinValue));
        return await q.OrderByDescending(b => b.UploadedAt).Select(b => new GradeImportBatchDto
        {
            GradeImportBatchId = b.GradeImportBatchId,
            ExamId = b.ExamId,
            ExamName = b.Exam!.ExamName ?? b.Exam.CourseSection!.Course!.CourseName,
            FileName = b.FileName,
            UploadedByUserId = b.UploadedByUserId,
            UploadedByName = db.Users.Where(u => u.Id == b.UploadedByUserId).Select(u => u.FullName).FirstOrDefault(),
            UploadedAt = b.UploadedAt,
            TotalRows = b.TotalRows,
            SuccessfulRows = b.SuccessfulRows,
            FailedRows = b.FailedRows,
            SkippedRows = b.SkippedRows,
            UpdatedRows = b.UpdatedRows,
            Status = b.Status
        }).ToListAsync(ct);
    }

    public async Task<List<GradeImportBatchRowDto>> GetGradeImportBatchRowsAsync(int batchId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.GradeImportBatchRows.AsNoTracking().Where(r => r.GradeImportBatchId == batchId)
            .OrderBy(r => r.RowNumber).Select(r => new GradeImportBatchRowDto
            {
                RowNumber = r.RowNumber,
                StudentCode = r.StudentCode,
                StudentName = r.Student != null ? r.Student.Name : null,
                PracticalMark = r.PracticalMark,
                TheoreticalMark = r.TheoreticalMark,
                Status = r.Status,
                ErrorDetails = r.ErrorDetails
            }).ToListAsync(ct);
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
