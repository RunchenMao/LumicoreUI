using Lumicore.Services;
using Lumicore_Model.Dto;

namespace Lumicore_ViewModel.ImageContent
{
    public class ImageContent_ViewModel
    {
        private readonly ApiService _apiService;

        public ImageContent_ViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<List<ImageDateGroupDto>> LoadData(DateTime date)
        {
            List<ImageDateGroupDto> ImageDateTimeList = await _apiService.GetImagesByDateNextAsync(date.ToString("yyyy-MM-dd"));
            return ImageDateTimeList;
        }

        public async Task<List<ImageDateGroupDto>> PreviousData(DateTime date)
        {
            List<ImageDateGroupDto> ImageDateTimeList = await _apiService.GetImagesByDatePreviousAsync(date.ToString("yyyy-MM-dd"));
            return ImageDateTimeList;
        }
        public async Task<List<ImageDateGroupDto>> NextData(DateTime date)
        {
            List<ImageDateGroupDto> ImageDateTimeList = await _apiService.GetImagesByDateNextAsync(date.ToString("yyyy-MM-dd"));
            return ImageDateTimeList;
        }

        public async Task<string> GetImageUrl(string quality, string sha256)
        {
            string Url = await _apiService.GetImageUrl(quality, sha256);
            return Url;
        }
    }
}