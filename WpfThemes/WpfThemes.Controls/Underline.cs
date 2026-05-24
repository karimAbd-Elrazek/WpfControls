using System.Windows;
using System.Windows.Controls;
using WpfThemes.Controls.Transitions;

namespace WpfThemes.Controls
{
	[TemplateVisualState(GroupName = "ActivationStates", Name = "Active")]
	[TemplateVisualState(GroupName = "ActivationStates", Name = "Inactive")]
	public class Underline : Control
	{
		public const string ActiveStateName = "Active";

		public const string InactiveStateName = "Inactive";

		public static readonly DependencyProperty IsActiveProperty;

		public static readonly DependencyProperty CornerRadiusProperty;

		public bool IsActive
		{
			get
			{
				return (bool)GetValue(IsActiveProperty);
			}
			set
			{
				SetValue(IsActiveProperty, value);
			}
		}

		public CornerRadius CornerRadius
		{
			get
			{
				return (CornerRadius)GetValue(CornerRadiusProperty);
			}
			set
			{
				SetValue(CornerRadiusProperty, value);
			}
		}

		static Underline()
		{
			IsActiveProperty = DependencyProperty.Register("IsActive", typeof(bool), typeof(Underline), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, IsActivePropertyChangedCallback));
			CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(Underline), new FrameworkPropertyMetadata(new CornerRadius(0.0), FrameworkPropertyMetadataOptions.AffectsRender, null));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(Underline), new FrameworkPropertyMetadata(typeof(Underline)));
		}

		private static void IsActivePropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
		{
			((Underline)dependencyObject).GotoVisualState(!TransitionAssist.GetDisableTransitions(dependencyObject));
		}

		public override void OnApplyTemplate()
		{
			base.OnApplyTemplate();
			GotoVisualState(false);
		}

		private void GotoVisualState(bool useTransitions)
		{
			VisualStateManager.GoToState(this, SelectStateName(), useTransitions);
		}

		private string SelectStateName()
		{
			return IsActive ? "Active" : "Inactive";
		}
	}
}
