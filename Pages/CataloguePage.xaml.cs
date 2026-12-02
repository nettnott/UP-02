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
    /// Логика взаимодействия для CataloguePage.xaml
    /// </summary>
    public partial class CataloguePage : Page
    {
        public CataloguePage()
        {
            InitializeComponent();
            ShowSearch();
        }

        private void ShowSearch()
        {
            if (Core.CurrentUser != null)
            {
                if (Core.CurrentUser.RoleID == 1) //администратор
                {
                    controlPanel.Visibility = Visibility.Visible;
                }
                else if (Core.CurrentUser.RoleID == 2) //менеджер
                {
                    controlPanel.Visibility = Visibility.Visible;
                }
                else //авторизованный клиент
                {
                    controlPanel.Visibility = Visibility.Collapsed;
                }
            }
            else //гость
            {
                controlPanel.Visibility = Visibility.Collapsed;
            }
        }
    }
}
