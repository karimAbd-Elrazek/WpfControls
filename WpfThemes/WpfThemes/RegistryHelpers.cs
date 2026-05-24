using Microsoft.Win32;

namespace WpfThemes
{
	internal class RegistryHelpers
	{
		internal static string GetValue(string name)
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\") ?? Registry.CurrentUser.OpenSubKey("");
			if (registryKey == null)
			{
				return string.Empty;
			}
			using (registryKey)
			{
				return registryKey.GetValue(name, string.Empty).ToString();
			}
		}

		internal static void SetValue(string name, string value)
		{
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\", true);
				if (registryKey == null)
				{
					return;
				}
				using (registryKey)
				{
					registryKey.SetValue(name, value);
				}
			}
			catch
			{
			}
		}
	}
}
