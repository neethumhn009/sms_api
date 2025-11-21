using System;
using SMSystem.Entity.ModelDTO.FeeAdjustmentDTO;
using SMSystem.Entity.Models.TransportationModels;

namespace SMSystem.Services.Interfaces;

public interface IFeeAdjustment
{
    Task<IEnumerable<GetFeeAdjustmentDto>> GetFeeAdjustmentsAsync(int schoolId);
    Task<GetFeeAdjustmentDto> GetFeeAdjustmentDetailsAsync(int feeAdjustmentId);
    Task<GetFeeAdjustmentDto> CreateFeeAdjustmentAsync(CreateFeeAdjustmentDto feeAdjustment);
    Task<GetFeeAdjustmentDto> UpdateFeeAdjustmentAsync(int feeAdjustmentId,UpdateFeeAdjustmentDto feeAdjustment);
    Task<string> DeleteFeeAdjustmentDetailsAsync(int feeAdjustmentId);

}
