using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Interop;
using System.Windows.Threading;

namespace WpfThemes.Controls
{
	internal class TextBoxOverlayWF
	{
		private static class Win32
		{
			public struct POINT
			{
				public int X;

				public int Y;

				public POINT(int x, int y)
				{
					X = x;
					Y = y;
				}

				public POINT(System.Windows.Point pt)
				{
					X = Convert.ToInt32(pt.X);
					Y = Convert.ToInt32(pt.Y);
				}
			}

			[DllImport("user32.dll")]
			internal static extern bool ClientToScreen(IntPtr hWnd, ref POINT lpPoint);

			[DllImport("user32.dll")]
			internal static extern bool MoveWindow(IntPtr hWnd, int X, int Y, int nWidth, int nHeight, bool bRepaint);
		}

		private readonly Window _owner;

		private readonly FrameworkElement _placementTarget;

		private readonly Form _form;

		private readonly TextBox _tb = new TextBox();

		private DispatcherOperation _repositionCallback;

		private bool _canChangeOpacity;

		public TextBox TextBox
		{
			get
			{
				return _tb;
			}
		}

		public TextBoxOverlayWF(FrameworkElement placementTarget)
		{
			_placementTarget = placementTarget;
			Window window = (_owner = Window.GetWindow(placementTarget));
			_form = new Form();
			_form.Opacity = 0.0;
			_form.ShowInTaskbar = false;
			_form.FormBorderStyle = FormBorderStyle.None;
			_tb.Dock = DockStyle.Fill;
			_form.Controls.Add(_tb);
			_form.Shown += FormOnShown;
			if (window.IsVisible)
			{
				InitialShow();
			}
			else
			{
				window.SourceInitialized += delegate
				{
					InitialShow();
				};
			}
			_form.FormClosing += delegate
			{
				_owner.Close();
			};
		}

		private void FormOnShown(object sender, EventArgs e)
		{
			_owner.SizeChanged += delegate
			{
				OnSizeLocationChanged();
			};
			_owner.LocationChanged += delegate
			{
				OnSizeLocationChanged();
			};
			_placementTarget.SizeChanged += delegate
			{
				OnSizeLocationChanged();
			};
			_placementTarget.LayoutUpdated += delegate
			{
				OnSizeLocationChanged();
			};
		}

		public void SetOpacity(double opacity)
		{
			if (_canChangeOpacity)
			{
				_form.Opacity = opacity;
			}
		}

		public void SetBackground(Color color)
		{
			_form.BackColor = color;
		}

		private void InitialShow()
		{
			NativeWindow nativeWindow = new NativeWindow();
			nativeWindow.AssignHandle(((HwndSource)PresentationSource.FromVisual(_owner)).Handle);
			_form.Show(nativeWindow);
			nativeWindow.ReleaseHandle();
		}

		private void OnSizeLocationChanged()
		{
			if (_repositionCallback == null)
			{
				_repositionCallback = _owner.Dispatcher.BeginInvoke(new Action(Reposition), DispatcherPriority.Render);
			}
		}

		private void Reposition()
		{
			_repositionCallback = null;
			if (_owner == null || _placementTarget == null || _form == null)
			{
				return;
			}
			System.Windows.Point point = _placementTarget.TranslatePoint(default(System.Windows.Point), _owner);
			point.Y += 3.0;
			System.Windows.Point point2 = new System.Windows.Point(_placementTarget.ActualWidth, _placementTarget.ActualHeight);
			HwndSource hwndSource = (HwndSource)PresentationSource.FromVisual(_owner);
			if (hwndSource != null)
			{
				HwndTarget compositionTarget = hwndSource.CompositionTarget;
				if (compositionTarget != null)
				{
					point = compositionTarget.TransformToDevice.Transform(point);
					point2 = compositionTarget.TransformToDevice.Transform(point2);
					Win32.POINT lpPoint = new Win32.POINT(point);
					Win32.ClientToScreen(hwndSource.Handle, ref lpPoint);
					Win32.POINT pOINT = new Win32.POINT(point2);
					Win32.MoveWindow(_form.Handle, lpPoint.X, lpPoint.Y, pOINT.X, pOINT.Y, true);
					_canChangeOpacity = true;
				}
			}
		}
	}
}
