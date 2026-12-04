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
        public List<Product_> Products { get; set; } = Core.context.Product_.ToList();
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
            comboSort.SelectedIndex = 0;

            FiltringLst = new List<string>
            {
                "Все диапазоны",
                "0-11,99%",
                "12 - 18,99 %",
                "19 % и более",

            };
            comboFilt.ItemsSource = FiltringLst;
            comboFilt.SelectedIndex = 0;
            ReloadData();
            Sorting();
        }
        public void ReloadData()
        {
            _allProducts = Core.context.Product_.ToList();

            Products = _allProducts;
            //Sorting();
        }
        public void Sorting()
        {
            List<Product_> lstProduct;
            var searchTxt = FiltrTextBox.Text.ToLower();

            switch (comboFilt.SelectedItem)
            {
                case "0-11,99%":
                    lstProduct = _allProducts.Where(p => p.discount >= 0 && p.discount <= 11.99).ToList();
                    break;
                case "12 - 18,99 %":
                    lstProduct = _allProducts.Where(p => p.discount >= 12 && p.discount <= 18.99).ToList();
                    break;
                case "19 % и более":
                    lstProduct = _allProducts.Where(p => p.discount >= 19).ToList();
                    break;
                default:
                    lstProduct = _allProducts;
                    break;
            }

            if (FiltrTextBox.Text.Length != 0)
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



            Products = lstProduct;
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

        }
    }


    
}
