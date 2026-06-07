using Microsoft.EntityFrameworkCore;
using RulesEngine.Core.Entities;

namespace RulesEngine.Api.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<WorkflowDefinition> Workflows => Set<WorkflowDefinition>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<WorkflowDefinition>(e =>
            {
                e.HasKey(x => x.Id);
                e.HasIndex(x => x.Name).IsUnique();
                e.Property(x => x.Name).IsRequired().HasMaxLength(100);
                e.Property(x => x.WorkflowJson).IsRequired();
            });
        }
    }
}