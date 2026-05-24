using System;

namespace WpfThemes.Controls
{
	[Flags]
	public enum WindowCommandsOverlayBehavior
	{
		Never = 0,
		Flyouts = 1,
		HiddenTitleBar = 2,
		Always = 3
	}
}
