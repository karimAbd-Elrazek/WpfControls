#define TRACE
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security;
using System.Windows;

namespace WpfThemes
{
	public static class ThemeManager
	{
		private const string BaseResourcePath = "pack://application:,,,/WpfThemes;component/Styles/Themes/";

		private static readonly List<string> ThemeNames = new List<string>(34)
		{
			"AutodeskDark", "AutodeskLight", "WhiteBlue", "WhiteCyan", "WhiteDeepOrange", "WhitePurple", "WhiteLime", "Monochrome", "CornflowerBlue", "LightBlue",
			"LightBlueGray", "LightCarnation", "LightIndigo", "LightGreen", "LightPurple", "LightRed", "LightStrict", "LightValencia", "LightWindows11", "SoftBlue",
			"Renga", "GrayAutocad", "GrayAutocadInverse", "Midnight", "DarkDeepOrange", "DarkMatrix", "DarkPink", "DarkRed", "DarkWindows11", "PowderAmaranth",
			"BlackBlue", "BlackGreen", "BlackOrange", "BlackWhite"
		};

		private static IList<Theme> themes;

		public static IEnumerable<Theme> Themes
		{
			get
			{
				if (themes != null)
				{
					return themes;
				}
				themes = new List<Theme>();
				try
				{
					foreach (string themeName in ThemeNames)
					{
						Uri resourceAddress = new Uri("pack://application:,,,/WpfThemes;component/Styles/Themes/" + themeName + ".xaml");
						themes.Add(new Theme(resourceAddress));
					}
				}
				catch (Exception innerException)
				{
					throw new InvalidOperationException("This exception happens because you are maybe running that code out of the scope of a WPF application. Most likely because you are testing your configuration inside a unit test.", innerException);
				}
				return themes;
			}
		}

		public static event EventHandler<OnThemeChangedEventArgs> IsThemeChanged;

		public static bool AddTheme(Uri resourceAddress)
		{
			Theme theme = new Theme(resourceAddress);
			if (GetTheme(theme.Name) != null)
			{
				return false;
			}
			themes.Add(new Theme(resourceAddress));
			return true;
		}

		public static Theme GetTheme(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			return Themes.FirstOrDefault((Theme x) => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
		}

		public static Theme GetTheme(ResourceDictionary resources)
		{
			if (resources == null)
			{
				throw new ArgumentNullException("resources");
			}
			return Themes.FirstOrDefault((Theme x) => AreResourceDictionarySourcesEqual(x.Resources, resources));
		}

		[SecurityCritical]
		public static void ChangeTheme(Application app, string themeName)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			if (themeName == null)
			{
				throw new ArgumentNullException("themeName");
			}
			Theme oldTheme = DetectTheme(app);
			Theme theme;
			if ((theme = GetTheme(themeName)) != null)
			{
				ChangeTheme(app.Resources, oldTheme, theme);
			}
		}

		[SecurityCritical]
		public static void ChangeTheme(Window window, string themeName)
		{
			if (window == null)
			{
				throw new ArgumentNullException("window");
			}
			if (themeName == null)
			{
				throw new ArgumentNullException("themeName");
			}
			ChangeTheme(window.Resources, themeName);
		}

		[SecurityCritical]
		public static void ChangeTheme(Application app, Theme newTheme)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			if (newTheme == null)
			{
				throw new ArgumentNullException("newTheme");
			}
			Theme oldTheme = DetectTheme(app);
			ChangeTheme(app.Resources, oldTheme, newTheme);
		}

		[SecurityCritical]
		public static void ChangeTheme(Window window, Theme newTheme)
		{
			if (window == null)
			{
				throw new ArgumentNullException("window");
			}
			if (newTheme == null)
			{
				throw new ArgumentNullException("newTheme");
			}
			ChangeTheme(window.Resources, newTheme.Name);
		}

		[SecurityCritical]
		private static void ChangeTheme(ResourceDictionary resources, Theme oldTheme, Theme newTheme)
		{
			bool flag = false;
			if (oldTheme != newTheme)
			{
				resources.BeginInit();
				ResourceDictionary resourceDictionary = null;
				if (oldTheme != null)
				{
					resourceDictionary = resources.MergedDictionaries.FirstOrDefault((ResourceDictionary d) => AreResourceDictionarySourcesEqual(d, oldTheme.Resources));
				}
				resources.MergedDictionaries.Add(newTheme.Resources);
				if (resourceDictionary != null)
				{
					resources.MergedDictionaries.Remove(resourceDictionary);
				}
				flag = true;
				resources.EndInit();
			}
			if (flag)
			{
				OnThemeChanged(newTheme);
			}
		}

		[SecurityCritical]
		public static void ChangeTheme(ResourceDictionary resources, string themeName)
		{
			if (resources == null)
			{
				throw new ArgumentNullException("resources");
			}
			if (themeName == null)
			{
				throw new ArgumentNullException("themeName");
			}
			Theme theme;
			if ((theme = GetTheme(themeName)) != null)
			{
				ChangeTheme(resources, theme);
			}
		}

		[SecurityCritical]
		public static void ChangeTheme(ResourceDictionary resources, Theme newTheme)
		{
			if (resources == null)
			{
				throw new ArgumentNullException("resources");
			}
			if (newTheme == null)
			{
				throw new ArgumentNullException("newTheme");
			}
			ApplyResourceDictionary(newTheme.Resources, resources);
			OnThemeChanged(newTheme);
		}

		[SecurityCritical]
		public static void ChangeTheme(ResourceDictionary resources, Theme newTheme, bool riseEvent)
		{
			if (resources == null)
			{
				throw new ArgumentNullException("resources");
			}
			if (newTheme == null)
			{
				throw new ArgumentNullException("newTheme");
			}
			ApplyResourceDictionary(newTheme.Resources, resources);
			if (riseEvent)
			{
				OnThemeChanged(newTheme);
			}
		}

		[SecurityCritical]
		private static void ApplyResourceDictionary(ResourceDictionary newRd, ResourceDictionary oldRd)
		{
			oldRd.BeginInit();
			foreach (DictionaryEntry item in newRd)
			{
				if (oldRd.Contains(item.Key))
				{
					oldRd.Remove(item.Key);
				}
				oldRd.Add(item.Key, item.Value);
			}
			oldRd.EndInit();
		}

		internal static void CopyResource(ResourceDictionary fromRD, ResourceDictionary toRD)
		{
			if (fromRD == null)
			{
				throw new ArgumentNullException("fromRD");
			}
			if (toRD == null)
			{
				throw new ArgumentNullException("toRD");
			}
			ApplyResourceDictionary(fromRD, toRD);
			foreach (ResourceDictionary mergedDictionary in fromRD.MergedDictionaries)
			{
				CopyResource(mergedDictionary, toRD);
			}
		}

		public static Theme DetectTheme()
		{
			Application current = Application.Current;
			Window window = ((current != null) ? current.MainWindow : null);
			if (window != null)
			{
				try
				{
					Theme theme = DetectTheme(window);
					if (theme != null)
					{
						return theme;
					}
				}
				catch (Exception arg)
				{
					Trace.WriteLine(string.Format("Failed to detect app style on main window.{0}{1}", Environment.NewLine, arg));
				}
			}
			return DetectTheme(Application.Current);
		}

		public static Theme DetectTheme(Window window)
		{
			if (window == null)
			{
				throw new ArgumentNullException("window");
			}
			Theme theme = DetectTheme(window.Resources);
			if (theme == null && Application.Current != null)
			{
				theme = DetectTheme(Application.Current.Resources);
			}
			return theme;
		}

		public static Theme DetectTheme(Application app)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			return DetectTheme(app.Resources);
		}

		private static Theme DetectTheme(ResourceDictionary resources)
		{
			if (resources == null)
			{
				throw new ArgumentNullException("resources");
			}
			Theme detectedTheme = null;
			if (DetectThemeFromResources(ref detectedTheme, resources))
			{
				return detectedTheme;
			}
			return null;
		}

		internal static bool DetectThemeFromAppResources(out Theme detectedTheme)
		{
			detectedTheme = null;
			return DetectThemeFromResources(ref detectedTheme, Application.Current.Resources);
		}

		private static bool DetectThemeFromResources(ref Theme detectedTheme, ResourceDictionary dict)
		{
			IEnumerator<ResourceDictionary> enumerator = dict.MergedDictionaries.Reverse().GetEnumerator();
			while (enumerator.MoveNext())
			{
				ResourceDictionary current = enumerator.Current;
				if (current != null)
				{
					Theme theme;
					if ((theme = GetTheme(current)) != null)
					{
						detectedTheme = theme;
						enumerator.Dispose();
						return true;
					}
					if (DetectThemeFromResources(ref detectedTheme, current))
					{
						return true;
					}
				}
			}
			enumerator.Dispose();
			return false;
		}

		[SecurityCritical]
		private static void OnThemeChanged(Theme newTheme)
		{
			EventHandler<OnThemeChangedEventArgs> isThemeChanged = ThemeManager.IsThemeChanged;
			if (isThemeChanged != null)
			{
				isThemeChanged(Application.Current, new OnThemeChangedEventArgs(newTheme));
			}
		}

		private static bool AreResourceDictionarySourcesEqual(ResourceDictionary first, ResourceDictionary second)
		{
			if (first == null || second == null)
			{
				return false;
			}
			if (first.Source == null || second.Source == null)
			{
				try
				{
					foreach (object key in first.Keys)
					{
						if (!second.Contains(key) || !object.Equals(first[key], second[key]))
						{
							return false;
						}
					}
				}
				catch (Exception ex)
				{
					Trace.TraceError(string.Format("Could not compare resource dictionaries: {0} {1} {2}", ex, Environment.NewLine, ex.StackTrace));
					return false;
				}
				return true;
			}
			return Uri.Compare(first.Source, second.Source, UriComponents.Host | UriComponents.Path, UriFormat.SafeUnescaped, StringComparison.OrdinalIgnoreCase) == 0;
		}
	}
}
