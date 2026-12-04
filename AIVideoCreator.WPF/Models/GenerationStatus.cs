using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.WPF.Models
{
    public enum GenerationStatus
    {
        Idle,
        Generating,
        Completed,
        Cancelled,
        Failed
    }
}
