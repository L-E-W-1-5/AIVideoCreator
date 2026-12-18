using Microsoft.Extensions.Hosting;
using AIVideoCreator.Core.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using AIVideoCreator.Core.Services;
using AIVideoCreator.Core.Videos;
using AIVideoCreator.Core.Models;
using Microsoft.Extensions.Logging;

namespace AIVideoCreator.Infrastructure.Generation
{
    public class GenerationBackgroundWorker : BackgroundService
    {

        private readonly IGenerationJobQueue _generationJobQueue;

        private readonly IServiceScopeFactory _scopeFactory;

        private readonly ILogger<GenerationBackgroundWorker> _logger;


        public GenerationBackgroundWorker(
            IGenerationJobQueue generationJobQueue,
            IServiceScopeFactory scopeFactory,
            ILogger<GenerationBackgroundWorker> logger
            )
        {
            _generationJobQueue = generationJobQueue;

            _scopeFactory = scopeFactory;

            _logger = logger;
        }


        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            
            while (!stoppingToken.IsCancellationRequested)
            {
                Guid generationId = await _generationJobQueue.DequeueJobAsync(stoppingToken);

                _logger.LogInformation(
                    "Generation job {GenerationId} dequeued.",
                    generationId
                    );

                using var scope = _scopeFactory.CreateScope();

                var jobService = scope.ServiceProvider.GetRequiredService<GenerationJobService>();

                var videoProjectService = scope.ServiceProvider.GetRequiredService<VideoProjectService>();

                var videoService = scope.ServiceProvider.GetRequiredService<GenerateVideoService>();

                var job = await jobService.GetJobAsync(generationId);

                if(job == null)
                {
                    _logger.LogWarning(
                        "Generation job {GenerationId} could not be found.",
                        generationId
                        );

                    continue;
                }

                var videoProject = await videoProjectService.GetProjectAsync(generationId);

                if(videoProject == null)
                {
                    _logger.LogError(
                        "Video project for generation {GenerationId} could not be found.",
                        generationId
                        );

                    job.Status = GenerationStatus.Failed;

                    job.Message = "Could not find project project in the database.";

                    job.CompletedAt = DateTime.UtcNow;

                    await jobService.UpdateJobAsync(job);

                    continue;
                }

                job.Status = GenerationStatus.Processing;

                job.Message = "Your video is being generated.";

                await jobService.UpdateJobAsync(job);

                try
                {
                    string result = await videoService.GenerateAsync(videoProject, stoppingToken);

                    job.Status = GenerationStatus.Completed;

                    job.Message = result;

                    _logger.LogInformation(
                        "Video generation completed for project {Generation Id}.",
                        generationId
                        );
                    
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    job.Status = GenerationStatus.Cancelled;

                    job.Message = "Video generation was cancelled because the application is shutting down.";

                }                                
                catch(Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Video generation failes for project {GenerationId}.",
                        generationId
                        );

                    job.Status = GenerationStatus.Failed;

                    job.Message = ex.Message;

                }              

                job.CompletedAt = DateTime.UtcNow;

                await jobService.UpdateJobAsync(job);
            }
        }
    }
}