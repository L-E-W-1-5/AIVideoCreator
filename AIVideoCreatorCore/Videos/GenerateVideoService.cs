using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;
using AIVideoCreator.Core.Models;
using Microsoft.Extensions.Logging;

namespace AIVideoCreator.Core.Videos
{
    public class GenerateVideoService
    {

        private readonly IVideoGenerator _videoGenerator;

        private readonly ILogger<GenerateVideoService> _logger;

        public GenerateVideoService(
            IVideoGenerator videoGenerator, 
            ILogger<GenerateVideoService> logger
            )
        {
            _videoGenerator = videoGenerator;

            _logger = logger;
        }


        public async Task<string> GenerateAsync(
            VideoProject project,
            CancellationToken cancellationToken
            )
        {

            if (string.IsNullOrWhiteSpace(project.Title))
            {
                throw new ArgumentException(
                    "A video title is required.",
                    nameof(project.Title)
                    );
            }

            cancellationToken.ThrowIfCancellationRequested();

            _logger.LogInformation(
                "Starting video generation for title: {Title}",
                project.Title
                );

            string result;

            try
            {
                result = await _videoGenerator.GenerateAsync(
                    project,
                    cancellationToken
                    );

                _logger.LogInformation(
                    "Video generation completed for title: {Title}",
                    project.Title
                    );

                return result;

            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(
                    "Video generation cancelled for title: {Title}",
                    project.Title
                    );

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Video generation failed for title: {Title}",
                    project.Title
                    );

                throw;
            }


        }
    }
}
