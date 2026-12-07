using InstituteManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InstituteManagement.Infrastructure.Persistence.Configurations;

public class AcademicTermConfiguration : IEntityTypeConfiguration<AcademicTerm>
{
    public void Configure(EntityTypeBuilder<AcademicTerm> builder)
    {
        builder.ToTable("Academic_Terms");
        builder.HasKey(x => x.TermId);
        builder.Property(x => x.TermId).HasColumnName("Term_ID");
        builder.Property(x => x.InstituteId).HasColumnName("Institute_ID");
        builder.Property(x => x.AcademicYearLabel).HasColumnName("Academic_Year_Label").HasMaxLength(20).IsRequired();
        builder.Property(x => x.SemesterName).HasColumnName("Semester_Name").HasMaxLength(20).IsRequired();
        builder.Property(x => x.StartDate).HasColumnName("Start_Date");
        builder.Property(x => x.EndDate).HasColumnName("End_Date");
        builder.Property(x => x.IsCurrent).HasColumnName("Is_Current");
        builder.HasIndex(x => new { x.InstituteId, x.AcademicYearLabel, x.SemesterName }).IsUnique();
        builder.HasOne(x => x.Institute).WithMany(x => x.AcademicTerms).HasForeignKey(x => x.InstituteId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.ToTable("Course", t => t.HasCheckConstraint("CK_Course_Credits", "[Credits] >= 0"));
        builder.HasKey(x => x.CourseId);
        builder.Property(x => x.CourseId).HasColumnName("Course_ID");
        builder.Property(x => x.DeptId).HasColumnName("Dept_ID");
        builder.Property(x => x.CourseCode).HasColumnName("Course_Code").HasMaxLength(30).IsRequired();
        builder.Property(x => x.CourseName).HasColumnName("Course_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.Credits).HasPrecision(4, 1);
        builder.Property(x => x.AcademicYear).HasColumnName("Academic_Year");
        builder.Property(x => x.IsDeleted).HasColumnName("Is_Deleted");
        builder.HasIndex(x => x.CourseCode).IsUnique();
        builder.HasIndex(x => x.DeptId).HasDatabaseName("idx_course_department");
        builder.HasOne(x => x.Department).WithMany(x => x.Courses).HasForeignKey(x => x.DeptId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("Room", t => t.HasCheckConstraint("CK_Room_Capacity", "[Capacity] >= 0"));
        builder.HasKey(x => x.RoomId);
        builder.Property(x => x.RoomId).HasColumnName("Room_ID");
        builder.Property(x => x.InstituteId).HasColumnName("Institute_ID");
        builder.Property(x => x.RoomNumber).HasColumnName("Room_Number").HasMaxLength(30).IsRequired();
        builder.Property(x => x.RoomType).HasColumnName("Room_Type").HasMaxLength(20).IsRequired();
        builder.HasIndex(x => new { x.InstituteId, x.RoomNumber }).IsUnique();
        builder.HasOne(x => x.Institute).WithMany(x => x.Rooms).HasForeignKey(x => x.InstituteId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class CourseSectionConfiguration : IEntityTypeConfiguration<CourseSection>
{
    public void Configure(EntityTypeBuilder<CourseSection> builder)
    {
        builder.ToTable("Course_Section");
        builder.HasKey(x => x.SectionId);
        builder.Property(x => x.SectionId).HasColumnName("Section_ID");
        builder.Property(x => x.CourseId).HasColumnName("Course_ID");
        builder.Property(x => x.TermId).HasColumnName("Term_ID");
        builder.Property(x => x.AcademicStaffId).HasColumnName("Academic_Staff_ID");
        builder.Property(x => x.RoomId).HasColumnName("Room_ID");
        builder.Property(x => x.SectionNumber).HasColumnName("Section_Number").HasMaxLength(20).IsRequired();
        builder.Property(x => x.StartDate).HasColumnName("Start_Date");
        builder.Property(x => x.EndDate).HasColumnName("End_Date");
        builder.Property(x => x.Degree).HasMaxLength(50);
        builder.HasIndex(x => new { x.CourseId, x.TermId, x.SectionNumber }).IsUnique();
        builder.HasIndex(x => x.TermId).HasDatabaseName("idx_section_term");

        builder.HasOne(x => x.Course).WithMany(x => x.CourseSections).HasForeignKey(x => x.CourseId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AcademicTerm).WithMany(x => x.CourseSections).HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AcademicStaff).WithMany(x => x.CourseSections).HasForeignKey(x => x.AcademicStaffId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Room).WithMany(x => x.CourseSections).HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class StudentEnrollmentConfiguration : IEntityTypeConfiguration<StudentEnrollment>
{
    public void Configure(EntityTypeBuilder<StudentEnrollment> builder)
    {
        builder.ToTable("Student_Enrollment");
        builder.HasKey(x => x.EnrollmentId);
        builder.Property(x => x.EnrollmentId).HasColumnName("Enrollment_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.SectionId).HasColumnName("Section_ID");
        builder.Property(x => x.EnrollmentDate).HasColumnName("Enrollment_Date");
        builder.Property(x => x.EnrollmentStatus).HasColumnName("Enrollment_Status").HasMaxLength(20).IsRequired();
        builder.HasIndex(x => new { x.StudentId, x.SectionId }).IsUnique();
        builder.HasIndex(x => x.SectionId).HasDatabaseName("idx_enrollment_section");
        builder.HasOne(x => x.Student).WithMany(x => x.Enrollments).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.CourseSection).WithMany(x => x.Enrollments).HasForeignKey(x => x.SectionId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class TimetableConfiguration : IEntityTypeConfiguration<Timetable>
{
    public void Configure(EntityTypeBuilder<Timetable> builder)
    {
        builder.ToTable("Timetables");
        builder.HasKey(x => x.TimetableId);
        builder.Property(x => x.TimetableId).HasColumnName("Timetable_ID");
        builder.Property(x => x.SectionId).HasColumnName("Section_ID");
        builder.Property(x => x.DayOfWeek).HasColumnName("Day_Of_Week").HasMaxLength(20).IsRequired();
        builder.Property(x => x.StartTime).HasColumnName("Start_Time");
        builder.Property(x => x.EndTime).HasColumnName("End_Time");
        builder.Property(x => x.RoomId).HasColumnName("Room_ID");
        builder.HasOne(x => x.CourseSection).WithMany(x => x.Timetables).HasForeignKey(x => x.SectionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Room).WithMany(x => x.Timetables).HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class ExamCommitteeConfiguration : IEntityTypeConfiguration<ExamCommittee>
{
    public void Configure(EntityTypeBuilder<ExamCommittee> builder)
    {
        builder.ToTable("Exam_Committees");
        builder.HasKey(x => x.CommitteeId);
        builder.Property(x => x.CommitteeId).HasColumnName("Committee_ID");
        builder.Property(x => x.TermId).HasColumnName("Term_ID");
        builder.Property(x => x.CommitteeName).HasColumnName("Committee_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.HeadStaffId).HasColumnName("Head_Staff_ID");
        builder.Property(x => x.Location).HasMaxLength(150);
        builder.Property(x => x.Notes).HasMaxLength(300);
        builder.HasOne(x => x.AcademicTerm).WithMany(x => x.ExamCommittees).HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.HeadStaff).WithMany(x => x.HeadedCommittees).HasForeignKey(x => x.HeadStaffId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class ExamResultConfiguration : IEntityTypeConfiguration<ExamResult>
{
    public void Configure(EntityTypeBuilder<ExamResult> builder)
    {
        builder.ToTable("Exam_Results", t => t.HasCheckConstraint("CK_ExamResults_MaxMark", "[Max_Mark] > 0"));
        builder.HasKey(x => x.ExamId);
        builder.Property(x => x.ExamId).HasColumnName("Exam_ID");
        builder.Property(x => x.ExamName).HasColumnName("Exam_Name").HasMaxLength(200);
        builder.Property(x => x.SectionId).HasColumnName("Section_ID");
        builder.Property(x => x.CommitteeId).HasColumnName("Committee_ID");
        builder.Property(x => x.ExamDate).HasColumnName("Exam_Date");
        builder.Property(x => x.MaxMark).HasColumnName("Max_Mark").HasPrecision(6, 2);
        builder.Property(x => x.ExamType).HasColumnName("Exam_Type").HasMaxLength(20).IsRequired();
        builder.Property(x => x.IsPublished).HasColumnName("Is_Published");
        builder.Property(x => x.PublishedAt).HasColumnName("Published_At");
        builder.Property(x => x.PublishedByUserId).HasColumnName("Published_By_User_Id").HasMaxLength(450);
        builder.HasIndex(x => new { x.SectionId, x.ExamDate }).HasDatabaseName("idx_exam_section_date");
        builder.HasOne(x => x.CourseSection).WithMany(x => x.Exams).HasForeignKey(x => x.SectionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Committee).WithMany(x => x.Exams).HasForeignKey(x => x.CommitteeId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class ExamScheduleConfiguration : IEntityTypeConfiguration<ExamSchedule>
{
    public void Configure(EntityTypeBuilder<ExamSchedule> builder)
    {
        builder.ToTable("Exam_Schedules");
        builder.HasKey(x => x.ScheduleId);
        builder.Property(x => x.ScheduleId).HasColumnName("Schedule_ID");
        builder.Property(x => x.ExamId).HasColumnName("Exam_ID");
        builder.Property(x => x.RoomId).HasColumnName("Room_ID");
        builder.Property(x => x.ExamDate).HasColumnName("Exam_Date");
        builder.Property(x => x.StartTime).HasColumnName("Start_Time");
        builder.Property(x => x.EndTime).HasColumnName("End_Time");
        builder.Property(x => x.InvigilatorName).HasColumnName("Invigilator_Name").HasMaxLength(150);
        builder.HasOne(x => x.Exam).WithMany(x => x.Schedules).HasForeignKey(x => x.ExamId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Room).WithMany(x => x.ExamSchedules).HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class StudentResultConfiguration : IEntityTypeConfiguration<StudentResult>
{
    public void Configure(EntityTypeBuilder<StudentResult> builder)
    {
        builder.ToTable("Student_Results", t => t.HasCheckConstraint("CK_StudentResults_Mark", "[Mark] >= 0"));
        builder.HasKey(x => x.ResultId);
        builder.Property(x => x.ResultId).HasColumnName("Result_ID");
        builder.Property(x => x.ExamId).HasColumnName("Exam_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.PracticalMark).HasColumnName("Practical_Mark").HasPrecision(6, 2);
        builder.Property(x => x.TheoreticalMark).HasColumnName("Theoretical_Mark").HasPrecision(6, 2);
        builder.Property(x => x.Mark).HasPrecision(6, 2);
        builder.Property(x => x.Grade).HasMaxLength(10);
        builder.Property(x => x.ResultStatus).HasColumnName("Result_Status").HasMaxLength(20).IsRequired();
        builder.HasIndex(x => new { x.ExamId, x.StudentId }).IsUnique();
        builder.HasOne(x => x.Exam).WithMany(x => x.StudentResults).HasForeignKey(x => x.ExamId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Student).WithMany(x => x.Results).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.ToTable("Attendance");
        builder.HasKey(x => x.AttendanceId);
        builder.Property(x => x.AttendanceId).HasColumnName("Attendance_ID");
        builder.Property(x => x.EnrollmentId).HasColumnName("Enrollment_ID");
        builder.Property(x => x.AttendanceDate).HasColumnName("Attendance_Date");
        builder.Property(x => x.AttendanceStatus).HasColumnName("Attendance_Status").HasMaxLength(20).IsRequired();
        builder.Property(x => x.Notes).HasMaxLength(255);
        builder.HasIndex(x => new { x.EnrollmentId, x.AttendanceDate }).IsUnique();
        builder.HasOne(x => x.Enrollment).WithMany(x => x.Attendances).HasForeignKey(x => x.EnrollmentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class StudentFeeConfiguration : IEntityTypeConfiguration<StudentFee>
{
    public void Configure(EntityTypeBuilder<StudentFee> builder)
    {
        builder.ToTable("Student_Fees", t => t.HasCheckConstraint("CK_StudentFees_Amounts", "[Total_Amount] > 0 AND [Paid_Amount] >= 0"));
        builder.HasKey(x => x.FeeId);
        builder.Property(x => x.FeeId).HasColumnName("Fee_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.TermId).HasColumnName("Term_ID");
        builder.Property(x => x.FeeTitle).HasColumnName("Fee_Title").HasMaxLength(150).IsRequired();
        builder.Property(x => x.TotalAmount).HasColumnName("Total_Amount").HasPrecision(12, 2);
        builder.Property(x => x.PaidAmount).HasColumnName("Paid_Amount").HasPrecision(12, 2);
        builder.Property(x => x.DueDate).HasColumnName("Due_Date");
        builder.Property(x => x.FeeStatus).HasColumnName("Fee_Status").HasMaxLength(20).IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");
        builder.HasOne(x => x.Student).WithMany(x => x.Fees).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.AcademicTerm).WithMany(x => x.StudentFees).HasForeignKey(x => x.TermId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class StudentPaymentConfiguration : IEntityTypeConfiguration<StudentPayment>
{
    public void Configure(EntityTypeBuilder<StudentPayment> builder)
    {
        builder.ToTable("Student_Payments", t => t.HasCheckConstraint("CK_StudentPayments_Amount", "[Amount] > 0"));
        builder.HasKey(x => x.PaymentId);
        builder.Property(x => x.PaymentId).HasColumnName("Payment_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.FinancialId).HasColumnName("Financial_ID");
        builder.Property(x => x.FeeId).HasColumnName("Fee_ID");
        builder.Property(x => x.PaymentDate).HasColumnName("Payment_Date");
        builder.Property(x => x.Amount).HasPrecision(12, 2);
        builder.Property(x => x.PaymentType).HasColumnName("Payment_Type").HasMaxLength(100).IsRequired();
        builder.Property(x => x.PaymentMethod).HasColumnName("Payment_Method").HasMaxLength(50).IsRequired();
        builder.Property(x => x.PaymentStatus).HasColumnName("Payment_Status").HasMaxLength(20).IsRequired();
        builder.Property(x => x.ReceiptNumber).HasColumnName("Receipt_Number").HasMaxLength(50);
        builder.Property(x => x.Notes).HasMaxLength(255);
        builder.Property(x => x.RecordedByUserId).HasColumnName("Recorded_By_User_Id").HasMaxLength(450);
        builder.Property(x => x.CreatedAt).HasColumnName("Created_At");

        builder.HasIndex(x => x.ReceiptNumber).IsUnique().HasFilter("[Receipt_Number] IS NOT NULL");
        builder.HasIndex(x => new { x.PaymentDate, x.PaymentStatus }).HasDatabaseName("idx_payment_date_status");

        builder.HasOne(x => x.Student).WithMany(x => x.Payments).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.FinancialAffairs).WithMany(x => x.StudentPayments).HasForeignKey(x => x.FinancialId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.StudentFee).WithMany(x => x.Payments).HasForeignKey(x => x.FeeId).OnDelete(DeleteBehavior.SetNull);
    }
}

public class StudentDocumentConfiguration : IEntityTypeConfiguration<StudentDocument>
{
    public void Configure(EntityTypeBuilder<StudentDocument> builder)
    {
        builder.ToTable("Student_Documents");
        builder.HasKey(x => x.DocumentId);
        builder.Property(x => x.DocumentId).HasColumnName("Document_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.DocumentType).HasColumnName("Document_Type").HasMaxLength(100).IsRequired();
        builder.Property(x => x.FileName).HasColumnName("File_Name").HasMaxLength(250);
        builder.Property(x => x.FilePath).HasColumnName("File_Path").HasMaxLength(500);
        builder.Property(x => x.UploadDate).HasColumnName("Upload_Date");
        builder.Property(x => x.DocumentStatus).HasColumnName("Document_Status").HasMaxLength(20).IsRequired();
        builder.HasOne(x => x.Student).WithMany(x => x.Documents).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class TrainingConfiguration : IEntityTypeConfiguration<Training>
{
    public void Configure(EntityTypeBuilder<Training> builder)
    {
        builder.ToTable("Training");
        builder.HasKey(x => x.TrainingId);
        builder.Property(x => x.TrainingId).HasColumnName("Training_ID");
        builder.Property(x => x.StudentId).HasColumnName("Student_ID");
        builder.Property(x => x.DeptId).HasColumnName("Dept_ID");
        builder.Property(x => x.SupervisorId).HasColumnName("Supervisor_ID");
        builder.Property(x => x.TrainingName).HasColumnName("Training_Name").HasMaxLength(150).IsRequired();
        builder.Property(x => x.TrainingProvider).HasColumnName("Training_Provider").HasMaxLength(150);
        builder.Property(x => x.StartDate).HasColumnName("Start_Date");
        builder.Property(x => x.EndDate).HasColumnName("End_Date");
        builder.Property(x => x.TrainingStatus).HasColumnName("Training_Status").HasMaxLength(20).IsRequired();
        builder.HasOne(x => x.Student).WithMany(x => x.Trainings).HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Department).WithMany(x => x.Trainings).HasForeignKey(x => x.DeptId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Supervisor).WithMany(x => x.SupervisedTrainings).HasForeignKey(x => x.SupervisorId).OnDelete(DeleteBehavior.SetNull);
    }
}
