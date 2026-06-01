using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;
using практическая_2.Classes;
using практическая_2.Models;

namespace практическая_2.Pages
{
    public partial class UriAdmin : Page
    {
        public UriAdmin()
        {
            InitializeComponent();
        }

        private void Btn_Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void LoadUsersData()
        {
            var usersDisplay = new List<UserDisplayModel>();
            var users = AppData.db.User.Include("Role").ToList();

            foreach (var user in users)
            {
                var selfData = AppData.db.SelfData.FirstOrDefault(sd => sd.UserID == user.ID);
                var role = user.Role;

                usersDisplay.Add(new UserDisplayModel
                {
                    ID = user.ID,
                    Login = user.Login ?? "",
                    Password = user.Password ?? "",
                    RoleTitle = role != null ? role.Title : "Не указана",
                    RoleID = user.RoleID,
                    Name = selfData != null ? selfData.Name ?? "" : "",
                    SecondName = selfData != null ? selfData.SecondName ?? "" : "",
                    ThirdName = selfData != null ? selfData.ThirdName ?? "" : "",
                    DateBrith = selfData != null ? selfData.DateBrith : (DateTime?)null,
                    Balance = selfData != null ? (selfData.Balance ?? 0) : 0,
                    Inn = selfData != null ? selfData.Inn ?? "" : "",
                    Snils = selfData != null ? selfData.Snils ?? "" : "",
                    Seria = selfData != null && selfData.Seria.HasValue ? selfData.Seria.Value.ToString() : "",
                    Nomer = selfData != null && selfData.Nomer.HasValue ? selfData.Nomer.Value.ToString() : "",
                    Description = selfData != null ? selfData.Description ?? "" : "",
                    OriginalUser = user,
                    OriginalSelfData = selfData
                });
            }

            UsersGrid.ItemsSource = usersDisplay;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadUsersData();
        }

        private void Add(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUser());
        }

        private void Remove(object sender, RoutedEventArgs e)
        {
            var selectedItem = UsersGrid.SelectedItem as UserDisplayModel;

            if (selectedItem == null)
            {
                MessageBox.Show("Выберите пользователя для удаления", "Предупреждение",
                              MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить пользователя {selectedItem.Login}?", "Уведомление",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    if (selectedItem.OriginalSelfData != null)
                    {
                        AppData.db.SelfData.Remove(selectedItem.OriginalSelfData);
                    }
                    AppData.db.User.Remove(selectedItem.OriginalUser);
                    AppData.db.SaveChanges();

                    LoadUsersData();
                    MessageBox.Show("Пользователь и связанные с ним данные успешно удалены",
                                  "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var items = UsersGrid.ItemsSource as List<UserDisplayModel>;

                if (items != null)
                {
                    foreach (var item in items)
                    {
                        // Обновляем данные пользователя
                        item.OriginalUser.Login = item.Login;
                        item.OriginalUser.Password = item.Password;
                        item.OriginalUser.RoleID = item.RoleID;

                        // Обновляем или создаем SelfData
                        if (item.OriginalSelfData == null)
                        {
                            // Создаем новый SelfData
                            var newSelfData = new SelfData
                            {
                                UserID = item.ID,
                                Name = item.Name ?? "",
                                SecondName = item.SecondName ?? "",
                                ThirdName = item.ThirdName ?? "",
                                Balance = item.Balance,
                                Inn = item.Inn ?? "",
                                Snils = item.Snils ?? "",
                                Description = item.Description ?? ""
                            };

                            // Добавляем дату рождения, если она есть
                            if (item.DateBrith.HasValue)
                            {
                                newSelfData.DateBrith = item.DateBrith.Value;
                            }

                            // Добавляем серию и номер, если они есть
                            if (!string.IsNullOrEmpty(item.Seria))
                            {
                                newSelfData.Seria = int.Parse(item.Seria);
                            }
                            if (!string.IsNullOrEmpty(item.Nomer))
                            {
                                newSelfData.Nomer = int.Parse(item.Nomer);
                            }

                            item.OriginalSelfData = newSelfData;
                            AppData.db.SelfData.Add(item.OriginalSelfData);
                        }
                        else
                        {
                            // Обновляем существующий SelfData
                            item.OriginalSelfData.Name = item.Name ?? "";
                            item.OriginalSelfData.SecondName = item.SecondName ?? "";
                            item.OriginalSelfData.ThirdName = item.ThirdName ?? "";
                            item.OriginalSelfData.Balance = item.Balance;
                            item.OriginalSelfData.Inn = item.Inn ?? "";
                            item.OriginalSelfData.Snils = item.Snils ?? "";
                            item.OriginalSelfData.Description = item.Description ?? "";

                            // Обновляем дату рождения
                            if (item.DateBrith.HasValue)
                            {
                                item.OriginalSelfData.DateBrith = item.DateBrith.Value;
                            }

                            // Обновляем серию и номер
                            if (!string.IsNullOrEmpty(item.Seria))
                            {
                                item.OriginalSelfData.Seria = int.Parse(item.Seria);
                            }
                            else
                            {
                                item.OriginalSelfData.Seria = null;
                            }

                            if (!string.IsNullOrEmpty(item.Nomer))
                            {
                                item.OriginalSelfData.Nomer = int.Parse(item.Nomer);
                            }
                            else
                            {
                                item.OriginalSelfData.Nomer = null;
                            }
                        }
                    }

                    AppData.db.SaveChanges();
                    MessageBox.Show("Данные успешно сохранены", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadUsersData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                LoadUsersData();
            }
        }
    }

    // Класс для отображения данных в DataGrid
    public class UserDisplayModel
    {
        public int ID { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string RoleTitle { get; set; }
        public int RoleID { get; set; }
        public string Name { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public DateTime? DateBrith { get; set; }  // DateTime? для отображения
        public decimal Balance { get; set; }
        public string Inn { get; set; }
        public string Snils { get; set; }
        public string Seria { get; set; }
        public string Nomer { get; set; }
        public string Description { get; set; }

        // Ссылки на оригинальные объекты для сохранения
        public User OriginalUser { get; set; }
        public SelfData OriginalSelfData { get; set; }
    }
}