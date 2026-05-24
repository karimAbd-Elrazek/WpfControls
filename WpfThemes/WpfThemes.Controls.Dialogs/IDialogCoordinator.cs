using System.Threading.Tasks;

namespace WpfThemes.Controls.Dialogs
{
	public interface IDialogCoordinator
	{
		Task<string> ShowInputAsync(object context, string title, string message, MetroDialogSettings settings = null);

		string ShowModalInputExternal(object context, string title, string message, MetroDialogSettings settings = null);

		Task<MessageDialogResult> ShowMessageAsync(object context, string title, string message, MessageDialogStyle style = MessageDialogStyle.Affirmative, MetroDialogSettings settings = null);

		MessageDialogResult ShowModalMessageExternal(object context, string title, string message, MessageDialogStyle style = MessageDialogStyle.Affirmative, MetroDialogSettings settings = null);

		Task<ProgressDialogController> ShowProgressAsync(object context, string title, string message, bool isCancelable = false, MetroDialogSettings settings = null);

		Task ShowMetroDialogAsync(object context, BaseDialog dialog, MetroDialogSettings settings = null);

		Task HideMetroDialogAsync(object context, BaseDialog dialog, MetroDialogSettings settings = null);

		Task<TDialog> GetCurrentDialogAsync<TDialog>(object context) where TDialog : BaseDialog;
	}
}
