using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Effects;
using WpfThemes.Controls;

namespace WpfThemes.Converters
{
	internal class ShadowEdgeConverter : IMultiValueConverter
	{
		public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
		{
			if (values == null || values.Length != 4)
			{
				return Binding.DoNothing;
			}
			if (!(values[0] is double) || !(values[1] is double) || !(values[2] is ShadowDepth) || !(values[3] is ShadowEdges))
			{
				return Binding.DoNothing;
			}
			double num = (double)values[0];
			double num2 = (double)values[1];
			if (double.IsNaN(num) || double.IsInfinity(num) || double.IsNaN(num2) || double.IsInfinity(num2))
			{
				return Binding.DoNothing;
			}
			DropShadowEffect dropShadow = ShadowInfo.GetDropShadow((ShadowDepth)values[2]);
			if (dropShadow == null)
			{
				return Binding.DoNothing;
			}
			ShadowEdges shadowEdges = (ShadowEdges)values[3];
			double blurRadius = dropShadow.BlurRadius;
			Rect rect = new Rect(0.0, 0.0, num, num2);
			if (shadowEdges.HasFlag(ShadowEdges.Left))
			{
				rect = new Rect(rect.X - blurRadius, rect.Y, rect.Width + blurRadius, rect.Height);
			}
			if (shadowEdges.HasFlag(ShadowEdges.Top))
			{
				rect = new Rect(rect.X, rect.Y - blurRadius, rect.Width, rect.Height + blurRadius);
			}
			if (shadowEdges.HasFlag(ShadowEdges.Right))
			{
				rect = new Rect(rect.X, rect.Y, rect.Width + blurRadius, rect.Height);
			}
			if (shadowEdges.HasFlag(ShadowEdges.Bottom))
			{
				rect = new Rect(rect.X, rect.Y, rect.Width, rect.Height + blurRadius);
			}
			GeometryDrawing drawing = new GeometryDrawing(new SolidColorBrush(Colors.White), new Pen(), new RectangleGeometry(rect));
			return new DrawingBrush(drawing)
			{
				Stretch = Stretch.None,
				TileMode = TileMode.None,
				Viewport = rect,
				ViewportUnits = BrushMappingMode.Absolute,
				Viewbox = rect,
				ViewboxUnits = BrushMappingMode.Absolute
			};
		}

		public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
		{
			throw new NotImplementedException();
		}
	}
}
