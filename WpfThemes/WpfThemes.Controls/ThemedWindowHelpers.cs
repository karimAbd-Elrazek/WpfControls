using System;
using System.Windows;
using System.Windows.Controls;
using ControlzEx.Windows.Shell;

namespace WpfThemes.Controls
{
	internal static class ThemedWindowHelpers
	{
		public static void SetIsHitTestVisibleInChromeProperty<T>(this ThemedWindow window, string name, bool hitTestVisible = true) where T : class
		{
			if (window == null)
			{
				throw new ArgumentNullException("window");
			}
			IInputElement inputElement = window.GetPart<T>(name) as IInputElement;
			if (WindowChrome.GetIsHitTestVisibleInChrome(inputElement) != hitTestVisible)
			{
				WindowChrome.SetIsHitTestVisibleInChrome(inputElement, hitTestVisible);
			}
		}

		public static void SetWindowChromeResizeGripDirection(this ThemedWindow window, string name, ResizeGripDirection direction)
		{
			if (window == null)
			{
				throw new ArgumentNullException("window");
			}
			IInputElement inputElement = window.GetPart(name) as IInputElement;
			if (WindowChrome.GetResizeGripDirection(inputElement) != direction)
			{
				WindowChrome.SetResizeGripDirection(inputElement, direction);
			}
		}

		private static void InvokeActionOnWindowCommands(this ThemedWindow window, Action<Control> action1, Action<Control> action2 = null, Position position = Position.Top)
		{
			if (window.LeftWindowCommandsPresenter == null || window.RightWindowCommandsPresenter == null || window.WindowButtonCommands == null)
			{
				return;
			}
			if (position == Position.Left || position == Position.Top)
			{
				action1(window.LeftWindowCommands);
			}
			if (position == Position.Right || position == Position.Top)
			{
				action1(window.RightWindowCommands);
				if (action2 == null)
				{
					action1(window.WindowButtonCommands);
				}
				else
				{
					action2(window.WindowButtonCommands);
				}
			}
		}
	}
}
