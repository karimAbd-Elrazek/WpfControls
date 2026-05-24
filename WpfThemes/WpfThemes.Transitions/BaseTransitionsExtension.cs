using System.Windows.Markup;
using System.Windows.Media.Animation;

namespace WpfThemes.Transitions
{
	public abstract class BaseTransitionsExtension<T> : MarkupExtension
	{
		[ConstructorArgument("BeginTime")]
		public double BeginTime { get; set; }

		[ConstructorArgument("Duration")]
		public double Duration { get; set; }

		[ConstructorArgument("From")]
		public T From { get; set; }

		[ConstructorArgument("To")]
		public T To { get; set; }

		[ConstructorArgument("Ease")]
		public EasingFunctionBase Ease { get; set; }

		[ConstructorArgument("ReverseEase")]
		public EasingFunctionBase ReverseEase { get; set; }

		[ConstructorArgument("TransitionOn")]
		public TransitionOn TransitionOn { get; set; }

		public FillBehavior FillBehavior { get; set; }

		[ConstructorArgument("AutoReverse")]
		public bool AutoReverse { get; set; }

		[ConstructorArgument("RepeatBehavior")]
		public RepeatBehavior RepeatBehavior { get; set; }

		protected BaseTransitionsExtension()
		{
			FillBehavior = FillBehavior.HoldEnd;
			TransitionOn = TransitionOn.Once;
			RepeatBehavior = new RepeatBehavior(0.0);
		}

		protected BaseTransitionsExtension(double beginTime, double duration, T from, T to, EasingFunctionBase ease, EasingFunctionBase reverseEase, TransitionOn transitionOn, bool autoreverse, RepeatBehavior repeatBehavior)
			: this()
		{
			BeginTime = beginTime;
			Duration = duration;
			From = from;
			To = to;
			Ease = ease;
			ReverseEase = reverseEase;
			TransitionOn = transitionOn;
			AutoReverse = autoreverse;
			RepeatBehavior = repeatBehavior;
		}
	}
}
