using AIVideoCreator.Core.Videos;
using AIVideoCreator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using AIVideoCreator.Core.Abstractions;
using Microsoft.Extensions.Logging;

namespace AIVideoCreator.Core.Services
{
    public class VideoGenerationOrchestrator
    {

        private readonly GenerationJobService _generationJobService;

        private readonly VideoProjectService _videoProjectService;

        private readonly IGenerationJobQueue _generationJobQueue;

        private readonly ILogger<VideoGenerationOrchestrator> _logger;


        public VideoGenerationOrchestrator(
            GenerationJobService generationJobService,
            VideoProjectService videoProjectService,
            IGenerationJobQueue generationJobQueue,
            ILogger<VideoGenerationOrchestrator> logger
            )
        {

            _generationJobService = generationJobService;

            _videoProjectService = videoProjectService;

            _generationJobQueue = generationJobQueue;

            _logger = logger;
        }


        public async Task<GenerationJob> StartGeneration(VideoCreationRequest request)
        {
            _logger.LogInformation(
                "Creating generation job for project {Title}.",
                request.Title
                );

            var job = await _generationJobService.CreateJob(request.Title);

            _logger.LogInformation(
                "Generation job: {Title}, created with ID {GenerationId}.",
                job.Title,
                job.GenerationId
                );

            await _videoProjectService.CreateProjectAsync(job.GenerationId, request);

            _logger.LogInformation(
                "Video project {GenerationId} saved to database.",
                job.GenerationId
                );

            await _generationJobQueue.QueueJobAsync(job.GenerationId);

            _logger.LogInformation(
                "Generation job {GenerationId} added to the queue.",
                job.GenerationId
                );

            return job;
        }
    }
}
