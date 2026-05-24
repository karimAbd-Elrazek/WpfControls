using System;

namespace WpfThemes.Transitions
{
	[Flags]
	public enum TransitionOn
	{
		Once = 1,
		Loaded = 2,
		DataContextChanged = 4,
		Visibility = 8
	}
}
