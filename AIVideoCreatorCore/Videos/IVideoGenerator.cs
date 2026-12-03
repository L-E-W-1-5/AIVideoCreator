using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Videos
{
    public interface IVideoGenerator
    {
        Task<string> GenerateAsync(
            string title,
            CancellationToken cancellationToken
            );
    }
}
