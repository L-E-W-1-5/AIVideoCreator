using System;
using System.Collections.Generic;
using System.Text;
using AIVideoCreator.Core.Videos;

namespace AIVideoCreator.Infrastructure.Videos
{
    public class DemoVideoGenerator : IVideoGenerator
    {
        public string Generate(string title)
        {
            return $"Demo video generated: {title}";
        }
    }
}
