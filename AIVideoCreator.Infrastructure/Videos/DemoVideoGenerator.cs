using System;
using System.Collections.Generic;
using System.Text;
using AIVideoCreator.Core.Models;
using AIVideoCreator.Core.Videos;

namespace AIVideoCreator.Infrastructure.Videos
{
    public class DemoVideoGenerator : IVideoGenerator
    {
        public async Task<string> GenerateAsync(
            VideoProject project, 
            CancellationToken cancellationToken)
        {

            await Task.Delay(10000, cancellationToken);

            return $"Demo video generated: {project.Title}";
        }
    }
}
