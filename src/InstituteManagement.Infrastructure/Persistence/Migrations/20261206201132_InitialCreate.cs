using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InstituteManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentScope = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Audit_Logs",
                columns: table => new
                {
                    Audit_ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    User_Id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    User_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Action = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Entity_Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Entity_ID = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Details = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ip_Address = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Audit_Logs", x => x.Audit_ID);
                });

            migrationBuilder.CreateTable(
                name: "Institute",
                columns: table => new
                {
                    Institute_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute_Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Institute_Name_En = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Website = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Logo_Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Institute", x => x.Institute_ID);
                });

            migrationBuilder.CreateTable(
                name: "Marketing_Campaigns",
                columns: table => new
                {
                    Campaign_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Campaign_Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Channel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Budget = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Leads_Count = table.Column<int>(type: "int", nullable: false),
                    Start_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    End_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Marketing_Campaigns", x => x.Campaign_ID);
                });

            migrationBuilder.CreateTable(
                name: "Public_Announcements",
                columns: table => new
                {
                    Announcement_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Target_Audience = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Event_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Partner_Organization = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Is_Published = table.Column<bool>(type: "bit", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Public_Announcements", x => x.Announcement_ID);
                });

            migrationBuilder.CreateTable(
                name: "Support_Tickets",
                columns: table => new
                {
                    Ticket_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ticket_Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Department_Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Requester_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Resolved_At = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Support_Tickets", x => x.Ticket_ID);
                });

            migrationBuilder.CreateTable(
                name: "System_Notifications",
                columns: table => new
                {
                    Notification_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    User_Id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Target_Role = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Notification_Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Is_Read = table.Column<bool>(type: "bit", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_System_Notifications", x => x.Notification_ID);
                });

            migrationBuilder.CreateTable(
                name: "System_Settings",
                columns: table => new
                {
                    Setting_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Setting_Key = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SettingValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Updated_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_System_Settings", x => x.Setting_ID);
                });

            migrationBuilder.CreateTable(
                name: "Youth_Activities",
                columns: table => new
                {
                    Activity_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Activity_Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Activity_Type = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Activity_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Supervisor_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Max_Participants = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Youth_Activities", x => x.Activity_ID);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Academic_Terms",
                columns: table => new
                {
                    Term_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute_ID = table.Column<int>(type: "int", nullable: false),
                    Academic_Year_Label = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Semester_Name = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Start_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    End_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Is_Current = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Academic_Terms", x => x.Term_ID);
                    table.ForeignKey(
                        name: "FK_Academic_Terms_Institute_Institute_ID",
                        column: x => x.Institute_ID,
                        principalTable: "Institute",
                        principalColumn: "Institute_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Administration",
                columns: table => new
                {
                    Administration_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute_ID = table.Column<int>(type: "int", nullable: false),
                    Administration_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Administration_Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Head_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Administration", x => x.Administration_ID);
                    table.ForeignKey(
                        name: "FK_Administration_Institute_Institute_ID",
                        column: x => x.Institute_ID,
                        principalTable: "Institute",
                        principalColumn: "Institute_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cafeteria",
                columns: table => new
                {
                    Cafeteria_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute_ID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cafeteria", x => x.Cafeteria_ID);
                    table.ForeignKey(
                        name: "FK_Cafeteria_Institute_Institute_ID",
                        column: x => x.Institute_ID,
                        principalTable: "Institute",
                        principalColumn: "Institute_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cleaning_Staff",
                columns: table => new
                {
                    Cleaning_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute_ID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Hire_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Employment_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cleaning_Staff", x => x.Cleaning_ID);
                    table.CheckConstraint("CK_CleaningStaff_Salary", "[Salary] >= 0");
                    table.ForeignKey(
                        name: "FK_Cleaning_Staff_Institute_Institute_ID",
                        column: x => x.Institute_ID,
                        principalTable: "Institute",
                        principalColumn: "Institute_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Department",
                columns: table => new
                {
                    Dept_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute_ID = table.Column<int>(type: "int", nullable: false),
                    Dept_Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Dept_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Dept_Name_En = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Is_Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department", x => x.Dept_ID);
                    table.ForeignKey(
                        name: "FK_Department_Institute_Institute_ID",
                        column: x => x.Institute_ID,
                        principalTable: "Institute",
                        principalColumn: "Institute_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Library",
                columns: table => new
                {
                    Library_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute_ID = table.Column<int>(type: "int", nullable: false),
                    Library_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Library", x => x.Library_ID);
                    table.ForeignKey(
                        name: "FK_Library_Institute_Institute_ID",
                        column: x => x.Institute_ID,
                        principalTable: "Institute",
                        principalColumn: "Institute_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Room",
                columns: table => new
                {
                    Room_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute_ID = table.Column<int>(type: "int", nullable: false),
                    Room_Number = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Room_Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Room", x => x.Room_ID);
                    table.CheckConstraint("CK_Room_Capacity", "[Capacity] >= 0");
                    table.ForeignKey(
                        name: "FK_Room_Institute_Institute_ID",
                        column: x => x.Institute_ID,
                        principalTable: "Institute",
                        principalColumn: "Institute_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Security_Staff",
                columns: table => new
                {
                    Security_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute_ID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Hire_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Shift = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Assigned_Gate = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Employment_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Security_Staff", x => x.Security_ID);
                    table.CheckConstraint("CK_SecurityStaff_Salary", "[Salary] >= 0");
                    table.ForeignKey(
                        name: "FK_Security_Staff_Institute_Institute_ID",
                        column: x => x.Institute_ID,
                        principalTable: "Institute",
                        principalColumn: "Institute_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Alumni_Affairs",
                columns: table => new
                {
                    Alumni_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Administration_ID = table.Column<int>(type: "int", nullable: false),
                    Department_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alumni_Affairs", x => x.Alumni_ID);
                    table.ForeignKey(
                        name: "FK_Alumni_Affairs_Administration_Administration_ID",
                        column: x => x.Administration_ID,
                        principalTable: "Administration",
                        principalColumn: "Administration_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Board_Of_Directors",
                columns: table => new
                {
                    Board_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Administration_ID = table.Column<int>(type: "int", nullable: false),
                    Board_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Meeting_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Board_Of_Directors", x => x.Board_ID);
                    table.ForeignKey(
                        name: "FK_Board_Of_Directors_Administration_Administration_ID",
                        column: x => x.Administration_ID,
                        principalTable: "Administration",
                        principalColumn: "Administration_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Department_Employees",
                columns: table => new
                {
                    Employee_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Administration_ID = table.Column<int>(type: "int", nullable: false),
                    Full_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Job_Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Hire_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    User_Id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Department_Employees", x => x.Employee_ID);
                    table.ForeignKey(
                        name: "FK_Department_Employees_Administration_Administration_ID",
                        column: x => x.Administration_ID,
                        principalTable: "Administration",
                        principalColumn: "Administration_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Financial_Affairs",
                columns: table => new
                {
                    Financial_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Administration_ID = table.Column<int>(type: "int", nullable: false),
                    Department_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Budget = table.Column<decimal>(type: "decimal(14,2)", precision: 14, scale: 2, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Financial_Affairs", x => x.Financial_ID);
                    table.CheckConstraint("CK_Financial_Budget", "[Budget] >= 0");
                    table.ForeignKey(
                        name: "FK_Financial_Affairs_Administration_Administration_ID",
                        column: x => x.Administration_ID,
                        principalTable: "Administration",
                        principalColumn: "Administration_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "General_Administration",
                columns: table => new
                {
                    General_Admin_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Administration_ID = table.Column<int>(type: "int", nullable: false),
                    Department_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_General_Administration", x => x.General_Admin_ID);
                    table.ForeignKey(
                        name: "FK_General_Administration_Administration_Administration_ID",
                        column: x => x.Administration_ID,
                        principalTable: "Administration",
                        principalColumn: "Administration_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "IT_Department",
                columns: table => new
                {
                    IT_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Administration_ID = table.Column<int>(type: "int", nullable: false),
                    Department_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IT_Department", x => x.IT_ID);
                    table.ForeignKey(
                        name: "FK_IT_Department_Administration_Administration_ID",
                        column: x => x.Administration_ID,
                        principalTable: "Administration",
                        principalColumn: "Administration_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Product_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cafeteria_ID = table.Column<int>(type: "int", nullable: false),
                    Product_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Availability_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Product_ID);
                    table.CheckConstraint("CK_Products_Price", "[Price] >= 0");
                    table.ForeignKey(
                        name: "FK_Products_Cafeteria_Cafeteria_ID",
                        column: x => x.Cafeteria_ID,
                        principalTable: "Cafeteria",
                        principalColumn: "Cafeteria_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Academic_Staff",
                columns: table => new
                {
                    Academic_Staff_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute_ID = table.Column<int>(type: "int", nullable: false),
                    Dept_ID = table.Column<int>(type: "int", nullable: false),
                    Administration_ID = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Salary = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Hire_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Academic_Rank = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Specialization = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    User_Id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Is_Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Academic_Staff", x => x.Academic_Staff_ID);
                    table.CheckConstraint("CK_AcademicStaff_Salary", "[Salary] >= 0");
                    table.ForeignKey(
                        name: "FK_Academic_Staff_Administration_Administration_ID",
                        column: x => x.Administration_ID,
                        principalTable: "Administration",
                        principalColumn: "Administration_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Academic_Staff_Department_Dept_ID",
                        column: x => x.Dept_ID,
                        principalTable: "Department",
                        principalColumn: "Dept_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Academic_Staff_Institute_Institute_ID",
                        column: x => x.Institute_ID,
                        principalTable: "Institute",
                        principalColumn: "Institute_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Course",
                columns: table => new
                {
                    Course_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Dept_ID = table.Column<int>(type: "int", nullable: false),
                    Course_Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Course_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Credits = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                    Academic_Year = table.Column<byte>(type: "tinyint", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Is_Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Course", x => x.Course_ID);
                    table.CheckConstraint("CK_Course_Credits", "[Credits] >= 0");
                    table.ForeignKey(
                        name: "FK_Course_Department_Dept_ID",
                        column: x => x.Dept_ID,
                        principalTable: "Department",
                        principalColumn: "Dept_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Student",
                columns: table => new
                {
                    Student_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Dept_ID = table.Column<int>(type: "int", nullable: false),
                    Student_Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    National_ID = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Birth_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Gender = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Admission_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Academic_Year = table.Column<byte>(type: "tinyint", nullable: true),
                    Study_Stage = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Profile_Picture_Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    User_Id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Is_Deleted = table.Column<bool>(type: "bit", nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student", x => x.Student_ID);
                    table.CheckConstraint("CK_Student_Academic_Year", "[Academic_Year] IS NULL OR ([Academic_Year] BETWEEN 1 AND 4)");
                    table.CheckConstraint("CK_Student_Status", "[Status] IN ('Active','Graduated','Suspended','Withdrawn')");
                    table.ForeignKey(
                        name: "FK_Student_Department_Dept_ID",
                        column: x => x.Dept_ID,
                        principalTable: "Department",
                        principalColumn: "Dept_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Book",
                columns: table => new
                {
                    Book_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Library_ID = table.Column<int>(type: "int", nullable: false),
                    ISBN = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Publisher = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Publication_Year = table.Column<short>(type: "smallint", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Is_Deleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Book", x => x.Book_ID);
                    table.ForeignKey(
                        name: "FK_Book_Library_Library_ID",
                        column: x => x.Library_ID,
                        principalTable: "Library",
                        principalColumn: "Library_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Laboratory",
                columns: table => new
                {
                    Lab_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Room_ID = table.Column<int>(type: "int", nullable: false),
                    Dept_ID = table.Column<int>(type: "int", nullable: true),
                    Lab_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Lab_Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Laboratory", x => x.Lab_ID);
                    table.ForeignKey(
                        name: "FK_Laboratory_Department_Dept_ID",
                        column: x => x.Dept_ID,
                        principalTable: "Department",
                        principalColumn: "Dept_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Laboratory_Room_Room_ID",
                        column: x => x.Room_ID,
                        principalTable: "Room",
                        principalColumn: "Room_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Security_Incidents",
                columns: table => new
                {
                    Incident_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Security_ID = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Severity = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Incident_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Resolution_Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Security_Incidents", x => x.Incident_ID);
                    table.ForeignKey(
                        name: "FK_Security_Incidents_Security_Staff_Security_ID",
                        column: x => x.Security_ID,
                        principalTable: "Security_Staff",
                        principalColumn: "Security_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Visitor_Logs",
                columns: table => new
                {
                    Visitor_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Visitor_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    National_ID = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Purpose = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Visited_Department = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Check_In = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Check_Out = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Recorded_By_Security_ID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visitor_Logs", x => x.Visitor_ID);
                    table.ForeignKey(
                        name: "FK_Visitor_Logs_Security_Staff_Recorded_By_Security_ID",
                        column: x => x.Recorded_By_Security_ID,
                        principalTable: "Security_Staff",
                        principalColumn: "Security_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "IT_Assets",
                columns: table => new
                {
                    Asset_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IT_ID = table.Column<int>(type: "int", nullable: true),
                    Asset_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Asset_Type = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Serial_Number = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Assigned_Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Purchase_Date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IT_Assets", x => x.Asset_ID);
                    table.ForeignKey(
                        name: "FK_IT_Assets_IT_Department_IT_ID",
                        column: x => x.IT_ID,
                        principalTable: "IT_Department",
                        principalColumn: "IT_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Exam_Committees",
                columns: table => new
                {
                    Committee_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Term_ID = table.Column<int>(type: "int", nullable: false),
                    Committee_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Head_Staff_ID = table.Column<int>(type: "int", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exam_Committees", x => x.Committee_ID);
                    table.ForeignKey(
                        name: "FK_Exam_Committees_Academic_Staff_Head_Staff_ID",
                        column: x => x.Head_Staff_ID,
                        principalTable: "Academic_Staff",
                        principalColumn: "Academic_Staff_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Exam_Committees_Academic_Terms_Term_ID",
                        column: x => x.Term_ID,
                        principalTable: "Academic_Terms",
                        principalColumn: "Term_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Course_Section",
                columns: table => new
                {
                    Section_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Course_ID = table.Column<int>(type: "int", nullable: false),
                    Term_ID = table.Column<int>(type: "int", nullable: false),
                    Academic_Staff_ID = table.Column<int>(type: "int", nullable: false),
                    Room_ID = table.Column<int>(type: "int", nullable: true),
                    Section_Number = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Start_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    End_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Duration = table.Column<int>(type: "int", nullable: true),
                    Degree = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Course_Section", x => x.Section_ID);
                    table.ForeignKey(
                        name: "FK_Course_Section_Academic_Staff_Academic_Staff_ID",
                        column: x => x.Academic_Staff_ID,
                        principalTable: "Academic_Staff",
                        principalColumn: "Academic_Staff_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Course_Section_Academic_Terms_Term_ID",
                        column: x => x.Term_ID,
                        principalTable: "Academic_Terms",
                        principalColumn: "Term_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Course_Section_Course_Course_ID",
                        column: x => x.Course_ID,
                        principalTable: "Course",
                        principalColumn: "Course_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Course_Section_Room_Room_ID",
                        column: x => x.Room_ID,
                        principalTable: "Room",
                        principalColumn: "Room_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Activity_Registrations",
                columns: table => new
                {
                    Registration_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Activity_ID = table.Column<int>(type: "int", nullable: false),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Registration_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Attendance_Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Award_Or_Notes = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activity_Registrations", x => x.Registration_ID);
                    table.ForeignKey(
                        name: "FK_Activity_Registrations_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Activity_Registrations_Youth_Activities_Activity_ID",
                        column: x => x.Activity_ID,
                        principalTable: "Youth_Activities",
                        principalColumn: "Activity_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Student_Disciplinary_Records",
                columns: table => new
                {
                    Record_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Incident_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Violation_Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Penalty = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student_Disciplinary_Records", x => x.Record_ID);
                    table.ForeignKey(
                        name: "FK_Student_Disciplinary_Records_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Student_Documents",
                columns: table => new
                {
                    Document_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Document_Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    File_Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    File_Path = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Upload_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Document_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student_Documents", x => x.Document_ID);
                    table.ForeignKey(
                        name: "FK_Student_Documents_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Student_Fees",
                columns: table => new
                {
                    Fee_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Term_ID = table.Column<int>(type: "int", nullable: true),
                    Fee_Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Total_Amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Paid_Amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Due_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Fee_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student_Fees", x => x.Fee_ID);
                    table.CheckConstraint("CK_StudentFees_Amounts", "[Total_Amount] > 0 AND [Paid_Amount] >= 0");
                    table.ForeignKey(
                        name: "FK_Student_Fees_Academic_Terms_Term_ID",
                        column: x => x.Term_ID,
                        principalTable: "Academic_Terms",
                        principalColumn: "Term_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Student_Fees_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Student_Guardians",
                columns: table => new
                {
                    Guardian_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Full_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    National_ID = table.Column<string>(type: "nvarchar(14)", maxLength: 14, nullable: true),
                    Occupation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student_Guardians", x => x.Guardian_ID);
                    table.ForeignKey(
                        name: "FK_Student_Guardians_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Student_Transfers",
                columns: table => new
                {
                    Transfer_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    From_Dept_ID = table.Column<int>(type: "int", nullable: true),
                    To_Dept_ID = table.Column<int>(type: "int", nullable: true),
                    External_Institute = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Transfer_Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Transfer_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Approval_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student_Transfers", x => x.Transfer_ID);
                    table.ForeignKey(
                        name: "FK_Student_Transfers_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Training",
                columns: table => new
                {
                    Training_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Dept_ID = table.Column<int>(type: "int", nullable: false),
                    Supervisor_ID = table.Column<int>(type: "int", nullable: true),
                    Training_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Training_Provider = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Start_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    End_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Training_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Training", x => x.Training_ID);
                    table.ForeignKey(
                        name: "FK_Training_Academic_Staff_Supervisor_ID",
                        column: x => x.Supervisor_ID,
                        principalTable: "Academic_Staff",
                        principalColumn: "Academic_Staff_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Training_Department_Dept_ID",
                        column: x => x.Dept_ID,
                        principalTable: "Department",
                        principalColumn: "Dept_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Training_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Book_Copies",
                columns: table => new
                {
                    Copy_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Book_ID = table.Column<int>(type: "int", nullable: false),
                    Shelf_Number = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Copy_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Book_Copies", x => x.Copy_ID);
                    table.ForeignKey(
                        name: "FK_Book_Copies_Book_Book_ID",
                        column: x => x.Book_ID,
                        principalTable: "Book",
                        principalColumn: "Book_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Equipment",
                columns: table => new
                {
                    Equipment_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Lab_ID = table.Column<int>(type: "int", nullable: false),
                    Equipment_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Equipment_Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Serial_Number = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Equipment_Condition = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Purchase_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Last_Maintenance_Date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipment", x => x.Equipment_ID);
                    table.ForeignKey(
                        name: "FK_Equipment_Laboratory_Lab_ID",
                        column: x => x.Lab_ID,
                        principalTable: "Laboratory",
                        principalColumn: "Lab_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Exam_Results",
                columns: table => new
                {
                    Exam_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Section_ID = table.Column<int>(type: "int", nullable: false),
                    Committee_ID = table.Column<int>(type: "int", nullable: true),
                    Exam_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Max_Mark = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    Exam_Type = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Is_Published = table.Column<bool>(type: "bit", nullable: false),
                    Published_At = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Published_By_User_Id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exam_Results", x => x.Exam_ID);
                    table.CheckConstraint("CK_ExamResults_MaxMark", "[Max_Mark] > 0");
                    table.ForeignKey(
                        name: "FK_Exam_Results_Course_Section_Section_ID",
                        column: x => x.Section_ID,
                        principalTable: "Course_Section",
                        principalColumn: "Section_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Exam_Results_Exam_Committees_Committee_ID",
                        column: x => x.Committee_ID,
                        principalTable: "Exam_Committees",
                        principalColumn: "Committee_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Student_Enrollment",
                columns: table => new
                {
                    Enrollment_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Section_ID = table.Column<int>(type: "int", nullable: false),
                    Enrollment_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Enrollment_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student_Enrollment", x => x.Enrollment_ID);
                    table.ForeignKey(
                        name: "FK_Student_Enrollment_Course_Section_Section_ID",
                        column: x => x.Section_ID,
                        principalTable: "Course_Section",
                        principalColumn: "Section_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Student_Enrollment_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Timetables",
                columns: table => new
                {
                    Timetable_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Section_ID = table.Column<int>(type: "int", nullable: false),
                    Day_Of_Week = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Start_Time = table.Column<TimeOnly>(type: "time", nullable: false),
                    End_Time = table.Column<TimeOnly>(type: "time", nullable: false),
                    Room_ID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Timetables", x => x.Timetable_ID);
                    table.ForeignKey(
                        name: "FK_Timetables_Course_Section_Section_ID",
                        column: x => x.Section_ID,
                        principalTable: "Course_Section",
                        principalColumn: "Section_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Timetables_Room_Room_ID",
                        column: x => x.Room_ID,
                        principalTable: "Room",
                        principalColumn: "Room_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Student_Payments",
                columns: table => new
                {
                    Payment_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Financial_ID = table.Column<int>(type: "int", nullable: true),
                    Fee_ID = table.Column<int>(type: "int", nullable: true),
                    Payment_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Payment_Type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Payment_Method = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Payment_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Receipt_Number = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Recorded_By_User_Id = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    Created_At = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student_Payments", x => x.Payment_ID);
                    table.CheckConstraint("CK_StudentPayments_Amount", "[Amount] > 0");
                    table.ForeignKey(
                        name: "FK_Student_Payments_Financial_Affairs_Financial_ID",
                        column: x => x.Financial_ID,
                        principalTable: "Financial_Affairs",
                        principalColumn: "Financial_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Student_Payments_Student_Fees_Fee_ID",
                        column: x => x.Fee_ID,
                        principalTable: "Student_Fees",
                        principalColumn: "Fee_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Student_Payments_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Student_Borrowings",
                columns: table => new
                {
                    Borrow_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Copy_ID = table.Column<int>(type: "int", nullable: false),
                    Borrow_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Due_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Return_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Borrow_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student_Borrowings", x => x.Borrow_ID);
                    table.ForeignKey(
                        name: "FK_Student_Borrowings_Book_Copies_Copy_ID",
                        column: x => x.Copy_ID,
                        principalTable: "Book_Copies",
                        principalColumn: "Copy_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Student_Borrowings_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Maintenance_Requests",
                columns: table => new
                {
                    Request_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Equipment_ID = table.Column<int>(type: "int", nullable: true),
                    Room_ID = table.Column<int>(type: "int", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Priority = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Requested_Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Resolved_Date = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maintenance_Requests", x => x.Request_ID);
                    table.ForeignKey(
                        name: "FK_Maintenance_Requests_Equipment_Equipment_ID",
                        column: x => x.Equipment_ID,
                        principalTable: "Equipment",
                        principalColumn: "Equipment_ID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Maintenance_Requests_Room_Room_ID",
                        column: x => x.Room_ID,
                        principalTable: "Room",
                        principalColumn: "Room_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Exam_Schedules",
                columns: table => new
                {
                    Schedule_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Exam_ID = table.Column<int>(type: "int", nullable: false),
                    Room_ID = table.Column<int>(type: "int", nullable: true),
                    Exam_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Start_Time = table.Column<TimeOnly>(type: "time", nullable: false),
                    End_Time = table.Column<TimeOnly>(type: "time", nullable: false),
                    Invigilator_Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exam_Schedules", x => x.Schedule_ID);
                    table.ForeignKey(
                        name: "FK_Exam_Schedules_Exam_Results_Exam_ID",
                        column: x => x.Exam_ID,
                        principalTable: "Exam_Results",
                        principalColumn: "Exam_ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Exam_Schedules_Room_Room_ID",
                        column: x => x.Room_ID,
                        principalTable: "Room",
                        principalColumn: "Room_ID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Student_Results",
                columns: table => new
                {
                    Result_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Exam_ID = table.Column<int>(type: "int", nullable: false),
                    Student_ID = table.Column<int>(type: "int", nullable: false),
                    Practical_Mark = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    Theoretical_Mark = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    Mark = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false),
                    Grade = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    Result_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Student_Results", x => x.Result_ID);
                    table.CheckConstraint("CK_StudentResults_Mark", "[Mark] >= 0");
                    table.ForeignKey(
                        name: "FK_Student_Results_Exam_Results_Exam_ID",
                        column: x => x.Exam_ID,
                        principalTable: "Exam_Results",
                        principalColumn: "Exam_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Student_Results_Student_Student_ID",
                        column: x => x.Student_ID,
                        principalTable: "Student",
                        principalColumn: "Student_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Attendance",
                columns: table => new
                {
                    Attendance_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Enrollment_ID = table.Column<int>(type: "int", nullable: false),
                    Attendance_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Attendance_Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendance", x => x.Attendance_ID);
                    table.ForeignKey(
                        name: "FK_Attendance_Student_Enrollment_Enrollment_ID",
                        column: x => x.Enrollment_ID,
                        principalTable: "Student_Enrollment",
                        principalColumn: "Enrollment_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "idx_staff_department",
                table: "Academic_Staff",
                column: "Dept_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Academic_Staff_Administration_ID",
                table: "Academic_Staff",
                column: "Administration_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Academic_Staff_Email",
                table: "Academic_Staff",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Academic_Staff_Institute_ID",
                table: "Academic_Staff",
                column: "Institute_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Academic_Terms_Institute_ID_Academic_Year_Label_Semester_Name",
                table: "Academic_Terms",
                columns: new[] { "Institute_ID", "Academic_Year_Label", "Semester_Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Activity_Registrations_Activity_ID_Student_ID",
                table: "Activity_Registrations",
                columns: new[] { "Activity_ID", "Student_ID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Activity_Registrations_Student_ID",
                table: "Activity_Registrations",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Administration_Institute_ID",
                table: "Administration",
                column: "Institute_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Alumni_Affairs_Administration_ID",
                table: "Alumni_Affairs",
                column: "Administration_ID");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_Enrollment_ID_Attendance_Date",
                table: "Attendance",
                columns: new[] { "Enrollment_ID", "Attendance_Date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Board_Of_Directors_Administration_ID",
                table: "Board_Of_Directors",
                column: "Administration_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Book_Library_ID_ISBN",
                table: "Book",
                columns: new[] { "Library_ID", "ISBN" },
                unique: true,
                filter: "[ISBN] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Book_Copies_Book_ID",
                table: "Book_Copies",
                column: "Book_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Cafeteria_Institute_ID",
                table: "Cafeteria",
                column: "Institute_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Cleaning_Staff_Email",
                table: "Cleaning_Staff",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Cleaning_Staff_Institute_ID",
                table: "Cleaning_Staff",
                column: "Institute_ID");

            migrationBuilder.CreateIndex(
                name: "idx_course_department",
                table: "Course",
                column: "Dept_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Course_Course_Code",
                table: "Course",
                column: "Course_Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_section_term",
                table: "Course_Section",
                column: "Term_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Course_Section_Academic_Staff_ID",
                table: "Course_Section",
                column: "Academic_Staff_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Course_Section_Course_ID_Term_ID_Section_Number",
                table: "Course_Section",
                columns: new[] { "Course_ID", "Term_ID", "Section_Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Course_Section_Room_ID",
                table: "Course_Section",
                column: "Room_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Department_Institute_ID_Dept_Name",
                table: "Department",
                columns: new[] { "Institute_ID", "Dept_Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Department_Employees_Administration_ID",
                table: "Department_Employees",
                column: "Administration_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Equipment_Lab_ID",
                table: "Equipment",
                column: "Lab_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_Committees_Head_Staff_ID",
                table: "Exam_Committees",
                column: "Head_Staff_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_Committees_Term_ID",
                table: "Exam_Committees",
                column: "Term_ID");

            migrationBuilder.CreateIndex(
                name: "idx_exam_section_date",
                table: "Exam_Results",
                columns: new[] { "Section_ID", "Exam_Date" });

            migrationBuilder.CreateIndex(
                name: "IX_Exam_Results_Committee_ID",
                table: "Exam_Results",
                column: "Committee_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_Schedules_Exam_ID",
                table: "Exam_Schedules",
                column: "Exam_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Exam_Schedules_Room_ID",
                table: "Exam_Schedules",
                column: "Room_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Financial_Affairs_Administration_ID",
                table: "Financial_Affairs",
                column: "Administration_ID");

            migrationBuilder.CreateIndex(
                name: "IX_General_Administration_Administration_ID",
                table: "General_Administration",
                column: "Administration_ID");

            migrationBuilder.CreateIndex(
                name: "IX_IT_Assets_IT_ID",
                table: "IT_Assets",
                column: "IT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_IT_Department_Administration_ID",
                table: "IT_Department",
                column: "Administration_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Laboratory_Dept_ID",
                table: "Laboratory",
                column: "Dept_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Laboratory_Room_ID",
                table: "Laboratory",
                column: "Room_ID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Library_Institute_ID_Library_Name",
                table: "Library",
                columns: new[] { "Institute_ID", "Library_Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Maintenance_Requests_Equipment_ID",
                table: "Maintenance_Requests",
                column: "Equipment_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Maintenance_Requests_Room_ID",
                table: "Maintenance_Requests",
                column: "Room_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Cafeteria_ID",
                table: "Products",
                column: "Cafeteria_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Room_Institute_ID_Room_Number",
                table: "Room",
                columns: new[] { "Institute_ID", "Room_Number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Security_Incidents_Security_ID",
                table: "Security_Incidents",
                column: "Security_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Security_Staff_Email",
                table: "Security_Staff",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Security_Staff_Institute_ID",
                table: "Security_Staff",
                column: "Institute_ID");

            migrationBuilder.CreateIndex(
                name: "idx_student_admission_date",
                table: "Student",
                column: "Admission_Date");

            migrationBuilder.CreateIndex(
                name: "idx_student_dept_status",
                table: "Student",
                columns: new[] { "Dept_ID", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Student_Email",
                table: "Student",
                column: "Email",
                unique: true,
                filter: "[Email] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Student_National_ID",
                table: "Student",
                column: "National_ID",
                unique: true,
                filter: "[National_ID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Student_Code",
                table: "Student",
                column: "Student_Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_borrow_due_status",
                table: "Student_Borrowings",
                columns: new[] { "Due_Date", "Borrow_Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Student_Borrowings_Copy_ID",
                table: "Student_Borrowings",
                column: "Copy_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Borrowings_Student_ID",
                table: "Student_Borrowings",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Disciplinary_Records_Student_ID",
                table: "Student_Disciplinary_Records",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Documents_Student_ID",
                table: "Student_Documents",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "idx_enrollment_section",
                table: "Student_Enrollment",
                column: "Section_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Enrollment_Student_ID_Section_ID",
                table: "Student_Enrollment",
                columns: new[] { "Student_ID", "Section_ID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Student_Fees_Student_ID",
                table: "Student_Fees",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Fees_Term_ID",
                table: "Student_Fees",
                column: "Term_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Guardians_Student_ID",
                table: "Student_Guardians",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "idx_payment_date_status",
                table: "Student_Payments",
                columns: new[] { "Payment_Date", "Payment_Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Student_Payments_Fee_ID",
                table: "Student_Payments",
                column: "Fee_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Payments_Financial_ID",
                table: "Student_Payments",
                column: "Financial_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Payments_Receipt_Number",
                table: "Student_Payments",
                column: "Receipt_Number",
                unique: true,
                filter: "[Receipt_Number] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Payments_Student_ID",
                table: "Student_Payments",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Results_Exam_ID_Student_ID",
                table: "Student_Results",
                columns: new[] { "Exam_ID", "Student_ID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Student_Results_Student_ID",
                table: "Student_Results",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Student_Transfers_Student_ID",
                table: "Student_Transfers",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "IX_System_Settings_Setting_Key",
                table: "System_Settings",
                column: "Setting_Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Timetables_Room_ID",
                table: "Timetables",
                column: "Room_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Timetables_Section_ID",
                table: "Timetables",
                column: "Section_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Training_Dept_ID",
                table: "Training",
                column: "Dept_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Training_Student_ID",
                table: "Training",
                column: "Student_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Training_Supervisor_ID",
                table: "Training",
                column: "Supervisor_ID");

            migrationBuilder.CreateIndex(
                name: "IX_Visitor_Logs_Recorded_By_Security_ID",
                table: "Visitor_Logs",
                column: "Recorded_By_Security_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Activity_Registrations");

            migrationBuilder.DropTable(
                name: "Alumni_Affairs");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Attendance");

            migrationBuilder.DropTable(
                name: "Audit_Logs");

            migrationBuilder.DropTable(
                name: "Board_Of_Directors");

            migrationBuilder.DropTable(
                name: "Cleaning_Staff");

            migrationBuilder.DropTable(
                name: "Department_Employees");

            migrationBuilder.DropTable(
                name: "Exam_Schedules");

            migrationBuilder.DropTable(
                name: "General_Administration");

            migrationBuilder.DropTable(
                name: "IT_Assets");

            migrationBuilder.DropTable(
                name: "Maintenance_Requests");

            migrationBuilder.DropTable(
                name: "Marketing_Campaigns");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Public_Announcements");

            migrationBuilder.DropTable(
                name: "Security_Incidents");

            migrationBuilder.DropTable(
                name: "Student_Borrowings");

            migrationBuilder.DropTable(
                name: "Student_Disciplinary_Records");

            migrationBuilder.DropTable(
                name: "Student_Documents");

            migrationBuilder.DropTable(
                name: "Student_Guardians");

            migrationBuilder.DropTable(
                name: "Student_Payments");

            migrationBuilder.DropTable(
                name: "Student_Results");

            migrationBuilder.DropTable(
                name: "Student_Transfers");

            migrationBuilder.DropTable(
                name: "Support_Tickets");

            migrationBuilder.DropTable(
                name: "System_Notifications");

            migrationBuilder.DropTable(
                name: "System_Settings");

            migrationBuilder.DropTable(
                name: "Timetables");

            migrationBuilder.DropTable(
                name: "Training");

            migrationBuilder.DropTable(
                name: "Visitor_Logs");

            migrationBuilder.DropTable(
                name: "Youth_Activities");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Student_Enrollment");

            migrationBuilder.DropTable(
                name: "IT_Department");

            migrationBuilder.DropTable(
                name: "Equipment");

            migrationBuilder.DropTable(
                name: "Cafeteria");

            migrationBuilder.DropTable(
                name: "Book_Copies");

            migrationBuilder.DropTable(
                name: "Financial_Affairs");

            migrationBuilder.DropTable(
                name: "Student_Fees");

            migrationBuilder.DropTable(
                name: "Exam_Results");

            migrationBuilder.DropTable(
                name: "Security_Staff");

            migrationBuilder.DropTable(
                name: "Laboratory");

            migrationBuilder.DropTable(
                name: "Book");

            migrationBuilder.DropTable(
                name: "Student");

            migrationBuilder.DropTable(
                name: "Course_Section");

            migrationBuilder.DropTable(
                name: "Exam_Committees");

            migrationBuilder.DropTable(
                name: "Library");

            migrationBuilder.DropTable(
                name: "Course");

            migrationBuilder.DropTable(
                name: "Room");

            migrationBuilder.DropTable(
                name: "Academic_Staff");

            migrationBuilder.DropTable(
                name: "Academic_Terms");

            migrationBuilder.DropTable(
                name: "Administration");

            migrationBuilder.DropTable(
                name: "Department");

            migrationBuilder.DropTable(
                name: "Institute");
        }
    }
}
