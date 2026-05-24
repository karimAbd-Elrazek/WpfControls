using System.Collections.Generic;
using System.Linq;

namespace WpfThemes.Converters.CircularProgressBar
{
	internal static class LocalEx
	{
		public static double ExtractDouble(this object val)
		{
			double num = (val as double?) ?? double.NaN;
			return double.IsInfinity(num) ? double.NaN : num;
		}

		public static bool AnyNan(this IEnumerable<double> vals)
		{
			return vals.Any(double.IsNaN);
		}
	}
}
