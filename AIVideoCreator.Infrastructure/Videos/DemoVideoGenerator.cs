using System;
using System.Collections.Generic;
using System.Text;
using AIVideoCreator.Core.Videos;

namespace AIVideoCreator.Infrastructure.Videos
{
    public class DemoVideoGenerator : IVideoGenerator
    {
        public async Task<string> GenerateAsync(
            string title, 
            CancellationToken cancellationToken)
        {
            //cancellationToken.ThrowIfCancellationRequested();

            await Task.Delay(10000, cancellationToken);

            throw new Exception("error in this shitty code detected!");

            return $"Demo video generated: {title}";
        }
    }
}
