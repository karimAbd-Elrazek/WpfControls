using System.Windows;
using System.Windows.Input;

namespace WpfThemes.Controls.Dialogs
{
	public class CustomDialog : BaseDialog
	{
		public CustomDialog()
			: this(null, null)
		{
			base.PreviewKeyDown += delegate(object _, KeyEventArgs args)
			{
				try
				{
					if (args.Key == Key.Escape)
					{
						ThemedWindow obj = Window.GetWindow(this) as ThemedWindow;
						if (obj != null)
						{
							obj.HideMetroDialogAsync(this);
						}
					}
				}
				catch
				{
				}
			};
		}

		public CustomDialog(ThemedWindow parentWindow)
			: this(parentWindow, null)
		{
		}

		public CustomDialog(MetroDialogSettings settings)
			: this(null, settings)
		{
		}

		public CustomDialog(ThemedWindow parentWindow, MetroDialogSettings settings)
			: base(parentWindow, settings)
		{
		}
	}
}
