using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using AIVideoCreator.Contracts;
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

        public async Task<GenerateVideoResponse> GenerateScriptAsync(
            GenerateScriptRequest request,
            CancellationToken cancellationToken
            )
        {
            using var response = await _httpClient.PostAsJsonAsync(

                    "api/videos",
                    request,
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

            return result ?? throw new HttpRequestException(
                "The API returned an empty response."
            );

        }


        public async Task<GenerateVideoResponse> GetGenerationStatusAsync(
            Guid generationId,
            CancellationToken cancellationToken
            )
        {
            using var response = await _httpClient.GetAsync(
                $"api/videos/{generationId}",
                cancellationToken
            );


            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<GenerateVideoResponse>(
                cancellationToken
            ) ?? throw new HttpRequestException(
                "The API returned an empty generation status."
                );
        }
    }
}
