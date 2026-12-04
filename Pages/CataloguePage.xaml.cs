using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using UP_02.models;

namespace UP_02.Pages
{
    /// <summary>
    /// Страница каталога товаров.
    /// Отображает карточки товаров с поиском, фильтрацией и сортировкой.
    /// Панель управления видна только менеджеру и администратору.
    /// </summary>
    public partial class CataloguePage : Page
    {
        /// <summary>Полный список товаров из БД (источник для поиска и фильтра).</summary>
        private List<Products> _allProducts;

        public CataloguePage()
        {
            InitializeComponent();
            Loaded += CataloguePage_Loaded;
        }

        /// <summary>
        /// Загружает товары, настраивает панель и заполняет фильтры.
        /// </summary>
        private void CataloguePage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
            InitializeComboBoxes();
            ShowSearch();
        }

        /// <summary>
        /// Настраивает видимость панели управления по роли пользователя.
        /// Администратор (1) и Менеджер (2) — панель видна, остальные — нет.
        /// </summary>
        private void ShowSearch()
        {
            if (Core.CurrentUser != null)
            {
                if (Core.CurrentUser.RoleID == 1) // Администратор
                {
                    controlPanel.Visibility = Visibility.Visible;
                    addProductButton.Visibility = Visibility.Visible;
                    ordersButton.Visibility = Visibility.Visible;
                }
                else if (Core.CurrentUser.RoleID == 2) // Менеджер
                {
                    controlPanel.Visibility = Visibility.Visible;
                    addProductButton.Visibility = Visibility.Collapsed;
                    ordersButton.Visibility = Visibility.Collapsed;
                }
                else // Клиент
                {
                    controlPanel.Visibility = Visibility.Collapsed;
                }
            }
            else // Гость
            {
                controlPanel.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Загружает все товары из БД вместе со связанными данными.
        /// </summary>
        private void LoadProducts()
        {
            try
            {
                _allProducts = Core.Context.Products
                    .Include("Categories")
                    .Include("Manufacturers")
                    .Include("Providers")
                    .Include("UnitsOfMeasurement")
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Не удалось загрузить товары из базы данных.\n{ex.Message}",
                    "Ошибка загрузки данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
                _allProducts = new List<Products>();
            }

            productsLB.ItemsSource = _allProducts;
        }

        /// <summary>
        /// Заполняет выпадающие списки диапазонов скидки и сортировки.
        /// </summary>
        private void InitializeComboBoxes()
        {
            // Диапазоны скидки
            if (discountCB.Items.Count == 0)
            {
                discountCB.Items.Add("Все диапазоны");
                discountCB.Items.Add("0-11,99%");
                discountCB.Items.Add("12-18,99%");
                discountCB.Items.Add("19% и более");
            }
            discountCB.SelectedIndex = 0;

            // Поле сортировки
            if (sortCB.Items.Count == 0)
            {
                sortCB.Items.Add("По количеству");
                sortCB.Items.Add("По цене");
                sortCB.Items.Add("По скидке");
            }
            sortCB.SelectedIndex = 0;

            // Направление сортировки
            if (sortDirectionCB.Items.Count == 0)
            {
                sortDirectionCB.Items.Add("Возрастание");
                sortDirectionCB.Items.Add("Убывание");
            }
            sortDirectionCB.SelectedIndex = 0;
        }

        /// <summary>
        /// Поиск по тексту в реальном времени.
        /// </summary>
        private void searchTB_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFiltersAndSearch();
        }

        /// <summary>
        /// Фильтр по диапазону скидки.
        /// </summary>
        private void discountCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltersAndSearch();
        }

        /// <summary>
        /// Выбор поля сортировки.
        /// </summary>
        private void sortCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltersAndSearch();
        }

        /// <summary>
        /// Выбор направления сортировки.
        /// </summary>
        private void sortDirectionCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltersAndSearch();
        }

        /// <summary>
        /// Применяет поиск, фильтр и сортировку совместно и обновляет список.
        /// </summary>
        private void ApplyFiltersAndSearch()
        {
            // Защита от вызова до загрузки данных
            if (_allProducts == null)
                return;

            IEnumerable<Products> result = _allProducts;

            // 1. Поиск по всем текстовым полям
            string searchText = searchTB.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(searchText))
            {
                result = result.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(searchText)) ||
                    (p.Description != null && p.Description.ToLower().Contains(searchText)) ||
                    (p.Categories.Name != null && p.Categories.Name.ToLower().Contains(searchText)) ||
                    (p.Manufacturers.Name != null && p.Manufacturers.Name.ToLower().Contains(searchText)) ||
                    (p.Providers.Name != null && p.Providers.Name.ToLower().Contains(searchText)));
            }

            // 2. Фильтр по диапазону скидки
            switch (discountCB.SelectedIndex)
            {
                case 1: // 0-11,99%
                    result = result.Where(p => p.Discount >= 0 && p.Discount < 12);
                    break;
                case 2: // 12-18,99%
                    result = result.Where(p => p.Discount >= 12 && p.Discount < 19);
                    break;
                case 3: // 19% и более
                    result = result.Where(p => p.Discount >= 19);
                    break;
            }

            // 3. Сортировка (поле + направление)
            bool ascending = sortDirectionCB.SelectedIndex == 0;
            switch (sortCB.SelectedIndex)
            {
                case 0: // Количество
                    result = ascending ? result.OrderBy(p => p.QuantityInStock) : result.OrderByDescending(p => p.QuantityInStock);
                    break;
                case 1: // Цена
                    result = ascending ? result.OrderBy(p => p.Price) : result.OrderByDescending(p => p.Price);
                    break;
                case 2: // Скидка
                    result = ascending ? result.OrderBy(p => p.Discount) : result.OrderByDescending(p => p.Discount);
                    break;
            }

            productsLB.ItemsSource = result.ToList();
        }

        /// <summary>
        /// Клик по карточке товара — переход на страницу редактирования (только администратор).
        /// </summary>
        private void productsLB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Core.CurrentUser == null || Core.CurrentUser.RoleID != 1)
            {
                productsLB.SelectedIndex = -1;
                return;
            }

            Products selectedProduct = productsLB.SelectedItem as Products;
            if (selectedProduct == null)
                return;

            productsLB.SelectedIndex = -1;
            NavigationService.Navigate(new AddEditProductPage(selectedProduct));
        }

        /// <summary>
        /// Переход на страницу добавления нового товара (только администратор).
        /// </summary>
        private void addProductButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditProductPage(null));
        }

        /// <summary>
        /// Переход на страницу заказов (олько администратор).
        /// </summary>
        private void ordersButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditOrderPage());
        }
    }
}