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
using UP_02.models;

namespace UP_02.Pages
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

        private void enterAsGuestButton_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            NavigationService.Navigate(new CataloguePage());
        }

        private void enterButton_Click(object sender, RoutedEventArgs e)
        {
            //Получение введенных данных
            string login = loginTB.Text.Trim();
            string password = passwordPB.Password;

            //Проверка заполненности полей
            if (String.IsNullOrWhiteSpace(login) || String.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Заполните все поля",
                    "Ошибка авторизации",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning
                    );
                return;
            }

            //Поиск юзера в БД
            var TmpUser = Core.Context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

            //Если не найден
            if (TmpUser == null)
            {
                MessageBox.Show(
                    "Неверно введены данные",
                    "Ошибка входа",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                    );
                return;
            }

            Core.CurrentUser = TmpUser;

            MessageBox.Show(
                    $"Добро пожаловать, {Core.CurrentUser.FIO}!",
                    "Успешный вход"
                );

            NavigationService.Navigate(new CataloguePage());
        }
    }
}
