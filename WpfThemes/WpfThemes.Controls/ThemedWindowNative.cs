using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;

namespace WpfThemes.Controls
{
	internal static class ThemedWindowNative
	{
		internal struct POINT
		{
			public int x;

			public int y;

			public POINT(int x, int y)
			{
				this.x = x;
				this.y = y;
			}
		}

		internal struct MINMAXINFO
		{
			public POINT ptReserved;

			public POINT ptMaxSize;

			public POINT ptMaxPosition;

			public POINT ptMinTrackSize;

			public POINT ptMaxTrackSize;
		}

		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
		internal class MONITORINFO
		{
			public int cbSize = Marshal.SizeOf(typeof(MONITORINFO));

			public RECT rcMonitor = default(RECT);

			public RECT rcWork = default(RECT);

			public int dwFlags = 0;
		}

		public struct RECT
		{
			public int left;

			public int top;

			public int right;

			public int bottom;

			public static readonly RECT Empty = default(RECT);

			public int Width
			{
				get
				{
					return Math.Abs(right - left);
				}
			}

			public int Height
			{
				get
				{
					return bottom - top;
				}
			}

			public bool IsEmpty
			{
				get
				{
					return left >= right || top >= bottom;
				}
			}

			public RECT(int left, int top, int right, int bottom)
			{
				this.left = left;
				this.top = top;
				this.right = right;
				this.bottom = bottom;
			}

			public RECT(RECT rcSrc)
			{
				left = rcSrc.left;
				top = rcSrc.top;
				right = rcSrc.right;
				bottom = rcSrc.bottom;
			}

			public override string ToString()
			{
				if (this == Empty)
				{
					return "RECT {Empty}";
				}
				return "RECT { left : " + left + " / top : " + top + " / right : " + right + " / bottom : " + bottom + " }";
			}

			public override bool Equals(object obj)
			{
				if (!(obj is Rect))
				{
					return false;
				}
				return this == (RECT)obj;
			}

			public override int GetHashCode()
			{
				return left.GetHashCode() + top.GetHashCode() + right.GetHashCode() + bottom.GetHashCode();
			}

			public static bool operator ==(RECT rect1, RECT rect2)
			{
				return rect1.left == rect2.left && rect1.top == rect2.top && rect1.right == rect2.right && rect1.bottom == rect2.bottom;
			}

			public static bool operator !=(RECT rect1, RECT rect2)
			{
				return !(rect1 == rect2);
			}
		}

		[DllImport("user32")]
		internal static extern bool GetMonitorInfo(IntPtr hMonitor, MONITORINFO lpmi);

		[DllImport("user32")]
		internal static extern IntPtr MonitorFromWindow(IntPtr handle, int flags);

		public static void WmGetMinMaxInfo(IntPtr hwnd, IntPtr lParam, int minWidth, int minHeight)
		{
			MINMAXINFO structure = (MINMAXINFO)Marshal.PtrToStructure(lParam, typeof(MINMAXINFO));
			int flags = 2;
			IntPtr intPtr = MonitorFromWindow(hwnd, flags);
			if (intPtr != IntPtr.Zero)
			{
				float num = GetDpi()[0] / 96f;
				float num2 = GetDpi()[1] / 96f;
				MONITORINFO mONITORINFO = new MONITORINFO();
				GetMonitorInfo(intPtr, mONITORINFO);
				RECT rcWork = mONITORINFO.rcWork;
				RECT rcMonitor = mONITORINFO.rcMonitor;
				structure.ptMaxPosition.x = Math.Abs(rcWork.left - rcMonitor.left);
				structure.ptMaxPosition.y = Math.Abs(rcWork.top - rcMonitor.top);
				structure.ptMaxSize.x = Math.Abs(rcWork.right - rcWork.left);
				structure.ptMaxSize.y = Math.Abs(rcWork.bottom - rcWork.top);
				structure.ptMinTrackSize.x = (int)((float)minWidth * num);
				structure.ptMinTrackSize.y = (int)((float)minHeight * num2);
			}
			Marshal.StructureToPtr(structure, lParam, true);
		}

		private static float[] GetDpi()
		{
			using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
			{
				return new float[2] { graphics.DpiX, graphics.DpiY };
			}
		}
	}
}
