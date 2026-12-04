using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Models
{
    public class GenerationJob
    {
        public Guid GenerationId { get; set; }

        public string Title { get; set; } = string.Empty;

        public GenerationStatus Status { get; set; }

        public string Message { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
