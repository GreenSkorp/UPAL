using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Xml.Linq;

namespace UPAL
{
    public partial class Product_
    {
        public string CategoryName => $"{Category_?.name}  |  {name}";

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
        public bool IsStock => stock_quantity > 0;
        public bool IsDiscountBig => stock_quantity > 0 && discount >= 15;
        private double totalPrice;
        public bool IsDiscount => discount > 0;

        public double TotalPrice
        {
            get
            {
                if (discount!=0)
                {
                    totalPrice = price - (price * discount / 100);
                }
                return totalPrice;
            }
            set
            {
                totalPrice = value;
            }
        }

    }
}