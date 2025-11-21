using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelConfigurations;

/// <summary>
/// Provides the configuration details for the <see cref="ModelBase"/> entity.
/// Responsible for configuring default values and behaviors for the <see cref="ModelBase"/> properties when mapping to a database schema.
/// </summary>
public class ModelBaseConfiguration<TEntity>: IEntityTypeConfiguration<TEntity> where TEntity : ModelBase
{
    public void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.Property(p => p.CreatedAt)
            .HasDefaultValue(null)
            .IsRequired(false);
        
        builder.Property(p => p.UpdatedAt)
            .HasDefaultValue(null)
            .IsRequired(false);
        
        builder.Property(p => p.DeletedAt)
            .HasDefaultValue(null)
            .IsRequired(false);

        builder.Ignore(p => p.IsDeleted);
    }
}
