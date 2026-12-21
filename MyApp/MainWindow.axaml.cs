using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Xml.Linq;
using Avalonia.Styling;

namespace MyApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void SayHello_Click(object? sender, RoutedEventArgs e)
        {
            var name = NameBox.Text?.Trim();
            GreetingText.Text = string.IsNullOrWhiteSpace(name) ? "Hello, Avalonia!" : $"Hello, {name}!";
        }

        private void Light_Click(object? sender, RoutedEventArgs e)
        {
            if (Application.Current is { } app)
            {
                app.RequestedThemeVariant = ThemeVariant.Light;
            }
        }
        private void Dark_Click(object? sender, RoutedEventArgs e)
        {
            if (Application.Current is { } app)
            {
                app.RequestedThemeVariant = ThemeVariant.Dark;
            }
        }
    }
}