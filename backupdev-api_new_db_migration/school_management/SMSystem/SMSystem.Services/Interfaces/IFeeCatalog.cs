using System;
using SMSystem.Entity.ModelDTO.FeeCatalogDTO;
using SMSystem.Entity.Models.TransportationModels;

namespace SMSystem.Services.Interfaces;

public interface IFeeCatalog
{
    Task<FeeCatalog> CreateFeeCatalogAsync(CreateFeeCatalogDto createFeeCatalogDto);
    Task<List<GetFeeCatalogDto>> GetFeeCatalogsAsync(int schoolId);
    Task<GetFeeCatalogDto> GetFeeCatalogDetailsAsync(int FeeCatalogId);
    Task<FeeCatalog> UpdateFeeCatalogAsync(int FeeCatalogId,UpdateFeeCatalogDto updateFeeCatalogDto);
    Task<string> DeleteFeeCatalogAsync(int FeeCatalogId);

}
