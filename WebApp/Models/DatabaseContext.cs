using Microsoft.EntityFrameworkCore;

namespace WebApp.Models
{
    public class DatabaseContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserMapping());
            base.OnModelCreating(modelBuilder);
        }

        public static DatabaseContext Create(DbContextOptions<DatabaseContext> options)
        {
            return new DatabaseContext(options);
        }
    }
}
