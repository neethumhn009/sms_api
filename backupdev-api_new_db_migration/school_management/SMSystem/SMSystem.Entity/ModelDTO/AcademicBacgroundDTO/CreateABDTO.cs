using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelDTO.AcademicBacgroundDTO
{
    public class CreateABDTO
    {
        public List<int> ExtraCurricularIds { get; set; } = new List<int>();
        public List<int> SkillIds { get; set; } = new List<int>();
        public List<int> SportIds { get; set; } = new List<int>();
        public string OtherInterest { get; set; } = string.Empty;
    }

}
