using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelConfigurations;

/// <summary>
/// Provides the configuration details for the <see cref="TimeTableMasterSubjectSplit"/> entity.
/// Responsible for configuring default values and behaviors for the <see cref="TimeTableMasterSubjectSplit"/> properties when mapping to a database schema.
/// </summary>
public class TimeTableMasterSubjectSplitConfiguration: IEntityTypeConfiguration<TimeTableMasterSubjectSplit>
{
    public void Configure(EntityTypeBuilder<TimeTableMasterSubjectSplit> builder)
    {
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.Id).ValueGeneratedOnAdd();
        
        builder.Property(p => p.AcademicStageId)
            .IsRequired();
        
        builder.Property(p => p.StreamId)
            .IsRequired(false);
        
        builder.Property(p => p.Subject1Id)
            .IsRequired();

        builder.Property(p => p.Subject2Id)
            .IsRequired();
        
        builder.Property(p=>p.Subject3Id)
            .IsRequired(false);
        
        builder.Property(p=>p.ClassId)
            .IsRequired();
        
        builder.Property(p=>p.SchoolId)
            .IsRequired();
        
        builder.HasOne(p=>p.AcademicsStage)
            .WithMany()
            .HasForeignKey(p=>p.AcademicStageId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(p=>p.Stream)
            .WithMany()
            .HasForeignKey(p=>p.StreamId)
            .OnDelete(DeleteBehavior.ClientCascade)
            .IsRequired(false);
        
        builder.HasOne(p=>p.Subject1)
            .WithMany()
            .HasForeignKey(p=>p.Subject1Id)
            .OnDelete(DeleteBehavior.ClientCascade);
        
        builder.HasOne(p=>p.Subject2)
            .WithMany()
            .HasForeignKey(p=>p.Subject2Id)
            .OnDelete(DeleteBehavior.ClientCascade);
        
        builder.HasOne(p=>p.Subject3)
            .WithMany()
            .HasForeignKey(p=>p.Subject3Id)
            .OnDelete(DeleteBehavior.ClientCascade)
            .IsRequired(false);
        
        builder.HasOne(p=>p.Class)
            .WithMany()
            .HasForeignKey(p=>p.ClassId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(p=>p.School)
            .WithMany()
            .HasForeignKey(p=>p.SchoolId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(p => p.AcademicYear)
            .WithMany()
            .HasForeignKey(p => p.AcademicYearId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
