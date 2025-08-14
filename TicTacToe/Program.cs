using Microsoft.OpenApi.Models;
using System.Reflection;
using TicTacToe.DI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.ConfigureServices();

builder.Services.AddSwaggerGen(swagger =>
{
    swagger.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "TicTacToe",
        Description = "API for TicTacToe game",
        Contact = new OpenApiContact
        {
            Name = "kristieh",
            Email = "kristieh@student.21-school.com",
            Url = new Uri("https://t.me/klasster13")
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    swagger.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "TicTacToeAPI");
    c.RoutePrefix = "swagger"; // /swagger/index.html
});

//app.UseHttpsRedirection();
app.UseRouting();

app.UseStaticFiles();
app.MapFallbackToFile("index.html"); // index.html

app.MapControllers();

app.Run();