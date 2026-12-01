using AIVideoCreator.API.Models;
using AIVideoCreator.Core.Videos;
using AIVideoCreator.Infrastructure.Videos;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTransient<IVideoGenerator,DemoVideoGenerator>();

builder.Services.AddTransient<GenerateVideoService>();

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();


app.MapPost("/api/videos", (
    GenerateVideoRequest request, 
    GenerateVideoService generateVideoService) =>
{
    try
    {

        var result = generateVideoService.Generate(request.Title);

        return Results.Ok(new
        {
            Message = result
        });

    }
    catch (ArgumentException ex)
    {

        return Results.BadRequest(new
        {
            Message = ex.Message
        });
    }

});


app.Run();


