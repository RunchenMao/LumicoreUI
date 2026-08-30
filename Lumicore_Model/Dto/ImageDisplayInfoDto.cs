using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lumicore_Model.Dto
{
    public class ImageDisplayInfoDto
    {
        //public string FullPath { get; set; }//图片路径
        public string Sha256 { get; set; }//获取sha256，这个基本就当主键用了
        //public string Md5 { get; set; }//获取md5

        //public string IFD0_Make { get; set; }//获取厂商
        //public string IFD0_Model { get; set; }//获取型号
        public string Rotation { get; set; }//旋转方向
        public string Lens_Type { get; set; }//镜头型号
    }
}
