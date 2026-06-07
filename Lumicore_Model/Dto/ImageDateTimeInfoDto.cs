using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lumicore_Model.Dto
{
    public class ImageDateTimeInfoDto
    {
        public string? DateTimeOriginal { get; set; }
        public List<ImageMiniInfoDto> ImageMiniInfoList { get; set; }
    }
}
