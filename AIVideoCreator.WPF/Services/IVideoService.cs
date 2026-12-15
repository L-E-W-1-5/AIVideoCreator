using System.Threading.Tasks;
using AIVideoCreator.WPF.Models;
using AIVideoCreator.Contracts;

namespace AIVideoCreator.WPF.Services
{
    public interface IVideoService
    {
        Task<GenerateVideoResponse> GenerateScriptAsync(
            GenerateScriptRequest request,
            CancellationToken cancellationToken
            );

        Task<GenerateVideoResponse> GetGenerationStatusAsync(
            Guid generationId,
            CancellationToken cancellationToken
            );
    }
}
