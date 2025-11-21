using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelConfigurations;

public class TimetableConfiguration: IEntityTypeConfiguration<Timetable>
{
    public void Configure(EntityTypeBuilder<Timetable> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        // AcademicYear is optional
        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        // AcademicStage is required
        builder.HasOne(x => x.AcademicStage)
            .WithMany()
            .HasForeignKey(x => x.AcademicStageId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        builder.HasOne(x=>x.School)
            .WithMany()
            .HasForeignKey(x=>x.SchoolId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        // Genes: one timetable has many genes
        builder.HasMany(x => x.Genes)
            .WithOne(g => g.Timetable)
            .HasForeignKey(g => g.TimetableId)
            .OnDelete(DeleteBehavior.Cascade);

        // Store enum as int and set default
        builder.Property(x => x.TimeTableType)
            .HasDefaultValue(TimeTableTypes.Manual)
            .IsRequired();

        builder.Property(x => x.Version)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasDefaultValue(TimetableStatus.Draft);

        builder.Property(x => x.Configuration)
            .HasMaxLength(4000)
            .IsRequired();

        // Optional: add indexes for lookup by academic stage/year/version
        builder.HasIndex(x => new { x.AcademicStageId, x.AcademicYearId });
    }
}