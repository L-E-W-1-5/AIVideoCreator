using Microsoft.Extensions.Hosting;
using AIVideoCreator.Core.Abstractions;

namespace AIVideoCreator.Infrastructure.Generation
{
    public class GenerationBackgroundWorker : BackgroundService
    {

        private readonly IGenerationJobQueue _generationJobQueue;


        public GenerationBackgroundWorker(
            IGenerationJobQueue generationJobQueue
            )
        {
            _generationJobQueue = generationJobQueue;
        }


        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            
            while (!stoppingToken.IsCancellationRequested)
            {
                Guid generationId = await _generationJobQueue.DequeueJobAsync(
                    stoppingToken
                    );
            })
        }
    }
}