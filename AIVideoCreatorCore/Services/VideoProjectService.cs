using AIVideoCreator.Core.Abstractions;
using AIVideoCreator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Services
{
    public class VideoProjectService
    {

        private readonly IVideoProjectRepository _videoProjectRepository;

        public VideoProjectService(IVideoProjectRepository videoProjectRepository)
        {
            _videoProjectRepository = videoProjectRepository;
        }


        public async Task<VideoProject> CreateProjectAsync(
            Guid generationId,
            VideoCreationRequest request)
        {

            var project = new VideoProject
            {
                GenerationId = generationId,
                Title = request.Title,
                Topic = request.Topic,
                Description = request.Description,
                Duration = request.Duration,
                VisualStyle = request.VisualStyle,
                NarrationLanguage = request.NarrationLanguage,
                NarrationVoice = request.NarrationVoice
            };

            await _videoProjectRepository.SaveAsync(project);

            return project;
        }


        public async Task<VideoProject?> GetProjectAsync(Guid generationId)
        {

            return await _videoProjectRepository.GetByIdAsync(generationId); 
        }
    }
}
