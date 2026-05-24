namespace ControlzEx.Standard
{
	internal static class DoubleUtilities
	{
		private const double Epsilon = 1.53E-06;

		public static bool AreClose(double value1, double value2)
		{
			if (value1 == value2)
			{
				return true;
			}
			double num = value1 - value2;
			return num < 1.53E-06 && num > -1.53E-06;
		}

		public static bool IsCloseTo(this double value1, double value2)
		{
			return AreClose(value1, value2);
		}

		public static bool IsStrictlyLessThan(this double value1, double value2)
		{
			return value1 < value2 && !AreClose(value1, value2);
		}

		public static bool IsStrictlyGreaterThan(this double value1, double value2)
		{
			return value1 > value2 && !AreClose(value1, value2);
		}

		public static bool IsLessThanOrCloseTo(this double value1, double value2)
		{
			return value1 < value2 || AreClose(value1, value2);
		}

		public static bool IsGreaterThanOrCloseTo(this double value1, double value2)
		{
			return value1 > value2 || AreClose(value1, value2);
		}

		public static bool IsFinite(this double value)
		{
			return !double.IsNaN(value) && !double.IsInfinity(value);
		}

		public static bool IsValidSize(this double value)
		{
			return value.IsFinite() && value.IsGreaterThanOrCloseTo(0.0);
		}

		public static bool IsFiniteAndNonNegative(this double d)
		{
			if (double.IsNaN(d) || double.IsInfinity(d) || d < 0.0)
			{
				return false;
			}
			return true;
		}
	}
}
