using System;
using Microsoft.EntityFrameworkCore;
using SMSystem.Entity.DatabaseContext;
using SMSystem.Entity.ModelDTO.FeeCatalogDTO;
using SMSystem.Entity.Models.TransportationModels;
using SMSystem.Services.Interfaces;

namespace SMSystem.Services.Repository;

public class FeeCatalogRepository : IFeeCatalog
{

    private readonly ApplicationDbContext _context;
    public FeeCatalogRepository(ApplicationDbContext context)
    {
        _context = context;
    }
    public async Task<FeeCatalog> CreateFeeCatalogAsync(CreateFeeCatalogDto createFeeCatalogDto)
    {
        var school = await _context.Schools.FindAsync(createFeeCatalogDto.SchoolId);
        if (school is null) throw new Exception("school details not found");

        var existingCatalog = await _context.FeeCatalogs
                                            .Where(fc =>
                                                fc.Title.Trim() == createFeeCatalogDto.Title.Trim() &&
                                                fc.SchoolId == school.Id
                                            )
                                            .FirstOrDefaultAsync();

        if (existingCatalog is not null) throw new Exception("Fee catalog already exists. To modify the data, please update the existing record.");

        if (school is null)
        {
            throw new Exception("School not found");
        }

        var feeCatalog = new FeeCatalog
        {
            SchoolId = createFeeCatalogDto.SchoolId,
            Title = createFeeCatalogDto.Title.Trim(),
            MinimumDistanceRange = createFeeCatalogDto.MinimumDistanceRange,
            MaximumDistanceRange = createFeeCatalogDto.MaximumDistanceRange,
            Fee = createFeeCatalogDto.Fee
        };

        await _context.FeeCatalogs.AddAsync(feeCatalog);
        await _context.SaveChangesAsync();

        return feeCatalog;
    }

    public async Task<string> DeleteFeeCatalogAsync(int FeeCatalogId)
    {
        var feeCatalog = await _context.FeeCatalogs.FindAsync(FeeCatalogId);

        if (feeCatalog is null)
        {
            throw new Exception("FeeCatalog not found");
        }

        _context.FeeCatalogs.Remove(feeCatalog);
        await _context.SaveChangesAsync();

        return "FeeCatalog deleted successfully";
    }


    public async Task<GetFeeCatalogDto> GetFeeCatalogDetailsAsync(int FeeCatalogId)
    {
        var feeCatalog = await _context.FeeCatalogs.FindAsync(FeeCatalogId);

        if (feeCatalog is null)
        {
            throw new Exception("FeeCatalog not found");
        }

        var feeCatalogDto = new GetFeeCatalogDto
        {
            Id = feeCatalog.Id,
            Title = feeCatalog.Title,
            MinimumDistanceRange = feeCatalog.MinimumDistanceRange,
            MaximumDistanceRange = feeCatalog.MaximumDistanceRange,
            Fee = feeCatalog.Fee
        };

        return feeCatalogDto;
    }

    public async Task<List<GetFeeCatalogDto>> GetFeeCatalogsAsync(int schoolId)
    {
        var feeCatalogs = await _context.FeeCatalogs
            .Where(fc => fc.SchoolId == schoolId)
            .Select(fc => new GetFeeCatalogDto
            {
                Id = fc.Id,
                // SchoolId = fc.SchoolId,
                Title = fc.Title,
                MinimumDistanceRange = fc.MinimumDistanceRange,
                MaximumDistanceRange = fc.MaximumDistanceRange,
                Fee = fc.Fee
            })
            .ToListAsync();

        return feeCatalogs;
    }

    public async Task<FeeCatalog> UpdateFeeCatalogAsync(int FeeCatalogId, UpdateFeeCatalogDto updateFeeCatalogDto)
    {
        var feeCatalog = await _context.FeeCatalogs.FindAsync(FeeCatalogId);

        if (feeCatalog is null)
        {
            throw new Exception("FeeCatalog not found");
        }

        var existingCatalog = await _context.FeeCatalogs
                                            .Where(fc => fc.Title.Trim() == updateFeeCatalogDto.Title.Trim() && fc.Id != FeeCatalogId && fc.SchoolId == feeCatalog.SchoolId)
                                            .FirstOrDefaultAsync();

        if (existingCatalog is not null) throw new Exception("Distance slab title is already in use. Please consider using a different title.");

        feeCatalog.Title = updateFeeCatalogDto.Title.Trim();
        feeCatalog.MinimumDistanceRange = updateFeeCatalogDto.MinimumDistanceRange;
        feeCatalog.MaximumDistanceRange = updateFeeCatalogDto.MaximumDistanceRange;
        feeCatalog.Fee = updateFeeCatalogDto.Fee;

        _context.FeeCatalogs.Update(feeCatalog);
        await _context.SaveChangesAsync();

        return feeCatalog;
    }
}
