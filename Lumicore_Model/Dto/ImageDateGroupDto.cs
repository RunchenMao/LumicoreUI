using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lumicore_Model.Dto
{
    public class ImageDateGroupDto
    {
        public string? CreateDate { get; set; }
        public List<ImageDisplayInfoDto> ImageDisplayList { get; set; } = [];
    }
}
