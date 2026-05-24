using System.Globalization;
using System.Windows.Media.Animation;

namespace WpfThemes.Transitions
{
	public class TransitionsParams<T>
	{
		public EasingFunctionBase Ease { get; set; }

		public EasingFunctionBase ReverseEase { get; set; }

		public TransitionOn TransitionOn { get; set; }

		public double BeginTime { get; set; }

		public double Duration { get; set; }

		public T From { get; set; }

		public T To { get; set; }

		public FillBehavior FillBehavior { get; set; }

		public bool AutoReverse { get; set; }

		public RepeatBehavior RepeatBehavior { get; set; }

		public TransitionsParams()
		{
			Duration = 300.0;
			FillBehavior = FillBehavior.HoldEnd;
			TransitionOn = TransitionOn.Once;
		}

		public TransitionsParams(double beginTime, double duration, T from, T to, TransitionOn transitionOn, bool autoReverse, RepeatBehavior repeatBehavior)
			: this()
		{
			BeginTime = beginTime;
			Duration = duration;
			From = from;
			To = to;
			TransitionOn = transitionOn;
			AutoReverse = autoReverse;
			RepeatBehavior = repeatBehavior;
		}

		protected static double ToDbl(string str)
		{
			return double.Parse(str, CultureInfo.InvariantCulture);
		}
	}
}
