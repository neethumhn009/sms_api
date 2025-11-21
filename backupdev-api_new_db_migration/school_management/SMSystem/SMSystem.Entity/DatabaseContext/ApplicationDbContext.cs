using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml.Export.HtmlExport;
using Razorpay.Api;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.LibraryManagement;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Entity.Security;

namespace SMSystem.Entity.DatabaseContext
{
    public class ApplicationDbContext : IdentityDbContext<Applicationuser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Class> Classes { get; set; }

        public DbSet<Division> Divisions { get; set; }
        public DbSet<Student> Students { get; set; }

        public DbSet<ExtraCurricular> ExtraCurriculars { get; set; }

        public DbSet<Skill> Skills { get; set; }

        public DbSet<Sport> Sports { get; set; }

        public DbSet<GlobalSettings> GlobalSettings { get; set; }

        public DbSet<AcademicBackground> AcademicBackgrounds { get; set; }
        public DbSet<EmergencyContact> EmergencyContacts { get; set; }
        public DbSet<Teacher> Teacher { get; set; }
        public DbSet<Subject> Subject { get; set; }
        public DbSet<AssignTeacher> Assignteachers { get; set; }
        public DbSet<TeacherAttendance> TeacherAttendances { get; set; }
        public DbSet<AssignFleet> AssignFleet { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Parent> Parents { get; set; }
        public DbSet<ParentStudent> ParentStudents { get; set; }
        public DbSet<Textbook> Textbook { get; set; }
        public DbSet<OtherReference> OtherReference { get; set; }
        public DbSet<ExamTimeTable> examtimetables { get; set; }
        public DbSet<StudentHomeworkSubmission> StudentHomeworkSubmissions { get; set; }
        public DbSet<TeacherHomeworkNotification> TeacherHomeworkNotification { get; set; }
        public DbSet<Survey> Survey { get; set; }
        public DbSet<Feedback> Feedback { get; set; }

        public DbSet<ClassTimetable> classtimetables { get; set; }

        //public DbSet<SubstituteTeacher> SubstituteTeacher { get; set ; }
        public DbSet<Leave> leaves { get; set; }
        public DbSet<TeacherHomeWork> TeacherHomeWork { get; set; }
        public DbSet<Gradebook> Gradebook { get; set; }
        public DbSet<RouteBoardingPoint> RouteBoardingPoints { get; set; }
        public DbSet<LeaveCategory> categories { get; set; }
        public DbSet<Notice> Notice { get; set; }
        public DbSet<PaymentType> PaymentType { get; set; }
        public DbSet<TeacherMarks> TeacherMarks { get; set; }
        public DbSet<FeeType> FeeType { get; set; }
        public DbSet<Income> Incomes { get; set; }
        public DbSet<ParentChat> ParentChatsHistory { get; set; }
        public DbSet<Expenses> Expenses { get; set; }
        public DbSet<LeaveTeacher> LeaveTeachers { get; set; }
        //public DbSet<DriverManagement> DriverManagements { get; set; }
        public DbSet<AttendanceTracker> AttendanceTrackers { get; set; }
        public DbSet<StudentAchievement> studentachievement { get; set; }
        public DbSet<GradeMark> GradeMark { get; set; }
        public DbSet<ParentSuggestion> ParentSuggestion { get; set; }
        public DbSet<TeacherSuggestion> TeacherSuggestion { get; set; }
        public DbSet<Attendance> attendances { get; set; }
        public DbSet<Examdivision> examdivision { get; set; }
        public DbSet<School> Schools { get; set; }
        public DbSet<Result> results { get; set; }
        public DbSet<Studentresults> studentresults { get; set; }
        public DbSet<LiveClass> LiveClass { get; set; }
        public DbSet<LiveClassTeacher> LiveClassTeacher { get; set; }
        public DbSet<TeacherSubject> TeacherSubjects { get; set; }
        public DbSet<TeacherIntrest> TeacherIntrests { get; set; }
        public DbSet<TeacherSkills> TeachersSkills { get; set; }
        public DbSet<Examsubjects> examsubjects { get; set; }
        public DbSet<examclass> Examclasses { get; set; }
        public DbSet<Homework> Homework { get; set; }
        public DbSet<HomeworkCorrection> HomeworkCorrections { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowerTransactions> BorrowerTransactions { get; set; }
        public DbSet<ParentCommunication> ParentCommunication { get; set; }
        public DbSet<TeacherCommunication> TeacherCommunication { get; set; }
        public DbSet<Attendancelog> Attendancelogs { get; set; }
        public DbSet<Event> Event { get; set; }
        public DbSet<SuggestionReply> SuggestionReply { get; set; }
        public DbSet<LiveMeeting> LiveMeetings { get; set; }
        public DbSet<MeetingParticipants> MeetingParticipants { get; set; }
        public DbSet<TeacherReply> TeacherReply { get; set; }
        public DbSet<StudentCurrentMedication> medications { get; set; }
        public DbSet<MedicalHistory> MedicalHistories { get; set; }
        public DbSet<VehicleManagement> vehicles { get; set; }

        public DbSet<StudentFee> StudentFees { get; set; }
        public DbSet<PaymentHistory> PaymentHistories { get; set; }
        public DbSet<BoardingPoint> BoardingPoints { get; set; }
        public DbSet<StudentTransportAllocation> StudentTransportAllocations { get; set; }
        public DbSet<BusRoutes> BusRoutes { get; set; }
        public DbSet<TransportAttendance> TransportAttendance { get; set; }
        public DbSet<ParentPickup> ParentPickup { get; set; }

        public DbSet<NoticeRecipient> NoticeRecipients { get; set; }
        public DbSet<NoticeClass> NoticeClasses { get; set; }

        public DbSet<AcademicYear> AcademicYear { get; set; }

        public DbSet<AreaOfIntereset> AreaOfInteresets { get; set; }

        public DbSet<AdmissionNumberCounter> AdmissionNumberCounters { get; set; }

        public DbSet<Hobbies> Hobbies { get; set; }
        public DbSet<ExamCategory> examCategories { get; set; }

        public DbSet<TeacherAllocation> TeacherAllocations { get; set; }

        public DbSet<ClassAndSubject> ClassAndSubjects { get; set; }
        public DbSet<Accessory> Accessories { get; set; }
        public DbSet<ClassAccessory> ClassAccessories { get; set; }
        public DbSet<TeacherClass> TeacherClasses { get; set; }
        public DbSet<TeacherCertificate> TeacherCertificates { get; set; }
        public DbSet<StaffCertificate> StaffCertificates { get; set; }
        public DbSet<TeacherWorkexperience> TeacherWorkexperiences { get; set; }
        public DbSet<StaffWorkexperience> StaffWorkexperiences { get; set; }
        public DbSet<GPSData> GPSDatas { get; set; }
        public DbSet<StudentRFID> StudentRFIDs { get; set; }
        public DbSet<TransportAdmin> TransportAdmins { get; set; }
        //public DbSet<Caretaker> Caretaker { get; set; }
        public DbSet<BusMaintains> BusMaintainces { get; set; }
        public DbSet<DeviceManagement> DeviceManagement { get; set; }
        public DbSet<DeviceRFID> DeviceRFID { get; set; }
        public DbSet<AttendanceDevice> AttendanceDevices { get; set; }
        public DbSet<SocialContact> SocialContact { get; set; }
        public DbSet<FeeCatalog> FeeCatalogs { get; set; }
        public DbSet<FeeAdjustment> FeeAdjustments { get; set; }
        public DbSet<Promotion> promotion { get; set; }
        public DbSet<TimeSlot> TimeSlot { get; set; }
        public DbSet<TimeSlotClass> TimeSlotClasses { get; set; }
        public DbSet<LiveClassparticipants> LiveClassparticipants { get; set; }
        public DbSet<WeeklyPlanner> WeeklyPlanners { get; set; }
        public DbSet<ExtraFee> ExtraFee { get; set; }
        public DbSet<AssignFee> AssignFees { get; set; }
        public DbSet<TeacherSuggestionReply> TeacherSuggestionReplies { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<Timetable> TimeTables { get; set; }
        public DbSet<TimetableGene> TimetableGenes { get; set; }
        public DbSet<EmailServiceLog> EmailServiceLogs { get; set; }
        public DbSet<Models.StudentFeeTransaction> StudentFeeTransactions { get; set; }
        public DbSet<ExamClassSchedule> ExamClassSchedules { get; set; }
        public DbSet<Staffworkhistory> Staffworkhistory { get; set; }

        public DbSet<StudentResultPublish> studentresultpublish { get; set; }
        public DbSet<StudentResultSubmission> StudentResultSubmission { get; set; }
        public DbSet<attendancestafflog> attendancestafflog { get; set; }
        public DbSet<attendancesstaff> attendancesstaffs { get; set; }
        public DbSet<logattendanceteacher> logattendanceteachers { get; set; }
        public DbSet<attendanceofteacher> attendanceofteacher { get; set; }
        public DbSet<DriverNotification> DriverNotification { get; set; }
        public DbSet<ChatUserAvailability> ChatUserAvailability { get; set; }
        public DbSet<DriverChatMessage> DriverChatMessage { get; set; }
        public DbSet<TeacherNotification> TeacherNotifications { get; set; }
        public DbSet<Adminsuggestion> Adminsuggestions { get; set; }
        public DbSet<AdminSuggestionReply> AdminSuggestionReplies { get; set; }


        public DbSet<SpcTemplate> SpcTemplates { get; set; }
        public DbSet<SpcTemplateImage> SpcTemplateImages { get; set; }
        public DbSet<SpcClassTemplate> SpcClassTemplates { get; set; }
        public DbSet<SpcStudentProgressResultRemark> SpcStudentProgressResultRemarks { get; set; }
        public DbSet<SpcCognitivePerformanceLevel> SpcCognitivePerformanceLevels { get; set; }
        public DbSet<SpcCognitiveSection> SpcCognitiveSections { get; set; }
        public DbSet<SpcCognitiveSectionItem> SpcCognitiveSectionItems { get; set; }
        public DbSet<SpcStudentProgressResultCognitive> SpcStudentProgressResultCognitives { get; set; }
        public DbSet<SpcCompetencyGrade> SpcCompetencyGrades { get; set; }
        public DbSet<SpcCompetencySection> SpcCompetencySections { get; set; }
        public DbSet<SpcCompetencySubSection> SpcCompetencySubSections { get; set; }
        public DbSet<SpcCompetencySectionItem> SpcCompetencySectionItems { get; set; }
        public DbSet<SpcCompetencyTerm> SpcCompetencyTerms { get; set; }
        public DbSet<SpcStudentProgressResultCompetency> SpcStudentProgressResultCompetencies { get; set; }
        public DbSet<SpcStudentProgressResultCompetencyItem> SpcStudentProgressResultCompetencyItems { get; set; } = null!;
        public DbSet<SpcStudentProgressResultCompetencyEntry> SpcStudentProgressResultCompetencyEntries { get; set; }
        public DbSet<SpcStudentProgressResultCognitiveEntry> SpcStudentProgressResultCognitiveEntries { get; set; }

        public DbSet<SpcStudentProgressResultPublication> SpcStudentProgressResultPublications { get; set; }
        public DbSet<DeviceAssignedRFID> DeviceAssignedRFID { get; set; }
        public DbSet<RollNoSort> RollNoSort { get; set; }
        public DbSet<BusJourneyConfig> BusJourneyConfigs { get; set; }
        public DbSet<Notificationcontrol> Notificationcontrols { get; set; }
        public DbSet<NotificationChannel> notificationChannels { get; set; }
        public DbSet<VehicleEmergencyContact> VehicleEmergencyContacts { get; set; }
        public DbSet<ParentDevice> ParentDevices { get; set; }
        public DbSet<UserDevice> UserDevices { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<AcademicsStage> AcademicsStage { get; set; }
        public DbSet<Academicclass> Academicclasses { get; set; }
        public DbSet<StreamSchool> streamschool { get; set; }

        //FeeService
        public DbSet<ExpenseCategory> ExpenseCategorySet { get; set; }
        public DbSet<ExpenseDetails> ExpenseDetailSet { get; set; }
        public DbSet<AcademicTerm> AcademicTermSet { get; set; }
        public DbSet<FeeCategory> FeeCategorySet { get; set; }
        public DbSet<StudentFeeAdjustmentType> FeeAdjustmentTypeSet { get; set; }
        public DbSet<StudentFeeAdjustmentRule> FeeAdjustmentRuleSet { get; set; }
        public DbSet<StudentFeeFine> StudentFeeFineSet { get; set; }
        public DbSet<StudentFeeTransactionHeader> StudentFeeTransactionHeaderSet { get; set; }
        public DbSet<StudentFeeFineTransaction> StudentFeeFineTransactionSet { get; set; }
        public DbSet<StudentFeeAdjustmentTransaction> StudentFeeAdjustmentTransactionSet { get; set; }
        public DbSet<Expense> ExpenseSet { get; set; }
        public DbSet<FeePayment> FeePaymentSet { get; set; }
        public DbSet<StudentFeeAssignmentRule> StudentFeeAssignmentRuleSet { get; set; }
        public DbSet<StudentFeeAssignmentRuleClass> StudentFeeAssignmentRuleClassSet { get; set; }
        public DbSet<StudentFeeAssignmentRuleStream> StudentFeeAssignmentRuleStreamSet { get; set; }
        public DbSet<StudentFeeAssignmentRuleStage> StudentFeeAssignmentRuleStageSet { get; set; }
        public DbSet<StudentFeeAssignmentRulePeriod> StudentFeeAssignmentRulePeriodSet { get; set; }
        public DbSet<StudentFeeAssignmentRuleAdjust> StudentFeeAssignmentRuleAdjustSet { get; set; }
        public DbSet<StudentFeeAssignmentRuleFine> StudentFeeAssignmentRuleFineSet { get; set; }
        public DbSet<StudentFeeAssignmentRuleStudent> StudentFeeAssignmentRuleStudentSet { get; set; }
        public DbSet<Subjectstream> Subjectstream { get; set; }
        public DbSet<Busdelay> Busdelay { get; set; }
        public DbSet<Holiday> Holidays { get; set; }
        public DbSet<Teacherdepartment> Teacherdepartment { get; set; }
        public DbSet<Teacheracademicstage> Teacheracademicstage { get; set; }
        public DbSet<BroadcastMessage> BroadcastMessages { get; set; }
        //public DbSet<Accountant> Accountants { get; set; }
        public DbSet<EntityConfiguration> EntityConfigurations { get; set; }
        public DbSet<TeacherDevice> TeacherDevice { get; set; }

        //E Store
        public DbSet<StoreCategory> StoreCategories { get; set; }
        public DbSet<StoreProduct> StoreProducts { get; set; }
        public DbSet<AdminBroadcastMessage> AdminBroadcastMessageSet { get; set; }
        public DbSet<TimetableConfig> TimetableConfigs { get; set; }

        public DbSet<SchoolTimeTableL1> SchoolTimeTableL1s { get; set; }
        public DbSet<SchoolTimeTableL2> SchoolTimeTableL2s { get; set; }
        public DbSet<SchoolMasterDataLecturesAssigned> SchoolMasterDataLecturesAssigneds { get; set; }
        public DbSet<SchoolMasterDataLecturesRemaining> SchoolMasterDataLecturesRemainings { get; set; }
        public DbSet<LecturesUnassignedAfterTimeTableL1> LecturesUnassignedAfterTimeTableL1s { get; set; }
        public DbSet<LecturesUnassignedAfterTimeTableL2> LecturesUnassignedAfterTimeTableL2s { get; set; }
        public DbSet<WeeklyTeacherUsage> WeeklyTeacherUsages { get; set; }
        public DbSet<WeeklySchoolTimeTableL1> WeeklySchoolTimeTableL1s { get; set; }
        public DbSet<WeeklyTeacherFreePeriod> WeeklyTeacherFreePeriods { get; set; }
        public DbSet<WeeklySchoolTimeTableL2> WeeklySchoolTimeTableL2s { get; set; }
        public DbSet<medicalinformation> medicalinformation { get; set; }
        public DbSet<Studentsibiling> Studentsibiling { get; set; }
        public DbSet<studentlanguage> studentlanguage { get; set; }
        public DbSet<Nationality> Nationalities { get; set; }
        public DbSet<MotherTongue> MotherTongues { get; set; }
        public DbSet<ResidentStatuses> Residentstatuses { get; set; }
        public DbSet<DesignationRole> DesignationRoles { get; set; }
        public DbSet<Religion> Religions { get; set; }
        public DbSet<Caste> Castes { get; set; }
        public DbSet<StudentParentLoginSetting> StudentParentLoginSettings { get; set; }
        public DbSet<nameofstates> nameofstates { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<VerificationStatus> VerificationStatuses { get; set; }
        public DbSet<ReportingManager> ReportingManagers { get; set; }
        public DbSet<DirectReports> DirectReports { get; set; } = default!;
        public DbSet<WorkLocation> WorkLocation { get; set; } = default!;
        public DbSet<StudentTeacherRfidTable> StudentTeacherRfidTable { get; set; } = default!;
        public DbSet<StudentSwipeAttendance> StudentSwipeAttendance { get; set; } = default!;
        public DbSet<StaffSwipeAttendance> StaffSwipeAttendance { get; set; } = default!;
        public DbSet<AttendanceRfidDevice> AttendanceRfidDevice { get; set; } = default!;
        public DbSet<Applicants> Applicants { get; set; }
        public DbSet<ApplicantSiblings> ApplicantSiblings { get; set; }
        public DbSet<TransportAdminfeedback> transportAdminfeedbacks { get; set; }
        public DbSet<Transportfeedbackrecipients> transportfeedbackrecipients { get; set; }

        public DbSet<TimetableMasterSubjectCombination> TimetableMasterSubjectCombinations { get; set; }
        public DbSet<TimeTableMasterSubjectSplit> TimeTableMasterSubjectSplits { get; set; }
        public DbSet<Adminnotification> Adminnotifications { get; set; }
        public DbSet<Superadminnotification> Superadminnotifications { get; set; }
        public DbSet<Hrmsadminnotification> Hrmsadminnotification { get; set; }
        public DbSet<Interview> Interviews { get; set; }
        // Add these DbSet properties to your ApplicationDbContext class

        public DbSet<SMSBalance> SMSBalances { get; set; }
        public DbSet<SMSUsageLog> SMSUsageLogs { get; set; }

        // Read-only tracking tables (managed by Python/Django service)
        public DbSet<SocketPushEvent> SocketPushEvents { get; set; }
        public DbSet<SocketAlarmEvent> SocketAlarmEvents { get; set; }
        public DbSet<TeacherRequirement> TeacherRequirements { get; set; }
        public DbSet<TimetableSlot> TimetableSlots { get; set; }

        public DbSet<TimetableMaster> TimetableMasters { get; set; }
        public DbSet<House> Houses { get; set; }
        public DbSet<StudentHouseAssignment> StudentHouseAssignments { get; set; }
        public DbSet<SMSPaymentLog> SMSPaymentLog { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

            // Creating Roles
            // List<IdentityRole> roles = new List<IdentityRole>
            // {
            //     new IdentityRole
            //     {
            //         Id = "da13e5d4-39aa-4e9d-8f0b-0d1f333109ad",
            //         Name = "Admin",
            //         NormalizedName = "ADMIN"
            //     },
            //     new IdentityRole
            //     {
            //         Id = "c4174dd5-19f6-4061-9b2c-f8dfe7299c39",
            //         Name = "Parent",
            //         NormalizedName = "PARENT"
            //     },
            //     new IdentityRole
            //     {
            //         Id = "63695101-0a20-4474-9bdf-bc2c0b79aff7",
            //         Name = "Teacher",
            //         NormalizedName = "TEACHER"
            //     },
            //     new IdentityRole
            //     {
            //         Id = "0158bba4-6803-4246-b31c-fcbbcaba1535",
            //         Name = "Staff",
            //         NormalizedName = "STAFF"
            //     },
            //     new IdentityRole
            //     {
            //         Id = "3eb9a2e4-4f48-4733-8069-b1b0da0a4aec",
            //         Name = "TransportAdmin",
            //         NormalizedName = "TRANSPORTADMIN"
            //     },
            //     new IdentityRole
            //     {
            //         Id = "a2b7ff97-b021-4f7d-8910-e03a2ed8a82c",
            //         Name = "Driver",
            //         NormalizedName = "DRIVER"
            //     },
            //     new IdentityRole
            //     {
            //         Id = "8f9a6b72-dbb2-42a0-8db1-1b034a36c671",
            //         Name = "Accountant",
            //         NormalizedName = "ACCOUNTANT"
            //     }
            // };

            // modelBuilder.Entity<IdentityRole>().HasData(roles);


            modelBuilder.Entity<Class>().HasOne(c => c.School)
                .WithMany(s => s.Classes)
                .HasForeignKey(c => c.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Applicationuser>().HasOne(a => a.School)
                .WithMany(s => s.ApplicationUsers)
                .HasForeignKey(a => a.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AcademicYear>().HasOne(s => s.School)
                .WithMany(s => s.AcademicYear)
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentResultPublish>()
                .HasOne(p => p.exams)
                .WithMany(e => e.Studentresultpublish)
                .HasForeignKey(p => p.ExamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentResultSubmission>()
                .HasOne(s => s.exams)
                .WithMany(e => e.StudentResultSubmission)
                .HasForeignKey(s => s.ExamId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SMSBalance>()
        .HasOne(b => b.School)
        .WithMany(s => s.SMSBalance)
        .HasForeignKey(b => b.SchoolId)
        .OnDelete(DeleteBehavior.NoAction);

            // Turn off cascade on the other path
            modelBuilder.Entity<SMSUsageLog>()
                .HasOne(l => l.SMSBalance)
                .WithMany(b => b.SMSUsageLog)
                .HasForeignKey(l => l.SMSBalanceId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<FeeType>().HasOne(s => s.AcademicYear)
                .WithMany(s => s.FeeType)
                .HasForeignKey(s => s.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Notification>().HasKey(n => n.Id);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PaymentType>().HasOne(s => s.AcademicYear)
                .WithMany(s => s.PaymentType)
                .HasForeignKey(s => s.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Income>().HasOne(s => s.AcademicYear)
                .WithMany(s => s.Income)
                .HasForeignKey(s => s.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Expenses>().HasOne(s => s.AcademicYear)
                .WithMany(s => s.Expenses)
                .HasForeignKey(s => s.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Skill>().HasOne(s => s.School)
                .WithMany(s => s.Skills)
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PaymentType>().HasOne(p => p.School)
                .WithMany(s => s.PaymentType)
                .HasForeignKey(p => p.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Expenses>().HasOne(p => p.School)
                .WithMany(s => s.Expenses)
                .HasForeignKey(p => p.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LeaveTeacher>().HasOne(p => p.School)
                .WithMany(s => s.LeaveTeacher)
                .HasForeignKey(p => p.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LeaveTeacher>().HasOne(p => p.Teacher)
                .WithMany(s => s.LeaveTeacher)
                .HasForeignKey(p => p.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<DriverManagement>().HasOne(p => p.School)
            //    .WithMany(s => s.DriverManagement)
            //    .HasForeignKey(p => p.SchoolId)
            //    .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Applicationuser>().HasOne(p => p.VehicleManagement)
    .WithMany(s => s.DriverManagement)
                .HasForeignKey(p => p.busId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BusRoutes>()
                .HasOne(b => b.Driver)
                .WithMany(d => d.BusRoutes)
                .HasForeignKey(b => b.DriverId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BusRoutes>()
                .HasOne(b => b.Caretaker)
                .WithMany()
                .HasForeignKey(b => b.CaretakerId)
                .OnDelete(DeleteBehavior.Restrict);

            // AssignFleet - Driver relationship
            modelBuilder.Entity<AssignFleet>()
      .HasOne(af => af.Driver)
      .WithMany(u => u.DriverAssignFleets) // distinct collection
      .HasForeignKey(af => af.DriverId)
      .OnDelete(DeleteBehavior.Restrict);

            // AssignFleet - Caretaker relationship
            modelBuilder.Entity<AssignFleet>()
                .HasOne(af => af.Caretaker)
                .WithMany(u => u.CaretakerAssignFleets) // distinct collection
                .HasForeignKey(af => af.CaretakerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Update Busdelay relationship:
            modelBuilder.Entity<Busdelay>()
                .HasOne(bd => bd.Driver)
                .WithMany(d => d.Busdelay)
                .HasForeignKey(bd => bd.driverId)
                .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<Sport>().HasOne(s => s.School)
                .WithMany(s => s.Sports)
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Student>().HasOne(s => s.School)
                .WithMany(s => s.Students)
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Subject>().HasOne(s => s.School)
                .WithMany(s => s.Subjects)
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Subject>()
      .HasOne(s => s.AcademicsStage)
          .WithMany()
          .HasForeignKey(s => s.academicstageId)
      .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Subject>()
                   .HasOne(s => s.Department)
                      .WithMany()
                 .HasForeignKey(s => s.depId)
                  .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Textbook>().HasOne(t => t.School)
                .WithMany(s => s.TextBooks)
                .HasForeignKey(t => t.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            // Creating the one to many relationship with Class and Divisions
            modelBuilder.Entity<Division>()
                .HasOne(d => d.Class)
                .WithMany(c => c.Divisions)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Income>()
                .HasOne(d => d.Division)
                .WithMany(c => c.Income)
                .HasForeignKey(d => d.DivisionId)
                .OnDelete(DeleteBehavior.Restrict);


            // Creating the one to many relationship with Class and Income
            modelBuilder.Entity<Income>()
                .HasOne(d => d.Class)
                .WithMany(c => c.Income)
                .HasForeignKey(d => d.ClassId)
                .OnDelete(DeleteBehavior.Restrict);
            // Creating the one to many relationship with Student and Income
            modelBuilder.Entity<Income>()
                .HasOne(d => d.Student)
                .WithMany(c => c.Income)
                .HasForeignKey(d => d.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            // Creating the one to many relationship with Class and Student
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Class)
                .WithMany(k => k.Students)
                .HasForeignKey(s => s.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            // Creating the one to many relationship with Division and Student
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Division)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DivisionId)
                .OnDelete(DeleteBehavior.Restrict); // Disable cascading delete here

            // relation between student and AcademicBackground in foreignkey relation
            modelBuilder.Entity<AcademicBackground>()
                .HasOne(ab => ab.Student)
                .WithMany(s => s.AcademicBackgrounds)
                .HasForeignKey(ab => ab.StudentId);

            // relation between extracurricular and AcademicBackground in many to many relation
            modelBuilder.Entity<AcademicBackground>()
                .HasMany(ab => ab.ExtraCurriculars)
                .WithMany(ec => ec.AcademicBackgrounds)
                .UsingEntity(j => j.ToTable("AcademicBackgroundExtraCurricular"));

            // relation between Skills and AcademicBackground in many to many relation
            modelBuilder.Entity<AcademicBackground>()
                .HasMany(ab => ab.Skills)
                .WithMany(sk => sk.AcademicBackgrounds)
                .UsingEntity(j => j.ToTable("AcademicBackgroundSkill"));

            // relation between Sports and AcademicBackground in many to many relation
            modelBuilder.Entity<AcademicBackground>()
                .HasMany(ab => ab.Sports)
                .WithMany(sp => sp.AcademicBackgrounds)
                .UsingEntity(j => j.ToTable("AcademicBackgroundSport"));
            // Creating the one to many relationship with EmergencyContact and Students
            modelBuilder.Entity<EmergencyContact>()
                .HasOne(s => s.Students)
                .WithMany(k => k.EmergencyContacts)
                .HasForeignKey(s => s.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<Teacher>()
            //    .HasOne(s => s.Subject)
            //    .WithMany(d => d.Teacher)
            //    .HasForeignKey(s => s.SubjectId)
            //    .OnDelete(DeleteBehavior.Restrict); // Disable cascading delete here
            //Creating the one to many relationship with assignteachers and class

            modelBuilder.Entity<AssignTeacher>()
                .HasOne(ac => ac.Class)
                .WithMany(at => at.Assignteachers)
                .HasForeignKey(ac => ac.class_id)
                .OnDelete(DeleteBehavior.Restrict);

            //Creating the one to many relationship with assignteachers and division
            modelBuilder.Entity<AssignTeacher>()
                .HasOne(ad => ad.division)
                .WithMany(at => at.Assignteachers)
                .HasForeignKey(ad => ad.div_id)
                .OnDelete(DeleteBehavior.Restrict);

            //Creating the one to many relationship with assignteachers and teachers
            modelBuilder.Entity<AssignTeacher>()
                .HasOne(t => t.teacher)
                .WithMany(at => at.AssignTeachers)
                .HasForeignKey(t => t.teacher_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AssignTeacher>()
                .HasOne(t => t.School)
                .WithMany(at => at.AssignTeachers)
                .HasForeignKey(t => t.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Staff>()
                .HasOne(d => d.StaffDesignation)
                .WithMany(at => at.Staffs)
                .HasForeignKey(d => d.StaffDesignationId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ParentStudent>()
                .HasKey(ps => new { ps.ParentId, ps.StudentId });

            modelBuilder.Entity<ParentStudent>()
                .HasOne(ps => ps.Parent)
                .WithMany(p => p.ParentStudents)
                .HasForeignKey(ps => ps.ParentId);

            modelBuilder.Entity<ParentStudent>()
                .HasOne(ps => ps.Student)
                .WithMany(s => s.ParentStudents)
                .HasForeignKey(ps => ps.StudentId);

            modelBuilder.Entity<Textbook>()
                .HasOne(s => s.Class)
                .WithMany(k => k.Textbook)
                .HasForeignKey(s => s.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Textbook>()
                .HasOne(s => s.Division)
                .WithMany(d => d.Textbook)
                .HasForeignKey(s => s.DivisionId)
                .OnDelete(DeleteBehavior.Restrict); // Disable cascading delete here

            //modelBuilder.Entity<ExamTimeTable>()
            //      .HasOne(ec => ec.Class)
            //      .WithMany(e => e.examtimetables)
            //      .HasForeignKey(ec => ec.classId)
            //    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExamTimeTable>()
                .HasOne(ec => ec.applicationuser)
                .WithMany(e => e.ExamTimeTable)
                .HasForeignKey(ec => ec.createdbyid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ExamTimeTable>()
                .HasOne(ec => ec.school)
                .WithMany(e => e.ExamTimeTable)
                .HasForeignKey(ec => ec.schoolId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExamTimeTable>()
              .HasOne(ec => ec.Class)
              .WithMany(e => e.ExamTimeTable)
              .HasForeignKey(ec => ec.classid)
              .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ExamTimeTable>()
    .HasOne(ec => ec.academicYear)
    .WithMany(e => e.ExamTimeTable)
    .HasForeignKey(ec => ec.academicyearid)
    .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<OtherReference>()
                .HasOne(s => s.Class)
                .WithMany(k => k.OtherReference)
                .HasForeignKey(s => s.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OtherReference>()
                .HasOne(s => s.Division)
                .WithMany(d => d.OtherReference)
                .HasForeignKey(s => s.DivisionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OtherReference>()
                .HasOne(s => s.Subject)
                .WithMany(d => d.OtherReference)
                .HasForeignKey(s => s.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OtherReference>()
                .HasOne(s => s.School)
                .WithMany(d => d.OtherReference)
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClassTimetable>()
                .HasOne(ec => ec.subject)
                .WithMany(e => e.classtimetables)
                .HasForeignKey(ec => ec.subId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClassTimetable>()
                .HasOne(ec => ec.division)
                .WithMany(e => e.classtimetables)
                .HasForeignKey(ec => ec.divisionId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ClassTimetable>()
                .HasOne(ec => ec.Class)
                .WithMany(e => e.classtimetables)
                .HasForeignKey(ec => ec.classId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClassTimetable>()
                .HasOne(ec => ec.teacher)
                .WithMany(e => e.classtimetables)
                .HasForeignKey(ec => ec.teacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClassTimetable>()
                .HasOne(ec => ec.school)
                .WithMany(e => e.ClassTimetable)
                .HasForeignKey(ec => ec.schoolId);
            //.OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ClassTimetable>()
                .HasOne(ec => ec.AcademicYear)
                .WithMany(e => e.ClassTimetable)
                .HasForeignKey(ec => ec.academicyearId);
            //.OnDelete(DeleteBehavior.SetNull);


            modelBuilder.Entity<Leave>()
                .HasOne(ec => ec.student)
                .WithMany(e => e.leaves)
                .HasForeignKey(ec => ec.studentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Leave>()
                .HasOne(ec => ec.school)
                .WithMany(e => e.leaves)
                .HasForeignKey(ec => ec.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Leave>()
                .HasOne(ec => ec.academicyear)
                .WithMany(e => e.leaves)
                .HasForeignKey(ec => ec.academicyearId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Gradebook>()
                .HasOne(ec => ec.ExamTimeTable)
                .WithMany(e => e.Gradebook)
                .HasForeignKey(ec => ec.ExamId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Gradebook>()
                .HasOne(ec => ec.School)
                .WithMany(e => e.Gradebook)
                .HasForeignKey(ec => ec.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);


            //modelBuilder.Entity<Leave>()
            //  .HasOne(ec => ec.category)
            //  .WithMany(e => e.leavecategory)
            //  .HasForeignKey(ec => ec.LeaveCategoryId)
            // .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<StudentAchievement>()
                .HasOne(sa => sa.students)
                .WithMany(s => s.achievements)
                .HasForeignKey(ec => ec.students_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentAchievement>()
                .HasOne(sa => sa.AcademicYear)
                .WithMany(s => s.StudentAchievement)
                .HasForeignKey(ec => ec.academicyearId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentAchievement>()
                .HasOne(sa => sa.School)
                .WithMany(s => s.studentachievements)
                .HasForeignKey(ec => ec.schoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Busdelay>()
                .HasOne(bd => bd.Driver)
                .WithMany(d => d.Busdelay)
                .HasForeignKey(bd => bd.driverId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Attendance>()
                .HasOne(sa => sa.students)
                .WithMany(s => s.Attendances)
                .HasForeignKey(sa => sa.studentid)
                .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<Attendance>()
            //    .HasOne(sa => sa.Classes)
            //    .WithMany(s => s.Attendances)
            //    .HasForeignKey(sa => sa.classid)
            //    .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<Attendance>()
            //    .HasOne(sa => sa.Divisions)
            //    .WithMany(s => s.Attendances)
            //    .HasForeignKey(sa => sa.divisionid)
            //    .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<Attendance>()
            //    .HasOne(sa => sa.academicyear)
            //    .WithMany(s => s.Attendance)
            //    .HasForeignKey(sa => sa.academicyearId)
            //    .OnDelete(DeleteBehavior.Restrict);

            //modelBuilder.Entity<Attendance>()
            //    .HasOne(sa => sa.school)
            //    .WithMany(s => s.Attendance)
            //    .HasForeignKey(sa => sa.schoolId)
            //    .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Examdivision>()
                .HasOne(ps => ps.examtimetable)
                .WithMany(p => p.examdivisions)
                .HasForeignKey(ps => ps.examid)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Examdivision>()
                .HasOne(ps => ps.divisions)
                .WithMany(s => s.examdivisions)
                .HasForeignKey(ps => ps.DivisionId)
                .OnDelete(DeleteBehavior.Cascade
                );

            modelBuilder.Entity<Designation>().HasOne(c => c.School)
                .WithMany(s => s.Designations)
                .HasForeignKey(c => c.schoolid)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Result>().HasOne(c => c.Class)
                .WithMany(s => s.Results)
                .HasForeignKey(c => c.classId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Result>().HasOne(c => c.School)
                .WithMany(s => s.Results)
                .HasForeignKey(c => c.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Result>().HasOne(c => c.AcademicYear)
                .WithMany(s => s.results)
                .HasForeignKey(c => c.academicYearId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<LiveClass>()
                .HasOne(s => s.Class)
                .WithMany(k => k.LiveClass)
                .HasForeignKey(s => s.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            // Creating the one to many relationship with Division and Student
            modelBuilder.Entity<LiveClass>()
                .HasOne(s => s.Division)
                .WithMany(d => d.LiveClass)
                .HasForeignKey(s => s.DivisionId)
                .OnDelete(DeleteBehavior.Restrict); // Disable cascading delete here

            modelBuilder.Entity<LiveClassTeacher>()
                .HasOne(s => s.Class)
                .WithMany(k => k.LiveClassTeacher)
                .HasForeignKey(s => s.ClassId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<LiveClassTeacher>()
                .HasOne(s => s.Division)
                .WithMany(d => d.LiveClassTeacher)
                .HasForeignKey(s => s.DivisionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LiveClassTeacher>()
                .HasOne(s => s.Teacher)
                .WithMany(d => d.LiveClassTeacher)
                .HasForeignKey(s => s.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<TeacherSubject>()
                .HasOne(ts => ts.Subject)
                .WithMany(t => t.TeacherSubjects)
                .HasForeignKey(ts => ts.subjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TeacherIntrest>()
                .HasOne(ti => ti.Teacher)
                .WithMany(t => t.TeacherIntrests)
                .HasForeignKey(ti => ti.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Result>().HasOne(c => c.divisions)
                .WithMany(s => s.Results)
                .HasForeignKey(c => c.divisionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Result>().HasOne(c => c.examTimeTable)
                .WithMany(s => s.Results)
                .HasForeignKey(c => c.examtypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Result>().HasOne(c => c.subjects)
                .WithMany(s => s.Results)
                .HasForeignKey(c => c.subjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Studentresults>().HasOne(c => c.results)
                .WithMany(s => s.studentsresults)
                .HasForeignKey(c => c.resultId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Studentresults>().HasOne(c => c.students)
                .WithMany(s => s.studentsresults)
                .HasForeignKey(c => c.studentid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TeacherSkills>()
                .HasOne(ts => ts.Teacher)
                .WithMany(t => t.TeacherSkills)
                .HasForeignKey(ts => ts.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            // Adding Created date and updated date
            modelBuilder.Entity<Applicationuser>()
                .Property(au => au.CreatedDate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("GETUTCDATE()");
            modelBuilder.Entity<Applicationuser>()
                .Property(au => au.lastUpdatedDate)
                .ValueGeneratedOnAdd()
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<ExtraCurricular>().HasOne(ex => ex.School)
                .WithMany(ex => ex.ExtraCurriculars)
                .HasForeignKey(ex => ex.schoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Examsubjects>()
                .HasOne(ts => ts.subjects)
                .WithMany(t => t.examsubjects)
                .HasForeignKey(ts => ts.SubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Examsubjects>()
                .HasOne(ps => ps.examtimetable)
                .WithMany(p => p.examsubjects)
                .HasForeignKey(ps => ps.examId)
                .OnDelete(DeleteBehavior.Cascade);
            //modelBuilder.Entity<Examsubjects>()
            //    .HasOne(ps => ps.academicyear)
            //    .WithMany(p => p.Examsubjects)
            //    .HasForeignKey(ps => ps.academicyearId)
            //    .OnDelete(DeleteBehavior.Cascade);
            // Homework - Class relationships
            modelBuilder.Entity<Homework>()
                .HasOne(h => h.Class)
                .WithMany(d => d.Homework)
                .HasForeignKey(h => h.classId);

            // Homework - Division relationships
            modelBuilder.Entity<Homework>()
                .HasOne(h => h.Division)
                .WithMany(d => d.Homework)
                .HasForeignKey(h => h.DivisionId);

            // Homework - Subject relationships
            modelBuilder.Entity<Homework>()
                .HasOne(h => h.Subject)
                .WithMany(d => d.Homework)
                .HasForeignKey(h => h.SubjectId);

            // Homework - Teacher relationships
            modelBuilder.Entity<Homework>()
                .HasOne(h => h.Teacher)
                .WithMany(d => d.Homework)
                .HasForeignKey(h => h.TeacherId);
            // .OnDelete(DeleteBehavior.ClientSetNull);

            // Homework - Student relationships
            modelBuilder.Entity<Homework>()
                .HasOne(h => h.Student)
                .WithMany(s => s.Homeworks)
                .HasForeignKey(h => h.StudentId);

            // HomeworkCorrection - Teacher relationships
            modelBuilder.Entity<HomeworkCorrection>()
                .HasOne(hc => hc.Teacher)
                .WithMany(a => a.HomeworkCorrection)
                .HasForeignKey(hc => hc.TeacherId);

            // HomeworkCorrection - Student relationships
            modelBuilder.Entity<HomeworkCorrection>()
                .HasOne(hc => hc.Student)
                .WithMany(s => s.HomeworkCorrections)
                .HasForeignKey(hc => hc.StudentId);


            // HomeworkCorrection - Subject relationships
            modelBuilder.Entity<HomeworkCorrection>()
                .HasOne(hc => hc.Subject)
                .WithMany(s => s.HomeworkCorrections)
                .HasForeignKey(hc => hc.SubjectId);

            modelBuilder.Entity<HomeworkCorrection>()
                .HasOne(h => h.Homework)
                .WithMany(hc => hc.HomeworkCorrection)
                .HasForeignKey(h => h.HomeworkId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            //  Book-School relationships
            modelBuilder.Entity<Book>()
                .HasOne(b => b.School)
                .WithMany(s => s.Books)
                .HasForeignKey(b => b.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Book>()
                .HasOne(b => b.AcademicYear)
                .WithMany(s => s.Book)
                .HasForeignKey(b => b.AcademicYearId)
                .OnDelete(DeleteBehavior.Cascade);


            //  BorrowerTransactions-Teacher relationships
            modelBuilder.Entity<BorrowerTransactions>()
                .HasOne(b => b.Teacher)
                .WithMany(s => s.BorrowerTransactions)
                .HasForeignKey(b => b.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            //  BorrowerTransactions-Student relationships
            modelBuilder.Entity<BorrowerTransactions>()
                .HasOne(b => b.Student)
                .WithMany(s => s.BorrowerTransactions)
                .HasForeignKey(b => b.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            //  BorrowerTransactions-Book relationships
            modelBuilder.Entity<BorrowerTransactions>()
                .HasOne(b => b.Books)
                .WithMany(s => s.BorrowerTransactions)
                .HasForeignKey(b => b.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BorrowerTransactions>()
                .HasOne(bt => bt.Staff)
                .WithMany(s => s.BorrowerTransactions)
                .HasForeignKey(bt => bt.StaffId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ParentCommunication>()
                .HasOne(t => t.Teacher)
                .WithMany(at => at.ParentCommunication)
                .HasForeignKey(t => t.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ParentCommunication>()
                .HasOne(t => t.Parent)
                .WithMany(at => at.ParentCommunication)
                .HasForeignKey(t => t.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TeacherCommunication>()
                .HasOne(t => t.Teacher)
                .WithMany(at => at.TeacherCommunication)
                .HasForeignKey(t => t.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<TeacherCommunication>()
                .HasOne(t => t.Parent)
                .WithMany(at => at.TeacherCommunication)
                .HasForeignKey(t => t.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ParentSuggestion>()
                .HasOne(s => s.Parent)
                .WithMany(d => d.ParentSuggestion)
                .HasForeignKey(s => s.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<ParentSuggestion>()
                .HasOne(s => s.School)
                .WithMany(d => d.ParentSuggestion)
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Event>().HasOne(a => a.School)
                .WithMany(s => s.Event)
                .HasForeignKey(a => a.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);



            // MeetingParticipants-LiveMeeting relationships
            modelBuilder.Entity<MeetingParticipants>()
                .HasOne(mp => mp.LiveMeetings)
                .WithMany(lm => lm.MeetingParticipants)
                .HasForeignKey(mp => mp.MeetingId)
                .OnDelete(DeleteBehavior.Cascade);


            // livemeeting-school relationships
            modelBuilder.Entity<LiveMeeting>().HasOne(a => a.School)
                .WithMany(s => s.LiveMeetings)
                .HasForeignKey(a => a.SchoolId)
                .OnDelete(DeleteBehavior.Cascade);

            // livemeeting-Teacher relationships
            modelBuilder.Entity<LiveMeeting>().HasOne(a => a.Teacher)
                .WithMany(s => s.LiveMeetings)
                .HasForeignKey(a => a.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            // livemeeting-Parent relationships
            modelBuilder.Entity<LiveMeeting>().HasOne(a => a.Parent)
                .WithMany(s => s.LiveMeetings)
                .HasForeignKey(a => a.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // livemeeting-ClassId relationships
            modelBuilder.Entity<LiveMeeting>().HasOne(a => a.Class)
                .WithMany(s => s.LiveMeetings)
                .HasForeignKey(a => a.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            // livemeeting-Division relationships
            modelBuilder.Entity<LiveMeeting>().HasOne(a => a.Division)
                .WithMany(s => s.LiveMeetings)
                .HasForeignKey(a => a.DivisionId)
                .OnDelete(DeleteBehavior.Restrict);

            // Creating the one to many relationship with FeeType and Income
            modelBuilder.Entity<Income>()
                .HasOne(d => d.FeeType)
                .WithMany(c => c.Income)
                .HasForeignKey(d => d.FeeTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TeacherReply>().HasOne(a => a.ParentSuggestion)
                .WithMany(s => s.TeacherReply)
                .HasForeignKey(a => a.SuggestionId)
                .OnDelete(DeleteBehavior.Restrict);

            //StudentCurrentMedication-Student relationships
            modelBuilder.Entity<StudentCurrentMedication>().HasOne(a => a.students)
                .WithMany(s => s.medications)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<MedicalHistory>()
                .HasOne(m => m.Student)
                .WithMany(s => s.MedicalHistory)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<VehicleManagement>()
                .HasOne(m => m.School)
                .WithMany(s => s.vehicles)
                .HasForeignKey(a => a.schoolId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder
                .Entity<
                    StudentFee>() // To remove the referential cycle caused by the foreign key constraint with SchoolId
                .HasOne(s => s.School)
                .WithMany(s => s.StudentFees)
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BoardingPoint>()
                .HasOne(t => t.School)
                .WithMany(at => at.PickupPoint)
                .HasForeignKey(t => t.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<BoardingPoint>()
                .HasOne(p => p.School)
                .WithMany(s => s.PickupPoint)
                .HasForeignKey(p => p.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);


            // BusRoutes - School
            modelBuilder.Entity<BusRoutes>()
                .HasOne(br => br.School)
                .WithMany(s => s.BusRoutes)
                .HasForeignKey(br => br.schoolId);


            // BusRoutes - DriverManagement


            modelBuilder.Entity<TransportAttendance>()
                .HasOne(sa => sa.students)
                .WithMany(s => s.TransportAttendance)
                .HasForeignKey(sa => sa.studentid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TransportAttendance>()
                .HasOne(sa => sa.Classes)
                .WithMany(s => s.TransportAttendance)
                .HasForeignKey(sa => sa.classid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TransportAttendance>()
                .HasOne(sa => sa.Divisions)
                .WithMany(s => s.TransportAttendance)
                .HasForeignKey(sa => sa.divisionid)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<TransportAttendance>()
                .HasOne(sa => sa.VehicleManagement)
                .WithMany(s => s.TransportAttendance)
                .HasForeignKey(sa => sa.BusId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TransportAttendance>()
                .HasOne(sa => sa.BusRoutes)
                .WithMany(s => s.TransportAttendance)
                .HasForeignKey(sa => sa.RouteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TransportAttendance>()
                .HasOne(sa => sa.PickupPoint)
                .WithMany(s => s.TransportAttendance)
                .HasForeignKey(sa => sa.PickupId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ParentPickup>()
                .HasOne(sa => sa.BusRoutes)
                .WithMany(s => s.ParentPickup)
                .HasForeignKey(sa => sa.RouteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Notice>().HasOne(s => s.School)
                .WithMany(s => s.Notice)
                .HasForeignKey(s => s.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            // BusRoutes - VehicleManagement
            modelBuilder.Entity<BusRoutes>()
                .HasOne(br => br.VehicleManagement)
                .WithMany(vm => vm.BusRoutes)
                .HasForeignKey(br => br.VehicleId);
            //modelBuilder.Entity<BusRouteVehicle>()
            //    .HasKey(brv => new { brv.RouteId, brv.VehicleId }); // Composite key for the join table

            //modelBuilder.Entity<BusRouteVehicle>()
            //    .HasOne(br => br.BusRoutes)
            //    .WithMany(b => b.BusRouteVehicles)
            //    .HasForeignKey(br => br.RouteId);

            //modelBuilder.Entity<BusRouteVehicle>()
            //    .HasOne(v => v.VehicleManagement)
            //    .WithMany(v => v.BusRouteVehicles)
            //    .HasForeignKey(v => v.VehicleId);

            /* Aadhaar Card Unique */
            modelBuilder.Entity<Student>()
                .HasIndex(s => s.AadhaarCardNumber)
                .IsUnique();
            /* End*/
            //modelBuilder.Entity<examclass>()
            //    .HasOne(ps => ps.ExamTimeTable)
            //    .WithMany(p => p.ExamClasses)
            //    .HasForeignKey(ps => ps.ExamId)
            //    .OnDelete(DeleteBehavior.Cascade);


            //modelBuilder.Entity<examclass>()
            //    .HasOne(ps => ps.Class)
            //    .WithMany(s => s.Examclasses)
            //    .HasForeignKey(ps => ps.ClassId)
            //    .OnDelete(DeleteBehavior.Cascade
            //    );
            //modelBuilder.Entity<Examsubjects>()
            //    .HasOne(ps => ps.classes)
            //    .WithMany(s => s.examsubjects)
            //    .HasForeignKey(ps => ps.classId)
            //    .OnDelete(DeleteBehavior.Cascade
            //    );
            //modelBuilder.Entity<Examsubjects>()
            //   .HasOne(ps => ps.ExamClassSchedule)
            //   .WithMany(s => s.examsubjects)
            //   .HasForeignKey(ps => ps.ExamClassScheduleId)
            //   .OnDelete(DeleteBehavior.Restrict
            //   );

            modelBuilder.Entity<ExamCategory>()
                .HasOne(ps => ps.school)
                .WithMany(s => s.examcategories)
                .HasForeignKey(ps => ps.SchoolId)
                .OnDelete(DeleteBehavior.Cascade
                );

            modelBuilder.Entity<GPSData>()
                .Property(g => g.Latitude)
                .HasColumnType("DECIMAL(9, 6)");

            modelBuilder.Entity<GPSData>()
                .Property(g => g.Longitude)
                .HasColumnType("DECIMAL(9, 6)");



            modelBuilder.Entity<DeviceRFID>()
                .HasOne(c => c.DeviceManagement)
                .WithMany(s => s.DeviceRFID)
                .HasForeignKey(c => c.DeviceId)
                .OnDelete(DeleteBehavior.Restrict); // Keep as Restrict

            modelBuilder.Entity<DeviceRFID>()
                .HasOne(c => c.VehicleManagement)
                .WithMany(s => s.DeviceRFID)
                .HasForeignKey(c => c.VehicleId)
                .OnDelete(DeleteBehavior.Restrict); // Keep as Restrict
            modelBuilder.Entity<DeviceAssignedRFID>()
                .HasOne(d => d.DeviceRFID)
                .WithMany(p => p.DeviceAssignedRFIDs)
                .HasForeignKey(d => d.DeviceRFIDId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<DeviceAssignedRFID>()
                .HasOne(d => d.StudentRFID)
                .WithMany(p => p.DeviceAssignedRFIDs)
                .HasForeignKey(d => d.StudentRFIDId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Promotion>()
                .HasOne(c => c.student)
                .WithMany(s => s.promotions)
                .HasForeignKey(c => c.studentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FeeAdjustment>()
                .HasOne(fa => fa.School)
                .WithMany(s => s.FeeAdjustments)
                .HasForeignKey(fa => fa.SchoolId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<TimeSlotClass>()
                .HasKey(tsc => new { tsc.TimeSlotId, tsc.ClassId });

            modelBuilder.Entity<TimeSlotClass>()
                .HasOne(tsc => tsc.TimeSlot)
                .WithMany(ts => ts.TimeSlotClasses)
                .HasForeignKey(tsc => tsc.TimeSlotId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TimeSlotClass>()
                .HasOne(tsc => tsc.Class)
                .WithMany(c => c.TimeSlotClasses)
                .HasForeignKey(tsc => tsc.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LiveClassTeacher>()
                .HasOne(s => s.Subject)
                .WithMany(d => d.LiveClassTeacher)
                .HasForeignKey(s => s.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LiveClassTeacher>()
                .HasOne(s => s.school)
                .WithMany(k => k.LiveClassTeacher)
                .HasForeignKey(s => s.schoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LiveClassTeacher>()
                .HasOne(s => s.academicYear)
                .WithMany(k => k.LiveClassTeacher)
                .HasForeignKey(s => s.academicyearId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<LiveClassparticipants>()
                .HasOne(ps => ps.LiveClassTeacher)
                .WithMany(p => p.LiveClassparticipants)
                .HasForeignKey(ps => ps.liveclassteacherId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<LiveClassparticipants>()
                .HasOne(ps => ps.Student)
                .WithMany(s => s.LiveClassparticipants)
                .HasForeignKey(ps => ps.studentid)
                .OnDelete(DeleteBehavior.Cascade
                );

            modelBuilder.Entity<TeacherSuggestion>()
                .HasOne(ts => ts.Teacher)
                .WithMany(t => t.SuggestionsOfTeacher)
                .HasForeignKey(ts => ts.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TeacherSuggestion>()
                .HasOne(ts => ts.Recipient)
                .WithMany(r => r.SuggestionsFromTeacher)
                .HasForeignKey(ts => ts.RecipientId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AssignFee>()
                .HasOne(af => af.School)
                .WithMany(s => s.AssignFees)
                .HasForeignKey(af => af.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ChatMessage>()
                .HasOne(ts => ts.Sender)
                .WithMany(c => c.SenderMessages)
                .HasForeignKey(ts => ts.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChatMessage>()
                .HasOne(ts => ts.Receiver)
                .WithMany(c => c.ReceiverMessages)
                .HasForeignKey(ts => ts.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcTemplate>()
               .HasOne(st => st.School)
               .WithMany(s => s.SpcTemplates)
               .HasForeignKey(st => st.SchoolId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcClassTemplate>()
               .HasOne(st => st.AcademicYear)
               .WithMany(s => s.SpcClassTemplates)
               .HasForeignKey(st => st.AcademicYearId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcTemplateImage>()
                .HasOne(sti => sti.SpcTemplate)
                .WithMany(st => st.TemplateImages)
                .HasForeignKey(sti => sti.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SpcClassTemplate>()
                .HasOne(sct => sct.SpcTemplate)
                .WithMany(st => st.ClassTemplates)
                .HasForeignKey(sct => sct.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SpcClassTemplate>()
                .HasOne(sct => sct.Class)
                .WithMany(c => c.ClassTemplates)
                .HasForeignKey(sct => sct.ClassId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<SpcStudentProgressResultRemark>()
               .HasOne(r => r.Student)
               .WithMany(s => s.SpcStudentProgressResultRemarks)
               .HasForeignKey(r => r.StudentId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultRemark>()
                .HasOne(r => r.Teacher)
                .WithMany(t => t.SpcStudentProgressResultRemarks)
                .HasForeignKey(r => r.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultRemark>()
                .HasOne(r => r.Class)
                .WithMany(c => c.SpcStudentProgressResultRemarks)
                .HasForeignKey(r => r.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultRemark>()
                .HasOne(r => r.Division)
                .WithMany(d => d.SpcStudentProgressResultRemarks)
                .HasForeignKey(r => r.DivisionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultRemark>()
                .HasOne(r => r.SpcTemplate)
                .WithMany(t => t.SpcStudentProgressResultRemarks)
                .HasForeignKey(r => r.TemplateId)
                .OnDelete(DeleteBehavior.Restrict);



            modelBuilder.Entity<SpcStudentProgressResultCognitiveEntry>()
                .HasOne(x => x.SpcCognitivePerformanceLevel)
                .WithMany(x => x.SpcStudentProgressResultCognitiveEntries)
                .HasForeignKey(x => x.LevelId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCognitiveEntry>()
                .HasOne(x => x.SpcCognitiveSectionItem)
                .WithMany(x => x.SpcStudentProgressResultCognitiveEntries)
                .HasForeignKey(x => x.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCognitive>()
                .HasOne(x => x.Teacher)
                .WithMany(x => x.SpcStudentProgressResultCognitives)
                .HasForeignKey(x => x.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCognitive>()
                .HasOne(x => x.Class)
                .WithMany(x => x.SpcStudentProgressResultCognitives)
                .HasForeignKey(x => x.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCognitive>()
                .HasOne(x => x.Division)
                .WithMany(x => x.SpcStudentProgressResultCognitives)
                .HasForeignKey(x => x.DivisionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCognitive>()
                .HasOne(x => x.Student)
                .WithMany(x => x.SpcStudentProgressResultCognitives)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcCompetencySection>()
                .HasOne(s => s.Template)
                .WithMany(t => t.SpcCompetencySections)
                .HasForeignKey(s => s.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SpcCompetencyGrade>()
                .HasOne(g => g.SpcTemplate)
                .WithMany(s => s.SpcCompetencyGrades)
                .HasForeignKey(g => g.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SpcCompetencyTerm>()
                .HasOne(t => t.SpcTemplate)
                .WithMany(s => s.SpcCompetencyTerms)
                .HasForeignKey(t => t.TemplateId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SpcCompetencySectionItem>()
                .HasOne(i => i.SubSection)
                .WithMany(s => s.SubSectionItems)
                .HasForeignKey(i => i.SubSectionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SpcCompetencySubSection>()
                .HasOne(i => i.Section)
                .WithMany(s => s.SubSections)
                .HasForeignKey(i => i.SectionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SpcStudentProgressResultCompetency>()
                .HasOne(r => r.Student)
                .WithMany(r => r.SpcStudentProgressResultCompetencies)
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCompetency>()
                .HasOne(r => r.Teacher)
                .WithMany(r => r.SpcStudentProgressResultCompetencies)
                .HasForeignKey(r => r.TeacherId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCompetency>()
                .HasOne(r => r.Class)
                .WithMany(r => r.SpcStudentProgressResultCompetencies)
                .HasForeignKey(r => r.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCompetency>()
                .HasOne(r => r.Division)
                .WithMany(r => r.SpcStudentProgressResultCompetencies)
                .HasForeignKey(r => r.DivisionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCompetencyEntry>()
                .HasOne(r => r.Term)
                .WithMany(r => r.SpcStudentProgressResultCompetencyEntries)
                .HasForeignKey(r => r.TermId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCompetencyEntry>()
                .HasOne(r => r.Grade)
                .WithMany(r => r.SpcStudentProgressResultCompetencyEntries)
                .HasForeignKey(r => r.GradeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCompetencyItem>()
               .HasOne(r => r.Item)
               .WithMany(r => r.SpcStudentProgressResultCompetencyItems)
               .HasForeignKey(r => r.ItemId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCompetencyEntry>()
                .HasOne(r => r.Term)
                .WithMany(t => t.SpcStudentProgressResultCompetencyEntries)
                .HasForeignKey(r => r.TermId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SpcStudentProgressResultCompetencyEntry>()
                .HasOne(r => r.Grade)
                .WithMany(g => g.SpcStudentProgressResultCompetencyEntries)
                .HasForeignKey(r => r.GradeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Expense>()
                .HasOne(fs => fs.School)
                .WithMany(s => s.FeeExpenses)
                .HasForeignKey(fs => fs.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Expense>()
                .HasOne(fs => fs.AcademicYear)
                .WithMany(ay => ay.FeeExpenses)
                .HasForeignKey(fs => fs.AcademicYearId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentFeeAssignmentRule>()
                .HasOne(r => r.AcademicYear)
                .WithMany(ay => ay.StudentFeeAssignmentRules)
                .HasForeignKey(r => r.AcademicYearId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentFeeAssignmentRule>()
                .HasOne(r => r.School)
                .WithMany(ay => ay.StudentFeeAssignmentRules)
                .HasForeignKey(r => r.SchoolId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StudentFeeTransactionHeader>()
               .HasOne(x => x.AcademicYear)
               .WithMany(ay => ay.StudentFeeTransactionHeaders)
               .HasForeignKey(x => x.AcademicYearId)
               .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<StudentFeeTransactionHeader>()
               .HasOne(x => x.School)
               .WithMany(ay => ay.StudentFeeTransactionHeaders)
               .HasForeignKey(x => x.SchoolId)
               .OnDelete(DeleteBehavior.Restrict);

            // Configure StaffId as string with explicit column type
            modelBuilder.Entity<Applicationuser>()
                .Property(u => u.StaffId)
                .HasColumnType("nvarchar(50)")
                .IsRequired(false);

            modelBuilder.Entity<Applicationuser>()
                .HasIndex(u => u.StaffId)
                .IsUnique()
                .HasFilter("[StaffId] IS NOT NULL AND [IsDeleted] = 0")
                .HasDatabaseName("IX_Users_StaffId_Unique");

            // E Store 

            modelBuilder.Entity<StoreProduct>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // SocketPushEvent - Read-only configuration
            modelBuilder.Entity<SocketPushEvent>(entity =>
            {
                entity.ToTable("socket_push_events", t => t.ExcludeFromMigrations());

                // Indexes (for query optimization, not created by EF)
                entity.HasIndex(e => e.AccountId);
                entity.HasIndex(e => e.DeviceId);
                entity.HasIndex(e => e.UniqueId);
                entity.HasIndex(e => e.Timestamp);
                entity.HasIndex(e => new { e.DeviceId, e.Timestamp });
                entity.HasIndex(e => new { e.UniqueId, e.Timestamp });
                entity.HasIndex(e => new { e.AccountId, e.DeviceId });
            });

            // SocketAlarmEvent - Read-only configuration
            modelBuilder.Entity<SocketAlarmEvent>(entity =>
            {
                entity.ToTable("socket_alarm_events", t => t.ExcludeFromMigrations());

                // Indexes (for query optimization, not created by EF)
                entity.HasIndex(e => e.AlertType);
                entity.HasIndex(e => e.DeviceId);
                entity.HasIndex(e => e.UniqueId);
                entity.HasIndex(e => e.Timestamp);
                entity.HasIndex(e => new { e.DeviceId, e.Timestamp });
                entity.HasIndex(e => new { e.AlertType, e.Timestamp });
                entity.HasIndex(e => new { e.DeviceId, e.AlertType });
                entity.HasIndex(e => new { e.UniqueId, e.Timestamp });
                entity.HasIndex(e => new { e.Latitude, e.Longitude });
            });

            modelBuilder.Entity<StudentHouseAssignment>()
            .HasIndex(sha => sha.StudentId)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0")
            .HasDatabaseName("IX_StudentHouseAssignments_StudentId_Unique");

            // Optionally add a non-unique index on HouseId for better query performance
            modelBuilder.Entity<StudentHouseAssignment>()
            .HasIndex(sha => sha.HouseId)
            .HasDatabaseName("IX_StudentHouseAssignments_HouseId");
        }

        // To add Created and Updated Date in each data
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<BaseTimeEntry>())
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedDate = DateTime.Now;
                    entry.Entity.LastModifiedDate = DateTime.Now;
                }
                else if (entry.State == EntityState.Modified)
                {
                    entry.Entity.LastModifiedDate = DateTime.Now;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
