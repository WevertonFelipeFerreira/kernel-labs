using Microsoft.EntityFrameworkCore;
using SemanticKernelOllama.API.Core.Entities;
using System.Reflection;

namespace SemanticKernelOllama.API.Infra.Repository.Persistence.Context
{
    public class SemanticKernelOllamaDbContext : DbContext
    {
        public SemanticKernelOllamaDbContext(DbContextOptions<SemanticKernelOllamaDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        public DbSet<Product> Products { get; set; } = null!;
    }
}
