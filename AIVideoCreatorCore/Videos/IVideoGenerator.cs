using AIVideoCreator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Videos
{
    public interface IVideoGenerator
    {
        Task<string> GenerateAsync(
            VideoProject project,
            CancellationToken cancellationToken
            );
    }
}
