using System.Linq;
using System.Windows;
using WpfThemes.Controls;

namespace WpfThemes.Demo.Windows
{
    public partial class FlyoutDemoWindow : ThemedWindow
    {
        public FlyoutDemoWindow() { InitializeComponent(); }

        private Flyout Get(Position p) => Flyouts.Items.OfType<Flyout>().FirstOrDefault(f => f.Position == p);
        private void ToggleLeft_Click(object s, RoutedEventArgs e)   { var f = Get(Position.Left);   if (f != null) f.IsOpen = !f.IsOpen; }
        private void ToggleRight_Click(object s, RoutedEventArgs e)  { var f = Get(Position.Right);  if (f != null) f.IsOpen = !f.IsOpen; }
        private void ToggleTop_Click(object s, RoutedEventArgs e)    { var f = Get(Position.Top);    if (f != null) f.IsOpen = !f.IsOpen; }
        private void ToggleBottom_Click(object s, RoutedEventArgs e) { var f = Get(Position.Bottom); if (f != null) f.IsOpen = !f.IsOpen; }
    }
}
