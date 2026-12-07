using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InstituteManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDatabaseViewsAndProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE OR ALTER VIEW dbo.vw_Dashboard_Overview AS
SELECT
    (SELECT COUNT(*) FROM dbo.Student WHERE Status = N'Active' AND Is_Deleted = 0) AS Active_Students,
    (SELECT COUNT(*) FROM dbo.Department WHERE Is_Deleted = 0) AS Total_Departments,
    (SELECT COUNT(*) FROM dbo.Academic_Staff WHERE Is_Deleted = 0) AS Total_Academic_Staff,
    (SELECT COUNT(*) FROM dbo.Course WHERE Is_Deleted = 0) AS Total_Courses,
    (SELECT COUNT(*) FROM dbo.Library) AS Total_Libraries,
    (SELECT COUNT(*) FROM dbo.Book_Copies WHERE Copy_Status = N'Available') AS Available_Book_Copies,
    (SELECT COUNT(*) FROM dbo.Laboratory) AS Total_Laboratories,
    (SELECT COUNT(*) FROM dbo.Room) AS Total_Rooms;
");

            migrationBuilder.Sql(@"
CREATE OR ALTER VIEW dbo.vw_Department_Student_Count AS
SELECT
    d.Dept_ID,
    d.Dept_Name,
    COUNT(s.Student_ID) AS Student_Count
FROM dbo.Department d
LEFT JOIN dbo.Student s ON s.Dept_ID = d.Dept_ID AND s.Is_Deleted = 0
WHERE d.Is_Deleted = 0
GROUP BY d.Dept_ID, d.Dept_Name;
");

            migrationBuilder.Sql(@"
CREATE OR ALTER VIEW dbo.vw_Student_Payment_Summary AS
SELECT
    s.Student_ID,
    s.Student_Code,
    s.Name,
    COALESCE(SUM(CASE WHEN p.Payment_Status = N'Paid' THEN p.Amount ELSE 0 END), 0) AS Total_Paid,
    COALESCE(SUM(CASE WHEN p.Payment_Status = N'Pending' THEN p.Amount ELSE 0 END), 0) AS Total_Pending
FROM dbo.Student s
LEFT JOIN dbo.Student_Payments p ON p.Student_ID = s.Student_ID
GROUP BY s.Student_ID, s.Student_Code, s.Name;
");

            migrationBuilder.Sql(@"
CREATE OR ALTER VIEW dbo.vw_Overdue_Book_Borrowings AS
SELECT
    b.Borrow_ID,
    s.Student_Code,
    s.Name AS Student_Name,
    bk.Title AS Book_Title,
    bc.Copy_ID,
    b.Borrow_Date,
    b.Due_Date
FROM dbo.Student_Borrowings b
JOIN dbo.Student s ON s.Student_ID = b.Student_ID
JOIN dbo.Book_Copies bc ON bc.Copy_ID = b.Copy_ID
JOIN dbo.Book bk ON bk.Book_ID = bc.Book_ID
WHERE b.Return_Date IS NULL
  AND b.Due_Date < CAST(GETDATE() AS DATE);
");

            migrationBuilder.Sql(@"
CREATE OR ALTER PROCEDURE dbo.sp_RecordStudentPayment
    @Student_ID INT,
    @Fee_ID INT = NULL,
    @Amount DECIMAL(12,2),
    @Payment_Type NVARCHAR(100),
    @Payment_Method NVARCHAR(50),
    @Receipt_Number NVARCHAR(50),
    @Notes NVARCHAR(255) = NULL,
    @Recorded_By_User_Id NVARCHAR(450) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @Amount <= 0
    BEGIN
        THROW 50001, N'Payment amount must be greater than zero.', 1;
    END

    BEGIN TRANSACTION;

    INSERT INTO dbo.Student_Payments
        (Student_ID, Fee_ID, Payment_Date, Amount, Payment_Type, Payment_Method, Payment_Status, Receipt_Number, Notes, Recorded_By_User_Id, Created_At)
    VALUES
        (@Student_ID, @Fee_ID, CAST(GETDATE() AS DATE), @Amount, @Payment_Type, @Payment_Method, N'Paid', @Receipt_Number, @Notes, @Recorded_By_User_Id, SYSUTCDATETIME());

    DECLARE @NewPaymentId INT = SCOPE_IDENTITY();

    IF @Fee_ID IS NOT NULL
    BEGIN
        UPDATE dbo.Student_Fees
        SET Paid_Amount = Paid_Amount + @Amount,
            Fee_Status = CASE
                WHEN Paid_Amount + @Amount >= Total_Amount THEN N'Paid'
                WHEN Paid_Amount + @Amount > 0 THEN N'Partial'
                ELSE N'Pending'
            END
        WHERE Fee_ID = @Fee_ID AND Student_ID = @Student_ID;
    END

    COMMIT TRANSACTION;
    SELECT @NewPaymentId AS Payment_ID;
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.sp_RecordStudentPayment;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Overdue_Book_Borrowings;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Student_Payment_Summary;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Department_Student_Count;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_Dashboard_Overview;");
        }
    }
}
