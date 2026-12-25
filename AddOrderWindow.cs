using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using OzonWarehouseApp.Models;

namespace OzonWarehouseApp
{
    public class AddOrderWindow : Window
    {
        public string OrderNumber { get; private set; }
        public string OrderDate { get; private set; }
        public string Status { get; private set; }
        public long ProductId { get; private set; }
        public int Quantity { get; private set; }

        private TextBox _txtNum;
        private TextBox _txtDate;
        private ComboBox _cmbStatus;
        private ComboBox _cmbProduct;
        private TextBox _txtQty;

        public AddOrderWindow(List<Product> products)
        {
            Title = "Новый заказ";
            Width = 460;
            Height = 440;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            Background = System.Windows.Media.Brushes.WhiteSmoke;

            var grid = new Grid { Margin = new Thickness(20) };
            for (int i = 0; i < 11; i++) grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            int row = 0;

            var lbl1 = new TextBlock { Text = "Номер заказа", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 4) };
            Grid.SetRow(lbl1, row++); grid.Children.Add(lbl1);
            _txtNum = new TextBox { Height = 36, VerticalContentAlignment = VerticalAlignment.Center };
            Grid.SetRow(_txtNum, row++); grid.Children.Add(_txtNum);

            var lbl2 = new TextBlock { Text = "Дата (ГГГГ-ММ-ДД)", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 4) };
            Grid.SetRow(lbl2, row++); grid.Children.Add(lbl2);
            _txtDate = new TextBox { Height = 36, VerticalContentAlignment = VerticalAlignment.Center, Text = System.DateTime.Now.ToString("yyyy-MM-dd") };
            Grid.SetRow(_txtDate, row++); grid.Children.Add(_txtDate);

            var lbl3 = new TextBlock { Text = "Статус", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 4) };
            Grid.SetRow(lbl3, row++); grid.Children.Add(lbl3);
            _cmbStatus = new ComboBox { Height = 36 };
            _cmbStatus.Items.Add("Новый");
            _cmbStatus.Items.Add("В сборке");
            _cmbStatus.Items.Add("Отправлен");
            _cmbStatus.Items.Add("Доставлен");
            _cmbStatus.Items.Add("Отменён");
            _cmbStatus.SelectedIndex = 0;
            Grid.SetRow(_cmbStatus, row++); grid.Children.Add(_cmbStatus);

            var lbl4 = new TextBlock { Text = "Товар", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 4) };
            Grid.SetRow(lbl4, row++); grid.Children.Add(lbl4);
            _cmbProduct = new ComboBox { Height = 36, DisplayMemberPath = "Name", SelectedValuePath = "Id", ItemsSource = products };
            Grid.SetRow(_cmbProduct, row++); grid.Children.Add(_cmbProduct);

            var lbl5 = new TextBlock { Text = "Количество", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 4) };
            Grid.SetRow(lbl5, row++); grid.Children.Add(lbl5);
            _txtQty = new TextBox { Height = 36, VerticalContentAlignment = VerticalAlignment.Center };
            Grid.SetRow(_txtQty, row++); grid.Children.Add(_txtQty);

            var panel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 16, 0, 0) };
            var btnOk = new Button { Content = "Сохранить", Width = 110, Height = 36, Margin = new Thickness(0, 0, 8, 0) };
            btnOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_txtNum.Text) || string.IsNullOrWhiteSpace(_txtDate.Text))
                {
                    MessageBox.Show("Введите номер и дату");
                    return;
                }
                if (_cmbProduct.SelectedValue == null)
                {
                    MessageBox.Show("Выберите товар");
                    return;
                }
                int q;
                if (!int.TryParse(_txtQty.Text, out q) || q <= 0)
                {
                    MessageBox.Show("Введите количество");
                    return;
                }
                OrderNumber = _txtNum.Text.Trim();
                OrderDate = _txtDate.Text.Trim();
                Status = _cmbStatus.SelectedItem != null ? _cmbStatus.SelectedItem.ToString() : "Новый";
                ProductId = System.Convert.ToInt64(_cmbProduct.SelectedValue);
                Quantity = q;
                DialogResult = true;
            };
            var btnCancel = new Button { Content = "Отмена", Width = 90, Height = 36 };
            btnCancel.Click += (s, e) => DialogResult = false;
            panel.Children.Add(btnOk); panel.Children.Add(btnCancel);
            Grid.SetRow(panel, row++); grid.Children.Add(panel);

            Content = grid;
            Loaded += (s, e) => _txtNum.Focus();
        }
    }
}