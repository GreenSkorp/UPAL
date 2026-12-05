using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace UPAL.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductInfoPage.xaml
    /// </summary>
    public partial class ProductInfoPage : Page
    {
        public Product_ CurrProduct { get; set; } = new Product_();
        public List<string> Fabricators { get; set; } = new List<string>();
        public List<string> Suppliers { get; set; } = new List<string>();
        public List<string> Categories { get; set; } = new List<string>();
        public ProductInfoPage()
        {
            InitializeComponent();
            CurrProduct = new Product_();
            ImageChangeBtn.IsEnabled = false;
            LoadCategorials();

        }
        public ProductInfoPage(Product_ product)
        {
            InitializeComponent();
            DataContext=this;
            CurrProduct = product;
            ImageAddBtn.IsEnabled = false;
            LoadCategorials();


        }
        private void LoadCategorials()
        {
            var fabr = Core.context.Fabricator_.ToList();
            foreach (var fbr in fabr)
            {
                Fabricators.Add(fbr.name);
            }
            var categ = Core.context.Category_.ToList();
            foreach (var ctg in categ)
            {
                Categories.Add(ctg.name);
            }
            var suppl = Core.context.Supplier_.ToList();
            foreach (var spl in suppl)
            {
                Suppliers.Add(spl.name);
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Core.context.SaveChanges();
            }
            catch(Exception ex) {
                MessageBox.Show("${ex}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            if (NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
                
        }

        private void ImageAddBtn_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void ImageChangeBtn_Click(object sender, RoutedEventArgs e)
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

        private void Page_Error(object sender, ValidationErrorEventArgs e)
        {
            MessageBox.Show("Данные ведены неверно!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

    }
}
