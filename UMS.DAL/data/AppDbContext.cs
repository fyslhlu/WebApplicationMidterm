using Microsoft.EntityFrameworkCore;

namespace UMS.DAL.data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        { }
        public DbSet<UMS.DAL.models.Student> Students { get; set; }
        public DbSet<UMS.DAL.models.Course> Courses { get; set; }
        public DbSet<UMS.DAL.models.Registration> Registrations { get; set; }
        public DbSet<UMS.DAL.models.semester> Semesters { get; set; }

    }
}
