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
        public List<Fabricator_> Fabricators_ { get; set; } = Core.context.Fabricator_.ToList();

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
            if (MainWindow.UserData?.ID_role == 3)
            {
                SortPanel.Visibility = Visibility.Collapsed;
            }
            if (MainWindow.UserData?.ID_role == 2)
            {
                NewProductBtn.Visibility = Visibility.Collapsed;
            }

            SortingLst = new List<string> {
                "Все",
                "По возрастанию количества на складе",
                "По убыванию количества на складе",
                "По возрастанию цены",
                "По убыванию цены",
                "По возрастанию скидки",
                "По убыванию скидки",
            };
            comboSort.ItemsSource = SortingLst;
            FiltringLst = new List<string>();
            FiltringLst.Add("Все производители");
            foreach (var a in Fabricators_)
            {
                FiltringLst.Add(a.name);
            }

            ReloadData();
            comboFilt.ItemsSource = FiltringLst;
            comboFilt.SelectedIndex = 0;
            comboSort.SelectedIndex = 0;
        }
        public void ReloadData()
        {
            _allProducts = Core.context.Product_.ToList();

            Products.Clear();
            foreach(var a in _allProducts)
            {
                Products.Add(a);
            }
            //Sorting();
        }
        public void Sorting()
        {
            List<Product_> lstProduct;
            string FabrFilt = comboFilt.SelectedItem.ToString();
            string searchTxt = FiltrTextBox.Text;

            if (FabrFilt == "Все производители")
            {
                lstProduct = _allProducts.ToList();
            }
            else
            {
            lstProduct = _allProducts.Where(p => p.Fabricator_.name == FabrFilt).ToList();
            }


            if (searchTxt.Length != 0)
            {
                lstProduct = _allProducts.Where(p =>
                p.name.ToLower().Contains(searchTxt) ||
                p.description.ToLower().Contains(searchTxt) ||
                p.Supplier_.name.ToLower().Contains(searchTxt) ||
                p.Fabricator_.name.ToLower().Contains(searchTxt) ||
                p.unit.ToLower().Contains(searchTxt) ||
                p.Category_.name.ToLower().Contains(searchTxt)
                ).ToList();
            }
            switch (comboSort.SelectedItem)
            {
                case "По возрастанию количества на складе":
                    lstProduct = lstProduct.OrderBy(p => p.stock_quantity).ToList();
                    break;
                case "По убыванию количества на складе":
                    lstProduct = lstProduct.OrderByDescending(p => p.stock_quantity).ToList();

                    break;
                case "По возрастанию цены":
                    lstProduct = lstProduct.OrderBy(p => p.TotalPrice).ToList();

                    break;
                case "По убыванию цены":
                    lstProduct = lstProduct.OrderByDescending(p => p.TotalPrice).ToList();

                    break;
                case "По возрастанию скидки":
                    lstProduct = lstProduct.OrderBy(p => p.discount).ToList();

                    break;
                case "По убыванию скидки":
                    lstProduct = lstProduct.OrderByDescending(p => p.discount).ToList();

                    break;
            }
            Products.Clear();
            foreach (var a in lstProduct)
            {
                Products.Add(a);
            }
            ListProduct.ItemsSource = Products;



        }





        private void FiltrTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

            Sorting();
        }

        private void comboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Sorting();
        }

        private void comboFilt_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Sorting();

        }

        private void Item_Click(object sender, MouseButtonEventArgs e)
        {
            if (MainWindow.UserData?.ID_role != 1) return;

            Product_ product = (sender as ListBox).SelectedItem as Product_;
            NavigationService.Navigate(new ProductInfoPage(product));
                Sorting();
            

        }

        private void NewProductBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductInfoPage());

        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            ReloadData();
            Sorting();
        }
    }


    
}
