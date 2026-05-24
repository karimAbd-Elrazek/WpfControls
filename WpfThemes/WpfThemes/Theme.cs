using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;

namespace WpfThemes
{
	[DebuggerDisplay("DisplayName={DisplayName}, Name={Name}, Source={Resources.Source}")]
	public class Theme
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly ResourceDictionary _003CResources_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly string _003CName_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly string _003CDisplayName_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly SolidColorBrush _003CShowcaseBrush_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly SolidColorBrush _003CShowCaseBackgroundBrush_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly bool _003CIsDark_003Ek__BackingField;

		public ResourceDictionary Resources
		{
			[CompilerGenerated]
			get
			{
				return _003CResources_003Ek__BackingField;
			}
		}

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return _003CName_003Ek__BackingField;
			}
		}

		public string DisplayName
		{
			[CompilerGenerated]
			get
			{
				return _003CDisplayName_003Ek__BackingField;
			}
		}

		public SolidColorBrush ShowcaseBrush
		{
			[CompilerGenerated]
			get
			{
				return _003CShowcaseBrush_003Ek__BackingField;
			}
		}

		public SolidColorBrush ShowCaseBackgroundBrush
		{
			[CompilerGenerated]
			get
			{
				return _003CShowCaseBackgroundBrush_003Ek__BackingField;
			}
		}

		public bool IsDark
		{
			[CompilerGenerated]
			get
			{
				return _003CIsDark_003Ek__BackingField;
			}
		}

		public Theme(Uri resourceAddress)
		{
			if (resourceAddress == null)
			{
				throw new ArgumentNullException("resourceAddress");
			}
			_003CResources_003Ek__BackingField = new ResourceDictionary
			{
				Source = resourceAddress
			};
			_003CName_003Ek__BackingField = (string)Resources["Theme.Name"];
			_003CDisplayName_003Ek__BackingField = (string)Resources["Theme.DisplayName"];
			_003CIsDark_003Ek__BackingField = (bool)Resources["Theme.IsDark"];
			_003CShowcaseBrush_003Ek__BackingField = (SolidColorBrush)Resources["AccentColorBrush"];
			_003CShowCaseBackgroundBrush_003Ek__BackingField = (SolidColorBrush)Resources["WindowBackgroundColorBrush"];
		}

		public Theme(ResourceDictionary resourceDictionary)
		{
			if (resourceDictionary == null)
			{
				throw new ArgumentNullException("resourceDictionary");
			}
			_003CResources_003Ek__BackingField = resourceDictionary;
			_003CName_003Ek__BackingField = (string)Resources["Theme.Name"];
			_003CDisplayName_003Ek__BackingField = (string)Resources["Theme.DisplayName"];
			_003CIsDark_003Ek__BackingField = (bool)Resources["Theme.IsDark"];
			_003CShowcaseBrush_003Ek__BackingField = (SolidColorBrush)Resources["AccentColorBrush"];
			_003CShowCaseBackgroundBrush_003Ek__BackingField = (SolidColorBrush)Resources["WindowBackgroundColorBrush"];
		}
	}
}
