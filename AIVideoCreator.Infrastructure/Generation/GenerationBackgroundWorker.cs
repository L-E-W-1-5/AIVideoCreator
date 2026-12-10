using Microsoft.Extensions.Hosting;
using AIVideoCreator.Core.Abstractions;
using Microsoft.Extensions.DependencyInjection;
using AIVideoCreator.Core.Services;
using AIVideoCreator.Core.Videos;
using AIVideoCreator.Core.Models;

namespace AIVideoCreator.Infrastructure.Generation
{
    public class GenerationBackgroundWorker : BackgroundService
    {

        private readonly IGenerationJobQueue _generationJobQueue;

        private readonly IServiceScopeFactory _scopeFactory;


        public GenerationBackgroundWorker(
            IGenerationJobQueue generationJobQueue,
            IServiceScopeFactory scopeFactory
            )
        {
            _generationJobQueue = generationJobQueue;

            _scopeFactory = scopeFactory;
        }


        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            
            while (!stoppingToken.IsCancellationRequested)
            {
                Guid generationId = await _generationJobQueue.DequeueJobAsync(
                    stoppingToken
                    );

                using var scope = _scopeFactory.CreateScope();

                var jobService = scope.ServiceProvider.GetRequiredService<GenerationJobService>();

                var videoService = scope.ServiceProvider.GetRequiredService<GenerateVideoService>();

                var job = await jobService.GetJobAsync(generationId);

                if(job == null)
                {
                    continue;
                }

                job.Status = GenerationStatus.Processing;

                job.Message = "Your video is being generated.";

                await jobService.UpdateJobAsync(job);

                try
                {
                    string result = await videoService.GenerateAsync(job.Title, stoppingToken);

                    job.Status = GenerationStatus.Completed;

                    job.Message = result;
                
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    job.Status = GenerationStatus.Cancelled;

                    job.Message = "Video generation was cancelled because the application is shutting down.";
                }                                
                catch(Exception ex)
                {
                    job.Status = GenerationStatus.Failed;

                    job.Message = ex.Message;
                }              


                job.CompletedAt = DateTime.UtcNow;

                await jobService.UpdateJobAsync(job);
            }
        }
    }
}