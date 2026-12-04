using System;
using System.Collections.Generic;
using System.Text;

namespace AIVideoCreator.Core.Abstractions
{
    public interface IGenerationJobQueue
    {
        Task QueueJobAsync(Guid generationId);

        Task<Guid> DequeueJobAsync(CancellationToken cancellationToken);
    }
}
