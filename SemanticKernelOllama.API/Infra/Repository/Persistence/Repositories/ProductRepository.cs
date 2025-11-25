using Microsoft.EntityFrameworkCore;
using SemanticKernelOllama.API.Core.Entities;
using SemanticKernelOllama.API.Core.Interfaces.Repository;
using SemanticKernelOllama.API.Infra.Repository.Persistence.Context;

namespace SemanticKernelOllama.API.Infra.Repository.Persistence.Repositories
{
    public class ProductRepository(SemanticKernelOllamaDbContext context) : IProductRepository
    {
        public async Task<IEnumerable<Product>> GetAll()
            => await context.Products.ToListAsync();

        public async Task Insert(Product entity)
        {
            await context.Products.AddAsync(entity);
            await context.SaveChangesAsync();
        }
    }
}