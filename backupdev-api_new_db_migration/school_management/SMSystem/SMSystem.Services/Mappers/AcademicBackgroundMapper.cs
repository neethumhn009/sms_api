
using SMSystem.Entity.ModelDTO.AcademicBacgroundDTO;
using SMSystem.Entity.ModelDTO.ExtraCurricularDTO;
using SMSystem.Entity.ModelDTO.SkillDTO;
using SMSystem.Entity.ModelDTO.SportsDTO;
using SMSystem.Entity.Models;


namespace SMSystem.Services.Mappers
{
    public static class AcademicBackgroundMapper
    {
        public static AcademicBackground ToCreateAcademicBackground(this CreateABDTO ABModel)
        {
            return new AcademicBackground
            {
                OtherInterest = ABModel.OtherInterest,
                ExtraCurriculars = ABModel.ExtraCurricularIds.Select(id => new ExtraCurricular { Id = id }).ToList(),
                Skills = ABModel.SkillIds.Select(id => new Skill { Id = id }).ToList(),
                Sports = ABModel.SportIds.Select(id => new Sport { Id = id }).ToList()
            };
        }

        public static GetABDTO ToGetAcademicBackgroundDTO(this AcademicBackground academicBackgroundDTO)
        {
            return new GetABDTO
            {

                Id = academicBackgroundDTO.Id,
                StudentId = academicBackgroundDTO.StudentId,
                OtherInterest = academicBackgroundDTO.OtherInterest,

                // converting into many-to-many data  
                ExtraCurriculars = academicBackgroundDTO.ExtraCurriculars
                                   .Select(ec => new GetExtraCurricularDTO
                                   {
                                       Id = ec.Id,
                                       Name = ec.Name,
                                   }).ToList(),
                Skills = academicBackgroundDTO.Skills
                           .Select(s => new GetSkillDTO
                            {
                                Id = s.Id,
                                Name = s.Name
                            }).ToList(),
                Sports = academicBackgroundDTO.Sports
                        .Select(sp => new GetSportsDTO
                        {
                            Id = sp.Id,
                            Name = sp.Name
                        }).ToList()
            };

        }
    }
}
