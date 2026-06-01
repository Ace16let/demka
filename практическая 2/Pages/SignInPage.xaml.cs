using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using практическая_2.Classes;
using практическая_2.Models;

namespace практическая_2.Pages
{
    /// <summary>
    /// Логика взаимодействия для SignInPage.xaml
    /// </summary>
    public partial class SignInPage : Page
    {
        public SignInPage()
        {
            InitializeComponent();
        }

        private void BtnSignIn_Click(object sender, RoutedEventArgs e)
        {
            var currentUser = AppData.db.User
                .Include("SelfData")    
                .Include("Role")
                .FirstOrDefault(u => u.Login == TxbLogin.Text && u.Password == TxbPassword.Text);
            

            if (currentUser != null)
            {
                AppData.CurrentUser = currentUser;
                AppData.UserData = currentUser.SelfData?.FirstOrDefault();

                switch (currentUser.RoleID)
                {
                    case 1:
                        MessageBox.Show("Вы вошли под " + currentUser.Role.Title);
                        NavigationService.Navigate(new WelcomePage());
                        break;

                    case 2:
                        MessageBox.Show("Вы вошли под " + currentUser.Role.Title);
                        NavigationService.Navigate(new AdminPages());
                        break;

                    case 3:
                        MessageBox.Show("Вы вошли под " + currentUser.Role.Title);
                        NavigationService.Navigate(new WorkPage());
                        break;

                    default:
                        MessageBox.Show("Данных нет");
                        break;
                }
            }
            else
            {
                MessageBox.Show("Данного пользователя нет в базе данных");
            }
        }
    }
}
