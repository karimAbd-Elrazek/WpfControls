using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace WpfThemes.Controls
{
	public class MetroThumb : Thumb, IMetroThumb, IInputElement
	{
		private TouchDevice currentDevice = null;

		protected override void OnPreviewTouchDown(TouchEventArgs e)
		{
			ReleaseCurrentDevice();
			CaptureCurrentDevice(e);
		}

		protected override void OnPreviewTouchUp(TouchEventArgs e)
		{
			ReleaseCurrentDevice();
		}

		protected override void OnLostTouchCapture(TouchEventArgs e)
		{
			if (currentDevice != null)
			{
				CaptureCurrentDevice(e);
			}
		}

		private void ReleaseCurrentDevice()
		{
			if (currentDevice != null)
			{
				TouchDevice touchDevice = currentDevice;
				currentDevice = null;
				ReleaseTouchCapture(touchDevice);
			}
		}

		private void CaptureCurrentDevice(TouchEventArgs e)
		{
			if (CaptureTouch(e.TouchDevice))
			{
				currentDevice = e.TouchDevice;
			}
		}

		event DragStartedEventHandler IMetroThumb.DragStarted
		{
			add { base.DragStarted += value; }
			remove { base.DragStarted -= value; }
		}

		event DragDeltaEventHandler IMetroThumb.DragDelta
		{
			add { base.DragDelta += value; }
			remove { base.DragDelta -= value; }
		}

		event DragCompletedEventHandler IMetroThumb.DragCompleted
		{
			add { base.DragCompleted += value; }
			remove { base.DragCompleted -= value; }
		}

		event MouseButtonEventHandler IMetroThumb.MouseDoubleClick
		{
			add { base.MouseDoubleClick += value; }
			remove { base.MouseDoubleClick -= value; }
		}
	}
}
