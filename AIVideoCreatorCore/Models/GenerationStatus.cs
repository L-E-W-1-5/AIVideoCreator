using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Models
{
    public enum GenerationStatus
    {
        Pending, 
        Processing,
        Completed,
        Failed,
        Cancelled
    }
}
