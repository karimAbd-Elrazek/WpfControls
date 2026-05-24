using System.Windows;
using System.Windows.Controls;
using WpfThemes.Controls;

namespace WpfThemes.Demo.Pages
{
    [Demo("Showcase", "Flipper", order: 2)]
    public partial class FlipperDemo : UserControl
    {
        public FlipperDemo() { InitializeComponent(); }
        private void Flip_Click(object sender, RoutedEventArgs e) => Flipper.FlipCommand.Execute(null, MyFlipper);
    }
}
