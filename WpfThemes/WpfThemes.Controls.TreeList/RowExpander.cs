using System.Windows;
using System.Windows.Controls;

namespace WpfThemes.Controls.TreeList
{
	public class RowExpander : Control
	{
		static RowExpander()
		{
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RowExpander), new FrameworkPropertyMetadata(typeof(RowExpander)));
		}
	}
}
