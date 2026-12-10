using AIVideoCreator.Core.Abstractions;
using AIVideoCreator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Services
{
    public class GenerationJobService
    {

        private readonly IGenerationJobRepository _repository;


        public GenerationJobService(
            IGenerationJobRepository repository
            )
        {
            _repository = repository;
        }


        public async Task<GenerationJob> CreateJob(string title)
        {

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException(
                    "A video title cannot be empty",
                    nameof(title)
                    );
            }

            var job = new GenerationJob
            {
                GenerationId = Guid.NewGuid(),
                Title = title,
                Status = GenerationStatus.Pending,
                Message = "Your video is waiting to be generated.",
                CreatedAt = DateTime.UtcNow,
            };


            await _repository.SaveAsync(job);

            return job;
        }


        public async Task<GenerationJob?> GetJobAsync(Guid generationId)
        {
            return await _repository.GetByIdAsync(generationId);
        }


        public async Task UpdateJobAsync(GenerationJob job)
        {
            await _repository.UpdateAsync(job);
        }
    }
}
