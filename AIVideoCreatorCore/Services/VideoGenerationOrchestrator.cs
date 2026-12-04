using AIVideoCreator.Core.Videos;
using AIVideoCreator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Services
{
    public class VideoGenerationOrchestrator
    {

        private readonly GenerationJobService _generationJobService;

        private readonly GenerateVideoService _generateVideoService;

        public VideoGenerationOrchestrator(
            GenerationJobService generationJobService,
            GenerateVideoService generateVideoService
            )
        {

            _generationJobService = generationJobService;

            _generateVideoService = generateVideoService;
        }


        public GenerationJob StartGeneration(string title)
        {
            var job = _generationJobService.CreateJob(title);

            return job;
        }
    }
}
