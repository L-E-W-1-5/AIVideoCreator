using AIVideoCreator.API.Models;
using AIVideoCreator.Core.Services;
using AIVideoCreator.Core.Videos;
using AIVideoCreator.Infrastructure;
using AIVideoCreator.Infrastructure.Videos;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddControllers();

builder.Services.AddProblemDetails();

builder.Services.AddInfrastructure(connectionString!);

builder.Services.AddScoped<GenerationJobService>();

builder.Services.AddScoped<VideoProjectService>();

builder.Services.AddScoped<VideoGenerationOrchestrator>();

builder.Services.AddTransient<GenerateVideoService>();

builder.Services.AddTransient<IVideoGenerator, DemoVideoGenerator>(); 

builder.Services.AddOpenApi(); 

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();


