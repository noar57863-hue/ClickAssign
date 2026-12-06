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

            modelBuilder.Entity<SubstitutionRequest>()
                .Property(sr => sr.OfferedHourlyRate)
                .HasColumnType("decimal(10, 2)");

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
        }
    }
}