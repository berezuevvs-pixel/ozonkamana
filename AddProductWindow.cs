using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using OzonWarehouseApp.Models;

namespace OzonWarehouseApp
{
    public class AddProductWindow : Window
    {
        public string OfferId { get; private set; }
        public string ProductName { get; private set; }
        public decimal Price { get; private set; }
        public long WarehouseId { get; private set; }
        public int InitialQuantity { get; private set; }

        private TextBox _txtOffer;
        private TextBox _txtName;
        private TextBox _txtPrice;
        private TextBox _txtQty;
        private ComboBox _cmbWarehouse;

        public AddProductWindow(List<Warehouse> warehouses)
        {
            Title = "Новый товар";
            Width = 420;
            Height = 440;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            Background = System.Windows.Media.Brushes.WhiteSmoke;

            var grid = new Grid { Margin = new Thickness(20) };
            for (int i = 0; i < 9; i++) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            int row = 0;

            var lbl1 = new TextBlock { Text = "Артикул (OfferId)", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 4) };
            Grid.SetRow(lbl1, row++); grid.Children.Add(lbl1);
            _txtOffer = new TextBox { Height = 36, VerticalContentAlignment = VerticalAlignment.Center };
            Grid.SetRow(_txtOffer, row++); grid.Children.Add(_txtOffer);

            var lbl2 = new TextBlock { Text = "Название", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 4) };
            Grid.SetRow(lbl2, row++); grid.Children.Add(lbl2);
            _txtName = new TextBox { Height = 36, VerticalContentAlignment = VerticalAlignment.Center };
            Grid.SetRow(_txtName, row++); grid.Children.Add(_txtName);

            var lbl3 = new TextBlock { Text = "Цена, ₽", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 4) };
            Grid.SetRow(lbl3, row++); grid.Children.Add(lbl3);
            _txtPrice = new TextBox { Height = 36, VerticalContentAlignment = VerticalAlignment.Center };
            Grid.SetRow(_txtPrice, row++); grid.Children.Add(_txtPrice);

            var lbl4 = new TextBlock { Text = "Склад", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 4) };
            Grid.SetRow(lbl4, row++); grid.Children.Add(lbl4);
            _cmbWarehouse = new ComboBox
            {
                Height = 36,
                DisplayMemberPath = "Name",
                SelectedValuePath = "Id",
                ItemsSource = warehouses
            };
            if (warehouses != null && warehouses.Count > 0)
                _cmbWarehouse.SelectedIndex = 0;
            Grid.SetRow(_cmbWarehouse, row++); grid.Children.Add(_cmbWarehouse);

            var lbl5 = new TextBlock { Text = "Начальное количество на складе", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 4) };
            Grid.SetRow(lbl5, row++); grid.Children.Add(lbl5);
            _txtQty = new TextBox { Height = 36, VerticalContentAlignment = VerticalAlignment.Center, Text = "0" };
            Grid.SetRow(_txtQty, row++); grid.Children.Add(_txtQty);

            var panel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 16, 0, 0)
            };

            var btnOk = new Button { Content = "Сохранить", Width = 110, Height = 36, Margin = new Thickness(0, 0, 8, 0) };
            btnOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_txtOffer.Text) || string.IsNullOrWhiteSpace(_txtName.Text))
                {
                    MessageBox.Show("Введите артикул и название");
                    return;
                }
                if (_cmbWarehouse.SelectedValue == null)
                {
                    MessageBox.Show("Выберите склад");
                    return;
                }

                decimal price;
                if (!decimal.TryParse(_txtPrice.Text, out price)) price = 0;

                int qty;
                if (!int.TryParse(_txtQty.Text, out qty) || qty < 0) qty = 0;

                OfferId = _txtOffer.Text.Trim();
                ProductName = _txtName.Text.Trim();
                Price = price;
                WarehouseId = System.Convert.ToInt64(_cmbWarehouse.SelectedValue);
                InitialQuantity = qty;
                DialogResult = true;
            };

            var btnCancel = new Button { Content = "Отмена", Width = 90, Height = 36 };
            btnCancel.Click += (s, e) => DialogResult = false;

            panel.Children.Add(btnOk);
            panel.Children.Add(btnCancel);
            Grid.SetRow(panel, row++);
            grid.Children.Add(panel);

            Content = grid;
            Loaded += (s, e) => _txtOffer.Focus();
        }
    }
}