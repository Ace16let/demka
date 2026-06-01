using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using практическая_2.Classes;
using практическая_2.Models;

namespace практическая_2.Pages
{
    public partial class AdminPages : Page
    {
        public AdminPages()
        {
            InitializeComponent();
            LoadUserData();
            LoadUserPhoto();
        }

        private void Btn_click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddUser());
        }

        private void Btn_click_reduct(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UriAdmin());
        }

        private void LoadUserData()
        {
            if (AppData.CurrentUser != null)
            {
                // Перезагружаем данные пользователя из БД
                var userFromDb = AppData.db.User.FirstOrDefault(u => u.ID == AppData.CurrentUser.ID);
                if (userFromDb != null)
                {
                    AppData.CurrentUser = userFromDb;
                }

                var selfData = AppData.db.SelfData.FirstOrDefault(sd => sd.UserID == AppData.CurrentUser.ID);

                NameTextBlock.Text = selfData?.Name ?? "Нет данных";
                SecondNameTextBlock.Text = selfData?.SecondName ?? "Нет данных";
            }
        }

        private void LoadUserPhoto()
        {
            if (AppData.CurrentUser != null)
            {
                // Перезагружаем фото из БД
                var userFromDb = AppData.db.User.FirstOrDefault(u => u.ID == AppData.CurrentUser.ID);

                if (userFromDb != null && userFromDb.Photo != null && userFromDb.Photo.Length > 0)
                {
                    try
                    {
                        using (var stream = new MemoryStream(userFromDb.Photo))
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
                        await AppData.db.SaveChangesAsync();

                        // Обновляем CurrentUser
                        AppData.CurrentUser.Photo = photoData;

                        // Обновляем отображение
                        LoadUserPhoto();

                        MessageBox.Show("Фото успешно сохранено в базе данных!", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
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