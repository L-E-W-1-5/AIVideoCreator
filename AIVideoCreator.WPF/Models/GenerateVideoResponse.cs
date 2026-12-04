using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.WPF.Models
{
    public class GenerateVideoResponse
    {
        public Guid GenerationId { get; set; }

        public string Status { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}
