using System.Windows;
using System.Windows.Controls.Primitives;

namespace WpfThemes.Controls
{
	public static class CustomPopupPlacementCallbackHelper
	{
		public static readonly CustomPopupPlacementCallback LargePopupCallback;

		static CustomPopupPlacementCallbackHelper()
		{
			LargePopupCallback = (Size _, Size _, Point _) => new CustomPopupPlacement[1]
			{
				new CustomPopupPlacement(default(Point), PopupPrimaryAxis.Horizontal)
			};
		}
	}
}
