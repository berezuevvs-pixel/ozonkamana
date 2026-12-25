using System.Windows;
using System.Windows.Controls;

namespace OzonWarehouseApp
{
    public class InputDialog : Window
    {
        public string Value { get; private set; }
        private TextBox _txt;

        public InputDialog(string prompt, string hint, string defaultValue)
        {
            Title = "Ввод";
            Width = 420;
            Height = 210;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            Background = System.Windows.Media.Brushes.WhiteSmoke;

            var grid = new Grid { Margin = new Thickness(20) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var lblPrompt = new TextBlock
            {
                Text = prompt,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(0, 0, 0, 10),
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetRow(lblPrompt, 0);
            grid.Children.Add(lblPrompt);

            _txt = new TextBox
            {
                Text = defaultValue ?? "",
                Height = 38,
                VerticalContentAlignment = VerticalAlignment.Center,
                FontSize = 14
            };
            Grid.SetRow(_txt, 1);
            grid.Children.Add(_txt);

            var lblHint = new TextBlock
            {
                Text = hint ?? "",
                FontSize = 11,
                Foreground = System.Windows.Media.Brushes.Gray,
                Margin = new Thickness(0, 8, 0, 0),
                TextWrapping = TextWrapping.Wrap
            };
            Grid.SetRow(lblHint, 2);
            grid.Children.Add(lblHint);

            var panel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(0, 12, 0, 0)
            };

            var btnOk = new Button
            {
                Content = "OK",
                Width = 90,
                Height = 36,
                Margin = new Thickness(0, 0, 8, 0)
            };
            btnOk.Click += BtnOk_Click;

            var btnCancel = new Button
            {
                Content = "Отмена",
                Width = 90,
                Height = 36
            };
            btnCancel.Click += BtnCancel_Click;

            panel.Children.Add(btnOk);
            panel.Children.Add(btnCancel);
            Grid.SetRow(panel, 3);
            grid.Children.Add(panel);

            Content = grid;

            Loaded += (s, e) => { _txt.Focus(); _txt.SelectAll(); };
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            Value = _txt.Text.Trim();
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}