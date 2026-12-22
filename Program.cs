using ApiClaudeCode.Application;
using ApiClaudeCode.Data;
using ApiClaudeCode.Endpoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddData(builder.Configuration);
builder.Services.AddErrorHandling();
builder.Services.AddOpenApi();

var app = builder.Build();

await app.Services.EnsureDatabaseCreatedAsync();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "ApiClaudeCode API V1");
    });
}

app.MapProdutoEndpoints();

await app.RunAsync();
