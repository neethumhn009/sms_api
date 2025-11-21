using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelConfigurations;

public class TimeTableMasterSubjectCombinationClassesConfiguration: IEntityTypeConfiguration<TimeTableMasterSubjectCombinationClass>
{
    public void Configure(EntityTypeBuilder<TimeTableMasterSubjectCombinationClass> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        
        builder.HasOne(x => x.Division)
            .WithMany()
            .HasForeignKey(x => x.DivisionId)
            .IsRequired(false);

        builder.HasOne(x => x.Class)
            .WithMany()
            .HasForeignKey(x => x.ClassId);
        
        builder.HasOne(x=>x.TimetableMasterSubjectCombination)
            .WithMany(x=>x.Classes)
            .HasForeignKey(x=>x.TimeTableMasterSubjectCombinationId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasIndex(x => new { x.DivisionId, x.ClassId, x.TimeTableMasterSubjectCombinationId })
            .IsUnique();
    }
}
