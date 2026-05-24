using System.Windows;
using System.Windows.Controls;

namespace WpfThemes.Demo.Pages
{
    [Demo("Showcase", "Badged", order: 1)]
    public partial class BadgedDemo : UserControl
    {
        private int _n;
        public BadgedDemo() { InitializeComponent(); }
        private void Bump_Click(object sender, RoutedEventArgs e) { _n++; Liver.Badge = _n.ToString(); }
    }
}
