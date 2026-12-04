using AIVideoCreator.WPF.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.WPF.Services
{
    internal class DemoVideoService : IVideoService
    {

        public async Task<GenerateVideoResponse> GenerateVideoAsync(
            string title,
            CancellationToken cancellationToken
            )
        {
            return await Task.FromResult(new GenerateVideoResponse
            {
                Message = $"[DEMO MODE] Pretending to generate demo video about {title}"
            });
        }
    }
}
