using Microsoft.AspNetCore.Mvc;
using SemanticKernelOllama.API.Core.Entities;
using SemanticKernelOllama.API.Core.Interfaces.Repository;

namespace SemanticKernelOllama.API.Controllers
{
    [ApiController]
    [Route("products")]
    public class ProductController(IProductRepository repo) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Product entity)
        {
            await repo.Insert(entity);
            return Created(nameof(GetAll), entity);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await repo.GetAll());
    }
}
