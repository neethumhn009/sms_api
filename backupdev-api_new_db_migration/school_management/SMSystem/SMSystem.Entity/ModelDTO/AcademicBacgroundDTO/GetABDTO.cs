using SMSystem.Entity.ModelDTO.ExtraCurricularDTO;
using SMSystem.Entity.ModelDTO.SkillDTO;
using SMSystem.Entity.ModelDTO.SportsDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelDTO.AcademicBacgroundDTO
{
    public class GetABDTO
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public ICollection<GetExtraCurricularDTO> ExtraCurriculars { get; set; }
        public ICollection<GetSkillDTO> Skills { get; set; }
        public ICollection<GetSportsDTO> Sports { get; set; }
        public string OtherInterest { get; set; } = string.Empty;
    }
}
