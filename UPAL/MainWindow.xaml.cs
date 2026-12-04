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
using UPAL.Pages;
namespace UPAL
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        static public User_ UserData;
        public MainWindow()
        {
            InitializeComponent();
            
        }

        public void UpdateUI()
        {
            if (UserData == null)
            {
                LogBtn.Visibility = Visibility.Visible;
                LogOutBtn.Visibility = Visibility.Collapsed;
                FIOText.Text = "";
            }
            else
            {
                LogBtn.Visibility = Visibility.Collapsed;
                LogOutBtn.Visibility = Visibility.Visible;
                FIOText.Text = UserData.full_name;
            }
            if (UserData != null)
            {
            }
        }

        private void LogBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LoginPage());
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MainFrame.NavigationService.CanGoBack)
            {
                MainFrame.NavigationService.GoBack();
            }
        }

        private void HomeBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductListPage());
        }

        private void LogOutBtn_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                UserData = null;
                UpdateUI();
                MainFrame.Navigate(new ProductListPage());
            }
        }
    }
}
