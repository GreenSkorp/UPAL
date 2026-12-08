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
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LogBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTextBox.Text)
                            || string.IsNullOrEmpty(PassTextBox.Password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            var user = Core.context.User_.FirstOrDefault(u => u.login == LoginTextBox.Text && u.password == PassTextBox.Password);
            if (user == null)
            {
                MessageBox.Show("Нет такого пользователя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            MessageBox.Show("Вы успешно вошли в систему", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);

            MainWindow.UserData = user;
            if (Application.Current.MainWindow is MainWindow mainWin)
            {
                mainWin.UpdateUI();
            }


            NavigationService.Navigate(new ProductListPage());

        }
    
    }
}
