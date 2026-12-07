using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InstituteManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Phase2ExpensesExamNamesAndGradeImportHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Exam_Name",
                table: "Exam_Results",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Expense_Categories",
                columns: table => new
                {
                    ExpenseCategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expense_Categories", x => x.ExpenseCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Grade_Import_Batches",
                columns: table => new
                {
                    GradeImportBatchId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    UploadedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    UploadedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalRows = table.Column<int>(type: "int", nullable: false),
                    SuccessfulRows = table.Column<int>(type: "int", nullable: false),
                    FailedRows = table.Column<int>(type: "int", nullable: false),
                    SkippedRows = table.Column<int>(type: "int", nullable: false),
                    UpdatedRows = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grade_Import_Batches", x => x.GradeImportBatchId);
                    table.ForeignKey(
                        name: "FK_Grade_Import_Batches_Exam_Results_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exam_Results",
                        principalColumn: "Exam_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Institute_Expenses",
                columns: table => new
                {
                    ExpenseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ExpenseCategoryId = table.Column<int>(type: "int", nullable: false),
                    ExpenseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    ResponsibleUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Beneficiary = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    AttachmentPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Institute_Expenses", x => x.ExpenseId);
                    table.CheckConstraint("CK_InstituteExpenses_Amount", "[Amount] > 0");
                    table.ForeignKey(
                        name: "FK_Institute_Expenses_Expense_Categories_ExpenseCategoryId",
                        column: x => x.ExpenseCategoryId,
                        principalTable: "Expense_Categories",
                        principalColumn: "ExpenseCategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Grade_Import_Batch_Rows",
                columns: table => new
                {
                    GradeImportBatchRowId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GradeImportBatchId = table.Column<int>(type: "int", nullable: false),
                    RowNumber = table.Column<int>(type: "int", nullable: false),
                    StudentCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: true),
                    StudentResultId = table.Column<int>(type: "int", nullable: true),
                    PracticalMark = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: true),
                    TheoreticalMark = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ErrorDetails = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Grade_Import_Batch_Rows", x => x.GradeImportBatchRowId);
                    table.ForeignKey(
                        name: "FK_Grade_Import_Batch_Rows_Grade_Import_Batches_GradeImportBatchId",
                        column: x => x.GradeImportBatchId,
                        principalTable: "Grade_Import_Batches",
                        principalColumn: "GradeImportBatchId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Grade_Import_Batch_Rows_Student_Results_StudentResultId",
                        column: x => x.StudentResultId,
                        principalTable: "Student_Results",
                        principalColumn: "Result_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Grade_Import_Batch_Rows_Student_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Expense_Categories_Name",
                table: "Expense_Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Grade_Import_Batch_Rows_GradeImportBatchId_RowNumber",
                table: "Grade_Import_Batch_Rows",
                columns: new[] { "GradeImportBatchId", "RowNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Grade_Import_Batch_Rows_StudentId",
                table: "Grade_Import_Batch_Rows",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Grade_Import_Batch_Rows_StudentResultId",
                table: "Grade_Import_Batch_Rows",
                column: "StudentResultId");

            migrationBuilder.CreateIndex(
                name: "IX_Grade_Import_Batches_ExamId_UploadedAt",
                table: "Grade_Import_Batches",
                columns: new[] { "ExamId", "UploadedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Institute_Expenses_ExpenseCategoryId",
                table: "Institute_Expenses",
                column: "ExpenseCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Institute_Expenses_ExpenseDate_ExpenseCategoryId",
                table: "Institute_Expenses",
                columns: new[] { "ExpenseDate", "ExpenseCategoryId" });

            migrationBuilder.CreateIndex(
                name: "IX_Institute_Expenses_TransactionNumber",
                table: "Institute_Expenses",
                column: "TransactionNumber",
                unique: true);

            migrationBuilder.InsertData(
                table: "Expense_Categories",
                columns: new[] { "Name", "IsActive" },
                values: new object[,]
                {
                    { "رواتب ومكافآت", true },
                    { "صيانة", true },
                    { "مشتريات", true },
                    { "كهرباء ومياه", true },
                    { "أدوات ومستلزمات", true },
                    { "خدمات إدارية", true },
                    { "مصروفات تشغيلية", true },
                    { "أخرى", true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Grade_Import_Batch_Rows");

            migrationBuilder.DropTable(
                name: "Institute_Expenses");

            migrationBuilder.DropTable(
                name: "Grade_Import_Batches");

            migrationBuilder.DropTable(
                name: "Expense_Categories");

            migrationBuilder.DropColumn(
                name: "Exam_Name",
                table: "Exam_Results");
        }
    }
}
