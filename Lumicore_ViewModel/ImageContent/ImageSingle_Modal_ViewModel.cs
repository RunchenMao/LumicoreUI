using Lumicore.Services;
using Lumicore_Model.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lumicore_ViewModel.ImageContent
{

    public class ImageSingle_Modal_ViewModel
    {
        private readonly ApiService _apiService;
        public ImageSingle_Modal_ViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<ImageLargeInfoDto> LoadData(string path)
        {
            ImageLargeInfoDto imageLargeInfo = await _apiService.GetLargeImage(path);
            return imageLargeInfo;
        }

        public async Task<string> GetImageUrl(string quality, string sha256)
        {
            string Url = await _apiService.GetImageUrl(quality, sha256);
            return Url;
        }
    }
}
