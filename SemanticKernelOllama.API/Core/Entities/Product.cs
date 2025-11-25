using System.Text.Json.Serialization;

namespace SemanticKernelOllama.API.Core.Entities
{
    public class Product
    {
        [JsonIgnore]
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Category { get; set; }
        public decimal Price { get; set; }
    }
}
