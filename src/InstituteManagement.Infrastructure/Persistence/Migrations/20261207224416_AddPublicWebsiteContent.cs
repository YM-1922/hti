using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InstituteManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPublicWebsiteContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Public_Contact_Messages",
                columns: table => new
                {
                    Public_Contact_Message_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: false),
                    Submitted_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Is_Handled = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Public_Contact_Messages", x => x.Public_Contact_Message_ID);
                });

            migrationBuilder.CreateTable(
                name: "Public_Faculty_Profiles",
                columns: table => new
                {
                    Public_Faculty_Profile_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Dept_ID = table.Column<int>(type: "int", nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    AcademicTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Specialization = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: true),
                    Biography = table.Column<string>(type: "nvarchar(1200)", maxLength: 1200, nullable: true),
                    Is_Published = table.Column<bool>(type: "bit", nullable: false),
                    Display_Order = table.Column<int>(type: "int", nullable: false),
                    Updated_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Public_Faculty_Profiles", x => x.Public_Faculty_Profile_ID);
                    table.ForeignKey(
                        name: "FK_Public_Faculty_Profiles_Department_Dept_ID",
                        column: x => x.Dept_ID,
                        principalTable: "Department",
                        principalColumn: "Dept_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Public_Contact_Messages_Is_Handled_Submitted_At",
                table: "Public_Contact_Messages",
                columns: new[] { "Is_Handled", "Submitted_At" });

            migrationBuilder.CreateIndex(
                name: "IX_Public_Faculty_Profiles_Dept_ID",
                table: "Public_Faculty_Profiles",
                column: "Dept_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Public_Faculty_Profiles_Is_Published_Display_Order",
                table: "Public_Faculty_Profiles",
                columns: new[] { "Is_Published", "Display_Order" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Public_Contact_Messages");

            migrationBuilder.DropTable(
                name: "Public_Faculty_Profiles");
        }
    }
}
