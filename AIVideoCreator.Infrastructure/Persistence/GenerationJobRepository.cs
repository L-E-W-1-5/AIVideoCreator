using AIVideoCreator.Core.Abstractions;
using AIVideoCreator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Infrastructure.Persistence
{
    public class GenerationJobRepository : IGenerationJobRepository
    {

        private readonly GenerationDbContext _context;


        public GenerationJobRepository(GenerationDbContext context)
        {
            _context = context;
        }


        public async Task SaveAsync(GenerationJob job)
        {

            await _context.GenerationJobs.AddAsync(job);

            await _context.SaveChangesAsync();
        }

        public async Task<GenerationJob?> GetByIdAsync(Guid generationId)
        {

            return await _context.GenerationJobs.FindAsync(generationId);
        }

        public async Task UpdateAsync(GenerationJob job)
        {

            _context.GenerationJobs.Update(job);

            await _context.SaveChangesAsync();
        }
    }
}
