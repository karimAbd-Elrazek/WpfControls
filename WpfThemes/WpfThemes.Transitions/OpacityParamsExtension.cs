using System;
using System.Windows.Markup;
using System.Windows.Media.Animation;

namespace WpfThemes.Transitions
{
	[MarkupExtensionReturnType(typeof(IOpacityParams))]
	public class OpacityParamsExtension : BaseTransitionsExtension<double>, IOpacityParams, ITransitionParams<double>
	{
		public OpacityParamsExtension()
		{
		}

		public OpacityParamsExtension(double beginTime, double duration, double from, double to, EasingFunctionBase ease, EasingFunctionBase reverseEase, TransitionOn transitionOn, bool autoReverse, RepeatBehavior repeatBehavior)
			: base(beginTime, duration, from, to, ease, reverseEase, transitionOn, autoReverse, repeatBehavior)
		{
		}

		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			return this;
		}
	}
}
