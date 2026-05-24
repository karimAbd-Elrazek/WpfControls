using System.Windows;
using System.Windows.Controls;

namespace WpfThemes.Controls
{
	public class ContentControlEx : ContentControl
	{
		public static readonly DependencyProperty ContentCharacterCasingProperty;

		public static readonly DependencyProperty RecognizesAccessKeyProperty;

		public CharacterCasing ContentCharacterCasing
		{
			get
			{
				return (CharacterCasing)GetValue(ContentCharacterCasingProperty);
			}
			set
			{
				SetValue(ContentCharacterCasingProperty, value);
			}
		}

		public bool RecognizesAccessKey
		{
			get
			{
				return (bool)GetValue(RecognizesAccessKeyProperty);
			}
			set
			{
				SetValue(RecognizesAccessKeyProperty, value);
			}
		}

		static ContentControlEx()
		{
			ContentCharacterCasingProperty = DependencyProperty.Register("ContentCharacterCasing", typeof(CharacterCasing), typeof(ContentControlEx), new FrameworkPropertyMetadata(CharacterCasing.Normal, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.Inherits), (object value) => CharacterCasing.Normal <= (CharacterCasing)value && (CharacterCasing)value <= CharacterCasing.Upper);
			RecognizesAccessKeyProperty = DependencyProperty.Register("RecognizesAccessKey", typeof(bool), typeof(ContentControlEx), new FrameworkPropertyMetadata(false));
			FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ContentControlEx), new FrameworkPropertyMetadata(typeof(ContentControlEx)));
		}
	}
}
