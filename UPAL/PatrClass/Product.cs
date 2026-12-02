using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace UPAL
{
    public partial class Product_
    {
        private string _coverPathImg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", "picture.png");
        public string CoverPathImg
        {
            get
            {
                var covPath = image_url == null ? _coverPathImg : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", image_url);

                return File.Exists(covPath) ? covPath : _coverPathImg;
            }
            set
            {
                _coverPathImg = value;
            }
        }
    }
}