using AIVideoCreator.Core.Abstractions;
using AIVideoCreator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Infrastructure.Persistence
{
    public class VideoProjectRepository : IVideoProjectRepository
    {
        private readonly GenerationDbContext _context;


        public VideoProjectRepository(GenerationDbContext context)
        {
            _context = context;
        }


        public async Task SaveAsync(VideoProject project)
        {
            await _context.VideoProjects.AddAsync(project);

            await _context.SaveChangesAsync();
        }

        
        public async Task<VideoProject?> GetByIdAsync(Guid generationId)
        {
            return await _context.VideoProjects.FindAsync(generationId);
        }
    }
}
