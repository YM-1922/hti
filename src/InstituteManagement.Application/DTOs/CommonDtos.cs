namespace InstituteManagement.Application.DTOs;

public class PagedQuery
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 15;
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; }
}

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => PageSize <= 0 ? 1 : (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class DashboardOverviewDto
{
    public int TotalStudents { get; set; }
    public int ActiveStudents { get; set; }
    public int GraduatedStudents { get; set; }
    public int SuspendedStudents { get; set; }
    public int TotalAcademicStaff { get; set; }
    public int TotalDepartments { get; set; }
    public int TotalCourses { get; set; }
    public int TotalRooms { get; set; }
    public int TotalLaboratories { get; set; }
    public int TotalLibraries { get; set; }
    public int AvailableBookCopies { get; set; }
    public decimal TotalFinancialCollections { get; set; }
    public decimal TotalPendingPayments { get; set; }
    public decimal TotalRefundedPayments { get; set; }
    public int OpenSupportTickets { get; set; }
    public int OpenSecurityIncidents { get; set; }
    public List<DepartmentCountDto> StudentsByDepartment { get; set; } = new();
    public List<YearCountDto> StudentsByAcademicYear { get; set; } = new();
    public List<MonthlyCollectionDto> MonthlyCollections { get; set; } = new();
    public List<AuditLogDto> RecentActivities { get; set; } = new();
    public List<NotificationDto> RecentNotifications { get; set; } = new();
}

public class DepartmentCountDto
{
    public int DeptId { get; set; }
    public string DeptName { get; set; } = string.Empty;
    public int StudentCount { get; set; }
}

public class YearCountDto
{
    public string YearLabel { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class MonthlyCollectionDto
{
    public string MonthLabel { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class AuditLogDto
{
    public long AuditId { get; set; }
    public string? UserName { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class NotificationDto
{
    public int NotificationId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string NotificationType { get; set; } = "Info";
    public string? TargetRole { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}
