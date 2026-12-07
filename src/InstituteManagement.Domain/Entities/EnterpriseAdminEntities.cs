namespace InstituteManagement.Domain.Entities;

public class PublicAnnouncement
{
    public int AnnouncementId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string Category { get; set; } = "General";
    public string TargetAudience { get; set; } = "All";
    public DateOnly? EventDate { get; set; }
    public string? PartnerOrganization { get; set; }
    public bool IsPublished { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class MarketingCampaign
{
    public int CampaignId { get; set; }
    public string CampaignName { get; set; } = string.Empty;
    public string Channel { get; set; } = string.Empty;
    public decimal Budget { get; set; }
    public int LeadsCount { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string Status { get; set; } = "Active";
    public string? Notes { get; set; }
}

public class YouthActivity
{
    public int ActivityId { get; set; }
    public string ActivityName { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public DateOnly ActivityDate { get; set; }
    public string? Location { get; set; }
    public string? SupervisorName { get; set; }
    public int MaxParticipants { get; set; } = 50;
    public string Status { get; set; } = "Planned";

    public ICollection<ActivityRegistration> Registrations { get; set; } = new List<ActivityRegistration>();
}

public class ActivityRegistration
{
    public int RegistrationId { get; set; }
    public int ActivityId { get; set; }
    public int StudentId { get; set; }
    public DateOnly RegistrationDate { get; set; }
    public string AttendanceStatus { get; set; } = "Registered";
    public string? AwardOrNotes { get; set; }

    public YouthActivity? Activity { get; set; }
    public Student? Student { get; set; }
}

public class SecurityIncident
{
    public int IncidentId { get; set; }
    public int? SecurityId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Severity { get; set; } = "Low";
    public string? Location { get; set; }
    public DateTime IncidentDate { get; set; } = DateTime.UtcNow;
    public string? Description { get; set; }
    public string ResolutionStatus { get; set; } = "Open";

    public SecurityStaff? SecurityStaff { get; set; }
}

public class VisitorLog
{
    public int VisitorId { get; set; }
    public string VisitorName { get; set; } = string.Empty;
    public string? NationalId { get; set; }
    public string? Phone { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public string? VisitedDepartment { get; set; }
    public DateTime CheckIn { get; set; } = DateTime.UtcNow;
    public DateTime? CheckOut { get; set; }
    public int? RecordedBySecurityId { get; set; }

    public SecurityStaff? RecordedBySecurity { get; set; }
}

public class MaintenanceRequest
{
    public int RequestId { get; set; }
    public int? EquipmentId { get; set; }
    public int? RoomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priority { get; set; } = "Medium";
    public string Status { get; set; } = "Open";
    public DateTime RequestedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedDate { get; set; }

    public Equipment? Equipment { get; set; }
    public Room? Room { get; set; }
}

public class SupportTicket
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
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
}

public class ItAsset
{
    public int AssetId { get; set; }
    public int? ItId { get; set; }
    public string AssetName { get; set; } = string.Empty;
    public string AssetType { get; set; } = string.Empty;
    public string? SerialNumber { get; set; }
    public string? AssignedLocation { get; set; }
    public string Status { get; set; } = "Operational";
    public DateOnly? PurchaseDate { get; set; }

    public ItDepartment? ItDepartment { get; set; }
}

public class SystemNotification
{
    public int NotificationId { get; set; }
    public string? UserId { get; set; }
    public string? TargetRole { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string NotificationType { get; set; } = "Info";
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class AuditLog
{
    public long AuditId { get; set; }
    public string? UserId { get; set; }
    public string? UserName { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class SystemSetting
{
    public int SettingId { get; set; }
    public string SettingKey { get; set; } = string.Empty;
    public string? SettingValue { get; set; }
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

/// <summary>Explicitly approved academic profile fields for the public institute website.</summary>
public class PublicFacultyProfile
{
    public int PublicFacultyProfileId { get; set; }
    public int? DeptId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string AcademicTitle { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public string? Biography { get; set; }
    public bool IsPublished { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Department? Department { get; set; }
}

/// <summary>Public contact form submissions; access is restricted to institute administrators.</summary>
public class PublicContactMessage
{
    public int PublicContactMessageId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public bool IsHandled { get; set; }
}
