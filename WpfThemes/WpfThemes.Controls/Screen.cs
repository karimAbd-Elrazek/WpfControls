using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using Microsoft.Win32;

namespace WpfThemes.Controls
{
	internal class Screen
	{
		private static class NativeMethods
		{
			public delegate bool MonitorEnumProc(IntPtr monitor, IntPtr hdc, IntPtr lprcMonitor, IntPtr lParam);

			[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto, Pack = 4)]
			public class MONITORINFOEX
			{
				internal int cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));

				internal RECT rcMonitor = default(RECT);

				internal RECT rcWork = default(RECT);

				internal int dwFlags = 0;

				[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
				internal char[] szDevice = new char[32];
			}

			public struct RECT
			{
				public int left;

				public int top;

				public int right;

				public int bottom;

				public RECT(Rect r)
				{
					left = (int)r.Left;
					top = (int)r.Top;
					right = (int)r.Right;
					bottom = (int)r.Bottom;
				}
			}

			[StructLayout(LayoutKind.Sequential)]
			public class COMRECT
			{
				public int left;

				public int top;

				public int right;

				public int bottom;
			}

			public struct POINTSTRUCT
			{
				public int x;

				public int y;

				public POINTSTRUCT(int x, int y)
				{
					this.x = x;
					this.y = y;
				}
			}

			private const string User32 = "user32.dll";

			public static readonly HandleRef NullHandleRef = new HandleRef(null, IntPtr.Zero);

			public const int SM_CMONITORS = 80;

			[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
			public static extern int GetSystemMetrics(int nIndex);

			[DllImport("user32.dll", CharSet = CharSet.Auto)]
			public static extern bool GetMonitorInfo(HandleRef hmonitor, [In][Out] MONITORINFOEX info);

			[DllImport("user32.dll", ExactSpelling = true)]
			public static extern bool EnumDisplayMonitors(HandleRef hdc, COMRECT rcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);

			[DllImport("user32.dll", ExactSpelling = true)]
			public static extern IntPtr MonitorFromPoint(POINTSTRUCT pt, int flags);

			[DllImport("user32.dll", ExactSpelling = true)]
			public static extern IntPtr MonitorFromRect(ref RECT rect, int flags);
		}

		private class MonitorEnumCallback
		{
			[CompilerGenerated]
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private readonly List<Screen> _003CScreens_003Ek__BackingField = new List<Screen>();

			public List<Screen> Screens
			{
				[CompilerGenerated]
				get
				{
					return _003CScreens_003Ek__BackingField;
				}
			}

			public virtual bool Callback(IntPtr monitor, IntPtr hdc, IntPtr lprcMonitor, IntPtr lparam)
			{
				Screens.Add(new Screen(monitor));
				return true;
			}
		}

		private readonly IntPtr _hmonitor;

		private Rect _workingArea = Rect.Empty;

		private static readonly object _syncLock = new object();

		private static int _desktopChangedCount = -1;

		private int _currentDesktopChangedCount = -1;

		private const int PRIMARY_MONITOR = -1163005939;

		private const int MONITOR_DEFAULTTONEAREST = 2;

		private const int MONITORINFOF_PRIMARY = 1;

		private static readonly bool _multiMonitorSupport = NativeMethods.GetSystemMetrics(80) != 0;

		private static Screen[] _screens;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly Rect _003CBounds_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly string _003CDeviceName_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly bool _003CPrimary_003Ek__BackingField;

		public static Screen[] AllScreens
		{
			get
			{
				if (_screens == null)
				{
					if (_multiMonitorSupport)
					{
						MonitorEnumCallback monitorEnumCallback = new MonitorEnumCallback();
						NativeMethods.MonitorEnumProc lpfnEnum = monitorEnumCallback.Callback;
						NativeMethods.EnumDisplayMonitors(NativeMethods.NullHandleRef, null, lpfnEnum, IntPtr.Zero);
						if (monitorEnumCallback.Screens.Count > 0)
						{
							Screen[] array = new Screen[monitorEnumCallback.Screens.Count];
							monitorEnumCallback.Screens.CopyTo(array, 0);
							_screens = array;
						}
						else
						{
							_screens = new Screen[1]
							{
								new Screen((IntPtr)(-1163005939))
							};
						}
					}
					else
					{
						_screens = new Screen[1] { PrimaryScreen };
					}
					SystemEvents.DisplaySettingsChanging += OnDisplaySettingsChanging;
				}
				return _screens;
			}
		}

		public Rect Bounds
		{
			[CompilerGenerated]
			get
			{
				return _003CBounds_003Ek__BackingField;
			}
		}

		public string DeviceName
		{
			[CompilerGenerated]
			get
			{
				return _003CDeviceName_003Ek__BackingField;
			}
		}

		public bool Primary
		{
			[CompilerGenerated]
			get
			{
				return _003CPrimary_003Ek__BackingField;
			}
		}

		public static Screen PrimaryScreen
		{
			get
			{
				if (_multiMonitorSupport)
				{
					Screen[] allScreens = AllScreens;
					foreach (Screen screen in allScreens)
					{
						if (screen.Primary)
						{
							return screen;
						}
					}
					return null;
				}
				return new Screen((IntPtr)(-1163005939));
			}
		}

		public Rect WorkingArea
		{
			get
			{
				if (_currentDesktopChangedCount != DesktopChangedCount)
				{
					Interlocked.Exchange(ref _currentDesktopChangedCount, DesktopChangedCount);
					if (!_multiMonitorSupport || _hmonitor == (IntPtr)(-1163005939))
					{
						_workingArea = SystemParameters.WorkArea;
					}
					else
					{
						NativeMethods.MONITORINFOEX mONITORINFOEX = new NativeMethods.MONITORINFOEX();
						NativeMethods.GetMonitorInfo(new HandleRef(null, _hmonitor), mONITORINFOEX);
						_workingArea = new Rect(mONITORINFOEX.rcWork.left, mONITORINFOEX.rcWork.top, mONITORINFOEX.rcWork.right - mONITORINFOEX.rcWork.left, mONITORINFOEX.rcWork.bottom - mONITORINFOEX.rcWork.top);
					}
				}
				return _workingArea;
			}
		}

		private static int DesktopChangedCount
		{
			get
			{
				if (_desktopChangedCount == -1)
				{
					lock (_syncLock)
					{
						if (_desktopChangedCount == -1)
						{
							SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
							_desktopChangedCount = 0;
						}
					}
				}
				return _desktopChangedCount;
			}
		}

		private Screen(IntPtr monitor)
		{
			if (!_multiMonitorSupport || monitor == (IntPtr)(-1163005939))
			{
				_003CBounds_003Ek__BackingField = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop, SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
				_003CPrimary_003Ek__BackingField = true;
				_003CDeviceName_003Ek__BackingField = "DISPLAY";
			}
			else
			{
				NativeMethods.MONITORINFOEX mONITORINFOEX = new NativeMethods.MONITORINFOEX();
				NativeMethods.GetMonitorInfo(new HandleRef(null, monitor), mONITORINFOEX);
				_003CBounds_003Ek__BackingField = new Rect(mONITORINFOEX.rcMonitor.left, mONITORINFOEX.rcMonitor.top, mONITORINFOEX.rcMonitor.right - mONITORINFOEX.rcMonitor.left, mONITORINFOEX.rcMonitor.bottom - mONITORINFOEX.rcMonitor.top);
				_003CPrimary_003Ek__BackingField = (mONITORINFOEX.dwFlags & 1) != 0;
				_003CDeviceName_003Ek__BackingField = new string(mONITORINFOEX.szDevice);
				_003CDeviceName_003Ek__BackingField = DeviceName.TrimEnd(default(char));
			}
			_hmonitor = monitor;
		}

		public override bool Equals(object obj)
		{
			Screen screen = obj as Screen;
			return screen != null && _hmonitor == screen._hmonitor;
		}

		public static Screen FromPoint(Point point)
		{
			if (_multiMonitorSupport)
			{
				NativeMethods.POINTSTRUCT pt = new NativeMethods.POINTSTRUCT((int)point.X, (int)point.Y);
				return new Screen(NativeMethods.MonitorFromPoint(pt, 2));
			}
			return new Screen((IntPtr)(-1163005939));
		}

		public static Screen FromRect(Rect rect)
		{
			if (_multiMonitorSupport)
			{
				NativeMethods.RECT rect2 = new NativeMethods.RECT(rect);
				return new Screen(NativeMethods.MonitorFromRect(ref rect2, 2));
			}
			return new Screen((IntPtr)(-1163005939));
		}

		public static Rect GetWorkingArea(Point pt)
		{
			return FromPoint(pt).WorkingArea;
		}

		public static Rect GetWorkingArea(Rect rect)
		{
			return FromRect(rect).WorkingArea;
		}

		public static Rect GetBounds(Point pt)
		{
			return FromPoint(pt).Bounds;
		}

		public static Rect GetBounds(Rect rect)
		{
			return FromRect(rect).Bounds;
		}

		public override int GetHashCode()
		{
			return (int)_hmonitor;
		}

		private static void OnDisplaySettingsChanging(object sender, EventArgs e)
		{
			SystemEvents.DisplaySettingsChanging -= OnDisplaySettingsChanging;
			_screens = null;
		}

		private static void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
		{
			if (e.Category == UserPreferenceCategory.Desktop)
			{
				Interlocked.Increment(ref _desktopChangedCount);
			}
		}

		public override string ToString()
		{
			return GetType().Name + "[Bounds=" + Bounds.ToString() + " WorkingArea=" + WorkingArea.ToString() + " Primary=" + Primary + " DeviceName=" + DeviceName;
		}
	}
}
