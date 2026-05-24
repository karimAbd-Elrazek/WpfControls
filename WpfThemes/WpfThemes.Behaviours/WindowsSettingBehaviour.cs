#define TRACE
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Interop;
using ControlzEx.Native;
using ControlzEx.Standard;
using Microsoft.Xaml.Behaviors;
using WpfThemes.Controls;

namespace WpfThemes.Behaviours
{
	internal class WindowsSettingBehaviour : Behavior<ThemedWindow>
	{
		private readonly bool _savePosition;

		private RECT _startupRect;

		public WindowsSettingBehaviour()
		{
			bool result;
			_savePosition = bool.TryParse(RegistryHelpers.GetValue("SaveWindowsPosition"), out result) && result;
		}

		protected override void OnAttached()
		{
			base.OnAttached();
			base.AssociatedObject.SourceInitialized += AssociatedObject_SourceInitialized;
		}

		protected override void OnDetaching()
		{
			CleanUp("from OnDetaching");
			base.OnDetaching();
		}

		private void AssociatedObject_Closed(object sender, EventArgs e)
		{
			CleanUp("from AssociatedObject closed event");
		}

		private void AssociatedObject_Closing(object sender, CancelEventArgs e)
		{
			SaveWindowState();
		}

		private void AssociatedObject_SourceInitialized(object sender, EventArgs e)
		{
			if (!_savePosition)
			{
				SaveStartupPosition();
			}
			LoadWindowState();
			ThemedWindow associatedObject = base.AssociatedObject;
			if (associatedObject == null)
			{
				Trace.TraceError(string.Format("{0}: Can not attach to nested events, cause the AssociatedObject is null.", this));
				return;
			}
			associatedObject.StateChanged += AssociatedObject_StateChanged;
			associatedObject.Closing += AssociatedObject_Closing;
			associatedObject.Closed += AssociatedObject_Closed;
		}

		private void AssociatedObject_StateChanged(object sender, EventArgs e)
		{
			ThemedWindow associatedObject = base.AssociatedObject;
			if (associatedObject != null && associatedObject.WindowState == WindowState.Minimized)
			{
				SaveWindowState();
			}
		}

		private void CleanUp(string fromWhere)
		{
			ThemedWindow associatedObject = base.AssociatedObject;
			if (associatedObject == null)
			{
				Trace.TraceWarning(string.Format("{0}: Can not clean up {1}, cause the AssociatedObject is null. This can maybe happen if this Behavior was already detached.", this, fromWhere));
				return;
			}
			Trace.TraceInformation(string.Format("{0}: Clean up {1}.", this, fromWhere));
			associatedObject.StateChanged -= AssociatedObject_StateChanged;
			associatedObject.Closing -= AssociatedObject_Closing;
			associatedObject.Closed -= AssociatedObject_Closed;
			associatedObject.SourceInitialized -= AssociatedObject_SourceInitialized;
		}

		private void LoadWindowState()
		{
			ThemedWindow associatedObject = base.AssociatedObject;
			IWindowPlacementSettings windowPlacementSettings = ((associatedObject != null) ? associatedObject.GetWindowPlacementSettings() : null);
			if (windowPlacementSettings == null || !associatedObject.SaveWindowPosition)
			{
				return;
			}
			try
			{
				windowPlacementSettings.Reload();
			}
			catch (Exception arg)
			{
				Trace.TraceError(string.Format("{0}: The settings could not be reloaded! {1}", this, arg));
				return;
			}
			if (windowPlacementSettings.Placement == null || windowPlacementSettings.Placement.normalPosition.IsEmpty)
			{
				return;
			}
			try
			{
				WINDOWPLACEMENT placement = windowPlacementSettings.Placement;
				placement.flags = 0;
				placement.showCmd = ((placement.showCmd == SW.SHOWMINIMIZED) ? SW.SHOWNORMAL : placement.showCmd);
				if (!_savePosition)
				{
					placement.normalPosition = ModifyWindowRectangle(placement.normalPosition);
				}
				associatedObject.Left = placement.normalPosition.Left;
				associatedObject.Top = placement.normalPosition.Top;
				IntPtr handle = new WindowInteropHelper(associatedObject).Handle;
				if (!NativeMethods.SetWindowPlacement(handle, placement))
				{
					Trace.TraceWarning(string.Format("{0}: The WINDOWPLACEMENT {1} could not be set by SetWindowPlacement.", this, placement));
				}
			}
			catch (Exception innerException)
			{
				throw new Exception("Failed to set the window state from the settings file", innerException);
			}
		}

		private void SaveWindowState()
		{
			ThemedWindow associatedObject = base.AssociatedObject;
			if (associatedObject == null)
			{
				return;
			}
			IWindowPlacementSettings windowPlacementSettings = associatedObject.GetWindowPlacementSettings();
			if (windowPlacementSettings == null || !associatedObject.SaveWindowPosition)
			{
				return;
			}
			IntPtr handle = new WindowInteropHelper(associatedObject).Handle;
			WINDOWPLACEMENT windowPlacement = NativeMethods.GetWindowPlacement(handle);
			if (windowPlacement.showCmd != 0 && windowPlacement.length > 0)
			{
				RECT lpRect;
				if (windowPlacement.showCmd == SW.SHOWNORMAL && UnsafeNativeMethods.GetWindowRect(handle, out lpRect))
				{
					windowPlacement.normalPosition = lpRect;
				}
				if (!windowPlacement.normalPosition.IsEmpty)
				{
					windowPlacementSettings.Placement = windowPlacement;
				}
			}
			try
			{
				windowPlacementSettings.Save();
			}
			catch (Exception arg)
			{
				Trace.TraceError(string.Format("{0}: The settings could not be saved! {1}", this, arg));
			}
		}

		private void SaveStartupPosition()
		{
			ThemedWindow associatedObject = base.AssociatedObject;
			if (associatedObject != null)
			{
				IntPtr handle = new WindowInteropHelper(associatedObject).Handle;
				RECT lpRect;
				if (UnsafeNativeMethods.GetWindowRect(handle, out lpRect))
				{
					_startupRect = lpRect;
				}
			}
		}

		private RECT ModifyWindowRectangle(RECT rect)
		{
			if (_startupRect != default(RECT))
			{
				int num = _startupRect.Left - (rect.Width - _startupRect.Width) / 2;
				int num2 = _startupRect.Top - (rect.Height - _startupRect.Height) / 2;
				RECT result = default(RECT);
				result.Left = num;
				result.Top = num2;
				result.Right = num + rect.Width;
				result.Bottom = num2 + rect.Height;
				return result;
			}
			return rect;
		}
	}
}
