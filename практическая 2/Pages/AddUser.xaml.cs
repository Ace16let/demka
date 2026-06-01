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
using практическая_2.Classes;
using практическая_2.Models;

namespace практическая_2.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddUser.xaml
    /// </summary>
    public partial class AddUser : Page
    {
        public AddUser()
        {
            InitializeComponent();
            CmbRole.ItemsSource = AppData.db.Role.ToList();
        }

        private void Back_Btn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Save_Btn_Click(object sender, RoutedEventArgs e) 
        {
            if (string.IsNullOrWhiteSpace(LoginTxb.Text))
            {
                MessageBox.Show("Введите логин");
                return;
            }

            if (string.IsNullOrWhiteSpace(PasswordTxb.Text))
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            if (string.IsNullOrWhiteSpace(NameTxb.Text))
            {
                MessageBox.Show("Введите имя");
                return;
            }

            if (string.IsNullOrWhiteSpace(SecondNameTxb.Text))
            {
                MessageBox.Show("Введите фамилию");
                return;
            }

            if (string.IsNullOrWhiteSpace(ThirdNameTxb.Text))
            {
                MessageBox.Show("Введите описание");
                return;
            }

            if (string.IsNullOrWhiteSpace(DateBrithPicker.Text))
            {
                MessageBox.Show("Введите дату рождения");
                return;
            }

            if (string.IsNullOrWhiteSpace(Inn.Text))
            {
                MessageBox.Show("Введите описание");
                return;
            }

            if (string.IsNullOrWhiteSpace(Balance.Text))
            {
                MessageBox.Show("Введите описание");
                return;
            }

            if (string.IsNullOrWhiteSpace(Snils.Text))
            {
                MessageBox.Show("Введите описание");
                return;
            }

            if (string.IsNullOrWhiteSpace(Seria.Text))
            {
                MessageBox.Show("Введите описание");
                return;
            }

            if (string.IsNullOrWhiteSpace(Nomer.Text))
            {
                MessageBox.Show("Введите описание");
                return;
            }

            if (string.IsNullOrWhiteSpace(DescriptionTxb.Text))
            {
                MessageBox.Show("Введите описание");
                return;
            }



            var CurrentRole = CmbRole.SelectedItem as Role;
            if (CurrentRole == null) 
            {
                MessageBox.Show("Выберите роль.");
                return;
            }

           

            try
            {
                User auth = new User
                {
                    Login = LoginTxb.Text,
                    Password = PasswordTxb.Text,
                    RoleID = CurrentRole.ID,
                };

                SelfData people = new SelfData
                {                  
                    Name = NameTxb.Text,
                    SecondName = SecondNameTxb.Text,
                    ThirdName = SecondNameTxb.Text,
                    DateBrith = DateBrithPicker.SelectedDate.Value,
                    Inn = Inn.Text,
                    Balance = decimal.Parse(Balance.Text),
                    Snils = Snils.Text,
                    Seria = int.Parse(Seria.Text),
                    Nomer = int.Parse(Nomer.Text),
                    Description = DescriptionTxb.Text,                   
                };

                AppData.db.User.Add(auth);
                AppData.db.SelfData.Add(people);
                AppData.db.SaveChanges();
                MessageBox.Show("Пользователь добавлен");
                NavigationService.Navigate(new SignInPage());
            }
            catch (Exception ex)
            {
                // Получаем полную цепочку исключений
                string fullErrorMessage = "Ошибка при добавлении пользователя:\n";

                Exception currentEx = ex;
                int level = 1;

                while (currentEx != null)
                {
                    fullErrorMessage += $"\nУровень {level}: {currentEx.GetType().Name}\n";
                    fullErrorMessage += $"Сообщение: {currentEx.Message}\n";

                    if (currentEx is System.Data.Entity.Validation.DbEntityValidationException dbEx)
                    {
                        // Для ошибок валидации EF
                        foreach (var validationError in dbEx.EntityValidationErrors)
                        {
                            foreach (var error in validationError.ValidationErrors)
                            {
                                fullErrorMessage += $"Поле: {error.PropertyName}, Ошибка: {error.ErrorMessage}\n";
                            }
                        }
                    }

                    currentEx = currentEx.InnerException;
                    level++;
                }

                MessageBox.Show(fullErrorMessage);
            }
        }
    }
}
