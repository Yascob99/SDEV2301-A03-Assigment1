using Microsoft.EntityFrameworkCore;
using DBApp.Models;

namespace DBApp
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();

        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

        //map the datastore entity to our application class (entity)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //it is recommended that the call to the base (DbContext) OnModelCreating
            //  be retained in your override incase there are alternations
            //  to the DbContext class in the future that could cause concerns
            //  if they are not done
            base.OnModelCreating(modelBuilder);

            //then do user custom work
            //describing your table attributes is optional
            modelBuilder.Entity<Student>(entity =>
            {
                //map
                entity.HasKey(e => e.Id);

                entity.Property(e => e.FullName)
                      .IsRequired()
                      .HasMaxLength(100);

                entity.Property(e => e.EnrollmentDate)
                    .IsRequired();
                
            });

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Code);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Credits)
                    .IsRequired();
            });

            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.StudentId);
                entity.HasKey(e => e.CourseId);

            });
        }
    }
}
