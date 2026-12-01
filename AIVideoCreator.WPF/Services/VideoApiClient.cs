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

        public async Task<string> GenerateVideo(string title)
        {
            var response = await _httpClient.PostAsJsonAsync(

                    "api/videos",
                    new { Title = title }
            );

            var result = await response.Content
                .ReadFromJsonAsync<GenerateVideoResponse>();

            if(!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(

                    result?.Message ?? "video generation failed."
                );
            }

            return result?.Message ?? string.Empty;

        }
    }
}
