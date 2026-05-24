using System.Windows.Media.Animation;

namespace WpfThemes.Transitions.Extensions
{
	internal static class AnimationExtensions
	{
		internal static void SetDesiredFrameRate(this Timeline animation, int? fps)
		{
			Timeline.SetDesiredFrameRate(animation, fps);
		}
	}
}
