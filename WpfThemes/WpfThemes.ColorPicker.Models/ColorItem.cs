using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;

namespace WpfThemes.ColorPicker.Models
{
	public class ColorItem : INotifyPropertyChanged
	{
		private Color? _color;

		private string _name;

		public Color? Color
		{
			get
			{
				return _color;
			}
			set
			{
				if (!Nullable.Equals(value, _color))
				{
					_color = value;
					OnPropertyChanged("Color");
				}
			}
		}

		public string Name
		{
			get
			{
				return _name;
			}
			set
			{
				if (!(value == _name))
				{
					_name = value;
					OnPropertyChanged("Name");
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		public ColorItem(Color? color, string name)
		{
			Color = color;
			Name = name;
		}

		public override bool Equals(object obj)
		{
			ColorItem colorItem = obj as ColorItem;
			if (colorItem == null)
			{
				return false;
			}
			return colorItem.Color.Equals(Color);
		}

		public override int GetHashCode()
		{
			return Color.GetHashCode();
		}

		protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs(propertyName));
			}
		}
	}
}
