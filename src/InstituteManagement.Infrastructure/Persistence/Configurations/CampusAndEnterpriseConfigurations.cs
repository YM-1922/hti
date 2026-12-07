using InstituteManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InstituteManagement.Infrastructure.Persistence.Configurations;

public class LibraryConfiguration : IEntityTypeConfiguration<Library>
{
    public void Configure(EntityTypeBuilder<Library> builder)
    {
        builder.ToTable("Library");
        builder.HasKey(x => x.LibraryId);
        builder.Property(x => x.LibraryId).HasColumnName("Library_ID");
        builder.Property(x => x.InstituteId).HasColumnName("Institute_ID");
        builder.Property(x => x.LibraryName).HasColumnName("Library_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Location).HasMaxLength(150);
        builder.HasIndex(x => new { x.InstituteId, x.LibraryName }).IsUnique();
        builder.HasOne(x => x.Institute).WithMany(x => x.Libraries).HasForeignKey(x => x.InstituteId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Book");
        builder.HasKey(x => x.BookId);
        builder.Property(x => x.BookId).HasColumnName("Book_ID");
        builder.Property(x => x.LibraryId).HasColumnName("Library_ID");
        builder.Property(x => x.Isbn).HasColumnName("ISBN").HasMaxLength(30);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Author).HasMaxLength(150);
        builder.Property(x => x.Publisher).HasMaxLength(150);
        builder.Property(x => x.PublicationYear).HasColumnName("Publication_Year");
        builder.Property(x => x.Category).HasMaxLength(100);
        builder.Property(x => x.IsDeleted).HasColumnName("Is_Deleted");
        builder.HasIndex(x => new { x.LibraryId, x.Isbn }).IsUnique().HasFilter("[ISBN] IS NOT NULL");
        builder.HasOne(x => x.Library).WithMany(x => x.Books).HasForeignKey(x => x.LibraryId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
{
    public void Configure(EntityTypeBuilder<BookCopy> builder)
    {
        builder.ToTable("Book_Copies");
        builder.HasKey(x => x.CopyId);
        builder.Property(x => x.CopyId).HasColumnName("Copy_ID");
        builder.Property(x => x.BookId).HasColumnName("Book_ID");
        builder.Property(x => x.ShelfNumber).HasColumnName("Shelf_Number").HasMaxLength(30);
        builder.Property(x => x.Barcode).HasMaxLength(50);
        builder.Property(x => x.CopyStatus).HasColumnName("Copy_Status").HasMaxLength(20).IsRequired();
        builder.HasOne(x => x.Book).WithMany(x => x.Copies).HasForeignKey(x => x.BookId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class StudentBorrowingConfiguration : IEntityTypeConfiguration<StudentBorrowing>
{
    public void Configure(EntityTypeBuilder<StudentBorrowing> builder)
    {
        builder.ToTable("Student_Borrowings");
        builder.HasKey(x => x.BorrowId);
        builder.Property(x => x.BorrowId).HasColumnName("Borrow_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.CopyId).HasColumnName("Copy_ID");
        builder.Property(x => x.BorrowDate).HasColumnName("Borrow_Date");
        builder.Property(x => x.DueDate).HasColumnName("Due_Date");
        builder.Property(x => x.ReturnDate).HasColumnName("Return_Date");
        builder.Property(x => x.BorrowStatus).HasColumnName("Borrow_Status").HasMaxLength(20).IsRequired();
        builder.HasIndex(x => new { x.DueDate, x.BorrowStatus }).HasDatabaseName("idx_borrow_due_status");
        builder.HasOne(x => x.Student).WithMany(x => x.Borrowings).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.BookCopy).WithMany(x => x.Borrowings).HasForeignKey(x => x.CopyId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class LaboratoryConfiguration : IEntityTypeConfiguration<Laboratory>
{
    public void Configure(EntityTypeBuilder<Laboratory> builder)
    {
        builder.ToTable("Laboratory");
        builder.HasKey(x => x.LabId);
        builder.Property(x => x.LabId).HasColumnName("Lab_ID");
        builder.Property(x => x.RoomId).HasColumnName("Room_ID");
        builder.Property(x => x.DeptId).HasColumnName("Dept_ID");
        builder.Property(x => x.LabName).HasColumnName("Lab_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.LabType).HasColumnName("Lab_Type").HasMaxLength(100);
        builder.HasIndex(x => x.RoomId).IsUnique();
        builder.HasOne(x => x.Room).WithOne(x => x.Laboratory).HasForeignKey<Laboratory>(x => x.RoomId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Department).WithMany(x => x.Laboratories).HasForeignKey(x => x.DeptId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class EquipmentConfiguration : IEntityTypeConfiguration<Equipment>
{
    public void Configure(EntityTypeBuilder<Equipment> builder)
    {
        builder.ToTable("Equipment");
        builder.HasKey(x => x.EquipmentId);
        builder.Property(x => x.EquipmentId).HasColumnName("Equipment_ID");
        builder.Property(x => x.LabId).HasColumnName("Lab_ID");
        builder.Property(x => x.EquipmentName).HasColumnName("Equipment_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.EquipmentType).HasColumnName("Equipment_Type").HasMaxLength(100);
        builder.Property(x => x.SerialNumber).HasColumnName("Serial_Number").HasMaxLength(80);
        builder.Property(x => x.EquipmentCondition).HasColumnName("Equipment_Condition").HasMaxLength(30).IsRequired();
        builder.Property(x => x.PurchaseDate).HasColumnName("Purchase_Date");
        builder.Property(x => x.LastMaintenanceDate).HasColumnName("Last_Maintenance_Date");
        builder.HasOne(x => x.Laboratory).WithMany(x => x.Equipment).HasForeignKey(x => x.LabId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class CafeteriaConfiguration : IEntityTypeConfiguration<Cafeteria>
{
    public void Configure(EntityTypeBuilder<Cafeteria> builder)
    {
        builder.ToTable("Cafeteria");
        builder.HasKey(x => x.CafeteriaId);
        builder.Property(x => x.CafeteriaId).HasColumnName("Cafeteria_ID");
        builder.Property(x => x.InstituteId).HasColumnName("Institute_ID");
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Location).HasMaxLength(150);
        builder.Property(x => x.Address).HasMaxLength(250);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(120);
        builder.HasOne(x => x.Institute).WithMany(x => x.Cafeterias).HasForeignKey(x => x.InstituteId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", t => t.HasCheckConstraint("CK_Products_Price", "[Price] >= 0"));
        builder.HasKey(x => x.ProductId);
        builder.Property(x => x.ProductId).HasColumnName("Product_ID");
        builder.Property(x => x.CafeteriaId).HasColumnName("Cafeteria_ID");
        builder.Property(x => x.ProductName).HasColumnName("Product_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Category).HasMaxLength(80);
        builder.Property(x => x.Price).HasPrecision(10, 2);
        builder.Property(x => x.AvailabilityStatus).HasColumnName("Availability_Status").HasMaxLength(20).IsRequired();
        builder.HasOne(x => x.Cafeteria).WithMany(x => x.Products).HasForeignKey(x => x.CafeteriaId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class PublicAnnouncementConfiguration : IEntityTypeConfiguration<PublicAnnouncement>
{
    public void Configure(EntityTypeBuilder<PublicAnnouncement> builder)
    {
        builder.ToTable("Public_Announcements");
        builder.HasKey(x => x.AnnouncementId);
        builder.Property(x => x.AnnouncementId).HasColumnName("Announcement_ID");
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Category).HasMaxLength(80).IsRequired();
        builder.Property(x => x.TargetAudience).HasColumnName("Target_Audience").HasMaxLength(80).IsRequired();
        builder.Property(x => x.EventDate).HasColumnName("Event_Date");
        builder.Property(x => x.PartnerOrganization).HasColumnName("Partner_Organization").HasMaxLength(150);
        builder.Property(x => x.IsPublished).HasColumnName("Is_Published");
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
    }
}

public class MarketingCampaignConfiguration : IEntityTypeConfiguration<MarketingCampaign>
{
    public void Configure(EntityTypeBuilder<MarketingCampaign> builder)
    {
        builder.ToTable("Marketing_Campaigns");
        builder.HasKey(x => x.CampaignId);
        builder.Property(x => x.CampaignId).HasColumnName("Campaign_ID");
        builder.Property(x => x.CampaignName).HasColumnName("Campaign_Name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Channel).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Budget).HasPrecision(12, 2);
        builder.Property(x => x.LeadsCount).HasColumnName("Leads_Count");
        builder.Property(x => x.StartDate).HasColumnName("Start_Date");
        builder.Property(x => x.EndDate).HasColumnName("End_Date");
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(500);
    }
}

public class YouthActivityConfiguration : IEntityTypeConfiguration<YouthActivity>
{
    public void Configure(EntityTypeBuilder<YouthActivity> builder)
    {
        builder.ToTable("Youth_Activities");
        builder.HasKey(x => x.ActivityId);
        builder.Property(x => x.ActivityId).HasColumnName("Activity_ID");
        builder.Property(x => x.ActivityName).HasColumnName("Activity_Name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.ActivityType).HasColumnName("Activity_Type").HasMaxLength(80).IsRequired();
        builder.Property(x => x.ActivityDate).HasColumnName("Activity_Date");
        builder.Property(x => x.Location).HasMaxLength(150);
        builder.Property(x => x.SupervisorName).HasColumnName("Supervisor_Name").HasMaxLength(150);
        builder.Property(x => x.MaxParticipants).HasColumnName("Max_Participants");
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
    }
}

public class ActivityRegistrationConfiguration : IEntityTypeConfiguration<ActivityRegistration>
{
    public void Configure(EntityTypeBuilder<ActivityRegistration> builder)
    {
        builder.ToTable("Activity_Registrations");
        builder.HasKey(x => x.RegistrationId);
        builder.Property(x => x.RegistrationId).HasColumnName("Registration_ID");
        builder.Property(x => x.ActivityId).HasColumnName("Activity_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.RegistrationDate).HasColumnName("Registration_Date");
        builder.Property(x => x.AttendanceStatus).HasColumnName("Attendance_Status").HasMaxLength(30).IsRequired();
        builder.Property(x => x.AwardOrNotes).HasColumnName("Award_Or_Notes").HasMaxLength(200);
        builder.HasIndex(x => new { x.ActivityId, x.StudentId }).IsUnique();
        builder.HasOne(x => x.Activity).WithMany(x => x.Registrations).HasForeignKey(x => x.ActivityId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Student).WithMany(x => x.ActivityRegistrations).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Cascade);
    }
}

public class SecurityIncidentConfiguration : IEntityTypeConfiguration<SecurityIncident>
{
    public void Configure(EntityTypeBuilder<SecurityIncident> builder)
    {
        builder.ToTable("Security_Incidents");
        builder.HasKey(x => x.IncidentId);
        builder.Property(x => x.IncidentId).HasColumnName("Incident_ID");
        builder.Property(x => x.SecurityId).HasColumnName("Security_ID");
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Severity).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Location).HasMaxLength(150);
        builder.Property(x => x.IncidentDate).HasColumnName("Incident_Date");
        builder.Property(x => x.ResolutionStatus).HasColumnName("Resolution_Status").HasMaxLength(30).IsRequired();
        builder.HasOne(x => x.SecurityStaff).WithMany(x => x.Incidents).HasForeignKey(x => x.SecurityId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class VisitorLogConfiguration : IEntityTypeConfiguration<VisitorLog>
{
    public void Configure(EntityTypeBuilder<VisitorLog> builder)
    {
        builder.ToTable("Visitor_Logs");
        builder.HasKey(x => x.VisitorId);
        builder.Property(x => x.VisitorId).HasColumnName("Visitor_ID");
        builder.Property(x => x.VisitorName).HasColumnName("Visitor_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.NationalId).HasColumnName("National_ID").HasMaxLength(20);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Purpose).HasMaxLength(200).IsRequired();
        builder.Property(x => x.VisitedDepartment).HasColumnName("Visited_Department").HasMaxLength(120);
        builder.Property(x => x.CheckIn).HasColumnName("Check_In");
        builder.Property(x => x.CheckOut).HasColumnName("Check_Out");
        builder.Property(x => x.RecordedBySecurityId).HasColumnName("Recorded_By_Security_ID");
        builder.HasOne(x => x.RecordedBySecurity).WithMany(x => x.RecordedVisitors).HasForeignKey(x => x.RecordedBySecurityId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class MaintenanceRequestConfiguration : IEntityTypeConfiguration<MaintenanceRequest>
{
    public void Configure(EntityTypeBuilder<MaintenanceRequest> builder)
    {
        builder.ToTable("Maintenance_Requests");
        builder.HasKey(x => x.RequestId);
        builder.Property(x => x.RequestId).HasColumnName("Request_ID");
        builder.Property(x => x.EquipmentId).HasColumnName("Equipment_ID");
        builder.Property(x => x.RoomId).HasColumnName("Room_ID");
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Priority).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
        builder.Property(x => x.RequestedDate).HasColumnName("Requested_Date");
        builder.Property(x => x.ResolvedDate).HasColumnName("Resolved_Date");
        builder.HasOne(x => x.Equipment).WithMany(x => x.MaintenanceRequests).HasForeignKey(x => x.EquipmentId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.Room).WithMany(x => x.MaintenanceRequests).HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class SupportTicketConfiguration : IEntityTypeConfiguration<SupportTicket>
{
    public void Configure(EntityTypeBuilder<SupportTicket> builder)
    {
        builder.ToTable("Support_Tickets");
        builder.HasKey(x => x.TicketId);
        builder.Property(x => x.TicketId).HasColumnName("Ticket_ID");
        builder.Property(x => x.TicketCode).HasColumnName("Ticket_Code").HasMaxLength(30).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Category).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Priority).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
        builder.Property(x => x.DepartmentName).HasColumnName("Department_Name").HasMaxLength(120);
        builder.Property(x => x.RequesterName).HasColumnName("Requester_Name").HasMaxLength(150);
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
        builder.Property(x => x.ResolvedAt).HasColumnName("Resolved_At");
    }
}

public class ItAssetConfiguration : IEntityTypeConfiguration<ItAsset>
{
    public void Configure(EntityTypeBuilder<ItAsset> builder)
    {
        builder.ToTable("IT_Assets");
        builder.HasKey(x => x.AssetId);
        builder.Property(x => x.AssetId).HasColumnName("Asset_ID");
        builder.Property(x => x.ItId).HasColumnName("IT_ID");
        builder.Property(x => x.AssetName).HasColumnName("Asset_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.AssetType).HasColumnName("Asset_Type").HasMaxLength(80).IsRequired();
        builder.Property(x => x.SerialNumber).HasColumnName("Serial_Number").HasMaxLength(80);
        builder.Property(x => x.AssignedLocation).HasColumnName("Assigned_Location").HasMaxLength(150);
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();
        builder.Property(x => x.PurchaseDate).HasColumnName("Purchase_Date");
        builder.HasOne(x => x.ItDepartment).WithMany(x => x.Assets).HasForeignKey(x => x.ItId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class SystemNotificationConfiguration : IEntityTypeConfiguration<SystemNotification>
{
    public void Configure(EntityTypeBuilder<SystemNotification> builder)
    {
        builder.ToTable("System_Notifications");
        builder.HasKey(x => x.NotificationId);
        builder.Property(x => x.NotificationId).HasColumnName("Notification_ID");
        builder.Property(x => x.UserId).HasColumnName("User_Id").HasMaxLength(450);
        builder.Property(x => x.TargetRole).HasColumnName("Target_Role").HasMaxLength(80);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Message).HasMaxLength(500).IsRequired();
        builder.Property(x => x.NotificationType).HasColumnName("Notification_Type").HasMaxLength(30).IsRequired();
        builder.Property(x => x.IsRead).HasColumnName("Is_Read");
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.ToTable("Audit_Logs");
        builder.HasKey(x => x.AuditId);
        builder.Property(x => x.AuditId).HasColumnName("Audit_ID");
        builder.Property(x => x.UserId).HasColumnName("User_Id").HasMaxLength(450);
        builder.Property(x => x.UserName).HasColumnName("User_Name").HasMaxLength(150);
        builder.Property(x => x.Action).HasMaxLength(80).IsRequired();
        builder.Property(x => x.EntityName).HasColumnName("Entity_Name").HasMaxLength(100).IsRequired();
        builder.Property(x => x.EntityId).HasColumnName("Entity_ID").HasMaxLength(80);
        builder.Property(x => x.IpAddress).HasColumnName("Ip_Address").HasMaxLength(50);
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
    }
}

public class SystemSettingConfiguration : IEntityTypeConfiguration<SystemSetting>
{
    public void Configure(EntityTypeBuilder<SystemSetting> builder)
    {
        builder.ToTable("System_Settings");
        builder.HasKey(x => x.SettingId);
        builder.Property(x => x.SettingId).HasColumnName("Setting_ID");
        builder.Property(x => x.SettingKey).HasColumnName("Setting_Key").HasMaxLength(100).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(250);
        builder.Property(x => x.UpdatedAt).HasColumnName("Updated_At");
        builder.HasIndex(x => x.SettingKey).IsUnique();
    }
}

public class PublicFacultyProfileConfiguration : IEntityTypeConfiguration<PublicFacultyProfile>
{
    public void Configure(EntityTypeBuilder<PublicFacultyProfile> builder)
    {
        builder.ToTable("Public_Faculty_Profiles");
        builder.HasKey(x => x.PublicFacultyProfileId);
        builder.Property(x => x.PublicFacultyProfileId).HasColumnName("Public_Faculty_Profile_ID");
        builder.Property(x => x.DeptId).HasColumnName("Dept_ID");
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.AcademicTitle).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Specialization).HasMaxLength(180);
        builder.Property(x => x.Biography).HasMaxLength(1200);
        builder.Property(x => x.IsPublished).HasColumnName("Is_Published");
        builder.Property(x => x.DisplayOrder).HasColumnName("Display_Order");
        builder.Property(x => x.UpdatedAt).HasColumnName("Updated_At");
        builder.HasIndex(x => new { x.IsPublished, x.DisplayOrder });
        builder.HasOne(x => x.Department).WithMany().HasForeignKey(x => x.DeptId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class PublicContactMessageConfiguration : IEntityTypeConfiguration<PublicContactMessage>
{
    public void Configure(EntityTypeBuilder<PublicContactMessage> builder)
    {
        builder.ToTable("Public_Contact_Messages");
        builder.HasKey(x => x.PublicContactMessageId);
        builder.Property(x => x.PublicContactMessageId).HasColumnName("Public_Contact_Message_ID");
        builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(254).IsRequired();
        builder.Property(x => x.Subject).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Message).HasMaxLength(4000).IsRequired();
        builder.Property(x => x.SubmittedAt).HasColumnName("Submitted_At");
        builder.Property(x => x.IsHandled).HasColumnName("Is_Handled");
        builder.HasIndex(x => new { x.IsHandled, x.SubmittedAt });
    }
}
