using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Enums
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
