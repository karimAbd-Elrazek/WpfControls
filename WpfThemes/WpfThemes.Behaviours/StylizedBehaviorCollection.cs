using System.Windows;
using Microsoft.Xaml.Behaviors;

namespace WpfThemes.Behaviours
{
	internal class StylizedBehaviorCollection : FreezableCollection<Behavior>
	{
		protected override Freezable CreateInstanceCore()
		{
			return new StylizedBehaviorCollection();
		}
	}
}
