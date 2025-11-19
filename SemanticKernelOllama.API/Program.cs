using Microsoft.EntityFrameworkCore;
using OllamaSharp;
using SemanticKernelOllama.API.Infra.Repository.Persistence.Context;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped(_ => new OllamaApiClient("http://localhost:11434", "llama3.1:latest"));

builder.Services.AddDbContext<SemanticKernelOllamaDbContext>(options =>
                    options.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection"))
                );

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();