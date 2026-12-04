using AIVideoCreator.API.Models;
using AIVideoCreator.Core.Videos;
using AIVideoCreator.Infrastructure.Videos;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();

builder.Services.AddTransient<IVideoGenerator, DemoVideoGenerator>();

builder.Services.AddTransient<GenerateVideoService>();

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
    GenerateVideoService generateVideoService,
    CancellationToken cancellationToken
    ) =>
{

    try
    {

        var result = await generateVideoService.GenerateAsync(
            request.Title,
            cancellationToken
            );

        return Results.Ok(new GenerateVideoResponse
        {
            GenerationId = Guid.NewGuid(),
            Status = "Completed.",
            Message = result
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


app.Run();


