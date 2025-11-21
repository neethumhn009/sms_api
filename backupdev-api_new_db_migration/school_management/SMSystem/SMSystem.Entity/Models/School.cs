using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.LibraryManagement;
using SMSystem.Entity.Models.Shared;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Entity.Security;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMSystem.Entity.Models
{
    public class School
    {
        public int Id { get; set; }
        public string? BranchName { get; set; }
        public string? SchoolName { get; set; }
        public string? Email { get; set; }
        public string? MobileNumber { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Address { get; set; }
        public string? PinCode { get; set; }
        public string? Weekends { get; set; }
        public bool OffLinePayments { get; set; }
        public bool OnlineExam { get; set; }
        public bool FeeCarryForward { get; set; }
        public string? Logo { get; set; }
        
        [NotMapped]
        public IFormFile? LogoFile { get; set; }
        public string? StudentPrefix { get; set; }
        public string? TeacherPrefix { get; set; }
        public string? StaffPrefix { get; set; }
        public int? NumberOfDigit { get; set; }
        public string? StudentStartingNumber { get; set; }
        public string? TeacherStartingNumber { get; set; }
        public string? StaffStartingNumber { get; set; }
        public string? AdmissionNumberPrefix { get; set; }
        public long? AdmissionStartingNumber { get; set; }
        public string? GeoMethod { get; set; }
        public string? schoolwebsite { get; set; }
        public string? country { get; set; }
        public string? schoolfound { get; set; }
        public string? studentcapacity { get; set; }
        public string? Numberofteachers { get; set; }
        public string? currentenrollment { get; set; }
        
        [Precision(9, 6)]
        public decimal? Latitude { get; set; }
        
        [Precision(9, 6)]
        public decimal? Longitude { get; set; }

        public Status ?Status { get; set; }
        public PaymentStatus ?isPaymentCompleted { get; set; }
        public schooltype? schooltype { get; set; }
        public lowestgradeoffered? lowestgradeoffered { get; set; }
        public highestgradeoffered ?highestgradeoffered { get; set; }
        public curriculum? curriculum { get; set; }
        public string? principalname { get; set; }
        public string? principallastname { get; set; }
        public string? principalEmail { get; set; }
        public string? principalphone { get; set; }

        // ForeignKeyAttribute Relations
        public ICollection<Class> Classes { get; set; }
        public ICollection<Applicationuser> ApplicationUsers { get; set; }

        public ICollection<Skill> Skills { get; set; }
        public ICollection<Sport> Sports { get; set; }
        public ICollection<Student> Students { get; set; }
        public ICollection<Subject> Subjects { get; set; }
        public ICollection<Textbook> TextBooks { get; set; }
        public ICollection<Designation> Designations { get; set; }
        public ICollection<PaymentType> PaymentType { get; set; }
        public virtual ICollection<Applicants> Applicants { get; set; }

        public ICollection<Expenses> Expenses { get; set; }
        //public ICollection<DriverManagement> DriverManagement { get; set; }

        public ICollection<ExtraCurricular> ExtraCurriculars { get; set; }
        public ICollection<OtherReference> OtherReference { get; set; }
        public ICollection<Book> Books { get; set; }
        public ICollection<Event> Event { get; set; }
        public ICollection<LiveMeeting> LiveMeetings { get; set; }
        public ICollection<AssignTeacher> AssignTeachers { get; set; }
        public ICollection<Gradebook> Gradebook { get; set; }
        public ICollection<ParentSuggestion> ParentSuggestion { get; set; }
        public virtual ICollection<TeacherSuggestion> TeacherSuggestions { get; set; }

        public ICollection<LeaveTeacher> LeaveTeacher { get; set; }

        public ICollection<VehicleManagement> vehicles { get; set; }
        public ICollection<BoardingPoint> PickupPoint { get; set; }
        public ICollection<BusRoutes> BusRoutes { get; set; }
        public ICollection<StudentFee> StudentFees { get; set; }
        public ICollection<Notice> Notice { get; set; }
        public ICollection<AcademicYear> AcademicYear { get; set; }
        public ICollection<ExamTimeTable> ExamTimeTable { get; set; }
        public ICollection<ClassTimetable> ClassTimetable { get; set; }
        public ICollection<Result> Results { get; set; }
        public ICollection<Leave> leaves { get; set; }
        //public ICollection<Attendance> Attendance { get; set; }
        public ICollection<ExamCategory> examcategories { get; set; }
        public ICollection<StudentAchievement> studentachievements { get; set; }
        //public ICollection<Caretaker> caretaker { get; set; }
        public ICollection<BusMaintains> BusMaintainces { get; set; }
        public ICollection<StudentRFID> studentRFIDs { get; set; }
        public ICollection<DeviceManagement> DeviceManagement { get; set; }
        public ICollection<SocialContact> SocialContact { get; set; }
        public ICollection<FeeCatalog>? FeeCatalogs { get; set; }
        public ICollection<FeeAdjustment>? FeeAdjustments { get; set; }
        public ICollection<TimeSlot>? TimeSlot { get; set; }
        public ICollection<LiveClassTeacher>? LiveClassTeacher { get; set; }
        public ICollection<AssignFee>? AssignFees { get; set; }
        public ICollection<Staffworkhistory> Staffworkhistory { get; set; }
        public ICollection<Homework> Homeworks { get; set; }
        public ICollection<StudentCurrentMedication>? medications { get; set; }

        public virtual ICollection<Attendancelog>? Attendancelogs { get; set; }
        public virtual ICollection<attendancestafflog> Attendancestafflogs { get; set; }
        public virtual ICollection<logattendanceteacher> Logattendanceteachers { get; set; }
        public virtual ICollection<SpcTemplate> SpcTemplates { get; set; }
        public virtual ICollection<BusJourneyConfig> BusJourneyConfigs { get; set; }

        public virtual ICollection<BorrowerTransactions> BorrowerTransactions { get; set; }
        public virtual ICollection<Notificationcontrol> Notificationcontrols { get; set; }
        public virtual ICollection<VehicleEmergencyContact> VehicleEmergencyContacts { get; set; }
        public virtual ICollection<Department> Departments { get; set; }
        public virtual ICollection<AcademicsStage> AcademicsStage { get; set; }
        public virtual ICollection<StreamSchool> StreamSchools { get; set; }
        public virtual ICollection<ExpenseCategory> ExpenseCategories { get; set; } = new List<ExpenseCategory>();
        public virtual ICollection<FeeCategory> FeeCategories { get; set; } = new List<FeeCategory>();
        public virtual ICollection<AcademicTerm> AcademicTerms { get; set; } = new List<AcademicTerm>();
        public virtual ICollection<Expense> FeeExpenses { get; set; } = new List<Expense>();
        public virtual ICollection<GradeMark> GradeMarks { get; set; }
        public virtual ICollection<SMSPaymentLog> SMSPaymentLog { get; set; }
        public virtual ICollection<SMSBalance> SMSBalance { get; set; }
        public virtual ICollection<SMSUsageLog> SMSUsageLog { get; set; }


        //public virtual ICollection<Accountant> Accountants { get; set; }
        public virtual ICollection<FeePayment> FeePayments { get; set; } = new List<FeePayment>();
        public virtual ICollection<StudentFeeAdjustmentRule> FeeAdjustmentRules { get; set; } = new List<StudentFeeAdjustmentRule>();
        public virtual ICollection<StudentFeeFine> FeeFines { get; set; } = new List<StudentFeeFine>();
        public virtual ICollection<StudentFeeTransactionHeader> StudentFeeTransactionHeaders { get; set; } = new List<StudentFeeTransactionHeader>();
        public virtual ICollection<StudentFeeAssignmentRule> StudentFeeAssignmentRules { get; set; }
= new List<StudentFeeAssignmentRule>();
        public virtual ICollection<House> Houses { get; set; }
    = new List<House>();




    }
}
