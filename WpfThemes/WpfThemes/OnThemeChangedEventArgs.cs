using System;

namespace WpfThemes
{
	public class OnThemeChangedEventArgs : EventArgs
	{
		public Theme Theme { get; set; }

		public OnThemeChangedEventArgs(Theme theme)
		{
			Theme = theme;
		}
	}
}
