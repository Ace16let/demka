using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using практическая_2.Classes;
using практическая_2.Models;

namespace практическая_2.Pages
{
    public partial class WorkPage : Page
    {
        public WorkPage()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void Btn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new SignInPage());
        }

        private void LoadUserData()
        {
            if (AppData.CurrentUser == null) return;

            // Загружаем пользователя и SelfData одним запросом
            var userFromDb = AppData.db.User
                .FirstOrDefault(u => u.ID == AppData.CurrentUser.ID);

            if (userFromDb != null)
            {
                AppData.CurrentUser = userFromDb;
            }

            // Отдельно загружаем SelfData
            var selfDataFromDb = AppData.db.SelfData.FirstOrDefault(sd => sd.UserID == AppData.CurrentUser.ID);
            if (selfDataFromDb != null)
            {
                AppData.UserData = selfDataFromDb;
            }

            // Отображаем текстовые данные
            if (AppData.UserData != null)
            {
                NameTextBlock.Text = AppData.UserData.Name;
                BirthDateDP.SelectedDate = AppData.UserData.DateBrith;
                ThirdNameTextBlock.Text = AppData.UserData.ThirdName;
                Description.Text = AppData.UserData.Description;
                Inn.Text = AppData.UserData.Inn;
            }

            // Отображаем фото
            DisplayPhoto(AppData.CurrentUser.Photo);
        }

        private void DisplayPhoto(byte[] photoData)
        {
            if (photoData != null && photoData.Length > 0)
            {
                try
                {
                    using (var stream = new MemoryStream(photoData))
                    {
                        var bitmapImage = new BitmapImage();
                        bitmapImage.BeginInit();
                        bitmapImage.StreamSource = stream;
                        bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                        bitmapImage.EndInit();
                        image.Source = bitmapImage;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка загрузки фото: {ex.Message}");
                    image.Source = null;
                }
            }
            else
            {
                image.Source = null;
            }
        }

        private async void SelectImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openDialog.Title = "Выберите фотографию";

            if (openDialog.ShowDialog() == true)
            {
                try
                {
                    // Читаем файл
                    byte[] photoData = File.ReadAllBytes(openDialog.FileName);

                    // Находим пользователя в БД и обновляем
                    var user = AppData.db.User.Find(AppData.CurrentUser.ID);
                    if (user != null)
                    {
                        user.Photo = photoData;

                        // Сохраняем изменения
                        int saved = await AppData.db.SaveChangesAsync();

                        if (saved > 0)
                        {
                            // Обновляем CurrentUser
                            AppData.CurrentUser.Photo = photoData;

                            // Обновляем отображение
                            DisplayPhoto(photoData);

                            MessageBox.Show($"Фото успешно сохранено! Размер: {photoData.Length} байт", "Успех",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                        else
                        {
                            MessageBox.Show("Фото не было сохранено", "Внимание",
                                          MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке фото: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}