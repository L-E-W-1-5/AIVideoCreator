using System.Threading.Tasks;

namespace AIVideoCreator.WPF.Services
{
    public interface IVideoService
    {
        Task<string> GenerateVideoAsync(
            string title,
            CancellationToken cancellationToken
            );
    }
}
