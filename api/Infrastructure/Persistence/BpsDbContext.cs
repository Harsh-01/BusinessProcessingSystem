using System.Data.Entity;
using Bps.Api.Domain.Entities;

namespace Bps.Api.Infrastructure.Persistence
{
    public class BpsDbContext : DbContext
    {
        public BpsDbContext() : base("name=BpsDb")
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TaskItem>().ToTable("tasks").HasKey(task => task.Id);
            modelBuilder.Entity<TaskItem>().Property(task => task.Id)
                .HasColumnName("id")
                .HasDatabaseGeneratedOption(System.ComponentModel.DataAnnotations.Schema.DatabaseGeneratedOption.Identity);
            modelBuilder.Entity<TaskItem>().Property(task => task.Title)
                .HasColumnName("title").HasMaxLength(200).IsRequired();
            modelBuilder.Entity<TaskItem>().Property(task => task.Description).HasColumnName("description");
            modelBuilder.Entity<TaskItem>().Property(task => task.IsComplete).HasColumnName("is_complete");
            modelBuilder.Entity<TaskItem>().Property(task => task.CreatedAt).HasColumnName("created_at");
            base.OnModelCreating(modelBuilder);
        }
    }
}