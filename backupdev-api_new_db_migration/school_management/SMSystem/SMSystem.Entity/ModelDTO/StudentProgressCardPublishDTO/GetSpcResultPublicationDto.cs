using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Entity.ModelDTO.StudentProgressCardPublishDTO
{
    public class GetSpcResultPublicationDto
    {
        public int Id { get; set; }
        public string ParentId { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public string? Photo {  get; set; }
        public string? Location { get; set; }
        public string? Address { get; set; }
        public int? ClassId { get; set; }
        public string? Class {  get; set; }
        public int? DivisionId { get; set; }
        public string? Division {  get; set; }
        public int? AcademicYearId { get; set; }
        public DateOnly AcademicYearStartDate { get; set; }
        public DateOnly AcademicYearEndDate { get; set; }
        public DateTime PublishedAt { get; set; }
        public SpcStudentProgressResultCognitiveDto? CognitiveResult { get; set; }
        public SpcStudentProgressResultCompetencyDto? CompetencyResult { get; set; }
        public SpcStudentProgressResultRemarkDto? RemarkResult { get; set; }
    }
   

    // Cognitive
    public class SpcStudentProgressResultCognitiveDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        
        //get section

        public List<SpcStudentProgressResultCognitiveEntryDto> CognitiveEntries { get; set; } = new();
    }

    public class SpcStudentProgressResultCognitiveEntryDto
    {
        public int Id { get; set; }

        public int SectionId { get; set; }
        public string Section { get; set; }
        public int ItemId { get; set; }
        public string Item {  get; set; }
        public int LevelId { get; set; }
        public string Level { get; set; }
        public int TemplateId { get; set; }

    }

    // Competency
    public class SpcStudentProgressResultCompetencyDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public List<SpcStudentProgressResultCompetencyItemDto> CompetencyItems { get; set; } = new();
    }

    public class SpcStudentProgressResultCompetencyItemDto
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string Item { get; set; }
        public int SectionId { get; set; }
        public string Section { get; set; }
        public int SubSectionId { get; set; }
        public int TemplateId { get; set; }
        public string SubSection { get; set; }
        public List<SpcStudentProgressResultCompetencyEntryDto> Entries { get; set; } = new();
    }

    public class SpcStudentProgressResultCompetencyEntryDto
    {
        public int Id { get; set; }
        public int TermId { get; set; }
        public string Term { get; set; }
        public int GradeId { get; set; }
        public string Grade { get; set; }
    }

    // Remark
    public class SpcStudentProgressResultRemarkDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string RemarkText { get; set; } = null!;
    }
}

