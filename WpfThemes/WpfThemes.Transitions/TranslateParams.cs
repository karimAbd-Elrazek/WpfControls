using System.Windows;
using System.Windows.Media.Animation;

namespace WpfThemes.Transitions
{
	public class TranslateParams : ITranslateParams
	{
		public double BeginTime { get; set; }

		public double Duration { get; set; }

		public Point From { get; set; }

		public Point To { get; set; }

		public EasingFunctionBase Ease { get; set; }

		public EasingFunctionBase ReverseEase { get; set; }

		public FillBehavior FillBehavior { get; set; }

		public TransitionOn TransitionOn { get; set; }

		public bool AutoReverse { get; set; }

		public RepeatBehavior RepeatBehavior { get; set; }
	}
}
