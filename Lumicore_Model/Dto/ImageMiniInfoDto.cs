using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lumicore_Model.Dto
{
    public class ImageMiniInfoDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; } = "";
        public string LensInfo { get; set; } = "";
        public string Base64 { get; set; }
    }
}
