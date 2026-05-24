using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace WpfThemes.Controls
{
	public static class TreeViewAssist
	{
		public static readonly DependencyProperty AdditionalTemplateProperty = DependencyProperty.RegisterAttached("AdditionalTemplate", typeof(DataTemplate), typeof(TreeViewAssist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

		public static readonly DependencyProperty AdditionalTemplateSelectorProperty = DependencyProperty.RegisterAttached("AdditionalTemplateSelector", typeof(DataTemplateSelector), typeof(TreeViewAssist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

		private static readonly Lazy<DataTemplate> NoAdditionalTemplateProvider = new Lazy<DataTemplate>(CreateEmptyGridDataTemplate);

		public static readonly DataTemplate SuppressAdditionalTemplate = NoAdditionalTemplateProvider.Value;

		public static readonly DependencyProperty ExpandAllProperty = DependencyProperty.RegisterAttached("ExpandAll", typeof(bool), typeof(TreeViewAssist), new PropertyMetadata(false));

		public static readonly DependencyProperty TreeViewItemPaddingProperty = DependencyProperty.RegisterAttached("TreeViewItemPadding", typeof(Thickness), typeof(TreeViewAssist), new PropertyMetadata(default(Thickness)));

		public static void SetAdditionalTemplate(DependencyObject element, DataTemplate value)
		{
			element.SetValue(AdditionalTemplateProperty, value);
		}

		public static DataTemplate GetAdditionalTemplate(DependencyObject element)
		{
			return (DataTemplate)element.GetValue(AdditionalTemplateProperty);
		}

		public static void SetAdditionalTemplateSelector(DependencyObject element, DataTemplateSelector value)
		{
			element.SetValue(AdditionalTemplateSelectorProperty, value);
		}

		public static DataTemplateSelector GetAdditionalTemplateSelector(DependencyObject element)
		{
			return (DataTemplateSelector)element.GetValue(AdditionalTemplateSelectorProperty);
		}

		public static DataTemplate CreateEmptyGridDataTemplate()
		{
			string s = "<DataTemplate><Grid /></DataTemplate>";
			ParserContext parserContext = new ParserContext();
			parserContext.XmlnsDictionary.Add("", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
			parserContext.XmlnsDictionary.Add("x", "http://schemas.microsoft.com/winfx/2006/xaml");
			using (MemoryStream stream = new MemoryStream(Encoding.ASCII.GetBytes(s)))
			{
				return (DataTemplate)XamlReader.Load(stream, parserContext);
			}
		}

		public static void SetExpandAll(DependencyObject element, bool value)
		{
			element.SetValue(ExpandAllProperty, value);
		}

		public static bool GetExpandAll(DependencyObject element)
		{
			return (bool)element.GetValue(ExpandAllProperty);
		}

		public static void SetTreeViewItemPadding(DependencyObject element, Thickness value)
		{
			element.SetValue(TreeViewItemPaddingProperty, value);
		}

		public static Thickness GetTreeViewItemPadding(DependencyObject element)
		{
			return (Thickness)element.GetValue(TreeViewItemPaddingProperty);
		}
	}
}
