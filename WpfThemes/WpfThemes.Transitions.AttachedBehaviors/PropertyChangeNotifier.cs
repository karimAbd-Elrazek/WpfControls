using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace WpfThemes.Transitions.AttachedBehaviors
{
	internal sealed class PropertyChangeNotifier : DependencyObject, IDisposable
	{
		public static readonly DependencyProperty NotifiersProperty = DependencyProperty.RegisterAttached("Notifiers", typeof(List<PropertyChangeNotifier>), typeof(PropertyChangeNotifier), new PropertyMetadata((object)null));

		internal static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(object), typeof(PropertyChangeNotifier), new PropertyMetadata(null, OnPropertyChanged));

		private readonly WeakReference _propertySource;

		internal DependencyObject PropertySource
		{
			get
			{
				try
				{
					return _propertySource.IsAlive ? (_propertySource.Target as DependencyObject) : null;
				}
				catch
				{
					return null;
				}
			}
		}

		[Bindable(true)]
		internal object Value
		{
			get
			{
				return GetValue(ValueProperty);
			}
			set
			{
				SetValue(ValueProperty, value);
			}
		}

		internal event EventHandler ValueChanged;

		public static void SetNotifiers(DependencyObject element, List<PropertyChangeNotifier> value)
		{
			element.SetValue(NotifiersProperty, value);
		}

		public static List<PropertyChangeNotifier> GetNotifiers(DependencyObject element)
		{
			return (List<PropertyChangeNotifier>)element.GetValue(NotifiersProperty);
		}

		internal PropertyChangeNotifier(DependencyObject propertySource, string path)
			: this(propertySource, new PropertyPath(path))
		{
		}

		internal PropertyChangeNotifier(DependencyObject propertySource, DependencyProperty property)
			: this(propertySource, new PropertyPath(property))
		{
		}

		internal PropertyChangeNotifier(DependencyObject propertySource, PropertyPath property)
		{
			if (propertySource == null)
			{
				throw new ArgumentNullException("propertySource");
			}
			_propertySource = new WeakReference(propertySource);
			Binding binding = new Binding
			{
				Path = property,
				Mode = BindingMode.OneWay,
				Source = propertySource
			};
			BindingOperations.SetBinding(this, ValueProperty, binding);
			AddNotifier(propertySource, this);
		}

		internal void AddNotifier(DependencyObject propertySource, PropertyChangeNotifier propertyChangeNotifier)
		{
			List<PropertyChangeNotifier> list = GetNotifiers(propertySource);
			if (list == null)
			{
				list = new List<PropertyChangeNotifier>();
				SetNotifiers(propertySource, list);
			}
			list.Add(propertyChangeNotifier);
		}

		public void Dispose()
		{
			ClearValue(ValueProperty);
		}

		private static void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			PropertyChangeNotifier propertyChangeNotifier = (PropertyChangeNotifier)d;
			EventHandler valueChanged = propertyChangeNotifier.ValueChanged;
			if (valueChanged != null)
			{
				valueChanged(propertyChangeNotifier, EventArgs.Empty);
			}
		}
	}
}
