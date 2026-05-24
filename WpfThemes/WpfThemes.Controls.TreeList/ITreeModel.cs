using System.Collections;

namespace WpfThemes.Controls.TreeList
{
	public interface ITreeModel
	{
		IEnumerable GetChildren(object parent);

		bool HasChildren(object parent);
	}
}
