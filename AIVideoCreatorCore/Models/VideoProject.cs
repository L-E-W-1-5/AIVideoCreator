using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Models
{
    public class VideoProject
    {
        public Guid GenerationId { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Topic { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Duration { get; set; } = string.Empty;

        public string VisualStyle { get; set; } = string.Empty;

        public string NarrationLanguage { get; set; } = string.Empty;

        public string NarrationVoice { get; set; } = string.Empty;
    }
}
