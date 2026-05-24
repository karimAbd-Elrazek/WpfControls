using System.Windows.Threading;

namespace System.Windows
{
	public static class FrameworkElementExtensions
	{
		public static bool IsLoaded(this FrameworkElement fe)
		{
			return fe.IsLoaded;
		}

		internal static void BeginInvoke(this FrameworkElement fe, Action action, DispatchPriority dispatcherPriority)
		{
			if (fe == null)
			{
				throw new ArgumentNullException("fe");
			}
			Dispatcher dispatcher = fe.Dispatcher;
			if (dispatcher == null)
			{
				action();
			}
			else
			{
				dispatcher.BeginInvoke((DispatcherPriority)dispatcherPriority, action);
			}
		}
	}
}
