using AIVideoCreator.Core.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace AIVideoCreator.Infrastructure.Generation
{
    public class InMemoryGenerationJobQueue : IGenerationJobQueue
    {

        private readonly Channel<Guid> _queue;


        public InMemoryGenerationJobQueue()
        {
            _queue = Channel.CreateUnbounded<Guid>();
        }


        public async Task QueueJobAsync(Guid generationId)
        {
            await _queue.Writer.WriteAsync(generationId);
        }


        public async Task<Guid> DequeueJobAsync(
            CancellationToken cancellationToken
            )
        {
            return await _queue.Reader.ReadAsync(cancellationToken);
        }
    }
}
