namespace InstituteManagement.Application.DTOs;

public class BookDto
{
    public int BookId { get; set; }
    public int LibraryId { get; set; }
    public string LibraryName { get; set; } = string.Empty;
    public string? Isbn { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public string? Publisher { get; set; }
    public short? PublicationYear { get; set; }
    public string? Category { get; set; }
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }
}

public class BookCopyDto
{
    public int CopyId { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public string? ShelfNumber { get; set; }
    public string? Barcode { get; set; }
    public string CopyStatus { get; set; } = "Available";
}

public class BorrowingDto
{
    public int BorrowId { get; set; }
    public int StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public int CopyId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public DateOnly BorrowDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly DueDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(14));
    public DateOnly? ReturnDate { get; set; }
    public string BorrowStatus { get; set; } = "Borrowed";
    public bool IsOverdue => ReturnDate is null && DueDate < DateOnly.FromDateTime(DateTime.Today);
}

public class LaboratoryDto
{
    public int LabId { get; set; }
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public int? DeptId { get; set; }
    public string? DeptName { get; set; }
    public string LabName { get; set; } = string.Empty;
    public string? LabType { get; set; }
    public int EquipmentCount { get; set; }
    public int NeedsMaintenanceCount { get; set; }
}

public class EquipmentDto
{
    public int EquipmentId { get; set; }
    public int LabId { get; set; }
    public string LabName { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public string? EquipmentType { get; set; }
    public string? SerialNumber { get; set; }
    public string EquipmentCondition { get; set; } = "Good";
    public DateOnly? PurchaseDate { get; set; }
    public DateOnly? LastMaintenanceDate { get; set; }
}

public class SecurityStaffDto
{
    public int SecurityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public decimal Salary { get; set; }
    public DateOnly? HireDate { get; set; }
    public string? Shift { get; set; }
    public string? AssignedGate { get; set; }
    public string EmploymentStatus { get; set; } = "Active";
}

public class SecurityIncidentDto
{
    public int IncidentId { get; set; }
    public int? SecurityId { get; set; }
    public string? SecurityStaffName { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Severity { get; set; } = "Low";
    public string? Location { get; set; }
    public DateTime IncidentDate { get; set; } = DateTime.Now;
    public string? Description { get; set; }
    public string ResolutionStatus { get; set; } = "Open";
}

public class VisitorLogDto
{
    public int VisitorId { get; set; }
    public string VisitorName { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string? Phone { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string? VisitedDepartment { get; set; }
    public DateTime CheckIn { get; set; } = DateTime.Now;
    public DateTime? CheckOut { get; set; }
    public int? RecordedBySecurityId { get; set; }
}

public class PublicAnnouncementDto
{
    public int AnnouncementId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public string TargetAudience { get; set; } = "All";
    public DateOnly? EventDate { get; set; }
    public string? PartnerOrganization { get; set; }
    public bool IsPublished { get; set; } = true;
    public DateTime CreatedAt { get; set; }
}

public class MarketingCampaignDto
{
    public int CampaignId { get; set; }
    public string CampaignName { get; set; } = string.Empty;
    public string Channel { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public int LeadsCount { get; set; }
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly? EndDate { get; set; }
    public string Status { get; set; } = "Active";
    public string? Notes { get; set; }
}

public class YouthActivityDto
{
    public int ActivityId { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public string ActivityType { get; set; } = "Sports";
    public DateOnly ActivityDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string? Location { get; set; }
    public string? SupervisorName { get; set; }
    public int MaxParticipants { get; set; } = 50;
    public string Status { get; set; } = "Planned";
    public int RegisteredCount { get; set; }
}

public class ActivityRegistrationDto
{
    public int RegistrationId { get; set; }
    public int ActivityId { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public DateOnly RegistrationDate { get; set; }
    public string AttendanceStatus { get; set; } = "Registered";
    public string? AwardOrNotes { get; set; }
}

public class SupportTicketDto
{
    public int TicketId { get; set; }
    public string TicketCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "Software";
    public string Priority { get; set; } = "Medium";
    public string Status { get; set; } = "Open";
    public string? DepartmentName { get; set; }
    public string? RequesterName { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

public class ItAssetDto
{
    public int AssetId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string AssetType { get; set; } = "Workstation";
    public string? SerialNumber { get; set; }
    public string? AssignedLocation { get; set; }
    public string Status { get; set; } = "Operational";
    public DateOnly? PurchaseDate { get; set; }
}

public class MaintenanceRequestDto
{
    public int RequestId { get; set; }
    public int? EquipmentId { get; set; }
    public string? EquipmentName { get; set; }
    public int? RoomId { get; set; }
    public string? RoomNumber { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priority { get; set; } = "Medium";
    public string Status { get; set; } = "Open";
    public DateTime RequestedDate { get; set; }
    public DateTime? ResolvedDate { get; set; }
}

public class CafeteriaDto
{
    public int CafeteriaId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public int ProductsCount { get; set; }
}

public class ProductDto
{
    public int ProductId { get; set; }
    public int CafeteriaId { get; set; }
    public string CafeteriaName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? Category { get; set; }
    public decimal Price { get; set; }
    public string AvailabilityStatus { get; set; } = "Available";
}

public class UserAccountDto
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? DepartmentScope { get; set; }
    public bool IsActive { get; set; } = true;
    public List<string> Roles { get; set; } = new();
}

public class CreateUserAccountDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "Employee";
    public string? DepartmentScope { get; set; }
}

public class AdministrationUnitDto
{
    public int AdministrationId { get; set; }
    public string AdministrationName { get; set; } = string.Empty;
    public string? AdministrationCode { get; set; }
    public string? HeadName { get; set; }
    public string? Location { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public int EmployeeCount { get; set; }
}

public class DepartmentEmployeeDto
{
    public int EmployeeId { get; set; }
    public int AdministrationId { get; set; }
    public string AdministrationName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string JobTitle { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string Status { get; set; } = "Active";
}

public class CleaningStaffDto
{
    public int CleaningId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public decimal Salary { get; set; }
    public DateOnly? HireDate { get; set; }
    public string EmploymentStatus { get; set; } = "Active";
}

public class AlumniAffairsDto
{
    public int AlumniId { get; set; }
    public int AdministrationId { get; set; }
    public string AdministrationName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = "Alumni Affairs";
    public string? Phone { get; set; }
    public string? Email { get; set; }
}
