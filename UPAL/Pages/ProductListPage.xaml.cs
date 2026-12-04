using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Логика взаимодействия для ProductListPage.xaml
    /// </summary>
    public partial class ProductListPage : Page
    {
        public ObservableCollection<Product_> Products { get; set; } = new ObservableCollection<Product_>();
        public List<string> SortingLst { get; set; }
        public List<string> FiltringLst { get; set; }
        private List<Product_> _allProducts;
        //public List<string>
        private bool IsAuth;
        private string txtSearch = "";
        shoesEntities context = new shoesEntities();
        public ProductListPage()
        {
            InitializeComponent();
            ListProduct.ItemsSource = context.Product_.ToList();
        }
        public void ReloadData()
        {
            _allProducts = Core.context.Product_.ToList();

            Products.Clear();
            foreach (Product_ product in _allProducts)
            {
                Products.Add(product);
            }
            //Sorting();
        }
    }
}
