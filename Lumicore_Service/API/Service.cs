using Lumicore_Model.Dto;
using Lumicore_Service.Config;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;

namespace Lumicore.Services
{
    public class ApiService
    {
        private readonly ApiEndpointOptions _apiOptions;
        private readonly HttpClient _httpClient;

        public ApiService(
            IOptions<ApiEndpointOptions> apiOptions,
            HttpClient httpClient)
        {
            _apiOptions = apiOptions.Value;
            _httpClient = httpClient;
        }
        public async Task<List<ImageDateTimeInfoDto>>
            GetImagesByDatePreviousAsync(string dateTime)
        {
            string apiPath = "/api/images/images-previous";

            string url = $"{_apiOptions.MainApi}{apiPath}";

            var formData = new MultipartFormDataContent
            {
                {
                    new StringContent(dateTime),
                    "dateTime"
                }
            };

            HttpResponseMessage response =
                await _httpClient.PostAsync(url, formData);

            response.EnsureSuccessStatusCode();

            List<ImageDateTimeInfoDto>? result =
                await response.Content
                    .ReadFromJsonAsync<List<ImageDateTimeInfoDto>>();

            return result ?? [];
        }

        public async Task<List<ImageDateTimeInfoDto>>
            GetImagesByDateNextAsync(string dateTime)
        {
            try
            {
                string apiPath = "/api/images/images-next";

                string url = $"{_apiOptions.MainApi}{apiPath}";

                var formData = new MultipartFormDataContent
            {
                {
                    new StringContent(dateTime),
                    "dateTime"
                }
            };

                HttpResponseMessage response =
                    await _httpClient.PostAsync(url, formData);

                response.EnsureSuccessStatusCode();

                List<ImageDateTimeInfoDto>? result =
                    await response.Content
                        .ReadFromJsonAsync<List<ImageDateTimeInfoDto>>();

                return result ?? [];
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        public async Task<ImageLargeInfoDto?> GetLargeImage(string path)
        {
            string apiPath = "/api/images/image-large";

            string url = $"{_apiOptions.MainApi}{apiPath}";

            var formData = new MultipartFormDataContent();

            formData.Add(
                new StringContent(path),
                "path");

            HttpResponseMessage response =
                await _httpClient.PostAsync(url, formData);

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<ImageLargeInfoDto>();
        }
    }
}