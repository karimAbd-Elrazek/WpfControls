using ControlzEx.Standard;

namespace WpfThemes.Controls
{
	public interface IWindowPlacementSettings
	{
		WINDOWPLACEMENT Placement { get; set; }

		bool UpgradeSettings { get; set; }

		void Reload();

		void Upgrade();

		void Save();
	}
}
