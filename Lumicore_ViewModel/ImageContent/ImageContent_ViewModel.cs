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

        public async Task<List<ImageDateTimeInfoDto>> LoadData(DateTime date)
        {
            List<ImageDateTimeInfoDto> ImageDateTimeList = await _apiService.GetImagesByDateNextAsync(date.ToString("yyyy-MM-dd"));
            return ImageDateTimeList;
        }

        public async Task<List<ImageDateTimeInfoDto>> PreviousData(DateTime date)
        {
            List<ImageDateTimeInfoDto> ImageDateTimeList = await _apiService.GetImagesByDatePreviousAsync(date.ToString("yyyy-MM-dd"));
            return ImageDateTimeList;
        }
        public async Task<List<ImageDateTimeInfoDto>> NextData(DateTime date)
        {
            List<ImageDateTimeInfoDto> ImageDateTimeList = await _apiService.GetImagesByDateNextAsync(date.ToString("yyyy-MM-dd"));
            return ImageDateTimeList;
        }
    }
}