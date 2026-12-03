using System;
using System.Collections.Generic;
using System.Text;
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
            string title,
            CancellationToken cancellationToken
            )
        {

            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException(
                    "A video title is required.",
                    nameof(title)
                    );
            }

            cancellationToken.ThrowIfCancellationRequested();

            _logger.LogInformation(
                "Starting video generation for title: {Title}",
                title
                );

            string result;

            try
            {
                result = await _videoGenerator.GenerateAsync(
                    title,
                    cancellationToken
                    );

                _logger.LogInformation(
                    "Video generation completed for title: {Title}",
                    title
                    );

                return result;

            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation(
                    "Video generation cancelled for title: {Title}",
                    title
                    );

                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Video generation failed for title: {Title}",
                    title
                    );

                throw;
            }


        }
    }
}
