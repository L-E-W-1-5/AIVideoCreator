using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using AIVideoCreator.WPF.Models;

namespace AIVideoCreator.WPF.Services
{
    internal class VideoApiClient : IVideoService
    {

        private readonly HttpClient _httpClient;

        public VideoApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GenerateVideoAsync(
            string title,
            CancellationToken cancellationToken
            )
        {
            var response = await _httpClient.PostAsJsonAsync(

                    "api/videos",
                    new { Title = title },
                    cancellationToken
            );

            if(!response.IsSuccessStatusCode)
            {
                var error = await response.Content
                    .ReadFromJsonAsync<GenerateVideoResponse>(cancellationToken);

                throw new HttpRequestException(

                    string.IsNullOrWhiteSpace(error?.Message)
                        ? "Video generation failed."
                        : error.Message
                );
            }

            var result = await response.Content
                .ReadFromJsonAsync<GenerateVideoResponse>(cancellationToken);

            return result?.Message ?? string.Empty;

        }
    }
}
