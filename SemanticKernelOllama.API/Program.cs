using Microsoft.EntityFrameworkCore;
using OllamaSharp;
using SemanticKernelOllama.API.Core.Interfaces.Repository;
using SemanticKernelOllama.API.Infra.Repository.Persistence.Context;
using SemanticKernelOllama.API.Infra.Repository.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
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