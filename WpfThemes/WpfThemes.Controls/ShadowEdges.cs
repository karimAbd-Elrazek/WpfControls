using System;

namespace WpfThemes.Controls
{
	[Flags]
	public enum ShadowEdges
	{
		None = 0,
		Left = 1,
		Top = 2,
		Right = 4,
		Bottom = 8,
		All = 0xF
	}
}
