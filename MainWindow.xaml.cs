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
            if (Core.currentUser != null)
            {
                UserNameTB.Text = Core.currentUser.FIO;
            }
            else
            {
                UserNameTB.Text = "Гость";
            }
        }

        private void LoadButtons()
        {
            if (Core.currentUser != null)
            {
                if (Core.currentUser.RoleID == 0)
                {
                }
                else if (Core.currentUser.RoleID == 1)
                {

                }
                else
                {

                }
            }
            else
            {

            }
        }

        private void catalogueButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CataloguePage());
        }

        private void logoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Вы точно хотите выйти из аккаунта?",
                "Подтверждение выхода",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
                );

            if (result == MessageBoxResult.Yes)
            {
                Core.currentUser = null;
                MainFrame.Navigate(new LoginPage());
            }
        }
    }
}
