using Lumicore_Model.Dto;
using Lumicore_Service.Config;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using static System.Net.Mime.MediaTypeNames;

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
        public async Task<List<ImageDateGroupDto>>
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

            List<ImageDateGroupDto>? result =
                await response.Content
                    .ReadFromJsonAsync<List<ImageDateGroupDto>>();

            return result ?? [];
        }

        //开篇瀑布流
        public async Task<List<ImageDateGroupDto>> GetImagesByDateNextAsync(string dateTime)
        {
            string apiPath = "/api/images/display";

            string url = $"{_apiOptions.MainApi}{apiPath}?date={Uri.EscapeDataString(dateTime)}";

            HttpResponseMessage response = await _httpClient.GetAsync(url);

            response.EnsureSuccessStatusCode();

            List<ImageDateGroupDto>? result =
                await response.Content.ReadFromJsonAsync<List<ImageDateGroupDto>>();

            return result ?? [];
        }
        
        //返回thumbnail用对象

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

        //返回照片URL
        public async Task<string> GetImageUrl(string quality,string sha256)
        {
            string apiPath = "/api/images/" + quality+"?sha256="+ Uri.EscapeDataString(sha256?.Trim() ?? "");
            string Url = $"{_apiOptions.MainApi}{apiPath}";

            return Url;
        }
    }
}