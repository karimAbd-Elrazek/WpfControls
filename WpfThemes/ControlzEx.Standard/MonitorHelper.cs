using System;

namespace ControlzEx.Standard
{
	internal static class MonitorHelper
	{
		public static MONITORINFO GetMonitorInfoFromPoint()
		{
			POINT cursorPos = NativeMethods.GetCursorPos();
			IntPtr intPtr = NativeMethods.MonitorFromPoint(cursorPos, MonitorOptions.MONITOR_DEFAULTTONEAREST);
			if (intPtr != IntPtr.Zero)
			{
				return NativeMethods.GetMonitorInfo(intPtr);
			}
			return new MONITORINFO();
		}
	}
}
