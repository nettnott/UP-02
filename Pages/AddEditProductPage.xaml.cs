using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using UP_02.Helpers;
using UP_02.models;

namespace UP_02.Pages
{
    /// <summary>
    /// Страница добавления и редактирования товара (велосипеда).
    /// Реализует полный CRUD с валидацией, загрузкой фото и проверкой заказов.
    /// </summary>
    public partial class AddEditProductPage : Page
    {
        /// <summary>Текущий редактируемый товар.</summary>
        private Products _currentProduct = new Products();

        /// <summary>Путь к фото в текущей сессии (относительный).</summary>
        private string _imagePath = null;

        /// <summary>
        /// Конструктор страницы.
        /// Если передан товар — открывается в режиме редактирования, иначе — добавления.
        /// </summary>
        /// <param name="selectedProduct">Товар для редактирования или null для добавления.</param>
        public AddEditProductPage(Products selectedProduct)
        {
            InitializeComponent();

            // Заполняем ComboBox'ы справочниками из БД
            CBCategory.ItemsSource = Core.Context.Categories.ToList();
            CBCategory.DisplayMemberPath = "Name";

            CBManufacturer.ItemsSource = Core.Context.Manufacturers.ToList();
            CBManufacturer.DisplayMemberPath = "Name";

            CBProvider.ItemsSource = Core.Context.Providers.ToList();
            CBProvider.DisplayMemberPath = "Name";

            CBUnit.ItemsSource = Core.Context.UnitsOfMeasurement.ToList();
            CBUnit.DisplayMemberPath = "Name";

            // Если редактируем — подхватываем данные
            if (selectedProduct != null)
            {
                _currentProduct = selectedProduct;
                _imagePath = selectedProduct.Image;
                ButtonDelete.Visibility = Visibility.Visible;
            }
            else
            {
                ButtonDelete.Visibility = Visibility.Collapsed;
            }

            DataContext = _currentProduct;

            // Загружаем превью фото
            UpdatePhotoPreview();
        }

        /// <summary>
        /// Валидация поля цены: только цифры и одна точка/запятая.
        /// </summary>
        private void TBPrice_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox tb = sender as TextBox;
            string newText = tb.Text + e.Text;

            bool isValid = double.TryParse(newText, out _) ||
                          ((e.Text == "," || e.Text == ".") &&
                           !tb.Text.Contains(",") && !tb.Text.Contains("."));

            e.Handled = !isValid;
        }

        /// <summary>
        /// Валидация поля скидки: только целые числа 0-100.
        /// </summary>
        private void TBDiscount_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            TextBox tb = sender as TextBox;
            string newText = tb.Text + e.Text;

            e.Handled = !int.TryParse(newText, out int value) || value > 100;
        }

        /// <summary>
        /// Валидация поля количества: только целые неотрицательные числа.
        /// </summary>
        private void TBQuantity_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !int.TryParse(e.Text, out _);
        }

        /// <summary>
        /// Обновляет изображение на форме в зависимости от _imagePath.
        /// Если фото нет — показывает заглушку picture.png из ресурсов.
        /// </summary>
        private void UpdatePhotoPreview()
        {
            if (string.IsNullOrWhiteSpace(_imagePath))
            {
                IMGProduct.Source = new BitmapImage(
                    new Uri("pack://application:,,,/Resources/picture.png"));
            }
            else
            {
                string fullPath = GetFullImagePath(_imagePath);
                if (File.Exists(fullPath))
                {
                    IMGProduct.Source = new BitmapImage(
                        new Uri(fullPath, UriKind.Absolute));
                }
                else
                {
                    IMGProduct.Source = new BitmapImage(
                        new Uri("pack://application:,,,/Resources/picture.png"));
                }
            }
        }

        /// <summary>
        /// Превращает относительный путь из БД в абсолютный (относительно папки .exe).
        /// </summary>
        private string GetFullImagePath(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath))
                return null;

            if (Path.IsPathRooted(relativePath))
                return relativePath;

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
        }

        /// <summary>
        /// Ресайзит изображение до заданных размеров и сохраняет как PNG.
        /// </summary>
        private void ResizeAndSave(string sourcePath, string destPath, int width, int height)
        {
            BitmapImage source = new BitmapImage();
            source.BeginInit();
            source.CacheOption = BitmapCacheOption.OnLoad;
            source.UriSource = new Uri(sourcePath, UriKind.Absolute);
            source.EndInit();
            source.Freeze();

            DrawingVisual visual = new DrawingVisual();
            using (DrawingContext dc = visual.RenderOpen())
            {
                dc.DrawImage(source, new Rect(0, 0, width, height));
            }

            RenderTargetBitmap target = new RenderTargetBitmap(
                width, height, 96, 96, PixelFormats.Pbgra32);
            target.Render(visual);

            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(target));

            using (FileStream fs = new FileStream(destPath, FileMode.Create))
            {
                encoder.Save(fs);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Загрузить фото".
        /// </summary>
        private void ButtonLoadPhoto_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Выберите фото товара"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);

                    string fileName = $"product_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    string fullPath = Path.Combine(folder, fileName);

                    ResizeAndSave(dialog.FileName, fullPath, 300, 200);

                    _imagePath = Path.Combine("Images", fileName);

                    UpdatePhotoPreview();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось загрузить фото: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Обработчик кнопки "Удалить фото".
        /// </summary>
        private void ButtonDeletePhoto_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(_imagePath))
                {
                    string fullPath = GetFullImagePath(_imagePath);
                    if (File.Exists(fullPath))
                        File.Delete(fullPath);
                }

                _imagePath = null;
                UpdatePhotoPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось удалить фото: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Сохранить".
        /// </summary>
        private void ButtonSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBName.Text) ||
                string.IsNullOrWhiteSpace(TBPrice.Text) ||
                CBCategory.SelectedValue == null ||
                CBManufacturer.SelectedValue == null ||
                CBProvider.SelectedValue == null ||
                CBUnit.SelectedValue == null)
            {
                MessageBox.Show("Не все обязательные данные заполнены!",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(TBPrice.Text, out decimal validatedPrice) || validatedPrice < 0)
            {
                MessageBox.Show("Цена должна быть положительным числом!",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TBDiscount.Text, out int validatedDiscount) ||
                validatedDiscount < 0 || validatedDiscount > 100)
            {
                MessageBox.Show("Скидка должна быть целым числом от 0 до 100!",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(TBQuantity.Text, out int validatedQuantity) || validatedQuantity < 0)
            {
                MessageBox.Show("Количество должно быть целым неотрицательным числом!",
                    "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _currentProduct.Name = TBName.Text.Trim();
            _currentProduct.Description = TBDescription.Text;
            _currentProduct.Price = validatedPrice;
            _currentProduct.Discount = validatedDiscount;
            _currentProduct.QuantityInStock = validatedQuantity;
            _currentProduct.CategoryID = (int)CBCategory.SelectedValue;
            _currentProduct.ManufacturerID = (int)CBManufacturer.SelectedValue;
            _currentProduct.ProviderID = (int)CBProvider.SelectedValue;
            _currentProduct.UnitID = (int)CBUnit.SelectedValue;
            _currentProduct.Image = _imagePath;

            if (_currentProduct.ID == 0)
            {
                _currentProduct.ItemNumber = ItemNumberHelper.Generate();
                Core.Context.Products.Add(_currentProduct);
            }

            try
            {
                Core.Context.SaveChanges();

                MessageBox.Show("Данные успешно сохранены!",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService?.GoBack();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                var sb = new StringBuilder();
                foreach (var ent in ex.EntityValidationErrors)
                    foreach (var err in ent.ValidationErrors)
                        sb.AppendLine($"{err.PropertyName}: {err.ErrorMessage}");

                MessageBox.Show(sb.ToString(),
                    "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException != null ? ex.InnerException.Message : ex.Message,
                    "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Обработчик кнопки "Удалить".
        /// </summary>
        private void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            bool isInOrder = Core.Context.ProductsOrders
                .Any(op => op.ProductID == _currentProduct.ID);

            if (isInOrder)
            {
                MessageBox.Show(
                    "Нельзя удалить товар, который присутствует в заказе. " +
                    "Сначала удалите товар из соответствующих заказов.",
                    "Удаление невозможно", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить товар \"{_currentProduct.Name}\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(_currentProduct.Image))
                    {
                        string fullPath = GetFullImagePath(_currentProduct.Image);
                        if (File.Exists(fullPath))
                            File.Delete(fullPath);
                    }

                    Core.Context.Products.Remove(_currentProduct);
                    Core.Context.SaveChanges();

                    MessageBox.Show("Товар успешно удалён.",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService?.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.InnerException != null ? ex.InnerException.Message : ex.Message,
                        "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Обработчик кнопки "Назад".
        /// </summary>
        private void ButtonBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}