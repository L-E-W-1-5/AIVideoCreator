using AIVideoCreator.Core.Videos;
using AIVideoCreator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using AIVideoCreator.Core.Abstractions;

namespace AIVideoCreator.Core.Services
{
    public class VideoGenerationOrchestrator
    {

        private readonly GenerationJobService _generationJobService;

        private readonly IGenerationJobQueue _generationJobQueue;


        public VideoGenerationOrchestrator(
            GenerationJobService generationJobService,
            IGenerationJobQueue generationJobQueue
            )
        {

            _generationJobService = generationJobService;

            _generationJobQueue = generationJobQueue;
        }


        public async Task<GenerationJob> StartGeneration(string title)
        {
            var job = await _generationJobService.CreateJob(title);

            await _generationJobQueue.QueueJobAsync(job.GenerationId);

            return job;
        }
    }
}
