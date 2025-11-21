using SMSystem.Entity.Models;

public class TeacherMarks
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public int SubjectId { get; set; }
    public string TeacherId { get; set; }
    public int ParticularMarks { get; set; }
    public int WrittenMarks { get; set; }
    public int VivaMarks { get; set; }
    public int TotalMarks { get; set; }
    public Student Student { get; set; }
    public Subject Subject { get; set; }
    public Teacher Teacher { get; set; }
}
