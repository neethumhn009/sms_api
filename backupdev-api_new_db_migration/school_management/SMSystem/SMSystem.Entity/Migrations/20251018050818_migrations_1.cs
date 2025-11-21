using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SMSystem.Entity.Migrations
{
    /// <inheritdoc />
    public partial class migrations_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "dbo");

            migrationBuilder.EnsureSchema(
                name: "adm");

            migrationBuilder.EnsureSchema(
                name: "HRMS");

            migrationBuilder.EnsureSchema(
                name: "Transportation");

            migrationBuilder.CreateTable(
                name: "Accessories",
                columns: table => new
                {
                    AccessoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AccessoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UnitType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Accessories", x => x.AccessoryId);
                });

            migrationBuilder.CreateTable(
                name: "AdminBroadcastMessageSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReceiverRoleId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolId = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminBroadcastMessageSet", x => x.Id);
                });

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
                name: "categories",
                columns: table => new
                {
                    categoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.categoryId);
                });

            migrationBuilder.CreateTable(
                name: "DesignationRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DesignationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DesignationRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DriverChatMessage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReceiverId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Attachments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DriverChatMessage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmailServiceLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FromEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsSent = table.Column<bool>(type: "bit", nullable: false),
                    IsFail = table.Column<bool>(type: "bit", nullable: false),
                    SendAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailServiceLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EntityConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EntityType = table.Column<int>(type: "int", nullable: false),
                    Prefix = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartNumber = table.Column<int>(type: "int", nullable: false),
                    NumberOfDigits = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntityConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Examclasses",
                columns: table => new
                {
                    ExamClassId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Examclasses", x => x.ExamClassId);
                });

            migrationBuilder.CreateTable(
                name: "FeeAdjustmentTypeSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeeAdjustType = table.Column<int>(type: "int", nullable: false),
                    FeeAdjustmentNature = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeAdjustmentTypeSet", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GPSDatas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceIMIENumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RFIDNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSwiped = table.Column<bool>(type: "bit", nullable: false),
                    Latitude = table.Column<decimal>(type: "DECIMAL(9,6)", nullable: true),
                    Longitude = table.Column<decimal>(type: "DECIMAL(9,6)", nullable: true),
                    ActivityStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GPSDatas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MotherTongues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MotherTongues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "nameofstates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_nameofstates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Nationalities",
                columns: table => new
                {
                    NationalityId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Nationalities", x => x.NationalityId);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentCaptureId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailsId);
                });

            migrationBuilder.CreateTable(
                name: "ParentChatsHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttachmentPath = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentChatsHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Religions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Religions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ReportingManagers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ManagerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ManagerType = table.Column<int>(type: "int", nullable: false),
                    AdminId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportingManagers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Residentstatuses",
                columns: table => new
                {
                    ResidentStatusId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Residentstatuses", x => x.ResidentStatusId);
                });

            migrationBuilder.CreateTable(
                name: "RollNoSort",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    SortOption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssignedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RollNoSort", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Schools",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BranchName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PinCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Weekends = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OffLinePayments = table.Column<bool>(type: "bit", nullable: false),
                    OnlineExam = table.Column<bool>(type: "bit", nullable: false),
                    FeeCarryForward = table.Column<bool>(type: "bit", nullable: false),
                    Logo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentPrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherPrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StaffPrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumberOfDigit = table.Column<int>(type: "int", nullable: false),
                    StudentStartingNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherStartingNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StaffStartingNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdmissionNumberPrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdmissionStartingNumber = table.Column<long>(type: "bigint", nullable: false),
                    GeoMethod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    schoolwebsite = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    schoolfound = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    studentcapacity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Numberofteachers = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    currentenrollment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    isPaymentCompleted = table.Column<int>(type: "int", nullable: true),
                    schooltype = table.Column<int>(type: "int", nullable: true),
                    lowestgradeoffered = table.Column<int>(type: "int", nullable: true),
                    highestgradeoffered = table.Column<int>(type: "int", nullable: true),
                    curriculum = table.Column<int>(type: "int", nullable: true),
                    principalname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    principallastname = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    principalEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    principalphone = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Schools", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StoreCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WorkLocation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkLocation", x => x.Id);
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
                name: "Districts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StateId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Districts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Districts_nameofstates_StateId",
                        column: x => x.StateId,
                        principalTable: "nameofstates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Castes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReligionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Castes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Castes_Religions_ReligionId",
                        column: x => x.ReligionId,
                        principalTable: "Religions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AcademicsStage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    levelId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    levelName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    schoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicsStage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcademicsStage_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AcademicYear",
                columns: table => new
                {
                    AcademicYearId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    NumberofTerms = table.Column<int>(type: "int", nullable: false),
                    IsCurrentlyActive = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicYear", x => x.AcademicYearId);
                    table.ForeignKey(
                        name: "FK_AcademicYear_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AdmissionNumberCounters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastAdmissionNumber = table.Column<long>(type: "bigint", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdmissionNumberCounters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AdmissionNumberCounters_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AttendanceDevices",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Location = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DeviceId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceDevices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendanceDevices_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AttendanceRfidDevice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DeviceId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceRfidDevice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendanceRfidDevice_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BoardingPoints",
                columns: table => new
                {
                    BoardingPointId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    BoardingPointName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LocationDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    District = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Pincode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeoMethod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Coordinates = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoardingPoints", x => x.BoardingPointId);
                    table.ForeignKey(
                        name: "FK_BoardingPoints_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BusJourneyConfigs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MorningFromTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    MorningToTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EveningFromTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EveningToTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    Days = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusJourneyConfigs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusJourneyConfigs_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Classes",
                columns: table => new
                {
                    ClassId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Stream = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classes", x => x.ClassId);
                    table.ForeignKey(
                        name: "FK_Classes_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    departmentId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DepartmentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    schoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Departments_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Designations",
                columns: table => new
                {
                    DesignationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    schoolid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Designations", x => x.DesignationId);
                    table.ForeignKey(
                        name: "FK_Designations_Schools_schoolid",
                        column: x => x.schoolid,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Event",
                columns: table => new
                {
                    EventId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Time = table.Column<TimeOnly>(type: "time", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Event", x => x.EventId);
                    table.ForeignKey(
                        name: "FK_Event_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "examCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Examcategory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_examCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_examCategories_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExtraCurriculars",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    schoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraCurriculars", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExtraCurriculars_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeeCatalogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MinimumDistanceRange = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaximumDistanceRange = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Fee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeCatalogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeCatalogs_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeePaymentSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false),
                    PaymentId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentCaptureId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Currency = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeePaymentSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeePaymentSet_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Holidays",
                schema: "adm",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HolidayId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HolidayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Holidays", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Holidays_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LecturesUnassignedAfterTimeTableL1s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Day = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Class = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolSection = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LecturesUnassignedAfterTimeTableL1s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LecturesUnassignedAfterTimeTableL1s_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LecturesUnassignedAfterTimeTableL2s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Day = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Class = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolSection = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LecturesUnassignedAfterTimeTableL2s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LecturesUnassignedAfterTimeTableL2s_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Notificationcontrols",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Enable = table.Column<bool>(type: "bit", nullable: true),
                    NotificationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notificationdescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    parentnotify = table.Column<bool>(type: "bit", nullable: true),
                    teachernotify = table.Column<bool>(type: "bit", nullable: true),
                    drivernotify = table.Column<bool>(type: "bit", nullable: true),
                    Channelsnotification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notificationcontrols", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_Notificationcontrols_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SchoolMasterDataLecturesAssigneds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: true),
                    Class = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DivisionId = table.Column<int>(type: "int", nullable: true),
                    Division = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubjectId = table.Column<int>(type: "int", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Teacher = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LecturesAssigned = table.Column<int>(type: "int", nullable: true),
                    LecturesPerWeek = table.Column<int>(type: "int", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolMasterDataLecturesAssigneds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolMasterDataLecturesAssigneds_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SchoolMasterDataLecturesRemainings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolSection = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Class = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Teacher = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LecturesAssigned = table.Column<int>(type: "int", nullable: true),
                    LecturesPerWeek = table.Column<int>(type: "int", nullable: true),
                    LectureRemaining = table.Column<int>(type: "int", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolMasterDataLecturesRemainings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolMasterDataLecturesRemainings_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SchoolTimeTableL1s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolSection = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolDivision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolPeriod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeekDay = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Teacher = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolTimeTableL1s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolTimeTableL1s_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SchoolTimeTableL2s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolSection = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolDivision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolPeriod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeekDay = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Teacher = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolTimeTableL2s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SchoolTimeTableL2s_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Skills_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SpcTemplates",
                columns: table => new
                {
                    TemplateId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateTitle = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    PrimaryText = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    SecondaryText = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ReportTitle = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RankBadgeText = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Cognitive = table.Column<bool>(type: "bit", nullable: true),
                    Competency = table.Column<bool>(type: "bit", nullable: true),
                    Remarks = table.Column<bool>(type: "bit", nullable: true),
                    Signature = table.Column<bool>(type: "bit", nullable: true),
                    FooterText = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcTemplates", x => x.TemplateId);
                    table.ForeignKey(
                        name: "FK_SpcTemplates_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sports_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentTeacherRfidTable",
                schema: "Transportation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RFID = table.Column<long>(type: "bigint", nullable: false),
                    PersonId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonType = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTeacherRfidTable", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentTeacherRfidTable_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Survey",
                columns: table => new
                {
                    SurveyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Survey", x => x.SurveyId);
                    table.ForeignKey(
                        name: "FK_Survey_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TimetableConfigs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Parameter = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DataValue = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimetableConfigs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimetableConfigs_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "VehicleEmergencyContacts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Number = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsSOS = table.Column<bool>(type: "bit", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleEmergencyContacts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VehicleEmergencyContacts_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    schoolId = table.Column<int>(type: "int", nullable: false),
                    vehicleNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    type = table.Column<int>(type: "int", nullable: false),
                    registrationNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VehicleModel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    manufacturedate = table.Column<DateOnly>(type: "date", nullable: true),
                    VehicleMake = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    seatcapacity = table.Column<int>(type: "int", nullable: false),
                    lastServiceDate = table.Column<DateOnly>(type: "date", nullable: true),
                    nextServiceDueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    insuranceNO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    insuranceExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    pollutionControlCertificateNO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PUCExpiryDate = table.Column<DateOnly>(type: "date", nullable: true),
                    fueltype = table.Column<int>(type: "int", nullable: true),
                    odometerReading = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    vehicleRegistrationDoc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    insuranceDocument = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PUCcertificates = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    fitnesscertificate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    driversLicense = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusImageName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_vehicles_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WeeklySchoolTimeTableL1s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WeekNumber = table.Column<int>(type: "int", nullable: true),
                    SchoolSection = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolDivision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolPeriod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeekDay = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Teacher = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeeklySchoolTimeTableL1s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeeklySchoolTimeTableL1s_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WeeklySchoolTimeTableL2s",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WeekNumber = table.Column<int>(type: "int", nullable: true),
                    SchoolSection = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolClass = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolDivision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolPeriod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WeekDay = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Teacher = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeeklySchoolTimeTableL2s", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeeklySchoolTimeTableL2s_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WeeklyTeacherFreePeriods",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Day = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Teacher = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Period = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolSection = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeeklyTeacherFreePeriods", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeeklyTeacherFreePeriods_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WeeklyTeacherUsages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Day = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Teacher = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LecturesTaken = table.Column<int>(type: "int", nullable: true),
                    SchoolSection = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeeklyTeacherUsages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeeklyTeacherUsages_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StoreProducts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DiscountPercentage = table.Column<int>(type: "int", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    Size = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Gender = table.Column<int>(type: "int", maxLength: 20, nullable: true),
                    Color = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Material = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SalesCount = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsTrending = table.Column<bool>(type: "bit", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreProducts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StoreProducts_StoreCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "StoreCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "streamschool",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    streamId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    streamName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    levelId = table.Column<int>(type: "int", nullable: false),
                    schoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_streamschool", x => x.Id);
                    table.ForeignKey(
                        name: "FK_streamschool_AcademicsStage_levelId",
                        column: x => x.levelId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_streamschool_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AcademicTermSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    TermName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DueDay = table.Column<int>(type: "int", nullable: false),
                    GracePeriod = table.Column<int>(type: "int", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    OverDueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicTermSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcademicTermSet_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AcademicTermSet_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "attendancestafflog",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    academicyearId = table.Column<int>(type: "int", nullable: false),
                    schoolId = table.Column<int>(type: "int", nullable: false),
                    Attendancedate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attendancestafflog", x => x.Id);
                    table.ForeignKey(
                        name: "FK_attendancestafflog_AcademicYear_academicyearId",
                        column: x => x.academicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_attendancestafflog_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ISBN = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    BookPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TotalCount = table.Column<int>(type: "int", nullable: false),
                    AvailableCount = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<bool>(type: "bit", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Books_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ExpenseCategorySet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseCategorySet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpenseCategorySet_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExpenseCategorySet_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Expenses",
                columns: table => new
                {
                    ExpensesId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.ExpensesId);
                    table.ForeignKey(
                        name: "FK_Expenses_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Expenses_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeeAdjustmentRuleSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    FeeAdjustmentTypeId = table.Column<int>(type: "int", nullable: false),
                    AdjustmentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeAdjustmentRuleSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeAdjustmentRuleSet_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeAdjustmentRuleSet_FeeAdjustmentTypeSet_FeeAdjustmentTypeId",
                        column: x => x.FeeAdjustmentTypeId,
                        principalTable: "FeeAdjustmentTypeSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeAdjustmentRuleSet_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeCategorySet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryType = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    Optional = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeCategorySet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeCategorySet_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_FeeCategorySet_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeType",
                columns: table => new
                {
                    FeeTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeTerm = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeType", x => x.FeeTypeId);
                    table.ForeignKey(
                        name: "FK_FeeType_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeeType_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "logattendanceteachers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    academicyearId = table.Column<int>(type: "int", nullable: false),
                    schoolId = table.Column<int>(type: "int", nullable: false),
                    Attendancedate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_logattendanceteachers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_logattendanceteachers_AcademicYear_academicyearId",
                        column: x => x.academicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_logattendanceteachers_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notice",
                columns: table => new
                {
                    NoticeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    isPublished = table.Column<bool>(type: "bit", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notice", x => x.NoticeId);
                    table.ForeignKey(
                        name: "FK_Notice_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Notice_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PaymentType",
                columns: table => new
                {
                    PaymentTypeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentType", x => x.PaymentTypeId);
                    table.ForeignKey(
                        name: "FK_PaymentType_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PaymentType_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeFineSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    FineName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Percentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MaxLimit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    DayFromDue = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeFineSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeFineSet_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeFineSet_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "transportAdminfeedbacks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    transportadminId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    transcategory = table.Column<int>(type: "int", nullable: false),
                    AcademicyearId = table.Column<int>(type: "int", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transportAdminfeedbacks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_transportAdminfeedbacks_AcademicYear_AcademicyearId",
                        column: x => x.AcademicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_transportAdminfeedbacks_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Academicclasses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    levelId = table.Column<int>(type: "int", nullable: false),
                    classId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Academicclasses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Academicclasses_AcademicsStage_levelId",
                        column: x => x.levelId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Academicclasses_Classes_classId",
                        column: x => x.classId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Applicants",
                columns: table => new
                {
                    ApplicantId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MiddelName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dob = table.Column<DateOnly>(type: "date", nullable: false),
                    Gender = table.Column<int>(type: "int", maxLength: 10, nullable: false),
                    RollNo = table.Column<int>(type: "int", nullable: true),
                    AdmissionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AadhaarCardNumber = table.Column<long>(type: "bigint", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PinCode = table.Column<int>(type: "int", nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlternateMobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PassportSizePhotoName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImmunizationCard = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransferCerificate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    transfercertificateno = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    transfercertificateDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentAddressLine = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PermanentCity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PermanentDistrict = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Permanentstate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentPincode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IsSameAsPermanent = table.Column<bool>(type: "bit", nullable: true),
                    PresentAddressLine = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PresentCity = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PresentDistrict = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Presentstate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentPincode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FatherName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FatherQualification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FatherOccupation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FatherDesignation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FatherOrganization = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FatherAnnualIncome = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FatherMobileNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    FatherEmailAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FatherAadhaar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MotherName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MotherQualification = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MotherOccupation = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MotherDesignation = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MotherOrganization = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    MotherAnnualIncome = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    MotherMobileNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    MotherEmailAddress = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MotherAadhaar = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsBusFacilityEnabled = table.Column<bool>(type: "bit", nullable: false),
                    RequestedPickupPoint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Marklist = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthCertificate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReligionId = table.Column<int>(type: "int", nullable: true),
                    casteId = table.Column<int>(type: "int", nullable: true),
                    PreviousSchoolName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BoardPreviousSchool = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreviousSchoolAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    reasonforleaving = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    lastclassattended = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    isSingleGirl = table.Column<bool>(type: "bit", nullable: false),
                    isSpeciallyAbled = table.Column<bool>(type: "bit", nullable: false),
                    isEWS = table.Column<bool>(type: "bit", nullable: false),
                    IsEWSfileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    nationalityId = table.Column<int>(type: "int", nullable: true),
                    mothertongueId = table.Column<int>(type: "int", nullable: true),
                    ClassId = table.Column<int>(type: "int", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ismember = table.Column<bool>(type: "bit", nullable: false),
                    memberId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionDate = table.Column<DateOnly>(type: "date", nullable: false),
                    TransactionNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Applicants", x => x.ApplicantId);
                    table.ForeignKey(
                        name: "FK_Applicants_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_Applicants_Castes_casteId",
                        column: x => x.casteId,
                        principalTable: "Castes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Applicants_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId");
                    table.ForeignKey(
                        name: "FK_Applicants_MotherTongues_mothertongueId",
                        column: x => x.mothertongueId,
                        principalTable: "MotherTongues",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Applicants_Nationalities_nationalityId",
                        column: x => x.nationalityId,
                        principalTable: "Nationalities",
                        principalColumn: "NationalityId");
                    table.ForeignKey(
                        name: "FK_Applicants_Religions_ReligionId",
                        column: x => x.ReligionId,
                        principalTable: "Religions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Applicants_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Divisions",
                columns: table => new
                {
                    DivisionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoomNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Capacity = table.Column<int>(type: "int", nullable: true),
                    ClassId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Divisions", x => x.DivisionId);
                    table.ForeignKey(
                        name: "FK_Divisions_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TimeSlot",
                columns: table => new
                {
                    TimeSlotId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PeriodName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicyearId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TimeFrom = table.Column<TimeOnly>(type: "time", nullable: false),
                    TimeTo = table.Column<TimeOnly>(type: "time", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeSlot", x => x.TimeSlotId);
                    table.ForeignKey(
                        name: "FK_TimeSlot_AcademicYear_AcademicyearId",
                        column: x => x.AcademicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimeSlot_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId");
                    table.ForeignKey(
                        name: "FK_TimeSlot_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Subject",
                columns: table => new
                {
                    SubjectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Subjectcode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubjectType = table.Column<int>(type: "int", nullable: true),
                    categorysubject = table.Column<int>(type: "int", nullable: true),
                    academicstageId = table.Column<int>(type: "int", nullable: true),
                    depId = table.Column<int>(type: "int", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicsStageId = table.Column<int>(type: "int", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subject", x => x.SubjectId);
                    table.ForeignKey(
                        name: "FK_Subject_AcademicsStage_AcademicsStageId",
                        column: x => x.AcademicsStageId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Subject_AcademicsStage_academicstageId",
                        column: x => x.academicstageId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subject_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Subject_Departments_depId",
                        column: x => x.depId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Subject_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DirectReports",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    AdminId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    DesignationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DirectReports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DirectReports_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DirectReports_Designations_DesignationId",
                        column: x => x.DesignationId,
                        principalTable: "Designations",
                        principalColumn: "DesignationId");
                });

            migrationBuilder.CreateTable(
                name: "Staffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExperienceCertificates = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QualificationCertificates = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighestQualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: true),
                    DOB = table.Column<DateOnly>(type: "date", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ZipCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlternatePhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfileImageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResumeFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfJoin = table.Column<DateOnly>(type: "date", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    lastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StaffDesignationId = table.Column<int>(type: "int", nullable: false),
                    PreviousWorkAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MaritalStatus = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Staffs_Designations_StaffDesignationId",
                        column: x => x.StaffDesignationId,
                        principalTable: "Designations",
                        principalColumn: "DesignationId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Staffs_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "notificationChannels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NotificationChannelName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notificationChannels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_notificationChannels_Notificationcontrols_NotificationId",
                        column: x => x.NotificationId,
                        principalTable: "Notificationcontrols",
                        principalColumn: "NotificationId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcClassTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcClassTemplates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpcClassTemplates_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcClassTemplates_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcClassTemplates_SpcTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "SpcTemplates",
                        principalColumn: "TemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcCognitivePerformanceLevels",
                columns: table => new
                {
                    LevelId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateId = table.Column<int>(type: "int", nullable: false),
                    LevelName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcCognitivePerformanceLevels", x => x.LevelId);
                    table.ForeignKey(
                        name: "FK_SpcCognitivePerformanceLevels_SpcTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "SpcTemplates",
                        principalColumn: "TemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcCognitiveSections",
                columns: table => new
                {
                    SectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SectionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TemplateId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcCognitiveSections", x => x.SectionId);
                    table.ForeignKey(
                        name: "FK_SpcCognitiveSections_SpcTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "SpcTemplates",
                        principalColumn: "TemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcCompetencyGrades",
                columns: table => new
                {
                    GradeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateId = table.Column<int>(type: "int", nullable: false),
                    GradeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcCompetencyGrades", x => x.GradeId);
                    table.ForeignKey(
                        name: "FK_SpcCompetencyGrades_SpcTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "SpcTemplates",
                        principalColumn: "TemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcCompetencySections",
                columns: table => new
                {
                    SectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SectionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TemplateId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcCompetencySections", x => x.SectionId);
                    table.ForeignKey(
                        name: "FK_SpcCompetencySections_SpcTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "SpcTemplates",
                        principalColumn: "TemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcCompetencyTerms",
                columns: table => new
                {
                    TermId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateId = table.Column<int>(type: "int", nullable: false),
                    TermName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcCompetencyTerms", x => x.TermId);
                    table.ForeignKey(
                        name: "FK_SpcCompetencyTerms_SpcTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "SpcTemplates",
                        principalColumn: "TemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcTemplateImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateId = table.Column<int>(type: "int", nullable: false),
                    AffLogo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcTemplateImages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpcTemplateImages_SpcTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "SpcTemplates",
                        principalColumn: "TemplateId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Feedback",
                columns: table => new
                {
                    FeedbackId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    SurveyId = table.Column<int>(type: "int", nullable: false),
                    SubmittedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Feedback", x => x.FeedbackId);
                    table.ForeignKey(
                        name: "FK_Feedback_Survey_SurveyId",
                        column: x => x.SurveyId,
                        principalTable: "Survey",
                        principalColumn: "SurveyId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BusMaintainces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    ServiceDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ServiceTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusId = table.Column<int>(type: "int", nullable: false),
                    FileNameString = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusMaintainces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BusMaintainces_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BusMaintainces_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BusMaintainces_vehicles_BusId",
                        column: x => x.BusId,
                        principalTable: "vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeviceManagement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<long>(type: "bigint", nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    SlNo = table.Column<int>(type: "int", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IMEI = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SimNumber = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceManagement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceManagement_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeviceManagement_vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PickupPoint",
                columns: table => new
                {
                    PickupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    LocationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BusId = table.Column<int>(type: "int", nullable: false),
                    NumberOfStudents = table.Column<int>(type: "int", nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PickupPoint", x => x.PickupId);
                    table.ForeignKey(
                        name: "FK_PickupPoint_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PickupPoint_vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "vehicles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ExpenseSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpenseId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    ExpenseDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpenseType = table.Column<int>(type: "int", nullable: false),
                    InvoiceNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiptFile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpenseSet_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExpenseSet_ExpenseCategorySet_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ExpenseCategorySet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExpenseSet_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeAssignmentRuleSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    FeeAssignmentRuleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssignmentRule = table.Column<int>(type: "int", nullable: false),
                    FeeCategoryId = table.Column<int>(type: "int", nullable: true),
                    AssignmentApplicable = table.Column<int>(type: "int", nullable: false),
                    Publish = table.Column<bool>(type: "bit", nullable: false),
                    PublishDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    DisplayMessege = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeAssignmentRuleSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleSet_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleSet_FeeCategorySet_FeeCategoryId",
                        column: x => x.FeeCategoryId,
                        principalTable: "FeeCategorySet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleSet_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ExtraFee",
                columns: table => new
                {
                    ExtraFeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExtraFee", x => x.ExtraFeeId);
                    table.ForeignKey(
                        name: "FK_ExtraFee_FeeType_FeeTypeId",
                        column: x => x.FeeTypeId,
                        principalTable: "FeeType",
                        principalColumn: "FeeTypeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NoticeClasses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoticeId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    ClassName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NoticeClasses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NoticeClasses_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NoticeClasses_Notice_NoticeId",
                        column: x => x.NoticeId,
                        principalTable: "Notice",
                        principalColumn: "NoticeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NoticeRecipients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoticeId = table.Column<int>(type: "int", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NoticeRecipients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NoticeRecipients_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_NoticeRecipients_Notice_NoticeId",
                        column: x => x.NoticeId,
                        principalTable: "Notice",
                        principalColumn: "NoticeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AssignFees",
                columns: table => new
                {
                    AssignFeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    OtherFeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    FeeTypeId = table.Column<int>(type: "int", nullable: false),
                    ExtraFee = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    LateCharge = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DiscountPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GSTPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignFees", x => x.AssignFeeId);
                    table.ForeignKey(
                        name: "FK_AssignFees_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssignFees_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssignFees_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssignFees_FeeType_FeeTypeId",
                        column: x => x.FeeTypeId,
                        principalTable: "FeeType",
                        principalColumn: "FeeTypeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AssignFees_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Attendancelogs",
                columns: table => new
                {
                    AttendanceLogId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    Attendancedate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsAttendanceMarked = table.Column<bool>(type: "bit", nullable: false),
                    academicyearId = table.Column<int>(type: "int", nullable: false),
                    schoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendancelogs", x => x.AttendanceLogId);
                    table.ForeignKey(
                        name: "FK_Attendancelogs_AcademicYear_academicyearId",
                        column: x => x.academicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Attendancelogs_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Attendancelogs_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Attendancelogs_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClassAccessories",
                columns: table => new
                {
                    ClassAccessoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: true),
                    AccessoryId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassAccessories", x => x.ClassAccessoryId);
                    table.ForeignKey(
                        name: "FK_ClassAccessories_Accessories_AccessoryId",
                        column: x => x.AccessoryId,
                        principalTable: "Accessories",
                        principalColumn: "AccessoryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClassAccessories_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClassAccessories_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId");
                });

            migrationBuilder.CreateTable(
                name: "LiveClass",
                columns: table => new
                {
                    LiveClassId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    MeetingTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    MeetingLink = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiveClass", x => x.LiveClassId);
                    table.ForeignKey(
                        name: "FK_LiveClass_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiveClass_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentCodePrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentCodeNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MiddelName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dob = table.Column<DateOnly>(type: "date", nullable: false),
                    Gender = table.Column<int>(type: "int", maxLength: 10, nullable: false),
                    RollNo = table.Column<int>(type: "int", nullable: true),
                    AdmissionPrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdmissionNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdmissionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AadhaarCardNumber = table.Column<long>(type: "bigint", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PinCode = table.Column<int>(type: "int", nullable: false),
                    Landmark = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlternateMobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfileImageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransferCerificate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsBusFacilityEnabled = table.Column<bool>(type: "bit", nullable: false),
                    RequestedPickupPoint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Marklist = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BirthCertificate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ocicard = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    passportcopy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReligionId = table.Column<int>(type: "int", nullable: true),
                    casteId = table.Column<int>(type: "int", nullable: true),
                    PreviousSchoolName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BoardPreviousSchool = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreviousSchoolAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    issibiling = table.Column<bool>(type: "bit", nullable: false),
                    previousadmissionnumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    reasonforleaving = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    lastclassattende = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    classto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    transportmode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    yearfrom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    yearto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    specificsyllabus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    curriculums = table.Column<int>(type: "int", nullable: true),
                    language = table.Column<int>(type: "int", nullable: true),
                    category = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    nationalityId = table.Column<int>(type: "int", nullable: true),
                    mothertongueId = table.Column<int>(type: "int", nullable: true),
                    residentstatus = table.Column<int>(type: "int", nullable: true),
                    mystateId = table.Column<int>(type: "int", nullable: true),
                    mydistrictId = table.Column<int>(type: "int", nullable: true),
                    ClassId = table.Column<int>(type: "int", nullable: true),
                    DivisionId = table.Column<int>(type: "int", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    isparentstaff = table.Column<bool>(type: "bit", nullable: false),
                    transfercertificateno = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_Students_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_Students_Castes_casteId",
                        column: x => x.casteId,
                        principalTable: "Castes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Students_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Students_Districts_mydistrictId",
                        column: x => x.mydistrictId,
                        principalTable: "Districts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Students_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Students_MotherTongues_mothertongueId",
                        column: x => x.mothertongueId,
                        principalTable: "MotherTongues",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Students_Nationalities_nationalityId",
                        column: x => x.nationalityId,
                        principalTable: "Nationalities",
                        principalColumn: "NationalityId");
                    table.ForeignKey(
                        name: "FK_Students_Religions_ReligionId",
                        column: x => x.ReligionId,
                        principalTable: "Religions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Students_Residentstatuses_residentstatus",
                        column: x => x.residentstatus,
                        principalTable: "Residentstatuses",
                        principalColumn: "ResidentStatusId");
                    table.ForeignKey(
                        name: "FK_Students_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Students_nameofstates_mystateId",
                        column: x => x.mystateId,
                        principalTable: "nameofstates",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TeacherHomeWork",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AttachFile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherHomeWork", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherHomeWork_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherHomeWork_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Textbook",
                columns: table => new
                {
                    TextbookId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TextbookName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    Thumbnail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Textbook", x => x.TextbookId);
                    table.ForeignKey(
                        name: "FK_Textbook_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Textbook_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Textbook_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TimeTables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeTables", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeTables_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_TimeTables_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimeTables_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TimeSlotClasses",
                columns: table => new
                {
                    TimeSlotId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeSlotClasses", x => new { x.TimeSlotId, x.ClassId });
                    table.ForeignKey(
                        name: "FK_TimeSlotClasses_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TimeSlotClasses_TimeSlot_TimeSlotId",
                        column: x => x.TimeSlotId,
                        principalTable: "TimeSlot",
                        principalColumn: "TimeSlotId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ClassAndSubjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    WorkHours = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassAndSubjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassAndSubjects_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClassAndSubjects_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OtherReference",
                columns: table => new
                {
                    ReferenceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReferenceTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Author = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    FileType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Thumbnail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    File = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OtherReference", x => x.ReferenceId);
                    table.ForeignKey(
                        name: "FK_OtherReference_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OtherReference_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OtherReference_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OtherReference_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Subjectstream",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    streamId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subjectstream", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Subjectstream_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Subjectstream_streamschool_streamId",
                        column: x => x.streamId,
                        principalTable: "streamschool",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TimetableMasterSubjectCombinations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Subject1Id = table.Column<int>(type: "int", nullable: false),
                    Subject2Id = table.Column<int>(type: "int", nullable: false),
                    AcademicsStageId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimetableMasterSubjectCombinations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimetableMasterSubjectCombinations_AcademicsStage_AcademicsStageId",
                        column: x => x.AcademicsStageId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimetableMasterSubjectCombinations_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimetableMasterSubjectCombinations_Subject_Subject1Id",
                        column: x => x.Subject1Id,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TimetableMasterSubjectCombinations_Subject_Subject2Id",
                        column: x => x.Subject2Id,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TimeTableMasterSubjectSplits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StreamId = table.Column<int>(type: "int", nullable: true),
                    AcademicStageId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    Subject1Id = table.Column<int>(type: "int", nullable: false),
                    Subject2Id = table.Column<int>(type: "int", nullable: false),
                    Subject3Id = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeTableMasterSubjectSplits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeTableMasterSubjectSplits_AcademicsStage_AcademicStageId",
                        column: x => x.AcademicStageId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimeTableMasterSubjectSplits_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimeTableMasterSubjectSplits_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimeTableMasterSubjectSplits_Subject_Subject1Id",
                        column: x => x.Subject1Id,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimeTableMasterSubjectSplits_Subject_Subject2Id",
                        column: x => x.Subject2Id,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimeTableMasterSubjectSplits_Subject_Subject3Id",
                        column: x => x.Subject3Id,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                    table.ForeignKey(
                        name: "FK_TimeTableMasterSubjectSplits_streamschool_StreamId",
                        column: x => x.StreamId,
                        principalTable: "streamschool",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "attendancesstaffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    stafflogId = table.Column<int>(type: "int", nullable: true),
                    AttendanceStatus = table.Column<bool>(type: "bit", nullable: false),
                    staffid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attendancesstaffs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_attendancesstaffs_Staffs_staffid",
                        column: x => x.staffid,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_attendancesstaffs_attendancestafflog_stafflogId",
                        column: x => x.stafflogId,
                        principalTable: "attendancestafflog",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "StaffCertificates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StaffId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CertificateType = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffCertificates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaffCertificates_Staffs_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StaffWorkexperiences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExperienceDocumentString = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExperienceFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileFormat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffWorkexperiences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaffWorkexperiences_Staffs_UserId",
                        column: x => x.UserId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Staffworkhistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Workdetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Assigneddate = table.Column<DateOnly>(type: "date", nullable: true),
                    AssignedTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    staffId = table.Column<int>(type: "int", nullable: false),
                    staffstatus = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staffworkhistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Staffworkhistory_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Staffworkhistory_Staffs_staffId",
                        column: x => x.staffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcCognitiveSectionItems",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcCognitiveSectionItems", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_SpcCognitiveSectionItems_SpcCognitiveSections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "SpcCognitiveSections",
                        principalColumn: "SectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcCompetencySubSections",
                columns: table => new
                {
                    SubSectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubSectionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SectionId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcCompetencySubSections", x => x.SubSectionId);
                    table.ForeignKey(
                        name: "FK_SpcCompetencySubSections_SpcCompetencySections_SectionId",
                        column: x => x.SectionId,
                        principalTable: "SpcCompetencySections",
                        principalColumn: "SectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeviceRFID",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<int>(type: "int", nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    FileUpload = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceRFID", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceRFID_DeviceManagement_DeviceId",
                        column: x => x.DeviceId,
                        principalTable: "DeviceManagement",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DeviceRFID_vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExpenseDetailSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpenseId = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Tax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseDetailSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExpenseDetailSet_ExpenseSet_ExpenseId",
                        column: x => x.ExpenseId,
                        principalTable: "ExpenseSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeAssignmentRuleAdjustSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentFeeAssignmentRuleId = table.Column<int>(type: "int", nullable: false),
                    AdjustId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeAssignmentRuleAdjustSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleAdjustSet_FeeAdjustmentRuleSet_AdjustId",
                        column: x => x.AdjustId,
                        principalTable: "FeeAdjustmentRuleSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleAdjustSet_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                        column: x => x.StudentFeeAssignmentRuleId,
                        principalTable: "StudentFeeAssignmentRuleSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeAssignmentRuleClassSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentFeeAssignmentRuleId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeAssignmentRuleClassSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleClassSet_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleClassSet_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                        column: x => x.StudentFeeAssignmentRuleId,
                        principalTable: "StudentFeeAssignmentRuleSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeAssignmentRuleFineSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentFeeAssignmentRuleId = table.Column<int>(type: "int", nullable: false),
                    FineId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeAssignmentRuleFineSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleFineSet_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                        column: x => x.StudentFeeAssignmentRuleId,
                        principalTable: "StudentFeeAssignmentRuleSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleFineSet_StudentFeeFineSet_FineId",
                        column: x => x.FineId,
                        principalTable: "StudentFeeFineSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeAssignmentRulePeriodSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentFeeAssignmentRuleId = table.Column<int>(type: "int", nullable: false),
                    TermId = table.Column<int>(type: "int", nullable: true),
                    Year = table.Column<int>(type: "int", nullable: true),
                    Month = table.Column<int>(type: "int", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GracePeriod = table.Column<int>(type: "int", nullable: true),
                    AdjustId = table.Column<int>(type: "int", nullable: true),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    OverDueDate = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeAssignmentRulePeriodSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRulePeriodSet_AcademicTermSet_TermId",
                        column: x => x.TermId,
                        principalTable: "AcademicTermSet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRulePeriodSet_FeeAdjustmentRuleSet_AdjustId",
                        column: x => x.AdjustId,
                        principalTable: "FeeAdjustmentRuleSet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRulePeriodSet_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                        column: x => x.StudentFeeAssignmentRuleId,
                        principalTable: "StudentFeeAssignmentRuleSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeAssignmentRuleStageSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentFeeAssignmentRuleId = table.Column<int>(type: "int", nullable: false),
                    AcademicStageId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeAssignmentRuleStageSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleStageSet_AcademicsStage_AcademicStageId",
                        column: x => x.AcademicStageId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleStageSet_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                        column: x => x.StudentFeeAssignmentRuleId,
                        principalTable: "StudentFeeAssignmentRuleSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AcademicBackgrounds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    OtherInterest = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicBackgrounds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AcademicBackgrounds_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApplicantSiblings",
                columns: table => new
                {
                    ApplicantSiblingsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: true),
                    ApplicantId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApplicantSiblings", x => x.ApplicantSiblingsId);
                    table.ForeignKey(
                        name: "FK_ApplicantSiblings_Applicants_ApplicantId",
                        column: x => x.ApplicantId,
                        principalTable: "Applicants",
                        principalColumn: "ApplicantId");
                    table.ForeignKey(
                        name: "FK_ApplicantSiblings_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId");
                });

            migrationBuilder.CreateTable(
                name: "AreaOfInteresets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Areaofinterest = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AreaOfInteresets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AreaOfInteresets_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "attendances",
                columns: table => new
                {
                    attendanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttendancelogId = table.Column<int>(type: "int", nullable: true),
                    AttendanceStatus = table.Column<bool>(type: "bit", nullable: false),
                    studentid = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attendances", x => x.attendanceId);
                    table.ForeignKey(
                        name: "FK_attendances_Attendancelogs_AttendancelogId",
                        column: x => x.AttendancelogId,
                        principalTable: "Attendancelogs",
                        principalColumn: "AttendanceLogId");
                    table.ForeignKey(
                        name: "FK_attendances_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId");
                    table.ForeignKey(
                        name: "FK_attendances_Students_studentid",
                        column: x => x.studentid,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AttendanceTrackers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    AttendanceStatus = table.Column<int>(type: "int", nullable: false),
                    AttendanceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckInTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    CheckOutTime = table.Column<TimeSpan>(type: "time", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttendanceTrackers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttendanceTrackers_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EmergencyContacts",
                columns: table => new
                {
                    EmergId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Relationship = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmergencyContacts", x => x.EmergId);
                    table.ForeignKey(
                        name: "FK_EmergencyContacts_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Hobbies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Hobbie = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hobbies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hobbies_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Incomes",
                columns: table => new
                {
                    IncomeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeeTypeId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incomes", x => x.IncomeId);
                    table.ForeignKey(
                        name: "FK_Incomes_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Incomes_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Incomes_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Incomes_FeeType_FeeTypeId",
                        column: x => x.FeeTypeId,
                        principalTable: "FeeType",
                        principalColumn: "FeeTypeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Incomes_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LeaveRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryLeave = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubmittedFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DaysCount = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AcademicyearId = table.Column<int>(type: "int", nullable: true),
                    DivisionsDivisionId = table.Column<int>(type: "int", nullable: true),
                    ClassId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeaveRequests_AcademicYear_AcademicyearId",
                        column: x => x.AcademicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_LeaveRequests_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId");
                    table.ForeignKey(
                        name: "FK_LeaveRequests_Divisions_DivisionsDivisionId",
                        column: x => x.DivisionsDivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId");
                    table.ForeignKey(
                        name: "FK_LeaveRequests_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "leaves",
                columns: table => new
                {
                    LeaveId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    academicyearId = table.Column<int>(type: "int", nullable: false),
                    Leavetype = table.Column<int>(type: "int", nullable: false),
                    LeaveCategory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    other = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Documents = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    studentId = table.Column<int>(type: "int", nullable: false),
                    leaveStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_leaves", x => x.LeaveId);
                    table.ForeignKey(
                        name: "FK_leaves_AcademicYear_academicyearId",
                        column: x => x.academicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_leaves_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_leaves_Students_studentId",
                        column: x => x.studentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicalHistories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ConditionName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MedicalReport = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    is_personal_recommendation_need = table.Column<bool>(type: "bit", nullable: false),
                    CurrentStatus = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalHistories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalHistories_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "medicalinformation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    studentid = table.Column<int>(type: "int", nullable: false),
                    longtermmedicalcondition = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Allergies = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    specialneeds = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    medicaldocuments = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medicalinformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_medicalinformation_Students_studentid",
                        column: x => x.studentid,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "medications",
                columns: table => new
                {
                    CurrentMedicationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    MedicationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MedicationDosage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MedicationFrequency = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MedicationStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    MedicationEndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MedicationNotesName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medications", x => x.CurrentMedicationId);
                    table.ForeignKey(
                        name: "FK_medications_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_medications_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "promotion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    studentId = table.Column<int>(type: "int", nullable: true),
                    fromAcademicyear = table.Column<int>(type: "int", nullable: true),
                    fromClassId = table.Column<int>(type: "int", nullable: true),
                    fromDivisionId = table.Column<int>(type: "int", nullable: true),
                    ToAcademicyear = table.Column<int>(type: "int", nullable: true),
                    ToClassId = table.Column<int>(type: "int", nullable: true),
                    ToDivisionId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_promotion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_promotion_Students_studentId",
                        column: x => x.studentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SocialContact",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContactName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MobileNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialContact", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SocialContact_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SocialContact_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "studentachievement",
                columns: table => new
                {
                    achievement_Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    schoolId = table.Column<int>(type: "int", nullable: true),
                    academicyearId = table.Column<int>(type: "int", nullable: true),
                    achievementName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    achievementdetails = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    achievementdate = table.Column<DateOnly>(type: "date", nullable: false),
                    students_id = table.Column<int>(type: "int", nullable: false),
                    AchievementCertificates = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_studentachievement", x => x.achievement_Id);
                    table.ForeignKey(
                        name: "FK_studentachievement_AcademicYear_academicyearId",
                        column: x => x.academicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_studentachievement_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_studentachievement_Students_students_id",
                        column: x => x.students_id,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeAssignmentRuleStudent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentFeeAssignmentRuleId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeAssignmentRuleStudent", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleStudent_StudentFeeAssignmentRuleSet_StudentFeeAssignmentRuleId",
                        column: x => x.StudentFeeAssignmentRuleId,
                        principalTable: "StudentFeeAssignmentRuleSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeAssignmentRuleStudent_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentFees",
                columns: table => new
                {
                    StudentFeeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FeeTypeId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    TotalFeeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RemainingAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFees", x => x.StudentFeeId);
                    table.ForeignKey(
                        name: "FK_StudentFees_FeeType_FeeTypeId",
                        column: x => x.FeeTypeId,
                        principalTable: "FeeType",
                        principalColumn: "FeeTypeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFees_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentFees_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeTransactionHeaderSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    TransactionId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransactionRule = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeCategoryId = table.Column<int>(type: "int", nullable: true),
                    TrasactionLineTermId = table.Column<int>(type: "int", nullable: true),
                    TransactionLineDates = table.Column<DateOnly>(type: "date", nullable: true),
                    FrequencyCount = table.Column<int>(type: "int", nullable: false),
                    BaseAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdjustmentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FineAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NetAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    NetBalanceAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    GracePeriodDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PaymentStatus = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentId = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeTransactionHeaderSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeTransactionHeaderSet_AcademicTermSet_TrasactionLineTermId",
                        column: x => x.TrasactionLineTermId,
                        principalTable: "AcademicTermSet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentFeeTransactionHeaderSet_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentFeeTransactionHeaderSet_FeeCategorySet_FeeCategoryId",
                        column: x => x.FeeCategoryId,
                        principalTable: "FeeCategorySet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentFeeTransactionHeaderSet_FeePaymentSet_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "FeePaymentSet",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentFeeTransactionHeaderSet_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_StudentFeeTransactionHeaderSet_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeTransactions",
                columns: table => new
                {
                    StudentFeeTransactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    AssignFeeId = table.Column<int>(type: "int", nullable: false),
                    AssignedAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PendingAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastPaidOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DiscountPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GSTPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LateFee = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OrderDetailsId = table.Column<int>(type: "int", nullable: true),
                    InstallmentStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeTransactions", x => x.StudentFeeTransactionId);
                    table.ForeignKey(
                        name: "FK_StudentFeeTransactions_AssignFees_AssignFeeId",
                        column: x => x.AssignFeeId,
                        principalTable: "AssignFees",
                        principalColumn: "AssignFeeId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeTransactions_OrderDetails_OrderDetailsId",
                        column: x => x.OrderDetailsId,
                        principalTable: "OrderDetails",
                        principalColumn: "OrderDetailsId");
                    table.ForeignKey(
                        name: "FK_StudentFeeTransactions_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "studentlanguage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    languages = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_studentlanguage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_studentlanguage_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentParentLoginSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SendLoginCredentials = table.Column<bool>(type: "bit", nullable: false),
                    NotifyBy = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentParentLoginSettings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentParentLoginSettings_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentRFIDs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: true),
                    StudentRFIDNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentRFIDs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentRFIDs_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_StudentRFIDs_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Studentsibiling",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    sibilingname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    divisionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Studentsibiling", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Studentsibiling_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Studentsibiling_Divisions_divisionId",
                        column: x => x.divisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Studentsibiling_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentSwipeAttendance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SwipeTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SwipeType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AtteandanceType = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentSwipeAttendance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentSwipeAttendance_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherAttendances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherAttendances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherAttendances_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherNotifications",
                columns: table => new
                {
                    NotificationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RecipientUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: true),
                    SenderUserId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SenderRole = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherNotifications", x => x.NotificationId);
                    table.ForeignKey(
                        name: "FK_TeacherNotifications_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId");
                });

            migrationBuilder.CreateTable(
                name: "StudentHomeworkSubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    HomeworkId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ReviewStatus = table.Column<int>(type: "int", nullable: false),
                    TeacherRemark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentHomeworkSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentHomeworkSubmissions_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentHomeworkSubmissions_TeacherHomeWork_HomeworkId",
                        column: x => x.HomeworkId,
                        principalTable: "TeacherHomeWork",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TimetableGenes",
                columns: table => new
                {
                    TimetableGeneId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubjectId = table.Column<int>(type: "int", nullable: true),
                    SubjectName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Day = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    TimetableId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimetableGenes", x => x.TimetableGeneId);
                    table.ForeignKey(
                        name: "FK_TimetableGenes_TimeTables_TimetableId",
                        column: x => x.TimetableId,
                        principalTable: "TimeTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TimeTableMasterSubjectCombinationClass",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: true),
                    TimeTableMasterSubjectCombinationId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeTableMasterSubjectCombinationClass", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimeTableMasterSubjectCombinationClass_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimeTableMasterSubjectCombinationClass_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId");
                    table.ForeignKey(
                        name: "FK_TimeTableMasterSubjectCombinationClass_TimetableMasterSubjectCombinations_TimeTableMasterSubjectCombinationId",
                        column: x => x.TimeTableMasterSubjectCombinationId,
                        principalTable: "TimetableMasterSubjectCombinations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcCompetencySectionItems",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubSectionId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcCompetencySectionItems", x => x.ItemId);
                    table.ForeignKey(
                        name: "FK_SpcCompetencySectionItems_SpcCompetencySubSections_SubSectionId",
                        column: x => x.SubSectionId,
                        principalTable: "SpcCompetencySubSections",
                        principalColumn: "SubSectionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AcademicBackgroundExtraCurricular",
                columns: table => new
                {
                    AcademicBackgroundsId = table.Column<int>(type: "int", nullable: false),
                    ExtraCurricularsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicBackgroundExtraCurricular", x => new { x.AcademicBackgroundsId, x.ExtraCurricularsId });
                    table.ForeignKey(
                        name: "FK_AcademicBackgroundExtraCurricular_AcademicBackgrounds_AcademicBackgroundsId",
                        column: x => x.AcademicBackgroundsId,
                        principalTable: "AcademicBackgrounds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AcademicBackgroundExtraCurricular_ExtraCurriculars_ExtraCurricularsId",
                        column: x => x.ExtraCurricularsId,
                        principalTable: "ExtraCurriculars",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AcademicBackgroundSkill",
                columns: table => new
                {
                    AcademicBackgroundsId = table.Column<int>(type: "int", nullable: false),
                    SkillsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicBackgroundSkill", x => new { x.AcademicBackgroundsId, x.SkillsId });
                    table.ForeignKey(
                        name: "FK_AcademicBackgroundSkill_AcademicBackgrounds_AcademicBackgroundsId",
                        column: x => x.AcademicBackgroundsId,
                        principalTable: "AcademicBackgrounds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AcademicBackgroundSkill_Skills_SkillsId",
                        column: x => x.SkillsId,
                        principalTable: "Skills",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AcademicBackgroundSport",
                columns: table => new
                {
                    AcademicBackgroundsId = table.Column<int>(type: "int", nullable: false),
                    SportsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AcademicBackgroundSport", x => new { x.AcademicBackgroundsId, x.SportsId });
                    table.ForeignKey(
                        name: "FK_AcademicBackgroundSport_AcademicBackgrounds_AcademicBackgroundsId",
                        column: x => x.AcademicBackgroundsId,
                        principalTable: "AcademicBackgrounds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AcademicBackgroundSport_Sports_SportsId",
                        column: x => x.SportsId,
                        principalTable: "Sports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PaymentHistories",
                columns: table => new
                {
                    PaymentHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AmountPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentMethod = table.Column<int>(type: "int", nullable: true),
                    Comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionId = table.Column<int>(type: "int", nullable: false),
                    StudentFeeId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PaymentHistories", x => x.PaymentHistoryId);
                    table.ForeignKey(
                        name: "FK_PaymentHistories_StudentFees_StudentFeeId",
                        column: x => x.StudentFeeId,
                        principalTable: "StudentFees",
                        principalColumn: "StudentFeeId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeAdjustmentTransactionSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionAdjustId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeTransactionHeaderId = table.Column<int>(type: "int", nullable: false),
                    TransactionLineRule = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentAdjustmentId = table.Column<int>(type: "int", nullable: false),
                    AdjustmentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AdjustmentPercentange = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AdjustmentStatus = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicationFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApplicationTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeAdjustmentTransactionSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeAdjustmentTransactionSet_FeeAdjustmentRuleSet_StudentAdjustmentId",
                        column: x => x.StudentAdjustmentId,
                        principalTable: "FeeAdjustmentRuleSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeAdjustmentTransactionSet_StudentFeeTransactionHeaderSet_FeeTransactionHeaderId",
                        column: x => x.FeeTransactionHeaderId,
                        principalTable: "StudentFeeTransactionHeaderSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentFeeFineTransactionSet",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TransactionFineId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeTransactionHeaderId = table.Column<int>(type: "int", nullable: false),
                    TransactionLineRule = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StudentFineId = table.Column<int>(type: "int", nullable: false),
                    FineAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FinePercentange = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    FineDate = table.Column<DateOnly>(type: "date", nullable: false),
                    FineStatus = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicationFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApplicationTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentFeeFineTransactionSet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentFeeFineTransactionSet_StudentFeeFineSet_StudentFineId",
                        column: x => x.StudentFineId,
                        principalTable: "StudentFeeFineSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentFeeFineTransactionSet_StudentFeeTransactionHeaderSet_FeeTransactionHeaderId",
                        column: x => x.FeeTransactionHeaderId,
                        principalTable: "StudentFeeTransactionHeaderSet",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeviceAssignedRFID",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceRFIDId = table.Column<int>(type: "int", nullable: false),
                    StudentRFIDId = table.Column<int>(type: "int", nullable: false),
                    DeviceRFIDStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeviceAssignedRFID", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeviceAssignedRFID_DeviceRFID_DeviceRFIDId",
                        column: x => x.DeviceRFIDId,
                        principalTable: "DeviceRFID",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeviceAssignedRFID_StudentRFIDs_StudentRFIDId",
                        column: x => x.StudentRFIDId,
                        principalTable: "StudentRFIDs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Adminnotifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SenderId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adminnotifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AdminSuggestionReplies",
                columns: table => new
                {
                    ReplyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Reply = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SuggestionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminSuggestionReplies", x => x.ReplyId);
                });

            migrationBuilder.CreateTable(
                name: "Adminsuggestions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipientId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AdminId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AcademicyearId = table.Column<int>(type: "int", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true),
                    category = table.Column<int>(type: "int", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: true),
                    studentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Adminsuggestions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Adminsuggestions_AcademicYear_AcademicyearId",
                        column: x => x.AcademicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_Adminsuggestions_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Adminsuggestions_Students_studentId",
                        column: x => x.studentId,
                        principalTable: "Students",
                        principalColumn: "StudentId");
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
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MiddleName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Gender = table.Column<int>(type: "int", nullable: true),
                    DOB = table.Column<DateOnly>(type: "date", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PinCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AlternatePhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfileImageName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BloodGroup = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonalEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StayingAtCurrentResidenceSince = table.Column<DateOnly>(type: "date", nullable: true),
                    LivingInCurrentCitySince = table.Column<DateOnly>(type: "date", nullable: true),
                    MaritalStatus = table.Column<int>(type: "int", nullable: true),
                    JobType = table.Column<int>(type: "int", nullable: true),
                    ResumeFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfJoin = table.Column<DateOnly>(type: "date", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    lastUpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsFirstLogin = table.Column<bool>(type: "bit", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    WorkLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeType = table.Column<int>(type: "int", nullable: true),
                    CompanyType = table.Column<int>(type: "int", nullable: true),
                    ProbationPeriod = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Workexperience = table.Column<int>(type: "int", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    DesignationId = table.Column<int>(type: "int", nullable: true),
                    busId = table.Column<int>(type: "int", nullable: true),
                    StaffPrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    LicenseNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LicenseExpireDate = table.Column<DateOnly>(type: "date", nullable: true),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    Profession = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Qualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    isParentLoginRequired = table.Column<bool>(type: "bit", nullable: true),
                    relation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GuardianType = table.Column<int>(type: "int", nullable: true),
                    Relationship = table.Column<int>(type: "int", nullable: true),
                    ParentPickupId = table.Column<int>(type: "int", nullable: true),
                    AadhaarCard = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AnnualIncome = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Position = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExperienceCertificates = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherCodePrefix = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherCodeNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PreviousWorkAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HighestQualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QualificationCertificates = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_AspNetUsers_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Departments_DepartmentId",
                        column: x => x.DepartmentId,
                        principalTable: "Departments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Designations_DesignationId",
                        column: x => x.DesignationId,
                        principalTable: "Designations",
                        principalColumn: "DesignationId");
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_vehicles_busId",
                        column: x => x.busId,
                        principalTable: "vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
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
                name: "AssignFleet",
                columns: table => new
                {
                    AssignFleetId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BusId = table.Column<int>(type: "int", nullable: false),
                    DriverId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CaretakerId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AssignFleet", x => x.AssignFleetId);
                    table.ForeignKey(
                        name: "FK_AssignFleet_AspNetUsers_CaretakerId",
                        column: x => x.CaretakerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssignFleet_AspNetUsers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AssignFleet_vehicles_BusId",
                        column: x => x.BusId,
                        principalTable: "vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Assignteachers",
                columns: table => new
                {
                    assign_teacherId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    class_id = table.Column<int>(type: "int", nullable: false),
                    div_id = table.Column<int>(type: "int", nullable: false),
                    teacher_id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicStageId = table.Column<int>(type: "int", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Assignteachers", x => x.assign_teacherId);
                    table.ForeignKey(
                        name: "FK_Assignteachers_AcademicsStage_AcademicStageId",
                        column: x => x.AcademicStageId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Assignteachers_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Assignteachers_AspNetUsers_teacher_id",
                        column: x => x.teacher_id,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assignteachers_Classes_class_id",
                        column: x => x.class_id,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assignteachers_Divisions_div_id",
                        column: x => x.div_id,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Assignteachers_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "attendanceofteacher",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    teacherlogId = table.Column<int>(type: "int", nullable: true),
                    AttendanceStatus = table.Column<bool>(type: "bit", nullable: false),
                    teacherid = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attendanceofteacher", x => x.Id);
                    table.ForeignKey(
                        name: "FK_attendanceofteacher_AspNetUsers_teacherid",
                        column: x => x.teacherid,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_attendanceofteacher_logattendanceteachers_teacherlogId",
                        column: x => x.teacherlogId,
                        principalTable: "logattendanceteachers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BorrowerTransactions",
                columns: table => new
                {
                    TransactionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    StaffId = table.Column<int>(type: "int", nullable: true),
                    StudentId = table.Column<int>(type: "int", nullable: true),
                    academicyearId = table.Column<int>(type: "int", nullable: true),
                    schoolId = table.Column<int>(type: "int", nullable: true),
                    BorrowerName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    BorrowDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OverDueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FineAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BorrowerTransactions", x => x.TransactionId);
                    table.ForeignKey(
                        name: "FK_BorrowerTransactions_AcademicYear_academicyearId",
                        column: x => x.academicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_BorrowerTransactions_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BorrowerTransactions_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BorrowerTransactions_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BorrowerTransactions_Staffs_StaffId",
                        column: x => x.StaffId,
                        principalTable: "Staffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BorrowerTransactions_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BroadcastMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BroadcastMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BroadcastMessages_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BroadcastMessages_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BroadcastMessages_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId");
                });

            migrationBuilder.CreateTable(
                name: "Busdelay",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    driverId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    busId = table.Column<int>(type: "int", nullable: false),
                    busdelayreason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Additionalreason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Busdelay", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Busdelay_AspNetUsers_driverId",
                        column: x => x.driverId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BusRoutes",
                columns: table => new
                {
                    RouteId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RouteNo = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RouteName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    DriverId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CaretakerId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TotalAssignedStudents = table.Column<int>(type: "int", nullable: false),
                    RemainingCapacity = table.Column<int>(type: "int", nullable: false),
                    RouteTimings = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    schoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BusRoutes", x => x.RouteId);
                    table.ForeignKey(
                        name: "FK_BusRoutes_AspNetUsers_CaretakerId",
                        column: x => x.CaretakerId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BusRoutes_AspNetUsers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BusRoutes_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BusRoutes_vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SenderId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ReceiverId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Attachments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatMessages_AspNetUsers_ReceiverId",
                        column: x => x.ReceiverId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ChatMessages_AspNetUsers_SenderId",
                        column: x => x.SenderId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ChatUserAvailability",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Days = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FromTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    ToTime = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatUserAvailability", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatUserAvailability_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "classtimetables",
                columns: table => new
                {
                    classtimetableId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Day = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TimeFrom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TimeTo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    classId = table.Column<int>(type: "int", nullable: false),
                    schoolId = table.Column<int>(type: "int", nullable: false),
                    academicyearId = table.Column<int>(type: "int", nullable: true),
                    divisionId = table.Column<int>(type: "int", nullable: false),
                    subId = table.Column<int>(type: "int", nullable: false),
                    teacherId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_classtimetables", x => x.classtimetableId);
                    table.ForeignKey(
                        name: "FK_classtimetables_AcademicYear_academicyearId",
                        column: x => x.academicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_classtimetables_AspNetUsers_teacherId",
                        column: x => x.teacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_classtimetables_Classes_classId",
                        column: x => x.classId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_classtimetables_Divisions_divisionId",
                        column: x => x.divisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_classtimetables_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_classtimetables_Subject_subId",
                        column: x => x.subId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DriverNotification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    DriverId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DriverNotification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DriverNotification_AspNetUsers_DriverId",
                        column: x => x.DriverId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "examtimetables",
                columns: table => new
                {
                    ExamID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    schoolId = table.Column<int>(type: "int", nullable: false),
                    createdbyid = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    academicyearid = table.Column<int>(type: "int", nullable: true),
                    classid = table.Column<int>(type: "int", nullable: true),
                    fromdate = table.Column<DateOnly>(type: "date", nullable: true),
                    todate = table.Column<DateOnly>(type: "date", nullable: true),
                    ExamPublished = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_examtimetables", x => x.ExamID);
                    table.ForeignKey(
                        name: "FK_examtimetables_AcademicYear_academicyearid",
                        column: x => x.academicyearid,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_examtimetables_AspNetUsers_createdbyid",
                        column: x => x.createdbyid,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_examtimetables_Classes_classid",
                        column: x => x.classid,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_examtimetables_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Homework",
                columns: table => new
                {
                    HomeworkId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    DescriptionText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    classId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    schoolId = table.Column<int>(type: "int", nullable: true),
                    academicyearId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Homework", x => x.HomeworkId);
                    table.ForeignKey(
                        name: "FK_Homework_AcademicYear_academicyearId",
                        column: x => x.academicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_Homework_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Homework_Classes_classId",
                        column: x => x.classId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Homework_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Homework_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Homework_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId");
                    table.ForeignKey(
                        name: "FK_Homework_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeaveTeachers",
                columns: table => new
                {
                    LeaveTeacherId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Leavetype = table.Column<int>(type: "int", nullable: false),
                    LeaveCategory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Documents = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    leaveStatus = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeaveTeachers", x => x.LeaveTeacherId);
                    table.ForeignKey(
                        name: "FK_LeaveTeachers_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LeaveTeachers_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LiveClassTeacher",
                columns: table => new
                {
                    LiveClassTeacherId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    schoolId = table.Column<int>(type: "int", nullable: true),
                    academicyearId = table.Column<int>(type: "int", nullable: true),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    MeetingDate = table.Column<DateOnly>(type: "date", nullable: true),
                    MeetTime = table.Column<TimeOnly>(type: "time", nullable: true),
                    MeetingTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeetingPassword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MeetingPlatform = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubjectId = table.Column<int>(type: "int", nullable: true),
                    MeetingLink = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LiveClassStatus = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiveClassTeacher", x => x.LiveClassTeacherId);
                    table.ForeignKey(
                        name: "FK_LiveClassTeacher_AcademicYear_academicyearId",
                        column: x => x.academicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiveClassTeacher_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiveClassTeacher_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiveClassTeacher_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiveClassTeacher_Schools_schoolId",
                        column: x => x.schoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiveClassTeacher_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LiveMeetings",
                columns: table => new
                {
                    MeetingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IncludeTeachers = table.Column<bool>(type: "bit", nullable: false),
                    IncludeParents = table.Column<bool>(type: "bit", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MeetingStatus = table.Column<int>(type: "int", nullable: false),
                    MeetingLink = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ParentId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    ClassId = table.Column<int>(type: "int", nullable: true),
                    DivisionId = table.Column<int>(type: "int", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiveMeetings", x => x.MeetingId);
                    table.ForeignKey(
                        name: "FK_LiveMeetings_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LiveMeetings_AspNetUsers_ParentId",
                        column: x => x.ParentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiveMeetings_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiveMeetings_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiveMeetings_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LiveMeetings_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sender = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_ParentId",
                        column: x => x.ParentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParentCommunication",
                columns: table => new
                {
                    CommunicationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Reply = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentCommunication", x => x.CommunicationId);
                    table.ForeignKey(
                        name: "FK_ParentCommunication_AspNetUsers_ParentId",
                        column: x => x.ParentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParentCommunication_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ParentDevices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentDevices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParentDevices_AspNetUsers_ParentId",
                        column: x => x.ParentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParentStudents",
                columns: table => new
                {
                    ParentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentStudents", x => new { x.ParentId, x.StudentId });
                    table.ForeignKey(
                        name: "FK_ParentStudents_AspNetUsers_ParentId",
                        column: x => x.ParentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ParentStudents_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ParentSuggestion",
                columns: table => new
                {
                    SuggestionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Recipient = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RecipientName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    ParentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Attachments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    feedbacktype = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    feedbackstatus = table.Column<int>(type: "int", nullable: false),
                    category = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: true),
                    AcademicyearId = table.Column<int>(type: "int", nullable: true),
                    Reply = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<int>(type: "int", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    TransportAdminId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentSuggestion", x => x.SuggestionId);
                    table.ForeignKey(
                        name: "FK_ParentSuggestion_AcademicYear_AcademicyearId",
                        column: x => x.AcademicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_ParentSuggestion_AspNetUsers_ParentId",
                        column: x => x.ParentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParentSuggestion_AspNetUsers_Recipient",
                        column: x => x.Recipient,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ParentSuggestion_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ParentSuggestion_AspNetUsers_TransportAdminId",
                        column: x => x.TransportAdminId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ParentSuggestion_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParentSuggestion_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId");
                });

            migrationBuilder.CreateTable(
                name: "SpcStudentProgressResultCognitives",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    AcademicYear = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcStudentProgressResultCognitives", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCognitives_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCognitives_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCognitives_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCognitives_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SpcStudentProgressResultCompetencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    AcademicYear = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcStudentProgressResultCompetencies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCompetencies_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCompetencies_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCompetencies_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCompetencies_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SpcStudentProgressResultRemarks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    RemarkText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    AcademicYear = table.Column<int>(type: "int", nullable: false),
                    TemplateId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcStudentProgressResultRemarks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultRemarks_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultRemarks_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultRemarks_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultRemarks_SpcTemplates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "SpcTemplates",
                        principalColumn: "TemplateId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultRemarks_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StaffSwipeAttendance",
                schema: "HRMS",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SwipeTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SwipeType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AtteandanceType = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StaffSwipeAttendance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StaffSwipeAttendance_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Teacheracademicstage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    AcademicstageId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teacheracademicstage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Teacheracademicstage_AcademicsStage_AcademicstageId",
                        column: x => x.AcademicstageId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Teacheracademicstage_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherAllocations",
                columns: table => new
                {
                    AllocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    LecturesPerWeek = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LecturesAssigned = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    AcademicStageId = table.Column<int>(type: "int", nullable: true),
                    TeacherId1 = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherAllocations", x => x.AllocationId);
                    table.ForeignKey(
                        name: "FK_TeacherAllocations_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherAllocations_AcademicsStage_AcademicStageId",
                        column: x => x.AcademicStageId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherAllocations_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherAllocations_AspNetUsers_TeacherId1",
                        column: x => x.TeacherId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherAllocations_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherAllocations_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherAllocations_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherAllocations_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherCertificates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CertificateType = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherCertificates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherCertificates_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherClasses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WorkHours = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherClasses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherClasses_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherClasses_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherClasses_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherCommunication",
                columns: table => new
                {
                    CommunicationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Reply = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherCommunication", x => x.CommunicationId);
                    table.ForeignKey(
                        name: "FK_TeacherCommunication_AspNetUsers_ParentId",
                        column: x => x.ParentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherCommunication_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Teacherdepartment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    departmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teacherdepartment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Teacherdepartment_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Teacherdepartment_Departments_departmentId",
                        column: x => x.departmentId,
                        principalTable: "Departments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherDevice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeviceId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherDevice", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherDevice_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherIntrests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherIntrests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherIntrests_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherMarks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ParticularMarks = table.Column<int>(type: "int", nullable: false),
                    WrittenMarks = table.Column<int>(type: "int", nullable: false),
                    VivaMarks = table.Column<int>(type: "int", nullable: false),
                    TotalMarks = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherMarks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherMarks_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherMarks_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherMarks_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeachersSkills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeachersSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeachersSkills_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherSubjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    subjectId = table.Column<int>(type: "int", nullable: false),
                    AcademicStageId = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherSubjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherSubjects_AcademicsStage_AcademicStageId",
                        column: x => x.AcademicStageId,
                        principalTable: "AcademicsStage",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherSubjects_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherSubjects_Subject_subjectId",
                        column: x => x.subjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherSuggestion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipientId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Attachments = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Feedbacktype = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: true),
                    AcademicyearId = table.Column<int>(type: "int", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: true),
                    studentId = table.Column<int>(type: "int", nullable: true),
                    Feedbackstatus = table.Column<int>(type: "int", nullable: false),
                    category = table.Column<int>(type: "int", nullable: true),
                    Reply = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherSuggestion", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherSuggestion_AcademicYear_AcademicyearId",
                        column: x => x.AcademicyearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_TeacherSuggestion_AspNetUsers_RecipientId",
                        column: x => x.RecipientId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherSuggestion_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TeacherSuggestion_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TeacherSuggestion_Students_studentId",
                        column: x => x.studentId,
                        principalTable: "Students",
                        principalColumn: "StudentId");
                });

            migrationBuilder.CreateTable(
                name: "TeacherWorkexperiences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Institute = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExperienceDocumentString = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExperienceFilePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FileFormat = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherWorkexperiences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherWorkexperiences_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "transportfeedbackrecipients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RecipientId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsRead = table.Column<bool>(type: "bit", nullable: true),
                    feedbackId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transportfeedbackrecipients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_transportfeedbackrecipients_AspNetUsers_RecipientId",
                        column: x => x.RecipientId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_transportfeedbackrecipients_transportAdminfeedbacks_feedbackId",
                        column: x => x.feedbackId,
                        principalTable: "transportAdminfeedbacks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserDevices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DeviceId = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDevices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserDevices_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VerificationStatuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsVerified = table.Column<bool>(type: "bit", nullable: false),
                    VerifiedByAdminId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VerifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VerificationStatuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VerificationStatuses_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WeeklyPlanners",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateOnly>(type: "date", nullable: false),
                    StartTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    EndTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    Topic = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: false),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeeklyPlanners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WeeklyPlanners_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WeeklyPlanners_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WeeklyPlanners_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WeeklyPlanners_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FeeAdjustments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RouteId = table.Column<int>(type: "int", nullable: false),
                    AdjustmentValue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AdjustmentType = table.Column<int>(type: "int", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SchoolId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeAdjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeeAdjustments_BusRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "BusRoutes",
                        principalColumn: "RouteId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FeeAdjustments_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ParentPickup",
                columns: table => new
                {
                    ParentPickupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RouteId = table.Column<int>(type: "int", nullable: false),
                    PickupId = table.Column<int>(type: "int", nullable: false),
                    PickupPointBoardingPointId = table.Column<int>(type: "int", nullable: false),
                    PickupPointPickupId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParentPickup", x => x.ParentPickupId);
                    table.ForeignKey(
                        name: "FK_ParentPickup_BoardingPoints_PickupPointBoardingPointId",
                        column: x => x.PickupPointBoardingPointId,
                        principalTable: "BoardingPoints",
                        principalColumn: "BoardingPointId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ParentPickup_BusRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "BusRoutes",
                        principalColumn: "RouteId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ParentPickup_PickupPoint_PickupPointPickupId",
                        column: x => x.PickupPointPickupId,
                        principalTable: "PickupPoint",
                        principalColumn: "PickupId");
                });

            migrationBuilder.CreateTable(
                name: "RouteBoardingPoints",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BoardingType = table.Column<int>(type: "int", nullable: false),
                    RouteId = table.Column<int>(type: "int", nullable: false),
                    BoardingPointId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RouteBoardingPoints", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RouteBoardingPoints_BoardingPoints_BoardingPointId",
                        column: x => x.BoardingPointId,
                        principalTable: "BoardingPoints",
                        principalColumn: "BoardingPointId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RouteBoardingPoints_BusRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "BusRoutes",
                        principalColumn: "RouteId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentTransportAllocations",
                columns: table => new
                {
                    AllocationId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    BusRouteId = table.Column<int>(type: "int", nullable: false),
                    BoardingPointId = table.Column<int>(type: "int", nullable: true),
                    TravelDistance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AssignedTravelDistance = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AllocationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentTransportAllocations", x => x.AllocationId);
                    table.ForeignKey(
                        name: "FK_StudentTransportAllocations_BoardingPoints_BoardingPointId",
                        column: x => x.BoardingPointId,
                        principalTable: "BoardingPoints",
                        principalColumn: "BoardingPointId");
                    table.ForeignKey(
                        name: "FK_StudentTransportAllocations_BusRoutes_BusRouteId",
                        column: x => x.BusRouteId,
                        principalTable: "BusRoutes",
                        principalColumn: "RouteId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentTransportAllocations_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransportAttendance",
                columns: table => new
                {
                    AttendanceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Attendancedate = table.Column<DateOnly>(type: "date", nullable: false),
                    Attendance = table.Column<bool>(type: "bit", nullable: false),
                    studentid = table.Column<int>(type: "int", nullable: false),
                    classid = table.Column<int>(type: "int", nullable: false),
                    divisionid = table.Column<int>(type: "int", nullable: false),
                    BusId = table.Column<int>(type: "int", nullable: false),
                    RouteId = table.Column<int>(type: "int", nullable: false),
                    PickupId = table.Column<int>(type: "int", nullable: false),
                    PickupPointPickupId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransportAttendance", x => x.AttendanceId);
                    table.ForeignKey(
                        name: "FK_TransportAttendance_BoardingPoints_PickupId",
                        column: x => x.PickupId,
                        principalTable: "BoardingPoints",
                        principalColumn: "BoardingPointId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransportAttendance_BusRoutes_RouteId",
                        column: x => x.RouteId,
                        principalTable: "BusRoutes",
                        principalColumn: "RouteId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransportAttendance_Classes_classid",
                        column: x => x.classid,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransportAttendance_Divisions_divisionid",
                        column: x => x.divisionid,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransportAttendance_PickupPoint_PickupPointPickupId",
                        column: x => x.PickupPointPickupId,
                        principalTable: "PickupPoint",
                        principalColumn: "PickupId");
                    table.ForeignKey(
                        name: "FK_TransportAttendance_Students_studentid",
                        column: x => x.studentid,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TransportAttendance_vehicles_BusId",
                        column: x => x.BusId,
                        principalTable: "vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExamClassSchedules",
                columns: table => new
                {
                    ExamClassScheduleId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    ClassId = table.Column<int>(type: "int", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: true),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false),
                    ExamTimeTableExamID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamClassSchedules", x => x.ExamClassScheduleId);
                    table.ForeignKey(
                        name: "FK_ExamClassSchedules_examtimetables_ExamTimeTableExamID",
                        column: x => x.ExamTimeTableExamID,
                        principalTable: "examtimetables",
                        principalColumn: "ExamID");
                });

            migrationBuilder.CreateTable(
                name: "examdivision",
                columns: table => new
                {
                    examdivisionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DivisionId = table.Column<int>(type: "int", nullable: true),
                    examid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_examdivision", x => x.examdivisionId);
                    table.ForeignKey(
                        name: "FK_examdivision_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_examdivision_examtimetables_examid",
                        column: x => x.examid,
                        principalTable: "examtimetables",
                        principalColumn: "ExamID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "examsubjects",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExamDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ExamStartTime = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Duration = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExamTotalMarks = table.Column<int>(type: "int", nullable: true),
                    ExamMinimumMarks = table.Column<int>(type: "int", nullable: true),
                    SubjectId = table.Column<int>(type: "int", nullable: false),
                    examId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: true),
                    ClassId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_examsubjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_examsubjects_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_examsubjects_Classes_ClassId",
                        column: x => x.ClassId,
                        principalTable: "Classes",
                        principalColumn: "ClassId");
                    table.ForeignKey(
                        name: "FK_examsubjects_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_examsubjects_examtimetables_examId",
                        column: x => x.examId,
                        principalTable: "examtimetables",
                        principalColumn: "ExamID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Gradebook",
                columns: table => new
                {
                    GradebookId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CertificateName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    ExamCenter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BodyText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FooterText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrintingDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ResultDate = table.Column<DateOnly>(type: "date", nullable: false),
                    BackgroundImage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    publishGradebook = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gradebook", x => x.GradebookId);
                    table.ForeignKey(
                        name: "FK_Gradebook_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gradebook_examtimetables_ExamId",
                        column: x => x.ExamId,
                        principalTable: "examtimetables",
                        principalColumn: "ExamID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GradeMark",
                columns: table => new
                {
                    GradeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GradeName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PercentageFrom = table.Column<int>(type: "int", nullable: false),
                    PercentageUpto = table.Column<int>(type: "int", nullable: false),
                    GradePoint = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    schoolid = table.Column<int>(type: "int", nullable: true),
                    ExamTimeTableExamID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GradeMark", x => x.GradeId);
                    table.ForeignKey(
                        name: "FK_GradeMark_Schools_schoolid",
                        column: x => x.schoolid,
                        principalTable: "Schools",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GradeMark_examtimetables_ExamTimeTableExamID",
                        column: x => x.ExamTimeTableExamID,
                        principalTable: "examtimetables",
                        principalColumn: "ExamID");
                });

            migrationBuilder.CreateTable(
                name: "results",
                columns: table => new
                {
                    ResultId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SchoolId = table.Column<int>(type: "int", nullable: false),
                    classId = table.Column<int>(type: "int", nullable: false),
                    divisionId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    subjectId = table.Column<int>(type: "int", nullable: false),
                    examtypeId = table.Column<int>(type: "int", nullable: false),
                    academicYearId = table.Column<int>(type: "int", nullable: false),
                    ExamScore = table.Column<int>(type: "int", nullable: true),
                    AssignmentScore = table.Column<int>(type: "int", nullable: true),
                    OverallGrade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TeacherId1 = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_results", x => x.ResultId);
                    table.ForeignKey(
                        name: "FK_results_AcademicYear_academicYearId",
                        column: x => x.academicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_results_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_results_AspNetUsers_TeacherId1",
                        column: x => x.TeacherId1,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_results_Classes_classId",
                        column: x => x.classId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_results_Divisions_divisionId",
                        column: x => x.divisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_results_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_results_Subject_subjectId",
                        column: x => x.subjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_results_examtimetables_examtypeId",
                        column: x => x.examtypeId,
                        principalTable: "examtimetables",
                        principalColumn: "ExamID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "studentresultpublish",
                columns: table => new
                {
                    publishId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    classId = table.Column<int>(type: "int", nullable: false),
                    divisionId = table.Column<int>(type: "int", nullable: false),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    PublishedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPublished = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_studentresultpublish", x => x.publishId);
                    table.ForeignKey(
                        name: "FK_studentresultpublish_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_studentresultpublish_Classes_classId",
                        column: x => x.classId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_studentresultpublish_Divisions_divisionId",
                        column: x => x.divisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_studentresultpublish_examtimetables_ExamId",
                        column: x => x.ExamId,
                        principalTable: "examtimetables",
                        principalColumn: "ExamID");
                });

            migrationBuilder.CreateTable(
                name: "StudentResultSubmission",
                columns: table => new
                {
                    SubmissionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    classId = table.Column<int>(type: "int", nullable: false),
                    divisionId = table.Column<int>(type: "int", nullable: false),
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    AcademicYearId = table.Column<int>(type: "int", nullable: false),
                    SubmissionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsSubmitted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentResultSubmission", x => x.SubmissionId);
                    table.ForeignKey(
                        name: "FK_StudentResultSubmission_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentResultSubmission_Classes_classId",
                        column: x => x.classId,
                        principalTable: "Classes",
                        principalColumn: "ClassId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentResultSubmission_Divisions_divisionId",
                        column: x => x.divisionId,
                        principalTable: "Divisions",
                        principalColumn: "DivisionId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentResultSubmission_examtimetables_ExamId",
                        column: x => x.ExamId,
                        principalTable: "examtimetables",
                        principalColumn: "ExamID");
                });

            migrationBuilder.CreateTable(
                name: "HomeworkCorrections",
                columns: table => new
                {
                    HWCorectionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SubmittedFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubmittedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Reviewstatus = table.Column<int>(type: "int", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    TeacherId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    HomeworkId = table.Column<int>(type: "int", nullable: false),
                    SubjectId = table.Column<int>(type: "int", nullable: true),
                    StudentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HomeworkCorrections", x => x.HWCorectionId);
                    table.ForeignKey(
                        name: "FK_HomeworkCorrections_AspNetUsers_TeacherId",
                        column: x => x.TeacherId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_HomeworkCorrections_Homework_HomeworkId",
                        column: x => x.HomeworkId,
                        principalTable: "Homework",
                        principalColumn: "HomeworkId");
                    table.ForeignKey(
                        name: "FK_HomeworkCorrections_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId");
                    table.ForeignKey(
                        name: "FK_HomeworkCorrections_Subject_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "Subject",
                        principalColumn: "SubjectId");
                });

            migrationBuilder.CreateTable(
                name: "TeacherHomeworkNotification",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NotificationContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HomeworkId = table.Column<int>(type: "int", nullable: false),
                    TeacherId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    studentId = table.Column<int>(type: "int", nullable: true),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherHomeworkNotification", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TeacherHomeworkNotification_Homework_HomeworkId",
                        column: x => x.HomeworkId,
                        principalTable: "Homework",
                        principalColumn: "HomeworkId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TeacherHomeworkNotification_Students_studentId",
                        column: x => x.studentId,
                        principalTable: "Students",
                        principalColumn: "StudentId");
                });

            migrationBuilder.CreateTable(
                name: "LiveClassparticipants",
                columns: table => new
                {
                    liveclassparticipantsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    liveclassteacherId = table.Column<int>(type: "int", nullable: false),
                    studentid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LiveClassparticipants", x => x.liveclassparticipantsId);
                    table.ForeignKey(
                        name: "FK_LiveClassparticipants_LiveClassTeacher_liveclassteacherId",
                        column: x => x.liveclassteacherId,
                        principalTable: "LiveClassTeacher",
                        principalColumn: "LiveClassTeacherId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LiveClassparticipants_Students_studentid",
                        column: x => x.studentid,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MeetingParticipants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MeetingId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaffIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TeacherIds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParentIds = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeetingParticipants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MeetingParticipants_LiveMeetings_MeetingId",
                        column: x => x.MeetingId,
                        principalTable: "LiveMeetings",
                        principalColumn: "MeetingId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SuggestionReply",
                columns: table => new
                {
                    ReplyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Reply = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SuggestionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuggestionReply", x => x.ReplyId);
                    table.ForeignKey(
                        name: "FK_SuggestionReply_ParentSuggestion_SuggestionId",
                        column: x => x.SuggestionId,
                        principalTable: "ParentSuggestion",
                        principalColumn: "SuggestionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherReply",
                columns: table => new
                {
                    ReplyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Reply = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SuggestionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherReply", x => x.ReplyId);
                    table.ForeignKey(
                        name: "FK_TeacherReply_ParentSuggestion_SuggestionId",
                        column: x => x.SuggestionId,
                        principalTable: "ParentSuggestion",
                        principalColumn: "SuggestionId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SpcStudentProgressResultCognitiveEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResultId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    LevelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcStudentProgressResultCognitiveEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCognitiveEntries_SpcCognitivePerformanceLevels_LevelId",
                        column: x => x.LevelId,
                        principalTable: "SpcCognitivePerformanceLevels",
                        principalColumn: "LevelId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCognitiveEntries_SpcCognitiveSectionItems_ItemId",
                        column: x => x.ItemId,
                        principalTable: "SpcCognitiveSectionItems",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCognitiveEntries_SpcStudentProgressResultCognitives_ResultId",
                        column: x => x.ResultId,
                        principalTable: "SpcStudentProgressResultCognitives",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcStudentProgressResultCompetencyItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ResultId = table.Column<int>(type: "int", nullable: false),
                    ItemId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcStudentProgressResultCompetencyItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCompetencyItems_SpcCompetencySectionItems_ItemId",
                        column: x => x.ItemId,
                        principalTable: "SpcCompetencySectionItems",
                        principalColumn: "ItemId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCompetencyItems_SpcStudentProgressResultCompetencies_ResultId",
                        column: x => x.ResultId,
                        principalTable: "SpcStudentProgressResultCompetencies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SpcStudentProgressResultPublications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    CognitiveResultId = table.Column<int>(type: "int", nullable: true),
                    AcademicYearId = table.Column<int>(type: "int", nullable: true),
                    CompetencyResultId = table.Column<int>(type: "int", nullable: true),
                    RemarkResultId = table.Column<int>(type: "int", nullable: true),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcStudentProgressResultPublications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultPublications_AcademicYear_AcademicYearId",
                        column: x => x.AcademicYearId,
                        principalTable: "AcademicYear",
                        principalColumn: "AcademicYearId");
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultPublications_AspNetUsers_ParentId",
                        column: x => x.ParentId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultPublications_SpcStudentProgressResultCognitives_CognitiveResultId",
                        column: x => x.CognitiveResultId,
                        principalTable: "SpcStudentProgressResultCognitives",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultPublications_SpcStudentProgressResultCompetencies_CompetencyResultId",
                        column: x => x.CompetencyResultId,
                        principalTable: "SpcStudentProgressResultCompetencies",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultPublications_SpcStudentProgressResultRemarks_RemarkResultId",
                        column: x => x.RemarkResultId,
                        principalTable: "SpcStudentProgressResultRemarks",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultPublications_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TeacherSuggestionReplies",
                columns: table => new
                {
                    ReplyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Reply = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SuggestionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeacherSuggestionReplies", x => x.ReplyId);
                    table.ForeignKey(
                        name: "FK_TeacherSuggestionReplies_TeacherSuggestion_SuggestionId",
                        column: x => x.SuggestionId,
                        principalTable: "TeacherSuggestion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "studentresults",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    resultId = table.Column<int>(type: "int", nullable: false),
                    studentid = table.Column<int>(type: "int", nullable: false),
                    Marks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WrittenMarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PracticalMarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InternalMarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VivaMarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Teachercomment = table.Column<int>(type: "int", nullable: true),
                    resultstatus = table.Column<int>(type: "int", nullable: true),
                    IsGradebookGenerated = table.Column<bool>(type: "bit", nullable: true),
                    Grade = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_studentresults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_studentresults_Students_studentid",
                        column: x => x.studentid,
                        principalTable: "Students",
                        principalColumn: "StudentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_studentresults_results_resultId",
                        column: x => x.resultId,
                        principalTable: "results",
                        principalColumn: "ResultId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SpcStudentProgressResultCompetencyEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemResultId = table.Column<int>(type: "int", nullable: false),
                    TermId = table.Column<int>(type: "int", nullable: false),
                    GradeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SpcStudentProgressResultCompetencyEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCompetencyEntries_SpcCompetencyGrades_GradeId",
                        column: x => x.GradeId,
                        principalTable: "SpcCompetencyGrades",
                        principalColumn: "GradeId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCompetencyEntries_SpcCompetencyTerms_TermId",
                        column: x => x.TermId,
                        principalTable: "SpcCompetencyTerms",
                        principalColumn: "TermId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SpcStudentProgressResultCompetencyEntries_SpcStudentProgressResultCompetencyItems_ItemResultId",
                        column: x => x.ItemResultId,
                        principalTable: "SpcStudentProgressResultCompetencyItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AcademicBackgroundExtraCurricular_ExtraCurricularsId",
                table: "AcademicBackgroundExtraCurricular",
                column: "ExtraCurricularsId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicBackgrounds_StudentId",
                table: "AcademicBackgrounds",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicBackgroundSkill_SkillsId",
                table: "AcademicBackgroundSkill",
                column: "SkillsId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicBackgroundSport_SportsId",
                table: "AcademicBackgroundSport",
                column: "SportsId");

            migrationBuilder.CreateIndex(
                name: "IX_Academicclasses_classId",
                table: "Academicclasses",
                column: "classId");

            migrationBuilder.CreateIndex(
                name: "IX_Academicclasses_levelId",
                table: "Academicclasses",
                column: "levelId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicsStage_schoolId",
                table: "AcademicsStage",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicTermSet_AcademicYearId",
                table: "AcademicTermSet",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicTermSet_SchoolId",
                table: "AcademicTermSet",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_AcademicYear_SchoolId",
                table: "AcademicYear",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Adminnotifications_SenderId",
                table: "Adminnotifications",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_AdminSuggestionReplies_SuggestionId",
                table: "AdminSuggestionReplies",
                column: "SuggestionId");

            migrationBuilder.CreateIndex(
                name: "IX_Adminsuggestions_AcademicyearId",
                table: "Adminsuggestions",
                column: "AcademicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_Adminsuggestions_RecipientId",
                table: "Adminsuggestions",
                column: "RecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_Adminsuggestions_SchoolId",
                table: "Adminsuggestions",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Adminsuggestions_studentId",
                table: "Adminsuggestions",
                column: "studentId");

            migrationBuilder.CreateIndex(
                name: "IX_AdmissionNumberCounters_SchoolId",
                table: "AdmissionNumberCounters",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_AcademicYearId",
                table: "Applicants",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_casteId",
                table: "Applicants",
                column: "casteId");

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_ClassId",
                table: "Applicants",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_mothertongueId",
                table: "Applicants",
                column: "mothertongueId");

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_nationalityId",
                table: "Applicants",
                column: "nationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_ReligionId",
                table: "Applicants",
                column: "ReligionId");

            migrationBuilder.CreateIndex(
                name: "IX_Applicants_SchoolId",
                table: "Applicants",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantSiblings_ApplicantId",
                table: "ApplicantSiblings",
                column: "ApplicantId");

            migrationBuilder.CreateIndex(
                name: "IX_ApplicantSiblings_StudentId",
                table: "ApplicantSiblings",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_AreaOfInteresets_StudentId",
                table: "AreaOfInteresets",
                column: "StudentId");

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
                name: "IX_AspNetUsers_AcademicYearId",
                table: "AspNetUsers",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_busId",
                table: "AspNetUsers",
                column: "busId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_DepartmentId",
                table: "AspNetUsers",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_DesignationId",
                table: "AspNetUsers",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_ParentPickupId",
                table: "AspNetUsers",
                column: "ParentPickupId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_SchoolId",
                table: "AspNetUsers",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_StaffId_Unique",
                table: "AspNetUsers",
                column: "StaffId",
                unique: true,
                filter: "[StaffId] IS NOT NULL AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AssignFees_AcademicYearId",
                table: "AssignFees",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignFees_ClassId",
                table: "AssignFees",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignFees_DivisionId",
                table: "AssignFees",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignFees_FeeTypeId",
                table: "AssignFees",
                column: "FeeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignFees_SchoolId",
                table: "AssignFees",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignFleet_BusId",
                table: "AssignFleet",
                column: "BusId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignFleet_CaretakerId",
                table: "AssignFleet",
                column: "CaretakerId");

            migrationBuilder.CreateIndex(
                name: "IX_AssignFleet_DriverId",
                table: "AssignFleet",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_Assignteachers_AcademicStageId",
                table: "Assignteachers",
                column: "AcademicStageId");

            migrationBuilder.CreateIndex(
                name: "IX_Assignteachers_class_id",
                table: "Assignteachers",
                column: "class_id");

            migrationBuilder.CreateIndex(
                name: "IX_Assignteachers_div_id",
                table: "Assignteachers",
                column: "div_id");

            migrationBuilder.CreateIndex(
                name: "IX_Assignteachers_SchoolId",
                table: "Assignteachers",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Assignteachers_teacher_id",
                table: "Assignteachers",
                column: "teacher_id");

            migrationBuilder.CreateIndex(
                name: "IX_Assignteachers_TeacherId",
                table: "Assignteachers",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceDevices_SchoolId",
                schema: "dbo",
                table: "AttendanceDevices",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendancelogs_academicyearId",
                table: "Attendancelogs",
                column: "academicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendancelogs_ClassId",
                table: "Attendancelogs",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendancelogs_DivisionId",
                table: "Attendancelogs",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Attendancelogs_schoolId",
                table: "Attendancelogs",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_attendanceofteacher_teacherid",
                table: "attendanceofteacher",
                column: "teacherid");

            migrationBuilder.CreateIndex(
                name: "IX_attendanceofteacher_teacherlogId",
                table: "attendanceofteacher",
                column: "teacherlogId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceRfidDevice_SchoolId",
                table: "AttendanceRfidDevice",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_attendances_AttendancelogId",
                table: "attendances",
                column: "AttendancelogId");

            migrationBuilder.CreateIndex(
                name: "IX_attendances_ClassId",
                table: "attendances",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_attendances_studentid",
                table: "attendances",
                column: "studentid");

            migrationBuilder.CreateIndex(
                name: "IX_attendancesstaffs_staffid",
                table: "attendancesstaffs",
                column: "staffid");

            migrationBuilder.CreateIndex(
                name: "IX_attendancesstaffs_stafflogId",
                table: "attendancesstaffs",
                column: "stafflogId");

            migrationBuilder.CreateIndex(
                name: "IX_attendancestafflog_academicyearId",
                table: "attendancestafflog",
                column: "academicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_attendancestafflog_schoolId",
                table: "attendancestafflog",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_AttendanceTrackers_StudentId",
                table: "AttendanceTrackers",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_BoardingPoints_SchoolId",
                table: "BoardingPoints",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_AcademicYearId",
                table: "Books",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_SchoolId",
                table: "Books",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowerTransactions_academicyearId",
                table: "BorrowerTransactions",
                column: "academicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowerTransactions_BookId",
                table: "BorrowerTransactions",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowerTransactions_schoolId",
                table: "BorrowerTransactions",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowerTransactions_StaffId",
                table: "BorrowerTransactions",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowerTransactions_StudentId",
                table: "BorrowerTransactions",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_BorrowerTransactions_TeacherId",
                table: "BorrowerTransactions",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_BroadcastMessages_ClassId",
                table: "BroadcastMessages",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_BroadcastMessages_DivisionId",
                table: "BroadcastMessages",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_BroadcastMessages_TeacherId",
                table: "BroadcastMessages",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_Busdelay_driverId",
                table: "Busdelay",
                column: "driverId");

            migrationBuilder.CreateIndex(
                name: "IX_BusJourneyConfigs_SchoolId",
                table: "BusJourneyConfigs",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_BusMaintainces_AcademicYearId",
                table: "BusMaintainces",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_BusMaintainces_BusId",
                table: "BusMaintainces",
                column: "BusId");

            migrationBuilder.CreateIndex(
                name: "IX_BusMaintainces_SchoolId",
                table: "BusMaintainces",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_BusRoutes_CaretakerId",
                table: "BusRoutes",
                column: "CaretakerId");

            migrationBuilder.CreateIndex(
                name: "IX_BusRoutes_DriverId",
                table: "BusRoutes",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_BusRoutes_schoolId",
                table: "BusRoutes",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_BusRoutes_VehicleId",
                table: "BusRoutes",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Castes_ReligionId",
                table: "Castes",
                column: "ReligionId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_ReceiverId",
                table: "ChatMessages",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_SenderId",
                table: "ChatMessages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatUserAvailability_UserId",
                table: "ChatUserAvailability",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassAccessories_AccessoryId",
                table: "ClassAccessories",
                column: "AccessoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassAccessories_ClassId",
                table: "ClassAccessories",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassAccessories_DivisionId",
                table: "ClassAccessories",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassAndSubjects_ClassId",
                table: "ClassAndSubjects",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassAndSubjects_SubjectId",
                table: "ClassAndSubjects",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Classes_SchoolId",
                table: "Classes",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_classtimetables_academicyearId",
                table: "classtimetables",
                column: "academicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_classtimetables_classId",
                table: "classtimetables",
                column: "classId");

            migrationBuilder.CreateIndex(
                name: "IX_classtimetables_divisionId",
                table: "classtimetables",
                column: "divisionId");

            migrationBuilder.CreateIndex(
                name: "IX_classtimetables_schoolId",
                table: "classtimetables",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_classtimetables_subId",
                table: "classtimetables",
                column: "subId");

            migrationBuilder.CreateIndex(
                name: "IX_classtimetables_teacherId",
                table: "classtimetables",
                column: "teacherId");

            migrationBuilder.CreateIndex(
                name: "IX_Departments_schoolId",
                table: "Departments",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Designations_schoolid",
                table: "Designations",
                column: "schoolid");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceAssignedRFID_DeviceRFIDId",
                table: "DeviceAssignedRFID",
                column: "DeviceRFIDId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceAssignedRFID_StudentRFIDId",
                table: "DeviceAssignedRFID",
                column: "StudentRFIDId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceManagement_SchoolId",
                table: "DeviceManagement",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceManagement_VehicleId",
                table: "DeviceManagement",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceRFID_DeviceId",
                table: "DeviceRFID",
                column: "DeviceId");

            migrationBuilder.CreateIndex(
                name: "IX_DeviceRFID_VehicleId",
                table: "DeviceRFID",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectReports_DepartmentId",
                table: "DirectReports",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_DirectReports_DesignationId",
                table: "DirectReports",
                column: "DesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_Districts_StateId",
                table: "Districts",
                column: "StateId");

            migrationBuilder.CreateIndex(
                name: "IX_Divisions_ClassId",
                table: "Divisions",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_DriverNotification_DriverId",
                table: "DriverNotification",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_EmergencyContacts_StudentId",
                table: "EmergencyContacts",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Event_SchoolId",
                table: "Event",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_examCategories_SchoolId",
                table: "examCategories",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ExamClassSchedules_ExamTimeTableExamID",
                table: "ExamClassSchedules",
                column: "ExamTimeTableExamID");

            migrationBuilder.CreateIndex(
                name: "IX_examdivision_DivisionId",
                table: "examdivision",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_examdivision_examid",
                table: "examdivision",
                column: "examid");

            migrationBuilder.CreateIndex(
                name: "IX_examsubjects_AcademicYearId",
                table: "examsubjects",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_examsubjects_ClassId",
                table: "examsubjects",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_examsubjects_examId",
                table: "examsubjects",
                column: "examId");

            migrationBuilder.CreateIndex(
                name: "IX_examsubjects_SubjectId",
                table: "examsubjects",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_examtimetables_academicyearid",
                table: "examtimetables",
                column: "academicyearid");

            migrationBuilder.CreateIndex(
                name: "IX_examtimetables_classid",
                table: "examtimetables",
                column: "classid");

            migrationBuilder.CreateIndex(
                name: "IX_examtimetables_createdbyid",
                table: "examtimetables",
                column: "createdbyid");

            migrationBuilder.CreateIndex(
                name: "IX_examtimetables_schoolId",
                table: "examtimetables",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCategorySet_AcademicYearId",
                table: "ExpenseCategorySet",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseCategorySet_SchoolId",
                table: "ExpenseCategorySet",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseDetailSet_ExpenseId",
                table: "ExpenseDetailSet",
                column: "ExpenseId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_AcademicYearId",
                table: "Expenses",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_SchoolId",
                table: "Expenses",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseSet_AcademicYearId",
                table: "ExpenseSet",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseSet_CategoryId",
                table: "ExpenseSet",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_ExpenseSet_SchoolId",
                table: "ExpenseSet",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraCurriculars_schoolId",
                table: "ExtraCurriculars",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtraFee_FeeTypeId",
                table: "ExtraFee",
                column: "FeeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeAdjustmentRuleSet_AcademicYearId",
                table: "FeeAdjustmentRuleSet",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeAdjustmentRuleSet_FeeAdjustmentTypeId",
                table: "FeeAdjustmentRuleSet",
                column: "FeeAdjustmentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeAdjustmentRuleSet_SchoolId",
                table: "FeeAdjustmentRuleSet",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeAdjustments_RouteId",
                table: "FeeAdjustments",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeAdjustments_SchoolId",
                table: "FeeAdjustments",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeCatalogs_SchoolId",
                table: "FeeCatalogs",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeCategorySet_AcademicYearId",
                table: "FeeCategorySet",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeCategorySet_SchoolId",
                table: "FeeCategorySet",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Feedback_SurveyId",
                table: "Feedback",
                column: "SurveyId");

            migrationBuilder.CreateIndex(
                name: "IX_FeePaymentSet_SchoolId",
                table: "FeePaymentSet",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeType_AcademicYearId",
                table: "FeeType",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_FeeType_SchoolId",
                table: "FeeType",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Gradebook_ExamId",
                table: "Gradebook",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_Gradebook_SchoolId",
                table: "Gradebook",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_GradeMark_ExamTimeTableExamID",
                table: "GradeMark",
                column: "ExamTimeTableExamID");

            migrationBuilder.CreateIndex(
                name: "IX_GradeMark_schoolid",
                table: "GradeMark",
                column: "schoolid");

            migrationBuilder.CreateIndex(
                name: "IX_Hobbies_StudentId",
                table: "Hobbies",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Holidays_SchoolId",
                schema: "adm",
                table: "Holidays",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_academicyearId",
                table: "Homework",
                column: "academicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_classId",
                table: "Homework",
                column: "classId");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_DivisionId",
                table: "Homework",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_schoolId",
                table: "Homework",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_StudentId",
                table: "Homework",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_SubjectId",
                table: "Homework",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_Homework_TeacherId",
                table: "Homework",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeworkCorrections_HomeworkId",
                table: "HomeworkCorrections",
                column: "HomeworkId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeworkCorrections_StudentId",
                table: "HomeworkCorrections",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeworkCorrections_SubjectId",
                table: "HomeworkCorrections",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_HomeworkCorrections_TeacherId",
                table: "HomeworkCorrections",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_AcademicYearId",
                table: "Incomes",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_ClassId",
                table: "Incomes",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_DivisionId",
                table: "Incomes",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_FeeTypeId",
                table: "Incomes",
                column: "FeeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Incomes_StudentId",
                table: "Incomes",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_AcademicyearId",
                table: "LeaveRequests",
                column: "AcademicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_ClassId",
                table: "LeaveRequests",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_DivisionsDivisionId",
                table: "LeaveRequests",
                column: "DivisionsDivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveRequests_StudentId",
                table: "LeaveRequests",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_leaves_academicyearId",
                table: "leaves",
                column: "academicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_leaves_SchoolId",
                table: "leaves",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_leaves_studentId",
                table: "leaves",
                column: "studentId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveTeachers_SchoolId",
                table: "LeaveTeachers",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_LeaveTeachers_TeacherId",
                table: "LeaveTeachers",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_LecturesUnassignedAfterTimeTableL1s_SchoolId",
                table: "LecturesUnassignedAfterTimeTableL1s",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_LecturesUnassignedAfterTimeTableL2s_SchoolId",
                table: "LecturesUnassignedAfterTimeTableL2s",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveClass_ClassId",
                table: "LiveClass",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveClass_DivisionId",
                table: "LiveClass",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveClassparticipants_liveclassteacherId",
                table: "LiveClassparticipants",
                column: "liveclassteacherId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveClassparticipants_studentid",
                table: "LiveClassparticipants",
                column: "studentid");

            migrationBuilder.CreateIndex(
                name: "IX_LiveClassTeacher_academicyearId",
                table: "LiveClassTeacher",
                column: "academicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveClassTeacher_ClassId",
                table: "LiveClassTeacher",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveClassTeacher_DivisionId",
                table: "LiveClassTeacher",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveClassTeacher_schoolId",
                table: "LiveClassTeacher",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveClassTeacher_SubjectId",
                table: "LiveClassTeacher",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveClassTeacher_TeacherId",
                table: "LiveClassTeacher",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveMeetings_AcademicYearId",
                table: "LiveMeetings",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveMeetings_ClassId",
                table: "LiveMeetings",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveMeetings_DivisionId",
                table: "LiveMeetings",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveMeetings_ParentId",
                table: "LiveMeetings",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveMeetings_SchoolId",
                table: "LiveMeetings",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_LiveMeetings_TeacherId",
                table: "LiveMeetings",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_logattendanceteachers_academicyearId",
                table: "logattendanceteachers",
                column: "academicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_logattendanceteachers_schoolId",
                table: "logattendanceteachers",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHistories_StudentId",
                table: "MedicalHistories",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_medicalinformation_studentid",
                table: "medicalinformation",
                column: "studentid");

            migrationBuilder.CreateIndex(
                name: "IX_medications_SchoolId",
                table: "medications",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_medications_StudentId",
                table: "medications",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_MeetingParticipants_MeetingId",
                table: "MeetingParticipants",
                column: "MeetingId");

            migrationBuilder.CreateIndex(
                name: "IX_Notice_AcademicYearId",
                table: "Notice",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Notice_SchoolId",
                table: "Notice",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_NoticeClasses_ClassId",
                table: "NoticeClasses",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_NoticeClasses_NoticeId",
                table: "NoticeClasses",
                column: "NoticeId");

            migrationBuilder.CreateIndex(
                name: "IX_NoticeRecipients_NoticeId",
                table: "NoticeRecipients",
                column: "NoticeId");

            migrationBuilder.CreateIndex(
                name: "IX_NoticeRecipients_RoleId",
                table: "NoticeRecipients",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_notificationChannels_NotificationId",
                table: "notificationChannels",
                column: "NotificationId");

            migrationBuilder.CreateIndex(
                name: "IX_Notificationcontrols_SchoolId",
                table: "Notificationcontrols",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_ParentId",
                table: "Notifications",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_OtherReference_ClassId",
                table: "OtherReference",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_OtherReference_DivisionId",
                table: "OtherReference",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_OtherReference_SchoolId",
                table: "OtherReference",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_OtherReference_SubjectId",
                table: "OtherReference",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentCommunication_ParentId",
                table: "ParentCommunication",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentCommunication_TeacherId",
                table: "ParentCommunication",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentDevices_ParentId",
                table: "ParentDevices",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentPickup_PickupPointBoardingPointId",
                table: "ParentPickup",
                column: "PickupPointBoardingPointId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentPickup_PickupPointPickupId",
                table: "ParentPickup",
                column: "PickupPointPickupId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentPickup_RouteId",
                table: "ParentPickup",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentStudents_StudentId",
                table: "ParentStudents",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentSuggestion_AcademicyearId",
                table: "ParentSuggestion",
                column: "AcademicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentSuggestion_ParentId",
                table: "ParentSuggestion",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentSuggestion_Recipient",
                table: "ParentSuggestion",
                column: "Recipient");

            migrationBuilder.CreateIndex(
                name: "IX_ParentSuggestion_SchoolId",
                table: "ParentSuggestion",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentSuggestion_StudentId",
                table: "ParentSuggestion",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentSuggestion_TeacherId",
                table: "ParentSuggestion",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_ParentSuggestion_TransportAdminId",
                table: "ParentSuggestion",
                column: "TransportAdminId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentHistories_StudentFeeId",
                table: "PaymentHistories",
                column: "StudentFeeId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentType_AcademicYearId",
                table: "PaymentType",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_PaymentType_SchoolId",
                table: "PaymentType",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupPoint_SchoolId",
                table: "PickupPoint",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_PickupPoint_VehicleId",
                table: "PickupPoint",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_promotion_studentId",
                table: "promotion",
                column: "studentId");

            migrationBuilder.CreateIndex(
                name: "IX_results_academicYearId",
                table: "results",
                column: "academicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_results_classId",
                table: "results",
                column: "classId");

            migrationBuilder.CreateIndex(
                name: "IX_results_divisionId",
                table: "results",
                column: "divisionId");

            migrationBuilder.CreateIndex(
                name: "IX_results_examtypeId",
                table: "results",
                column: "examtypeId");

            migrationBuilder.CreateIndex(
                name: "IX_results_SchoolId",
                table: "results",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_results_subjectId",
                table: "results",
                column: "subjectId");

            migrationBuilder.CreateIndex(
                name: "IX_results_TeacherId",
                table: "results",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_results_TeacherId1",
                table: "results",
                column: "TeacherId1");

            migrationBuilder.CreateIndex(
                name: "IX_RouteBoardingPoints_BoardingPointId",
                table: "RouteBoardingPoints",
                column: "BoardingPointId");

            migrationBuilder.CreateIndex(
                name: "IX_RouteBoardingPoints_RouteId",
                table: "RouteBoardingPoints",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolMasterDataLecturesAssigneds_SchoolId",
                table: "SchoolMasterDataLecturesAssigneds",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolMasterDataLecturesRemainings_SchoolId",
                table: "SchoolMasterDataLecturesRemainings",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolTimeTableL1s_SchoolId",
                table: "SchoolTimeTableL1s",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SchoolTimeTableL2s_SchoolId",
                table: "SchoolTimeTableL2s",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Skills_SchoolId",
                table: "Skills",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SocialContact_SchoolId",
                table: "SocialContact",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_SocialContact_StudentId",
                table: "SocialContact",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcClassTemplates_AcademicYearId",
                table: "SpcClassTemplates",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcClassTemplates_ClassId",
                table: "SpcClassTemplates",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcClassTemplates_TemplateId",
                table: "SpcClassTemplates",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcCognitivePerformanceLevels_TemplateId",
                table: "SpcCognitivePerformanceLevels",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcCognitiveSectionItems_SectionId",
                table: "SpcCognitiveSectionItems",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcCognitiveSections_TemplateId",
                table: "SpcCognitiveSections",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcCompetencyGrades_TemplateId",
                table: "SpcCompetencyGrades",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcCompetencySectionItems_SubSectionId",
                table: "SpcCompetencySectionItems",
                column: "SubSectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcCompetencySections_TemplateId",
                table: "SpcCompetencySections",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcCompetencySubSections_SectionId",
                table: "SpcCompetencySubSections",
                column: "SectionId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcCompetencyTerms_TemplateId",
                table: "SpcCompetencyTerms",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCognitiveEntries_ItemId",
                table: "SpcStudentProgressResultCognitiveEntries",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCognitiveEntries_LevelId",
                table: "SpcStudentProgressResultCognitiveEntries",
                column: "LevelId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCognitiveEntries_ResultId",
                table: "SpcStudentProgressResultCognitiveEntries",
                column: "ResultId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCognitives_ClassId",
                table: "SpcStudentProgressResultCognitives",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCognitives_DivisionId",
                table: "SpcStudentProgressResultCognitives",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCognitives_StudentId",
                table: "SpcStudentProgressResultCognitives",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCognitives_TeacherId",
                table: "SpcStudentProgressResultCognitives",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCompetencies_ClassId",
                table: "SpcStudentProgressResultCompetencies",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCompetencies_DivisionId",
                table: "SpcStudentProgressResultCompetencies",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCompetencies_StudentId",
                table: "SpcStudentProgressResultCompetencies",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCompetencies_TeacherId",
                table: "SpcStudentProgressResultCompetencies",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCompetencyEntries_GradeId",
                table: "SpcStudentProgressResultCompetencyEntries",
                column: "GradeId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCompetencyEntries_ItemResultId",
                table: "SpcStudentProgressResultCompetencyEntries",
                column: "ItemResultId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCompetencyEntries_TermId",
                table: "SpcStudentProgressResultCompetencyEntries",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCompetencyItems_ItemId",
                table: "SpcStudentProgressResultCompetencyItems",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultCompetencyItems_ResultId",
                table: "SpcStudentProgressResultCompetencyItems",
                column: "ResultId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultPublications_AcademicYearId",
                table: "SpcStudentProgressResultPublications",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultPublications_CognitiveResultId",
                table: "SpcStudentProgressResultPublications",
                column: "CognitiveResultId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultPublications_CompetencyResultId",
                table: "SpcStudentProgressResultPublications",
                column: "CompetencyResultId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultPublications_ParentId",
                table: "SpcStudentProgressResultPublications",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultPublications_RemarkResultId",
                table: "SpcStudentProgressResultPublications",
                column: "RemarkResultId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultPublications_StudentId",
                table: "SpcStudentProgressResultPublications",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultRemarks_ClassId",
                table: "SpcStudentProgressResultRemarks",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultRemarks_DivisionId",
                table: "SpcStudentProgressResultRemarks",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultRemarks_StudentId",
                table: "SpcStudentProgressResultRemarks",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultRemarks_TeacherId",
                table: "SpcStudentProgressResultRemarks",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcStudentProgressResultRemarks_TemplateId",
                table: "SpcStudentProgressResultRemarks",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcTemplateImages_TemplateId",
                table: "SpcTemplateImages",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SpcTemplates_SchoolId",
                table: "SpcTemplates",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Sports_SchoolId",
                table: "Sports",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffCertificates_StaffId",
                table: "StaffCertificates",
                column: "StaffId");

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_SchoolId",
                table: "Staffs",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_StaffDesignationId",
                table: "Staffs",
                column: "StaffDesignationId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffSwipeAttendance_UserId",
                schema: "HRMS",
                table: "StaffSwipeAttendance",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_StaffWorkexperiences_UserId",
                table: "StaffWorkexperiences",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Staffworkhistory_SchoolId",
                table: "Staffworkhistory",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Staffworkhistory_staffId",
                table: "Staffworkhistory",
                column: "staffId");

            migrationBuilder.CreateIndex(
                name: "IX_StoreProducts_CategoryId",
                table: "StoreProducts",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_streamschool_levelId",
                table: "streamschool",
                column: "levelId");

            migrationBuilder.CreateIndex(
                name: "IX_streamschool_schoolId",
                table: "streamschool",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_studentachievement_academicyearId",
                table: "studentachievement",
                column: "academicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_studentachievement_schoolId",
                table: "studentachievement",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_studentachievement_students_id",
                table: "studentachievement",
                column: "students_id");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAdjustmentTransactionSet_FeeTransactionHeaderId",
                table: "StudentFeeAdjustmentTransactionSet",
                column: "FeeTransactionHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAdjustmentTransactionSet_StudentAdjustmentId",
                table: "StudentFeeAdjustmentTransactionSet",
                column: "StudentAdjustmentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleAdjustSet_AdjustId",
                table: "StudentFeeAssignmentRuleAdjustSet",
                column: "AdjustId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleAdjustSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleAdjustSet",
                column: "StudentFeeAssignmentRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleClassSet_ClassId",
                table: "StudentFeeAssignmentRuleClassSet",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleClassSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleClassSet",
                column: "StudentFeeAssignmentRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleFineSet_FineId",
                table: "StudentFeeAssignmentRuleFineSet",
                column: "FineId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleFineSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleFineSet",
                column: "StudentFeeAssignmentRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRulePeriodSet_AdjustId",
                table: "StudentFeeAssignmentRulePeriodSet",
                column: "AdjustId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRulePeriodSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRulePeriodSet",
                column: "StudentFeeAssignmentRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRulePeriodSet_TermId",
                table: "StudentFeeAssignmentRulePeriodSet",
                column: "TermId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleSet_AcademicYearId",
                table: "StudentFeeAssignmentRuleSet",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleSet_FeeCategoryId",
                table: "StudentFeeAssignmentRuleSet",
                column: "FeeCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleSet_SchoolId",
                table: "StudentFeeAssignmentRuleSet",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleStageSet_AcademicStageId",
                table: "StudentFeeAssignmentRuleStageSet",
                column: "AcademicStageId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleStageSet_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStageSet",
                column: "StudentFeeAssignmentRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleStudent_StudentFeeAssignmentRuleId",
                table: "StudentFeeAssignmentRuleStudent",
                column: "StudentFeeAssignmentRuleId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeAssignmentRuleStudent_StudentId",
                table: "StudentFeeAssignmentRuleStudent",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeFineSet_AcademicYearId",
                table: "StudentFeeFineSet",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeFineSet_SchoolId",
                table: "StudentFeeFineSet",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeFineTransactionSet_FeeTransactionHeaderId",
                table: "StudentFeeFineTransactionSet",
                column: "FeeTransactionHeaderId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeFineTransactionSet_StudentFineId",
                table: "StudentFeeFineTransactionSet",
                column: "StudentFineId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFees_FeeTypeId",
                table: "StudentFees",
                column: "FeeTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFees_SchoolId",
                table: "StudentFees",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFees_StudentId",
                table: "StudentFees",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeTransactionHeaderSet_AcademicYearId",
                table: "StudentFeeTransactionHeaderSet",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeTransactionHeaderSet_FeeCategoryId",
                table: "StudentFeeTransactionHeaderSet",
                column: "FeeCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeTransactionHeaderSet_PaymentId",
                table: "StudentFeeTransactionHeaderSet",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeTransactionHeaderSet_SchoolId",
                table: "StudentFeeTransactionHeaderSet",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeTransactionHeaderSet_StudentId",
                table: "StudentFeeTransactionHeaderSet",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeTransactionHeaderSet_TrasactionLineTermId",
                table: "StudentFeeTransactionHeaderSet",
                column: "TrasactionLineTermId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeTransactions_AssignFeeId",
                table: "StudentFeeTransactions",
                column: "AssignFeeId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeTransactions_OrderDetailsId",
                table: "StudentFeeTransactions",
                column: "OrderDetailsId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentFeeTransactions_StudentId",
                table: "StudentFeeTransactions",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentHomeworkSubmissions_HomeworkId",
                table: "StudentHomeworkSubmissions",
                column: "HomeworkId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentHomeworkSubmissions_StudentId",
                table: "StudentHomeworkSubmissions",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_studentlanguage_StudentId",
                table: "studentlanguage",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentParentLoginSettings_StudentId",
                table: "StudentParentLoginSettings",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_studentresultpublish_AcademicYearId",
                table: "studentresultpublish",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_studentresultpublish_classId",
                table: "studentresultpublish",
                column: "classId");

            migrationBuilder.CreateIndex(
                name: "IX_studentresultpublish_divisionId",
                table: "studentresultpublish",
                column: "divisionId");

            migrationBuilder.CreateIndex(
                name: "IX_studentresultpublish_ExamId",
                table: "studentresultpublish",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_studentresults_resultId",
                table: "studentresults",
                column: "resultId");

            migrationBuilder.CreateIndex(
                name: "IX_studentresults_studentid",
                table: "studentresults",
                column: "studentid");

            migrationBuilder.CreateIndex(
                name: "IX_StudentResultSubmission_AcademicYearId",
                table: "StudentResultSubmission",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentResultSubmission_classId",
                table: "StudentResultSubmission",
                column: "classId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentResultSubmission_divisionId",
                table: "StudentResultSubmission",
                column: "divisionId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentResultSubmission_ExamId",
                table: "StudentResultSubmission",
                column: "ExamId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentRFIDs_SchoolId",
                table: "StudentRFIDs",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentRFIDs_StudentId",
                table: "StudentRFIDs",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_AadhaarCardNumber",
                table: "Students",
                column: "AadhaarCardNumber",
                unique: true,
                filter: "[AadhaarCardNumber] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Students_AcademicYearId",
                table: "Students",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_casteId",
                table: "Students",
                column: "casteId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ClassId",
                table: "Students",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_DivisionId",
                table: "Students",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_mothertongueId",
                table: "Students",
                column: "mothertongueId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_mydistrictId",
                table: "Students",
                column: "mydistrictId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_mystateId",
                table: "Students",
                column: "mystateId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_nationalityId",
                table: "Students",
                column: "nationalityId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_ReligionId",
                table: "Students",
                column: "ReligionId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_residentstatus",
                table: "Students",
                column: "residentstatus");

            migrationBuilder.CreateIndex(
                name: "IX_Students_SchoolId",
                table: "Students",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Studentsibiling_ClassId",
                table: "Studentsibiling",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Studentsibiling_divisionId",
                table: "Studentsibiling",
                column: "divisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Studentsibiling_StudentId",
                table: "Studentsibiling",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentSwipeAttendance_StudentId",
                table: "StudentSwipeAttendance",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTeacherRfidTable_SchoolId",
                schema: "Transportation",
                table: "StudentTeacherRfidTable",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAllocations_BoardingPointId",
                table: "StudentTransportAllocations",
                column: "BoardingPointId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAllocations_BusRouteId",
                table: "StudentTransportAllocations",
                column: "BusRouteId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentTransportAllocations_StudentId",
                table: "StudentTransportAllocations",
                column: "StudentId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Subject_AcademicsStageId",
                table: "Subject",
                column: "AcademicsStageId");

            migrationBuilder.CreateIndex(
                name: "IX_Subject_academicstageId",
                table: "Subject",
                column: "academicstageId");

            migrationBuilder.CreateIndex(
                name: "IX_Subject_DepartmentId",
                table: "Subject",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Subject_depId",
                table: "Subject",
                column: "depId");

            migrationBuilder.CreateIndex(
                name: "IX_Subject_SchoolId",
                table: "Subject",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjectstream_streamId",
                table: "Subjectstream",
                column: "streamId");

            migrationBuilder.CreateIndex(
                name: "IX_Subjectstream_SubjectId",
                table: "Subjectstream",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_SuggestionReply_SuggestionId",
                table: "SuggestionReply",
                column: "SuggestionId");

            migrationBuilder.CreateIndex(
                name: "IX_Survey_SchoolId",
                table: "Survey",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_Teacheracademicstage_AcademicstageId",
                table: "Teacheracademicstage",
                column: "AcademicstageId");

            migrationBuilder.CreateIndex(
                name: "IX_Teacheracademicstage_TeacherId",
                table: "Teacheracademicstage",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAllocations_AcademicStageId",
                table: "TeacherAllocations",
                column: "AcademicStageId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAllocations_AcademicYearId",
                table: "TeacherAllocations",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAllocations_ClassId",
                table: "TeacherAllocations",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAllocations_DivisionId",
                table: "TeacherAllocations",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAllocations_SchoolId",
                table: "TeacherAllocations",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAllocations_SubjectId",
                table: "TeacherAllocations",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAllocations_TeacherId",
                table: "TeacherAllocations",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAllocations_TeacherId1",
                table: "TeacherAllocations",
                column: "TeacherId1");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherAttendances_StudentId",
                table: "TeacherAttendances",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherCertificates_TeacherId",
                table: "TeacherCertificates",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherClasses_ClassId",
                table: "TeacherClasses",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherClasses_DivisionId",
                table: "TeacherClasses",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherClasses_TeacherId",
                table: "TeacherClasses",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherCommunication_ParentId",
                table: "TeacherCommunication",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherCommunication_TeacherId",
                table: "TeacherCommunication",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_Teacherdepartment_departmentId",
                table: "Teacherdepartment",
                column: "departmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Teacherdepartment_TeacherId",
                table: "Teacherdepartment",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherDevice_TeacherId",
                table: "TeacherDevice",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherHomeWork_ClassId",
                table: "TeacherHomeWork",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherHomeWork_DivisionId",
                table: "TeacherHomeWork",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherHomeworkNotification_HomeworkId",
                table: "TeacherHomeworkNotification",
                column: "HomeworkId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherHomeworkNotification_studentId",
                table: "TeacherHomeworkNotification",
                column: "studentId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherIntrests_TeacherId",
                table: "TeacherIntrests",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherMarks_StudentId",
                table: "TeacherMarks",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherMarks_SubjectId",
                table: "TeacherMarks",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherMarks_TeacherId",
                table: "TeacherMarks",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherNotifications_StudentId",
                table: "TeacherNotifications",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherReply_SuggestionId",
                table: "TeacherReply",
                column: "SuggestionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeachersSkills_TeacherId",
                table: "TeachersSkills",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjects_AcademicStageId",
                table: "TeacherSubjects",
                column: "AcademicStageId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjects_subjectId",
                table: "TeacherSubjects",
                column: "subjectId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSubjects_TeacherId",
                table: "TeacherSubjects",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSuggestion_AcademicyearId",
                table: "TeacherSuggestion",
                column: "AcademicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSuggestion_RecipientId",
                table: "TeacherSuggestion",
                column: "RecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSuggestion_SchoolId",
                table: "TeacherSuggestion",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSuggestion_studentId",
                table: "TeacherSuggestion",
                column: "studentId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSuggestion_TeacherId",
                table: "TeacherSuggestion",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherSuggestionReplies_SuggestionId",
                table: "TeacherSuggestionReplies",
                column: "SuggestionId");

            migrationBuilder.CreateIndex(
                name: "IX_TeacherWorkexperiences_UserId",
                table: "TeacherWorkexperiences",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Textbook_ClassId",
                table: "Textbook",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_Textbook_DivisionId",
                table: "Textbook",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_Textbook_SchoolId",
                table: "Textbook",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeSlot_AcademicyearId",
                table: "TimeSlot",
                column: "AcademicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeSlot_ClassId",
                table: "TimeSlot",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeSlot_SchoolId",
                table: "TimeSlot",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeSlotClasses_ClassId",
                table: "TimeSlotClasses",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableConfigs_SchoolId",
                table: "TimetableConfigs",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableGenes_TimetableId",
                table: "TimetableGenes",
                column: "TimetableId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectCombinationClass_ClassId",
                table: "TimeTableMasterSubjectCombinationClass",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectCombinationClass_DivisionId_ClassId_TimeTableMasterSubjectCombinationId",
                table: "TimeTableMasterSubjectCombinationClass",
                columns: new[] { "DivisionId", "ClassId", "TimeTableMasterSubjectCombinationId" },
                unique: true,
                filter: "[DivisionId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectCombinationClass_TimeTableMasterSubjectCombinationId",
                table: "TimeTableMasterSubjectCombinationClass",
                column: "TimeTableMasterSubjectCombinationId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasterSubjectCombinations_AcademicsStageId",
                table: "TimetableMasterSubjectCombinations",
                column: "AcademicsStageId");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasterSubjectCombinations_SchoolId_Subject1Id_Subject2Id",
                table: "TimetableMasterSubjectCombinations",
                columns: new[] { "SchoolId", "Subject1Id", "Subject2Id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasterSubjectCombinations_Subject1Id",
                table: "TimetableMasterSubjectCombinations",
                column: "Subject1Id");

            migrationBuilder.CreateIndex(
                name: "IX_TimetableMasterSubjectCombinations_Subject2Id",
                table: "TimetableMasterSubjectCombinations",
                column: "Subject2Id");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectSplits_AcademicStageId",
                table: "TimeTableMasterSubjectSplits",
                column: "AcademicStageId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectSplits_ClassId",
                table: "TimeTableMasterSubjectSplits",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectSplits_SchoolId",
                table: "TimeTableMasterSubjectSplits",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectSplits_StreamId",
                table: "TimeTableMasterSubjectSplits",
                column: "StreamId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectSplits_Subject1Id",
                table: "TimeTableMasterSubjectSplits",
                column: "Subject1Id");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectSplits_Subject2Id",
                table: "TimeTableMasterSubjectSplits",
                column: "Subject2Id");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTableMasterSubjectSplits_Subject3Id",
                table: "TimeTableMasterSubjectSplits",
                column: "Subject3Id");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTables_AcademicYearId",
                table: "TimeTables",
                column: "AcademicYearId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTables_ClassId",
                table: "TimeTables",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_TimeTables_DivisionId",
                table: "TimeTables",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_transportAdminfeedbacks_AcademicyearId",
                table: "transportAdminfeedbacks",
                column: "AcademicyearId");

            migrationBuilder.CreateIndex(
                name: "IX_transportAdminfeedbacks_SchoolId",
                table: "transportAdminfeedbacks",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportAttendance_BusId",
                table: "TransportAttendance",
                column: "BusId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportAttendance_classid",
                table: "TransportAttendance",
                column: "classid");

            migrationBuilder.CreateIndex(
                name: "IX_TransportAttendance_divisionid",
                table: "TransportAttendance",
                column: "divisionid");

            migrationBuilder.CreateIndex(
                name: "IX_TransportAttendance_PickupId",
                table: "TransportAttendance",
                column: "PickupId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportAttendance_PickupPointPickupId",
                table: "TransportAttendance",
                column: "PickupPointPickupId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportAttendance_RouteId",
                table: "TransportAttendance",
                column: "RouteId");

            migrationBuilder.CreateIndex(
                name: "IX_TransportAttendance_studentid",
                table: "TransportAttendance",
                column: "studentid");

            migrationBuilder.CreateIndex(
                name: "IX_transportfeedbackrecipients_feedbackId",
                table: "transportfeedbackrecipients",
                column: "feedbackId");

            migrationBuilder.CreateIndex(
                name: "IX_transportfeedbackrecipients_RecipientId",
                table: "transportfeedbackrecipients",
                column: "RecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_UserDevices_UserId",
                table: "UserDevices",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleEmergencyContacts_SchoolId",
                table: "VehicleEmergencyContacts",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_vehicles_schoolId",
                table: "vehicles",
                column: "schoolId");

            migrationBuilder.CreateIndex(
                name: "IX_VerificationStatuses_UserId",
                table: "VerificationStatuses",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyPlanners_ClassId",
                table: "WeeklyPlanners",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyPlanners_DivisionId",
                table: "WeeklyPlanners",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyPlanners_SubjectId",
                table: "WeeklyPlanners",
                column: "SubjectId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyPlanners_TeacherId",
                table: "WeeklyPlanners",
                column: "TeacherId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklySchoolTimeTableL1s_SchoolId",
                table: "WeeklySchoolTimeTableL1s",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklySchoolTimeTableL2s_SchoolId",
                table: "WeeklySchoolTimeTableL2s",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTeacherFreePeriods_SchoolId",
                table: "WeeklyTeacherFreePeriods",
                column: "SchoolId");

            migrationBuilder.CreateIndex(
                name: "IX_WeeklyTeacherUsages_SchoolId",
                table: "WeeklyTeacherUsages",
                column: "SchoolId");

            migrationBuilder.AddForeignKey(
                name: "FK_Adminnotifications_AspNetUsers_SenderId",
                table: "Adminnotifications",
                column: "SenderId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AdminSuggestionReplies_Adminsuggestions_SuggestionId",
                table: "AdminSuggestionReplies",
                column: "SuggestionId",
                principalTable: "Adminsuggestions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Adminsuggestions_AspNetUsers_RecipientId",
                table: "Adminsuggestions",
                column: "RecipientId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_ParentPickup_ParentPickupId",
                table: "AspNetUsers",
                column: "ParentPickupId",
                principalTable: "ParentPickup",
                principalColumn: "ParentPickupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AcademicYear_Schools_SchoolId",
                table: "AcademicYear");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Schools_SchoolId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_BoardingPoints_Schools_SchoolId",
                table: "BoardingPoints");

            migrationBuilder.DropForeignKey(
                name: "FK_BusRoutes_Schools_schoolId",
                table: "BusRoutes");

            migrationBuilder.DropForeignKey(
                name: "FK_Departments_Schools_schoolId",
                table: "Departments");

            migrationBuilder.DropForeignKey(
                name: "FK_Designations_Schools_schoolid",
                table: "Designations");

            migrationBuilder.DropForeignKey(
                name: "FK_PickupPoint_Schools_SchoolId",
                table: "PickupPoint");

            migrationBuilder.DropForeignKey(
                name: "FK_vehicles_Schools_schoolId",
                table: "vehicles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_AcademicYear_AcademicYearId",
                table: "AspNetUsers");

            migrationBuilder.DropForeignKey(
                name: "FK_BusRoutes_AspNetUsers_CaretakerId",
                table: "BusRoutes");

            migrationBuilder.DropForeignKey(
                name: "FK_BusRoutes_AspNetUsers_DriverId",
                table: "BusRoutes");

            migrationBuilder.DropTable(
                name: "AcademicBackgroundExtraCurricular");

            migrationBuilder.DropTable(
                name: "AcademicBackgroundSkill");

            migrationBuilder.DropTable(
                name: "AcademicBackgroundSport");

            migrationBuilder.DropTable(
                name: "Academicclasses");

            migrationBuilder.DropTable(
                name: "AdminBroadcastMessageSet");

            migrationBuilder.DropTable(
                name: "Adminnotifications");

            migrationBuilder.DropTable(
                name: "AdminSuggestionReplies");

            migrationBuilder.DropTable(
                name: "AdmissionNumberCounters");

            migrationBuilder.DropTable(
                name: "ApplicantSiblings");

            migrationBuilder.DropTable(
                name: "AreaOfInteresets");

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
                name: "AssignFleet");

            migrationBuilder.DropTable(
                name: "Assignteachers");

            migrationBuilder.DropTable(
                name: "AttendanceDevices",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "attendanceofteacher");

            migrationBuilder.DropTable(
                name: "AttendanceRfidDevice");

            migrationBuilder.DropTable(
                name: "attendances");

            migrationBuilder.DropTable(
                name: "attendancesstaffs");

            migrationBuilder.DropTable(
                name: "AttendanceTrackers");

            migrationBuilder.DropTable(
                name: "BorrowerTransactions");

            migrationBuilder.DropTable(
                name: "BroadcastMessages");

            migrationBuilder.DropTable(
                name: "Busdelay");

            migrationBuilder.DropTable(
                name: "BusJourneyConfigs");

            migrationBuilder.DropTable(
                name: "BusMaintainces");

            migrationBuilder.DropTable(
                name: "categories");

            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.DropTable(
                name: "ChatUserAvailability");

            migrationBuilder.DropTable(
                name: "ClassAccessories");

            migrationBuilder.DropTable(
                name: "ClassAndSubjects");

            migrationBuilder.DropTable(
                name: "classtimetables");

            migrationBuilder.DropTable(
                name: "DesignationRoles");

            migrationBuilder.DropTable(
                name: "DeviceAssignedRFID");

            migrationBuilder.DropTable(
                name: "DirectReports");

            migrationBuilder.DropTable(
                name: "DriverChatMessage");

            migrationBuilder.DropTable(
                name: "DriverNotification");

            migrationBuilder.DropTable(
                name: "EmailServiceLogs");

            migrationBuilder.DropTable(
                name: "EmergencyContacts");

            migrationBuilder.DropTable(
                name: "EntityConfigurations");

            migrationBuilder.DropTable(
                name: "Event");

            migrationBuilder.DropTable(
                name: "examCategories");

            migrationBuilder.DropTable(
                name: "Examclasses");

            migrationBuilder.DropTable(
                name: "ExamClassSchedules");

            migrationBuilder.DropTable(
                name: "examdivision");

            migrationBuilder.DropTable(
                name: "examsubjects");

            migrationBuilder.DropTable(
                name: "ExpenseDetailSet");

            migrationBuilder.DropTable(
                name: "Expenses");

            migrationBuilder.DropTable(
                name: "ExtraFee");

            migrationBuilder.DropTable(
                name: "FeeAdjustments");

            migrationBuilder.DropTable(
                name: "FeeCatalogs");

            migrationBuilder.DropTable(
                name: "Feedback");

            migrationBuilder.DropTable(
                name: "GPSDatas");

            migrationBuilder.DropTable(
                name: "Gradebook");

            migrationBuilder.DropTable(
                name: "GradeMark");

            migrationBuilder.DropTable(
                name: "Hobbies");

            migrationBuilder.DropTable(
                name: "Holidays",
                schema: "adm");

            migrationBuilder.DropTable(
                name: "HomeworkCorrections");

            migrationBuilder.DropTable(
                name: "Incomes");

            migrationBuilder.DropTable(
                name: "LeaveRequests");

            migrationBuilder.DropTable(
                name: "leaves");

            migrationBuilder.DropTable(
                name: "LeaveTeachers");

            migrationBuilder.DropTable(
                name: "LecturesUnassignedAfterTimeTableL1s");

            migrationBuilder.DropTable(
                name: "LecturesUnassignedAfterTimeTableL2s");

            migrationBuilder.DropTable(
                name: "LiveClass");

            migrationBuilder.DropTable(
                name: "LiveClassparticipants");

            migrationBuilder.DropTable(
                name: "MedicalHistories");

            migrationBuilder.DropTable(
                name: "medicalinformation");

            migrationBuilder.DropTable(
                name: "medications");

            migrationBuilder.DropTable(
                name: "MeetingParticipants");

            migrationBuilder.DropTable(
                name: "NoticeClasses");

            migrationBuilder.DropTable(
                name: "NoticeRecipients");

            migrationBuilder.DropTable(
                name: "notificationChannels");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "OtherReference");

            migrationBuilder.DropTable(
                name: "ParentChatsHistory");

            migrationBuilder.DropTable(
                name: "ParentCommunication");

            migrationBuilder.DropTable(
                name: "ParentDevices");

            migrationBuilder.DropTable(
                name: "ParentStudents");

            migrationBuilder.DropTable(
                name: "PaymentHistories");

            migrationBuilder.DropTable(
                name: "PaymentType");

            migrationBuilder.DropTable(
                name: "promotion");

            migrationBuilder.DropTable(
                name: "ReportingManagers");

            migrationBuilder.DropTable(
                name: "RollNoSort");

            migrationBuilder.DropTable(
                name: "RouteBoardingPoints");

            migrationBuilder.DropTable(
                name: "SchoolMasterDataLecturesAssigneds");

            migrationBuilder.DropTable(
                name: "SchoolMasterDataLecturesRemainings");

            migrationBuilder.DropTable(
                name: "SchoolTimeTableL1s");

            migrationBuilder.DropTable(
                name: "SchoolTimeTableL2s");

            migrationBuilder.DropTable(
                name: "SocialContact");

            migrationBuilder.DropTable(
                name: "SpcClassTemplates");

            migrationBuilder.DropTable(
                name: "SpcStudentProgressResultCognitiveEntries");

            migrationBuilder.DropTable(
                name: "SpcStudentProgressResultCompetencyEntries");

            migrationBuilder.DropTable(
                name: "SpcStudentProgressResultPublications");

            migrationBuilder.DropTable(
                name: "SpcTemplateImages");

            migrationBuilder.DropTable(
                name: "StaffCertificates");

            migrationBuilder.DropTable(
                name: "StaffSwipeAttendance",
                schema: "HRMS");

            migrationBuilder.DropTable(
                name: "StaffWorkexperiences");

            migrationBuilder.DropTable(
                name: "Staffworkhistory");

            migrationBuilder.DropTable(
                name: "StoreProducts");

            migrationBuilder.DropTable(
                name: "studentachievement");

            migrationBuilder.DropTable(
                name: "StudentFeeAdjustmentTransactionSet");

            migrationBuilder.DropTable(
                name: "StudentFeeAssignmentRuleAdjustSet");

            migrationBuilder.DropTable(
                name: "StudentFeeAssignmentRuleClassSet");

            migrationBuilder.DropTable(
                name: "StudentFeeAssignmentRuleFineSet");

            migrationBuilder.DropTable(
                name: "StudentFeeAssignmentRulePeriodSet");

            migrationBuilder.DropTable(
                name: "StudentFeeAssignmentRuleStageSet");

            migrationBuilder.DropTable(
                name: "StudentFeeAssignmentRuleStudent");

            migrationBuilder.DropTable(
                name: "StudentFeeFineTransactionSet");

            migrationBuilder.DropTable(
                name: "StudentFeeTransactions");

            migrationBuilder.DropTable(
                name: "StudentHomeworkSubmissions");

            migrationBuilder.DropTable(
                name: "studentlanguage");

            migrationBuilder.DropTable(
                name: "StudentParentLoginSettings");

            migrationBuilder.DropTable(
                name: "studentresultpublish");

            migrationBuilder.DropTable(
                name: "studentresults");

            migrationBuilder.DropTable(
                name: "StudentResultSubmission");

            migrationBuilder.DropTable(
                name: "Studentsibiling");

            migrationBuilder.DropTable(
                name: "StudentSwipeAttendance");

            migrationBuilder.DropTable(
                name: "StudentTeacherRfidTable",
                schema: "Transportation");

            migrationBuilder.DropTable(
                name: "StudentTransportAllocations");

            migrationBuilder.DropTable(
                name: "Subjectstream");

            migrationBuilder.DropTable(
                name: "SuggestionReply");

            migrationBuilder.DropTable(
                name: "Teacheracademicstage");

            migrationBuilder.DropTable(
                name: "TeacherAllocations");

            migrationBuilder.DropTable(
                name: "TeacherAttendances");

            migrationBuilder.DropTable(
                name: "TeacherCertificates");

            migrationBuilder.DropTable(
                name: "TeacherClasses");

            migrationBuilder.DropTable(
                name: "TeacherCommunication");

            migrationBuilder.DropTable(
                name: "Teacherdepartment");

            migrationBuilder.DropTable(
                name: "TeacherDevice");

            migrationBuilder.DropTable(
                name: "TeacherHomeworkNotification");

            migrationBuilder.DropTable(
                name: "TeacherIntrests");

            migrationBuilder.DropTable(
                name: "TeacherMarks");

            migrationBuilder.DropTable(
                name: "TeacherNotifications");

            migrationBuilder.DropTable(
                name: "TeacherReply");

            migrationBuilder.DropTable(
                name: "TeachersSkills");

            migrationBuilder.DropTable(
                name: "TeacherSubjects");

            migrationBuilder.DropTable(
                name: "TeacherSuggestionReplies");

            migrationBuilder.DropTable(
                name: "TeacherWorkexperiences");

            migrationBuilder.DropTable(
                name: "Textbook");

            migrationBuilder.DropTable(
                name: "TimeSlotClasses");

            migrationBuilder.DropTable(
                name: "TimetableConfigs");

            migrationBuilder.DropTable(
                name: "TimetableGenes");

            migrationBuilder.DropTable(
                name: "TimeTableMasterSubjectCombinationClass");

            migrationBuilder.DropTable(
                name: "TimeTableMasterSubjectSplits");

            migrationBuilder.DropTable(
                name: "TransportAttendance");

            migrationBuilder.DropTable(
                name: "transportfeedbackrecipients");

            migrationBuilder.DropTable(
                name: "UserDevices");

            migrationBuilder.DropTable(
                name: "VehicleEmergencyContacts");

            migrationBuilder.DropTable(
                name: "VerificationStatuses");

            migrationBuilder.DropTable(
                name: "WeeklyPlanners");

            migrationBuilder.DropTable(
                name: "WeeklySchoolTimeTableL1s");

            migrationBuilder.DropTable(
                name: "WeeklySchoolTimeTableL2s");

            migrationBuilder.DropTable(
                name: "WeeklyTeacherFreePeriods");

            migrationBuilder.DropTable(
                name: "WeeklyTeacherUsages");

            migrationBuilder.DropTable(
                name: "WorkLocation");

            migrationBuilder.DropTable(
                name: "ExtraCurriculars");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "AcademicBackgrounds");

            migrationBuilder.DropTable(
                name: "Sports");

            migrationBuilder.DropTable(
                name: "Adminsuggestions");

            migrationBuilder.DropTable(
                name: "Applicants");

            migrationBuilder.DropTable(
                name: "logattendanceteachers");

            migrationBuilder.DropTable(
                name: "Attendancelogs");

            migrationBuilder.DropTable(
                name: "attendancestafflog");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Accessories");

            migrationBuilder.DropTable(
                name: "DeviceRFID");

            migrationBuilder.DropTable(
                name: "StudentRFIDs");

            migrationBuilder.DropTable(
                name: "ExpenseSet");

            migrationBuilder.DropTable(
                name: "Survey");

            migrationBuilder.DropTable(
                name: "LiveClassTeacher");

            migrationBuilder.DropTable(
                name: "LiveMeetings");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Notice");

            migrationBuilder.DropTable(
                name: "Notificationcontrols");

            migrationBuilder.DropTable(
                name: "StudentFees");

            migrationBuilder.DropTable(
                name: "SpcCognitivePerformanceLevels");

            migrationBuilder.DropTable(
                name: "SpcCognitiveSectionItems");

            migrationBuilder.DropTable(
                name: "SpcCompetencyGrades");

            migrationBuilder.DropTable(
                name: "SpcCompetencyTerms");

            migrationBuilder.DropTable(
                name: "SpcStudentProgressResultCompetencyItems");

            migrationBuilder.DropTable(
                name: "SpcStudentProgressResultCognitives");

            migrationBuilder.DropTable(
                name: "SpcStudentProgressResultRemarks");

            migrationBuilder.DropTable(
                name: "Staffs");

            migrationBuilder.DropTable(
                name: "StoreCategories");

            migrationBuilder.DropTable(
                name: "FeeAdjustmentRuleSet");

            migrationBuilder.DropTable(
                name: "StudentFeeAssignmentRuleSet");

            migrationBuilder.DropTable(
                name: "StudentFeeFineSet");

            migrationBuilder.DropTable(
                name: "StudentFeeTransactionHeaderSet");

            migrationBuilder.DropTable(
                name: "AssignFees");

            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "TeacherHomeWork");

            migrationBuilder.DropTable(
                name: "results");

            migrationBuilder.DropTable(
                name: "Homework");

            migrationBuilder.DropTable(
                name: "ParentSuggestion");

            migrationBuilder.DropTable(
                name: "TeacherSuggestion");

            migrationBuilder.DropTable(
                name: "TimeSlot");

            migrationBuilder.DropTable(
                name: "TimeTables");

            migrationBuilder.DropTable(
                name: "TimetableMasterSubjectCombinations");

            migrationBuilder.DropTable(
                name: "streamschool");

            migrationBuilder.DropTable(
                name: "transportAdminfeedbacks");

            migrationBuilder.DropTable(
                name: "DeviceManagement");

            migrationBuilder.DropTable(
                name: "ExpenseCategorySet");

            migrationBuilder.DropTable(
                name: "SpcCognitiveSections");

            migrationBuilder.DropTable(
                name: "SpcCompetencySectionItems");

            migrationBuilder.DropTable(
                name: "SpcStudentProgressResultCompetencies");

            migrationBuilder.DropTable(
                name: "FeeAdjustmentTypeSet");

            migrationBuilder.DropTable(
                name: "AcademicTermSet");

            migrationBuilder.DropTable(
                name: "FeeCategorySet");

            migrationBuilder.DropTable(
                name: "FeePaymentSet");

            migrationBuilder.DropTable(
                name: "FeeType");

            migrationBuilder.DropTable(
                name: "examtimetables");

            migrationBuilder.DropTable(
                name: "Subject");

            migrationBuilder.DropTable(
                name: "SpcCompetencySubSections");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "AcademicsStage");

            migrationBuilder.DropTable(
                name: "SpcCompetencySections");

            migrationBuilder.DropTable(
                name: "Castes");

            migrationBuilder.DropTable(
                name: "Districts");

            migrationBuilder.DropTable(
                name: "Divisions");

            migrationBuilder.DropTable(
                name: "MotherTongues");

            migrationBuilder.DropTable(
                name: "Nationalities");

            migrationBuilder.DropTable(
                name: "Residentstatuses");

            migrationBuilder.DropTable(
                name: "SpcTemplates");

            migrationBuilder.DropTable(
                name: "Religions");

            migrationBuilder.DropTable(
                name: "nameofstates");

            migrationBuilder.DropTable(
                name: "Classes");

            migrationBuilder.DropTable(
                name: "Schools");

            migrationBuilder.DropTable(
                name: "AcademicYear");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Designations");

            migrationBuilder.DropTable(
                name: "ParentPickup");

            migrationBuilder.DropTable(
                name: "BoardingPoints");

            migrationBuilder.DropTable(
                name: "BusRoutes");

            migrationBuilder.DropTable(
                name: "PickupPoint");

            migrationBuilder.DropTable(
                name: "vehicles");
        }
    }
}
