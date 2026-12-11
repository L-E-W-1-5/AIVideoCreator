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

        public async Task<GenerateVideoResponse> GenerateVideoAsync(
            string title,
            CancellationToken cancellationToken
            )
        {
            using var response = await _httpClient.PostAsJsonAsync(

                    "api/videos",
                    new { Title = title },
                    cancellationToken
            );

            if(!response.IsSuccessStatusCode)
            {
                var error = await response.Content
                    .ReadFromJsonAsync<ApiProplemDetails>(cancellationToken);

                throw new HttpRequestException(

                    error?.Detail ?? error?.Title ?? "Video generation failed.",
                    null,
                    response.StatusCode
                );
            }

            var result = await response.Content.ReadFromJsonAsync<GenerateVideoResponse>(
                cancellationToken
            );

            return result ?? new GenerateVideoResponse();

        }


        public async Task<GenerateVideoResponse?> GetGenerationStatusAsync(
            Guid generationId,
            CancellationToken cancellationToken
            )
        {
            using var response = await _httpClient.GetAsync(
                $"api/videos/{generationId}",
                cancellationToken
            );

            if(response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<GenerateVideoResponse>(
                cancellationToken
            );
        }
    }
}
