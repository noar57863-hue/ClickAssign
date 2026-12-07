using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class ClickAssignDbContext : DbContext
    {
        public ClickAssignDbContext(DbContextOptions<ClickAssignDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Manager> Managers => Set<Manager>();
        public DbSet<Teacher> Teachers => Set<Teacher>();
        public DbSet<TeacherDay> TeacherDays => Set<TeacherDay>();
        public DbSet<SchoolType> SchoolTypes => Set<SchoolType>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<School> Schools => Set<School>();
        public DbSet<LessonSchedule> LessonSchedules => Set<LessonSchedule>();
        public DbSet<SubstitutionRequest> SubstitutionRequests => Set<SubstitutionRequest>();
        public DbSet<TeacherSchoolType> TeacherSchoolTypes => Set<TeacherSchoolType>();
        public DbSet<TeacherSubject> TeacherSubjects => Set<TeacherSubject>();
        public DbSet<Match> Matches => Set<Match>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().UseTptMappingStrategy();

            modelBuilder.Entity<Teacher>()
                .Property(t => t.MinHourlyRate)
                .HasColumnType("decimal(10, 2)");

            modelBuilder.Entity<TeacherDay>()
                .HasOne(td => td.Teacher)
                .WithMany(t => t.TeacherDays)
                .HasForeignKey(td => td.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            // מורה לא יכולה לקבל אותו יום פעמיים
            modelBuilder.Entity<TeacherDay>()
                .HasIndex(td => new { td.TeacherId, td.DayOfWeek })
                .IsUnique();

            // שעת סיום אחרי שעת התחלה
            modelBuilder.Entity<TeacherDay>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_TeacherDays_Times",
                    "[EndTime] > [StartTime]"));

            modelBuilder.Entity<SubstitutionRequest>()
                .Property(sr => sr.OfferedHourlyRate)
                .HasColumnType("decimal(10, 2)");

            modelBuilder.Entity<SubstitutionRequest>()
                .Property(sr => sr.Status)
                .HasConversion<string>()
                .HasMaxLength(20);

            modelBuilder.Entity<SubstitutionRequest>()
                .HasOne(sr => sr.School)
                .WithMany(sc => sc.SubstitutionRequests)
                .HasForeignKey(sr => sr.SchoolId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SubstitutionRequest>()
                .HasOne(sr => sr.Subject)
                .WithMany()
                .HasForeignKey(sr => sr.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LessonSchedule>()
                .HasOne(ls => ls.SubstitutionRequest)
                .WithMany(sr => sr.LessonSchedules)
                .HasForeignKey(ls => ls.SubstitutionRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LessonSchedule>()
                .HasOne(ls => ls.ActualTeacher)
                .WithMany()
                .HasForeignKey(ls => ls.ActualTeacherId)
                .OnDelete(DeleteBehavior.SetNull);

            // דירוג 1 עד 5, ושעת סיום אחרי שעת התחלה
            modelBuilder.Entity<LessonSchedule>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_LessonSchedules_Rating",
                        "[SatisfactionRating] IS NULL OR ([SatisfactionRating] >= 1 AND [SatisfactionRating] <= 5)");
                    t.HasCheckConstraint(
                        "CK_LessonSchedules_Times",
                        "[EndTime] > [StartTime]");
                });

            modelBuilder.Entity<TeacherSchoolType>()
                .HasOne(tst => tst.Teacher)
                .WithMany()
                .HasForeignKey(tst => tst.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TeacherSchoolType>()
                .HasOne(tst => tst.SchoolType)
                .WithMany()
                .HasForeignKey(tst => tst.SchoolTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TeacherSubject>()
                .HasOne(ts => ts.Teacher)
                .WithMany()
                .HasForeignKey(ts => ts.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TeacherSubject>()
                .HasOne(ts => ts.Subject)
                .WithMany()
                .HasForeignKey(ts => ts.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // ----- Matches -----
            modelBuilder.Entity<Match>()
                .HasOne(m => m.SubstitutionRequest)
                .WithMany()
                .HasForeignKey(m => m.SubstitutionRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Match>()
                .HasOne(m => m.Teacher)
                .WithMany()
                .HasForeignKey(m => m.TeacherId)
                .OnDelete(DeleteBehavior.Cascade);

            // אותה מורה לא יכולה להופיע פעמיים באותה בקשה (מונע מיילים כפולים)
            modelBuilder.Entity<Match>()
                .HasIndex(m => new { m.SubstitutionRequestId, m.TeacherId })
                .IsUnique();

            modelBuilder.Entity<Match>()
                .Property(m => m.TeacherResponse)
                .HasConversion<string>()
                .HasMaxLength(20);

            // ציון בין 0 ל-100
            modelBuilder.Entity<Match>()
                .ToTable(t => t.HasCheckConstraint(
                    "CK_Matches_Score",
                    "[Score] >= 0 AND [Score] <= 100"));
        }
    }
}