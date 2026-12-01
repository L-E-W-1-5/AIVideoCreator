using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Videos
{
    public class GenerateVideoService
    {

        private readonly IVideoGenerator _videoGenerator;

        public GenerateVideoService(IVideoGenerator videoGenerator)
        {
            _videoGenerator = videoGenerator;
        }

        public string Generate(string title)
        {

            if(string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException(
                    "A video title is required.",
                    nameof(title)
                    );   
            }

            return _videoGenerator.Generate(title);
        }
    }
}
