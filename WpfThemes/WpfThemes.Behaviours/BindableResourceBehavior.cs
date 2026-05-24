using System.Windows;
using System.Windows.Shapes;
using Microsoft.Xaml.Behaviors;

namespace WpfThemes.Behaviours
{
	internal class BindableResourceBehavior : Behavior<Shape>
	{
		public static readonly DependencyProperty ResourceNameProperty = DependencyProperty.Register("ResourceName", typeof(string), typeof(BindableResourceBehavior), new PropertyMetadata((object)null));

		public static readonly DependencyProperty PropertyProperty = DependencyProperty.Register("Property", typeof(DependencyProperty), typeof(BindableResourceBehavior), new PropertyMetadata((object)null));

		public string ResourceName
		{
			get
			{
				return (string)((DependencyObject)(object)this).GetValue(ResourceNameProperty);
			}
			set
			{
				((DependencyObject)(object)this).SetValue(ResourceNameProperty, (object)value);
			}
		}

		public DependencyProperty Property
		{
			get
			{
				return (DependencyProperty)((DependencyObject)(object)this).GetValue(PropertyProperty);
			}
			set
			{
				((DependencyObject)(object)this).SetValue(PropertyProperty, (object)value);
			}
		}

		protected override void OnAttached()
		{
			base.AssociatedObject.SetResourceReference(Property, ResourceName);
			base.OnAttached();
		}
	}
}
