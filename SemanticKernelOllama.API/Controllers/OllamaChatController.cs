using Microsoft.AspNetCore.Mvc;
using OllamaSharp;
using SemanticKernelOllama.API.Models;
using System.Text;
using System.Text.Json;

namespace SemanticKernelOllama.API.Controllers
{
    [ApiController]
    [Route("ollama-chat")]
    public class OllamaChatController(OllamaApiClient client) : ControllerBase
    {
        [HttpPost("syncronous")]
        public async Task<IActionResult> Send([FromBody] SendRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Prompt))
                return BadRequest(new { Message = "Prompt must have value." });

            var chat = new Chat(client);
            var sb = new StringBuilder();
            await foreach (string chunk in chat.SendAsync(request.Prompt, cancellationToken))
                sb.Append(chunk);

            return Ok(new SendResponse(new(sb.ToString())));
        }

        [HttpPost("live")]
        public async Task Sse([FromBody] SendRequest request, CancellationToken ct)
        {
            Response.Headers.Append("Content-Type", "text/event-stream");
            Response.Headers.Append("Cache-Control", "no-cache");
            Response.Headers.Append("Connection", "keep-alive");

            var chat = new Chat(client);

            await foreach (var chunk in chat.SendAsync(request.Prompt!, ct))
            {
                var bytes = BuildResponseBodyAsBytes(chunk);
                await Response.Body.WriteAsync(bytes, 0, bytes.Length, ct);
                await Response.Body.FlushAsync(ct);

                if (ct.IsCancellationRequested) break;
            }
        }

        private byte[] BuildResponseBodyAsBytes(string chunk)
        {
            var response = new SendResponse(new(chunk));
            var json = JsonSerializer.Serialize(response);
            var sse = $"data: {json}\n\n";
            return Encoding.UTF8.GetBytes(sse);
        }
    }
}
