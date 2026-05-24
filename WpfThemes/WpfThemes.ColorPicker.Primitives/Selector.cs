using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfThemes.ColorPicker.Core.Utilities;

namespace WpfThemes.ColorPicker.Primitives
{
	public class Selector : ItemsControl, IWeakEventListener
	{
		private class ValueEqualityComparer : IEqualityComparer<string>
		{
			public bool Equals(string x, string y)
			{
				return string.Equals(x, y, StringComparison.InvariantCultureIgnoreCase);
			}

			public int GetHashCode(string obj)
			{
				return 1;
			}
		}

		private readonly ValueChangeHelper _selectedMemberPathValuesHelper;

		private readonly ValueChangeHelper _valueMemberPathValuesHelper;

		private bool _surpressItemSelectionChanged;

		private bool _ignoreSelectedItemChanged;

		private bool _ignoreSelectedValueChanged;

		private int _ignoreSelectedItemsCollectionChanged;

		private int _ignoreSelectedMemberPathValuesChanged;

		private IList _selectedItems;

		public static readonly DependencyProperty CommandProperty = DependencyProperty.Register("Command", typeof(ICommand), typeof(Selector), new PropertyMetadata((object)null));

		public static readonly DependencyProperty DelimiterProperty = DependencyProperty.Register("Delimiter", typeof(string), typeof(Selector), new UIPropertyMetadata(",", OnDelimiterChanged));

		public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(object), typeof(Selector), new UIPropertyMetadata(null, OnSelectedItemChanged));

		public static readonly DependencyProperty SelectedItemsOverrideProperty = DependencyProperty.Register("SelectedItemsOverride", typeof(IList), typeof(Selector), new UIPropertyMetadata(null, SelectedItemsOverrideChanged));

		public static readonly DependencyProperty SelectedMemberPathProperty = DependencyProperty.Register("SelectedMemberPath", typeof(string), typeof(Selector), new UIPropertyMetadata(null, OnSelectedMemberPathChanged));

		public static readonly DependencyProperty SelectedValueProperty = DependencyProperty.Register("SelectedValue", typeof(string), typeof(Selector), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedValueChanged));

		public static readonly DependencyProperty ValueMemberPathProperty = DependencyProperty.Register("ValueMemberPath", typeof(string), typeof(Selector), new UIPropertyMetadata(OnValueMemberPathChanged));

		public static readonly RoutedEvent SelectedEvent = EventManager.RegisterRoutedEvent("SelectedEvent", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Selector));

		public static readonly RoutedEvent UnSelectedEvent = EventManager.RegisterRoutedEvent("UnSelectedEvent", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(Selector));

		public static readonly RoutedEvent ItemSelectionChangedEvent;

		[TypeConverter(typeof(CommandConverter))]
		public ICommand Command
		{
			get
			{
				return (ICommand)GetValue(CommandProperty);
			}
			set
			{
				SetValue(CommandProperty, value);
			}
		}

		public string Delimiter
		{
			get
			{
				return (string)GetValue(DelimiterProperty);
			}
			set
			{
				SetValue(DelimiterProperty, value);
			}
		}

		public object SelectedItem
		{
			get
			{
				return GetValue(SelectedItemProperty);
			}
			set
			{
				SetValue(SelectedItemProperty, value);
			}
		}

		public IList SelectedItems
		{
			get
			{
				return _selectedItems;
			}
			private set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				INotifyCollectionChanged notifyCollectionChanged = _selectedItems as INotifyCollectionChanged;
				INotifyCollectionChanged notifyCollectionChanged2 = value as INotifyCollectionChanged;
				if (notifyCollectionChanged != null)
				{
					CollectionChangedEventManager.RemoveListener(notifyCollectionChanged, this);
				}
				if (notifyCollectionChanged2 != null)
				{
					CollectionChangedEventManager.AddListener(notifyCollectionChanged2, this);
				}
				_selectedItems = value;
			}
		}

		public IList SelectedItemsOverride
		{
			get
			{
				return (IList)GetValue(SelectedItemsOverrideProperty);
			}
			set
			{
				SetValue(SelectedItemsOverrideProperty, value);
			}
		}

		public string SelectedMemberPath
		{
			get
			{
				return (string)GetValue(SelectedMemberPathProperty);
			}
			set
			{
				SetValue(SelectedMemberPathProperty, value);
			}
		}

		public string SelectedValue
		{
			get
			{
				return (string)GetValue(SelectedValueProperty);
			}
			set
			{
				SetValue(SelectedValueProperty, value);
			}
		}

		public string ValueMemberPath
		{
			get
			{
				return (string)GetValue(ValueMemberPathProperty);
			}
			set
			{
				SetValue(ValueMemberPathProperty, value);
			}
		}

		protected IEnumerable ItemsCollection
		{
			get
			{
				object obj = base.ItemsSource;
				if (obj == null)
				{
					IEnumerable items = base.Items;
					obj = items ?? new object[0];
				}
				return (IEnumerable)obj;
			}
		}

		public event ItemSelectionChangedEventHandler ItemSelectionChanged
		{
			add
			{
				AddHandler(ItemSelectionChangedEvent, value);
			}
			remove
			{
				RemoveHandler(ItemSelectionChangedEvent, value);
			}
		}

		public Selector()
		{
			SelectedItems = new ObservableCollection<object>();
			AddHandler(SelectedEvent, (RoutedEventHandler)delegate(object _, RoutedEventArgs args)
			{
				OnItemSelectionChangedCore(args, false);
			});
			AddHandler(UnSelectedEvent, (RoutedEventHandler)delegate(object _, RoutedEventArgs args)
			{
				OnItemSelectionChangedCore(args, true);
			});
			_selectedMemberPathValuesHelper = new ValueChangeHelper(OnSelectedMemberPathValuesChanged);
			_valueMemberPathValuesHelper = new ValueChangeHelper(OnValueMemberPathValuesChanged);
		}

		private static void OnDelimiterChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			((Selector)o).OnSelectedItemChanged((string)e.OldValue, (string)e.NewValue);
		}

		protected virtual void OnSelectedItemChanged(string oldValue, string newValue)
		{
			if (base.IsInitialized)
			{
				UpdateSelectedValue();
			}
		}

		private static void OnSelectedItemChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
		{
			((Selector)sender).OnSelectedItemChanged(args.OldValue, args.NewValue);
		}

		protected virtual void OnSelectedItemChanged(object oldValue, object newValue)
		{
			if (base.IsInitialized && !_ignoreSelectedItemChanged)
			{
				_ignoreSelectedItemsCollectionChanged++;
				SelectedItems.Clear();
				if (newValue != null)
				{
					SelectedItems.Add(newValue);
				}
				UpdateFromSelectedItems();
				_ignoreSelectedItemsCollectionChanged--;
			}
		}

		private static void SelectedItemsOverrideChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
		{
			((Selector)sender).OnSelectedItemsOverrideChanged((IList)args.OldValue, (IList)args.NewValue);
		}

		protected virtual void OnSelectedItemsOverrideChanged(IList oldValue, IList newValue)
		{
			if (base.IsInitialized)
			{
				SelectedItems = newValue ?? new ObservableCollection<object>();
				UpdateFromSelectedItems();
			}
		}

		private static void OnSelectedMemberPathChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			Selector selector = (Selector)o;
			selector.OnSelectedMemberPathChanged((string)e.OldValue, (string)e.NewValue);
		}

		protected virtual void OnSelectedMemberPathChanged(string oldValue, string newValue)
		{
			if (base.IsInitialized)
			{
				UpdateSelectedMemberPathValuesBindings();
			}
		}

		private static void OnSelectedValueChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			Selector selector = o as Selector;
			if (selector != null)
			{
				selector.OnSelectedValueChanged((string)e.OldValue, (string)e.NewValue);
			}
		}

		protected virtual void OnSelectedValueChanged(string oldValue, string newValue)
		{
			if (base.IsInitialized && !_ignoreSelectedValueChanged)
			{
				UpdateFromSelectedValue();
			}
		}

		private static void OnValueMemberPathChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
		{
			Selector selector = (Selector)o;
			selector.OnValueMemberPathChanged((string)e.OldValue, (string)e.NewValue);
		}

		protected virtual void OnValueMemberPathChanged(string oldValue, string newValue)
		{
			if (base.IsInitialized)
			{
				UpdateValueMemberPathValuesBindings();
			}
		}

		protected override bool IsItemItsOwnContainerOverride(object item)
		{
			return item is SelectorItem;
		}

		protected override DependencyObject GetContainerForItemOverride()
		{
			return new SelectorItem();
		}

		protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
		{
			base.PrepareContainerForItemOverride(element, item);
			_surpressItemSelectionChanged = true;
			FrameworkElement frameworkElement = element as FrameworkElement;
			frameworkElement.SetValue(SelectorItem.IsSelectedProperty, SelectedItems.Contains(item));
			_surpressItemSelectionChanged = false;
		}

		protected override void OnItemsSourceChanged(IEnumerable oldValue, IEnumerable newValue)
		{
			base.OnItemsSourceChanged(oldValue, newValue);
			INotifyCollectionChanged notifyCollectionChanged = oldValue as INotifyCollectionChanged;
			INotifyCollectionChanged notifyCollectionChanged2 = newValue as INotifyCollectionChanged;
			if (notifyCollectionChanged != null)
			{
				CollectionChangedEventManager.RemoveListener(notifyCollectionChanged, this);
			}
			if (notifyCollectionChanged2 != null)
			{
				CollectionChangedEventManager.AddListener(notifyCollectionChanged2, this);
			}
			if (base.IsInitialized)
			{
				RemoveUnavailableSelectedItems();
				UpdateSelectedMemberPathValuesBindings();
				UpdateValueMemberPathValuesBindings();
			}
		}

		public override void EndInit()
		{
			base.EndInit();
			if (SelectedItemsOverride != null)
			{
				OnSelectedItemsOverrideChanged(null, SelectedItemsOverride);
			}
			else if (SelectedMemberPath != null)
			{
				OnSelectedMemberPathChanged(null, SelectedMemberPath);
			}
			else if (SelectedValue != null)
			{
				OnSelectedValueChanged(null, SelectedValue);
			}
			else if (SelectedItem != null)
			{
				OnSelectedItemChanged(null, SelectedItem);
			}
			if (ValueMemberPath != null)
			{
				OnValueMemberPathChanged(null, ValueMemberPath);
			}
		}

		protected object GetPathValue(object item, string propertyPath)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (string.IsNullOrEmpty(propertyPath) || propertyPath == ".")
			{
				return item;
			}
			PropertyInfo property = item.GetType().GetProperty(propertyPath);
			return (property != null) ? property.GetValue(item, null) : null;
		}

		protected object GetItemValue(object item)
		{
			return (item != null) ? GetPathValue(item, ValueMemberPath) : null;
		}

		protected object ResolveItemByValue(string value)
		{
			if (!string.IsNullOrEmpty(ValueMemberPath))
			{
				foreach (object item in ItemsCollection)
				{
					PropertyInfo property = item.GetType().GetProperty(ValueMemberPath);
					if (property != null)
					{
						object value2 = property.GetValue(item, null);
						if (value.Equals(value2.ToString(), StringComparison.InvariantCultureIgnoreCase))
						{
							return item;
						}
					}
				}
			}
			return value;
		}

		private bool? GetSelectedMemberPathValue(object item)
		{
			PropertyInfo selectedMemberPathProperty = GetSelectedMemberPathProperty(item);
			return (selectedMemberPathProperty != null) ? new bool?((bool)selectedMemberPathProperty.GetValue(item, null)) : null;
		}

		private void SetSelectedMemberPathValue(object item, bool value)
		{
			PropertyInfo selectedMemberPathProperty = GetSelectedMemberPathProperty(item);
			if (selectedMemberPathProperty != null)
			{
				selectedMemberPathProperty.SetValue(item, value, null);
			}
		}

		private PropertyInfo GetSelectedMemberPathProperty(object item)
		{
			PropertyInfo result = null;
			if (!string.IsNullOrEmpty(SelectedMemberPath) && item != null)
			{
				PropertyInfo property = item.GetType().GetProperty(SelectedMemberPath);
				if (property != null && property.PropertyType == typeof(bool))
				{
					result = property;
				}
			}
			return result;
		}

		protected virtual void OnSelectedItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			if (_ignoreSelectedItemsCollectionChanged <= 0)
			{
				UpdateFromSelectedItems();
			}
		}

		private void OnItemSelectionChangedCore(RoutedEventArgs args, bool unselected)
		{
			object obj = base.ItemContainerGenerator.ItemFromContainer((DependencyObject)args.OriginalSource);
			if (obj == DependencyProperty.UnsetValue)
			{
				obj = args.OriginalSource;
			}
			if (unselected)
			{
				while (SelectedItems.Contains(obj))
				{
					SelectedItems.Remove(obj);
				}
			}
			else if (!SelectedItems.Contains(obj))
			{
				SelectedItems.Add(obj);
			}
			OnItemSelectionChanged(new ItemSelectionChangedEventArgs(ItemSelectionChangedEvent, this, obj, !unselected));
		}

		private void OnItemsSourceCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
		{
			RemoveUnavailableSelectedItems();
			UpdateSelectedMemberPathValuesBindings();
			UpdateValueMemberPathValuesBindings();
		}

		private void OnSelectedMemberPathValuesChanged()
		{
			if (_ignoreSelectedMemberPathValuesChanged <= 0)
			{
				UpdateFromSelectedMemberPathValues();
			}
		}

		private void OnValueMemberPathValuesChanged()
		{
			UpdateSelectedValue();
		}

		private void UpdateSelectedMemberPathValuesBindings()
		{
			_selectedMemberPathValuesHelper.UpdateValueSource(ItemsCollection, SelectedMemberPath);
		}

		private void UpdateValueMemberPathValuesBindings()
		{
			_valueMemberPathValuesHelper.UpdateValueSource(ItemsCollection, ValueMemberPath);
		}

		protected virtual void OnItemSelectionChanged(ItemSelectionChangedEventArgs args)
		{
			if (!_surpressItemSelectionChanged)
			{
				RaiseEvent(args);
				ICommand command = Command;
				if (command != null)
				{
					command.Execute(args.Item);
				}
			}
		}

		private void UpdateSelectedValue()
		{
			string text = string.Join(Delimiter, from object x in SelectedItems
				select GetItemValue(x));
			if (string.IsNullOrEmpty(SelectedValue) || !SelectedValue.Equals(text))
			{
				_ignoreSelectedValueChanged = true;
				SelectedValue = text;
				_ignoreSelectedValueChanged = false;
			}
		}

		private void UpdateSelectedItem()
		{
			if (!SelectedItems.Contains(SelectedItem))
			{
				_ignoreSelectedItemChanged = true;
				SelectedItem = ((SelectedItems.Count > 0) ? SelectedItems[0] : null);
				_ignoreSelectedItemChanged = false;
			}
		}

		private void UpdateFromSelectedMemberPathValues()
		{
			_ignoreSelectedItemsCollectionChanged++;
			foreach (object item in ItemsCollection)
			{
				bool? selectedMemberPathValue = GetSelectedMemberPathValue(item);
				if (!selectedMemberPathValue.HasValue)
				{
					continue;
				}
				if (selectedMemberPathValue.Value)
				{
					if (!SelectedItems.Contains(item))
					{
						SelectedItems.Add(item);
					}
				}
				else if (SelectedItems.Contains(item))
				{
					SelectedItems.Remove(item);
				}
			}
			_ignoreSelectedItemsCollectionChanged--;
			UpdateFromSelectedItems();
		}

		internal void UpdateSelectedItems(IList selectedItems)
		{
			if (selectedItems == null)
			{
				throw new ArgumentNullException("selectedItems");
			}
			if (selectedItems.Count == SelectedItems.Count && selectedItems.Cast<object>().SequenceEqual(SelectedItems.Cast<object>()))
			{
				return;
			}
			_ignoreSelectedItemsCollectionChanged++;
			SelectedItems.Clear();
			foreach (object selectedItem in selectedItems)
			{
				SelectedItems.Add(selectedItem);
			}
			_ignoreSelectedItemsCollectionChanged--;
			UpdateFromSelectedItems();
		}

		private void UpdateFromSelectedItems()
		{
			foreach (object item in ItemsCollection)
			{
				bool flag = SelectedItems.Contains(item);
				_ignoreSelectedMemberPathValuesChanged++;
				SetSelectedMemberPathValue(item, flag);
				_ignoreSelectedMemberPathValuesChanged--;
				SelectorItem selectorItem = base.ItemContainerGenerator.ContainerFromItem(item) as SelectorItem;
				if (selectorItem != null)
				{
					selectorItem.IsSelected = flag;
				}
			}
			UpdateSelectedItem();
			UpdateSelectedValue();
		}

		private void RemoveUnavailableSelectedItems()
		{
			_ignoreSelectedItemsCollectionChanged++;
			HashSet<object> hashSet = new HashSet<object>(ItemsCollection.Cast<object>());
			for (int i = 0; i < SelectedItems.Count; i++)
			{
				if (!hashSet.Contains(SelectedItems[i]))
				{
					SelectedItems.RemoveAt(i);
					i--;
				}
			}
			_ignoreSelectedItemsCollectionChanged--;
			UpdateSelectedItem();
			UpdateSelectedValue();
		}

		private void UpdateFromSelectedValue()
		{
			_ignoreSelectedItemsCollectionChanged++;
			SelectedItems.Clear();
			if (!string.IsNullOrEmpty(SelectedValue))
			{
				List<string> source = SelectedValue.Split(new string[1] { Delimiter }, StringSplitOptions.RemoveEmptyEntries).ToList();
				ValueEqualityComparer comparer = new ValueEqualityComparer();
				foreach (object item in ItemsCollection)
				{
					object itemValue = GetItemValue(item);
					if (itemValue != null && source.Contains(itemValue.ToString(), comparer))
					{
						SelectedItems.Add(item);
					}
				}
			}
			_ignoreSelectedItemsCollectionChanged--;
			UpdateFromSelectedItems();
		}

		public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
		{
			if (managerType == typeof(CollectionChangedEventManager))
			{
				if (_selectedItems == sender)
				{
					OnSelectedItemsCollectionChanged(sender, (NotifyCollectionChangedEventArgs)e);
					return true;
				}
				if (ItemsCollection == sender)
				{
					OnItemsSourceCollectionChanged(sender, (NotifyCollectionChangedEventArgs)e);
					return true;
				}
			}
			return false;
		}

		static Selector()
		{
			ItemSelectionChangedEvent = EventManager.RegisterRoutedEvent("ItemSelectionChanged", RoutingStrategy.Bubble, typeof(ItemSelectionChangedEventHandler), typeof(Selector));
		}
	}
}
