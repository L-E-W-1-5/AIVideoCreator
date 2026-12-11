using System.Threading.Tasks;
using AIVideoCreator.WPF.Models;

namespace AIVideoCreator.WPF.Services
{
    public interface IVideoService
    {
        Task<GenerateVideoResponse> GenerateVideoAsync(
            string title,
            CancellationToken cancellationToken
            );

        Task<GenerateVideoResponse?> GetGenerationStatusAsync(
            Guid generationId,
            CancellationToken cancellationToken
            );
    }
}
