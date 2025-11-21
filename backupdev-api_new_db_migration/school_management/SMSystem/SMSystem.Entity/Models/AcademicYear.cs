//using SMSystem.Entity.Migrations;
using SMSystem.Entity.Models.FeeManagementModels;
using SMSystem.Entity.Models.LibraryManagement;
using System;
using System.ComponentModel.DataAnnotations;

namespace SMSystem.Entity.Models
{
    public class AcademicYear : BaseTimeEntry
    {
        [Key]
        public int AcademicYearId { get; set; }
        public int SchoolId { get; set; }

        [Required]
        [CustomDateValidation]
        public DateOnly StartDate { get; set; }

        [Required]
        [CustomDateValidation]
        public DateOnly EndDate { get; set; }
        public int NumberofTerms { get; set; }
        public bool IsActive { get; set; } = false;
        public bool IsCurrentlyActive { get; set; } = false;
        public string Description { get; set; }
        public School School { get; set; }
        public ICollection<Examsubjects> Examsubjects { get; set; }
        public ICollection<ClassTimetable> ClassTimetable { get; set; }
        public ICollection<FeeType> FeeType { get; set; }
        public ICollection<PaymentType> PaymentType { get; set; }
        public ICollection<Income> Income { get; set; }
        public ICollection<Expenses> Expenses { get; set; }
        public ICollection<Result> results { get; set; }   
         
        public ICollection<Leave> leaves { get; set; }

        //public ICollection<Attendance> Attendance { get; set; }
        public virtual ICollection<Attendancelog>? Attendancelogs { get; set; }
        public virtual ICollection<LeaveRequest>? LeaveRequests { get; set; }
        public virtual ICollection<ParentSuggestion> ParentSuggestions { get; set; }
        public virtual ICollection<TeacherSuggestion> TeacherSuggestions { get; set; }

        public ICollection<StudentAchievement> StudentAchievement { get; set; }
        //public ICollection<Caretaker> Caretaker { get; set; }
        public ICollection<TimeSlot>? TimeSlot { get; set; }

        public ICollection<LiveClassTeacher>? LiveClassTeacher { get; set; }
        public ICollection<AssignFee>? AssignFees { get; set; }
        public ICollection<Homework> homeworks { get; set; }
        public virtual ICollection<StudentResultPublish> Studentresultpublish { get; set; }
        public virtual ICollection<StudentResultSubmission> StudentResultSubmission { get; set; }
        public virtual ICollection<ExamTimeTable>? ExamTimeTable { get; set; }
        public virtual ICollection<attendancestafflog> Attendancestafflogs { get; set; }
        public virtual ICollection<logattendanceteacher> Logattendanceteachers { get; set; }
        public ICollection<Notice>? Notice { get; set; }
        public ICollection<LiveMeeting>? LiveMeeting { get; set; }
        public ICollection<TeacherAllocation>? TeacherAllocation { get; set; }
        public ICollection<Book>? Book { get; set; }
        public virtual ICollection<BorrowerTransactions> BorrowerTransactions { get; set; }
        public virtual ICollection<SpcClassTemplate> SpcClassTemplates { get; set; }
        public virtual ICollection<SpcStudentProgressResultPublication>? SpcStudentProgressResultPublications { get; set; }
        public virtual ICollection<BusMaintains> BusMaintains { get; set; }
        public virtual ICollection<Applicants> Applicants { get; set; }
        public virtual ICollection<AcademicTerm> AcademicTerms { get; set; } = new List<AcademicTerm>();
        public virtual ICollection<ExpenseCategory> ExpenseCategories { get; set; } = new List<ExpenseCategory>();
        public virtual ICollection<FeeCategory> FeeCategories { get; set; } = new List<FeeCategory>();
        public virtual ICollection<Expense> FeeExpenses { get; set; } = new List<Expense>();
        public virtual ICollection<StudentFeeAdjustmentRule> FeeAdjustmentRules { get; set; } = new List<StudentFeeAdjustmentRule>();
        public virtual ICollection<StudentFeeFine> FeeFines { get; set; } = new List<StudentFeeFine>();
        public virtual ICollection<StudentFeeTransactionHeader> StudentFeeTransactionHeaders { get; set; } = new List<StudentFeeTransactionHeader>();
        public virtual ICollection<StudentFeeAssignmentRule> StudentFeeAssignmentRules { get; set; }
= new List<StudentFeeAssignmentRule>();






    }

    public class CustomDateValidation : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var academicYear = (AcademicYear)validationContext.ObjectInstance;
            var startDateYear = academicYear.StartDate.Year;
            var endDateYear = academicYear.EndDate.Year;

            // Current year
            var currentYear = DateTime.Now.Year;

            // Check if StartDate is within the valid range
            if (startDateYear < currentYear || startDateYear > currentYear + 10)
            {
                return new ValidationResult($"StartDate must be between {currentYear} and {currentYear + 10}.");
            }

            // Check if EndDate is within the valid range
            if (endDateYear < currentYear || endDateYear > currentYear + 10)
            {
                return new ValidationResult($"EndDate must be between {currentYear} and {currentYear + 10}.");
            }

            // Check if EndDate is the immediate next year of StartDate
            if (endDateYear != startDateYear + 1)
            {
                return new ValidationResult("EndDate must be the immediate next year of StartDate.");
            }

            // Check if StartDate and EndDate are not the same year
            if (startDateYear == endDateYear)
            {
                return new ValidationResult("StartDate and EndDate cannot be the same year.");
            }

            return ValidationResult.Success;
        }
    }
}
