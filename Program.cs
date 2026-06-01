using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference( options =>
    {
        options.Title = "DotNetMirror Scalar CRUD API Reference";     
        options.WithTheme(ScalarTheme.Moon);
        options.WithClassicLayout();
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Configure Scalar with a specific theme

app.Run();
