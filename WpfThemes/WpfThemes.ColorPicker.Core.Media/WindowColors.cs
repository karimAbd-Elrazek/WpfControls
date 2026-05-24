using System;
using System.Windows.Media;
using Microsoft.Win32;

namespace WpfThemes.ColorPicker.Core.Media
{
	public static class WindowColors
	{
		private static Color? _colorizationMode;

		private static bool? _colorizationOpaqueBlend;

		public static Color ColorizationColor
		{
			get
			{
				if (_colorizationMode.HasValue)
				{
					return _colorizationMode.Value;
				}
				try
				{
					_colorizationMode = GetDWMColorValue("ColorizationColor");
				}
				catch
				{
					_colorizationMode = Color.FromArgb(byte.MaxValue, 175, 175, 175);
				}
				return _colorizationMode.Value;
			}
		}

		public static bool ColorizationOpaqueBlend
		{
			get
			{
				if (_colorizationOpaqueBlend.HasValue)
				{
					return _colorizationOpaqueBlend.Value;
				}
				try
				{
					_colorizationOpaqueBlend = GetDWMBoolValue("ColorizationOpaqueBlend");
				}
				catch
				{
					_colorizationOpaqueBlend = false;
				}
				return _colorizationOpaqueBlend.Value;
			}
		}

		private static int GetDWMIntValue(string keyName)
		{
			RegistryKey currentUser = Registry.CurrentUser;
			RegistryKey registryKey = currentUser.CreateSubKey("Software\\Microsoft\\Windows\\DWM", RegistryKeyPermissionCheck.ReadSubTree, RegistryOptions.None);
			return (int)registryKey.GetValue(keyName);
		}

		private static Color GetDWMColorValue(string keyName)
		{
			int dWMIntValue = GetDWMIntValue(keyName);
			byte[] bytes = BitConverter.GetBytes(dWMIntValue);
			Color result = default(Color);
			result.B = bytes[0];
			result.G = bytes[1];
			result.R = bytes[2];
			result.A = byte.MaxValue;
			return result;
		}

		private static bool GetDWMBoolValue(string keyName)
		{
			int dWMIntValue = GetDWMIntValue(keyName);
			return dWMIntValue != 0;
		}
	}
}
