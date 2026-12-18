using AIVideoCreator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Abstractions
{
    public interface IVideoProjectRepository
    {
        Task SaveAsync(VideoProject project);

        Task<VideoProject?> GetByIdAsync(Guid generationId);
    }
}
