using System.Windows;
using System.Windows.Media.Animation;

namespace WpfThemes.Transitions
{
	public interface IScaleParams
	{
		double BeginTime { get; set; }

		double Duration { get; set; }

		Point From { get; set; }

		Point To { get; set; }

		EasingFunctionBase Ease { get; set; }

		EasingFunctionBase ReverseEase { get; set; }

		FillBehavior FillBehavior { get; set; }

		TransitionOn TransitionOn { get; set; }

		bool AutoReverse { get; set; }
	}
}
