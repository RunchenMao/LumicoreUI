using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lumicore_Model.Dto
{
    public class ImageLargeInfoDto
    {
        public string FileName { get; set; }
        public string FilePath { get; set; } = "";
        public string? Make { get; set; }
        public string? Model { get; set; }

        public string LensInfo { get; set; } = "";
        public string? ExposureTime { get; set; }
        public int? Iso { get; set; }
        public double? FocalLength { get; set; }

        public int? ColorSpace { get; set; }
        public string Base64 { get; set; }
    }
}
