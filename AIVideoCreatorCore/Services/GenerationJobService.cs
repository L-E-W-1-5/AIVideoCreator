using AIVideoCreator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Services
{
    public class GenerationJobService
    {

        public GenerationJob CreateJob(string title)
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

            return job;
        }
    }
}
