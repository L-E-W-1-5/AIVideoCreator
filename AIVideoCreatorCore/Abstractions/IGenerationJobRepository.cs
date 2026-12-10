using System;
using System.Collections.Generic;
using System.Text;
using AIVideoCreator.Core.Models;

namespace AIVideoCreator.Core.Abstractions
{
    public interface IGenerationJobRepository
    {
        Task SaveAsync(GenerationJob job);

        Task<GenerationJob?> GetByIdAsync(Guid generationId);

        Task UpdateAsync(GenerationJob job);
    }
}
