using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InstituteManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PhaseThreeManagedFilesAndOtherRevenue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Managed_Files",
                columns: table => new
                {
                    Managed_File_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    OwnerUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    UploadedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    UploadedByName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Is_Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Managed_Files", x => x.Managed_File_ID);
                });

            migrationBuilder.CreateTable(
                name: "Other_Revenue_Categories",
                columns: table => new
                {
                    Other_Revenue_Category_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Other_Revenue_Categories", x => x.Other_Revenue_Category_ID);
                });

            migrationBuilder.CreateTable(
                name: "Managed_File_Versions",
                columns: table => new
                {
                    Managed_File_Version_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Managed_File_ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    OriginalFileName = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    StoragePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    Sha256 = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    UploadedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Uploaded_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Managed_File_Versions", x => x.Managed_File_Version_ID);
                    table.CheckConstraint("CK_ManagedFileVersions_Size", "[SizeBytes] > 0");
                    table.ForeignKey(
                        name: "FK_Managed_File_Versions_Managed_Files_Managed_File_ID",
                        column: x => x.Managed_File_ID,
                        principalTable: "Managed_Files",
                        principalColumn: "Managed_File_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Other_Revenue_Transactions",
                columns: table => new
                {
                    Other_Revenue_Transaction_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionNumber = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Category_ID = table.Column<int>(type: "int", nullable: false),
                    TransactionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    PayerName = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: true),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Other_Revenue_Transactions", x => x.Other_Revenue_Transaction_ID);
                    table.CheckConstraint("CK_OtherRevenue_Amount", "[Amount] > 0");
                    table.ForeignKey(
                        name: "FK_Other_Revenue_Transactions_Other_Revenue_Categories_Category_ID",
                        column: x => x.Category_ID,
                        principalTable: "Other_Revenue_Categories",
                        principalColumn: "Other_Revenue_Category_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Managed_File_Versions_Managed_File_ID_VersionNumber",
                table: "Managed_File_Versions",
                columns: new[] { "Managed_File_ID", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Managed_Files_Category_Is_Deleted_Created_At",
                table: "Managed_Files",
                columns: new[] { "Category", "Is_Deleted", "Created_At" });

            migrationBuilder.CreateIndex(
                name: "IX_Managed_Files_OwnerUserId_Is_Deleted_Created_At",
                table: "Managed_Files",
                columns: new[] { "OwnerUserId", "Is_Deleted", "Created_At" });

            migrationBuilder.CreateIndex(
                name: "IX_Other_Revenue_Categories_Name",
                table: "Other_Revenue_Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Other_Revenue_Transactions_Category_ID",
                table: "Other_Revenue_Transactions",
                column: "Category_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Other_Revenue_Transactions_TransactionDate_Category_ID_Status",
                table: "Other_Revenue_Transactions",
                columns: new[] { "TransactionDate", "Category_ID", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Other_Revenue_Transactions_TransactionNumber",
                table: "Other_Revenue_Transactions",
                column: "TransactionNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Managed_File_Versions");

            migrationBuilder.DropTable(
                name: "Other_Revenue_Transactions");

            migrationBuilder.DropTable(
                name: "Managed_Files");

            migrationBuilder.DropTable(
                name: "Other_Revenue_Categories");
        }
    }
}
