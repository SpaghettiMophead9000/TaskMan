using Microsoft.EntityFrameworkCore;
using TaskMan.Shared.Models;
using Task = TaskMan.Shared.Models.Task;

namespace TaskMan.Server.Data;

public class TaskManDbContext : DbContext
{
    public TaskManDbContext(DbContextOptions<TaskManDbContext> options)
        : base(options)
    {
    }
    
    public DbSet<Task> Tasks { get; set; }
    
       protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    "Data Source = (localdb)\\MSSQLLocalDB; Initial Catalog = TaskManDb");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder
                .Entity<Task>().HasData(new Task
                    {
                        Id = 1,
                        DueDate = DateTime.Now,
                        Status = Status.New,
                        Title = "Launch Awesome App"
                    },
                    new Task
                    {
                        Id = 2,
                        DueDate = DateTime.Now.AddDays(7),
                        Status = Status.New,
                        Title = "Create Unit Tests"
                    }
                );
        }
}