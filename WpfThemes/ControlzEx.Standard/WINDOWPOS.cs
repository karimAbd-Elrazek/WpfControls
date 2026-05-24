using System;

namespace ControlzEx.Standard
{
	[Obsolete("Use this element with caution and only if you know what you are doing. It's only meant to be used internally by MahApps.Metro and Fluent.Ribbon. Breaking changes might occur anytime without prior warning.")]
	public struct WINDOWPOS
	{
		public IntPtr hwnd;

		public IntPtr hwndInsertAfter;

		public int x;

		public int y;

		public int cx;

		public int cy;

		public SWP flags;

		public override string ToString()
		{
			return string.Format("x: {0}; y: {1}; cx: {2}; cy: {3}; flags: {4}", x, y, cx, cy, flags);
		}

		public bool SizeAndPositionEquals(WINDOWPOS other)
		{
			return x == other.x && y == other.y && cx == other.cx && cy == other.cy;
		}

		public bool IsEmpty()
		{
			return x == 0 && y == 0 && cx == 0 && cy == 0;
		}
	}
}
