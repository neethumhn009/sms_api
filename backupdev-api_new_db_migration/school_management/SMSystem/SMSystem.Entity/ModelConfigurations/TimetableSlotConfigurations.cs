using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelConfigurations;

public class TimetableSlotConfigurations: IEntityTypeConfiguration<TimetableSlot>
{
    public void Configure(EntityTypeBuilder<TimetableSlot> builder)
    {
        // Primary key
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        // Basic properties
        builder.Property(x => x.DayOfWeek)
            .IsRequired();

        // Map TimeOnly to SQL time and DateOnly to SQL date for providers that support them
        builder.Property(x => x.StartTime)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.EndTime)
            .HasColumnType("time")
            .IsRequired();

        builder.Property(x => x.Date)
            .HasColumnType("date")
            .IsRequired();

        // Teacher foreign key (optional)
        builder.Property(x => x.TeacherId)
            .HasMaxLength(450)
            .IsRequired(false);

        builder.HasOne(x => x.Teacher)
            .WithMany()
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        // Subject foreign key (optional)
        builder.HasOne(x => x.Subject)
            .WithMany()
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        // Class foreign key
        builder.HasOne<Timetable>()
            .WithMany()
            .HasForeignKey(x => x.TimetableId)
            .OnDelete(DeleteBehavior.Cascade);

        // Timetable relationship
        builder.HasOne(x => x.Timetable)
            .WithMany()
            .HasForeignKey(x => x.TimetableId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Class)
            .WithMany()
            .HasForeignKey(x => x.ClassId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Division)
            .WithMany()
            .HasForeignKey(x => x.DivisionId)
            .OnDelete(DeleteBehavior.Cascade);

        // TimetableId is required
        builder.Property(x => x.TimetableId)
            .IsRequired();

        // Useful index to find slots by timetable/date/starttime
        builder.HasIndex(x => new { x.TimetableId, x.Date, x.StartTime })
            .HasDatabaseName("IX_TimetableSlot_TimetableId_Date_StartTime");
    }
}