using Microsoft.EntityFrameworkCore;
using MyNewApp.Entities;


namespace MyNewApp.Context
{
    public class TaskDbContext : DbContext
    {
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }
        public DbSet<Entities.Task> Tasks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Entities.Task>()
                .Property(t => t.CreatedDate)
                .HasDefaultValueSql("NOW()");

            modelBuilder.Entity<Entities.Task>()
           .Property(t => t.Status)
           .HasConversion<string>();
        }

    }
}
