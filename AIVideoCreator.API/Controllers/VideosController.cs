using AIVideoCreator.API.Models;
using AIVideoCreator.Contracts;
using AIVideoCreator.Core.Services;
using Microsoft.AspNetCore.Mvc;
using AIVideoCreator.Core.Models;
using Microsoft.Extensions.Logging;

namespace AIVideoCreator.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideosController : ControllerBase
    {

        private readonly ILogger<VideosController> _logger;


        public VideosController(ILogger<VideosController> logger)
        {
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> GenerateScript(
            GenerateScriptRequest request,
            VideoGenerationOrchestrator orchestrator
            )
        {

            _logger.LogInformation(
                "Recieved generation request for project: {Title}.",
                request.Title
                );

            try
            {
                var videoRequest = new VideoCreationRequest
                {
                    Title = request.Title,
                    Topic = request.Topic,
                    Description = request.Description,
                    Duration = request.Duration,
                    VisualStyle = request.VisualStyle,
                    NarrationLanguage = request.NarrationLanguage,
                    NarrationVoice = request.NarrationVoice
                };


                var result = await orchestrator.StartGeneration(videoRequest);

                _logger.LogInformation(
                    "Generation request succeeded. Generation ID: {GenerationId}.",
                    result.GenerationId
                    );

                return Ok(new GenerateVideoResponse
                {
                    GenerationId = result.GenerationId,
                    Status = result.Status.ToString(),
                    Message = result.Message
                });

            }
            catch (ArgumentException ex)
            {

                _logger.LogWarning(
                    ex,
                    "Generation request failed for project: {Title}.",
                    request.Title
                    );

                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Invalid Request."
                    );
            }
        }


        [HttpGet("{generationId:guid}")]
        public async Task<IActionResult> GetGenerationStatus(
            Guid generationId,
            GenerationJobService jobService)
        {

            _logger.LogInformation(
                "Retrieving generation status for {GenerationId}.",
                generationId
                );

            var job = await jobService.GetJobAsync(generationId);

            if (job == null)
            {
                _logger.LogWarning(
                    "Generation job {GenerationId} was not found in the database.",
                    generationId
                    );

                return NotFound();
            }

            return Ok(new GenerateVideoResponse
            {
                GenerationId = job.GenerationId,
                Status = job.Status.ToString(),
                Message = job.Message
            });
        }
    }
}
