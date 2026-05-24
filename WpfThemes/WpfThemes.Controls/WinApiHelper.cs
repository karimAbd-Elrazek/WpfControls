using System;
using System.Windows;
using ControlzEx.Standard;

namespace WpfThemes.Controls
{
	public static class WinApiHelper
	{
		public static Point GetRelativeMousePosition(IntPtr hWnd)
		{
			if (hWnd == IntPtr.Zero)
			{
				return default(Point);
			}
			POINT point = GetPhysicalCursorPos();
			NativeMethods.ScreenToClient(hWnd, ref point);
			return new Point(point.X, point.Y);
		}

		public static bool TryGetRelativeMousePosition(IntPtr hWnd, out Point point)
		{
			POINT pt = default(POINT);
			bool flag = hWnd != IntPtr.Zero && NativeMethods.TryGetPhysicalCursorPos(out pt);
			if (flag)
			{
				NativeMethods.ScreenToClient(hWnd, ref pt);
				point = new Point(pt.X, pt.Y);
			}
			else
			{
				point = default(Point);
			}
			return flag;
		}

		internal static POINT GetPhysicalCursorPos()
		{
			try
			{
				return NativeMethods.GetPhysicalCursorPos();
			}
			catch (Exception innerException)
			{
				throw new Exception("Uups, this should not happen! Sorry for this exception! Is this maybe happend on a virtual machine or via remote desktop? Please let us know, thx.", innerException);
			}
		}
	}
}
