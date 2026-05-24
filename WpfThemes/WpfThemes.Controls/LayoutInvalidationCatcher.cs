using System.Windows;
using System.Windows.Controls;

namespace WpfThemes.Controls
{
	public class LayoutInvalidationCatcher : Decorator
	{
		public Planerator PlaParent
		{
			get
			{
				return base.Parent as Planerator;
			}
		}

		protected override Size MeasureOverride(Size constraint)
		{
			Planerator plaParent = PlaParent;
			if (plaParent != null)
			{
				plaParent.InvalidateMeasure();
			}
			return base.MeasureOverride(constraint);
		}

		protected override Size ArrangeOverride(Size arrangeSize)
		{
			Planerator plaParent = PlaParent;
			if (plaParent != null)
			{
				plaParent.InvalidateArrange();
			}
			return base.ArrangeOverride(arrangeSize);
		}
	}
}
