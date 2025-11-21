namespace SMSystem.Entity.Models.Shared
{
    public enum Status
    {
        Active,
        Inactive
    }
    public enum PaymentStatus
    {
        Completed,
        Pending,
        Partialy,
        Failed
    }
    public enum FeeTypeTerm
    {
        Monthly,
        Quaterly,
        Annually,
    };

    public enum MedicalStatus {

        Cured,
        Active
    };
    public enum BoardingType
    {
        Start,
        Ongoing,
        Stop,
    }
    public enum TeacherHomeworkStatus
    {
        Pending = 0,
        Submitted = 1
    }

    public enum TeacherHomeWorkReviewStatus
    {
        NotReviewed = 0,
        Reviewed = 1
    }
    public enum AttendanceStatus
    {
        Absent = 0,
        Present = 1
    }
    public enum LeaveRequestStatus
    {
        Applied = 1,
        Approved = 2,
        Rejected = 3,
        Revoke = 4
    }

}
