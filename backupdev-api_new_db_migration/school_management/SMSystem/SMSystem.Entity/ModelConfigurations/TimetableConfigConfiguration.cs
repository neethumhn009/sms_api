using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelConfigurations;

public class TimetableConfigConfiguration: IEntityTypeConfiguration<TimetableConfig>
{
    public void Configure(EntityTypeBuilder<TimetableConfig> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.DataValue)
            .HasMaxLength(5000)
            .IsRequired();

        builder.HasOne(x => x.School)
            .WithMany()
            .HasForeignKey(x => x.SchoolId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AcademicsStage)
            .WithMany()
            .HasForeignKey(x => x.AcademicStageId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}