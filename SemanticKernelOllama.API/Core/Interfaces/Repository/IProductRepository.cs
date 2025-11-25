using SemanticKernelOllama.API.Core.Entities;

namespace SemanticKernelOllama.API.Core.Interfaces.Repository
{
    public interface IProductRepository
    {
        Task Insert(Product entity);
        Task<IEnumerable<Product>> GetAll();
    }
}
