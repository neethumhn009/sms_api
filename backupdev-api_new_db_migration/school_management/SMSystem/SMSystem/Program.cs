using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using OfficeOpenXml;
using SMSystem.Controllers.Helper;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.Models;
using SMSystem.Entity.Security;
using SMSystem.Extensions;
using SMSystem.Repository;
using SMSystem.Services.Interfaces;
using SMSystem.Services.Interfaces.Account;
using SMSystem.Services.Interfaces.IGenericClient;
using SMSystem.Services.Interfaces.UserManagement;
using SMSystem.Services.Mappers;
using SMSystem.Services.Repositories;
using SMSystem.Services.Repository;
using SMSystem.Services.Repository.GenericClient;
using SMSystem.Services.Repository.UserManagement;
using SMSystem.Services.Repository.Utility;
using SMSystem.Services.Service.BirthdayServices;
using SMSystem.Services.Service.EmailService;
using SMSystem.Services.Service.FileServices;
using SMSystem.Services.Service.OtpServices;
using SMSystem.Services.Service.pushnotificationservices;

using SMSystem.Services.Service.TokenService;
using SMSystem.Services.Service.Utility;
using SMSystem.Services.Service.WelcomemailService;
using Serilog;
using SMSystem.Entity.Seeds;
using SMSystem.Services.Service;
using SMSystem.Services.Service.FeeServices;
using SMSystem.Services.Repository.Finance;
// using System.Threading.RateLimiting;
// using Microsoft.AspNetCore.Authentication.JwtBearer;
// using Microsoft.IdentityModel.Tokens;
using System.Text;
// using Microsoft.AspNetCore.RateLimiting;


var builder = WebApplication.CreateBuilder(args);

var logger = new LoggerConfiguration().ReadFrom.
    Configuration(builder.Configuration).Enrich.FromLogContext().CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog(logger);

builder.Services.AddHttpClient<OtpService>();
//builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(
    option =>
    {
        option.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "School Management System API",
            Version = "v1",
            Description = @"

<p><strong>To ensure a smooth experience when using the APIs, please complete the following setup steps prior to interacting with the endpoints:</strong></p>
<ol>
    <li><strong>Register a School</strong>
        <p>Begin by registering your school in the system.</p>
    </li>
    <li><strong>Update School Details</strong>
        <p>After registration, update the school information, including the following:</p>
        <ul>
            <li>School Location</li>
            <li>Admission Prefix</li>
            <li>Admission Starting Number</li>
            <li>Prefixes for Students, Teachers, and Staff</li>
            <li>Starting Numbers for each Prefix</li>
            <li>Number of Digits for Admission Numbers (this is a required configuration)</li>
            <li>Set Up Academic Structures</li>
        </ul>
    </li>
    <li><strong>Create Academic Entities</strong>
        <p>Set up the necessary academic entities such as:</p>
        <ul>
            <li>Academic Year.</li>
            <li>The Academic Year must be activate before it can be used, and only one Academic Year can be active at once</li>
            <li>Classes.</li>
            <li>Divisions.</li>
        </ul>
    </li>
</ol>
<p>Once these steps are completed, you'll be ready to interact with the APIs effectively. This documentation serves as your guide to understanding and utilizing the features of the School Management System API.</p>"
        });

        option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Description = "Please enter a valid token",
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = "Bearer"
        });
        option.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                []
            }
        });

        option.EnableAnnotations();

        // Include XML comments for Swagger documentation
        // var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
        // var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        // if (File.Exists(xmlPath))
        // {
        //     option.IncludeXmlComments(xmlPath);
        // }
    }
);

// Email Service
builder.Services.AddTransient<IEmailService, EmailService>();
builder.Services.AddTransient<EmailService>();

// the newtonsoft json is preventing object reference loop(object cycle)
builder.Services.AddControllers()
    .AddNewtonsoftJson(options =>
    {
        options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        // options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
        // options.SerializerSettings.DefaultValueHandling = Newtonsoft.Json.DefaultValueHandling.Ignore;
    });


//DbContext Configs
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"),
        option => { option.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery); });
});

builder.Services.AddDbContextFactory<ApplicationDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")),
    ServiceLifetime.Scoped); // Explicitly set the lifetime to Scoped


builder.Services.AddIdentity<Applicationuser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireNonAlphanumeric = true;
}).AddEntityFrameworkStores<ApplicationDbContext>();
//.AddDefaultTokenProviders();

//.AddSignInManager()
//.AddRoles<IdentityRole>();

builder.Services.AddHttpClient("DjangoAPI", client =>
{
    client.BaseAddress = new Uri("https://auth.edship.in/"); // Django live base URL
    // client.BaseAddress = new Uri("http://127.0.0.1:8000/"); // Django base URL
    client.DefaultRequestHeaders.Accept.Add(
        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
});


//CORS config
builder.Services.AddCors();

// API controller config
builder.Services.AddScoped<ClassInterface, ClassRepository>();
builder.Services.AddScoped<DivisionInterface, DivisionRepository>();
builder.Services.AddScoped<StudentInterface, StudentRepository>();
builder.Services.AddScoped<IExtraCurricular, ExtraCurricularRespository>();
builder.Services.AddScoped<ISkill, SkillRepository>();
builder.Services.AddScoped<ISports, SportsRepository>();
builder.Services.AddScoped<SubjectInterface, SubjectRepository>();
builder.Services.AddScoped<AssignfleetRepository>();
builder.Services.AddScoped<AssignFleetInterface, AssignfleetRepository>();
//builder.Services.AddScoped<TeacherInterface, TeacherRepository>();
builder.Services.AddScoped<IFileService, FileService>(); // File Service
builder.Services.AddScoped<AssignteacherInterface, AssignteacherRepository>();
builder.Services.AddScoped<StaffInterface, StaffRepository>();
builder.Services.AddScoped<DesignationInterface, DesignationRepository>();
builder.Services.AddScoped<ISurveyInterface, SurveyRepository>();
builder.Services.AddScoped<IAcademicBackground, AcademicBackgroundRepository>();
builder.Services.AddScoped<IEmergencyContact, EmergencyContactRepository>();
builder.Services.AddScoped<TextbookInterface, TextbookRepository>();
builder.Services.AddScoped<IRouteSummaryInterface, RouteSummaryRepository>();
builder.Services.AddScoped<IAttendanceTracker, AttendanceTrackerRepository>();
builder.Services.AddScoped<OtherReferenceInterface, OtherReferenceRepository>();
builder.Services.AddScoped<ITeacherHomeWorkInterface, TeacherHomeWorkRepository>();
builder.Services.AddScoped<ExamTimeTableInterface, ExamTimetableRepository>();
builder.Services.AddScoped<ClasstimetableInterface, ClasstimetableRepository>();
builder.Services.AddScoped<IRouteBoardingPointService, RouteBoardingPointRepository>();
builder.Services.AddScoped<LeaveInterface, LeaveRepository>();
builder.Services.AddScoped<GradebookInterface, GradebookRepository>();
builder.Services.AddScoped<leavecategoryInterface, leavecategoryRepository>();
builder.Services.AddScoped<ILeaveRequestInterface, LeaveRequestRepository>();
builder.Services.AddScoped<NoticeInterface, NoticeRepository>();
builder.Services.AddScoped<AchievementInterface, AchievementRepository>();
builder.Services.AddScoped<AttendanceInterface, AttendanceRepository>();
builder.Services.AddScoped<GradeMarkInterface, GradeMarkRepository>();
builder.Services.AddScoped<PaymentTypeInterface, PaymentTypeRepository>();
builder.Services.AddScoped<FeeTypeInterface, FeeTypeRepository>();
builder.Services.AddScoped<IncomeInterface, IncomeRepository>();
builder.Services.AddScoped<ExpensesInterface, ExpensesRepository>();
builder.Services.AddScoped<LiveClassInterface, LiveClassRepository>();
builder.Services.AddScoped<LeaveTeacherInterface, LeaveTeacherRepository>();
builder.Services.AddScoped<DriverManagementInterface, DriverManagementRepository>();
builder.Services.AddScoped<BirthdayInterface, BirthdayRepository>();
builder.Services.AddScoped<IBook, BookRepository>();
builder.Services.AddScoped<ITeacherAttendanceInterface, TeacherAttendanceRepository>();
builder.Services.AddScoped<LiveClassTeacherInterface, LiveClassTeacherRepository>();
builder.Services.AddScoped<ParentCommunicationInterface, ParentCommunicationRepository>();
builder.Services.AddScoped<TeacherCommunicationInterface, TeacherCommunicationRepository>();
builder.Services.AddScoped<ILiveMeetingInterface, LiveMeetingRepository>();
builder.Services.AddScoped<IParentStudent, ParentStudentRepository>();
builder.Services.AddScoped<ITeacherMarkInterface, TeacherMarkRepository>();
builder.Services.AddScoped<ParentSuggestionInterface, ParentSuggestionRepository>();
builder.Services.AddScoped<IHomework, HomeworkRepository>();
builder.Services.AddScoped<ITeacherSubjectMapper, TeacherSubjMapper>();
builder.Services.AddScoped<ISchool, SchoolRepository>();
builder.Services.AddScoped<IParentChatInterface, ParentChatRepository>();
builder.Services.AddScoped<ResultInterface, ResultRepository>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IGenerateCode, GenerateCode>();
builder.Services.AddScoped<IGenerateStudentAdmissionNumber, GenerateStudentAdmissionNumber>();
builder.Services.AddScoped<EventInterface, EventRepository>();
builder.Services.AddScoped<SuggestionReplyInterface, SuggestionReplyRepository>();
builder.Services.AddScoped<StudentCurrentMedicationInterface, StudentcurrentmedicationRepository>();
builder.Services.AddScoped<LiveClassParentInterface, LiveClassParentRepository>();
builder.Services.AddScoped<IMedicalHistory, MedicalHistoryRepository>();
builder.Services.AddScoped<IFeeManagement, FeeManagementRepository>();
builder.Services.AddScoped<VehiclesInterface, VehicleRepository>();
builder.Services.AddScoped<BoardingPointInterface, BoardingPointRepository>();
builder.Services.AddScoped<IBusRouteInterface, BusRouteRepository>();
builder.Services.AddScoped<IStudentTransportAllocation, StudentTransportationAllocationRepository>();
builder.Services.AddScoped<ITransportAdmin, TransportAdminRepository>();
builder.Services.AddScoped<TransportAttendanceInterface, TransportAttendanceRepository>();
builder.Services.AddScoped<AcademicYearInterface, AcademicYearRepository>();
builder.Services.AddHostedService<BirthdayNotificationScheduler>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<ExamcategoryInterface, Examcategoryrepository>();
builder.Services.AddScoped<IAllocateTeacher, AllocateTeacherRepository>();
builder.Services.AddScoped<IGPS, GPSRepository>();
builder.Services.AddScoped<CaretakerInterface, Caretakerrepository>();
builder.Services.AddScoped<IBusMaintains, BusMaintainsRepository>();
builder.Services.AddScoped<IAdminTransportationView, AdminTransportationViewRepository>();
builder.Services.AddScoped<IBoardingHistory, BoardingHistoryRepository>();
builder.Services.AddScoped<StudentRFIDInterface, StudentRFIDRepository>();
builder.Services.AddScoped<DeviceManagementInterface, DeviceManagementRepository>();
builder.Services.AddScoped<ILiveTracking, LiveTrackingRepository>();
builder.Services.AddScoped<DeviceRFIDInterface, DeviceRFIDRepository>();
builder.Services.AddScoped<SocialContactInterface, SocialContactRepository>();
builder.Services.AddScoped<IFeeCatalog, FeeCatalogRepository>();
builder.Services.AddScoped<IFeeAdjustment, FeeAdjustmentRepository>();
builder.Services.AddScoped<promoteinterface, promoterepository>();
builder.Services.AddScoped<promoteinterface, promoterepository>();
builder.Services.AddScoped<IStudentTransportFee, StudentTransportFeeRepository>();
builder.Services.AddScoped<ITimetableRepostory, TimetableRepository>();
builder.Services.AddScoped<TimeSlotInterface, TimeSlotRepository>();
builder.Services.AddScoped<IWeeklyPlanner, WeeklyPlannerRepository>();
builder.Services.AddScoped<ExtraFeeInterface, ExtraFeeRepository>();
builder.Services.AddScoped<ITeacherSuggestion, TeacherSuggestionRepository>();
builder.Services.AddScoped<adminfeedbackInterface, adminfeedbackrepository>();
builder.Services.AddScoped<AssignFeeInterface, AssignFeeRepository>();
builder.Services.AddScoped<IChatMessage, ChatMessageRepository>();
builder.Services.AddScoped<OrderDetailsInterface, OrderDetailsRepository>();
// builder.Services.AddScoped<staffatttendanceInterface, staffattendancerepository>();
builder.Services.AddScoped<TeacherattendanceInterface, Attendanceteacherrepository>();
builder.Services.AddScoped<IDriverNotificationRepository, DriverNotificationRepository>();

builder.Services.AddScoped<IServiceProvider, ServiceProvider>(); // service provider
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IChatUserAvailabilityService, ChatUserAvailabilityService>();
builder.Services.AddScoped<IDriverChatMessageRepository, DriverChatMessageRepository>();
builder.Services.AddScoped<ISpcTemplateInterface, SpcTemplateRepository>();
builder.Services.AddScoped<ISpcResultRemarkInterface, SpcResultRemarkRepository>();
builder.Services.AddScoped<ISpcResultCompetencyInterface, SpcResultCompetencyRepository>();
builder.Services.AddScoped<ISpcResultCognitiveInterface, SpcResultCognitiveRepository>();
builder.Services.AddScoped<ISpcPerformanceLevelInterface, SpcPerformanceLevelRepository>();
builder.Services.AddScoped<ISpcCompetencyGradeInterface, SpcCompetencyGradeRepository>();
builder.Services.AddScoped<ISpcCompetencyTermInterface, SpcCompetencyTermRepository>();
builder.Services.AddScoped<ISpcCompetencySectionInterface, SpcCompetencySectionRepository>();
builder.Services.AddScoped<ISpcCognitiveSectionInterface, SpcCognitiveSectionRepository>();
builder.Services.AddScoped<ISpcCompetencySectionItemInterface, SpcCompetencySectionItemRepository>();
builder.Services.AddScoped<ISpcCognitiveSectionItemInterface, SpcCognitiveSectionItemRepository>();
builder.Services.AddScoped<IStudentProgressCardInterface, StudentProgressCardRepository>();
builder.Services.AddScoped<ISpcResultPublicationRepository, SpcResultPublicationRepository>();
builder.Services.AddScoped<TransportAttendanceTrackerInterface, TransportAttendanceTrackerRepository>();
builder.Services.AddScoped<IVehicleEmergencyContactInterface, VehicleEmergencyContactRepository>();
builder.Services.AddScoped<NotificationcontrolInterface, NotificationControlRepository>();
builder.Services.AddScoped<Idepartment, DepartmentRepository>();
builder.Services.AddScoped<AcademicstageInterface, AcademicstageRepository>();
builder.Services.AddScoped<SchoolstreamInterface, StreamRepository>();
builder.Services.AddScoped<IDeviceAuthorizationRepository, DeviceAuthorizationRepository>();

//Fee
builder.Services.AddHostedService<FeeFineAdjustmentExpiryScheduler>();
builder.Services.AddHostedService<FeeDueNotificationScheduler>();
builder.Services.AddScoped<IFeeDashboardRepository, FeeDashboardRepository>();
builder.Services.AddScoped<IExpenseCategoryRepository, ExpenseCategoryRepository>();
builder.Services.AddScoped<IFeeCategoryRepository, FeeCategoryRepository>();
builder.Services.AddScoped<IAcademicTermRepository, AcademicTermRepository>();
builder.Services.AddScoped<IFeePaymentRepository, FeePaymentRepository>();
builder.Services.AddScoped<IExpenseRepository, ExpenseRepository>();
builder.Services.AddScoped<IFeeAdjustmentTypeRepository, FeeAdjustmentTypeRepository>();
builder.Services.AddScoped<IFeeAdjustmentRuleRepository, FeeAdjustmentRuleRepository>();
builder.Services.AddScoped<IStudentFeeFineRepository, StudentFeeFineRepository>();
builder.Services.AddScoped<IFeeReportRepository, FeeReportRepository>();
builder.Services.AddScoped<IAccountantRepository, AccountantRepository>();
builder.Services.AddScoped<IEntityConfigurationRepository, EntityConfigurationRepository>();
builder.Services.AddScoped<IAdminBroadcastMessageRepository, AdminBroadcastMessageRepository>();
builder.Services.AddScoped<IStudentFeeAssignmentRuleRepository, StudentFeeAssignmentRuleRepository>();
builder.Services.AddScoped<ApplicantInterface, ApplicantRepository>();

// Generic django client
builder.Services.AddScoped<IPythonClientRepository, PythonClientRepository>();
//notifications
builder.Services.AddHttpClient<PushNotificationService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<Handlenotificationservices>();

//E Store
builder.Services.AddScoped<IStoreCategoryInterface, StoreCategoryRepository>();
builder.Services.AddScoped<IStoreProductInterface, StoreProductRepository>();
builder.Services.AddScoped<BusJourneyConfigInterface, BusJourneyConfigRepository>();
// Holiday
builder.Services.AddScoped<IHolidayRepository, HolidayRepository>();
// teacher broadcast
builder.Services.AddScoped<ITeacherBroadcastRepository, TeacherBroadcastRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IParentRepository, ParentRepository>();
builder.Services.AddScoped<ILoginRepository, LoginRespository>();
builder.Services.AddScoped<IReportingManagerRepository, ReportingManagerRepository>();
builder.Services.AddScoped<IDirectReportService, DirectReportService>();
builder.Services.AddScoped<IUserDeviceRepository, UserDeviceRepository>();
builder.Services.AddScoped<ITeacherRepository, TeacherRepository>();
builder.Services.AddScoped<IRfidRepository, RfidRepository>();
builder.Services.AddScoped<IRfidDeviceRepository, RfidDeviceRepository>();
builder.Services.AddScoped<IStudentAttendanceRepository, StudentAttendanceRepository>();
builder.Services.AddScoped<IStaffAttendanceRepository, StaffAttendanceRepository>();
builder.Services.AddScoped<Itransportfeedbackrepository, transportfeedbackrepository>();

builder.Services.AddScoped<ITimeTableSubjectCombinationRepository, TimeTableSubjectCombinationRepository>();
builder.Services.AddScoped<ITimeTableMasterSubjectSplitRepository, TimeTableMasterSubjectSplitRepository>();
builder.Services.AddScoped<ITeacherRequirementRepository, TeacherRequirementRepository>();

//builder.Services.AddScoped<IFeeRepository,FeeRepository>();
builder.Services.Configure<RazorpaySettings>(builder.Configuration.GetSection("Razorpay"));

builder.Services.Configure<OneSignalSettings>(builder.Configuration.GetSection("OneSignalSettings"));
builder.Services.Configure<TeacherOneSignalSettings>(builder.Configuration.GetSection("TeacherOneSignalSettings"));

builder.Services.AddScoped<SMSystem.Services.Repository.Finance.IFeeRepository, SMSystem.Services.Repository.Finance.FeeRepository>();

builder.Services.AddScoped<IInterviewRepository, InterviewRepository>();
builder.Services.AddScoped<IHouseRepository, HouseRepository>();
builder.Services.AddScoped<ISMSPaymentLogRepository, SMSPaymentLogRepository>();
// Add this line in Program.cs where other services are registered
builder.Services.AddScoped<ISMSBalanceRepository, SMSBalanceRepository>();


// Validation customization
// builder.Services.Configure<ApiBehaviorOptions>(options =>
//        options.SuppressModelStateInvalidFilter = true
// );

// Configure JWT Authentication
// builder.Services.AddAuthentication(options =>
// {
//     options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//     options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
// })
// .AddJwtBearer(options =>
// {
//     options.TokenValidationParameters = new TokenValidationParameters
//     {
//         ValidateIssuer = true,
//         ValidateAudience = true,
//         ValidateLifetime = true,
//         ValidateIssuerSigningKey = true,
//         ValidIssuer = builder.Configuration["Jwt:Issuer"],
//         ValidAudience = builder.Configuration["Jwt:Audience"],
//         IssuerSigningKey = new SymmetricSecurityKey(
//             Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SigningKey"])
//         ),
//         ClockSkew = TimeSpan.Zero
//     };
// });


// builder.Services.AddAuthorization(options =>
// {
//     // Super Admin - Full system access
//     options.AddPolicy("SuperAdmin", policy =>
//         policy.RequireRole("super_admin"));

//     // IT Head - Can do everything super_admin can
//     options.AddPolicy("ITHead", policy =>
//         policy.RequireRole("it_head", "super_admin"));

//     // Academic Management
//     options.AddPolicy("AcademicAdmin", policy =>
//         policy.RequireRole("teacher_academic_admin", "it_head", "super_admin"));

//     // HRMS Management
//     options.AddPolicy("HRMSAdmin", policy =>
//         policy.RequireRole("hrms_admin", "it_head", "super_admin"));

//     options.AddPolicy("HRMSUser", policy =>
//         policy.RequireRole("hrms_user", "hrms_admin", "it_head", "super_admin"));

//     // Finance & Accounts
//     options.AddPolicy("FinanceAdmin", policy =>
//         policy.RequireRole("finance_account_admin", "it_head", "super_admin"));

//     options.AddPolicy("FinanceUser", policy =>
//         policy.RequireRole("finance_account_user", "finance_account_admin", "it_head", "super_admin"));

//     // Transport Management
//     options.AddPolicy("TransportAdmin", policy =>
//         policy.RequireRole("transport_admin", "it_head", "super_admin"));

//     options.AddPolicy("TransportDriver", policy =>
//         policy.RequireRole("transport_driver", "transport_admin", "it_head", "super_admin"));

//     options.AddPolicy("TransportCaretaker", policy =>
//         policy.RequireRole("transport_caretaker", "transport_admin", "it_head", "super_admin"));

//     // Library Management
//     options.AddPolicy("LibraryAdmin", policy =>
//         policy.RequireRole("library_admin", "it_head", "super_admin"));

//     options.AddPolicy("LibraryUser", policy =>
//         policy.RequireRole("library_user", "library_admin", "it_head", "super_admin"));

//     // MIS (Management Information System)
//     options.AddPolicy("MISAdmin", policy =>
//         policy.RequireRole("mis_admin", "it_head", "super_admin"));

//     // Asset Management
//     options.AddPolicy("AssetAdmin", policy =>
//         policy.RequireRole("asset_admin", "it_head", "super_admin"));

//     options.AddPolicy("AssetUser", policy =>
//         policy.RequireRole("asset_user", "asset_admin", "it_head", "super_admin"));

//     // Security Management
//     options.AddPolicy("SecurityAdmin", policy =>
//         policy.RequireRole("security_admin", "it_head", "super_admin"));

//     options.AddPolicy("SecurityUser", policy =>
//         policy.RequireRole("security_user", "security_admin", "it_head", "super_admin"));

//     // Visitor Management
//     options.AddPolicy("VisitorAdmin", policy =>
//         policy.RequireRole("visitor_admin", "it_head", "super_admin"));

//     options.AddPolicy("VisitorUser", policy =>
//         policy.RequireRole("visitor_user", "visitor_admin", "it_head", "super_admin"));

//     // Parent/Guardian
//     options.AddPolicy("ParentOrGuardian", policy =>
//         policy.RequireRole("Parent", "guardian"));

//     // Combined policies for common scenarios
//     options.AddPolicy("SchoolAdmin", policy =>
//         policy.RequireRole(
//             "teacher_academic_admin",
//             "hrms_admin",
//             "transport_admin",
//             "finance_account_admin",
//             "library_admin",
//             "it_head",
//             "super_admin"
//         ));

//     options.AddPolicy("StaffMember", policy =>
//         policy.RequireRole(
//             "teacher_academic_admin",
//             "hrms_user",
//             "finance_account_user",
//             "library_user",
//             "transport_driver",
//             "transport_caretaker",
//             "asset_user",
//             "security_user",
//             "visitor_user",
//             "hrms_admin",
//             "it_head",
//             "super_admin"
//         ));
// });


// Excel Package config
ExcelPackage.LicenseContext = LicenseContext.Commercial;
ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

//Adding cache
builder.Services.AddMemoryCache();

builder.Services.AddTransient<TeacherHelper>();
builder.Services.AddTransient<StudentHelper>();
builder.Services.AddTransient<Welcomemail>();


// Register FeeRepository explicitly using fully-qualified names to avoid ambiguity
builder.Services.AddScoped<SMSystem.Services.Repository.Finance.IFeeRepository, SMSystem.Services.Repository.Finance.FeeRepository>();

// Optional: fail fast at startup to get immediate, clearer error instead of 500 on first request
// (place after all service registrations and before app.Run())

// Rate Limit config
// builder.Services.AddRateLimiter(rateLimiterOptions =>
// {
//     // 1. Default policy for all endpoints
//     rateLimiterOptions.AddFixedWindowLimiter(policyName: "fixed", options =>
//     {
//         options.PermitLimit = 100;
//         options.Window = TimeSpan.FromSeconds(20);
//         options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
//         options.QueueLimit = 10;
//     });

//     // 2. Strict policy for authentication endpoints
//     rateLimiterOptions.AddFixedWindowLimiter(policyName: "auth", options =>
//     {
//         options.PermitLimit = 5;
//         options.Window = TimeSpan.FromMinutes(1);
//         options.QueueLimit = 0;
//     });

//     // 3. Policy for file uploads
//     rateLimiterOptions.AddConcurrencyLimiter(policyName: "upload", options =>
//     {
//         options.PermitLimit = 5; // Max 5 concurrent uploads
//         options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
//         options.QueueLimit = 10;
//     });

//     // 4. Custom rejection response
//     rateLimiterOptions.OnRejected = async (context, token) =>
//     {
//         context.HttpContext.Response.StatusCode = 429;
//         await context.HttpContext.Response.WriteAsJsonAsync(new
//         {
//             success = false,
//             message = "Too many requests. Please try again later.",
//             statusCode = "429"
//         }, cancellationToken: token);
//     };
// });



var app = builder.Build();

// -- runtime validation check (remove or comment out in production) --
// using (var scope = app.Services.CreateScope())
// {
//     // This will throw immediately if the service or its dependencies can't be resolved
//     var feeRepo = scope.ServiceProvider.GetRequiredService<SMSystem.Services.Repository.Finance.IFeeRepository>();
// }

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var loggers = services.GetRequiredService<ILogger<Program>>();
    var dbContext = services.GetRequiredService<ApplicationDbContext>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    try
    {
        // Apply migrations (creates DB if it doesn't exist)

        // Seed roles
        await RoleSeeder.SeedRoles(roleManager);

        // Seed other data
        await NotificationSeeder.Seed(dbContext);
        await nationalityseeder.SeedAsync(dbContext);
        await MotherTongueSeeder.SeedAsync(dbContext);
        await ResidentStatusSeeder.SeedAsync(dbContext);
        await ReligionSeeder.SeedAsync(dbContext);
        await CasteSeeder.SeedAsync(dbContext);
        await StateSeeder.SeedAsync(dbContext);
        await DistrictSeeder.SeedAsync(dbContext);
        await ClassSeeder.SeedAsync(dbContext);
        await DivisionSeeder.SeedAsync(dbContext);

        loggers.LogInformation("✅ Database migration and seeding completed successfully.");
    }
    catch (Exception ex)
    {
        loggers.LogError(ex, "❌ An error occurred during migration or seeding.");
        throw; // Stop the app if seeding fails
    }
    // Await the seed method properly
    await NotificationSeeder.Seed(dbContext);
    await nationalityseeder.SeedAsync(dbContext);
    await MotherTongueSeeder.SeedAsync(dbContext);
    await ResidentStatusSeeder.SeedAsync(dbContext);
    await ReligionSeeder.SeedAsync(dbContext);
    await CasteSeeder.SeedAsync(dbContext);
    await StateSeeder.SeedAsync(dbContext);
}




// app.UseRateLimiter(); // Enable Rate Limiting Middleware

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSwagger();
app.UseSwaggerUI();


// mapping Uploads folder to folder
var uploadsPath = Path.Combine(builder.Environment.ContentRootPath, "Uploads");
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/Uploads"
});

app.UseCors(b =>
{
    b.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
});


app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();
app.UseErrorHandler();
app.MapControllers();

app.Run();
