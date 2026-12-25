using System.Windows;
using System.Windows.Controls;

namespace OzonWarehouseApp
{
    public class AddWarehouseWindow : Window
    {
        public string WarehouseName { get; private set; }
        public string WarehouseAddress { get; private set; }

        private TextBox _txtName;
        private TextBox _txtAddr;

        public AddWarehouseWindow()
        {
            Title = "Новый склад";
            Width = 420;
            Height = 260;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            Background = System.Windows.Media.Brushes.WhiteSmoke;

            var grid = new Grid { Margin = new Thickness(20) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var lbl1 = new TextBlock { Text = "Название склада", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 4) };
            Grid.SetRow(lbl1, 0); grid.Children.Add(lbl1);

            _txtName = new TextBox { Height = 36, VerticalContentAlignment = VerticalAlignment.Center };
            Grid.SetRow(_txtName, 1); grid.Children.Add(_txtName);

            var lbl2 = new TextBlock { Text = "Адрес", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 10, 0, 4) };
            Grid.SetRow(lbl2, 2); grid.Children.Add(lbl2);

            _txtAddr = new TextBox { Height = 36, VerticalContentAlignment = VerticalAlignment.Center };
            Grid.SetRow(_txtAddr, 3); grid.Children.Add(_txtAddr);

            var panel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 16, 0, 0) };
            var btnOk = new Button { Content = "Сохранить", Width = 110, Height = 36, Margin = new Thickness(0, 0, 8, 0) };
            btnOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_txtName.Text))
                {
                    MessageBox.Show("Введите название склада");
                    return;
                }
                WarehouseName = _txtName.Text.Trim();
                WarehouseAddress = _txtAddr.Text.Trim();
                DialogResult = true;
            };
            var btnCancel = new Button { Content = "Отмена", Width = 90, Height = 36 };
            btnCancel.Click += (s, e) => DialogResult = false;
            panel.Children.Add(btnOk); panel.Children.Add(btnCancel);
            Grid.SetRow(panel, 4); grid.Children.Add(panel);

            Content = grid;
            Loaded += (s, e) => _txtName.Focus();
        }
    }
}