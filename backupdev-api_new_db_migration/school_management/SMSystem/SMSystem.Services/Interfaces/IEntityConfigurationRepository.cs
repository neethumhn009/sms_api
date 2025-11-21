using SMSystem.Entity.Common;
using SMSystem.Entity.ModelDTO.GlobalSettingsDTO;
using SMSystem.Entity.Models;
using SMSystem.Entity.Models.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMSystem.Services.Interfaces
{
    public interface IEntityConfigurationRepository
    {
        Task<List<EntityConfiguration>> GetAllAsync();
        Task<EntityConfiguration?> GetByIdAsync(int id);
        Task<EntityConfiguration?> GetByEntityTypeAsync(EntityTypeEnum entityType);
        Task<EntityConfiguration> CreateAsync(EntityConfiguration entity);
        Task<EntityConfiguration> UpdateAsync(EntityConfiguration entity);
        Task DeleteAsync(EntityConfiguration entity);
        Task<(string Prefix, string Number)> GenerateCodeAsync(EntityTypeEnum entityType, CancellationToken cancellationToken = default);

        Task<ApiResult<string>> DataMigrationAsync(DataMigratonStatusRequest request, CancellationToken cancellationToken);
        Task<ApiResult<string>> GetDataMigrationCurrentStatusAsync(CancellationToken cancellationToken);
        

    }
}