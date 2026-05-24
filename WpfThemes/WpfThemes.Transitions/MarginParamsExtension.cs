using System;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media.Animation;

namespace WpfThemes.Transitions
{
	[MarkupExtensionReturnType(typeof(MarginParamsExtension))]
	public class MarginParamsExtension : BaseTransitionsExtension<Thickness>
	{
		public MarginParamsExtension()
		{
		}

		public MarginParamsExtension(double beginTime, double duration, Thickness from, Thickness to, EasingFunctionBase ease, TransitionOn transitionOn, bool autoReverse, RepeatBehavior repeatBehavior)
			: base(beginTime, duration, from, to, ease, (EasingFunctionBase)null, transitionOn, autoReverse, repeatBehavior)
		{
		}

		public override object ProvideValue(IServiceProvider serviceProvider)
		{
			return this;
		}
	}
}
