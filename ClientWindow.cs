using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using OzonWarehouseApp.Data;
using OzonWarehouseApp.Models;

namespace OzonWarehouseApp
{
    public class ClientWindow : Window
    {
        private List<ProductOnSale> _products = new List<ProductOnSale>();
        private List<CartItem> _cart = new List<CartItem>();

        private DataGrid _gridProducts;
        private DataGrid _gridCart;
        private ComboBox _cmbProduct;
        private TextBox _txtQty;
        private TextBlock _lblTotal;
        private TextBlock _lblStatus;

        public ClientWindow()
        {
            Title = "Клиент — витрина";
            Width = 980;
            Height = 620;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            Background = System.Windows.Media.Brushes.WhiteSmoke;

            var main = new Grid { Margin = new Thickness(16) };
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Заголовок
            var header = new TextBlock
            {
                Text = "Витрина: выберите товары и оформите заказ",
                FontSize = 16,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 12)
            };
            Grid.SetRow(header, 0);
            main.Children.Add(header);

            // Центральная часть: две таблицы
            var content = new Grid();
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(16) });
            content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            // Левая: товары
            var leftPanel = new Grid();
            leftPanel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            leftPanel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var lblProd = new TextBlock { Text = "Ассортимент (доступно на складах)", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 6) };
            Grid.SetRow(lblProd, 0);
            leftPanel.Children.Add(lblProd);

            _gridProducts = new DataGrid
            {
                AutoGenerateColumns = false,
                IsReadOnly = true,
                CanUserAddRows = false,
                SelectionMode = DataGridSelectionMode.Single,
                RowHeight = 34,
                Background = System.Windows.Media.Brushes.White
            };
            _gridProducts.Columns.Add(new DataGridTextColumn { Header = "Артикул", Binding = new System.Windows.Data.Binding("OfferId"), Width = 100 });
            _gridProducts.Columns.Add(new DataGridTextColumn { Header = "Название", Binding = new System.Windows.Data.Binding("Name"), Width = 140 });
            _gridProducts.Columns.Add(new DataGridTextColumn { Header = "Цена, ₽", Binding = new System.Windows.Data.Binding("Price"), Width = 80 });
            _gridProducts.Columns.Add(new DataGridTextColumn { Header = "Свободно", Binding = new System.Windows.Data.Binding("FreeStock"), Width = 80 });
            Grid.SetRow(_gridProducts, 1);
            leftPanel.Children.Add(_gridProducts);

            Grid.SetColumn(leftPanel, 0);
            content.Children.Add(leftPanel);

            // Правая: корзина + добавление
            var rightPanel = new Grid();
            rightPanel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            rightPanel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            rightPanel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var lblCart = new TextBlock { Text = "Корзина", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 6) };
            Grid.SetRow(lblCart, 0);
            rightPanel.Children.Add(lblCart);

            // Панель добавления в корзину
            var addPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };
            _cmbProduct = new ComboBox { Width = 180, Height = 32, DisplayMemberPath = "Name", SelectedValuePath = "ProductId" };
            _txtQty = new TextBox { Width = 60, Height = 32, Margin = new Thickness(6, 0, 6, 0), VerticalContentAlignment = VerticalAlignment.Center };
            var btnAdd = new Button { Content = "➕ В корзину", Width = 110, Height = 32 };
            btnAdd.Click += BtnAddToCart_Click;

            addPanel.Children.Add(_cmbProduct);
            addPanel.Children.Add(_txtQty);
            addPanel.Children.Add(btnAdd);
            Grid.SetRow(addPanel, 1);
            rightPanel.Children.Add(addPanel);

            _gridCart = new DataGrid
            {
                AutoGenerateColumns = false,
                IsReadOnly = true,
                CanUserAddRows = false,
                RowHeight = 34,
                Background = System.Windows.Media.Brushes.White
            };
            _gridCart.Columns.Add(new DataGridTextColumn { Header = "Товар", Binding = new System.Windows.Data.Binding("Product.Name"), Width = 180 });
            _gridCart.Columns.Add(new DataGridTextColumn { Header = "Кол-во", Binding = new System.Windows.Data.Binding("Quantity"), Width = 70 });
            _gridCart.Columns.Add(new DataGridTextColumn { Header = "Сумма", Binding = new System.Windows.Data.Binding("Product.Price"), Width = 90 });
            Grid.SetRow(_gridCart, 2);
            rightPanel.Children.Add(_gridCart);

            Grid.SetColumn(rightPanel, 2);
            content.Children.Add(rightPanel);

            Grid.SetRow(content, 1);
            main.Children.Add(content);

            // Нижняя панель: итог и кнопка заказа
            var footer = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0) };
            _lblTotal = new TextBlock { Text = "Итого: 0 ₽", FontSize = 15, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 0, 16, 0) };
            var btnOrder = new Button { Content = "✅ Оформить заказ", Width = 160, Height = 36 };
            btnOrder.Click += BtnPlaceOrder_Click;
            var btnClear = new Button { Content = "Очистить корзину", Width = 150, Height = 36, Margin = new Thickness(8, 0, 0, 0) };
            btnClear.Click += (s, e) => { _cart.Clear(); RefreshCart(); };

            footer.Children.Add(_lblTotal);
            footer.Children.Add(btnClear);
            footer.Children.Add(btnOrder);
            Grid.SetRow(footer, 2);
            main.Children.Add(footer);

            _lblStatus = new TextBlock { Text = "Готово к работе", Foreground = System.Windows.Media.Brushes.Gray, Margin = new Thickness(0, 8, 0, 0) };
            Grid.SetRow(_lblStatus, 3);
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            main.Children.Add(_lblStatus);

            Content = main;

            Loaded += (s, e) => LoadProducts();
        }

        private void LoadProducts()
        {
            _products = Database.GetProductsOnSale();
            _gridProducts.ItemsSource = _products;
            _cmbProduct.ItemsSource = _products;
        }

        private void RefreshCart()
        {
            _gridCart.ItemsSource = null;
            _gridCart.ItemsSource = _cart;
            decimal total = 0;
            foreach (var c in _cart) total += c.Product.Price * c.Quantity;
            _lblTotal.Text = "Итого: " + total.ToString("N0") + " ₽";
        }

        private void BtnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            if (_cmbProduct.SelectedValue == null)
            {
                _lblStatus.Text = "Выберите товар";
                return;
            }
            int qty;
            if (!int.TryParse(_txtQty.Text, out qty) || qty <= 0)
            {
                _lblStatus.Text = "Введите корректное количество";
                return;
            }
            long pid = Convert.ToInt64(_cmbProduct.SelectedValue);
            ProductOnSale prod = null;
            foreach (var p in _products) if (p.ProductId == pid) { prod = p; break; }
            if (prod == null) return;

            if (qty > prod.FreeStock)
            {
                _lblStatus.Text = "Недостаточно на складе: доступно " + prod.FreeStock;
                return;
            }

            // Если уже в корзине — увеличиваем
            CartItem existing = null;
            foreach (var c in _cart) if (c.Product.ProductId == pid) { existing = c; break; }
            if (existing != null)
            {
                if (existing.Quantity + qty > prod.FreeStock)
                {
                    _lblStatus.Text = "Суммарно в корзине больше, чем есть на складе (" + prod.FreeStock + ")";
                    return;
                }
                existing.Quantity += qty;
            }
            else
            {
                _cart.Add(new CartItem { Product = prod, Quantity = qty });
            }

            RefreshCart();
            _lblStatus.Text = "Добавлено в корзину: " + prod.Name + " x" + qty;
        }

        private void BtnPlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (_cart.Count == 0)
            {
                _lblStatus.Text = "Корзина пуста";
                return;
            }

            string err = Database.PlaceClientOrder(_cart, "Клиент");
            if (err != null)
            {
                _lblStatus.Text = err;
                return;
            }

            _cart.Clear();
            RefreshCart();
            LoadProducts();
            _lblStatus.Text = "Заказ успешно оформлен и списан со склада!";
        }
    }
}