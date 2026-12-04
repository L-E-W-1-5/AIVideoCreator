using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using AIVideoCreator.WPF.Models;

namespace AIVideoCreator.WPF.Services
{
    public class VideoService : IVideoService
    {

        public async Task<GenerateVideoResponse> GenerateVideoAsync(
            string title,
            CancellationToken cancellationToken
            )
        {
            return await Task.FromResult(new GenerateVideoResponse {
                Message = $"Generating video about {title}"
                }
            );
        }
    }
}
