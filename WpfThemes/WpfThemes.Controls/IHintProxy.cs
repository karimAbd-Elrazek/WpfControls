using System;

namespace WpfThemes.Controls
{
	public interface IHintProxy : IDisposable
	{
		[Obsolete]
		object Content { get; }

		bool IsLoaded { get; }

		bool IsVisible { get; }

		event EventHandler ContentChanged;

		event EventHandler IsVisibleChanged;

		event EventHandler Loaded;

		event EventHandler FocusedChanged;

		bool IsEmpty();

		bool IsFocused();
	}
}
