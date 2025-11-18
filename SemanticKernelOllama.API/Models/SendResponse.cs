namespace SemanticKernelOllama.API.Models
{
    public record SendResponse(DataResponse data);
    public record DataResponse(string text);
}
