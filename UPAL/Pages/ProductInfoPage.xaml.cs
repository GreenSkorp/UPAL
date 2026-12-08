using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace UPAL.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductInfoPage.xaml
    /// </summary>
    public partial class ProductInfoPage : Page
    {
        private BitmapImage _coverPaht;
        public BitmapImage CoverPath
        {
            get => _coverPaht;
            set
            {
                _coverPaht = value;
                ImageBox.Source = _coverPaht;
                //OnPropertyChanged(nameof(CoverPath));
            }
        }
        public Product_ origProduct;
        public Product_ CurrProduct { get; set; } = new Product_();
        public List<Fabricator_> Fabricators { get; set; } = new List<Fabricator_>();
        public List<Supplier_> Suppliers { get; set; } = new List<Supplier_>();
        public List<Category_> Categories { get; set; } = new List<Category_>();
        public ProductInfoPage()
        {
            InitializeComponent();
            DataContext=this;
            CurrProduct = new Product_();
            LoadCategorials();
            ImageBox.Source = CurrProduct.CoverPathImg;

        }
        public ProductInfoPage(Product_ product)
        {
            InitializeComponent();
            DataContext=this;
            CurrProduct = product;
            LoadCategorials();
            origProduct = Clone(product);

        }

        public Product_ Clone(Product_ product)
        {
            var origProd = new Product_
            {
                name = product.name,
                unit = product.unit,
                price = product.price,
                Supplier_ = product.Supplier_,
                Fabricator_ = product.Fabricator_,
                Category_ = product.Category_,
                discount = product.discount,
                stock_quantity = product.stock_quantity,
                description = product.description,
                image_url = product.image_url
            };
            return origProd;
        }
        private void LoadCategorials()
        {
            var fabr = Core.context.Fabricator_.ToList();
            foreach (var fbr in fabr)
            {
                Fabricators.Add(fbr);
            }
            var categ = Core.context.Category_.ToList();
            foreach (var ctg in categ)
            {
                Categories.Add(ctg);
            }
            var suppl = Core.context.Supplier_.ToList();
            foreach (var spl in suppl)
            {
                Suppliers.Add(spl);
            }
        }

        private void SaveImg()
        {
            //var filePath = Product.CoverPath;
            string targetDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

            Directory.CreateDirectory(targetDir);



            string destPath = Path.Combine(targetDir, CurrProduct.image_url);




            if (!string.Equals(origProduct.image_url, "picture.png"))
            {
                string oldImgPath = Path.Combine(targetDir, origProduct.image_url);
                if (File.Exists(oldImgPath) && !File.Equals(destPath, oldImgPath))
                {
                    File.Delete(oldImgPath);
                }

            }


            File.Copy(CoverPath.UriSource.LocalPath, destPath, true);
        }


        private void ImageAddBtn_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void ImageChangeBtn_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine(CurrProduct.CoverPathImg);
            var res = new OpenFileDialog();
            res.Filter = "(*.jpg;*.png)|*.jpg;*.png";


            if (res.ShowDialog() == true)
            {
                //if (res.)
                var filePath = res.FileName;
                //var fileInfo = new FileInfo(filePath);
                var bitmap = new BitmapImage();
                //using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                //{
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(filePath);
                bitmap.EndInit();
                //}
                bitmap.Freeze();
                CoverPath = bitmap;

                CurrProduct.image_url = Path.GetFileName(filePath);
            }

        }


        private void Page_Error(object sender, ValidationErrorEventArgs e)
        {
            if( e.Action == ValidationErrorEventAction.Added)
            MessageBox.Show("Данные ведены неверно!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Core.context.Product_.Remove(CurrProduct);
                Core.context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Данный товар удалить нельзя!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

            }
        }
    }
}
