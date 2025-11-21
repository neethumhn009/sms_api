using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelConfigurations;

public class TimeTableMasterSubjectCombinationConfiguration: IEntityTypeConfiguration<TimetableMasterSubjectCombination>
{
    public void Configure(EntityTypeBuilder<TimetableMasterSubjectCombination> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasOne(x=>x.School)
            .WithMany()
            .HasForeignKey(x=>x.SchoolId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(x => x.Subject1)
            .WithMany()
            .HasForeignKey(x => x.Subject1Id)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(x => x.Subject2)
            .WithMany()
            .HasForeignKey(x => x.Subject2Id)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(x => x.AcademicYear)
            .WithMany()
            .HasForeignKey(x => x.AcademicYearId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.SchoolId, x.Subject1Id, x.Subject2Id })
            .IsUnique();
    }
}
