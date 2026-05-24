using System.Windows.Media.Animation;

namespace WpfThemes.Transitions
{
	public interface ITransitionParams<T>
	{
		double BeginTime { get; set; }

		double Duration { get; set; }

		T From { get; set; }

		T To { get; set; }

		EasingFunctionBase Ease { get; set; }

		EasingFunctionBase ReverseEase { get; set; }

		FillBehavior FillBehavior { get; set; }

		TransitionOn TransitionOn { get; set; }

		bool AutoReverse { get; set; }

		RepeatBehavior RepeatBehavior { get; set; }
	}
}
