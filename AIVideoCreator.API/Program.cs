using AIVideoCreator.API.Models;
using AIVideoCreator.Core.Services;
using AIVideoCreator.Core.Videos;
using AIVideoCreator.Infrastructure;
using AIVideoCreator.Infrastructure.Videos;


var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

builder.Services.AddProblemDetails();

builder.Services.AddInfrastructure(connectionString!);

builder.Services.AddScoped<GenerationJobService>();

builder.Services.AddTransient<GenerateVideoService>();

builder.Services.AddScoped<VideoGenerationOrchestrator>();

builder.Services.AddTransient<IVideoGenerator, DemoVideoGenerator>();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapPost("/api/videos", async (
    GenerateVideoRequest request,
    VideoGenerationOrchestrator orchestrator
    ) =>
{

    try
    {

        var result = await orchestrator.StartGeneration(request.Title);

        return Results.Ok(new GenerateVideoResponse
        {
            GenerationId = result.GenerationId,
            Status = result.Status.ToString(),
            Message = result.Message
        });

    }
    catch (ArgumentException ex)
    {

        return Results.Problem(
            detail: ex.Message,
            statusCode: StatusCodes.Status400BadRequest,
            title: "Invalid Request."
            );
    }

});


app.MapGet("api/videos/{generationId:guid}", async (
    Guid generationId,
    GenerationJobService jobService
    ) =>
{
   
    var job = await jobService.GetJobAsync(generationId);

    if (job == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(new GenerateVideoResponse
    {
        GenerationId = job.GenerationId,
        Status = job.Status.ToString(),
        Message = job.Message
    });
  
});


app.Run();


