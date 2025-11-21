using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelConfigurations;

public class TeacherRequirementComfigurations: IEntityTypeConfiguration<TeacherRequirement>
{
    public void Configure(EntityTypeBuilder<TeacherRequirement> builder)
    {
        // Primary key
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.TeacherId)
            .HasMaxLength(450)
            .IsRequired();

        // Defaults
        builder.Property(x => x.RequiredPeriodsPerWeek)
            .HasDefaultValue(0);

        // Relationships
        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AcademicsStage)
            .WithMany()
            .HasForeignKey(x => x.AcademicStageId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Subject)
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Teacher)
            .WithMany()
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Class)
            .WithMany()
            .HasForeignKey(x => x.ClassId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Division)
            .WithMany()
            .HasForeignKey(x => x.DivisionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.School)
            .WithMany()
            .HasForeignKey(x => x.SchoolId)
            .OnDelete(DeleteBehavior.Restrict);

        // Ensure only one requirement exists per academic year/stage/subject/class/division
        builder.HasIndex(x => new { x.AcademicYearId, x.AcademicStageId, x.SubjectId, x.ClassId, x.DivisionId })
            .IsUnique();
    }
}