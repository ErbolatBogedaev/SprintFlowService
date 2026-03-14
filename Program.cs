using System.Reflection;
using Microsoft.OpenApi.Models;
using SprintFlowService.Application.Services;
using SprintFlowService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SprintFlow Task API",
        Version = "v1",
        Description = "Custom task tracking microservice for sprint planning, bug reporting and feature requests."
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.DocumentTitle = "SprintFlow API Docs";
    options.InjectStylesheet("/swagger/custom.css");
    options.InjectJavascript("/swagger/custom.js");
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "SprintFlow Task API v1");
    options.RoutePrefix = "swagger";
    options.DisplayRequestDuration();
});

app.UseStaticFiles();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
