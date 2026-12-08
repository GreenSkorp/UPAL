using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Xml.Linq;

namespace UPAL
{
    public partial class Product_
    {
        public string CategoryName => $"{Category_?.name}  |  {name}";

        private string _coverPathImg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", "picture.png");
        public BitmapImage CoverPathImg
        {
            get
            {
                var fileName = string.IsNullOrWhiteSpace(image_url) ? "picture.png" : image_url;
                var imgPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images", fileName);
                if (!File.Exists(imgPath))
                    return null;

                BitmapImage bitmap = new BitmapImage();

                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(imgPath);
                bitmap.EndInit();

                bitmap.Freeze();

                return bitmap;
            }
            //set
            //{
            //    _coverPathImg = value;
            //}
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