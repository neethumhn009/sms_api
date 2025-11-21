using SMSystem.Entity.ModelDTO.MedicalHistoryDTO;
using SMSystem.Entity.Models;

namespace SMSystem.Services.Mappers
{
    public static class MedicalHistoryMapper
    {
        public static MedicalHistory ToCreateMedicalHistory(this CreateMedicalHistory medicalHistoryDto)
        {

            return new MedicalHistory
            {

                ConditionName = medicalHistoryDto.ConditionName,
                is_personal_recommendation_need = medicalHistoryDto.is_personal_recommendation_need,
                CurrentStatus = medicalHistoryDto.CurrentStatus,
                MedicalReport = medicalHistoryDto.MedicalReport
            };
        }

        public static MedicalHistory ToUpdateMedicalHistory(this UpdateMedicalHistory medicalHistoryDto)
        {

            return new MedicalHistory
            {

                ConditionName = medicalHistoryDto.ConditionName,
                is_personal_recommendation_need = medicalHistoryDto.is_personal_recommendation_need,
                CurrentStatus = medicalHistoryDto.CurrentStatus,
                MedicalReport = medicalHistoryDto.MedicalReport
            };
        }
    }
}
