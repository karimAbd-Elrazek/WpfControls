using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfThemes.Controls;

namespace WpfThemes.Demo
{
    public partial class MainWindow : ThemedWindow
    {
        public MainWindow()
        {
            InitializeComponent();

            NavItems.ItemsSource = DemoRegistry.Grouped().ToList();

            ThemeSelector.ItemsSource = WpfThemes.ThemeManager.Themes.ToList();
            var current = WpfThemes.ThemeManager.Themes.FirstOrDefault(t => string.Equals(t.Name, "LightBlue", StringComparison.OrdinalIgnoreCase))
                          ?? WpfThemes.ThemeManager.Themes.FirstOrDefault();
            ThemeSelector.SelectedItem = current;

            Loaded += (_, __) => SelectFirstDemo();
        }

        private void SelectFirstDemo()
        {
            var firstRadio = FindFirstRadioButton(NavItems);
            if (firstRadio != null) firstRadio.IsChecked = true;
        }

        private static RadioButton FindFirstRadioButton(DependencyObject root)
        {
            for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(root); i++)
            {
                var c = System.Windows.Media.VisualTreeHelper.GetChild(root, i);
                if (c is RadioButton rb) return rb;
                var found = FindFirstRadioButton(c);
                if (found != null) return found;
            }
            return null;
        }

        private void Nav_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is DemoItem item)
            {
                var page = (UserControl)Activator.CreateInstance(item.PageType);
                DemoHost.Content = page;
            }
        }

        private void ThemeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!(ThemeSelector.SelectedItem is WpfThemes.Theme theme)) return;

            // App-level: replace the merged theme dictionary so app-scope DynamicResource lookups resolve to the new theme.
            var merged = Application.Current.Resources.MergedDictionaries;
            for (int i = merged.Count - 1; i >= 0; i--)
                if (merged[i].Contains("Theme.Name"))
                    merged.RemoveAt(i);
            merged.Add(new System.Windows.ResourceDictionary
            {
                Source = new Uri($"pack://application:,,,/WpfThemes;component/styles/themes/{theme.Name}.xaml", UriKind.Absolute)
            });

            // ThemedWindow.OnInitialized bakes the initial theme's keys directly into this Window's Resources
            // (via ThemeManager.ApplyResourceDictionary). Window-scope lookups hit those copies first and ignore
            // app-level changes — so we must overwrite them here too.
            WpfThemes.ThemeManager.ChangeTheme(this, theme);
        }
    }
}
