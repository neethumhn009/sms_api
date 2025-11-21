using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SMSystem.Entity.Models;

namespace SMSystem.Entity.ModelConfigurations;

public class TimetableMasterConfiguration: IEntityTypeConfiguration<TimetableMaster>
{
    public void Configure(EntityTypeBuilder<TimetableMaster> builder)
    {
        // Primary key
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        // Class (required)
        builder.HasOne(x => x.Class)
            .WithMany()
            .HasForeignKey(x => x.ClassId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        // Division (required)
        builder.HasOne(x => x.Division)
            .WithMany()
            .HasForeignKey(x => x.DivisionId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        // Timetable (required)
        builder.HasOne(x => x.Timetable)
            .WithMany(x => x.TimetableMasters)
            .HasForeignKey(x => x.TimetableId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired();

        // Date mapping
        builder.Property(x => x.Date)
            .HasColumnType("date")
            .IsRequired();

        // Period subject and teacher optional FKs -> set null on delete
        // Subjects (nullable int FK)
        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.Period1SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.Period2SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.Period3SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.Period4SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.Period5SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.Period6SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.Period7SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.Period8SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.Period9SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Subject>()
            .WithMany()
            .HasForeignKey(x => x.Period10SubjectId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        // Teachers (nullable string FK)
        builder.HasOne<Teacher>()
            .WithMany()
            .HasForeignKey(x => x.Period1TeacherId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Teacher>()
            .WithMany()
            .HasForeignKey(x => x.Period2TeacherId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Teacher>()
            .WithMany()
            .HasForeignKey(x => x.Period3TeacherId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Teacher>()
            .WithMany()
            .HasForeignKey(x => x.Period4TeacherId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Teacher>()
            .WithMany()
            .HasForeignKey(x => x.Period5TeacherId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Teacher>()
            .WithMany()
            .HasForeignKey(x => x.Period6TeacherId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Teacher>()
            .WithMany()
            .HasForeignKey(x => x.Period7TeacherId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Teacher>()
            .WithMany()
            .HasForeignKey(x => x.Period8TeacherId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Teacher>()
            .WithMany()
            .HasForeignKey(x => x.Period9TeacherId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.HasOne<Teacher>()
            .WithMany()
            .HasForeignKey(x => x.Period10TeacherId)
            .OnDelete(DeleteBehavior.ClientSetNull)
            .IsRequired(false);

        builder.Property(x => x.DayOfWeek)
            .IsRequired();

        // Indexes for common queries
        builder.HasIndex(x => new { x.ClassId, x.DivisionId, TimeTableId = x.TimetableId, x.Date })
            .HasDatabaseName("IX_TimetableMaster_Class_Division_Timetable_Date");
    }
}