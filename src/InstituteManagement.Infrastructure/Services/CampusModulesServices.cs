using InstituteManagement.Application.DTOs;
using InstituteManagement.Application.Interfaces;
using InstituteManagement.Domain.Entities;
using InstituteManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace InstituteManagement.Infrastructure.Services;

public class LibraryService : ILibraryService
{
    private readonly IDbContextFactory<InstituteDbContext> _dbFactory;

    public LibraryService(IDbContextFactory<InstituteDbContext> dbFactory) => _dbFactory = dbFactory;

    public async Task<List<BookDto>> GetBooksAsync(string? search = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Books.AsNoTracking().Include(b => b.Library).Where(b => !b.IsDeleted);
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(b => b.Title.Contains(search) || (b.Author != null && b.Author.Contains(search)) || (b.Isbn != null && b.Isbn.Contains(search)));

        return await q.OrderBy(b => b.Title)
            .Select(b => new BookDto
            {
                BookId = b.BookId,
                LibraryId = b.LibraryId,
                LibraryName = b.Library != null ? b.Library.LibraryName : "",
                Isbn = b.Isbn,
                Title = b.Title,
                Author = b.Author,
                Publisher = b.Publisher,
                PublicationYear = b.PublicationYear,
                Category = b.Category,
                TotalCopies = b.Copies.Count,
                AvailableCopies = b.Copies.Count(c => c.CopyStatus == "Available")
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveBookAsync(BookDto dto, int initialCopies = 1, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var libId = dto.LibraryId > 0 ? dto.LibraryId : await db.Libraries.OrderBy(l => l.LibraryId).Select(l => l.LibraryId).FirstAsync(ct);

        if (dto.BookId == 0)
        {
            var book = new Book
            {
                LibraryId = libId,
                Isbn = string.IsNullOrWhiteSpace(dto.Isbn) ? null : dto.Isbn.Trim(),
                Title = dto.Title.Trim(),
                Author = dto.Author,
                Publisher = dto.Publisher,
                PublicationYear = dto.PublicationYear,
                Category = dto.Category
            };
            for (int i = 0; i < Math.Max(0, initialCopies); i++)
            {
                book.Copies.Add(new BookCopy
                {
                    ShelfNumber = $"A-{(i + 1):00}",
                    Barcode = $"BK-{DateTime.UtcNow:yyMMdd}-{Random.Shared.Next(1000, 9999)}",
                    CopyStatus = "Available"
                });
            }
            db.Books.Add(book);
            await db.SaveChangesAsync(ct);
            return book.BookId;
        }
        else
        {
            var book = await db.Books.FindAsync(new object[] { dto.BookId }, ct) ?? throw new InvalidOperationException();
            book.Title = dto.Title.Trim();
            book.Isbn = string.IsNullOrWhiteSpace(dto.Isbn) ? null : dto.Isbn.Trim();
            book.Author = dto.Author;
            book.Publisher = dto.Publisher;
            book.PublicationYear = dto.PublicationYear;
            book.Category = dto.Category;
            await db.SaveChangesAsync(ct);
            return book.BookId;
        }
    }

    public async Task ArchiveBookAsync(int bookId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.BookCopies.AnyAsync(c => c.BookId == bookId && c.CopyStatus == "Borrowed", ct))
            throw new InvalidOperationException("لا يمكن أرشفة كتاب لديه نسخ مستعارة حالياً.");

        var book = await db.Books.FindAsync(new object[] { bookId }, ct);
        if (book is null) return;
        book.IsDeleted = true;
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<BookCopyDto>> GetCopiesAsync(int? bookId = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.BookCopies.AsNoTracking().Include(c => c.Book).AsQueryable();
        if (bookId.HasValue) q = q.Where(c => c.BookId == bookId.Value);

        return await q.OrderBy(c => c.CopyId)
            .Select(c => new BookCopyDto
            {
                CopyId = c.CopyId,
                BookId = c.BookId,
                BookTitle = c.Book != null ? c.Book.Title : "",
                ShelfNumber = c.ShelfNumber,
                Barcode = c.Barcode,
                CopyStatus = c.CopyStatus
            })
            .ToListAsync(ct);
    }

    public async Task<int> AddCopyAsync(int bookId, string shelfNumber, string? barcode, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var copy = new BookCopy
        {
            BookId = bookId,
            ShelfNumber = shelfNumber,
            Barcode = string.IsNullOrWhiteSpace(barcode) ? $"BK-{Random.Shared.Next(10000, 99999)}" : barcode,
            CopyStatus = "Available"
        };
        db.BookCopies.Add(copy);
        await db.SaveChangesAsync(ct);
        return copy.CopyId;
    }

    public async Task<List<BorrowingDto>> GetBorrowingsAsync(bool overdueOnly = false, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var today = DateOnly.FromDateTime(DateTime.Today);
        var q = db.StudentBorrowings.AsNoTracking()
            .Include(b => b.Student)
            .Include(b => b.BookCopy)!.ThenInclude(c => c!.Book)
            .AsQueryable();

        if (overdueOnly)
            q = q.Where(b => b.ReturnDate == null && b.DueDate < today);

        return await q.OrderByDescending(b => b.BorrowId)
            .Select(b => new BorrowingDto
            {
                BorrowId = b.BorrowId,
                StudentId = b.StudentId,
                StudentCode = b.Student != null ? b.Student.StudentCode : "",
                StudentName = b.Student != null ? b.Student.Name : "",
                CopyId = b.CopyId,
                BookTitle = b.BookCopy != null && b.BookCopy.Book != null ? b.BookCopy.Book.Title : "",
                BorrowDate = b.BorrowDate,
                DueDate = b.DueDate,
                ReturnDate = b.ReturnDate,
                BorrowStatus = b.BorrowStatus
            })
            .ToListAsync(ct);
    }

    public async Task<int> BorrowBookAsync(int studentId, int copyId, DateOnly dueDate, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var copy = await db.BookCopies.FindAsync(new object[] { copyId }, ct)
            ?? throw new InvalidOperationException("نسخة الكتاب غير موجودة.");
        if (copy.CopyStatus != "Available")
            throw new InvalidOperationException("هذه النسخة غير متاحة للاستعارة حالياً.");

        copy.CopyStatus = "Borrowed";
        var borrow = new StudentBorrowing
        {
            StudentId = studentId,
            CopyId = copyId,
            BorrowDate = DateOnly.FromDateTime(DateTime.Today),
            DueDate = dueDate,
            BorrowStatus = "Borrowed"
        };
        db.StudentBorrowings.Add(borrow);
        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
        return borrow.BorrowId;
    }

    public async Task ReturnBookAsync(int borrowId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        await using var tx = await db.Database.BeginTransactionAsync(ct);

        var borrow = await db.StudentBorrowings.Include(b => b.BookCopy).OrderBy(b => b.BorrowId).FirstOrDefaultAsync(b => b.BorrowId == borrowId, ct);
        if (borrow is null || borrow.ReturnDate is not null) return;

        borrow.ReturnDate = DateOnly.FromDateTime(DateTime.Today);
        borrow.BorrowStatus = "Returned";
        if (borrow.BookCopy is not null)
            borrow.BookCopy.CopyStatus = "Available";

        await db.SaveChangesAsync(ct);
        await tx.CommitAsync(ct);
    }
}

public class LaboratoryService : ILaboratoryService
{
    private readonly IDbContextFactory<InstituteDbContext> _dbFactory;

    public LaboratoryService(IDbContextFactory<InstituteDbContext> dbFactory) => _dbFactory = dbFactory;

    public async Task<List<LaboratoryDto>> GetLaboratoriesAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Laboratories.AsNoTracking()
            .Include(l => l.Room)
            .Include(l => l.Department)
            .OrderBy(l => l.LabName)
            .Select(l => new LaboratoryDto
            {
                LabId = l.LabId,
                RoomId = l.RoomId,
                RoomNumber = l.Room != null ? l.Room.RoomNumber : "",
                DeptId = l.DeptId,
                DeptName = l.Department != null ? l.Department.DeptName : null,
                LabName = l.LabName,
                LabType = l.LabType,
                EquipmentCount = l.Equipment.Count,
                NeedsMaintenanceCount = l.Equipment.Count(e => e.EquipmentCondition == "Needs Maintenance" || e.EquipmentCondition == "Damaged")
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveLaboratoryAsync(LaboratoryDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.LabId == 0)
        {
            var lab = new Laboratory
            {
                RoomId = dto.RoomId,
                DeptId = dto.DeptId,
                LabName = dto.LabName.Trim(),
                LabType = dto.LabType
            };
            db.Laboratories.Add(lab);
            await db.SaveChangesAsync(ct);
            return lab.LabId;
        }
        else
        {
            var lab = await db.Laboratories.FindAsync(new object[] { dto.LabId }, ct) ?? throw new InvalidOperationException();
            lab.DeptId = dto.DeptId;
            lab.LabName = dto.LabName.Trim();
            lab.LabType = dto.LabType;
            await db.SaveChangesAsync(ct);
            return lab.LabId;
        }
    }

    public async Task<List<EquipmentDto>> GetEquipmentAsync(int? labId = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Equipment.AsNoTracking().Include(e => e.Laboratory).AsQueryable();
        if (labId.HasValue) q = q.Where(e => e.LabId == labId.Value);

        return await q.OrderBy(e => e.EquipmentName)
            .Select(e => new EquipmentDto
            {
                EquipmentId = e.EquipmentId,
                LabId = e.LabId,
                LabName = e.Laboratory != null ? e.Laboratory.LabName : "",
                EquipmentName = e.EquipmentName,
                EquipmentType = e.EquipmentType,
                SerialNumber = e.SerialNumber,
                EquipmentCondition = e.EquipmentCondition,
                PurchaseDate = e.PurchaseDate,
                LastMaintenanceDate = e.LastMaintenanceDate
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveEquipmentAsync(EquipmentDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.EquipmentId == 0)
        {
            var eq = new Equipment
            {
                LabId = dto.LabId,
                EquipmentName = dto.EquipmentName.Trim(),
                EquipmentType = dto.EquipmentType,
                SerialNumber = dto.SerialNumber,
                EquipmentCondition = dto.EquipmentCondition,
                PurchaseDate = dto.PurchaseDate,
                LastMaintenanceDate = dto.LastMaintenanceDate
            };
            db.Equipment.Add(eq);
            await db.SaveChangesAsync(ct);
            return eq.EquipmentId;
        }
        else
        {
            var eq = await db.Equipment.FindAsync(new object[] { dto.EquipmentId }, ct) ?? throw new InvalidOperationException();
            eq.LabId = dto.LabId;
            eq.EquipmentName = dto.EquipmentName.Trim();
            eq.EquipmentType = dto.EquipmentType;
            eq.SerialNumber = dto.SerialNumber;
            eq.EquipmentCondition = dto.EquipmentCondition;
            eq.PurchaseDate = dto.PurchaseDate;
            eq.LastMaintenanceDate = dto.LastMaintenanceDate;
            await db.SaveChangesAsync(ct);
            return eq.EquipmentId;
        }
    }

    public async Task<List<MaintenanceRequestDto>> GetMaintenanceRequestsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.MaintenanceRequests.AsNoTracking()
            .Include(m => m.Equipment)
            .Include(m => m.Room)
            .OrderByDescending(m => m.RequestedDate)
            .Select(m => new MaintenanceRequestDto
            {
                RequestId = m.RequestId,
                EquipmentId = m.EquipmentId,
                EquipmentName = m.Equipment != null ? m.Equipment.EquipmentName : null,
                RoomId = m.RoomId,
                RoomNumber = m.Room != null ? m.Room.RoomNumber : null,
                Title = m.Title,
                Description = m.Description,
                Priority = m.Priority,
                Status = m.Status,
                RequestedDate = m.RequestedDate,
                ResolvedDate = m.ResolvedDate
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveMaintenanceRequestAsync(MaintenanceRequestDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.RequestId == 0)
        {
            var entity = new MaintenanceRequest
            {
                EquipmentId = dto.EquipmentId,
                RoomId = dto.RoomId,
                Title = dto.Title.Trim(),
                Description = dto.Description,
                Priority = dto.Priority,
                Status = dto.Status,
                RequestedDate = DateTime.UtcNow
            };
            db.MaintenanceRequests.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.RequestId;
        }
        else
        {
            var entity = await db.MaintenanceRequests.FindAsync(new object[] { dto.RequestId }, ct) ?? throw new InvalidOperationException();
            entity.Status = dto.Status;
            entity.Priority = dto.Priority;
            entity.Description = dto.Description;
            if (dto.Status == "Resolved") entity.ResolvedDate = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return entity.RequestId;
        }
    }

    public async Task DeleteLaboratoryAsync(int labId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.Equipment.AnyAsync(e => e.LabId == labId, ct))
            throw new InvalidOperationException("لا يمكن حذف المعمل لوجود أجهزة مسجلة به.");

        var entity = await db.Laboratories.FindAsync(new object[] { labId }, ct);
        if (entity is null) return;
        db.Laboratories.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteEquipmentAsync(int equipmentId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.MaintenanceRequests.AnyAsync(m => m.EquipmentId == equipmentId, ct))
            throw new InvalidOperationException("لا يمكن حذف الجهاز لوجود طلبات صيانة مرتبطة به.");

        var entity = await db.Equipment.FindAsync(new object[] { equipmentId }, ct);
        if (entity is null) return;
        db.Equipment.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteMaintenanceRequestAsync(int requestId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.MaintenanceRequests.FindAsync(new object[] { requestId }, ct);
        if (entity is null) return;
        db.MaintenanceRequests.Remove(entity);
        await db.SaveChangesAsync(ct);
    }
}

public class SecurityService : ISecurityService
{
    private readonly IDbContextFactory<InstituteDbContext> _dbFactory;

    public SecurityService(IDbContextFactory<InstituteDbContext> dbFactory) => _dbFactory = dbFactory;

    public async Task<List<SecurityStaffDto>> GetSecurityStaffAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.SecurityStaff.AsNoTracking()
            .OrderBy(s => s.Name)
            .Select(s => new SecurityStaffDto
            {
                SecurityId = s.SecurityId,
                Name = s.Name,
                Phone = s.Phone,
                Email = s.Email,
                Salary = s.Salary,
                HireDate = s.HireDate,
                Shift = s.Shift,
                AssignedGate = s.AssignedGate,
                EmploymentStatus = s.EmploymentStatus
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveSecurityStaffAsync(SecurityStaffDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var instId = await db.Institutes.OrderBy(i => i.InstituteId).Select(i => i.InstituteId).FirstAsync(ct);
        if (dto.SecurityId == 0)
        {
            var entity = new SecurityStaff
            {
                InstituteId = instId,
                Name = dto.Name.Trim(),
                Phone = dto.Phone,
                Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
                Salary = dto.Salary,
                HireDate = dto.HireDate,
                Shift = dto.Shift,
                AssignedGate = dto.AssignedGate,
                EmploymentStatus = dto.EmploymentStatus
            };
            db.SecurityStaff.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.SecurityId;
        }
        else
        {
            var entity = await db.SecurityStaff.FindAsync(new object[] { dto.SecurityId }, ct) ?? throw new InvalidOperationException();
            entity.Name = dto.Name.Trim();
            entity.Phone = dto.Phone;
            entity.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
            entity.Salary = dto.Salary;
            entity.Shift = dto.Shift;
            entity.AssignedGate = dto.AssignedGate;
            entity.EmploymentStatus = dto.EmploymentStatus;
            await db.SaveChangesAsync(ct);
            return entity.SecurityId;
        }
    }

    public async Task DeleteSecurityStaffAsync(int securityId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.SecurityStaff.FindAsync(new object[] { securityId }, ct);
        if (entity is null) return;
        db.SecurityStaff.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteIncidentAsync(int incidentId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.SecurityIncidents.FindAsync(new object[] { incidentId }, ct);
        if (entity is null) return;
        db.SecurityIncidents.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<SecurityIncidentDto>> GetIncidentsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.SecurityIncidents.AsNoTracking()
            .Include(i => i.SecurityStaff)
            .OrderByDescending(i => i.IncidentDate)
            .Select(i => new SecurityIncidentDto
            {
                IncidentId = i.IncidentId,
                SecurityId = i.SecurityId,
                SecurityStaffName = i.SecurityStaff != null ? i.SecurityStaff.Name : null,
                Title = i.Title,
                Severity = i.Severity,
                Location = i.Location,
                IncidentDate = i.IncidentDate,
                Description = i.Description,
                ResolutionStatus = i.ResolutionStatus
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveIncidentAsync(SecurityIncidentDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.IncidentId == 0)
        {
            var entity = new SecurityIncident
            {
                SecurityId = dto.SecurityId,
                Title = dto.Title.Trim(),
                Severity = dto.Severity,
                Location = dto.Location,
                IncidentDate = dto.IncidentDate,
                Description = dto.Description,
                ResolutionStatus = dto.ResolutionStatus
            };
            db.SecurityIncidents.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.IncidentId;
        }
        else
        {
            var entity = await db.SecurityIncidents.FindAsync(new object[] { dto.IncidentId }, ct) ?? throw new InvalidOperationException();
            entity.Title = dto.Title.Trim();
            entity.Severity = dto.Severity;
            entity.Location = dto.Location;
            entity.Description = dto.Description;
            entity.ResolutionStatus = dto.ResolutionStatus;
            await db.SaveChangesAsync(ct);
            return entity.IncidentId;
        }
    }

    public async Task<List<VisitorLogDto>> GetVisitorLogsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.VisitorLogs.AsNoTracking()
            .OrderByDescending(v => v.CheckIn)
            .Select(v => new VisitorLogDto
            {
                VisitorId = v.VisitorId,
                VisitorName = v.VisitorName,
                NationalId = v.NationalId,
                Phone = v.Phone,
                Purpose = v.Purpose,
                VisitedDepartment = v.VisitedDepartment,
                CheckIn = v.CheckIn,
                CheckOut = v.CheckOut,
                RecordedBySecurityId = v.RecordedBySecurityId
            })
            .ToListAsync(ct);
    }

    public async Task<int> CheckInVisitorAsync(VisitorLogDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = new VisitorLog
        {
            VisitorName = dto.VisitorName.Trim(),
            NationalId = dto.NationalId,
            Phone = dto.Phone,
            Purpose = dto.Purpose.Trim(),
            VisitedDepartment = dto.VisitedDepartment,
            CheckIn = DateTime.UtcNow,
            RecordedBySecurityId = dto.RecordedBySecurityId
        };
        db.VisitorLogs.Add(entity);
        await db.SaveChangesAsync(ct);
        return entity.VisitorId;
    }

    public async Task CheckOutVisitorAsync(int visitorId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var v = await db.VisitorLogs.FindAsync(new object[] { visitorId }, ct);
        if (v is not null && v.CheckOut is null)
        {
            v.CheckOut = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
        }
    }
}

public class CampusOperationsService : ICampusOperationsService
{
    private readonly IDbContextFactory<InstituteDbContext> _dbFactory;

    public CampusOperationsService(IDbContextFactory<InstituteDbContext> dbFactory) => _dbFactory = dbFactory;

    public async Task<List<PublicAnnouncementDto>> GetAnnouncementsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.PublicAnnouncements.AsNoTracking()
            .OrderByDescending(a => a.CreatedAt)
            .Select(a => new PublicAnnouncementDto
            {
                AnnouncementId = a.AnnouncementId,
                Title = a.Title,
                Content = a.Content,
                Category = a.Category,
                TargetAudience = a.TargetAudience,
                EventDate = a.EventDate,
                PartnerOrganization = a.PartnerOrganization,
                IsPublished = a.IsPublished,
                CreatedAt = a.CreatedAt
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveAnnouncementAsync(PublicAnnouncementDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.AnnouncementId == 0)
        {
            var entity = new PublicAnnouncement
            {
                Title = dto.Title.Trim(),
                Content = dto.Content,
                Category = dto.Category,
                TargetAudience = dto.TargetAudience,
                EventDate = dto.EventDate,
                PartnerOrganization = dto.PartnerOrganization,
                IsPublished = dto.IsPublished
            };
            db.PublicAnnouncements.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.AnnouncementId;
        }
        else
        {
            var entity = await db.PublicAnnouncements.FindAsync(new object[] { dto.AnnouncementId }, ct) ?? throw new InvalidOperationException();
            entity.Title = dto.Title.Trim();
            entity.Content = dto.Content;
            entity.Category = dto.Category;
            entity.TargetAudience = dto.TargetAudience;
            entity.EventDate = dto.EventDate;
            entity.PartnerOrganization = dto.PartnerOrganization;
            entity.IsPublished = dto.IsPublished;
            await db.SaveChangesAsync(ct);
            return entity.AnnouncementId;
        }
    }

    public async Task<List<MarketingCampaignDto>> GetCampaignsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.MarketingCampaigns.AsNoTracking()
            .OrderByDescending(c => c.StartDate)
            .Select(c => new MarketingCampaignDto
            {
                CampaignId = c.CampaignId,
                CampaignName = c.CampaignName,
                Channel = c.Channel,
                Budget = c.Budget,
                LeadsCount = c.LeadsCount,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Status = c.Status,
                Notes = c.Notes
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveCampaignAsync(MarketingCampaignDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.CampaignId == 0)
        {
            var entity = new MarketingCampaign
            {
                CampaignName = dto.CampaignName.Trim(),
                Channel = dto.Channel,
                Budget = dto.Budget,
                LeadsCount = dto.LeadsCount,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status = dto.Status,
                Notes = dto.Notes
            };
            db.MarketingCampaigns.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.CampaignId;
        }
        else
        {
            var entity = await db.MarketingCampaigns.FindAsync(new object[] { dto.CampaignId }, ct) ?? throw new InvalidOperationException();
            entity.CampaignName = dto.CampaignName.Trim();
            entity.Channel = dto.Channel;
            entity.Budget = dto.Budget;
            entity.LeadsCount = dto.LeadsCount;
            entity.StartDate = dto.StartDate;
            entity.EndDate = dto.EndDate;
            entity.Status = dto.Status;
            entity.Notes = dto.Notes;
            await db.SaveChangesAsync(ct);
            return entity.CampaignId;
        }
    }

    public async Task<List<YouthActivityDto>> GetYouthActivitiesAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.YouthActivities.AsNoTracking()
            .OrderByDescending(a => a.ActivityDate)
            .Select(a => new YouthActivityDto
            {
                ActivityId = a.ActivityId,
                ActivityName = a.ActivityName,
                ActivityType = a.ActivityType,
                ActivityDate = a.ActivityDate,
                Location = a.Location,
                SupervisorName = a.SupervisorName,
                MaxParticipants = a.MaxParticipants,
                Status = a.Status,
                RegisteredCount = a.Registrations.Count
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveYouthActivityAsync(YouthActivityDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.ActivityId == 0)
        {
            var entity = new YouthActivity
            {
                ActivityName = dto.ActivityName.Trim(),
                ActivityType = dto.ActivityType,
                ActivityDate = dto.ActivityDate,
                Location = dto.Location,
                SupervisorName = dto.SupervisorName,
                MaxParticipants = dto.MaxParticipants,
                Status = dto.Status
            };
            db.YouthActivities.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.ActivityId;
        }
        else
        {
            var entity = await db.YouthActivities.FindAsync(new object[] { dto.ActivityId }, ct) ?? throw new InvalidOperationException();
            entity.ActivityName = dto.ActivityName.Trim();
            entity.ActivityType = dto.ActivityType;
            entity.ActivityDate = dto.ActivityDate;
            entity.Location = dto.Location;
            entity.SupervisorName = dto.SupervisorName;
            entity.MaxParticipants = dto.MaxParticipants;
            entity.Status = dto.Status;
            await db.SaveChangesAsync(ct);
            return entity.ActivityId;
        }
    }

    public async Task<List<ActivityRegistrationDto>> GetActivityRegistrationsAsync(int? activityId = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.ActivityRegistrations.AsNoTracking()
            .Include(r => r.Activity)
            .Include(r => r.Student)
            .AsQueryable();
        if (activityId.HasValue) q = q.Where(r => r.ActivityId == activityId.Value);

        return await q.OrderByDescending(r => r.RegistrationId)
            .Select(r => new ActivityRegistrationDto
            {
                RegistrationId = r.RegistrationId,
                ActivityId = r.ActivityId,
                ActivityName = r.Activity != null ? r.Activity.ActivityName : "",
                StudentId = r.StudentId,
                StudentCode = r.Student != null ? r.Student.StudentCode : "",
                StudentName = r.Student != null ? r.Student.Name : "",
                RegistrationDate = r.RegistrationDate,
                AttendanceStatus = r.AttendanceStatus,
                AwardOrNotes = r.AwardOrNotes
            })
            .ToListAsync(ct);
    }

    public async Task RegisterStudentForActivityAsync(int activityId, int studentId, string? notes, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.ActivityRegistrations.AnyAsync(r => r.ActivityId == activityId && r.StudentId == studentId, ct))
            return;

        db.ActivityRegistrations.Add(new ActivityRegistration
        {
            ActivityId = activityId,
            StudentId = studentId,
            RegistrationDate = DateOnly.FromDateTime(DateTime.Today),
            AttendanceStatus = "Registered",
            AwardOrNotes = notes
        });
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<SupportTicketDto>> GetSupportTicketsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.SupportTickets.AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Select(t => new SupportTicketDto
            {
                TicketId = t.TicketId,
                TicketCode = t.TicketCode,
                Title = t.Title,
                Category = t.Category,
                Priority = t.Priority,
                Status = t.Status,
                DepartmentName = t.DepartmentName,
                RequesterName = t.RequesterName,
                Description = t.Description,
                CreatedAt = t.CreatedAt,
                ResolvedAt = t.ResolvedAt
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveSupportTicketAsync(SupportTicketDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.TicketId == 0)
        {
            var entity = new SupportTicket
            {
                TicketCode = string.IsNullOrWhiteSpace(dto.TicketCode) ? $"IT-{Random.Shared.Next(1000, 9999)}" : dto.TicketCode,
                Title = dto.Title.Trim(),
                Category = dto.Category,
                Priority = dto.Priority,
                Status = dto.Status,
                DepartmentName = dto.DepartmentName,
                RequesterName = dto.RequesterName,
                Description = dto.Description
            };
            db.SupportTickets.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.TicketId;
        }
        else
        {
            var entity = await db.SupportTickets.FindAsync(new object[] { dto.TicketId }, ct) ?? throw new InvalidOperationException();
            entity.Status = dto.Status;
            entity.Priority = dto.Priority;
            entity.Description = dto.Description;
            if (dto.Status == "Resolved" || dto.Status == "Closed") entity.ResolvedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(ct);
            return entity.TicketId;
        }
    }

    public async Task<List<ItAssetDto>> GetItAssetsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.ItAssets.AsNoTracking()
            .OrderBy(a => a.AssetName)
            .Select(a => new ItAssetDto
            {
                AssetId = a.AssetId,
                AssetName = a.AssetName,
                AssetType = a.AssetType,
                SerialNumber = a.SerialNumber,
                AssignedLocation = a.AssignedLocation,
                Status = a.Status,
                PurchaseDate = a.PurchaseDate
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveItAssetAsync(ItAssetDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var itId = await db.ItDepartments.OrderBy(i => i.ItId).Select(i => (int?)i.ItId).FirstOrDefaultAsync(ct);
        if (dto.AssetId == 0)
        {
            var entity = new ItAsset
            {
                ItId = itId,
                AssetName = dto.AssetName.Trim(),
                AssetType = dto.AssetType,
                SerialNumber = dto.SerialNumber,
                AssignedLocation = dto.AssignedLocation,
                Status = dto.Status,
                PurchaseDate = dto.PurchaseDate
            };
            db.ItAssets.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.AssetId;
        }
        else
        {
            var entity = await db.ItAssets.FindAsync(new object[] { dto.AssetId }, ct) ?? throw new InvalidOperationException();
            entity.AssetName = dto.AssetName.Trim();
            entity.AssetType = dto.AssetType;
            entity.SerialNumber = dto.SerialNumber;
            entity.AssignedLocation = dto.AssignedLocation;
            entity.Status = dto.Status;
            await db.SaveChangesAsync(ct);
            return entity.AssetId;
        }
    }

    public async Task DeleteAnnouncementAsync(int announcementId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.PublicAnnouncements.FindAsync(new object[] { announcementId }, ct);
        if (entity is null) return;
        db.PublicAnnouncements.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteCampaignAsync(int campaignId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.MarketingCampaigns.FindAsync(new object[] { campaignId }, ct);
        if (entity is null) return;
        db.MarketingCampaigns.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteYouthActivityAsync(int activityId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (await db.ActivityRegistrations.AnyAsync(r => r.ActivityId == activityId, ct))
            throw new InvalidOperationException("لا يمكن حذف نشاط مسجل به طلاب.");

        var entity = await db.YouthActivities.FindAsync(new object[] { activityId }, ct);
        if (entity is null) return;
        db.YouthActivities.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteSupportTicketAsync(int ticketId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.SupportTickets.FindAsync(new object[] { ticketId }, ct);
        if (entity is null) return;
        db.SupportTickets.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteItAssetAsync(int assetId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.ItAssets.FindAsync(new object[] { assetId }, ct);
        if (entity is null) return;
        db.ItAssets.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteProductAsync(int productId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.Products.FindAsync(new object[] { productId }, ct);
        if (entity is null) return;
        db.Products.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteDepartmentEmployeeAsync(int employeeId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.DepartmentEmployees.FindAsync(new object[] { employeeId }, ct);
        if (entity is null) return;
        db.DepartmentEmployees.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<CleaningStaffDto>> GetCleaningStaffAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.CleaningStaff.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CleaningStaffDto
            {
                CleaningId = c.CleaningId,
                Name = c.Name,
                Phone = c.Phone,
                Email = c.Email,
                Salary = c.Salary,
                HireDate = c.HireDate,
                EmploymentStatus = c.EmploymentStatus
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveCleaningStaffAsync(CleaningStaffDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var instId = await db.Institutes.OrderBy(i => i.InstituteId).Select(i => i.InstituteId).FirstAsync(ct);
        if (dto.CleaningId == 0)
        {
            var entity = new CleaningStaff
            {
                InstituteId = instId,
                Name = dto.Name.Trim(),
                Phone = dto.Phone,
                Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
                Salary = dto.Salary,
                HireDate = dto.HireDate ?? DateOnly.FromDateTime(DateTime.Today),
                EmploymentStatus = dto.EmploymentStatus
            };
            db.CleaningStaff.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.CleaningId;
        }
        else
        {
            var entity = await db.CleaningStaff.FindAsync(new object[] { dto.CleaningId }, ct) ?? throw new InvalidOperationException();
            entity.Name = dto.Name.Trim();
            entity.Phone = dto.Phone;
            entity.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();
            entity.Salary = dto.Salary;
            entity.HireDate = dto.HireDate;
            entity.EmploymentStatus = dto.EmploymentStatus;
            await db.SaveChangesAsync(ct);
            return entity.CleaningId;
        }
    }

    public async Task DeleteCleaningStaffAsync(int cleaningId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.CleaningStaff.FindAsync(new object[] { cleaningId }, ct);
        if (entity is null) return;
        db.CleaningStaff.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<AlumniAffairsDto>> GetAlumniAffairsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.AlumniAffairs.AsNoTracking()
            .Include(a => a.Administration)
            .OrderBy(a => a.AlumniId)
            .Select(a => new AlumniAffairsDto
            {
                AlumniId = a.AlumniId,
                AdministrationId = a.AdministrationId,
                AdministrationName = a.Administration != null ? a.Administration.AdministrationName : "",
                DepartmentName = a.DepartmentName,
                Phone = a.Phone,
                Email = a.Email
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveAlumniAffairsAsync(AlumniAffairsDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.AlumniId == 0)
        {
            var entity = new AlumniAffairs
            {
                AdministrationId = dto.AdministrationId,
                DepartmentName = dto.DepartmentName.Trim(),
                Phone = dto.Phone,
                Email = dto.Email
            };
            db.AlumniAffairs.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.AlumniId;
        }
        else
        {
            var entity = await db.AlumniAffairs.FindAsync(new object[] { dto.AlumniId }, ct) ?? throw new InvalidOperationException();
            entity.AdministrationId = dto.AdministrationId;
            entity.DepartmentName = dto.DepartmentName.Trim();
            entity.Phone = dto.Phone;
            entity.Email = dto.Email;
            await db.SaveChangesAsync(ct);
            return entity.AlumniId;
        }
    }

    public async Task DeleteAlumniAffairsAsync(int alumniId, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var entity = await db.AlumniAffairs.FindAsync(new object[] { alumniId }, ct);
        if (entity is null) return;
        db.AlumniAffairs.Remove(entity);
        await db.SaveChangesAsync(ct);
    }

    public async Task<List<CafeteriaDto>> GetCafeteriasAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Cafeterias.AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CafeteriaDto
            {
                CafeteriaId = c.CafeteriaId,
                Name = c.Name,
                Location = c.Location,
                Phone = c.Phone,
                Email = c.Email,
                ProductsCount = c.Products.Count
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveCafeteriaAsync(CafeteriaDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var instId = await db.Institutes.OrderBy(i => i.InstituteId).Select(i => i.InstituteId).FirstAsync(ct);
        if (dto.CafeteriaId == 0)
        {
            var entity = new Cafeteria
            {
                InstituteId = instId,
                Name = dto.Name.Trim(),
                Location = dto.Location,
                Phone = dto.Phone,
                Email = dto.Email
            };
            db.Cafeterias.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.CafeteriaId;
        }
        else
        {
            var entity = await db.Cafeterias.FindAsync(new object[] { dto.CafeteriaId }, ct) ?? throw new InvalidOperationException();
            entity.Name = dto.Name.Trim();
            entity.Location = dto.Location;
            entity.Phone = dto.Phone;
            entity.Email = dto.Email;
            await db.SaveChangesAsync(ct);
            return entity.CafeteriaId;
        }
    }

    public async Task<List<ProductDto>> GetProductsAsync(int? cafeteriaId = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.Products.AsNoTracking().Include(p => p.Cafeteria).AsQueryable();
        if (cafeteriaId.HasValue) q = q.Where(p => p.CafeteriaId == cafeteriaId.Value);

        return await q.OrderBy(p => p.ProductName)
            .Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                CafeteriaId = p.CafeteriaId,
                CafeteriaName = p.Cafeteria != null ? p.Cafeteria.Name : "",
                ProductName = p.ProductName,
                Category = p.Category,
                Price = p.Price,
                AvailabilityStatus = p.AvailabilityStatus
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveProductAsync(ProductDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.ProductId == 0)
        {
            var entity = new Product
            {
                CafeteriaId = dto.CafeteriaId,
                ProductName = dto.ProductName.Trim(),
                Category = dto.Category,
                Price = dto.Price,
                AvailabilityStatus = dto.AvailabilityStatus
            };
            db.Products.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.ProductId;
        }
        else
        {
            var entity = await db.Products.FindAsync(new object[] { dto.ProductId }, ct) ?? throw new InvalidOperationException();
            entity.CafeteriaId = dto.CafeteriaId;
            entity.ProductName = dto.ProductName.Trim();
            entity.Category = dto.Category;
            entity.Price = dto.Price;
            entity.AvailabilityStatus = dto.AvailabilityStatus;
            await db.SaveChangesAsync(ct);
            return entity.ProductId;
        }
    }

    public async Task<List<AdministrationUnitDto>> GetAdministrationsAsync(CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        return await db.Administrations.AsNoTracking()
            .OrderBy(a => a.AdministrationId)
            .Select(a => new AdministrationUnitDto
            {
                AdministrationId = a.AdministrationId,
                AdministrationName = a.AdministrationName,
                AdministrationCode = a.AdministrationCode,
                HeadName = a.HeadName,
                Location = a.Location,
                Phone = a.Phone,
                Email = a.Email,
                EmployeeCount = a.Employees.Count
            })
            .ToListAsync(ct);
    }

    public async Task<List<DepartmentEmployeeDto>> GetDepartmentEmployeesAsync(int? administrationId = null, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        var q = db.DepartmentEmployees.AsNoTracking().Include(e => e.Administration).AsQueryable();
        if (administrationId.HasValue) q = q.Where(e => e.AdministrationId == administrationId.Value);

        return await q.OrderBy(e => e.FullName)
            .Select(e => new DepartmentEmployeeDto
            {
                EmployeeId = e.EmployeeId,
                AdministrationId = e.AdministrationId,
                AdministrationName = e.Administration != null ? e.Administration.AdministrationName : "",
                FullName = e.FullName,
                JobTitle = e.JobTitle,
                Phone = e.Phone,
                Email = e.Email,
                Status = e.Status
            })
            .ToListAsync(ct);
    }

    public async Task<int> SaveDepartmentEmployeeAsync(DepartmentEmployeeDto dto, CancellationToken ct = default)
    {
        await using var db = await _dbFactory.CreateDbContextAsync(ct);
        if (dto.EmployeeId == 0)
        {
            var entity = new DepartmentEmployee
            {
                AdministrationId = dto.AdministrationId,
                FullName = dto.FullName.Trim(),
                JobTitle = dto.JobTitle.Trim(),
                Phone = dto.Phone,
                Email = dto.Email,
                HireDate = DateOnly.FromDateTime(DateTime.Today),
                Status = dto.Status
            };
            db.DepartmentEmployees.Add(entity);
            await db.SaveChangesAsync(ct);
            return entity.EmployeeId;
        }
        else
        {
            var entity = await db.DepartmentEmployees.FindAsync(new object[] { dto.EmployeeId }, ct) ?? throw new InvalidOperationException();
            entity.AdministrationId = dto.AdministrationId;
            entity.FullName = dto.FullName.Trim();
            entity.JobTitle = dto.JobTitle.Trim();
            entity.Phone = dto.Phone;
            entity.Email = dto.Email;
            entity.Status = dto.Status;
            await db.SaveChangesAsync(ct);
            return entity.EmployeeId;
        }
    }
}
