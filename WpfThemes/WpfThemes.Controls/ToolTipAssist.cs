using System.Windows;
using System.Windows.Controls.Primitives;

namespace WpfThemes.Controls
{
	public static class ToolTipAssist
	{
		public static CustomPopupPlacementCallback CustomPopupPlacementCallback
		{
			get
			{
				return CustomPopupPlacementCallbackImpl;
			}
		}

		public static CustomPopupPlacement[] CustomPopupPlacementCallbackImpl(Size popupSize, Size targetSize, Point offset)
		{
			return new CustomPopupPlacement[1]
			{
				new CustomPopupPlacement(new Point(targetSize.Width / 2.0 - popupSize.Width / 2.0, targetSize.Height + 14.0), PopupPrimaryAxis.Horizontal)
			};
		}
	}
}
