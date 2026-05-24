using System;
using System.Threading.Tasks;
using System.Windows;

namespace WpfThemes.Controls.Dialogs
{
	public class DialogCoordinator : IDialogCoordinator
	{
		public static readonly IDialogCoordinator Instance = new DialogCoordinator();

		public Task<string> ShowInputAsync(object context, string title, string message, MetroDialogSettings settings = null)
		{
			ThemedWindow metroWindow = GetMetroWindow(context);
			return metroWindow.Invoke(() => metroWindow.ShowInputAsync(title, message, settings));
		}

		public string ShowModalInputExternal(object context, string title, string message, MetroDialogSettings metroDialogSettings = null)
		{
			ThemedWindow metroWindow = GetMetroWindow(context);
			return metroWindow.ShowModalInputExternal(title, message, metroDialogSettings);
		}

		public Task<MessageDialogResult> ShowMessageAsync(object context, string title, string message, MessageDialogStyle style = MessageDialogStyle.Affirmative, MetroDialogSettings settings = null)
		{
			ThemedWindow metroWindow = GetMetroWindow(context);
			return metroWindow.Invoke(() => metroWindow.ShowMessageAsync(title, message, style, settings));
		}

		public MessageDialogResult ShowModalMessageExternal(object context, string title, string message, MessageDialogStyle style = MessageDialogStyle.Affirmative, MetroDialogSettings settings = null)
		{
			ThemedWindow metroWindow = GetMetroWindow(context);
			return metroWindow.ShowModalMessageExternal(title, message, style, settings);
		}

		public Task<ProgressDialogController> ShowProgressAsync(object context, string title, string message, bool isCancelable = false, MetroDialogSettings settings = null)
		{
			ThemedWindow metroWindow = GetMetroWindow(context);
			return metroWindow.Invoke(() => metroWindow.ShowProgressAsync(title, message, isCancelable, settings));
		}

		public Task ShowMetroDialogAsync(object context, BaseDialog dialog, MetroDialogSettings settings = null)
		{
			ThemedWindow metroWindow = GetMetroWindow(context);
			return metroWindow.Invoke(() => metroWindow.ShowMetroDialogAsync(dialog, settings));
		}

		public Task HideMetroDialogAsync(object context, BaseDialog dialog, MetroDialogSettings settings = null)
		{
			ThemedWindow metroWindow = GetMetroWindow(context);
			return metroWindow.Invoke(() => metroWindow.HideMetroDialogAsync(dialog, settings));
		}

		public Task<TDialog> GetCurrentDialogAsync<TDialog>(object context) where TDialog : BaseDialog
		{
			ThemedWindow metroWindow = GetMetroWindow(context);
			return metroWindow.Invoke(() => metroWindow.GetCurrentDialogAsync<TDialog>());
		}

		private static ThemedWindow GetMetroWindow(object context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (!DialogParticipation.IsRegistered(context))
			{
				throw new InvalidOperationException("Context is not registered. Consider using DialogParticipation.Register in XAML to bind in the DataContext.");
			}
			DependencyObject association = DialogParticipation.GetAssociation(context);
			ThemedWindow themedWindow = association.Invoke(() => Window.GetWindow(association) as ThemedWindow);
			if (themedWindow == null)
			{
				throw new InvalidOperationException("Context is not inside a ThemedWindow.");
			}
			return themedWindow;
		}
	}
}
