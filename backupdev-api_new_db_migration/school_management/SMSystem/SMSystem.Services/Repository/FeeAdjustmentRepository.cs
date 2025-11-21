using System;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeAdjustmentDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository;

public class FeeAdjustmentRepository : IFeeAdjustment
{
    private readonly ApplicationDbContext _context;

    public FeeAdjustmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<GetFeeAdjustmentDto> CreateFeeAdjustmentAsync(CreateFeeAdjustmentDto feeAdjustment)
    {
        School? school = await _context.Schools.FindAsync(feeAdjustment.SchoolId);
        if (school is null) throw new Exception("school details not found");

        BusRoutes? busRoutes = await _context.BusRoutes.FindAsync(feeAdjustment.RouteId);
        if (busRoutes is null) throw new Exception("bus route details not found");

        var existingFeeAdjusment = await _context.FeeAdjustments
                                                .Where(fa => fa.RouteId == feeAdjustment.RouteId && fa.SchoolId == feeAdjustment.SchoolId)
                                                .FirstOrDefaultAsync();

        if (existingFeeAdjusment is not null) throw new Exception("Fee adjustment already exists. To modify the data, please update the existing record.");

        var feeAdjustmentModel = new FeeAdjustment
        {
            SchoolId = feeAdjustment.SchoolId,
            RouteId = feeAdjustment.RouteId,
            AdjustmentValue = feeAdjustment.AdjustmentValue,
            AdjustmentType = feeAdjustment.AdjustmentType,
            Remarks = feeAdjustment.Remarks
        };

        await _context.FeeAdjustments.AddAsync(feeAdjustmentModel);
        await _context.SaveChangesAsync();

        return new GetFeeAdjustmentDto
        {
            Id = feeAdjustmentModel.Id,
            RouteId = feeAdjustmentModel.RouteId,
            RouteCode = feeAdjustmentModel.BusRoutes?.RouteNo,
            RouteName = feeAdjustmentModel.BusRoutes?.RouteName,
            AdjustmentValue = feeAdjustment.AdjustmentValue,
            AdjustmentType = feeAdjustment.AdjustmentType,
            Remarks = feeAdjustmentModel.Remarks,
        };
    }

    public async Task<string> DeleteFeeAdjustmentDetailsAsync(int feeAdjustmentId)
    {
        var feeAdjustment = await _context.FeeAdjustments.FindAsync(feeAdjustmentId);
        if (feeAdjustment is null) throw new Exception("fee adjustment details not found");

        _context.FeeAdjustments.Remove(feeAdjustment);
        _context.SaveChanges();

        return "Fee adjustment details deleted successfully";
    }

    public async Task<GetFeeAdjustmentDto> GetFeeAdjustmentDetailsAsync(int feeAdjustmentId)
    {
        var feeAdjustment = await _context.FeeAdjustments
                            .Include(fa => fa.BusRoutes)
                            .FirstOrDefaultAsync(fa => fa.Id == feeAdjustmentId);

        if (feeAdjustment is null) throw new Exception("fee adjustment details not found");

        return new GetFeeAdjustmentDto
        {
            Id = feeAdjustment.Id,
            RouteId = feeAdjustment.RouteId,
            RouteCode = feeAdjustment.BusRoutes?.RouteNo,
            RouteName = feeAdjustment.BusRoutes?.RouteName,
            AdjustmentValue = feeAdjustment.AdjustmentValue,
            AdjustmentType = feeAdjustment.AdjustmentType,
            Remarks = feeAdjustment.Remarks
        };
    }

    public async Task<IEnumerable<GetFeeAdjustmentDto>> GetFeeAdjustmentsAsync(int schoolId)
    {
        var feeAdjustments = await _context.FeeAdjustments
                                .Include(fa => fa.BusRoutes)
                                .Where(x => x.SchoolId == schoolId).ToListAsync();
        if (feeAdjustments.Count == 0) throw new Exception("fee adjustment details not found");

        return feeAdjustments.Select(fa => new GetFeeAdjustmentDto
        {
            Id = fa.Id,
            RouteId = fa.RouteId,
            RouteCode = fa.BusRoutes?.RouteNo,
            RouteName = fa.BusRoutes?.RouteName,
            AdjustmentValue = fa.AdjustmentValue,
            AdjustmentType = fa.AdjustmentType,
            Remarks = fa.Remarks
        });
    }

    public async Task<GetFeeAdjustmentDto> UpdateFeeAdjustmentAsync(int feeAdjustmentId, UpdateFeeAdjustmentDto feeAdjustment)
    {
        var feeAdjustmentModel = await _context.FeeAdjustments.Include(fa => fa.BusRoutes).FirstOrDefaultAsync(fa => fa.Id == feeAdjustmentId);
        if (feeAdjustmentModel is null) throw new Exception("fee adjustment details not found");

        School? school = await _context.Schools.FindAsync(feeAdjustment.SchoolId);
        if (school is null) throw new Exception("school details not found");

        BusRoutes? busRoutes = await _context.BusRoutes.FindAsync(feeAdjustment.RouteId);
        if (busRoutes is null) throw new Exception("bus route details not found");

    
        feeAdjustmentModel.RouteId = feeAdjustment.RouteId;
        feeAdjustmentModel.AdjustmentValue = feeAdjustment.AdjustmentValue;
        feeAdjustmentModel.AdjustmentType = feeAdjustment.AdjustmentType;
        feeAdjustmentModel.Remarks = feeAdjustment.Remarks;

        _context.FeeAdjustments.Update(feeAdjustmentModel);
        _context.SaveChanges();

        return new GetFeeAdjustmentDto
        {
            Id = feeAdjustmentModel.Id,
            RouteId = feeAdjustmentModel.RouteId,
            RouteCode = feeAdjustmentModel.BusRoutes?.RouteNo,
            RouteName = feeAdjustmentModel.BusRoutes?.RouteName,
            AdjustmentValue = feeAdjustmentModel.AdjustmentValue,
            AdjustmentType = feeAdjustmentModel.AdjustmentType,
            Remarks = feeAdjustmentModel.Remarks
        };
    }
}
