namespace ControlzEx.Standard
{
	public struct DpiScale
	{
		private readonly double _dpiScaleX;

		private readonly double _dpiScaleY;

		public double DpiScaleX
		{
			get
			{
				return _dpiScaleX;
			}
		}

		public double DpiScaleY
		{
			get
			{
				return _dpiScaleY;
			}
		}

		public double PixelsPerDip
		{
			get
			{
				return _dpiScaleY;
			}
		}

		public double PixelsPerInchX
		{
			get
			{
				return 96.0 * _dpiScaleX;
			}
		}

		public double PixelsPerInchY
		{
			get
			{
				return 96.0 * _dpiScaleY;
			}
		}

		public DpiScale(double dpiScaleX, double dpiScaleY)
		{
			_dpiScaleX = dpiScaleX;
			_dpiScaleY = dpiScaleY;
		}
	}
}
