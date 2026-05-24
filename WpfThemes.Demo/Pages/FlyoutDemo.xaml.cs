using System.Windows;
using System.Windows.Controls;

namespace WpfThemes.Demo.Pages
{
    [Demo("Showcase", "Flyout", order: 6)]
    public partial class FlyoutDemo : UserControl
    {
        public FlyoutDemo() { InitializeComponent(); }
        private void Open_Click(object sender, RoutedEventArgs e)
        {
            new Windows.FlyoutDemoWindow { Owner = Window.GetWindow(this) }.Show();
        }
    }
}
