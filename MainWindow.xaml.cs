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
using UP_02.Pages;
using UP_02.models;

namespace UP_02
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigated += MainFrame_Navigated;
            MainFrame.Navigate(new LoginPage());
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            UpdateUserInfo();
            LoadButtons();
        }

        private void UpdateUserInfo()
        {
            if (Core.CurrentUser != null)
            {
                UserNameTB.Text = Core.CurrentUser.FIO;
            }
            else
            {
                UserNameTB.Text = "Гость";
            }
        }

        private void LoadButtons()
        {
            if (Core.CurrentUser != null)
            {
                if (Core.CurrentUser.RoleID == 1) //администратор
                {
                    MessageBox.Show(
                        "Вы вошли как Администратор!",
                        "Вход в аккаунт",
                        MessageBoxButton.OK
                        );
                    ordersButton.Visibility = Visibility.Visible;
                    productsButton.Visibility = Visibility.Visible;
                }
                else if (Core.CurrentUser.RoleID == 2) //менеджер
                {
                    MessageBox.Show(
                        "Вы вошли как Менеджер!",
                        "Вход в аккаунт",
                        MessageBoxButton.OK
                        );
                }
                else if (Core.CurrentUser.RoleID == 3) //авторизованный клиент
                {
                    MessageBox.Show(
                        "Вы вошли как Авторизованный клиент!",
                        "Вход в аккаунт",
                        MessageBoxButton.OK
                        );
                }
                else
                {
                    MessageBox.Show(
                        "Такой роли не существует",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                        );
                    MainFrame.Navigate(new LoginPage());
                }
            }
            else //гость
            {
                MessageBox.Show(
                    "Вы вошли как Гость!",
                    "Вход в аккаунт",
                    MessageBoxButton.OK
                    );

            }
        }

        private void catalogueButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CataloguePage());
        }

        private void logoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы точно хотите выйти из аккаунта и вернуться на страницу входа?",
                "Подтверждение выхода",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
                );

            if (result == MessageBoxResult.Yes)
            {
                Core.CurrentUser = null;
                MainFrame.Navigate(new LoginPage());
            }
        }

        private void ordersButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrdersPage());
        }

        private void productsButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductsPage());
        }
    }
}
