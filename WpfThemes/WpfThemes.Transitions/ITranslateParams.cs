using System.Windows;
using System.Windows.Media.Animation;

namespace WpfThemes.Transitions
{
	public interface ITranslateParams
	{
		bool AutoReverse { get; set; }

		double BeginTime { get; set; }

		double Duration { get; set; }

		EasingFunctionBase Ease { get; set; }

		FillBehavior FillBehavior { get; set; }

		Point From { get; set; }

		Point To { get; set; }

		EasingFunctionBase ReverseEase { get; set; }

		TransitionOn TransitionOn { get; set; }

		RepeatBehavior RepeatBehavior { get; set; }
	}
}
