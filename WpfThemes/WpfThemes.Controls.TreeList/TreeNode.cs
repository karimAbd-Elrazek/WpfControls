using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;

namespace WpfThemes.Controls.TreeList
{
	public sealed class TreeNode : INotifyPropertyChanged
	{
		private class NodeCollection : Collection<TreeNode>
		{
			private TreeNode _owner;

			public NodeCollection(TreeNode owner)
			{
				_owner = owner;
			}

			protected override void ClearItems()
			{
				while (base.Count != 0)
				{
					RemoveAt(base.Count - 1);
				}
			}

			protected override void InsertItem(int index, TreeNode item)
			{
				if (item == null)
				{
					throw new ArgumentNullException("item");
				}
				if (item.Parent != _owner)
				{
					if (item.Parent != null)
					{
						item.Parent.Children.Remove(item);
					}
					item._parent = _owner;
					item.Index = index;
					for (int i = index; i < base.Count; i++)
					{
						base[i].Index++;
					}
					base.InsertItem(index, item);
				}
			}

			protected override void RemoveItem(int index)
			{
				TreeNode treeNode = base[index];
				treeNode._parent = null;
				treeNode.Index = -1;
				for (int i = index + 1; i < base.Count; i++)
				{
					base[i].Index--;
				}
				base.RemoveItem(index);
			}

			protected override void SetItem(int index, TreeNode item)
			{
				if (item == null)
				{
					throw new ArgumentNullException("item");
				}
				RemoveAt(index);
				InsertItem(index, item);
			}
		}

		[CompilerGenerated]
		private sealed class _003Cget_AllVisibleChildren_003Ed__53 : IEnumerable<TreeNode>, IEnumerable, IEnumerator<TreeNode>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private TreeNode _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public TreeNode _003C_003E4__this;

			private int _003Clevel_003E5__1;

			private TreeNode _003Cnode_003E5__2;

			TreeNode IEnumerator<TreeNode>.Current
			{
				[DebuggerHidden]
				get
				{
					return _003C_003E2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return _003C_003E2__current;
				}
			}

			[DebuggerHidden]
			public _003Cget_AllVisibleChildren_003Ed__53(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_003Cnode_003E5__2 = null;
				_003C_003E1__state = -2;
			}

			private bool MoveNext()
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003Clevel_003E5__1 = _003C_003E4__this.Level;
					_003Cnode_003E5__2 = _003C_003E4__this;
					break;
				case 1:
					_003C_003E1__state = -1;
					break;
				}
				_003Cnode_003E5__2 = _003Cnode_003E5__2.NextVisibleNode;
				if (_003Cnode_003E5__2 != null && _003Cnode_003E5__2.Level > _003Clevel_003E5__1)
				{
					_003C_003E2__current = _003Cnode_003E5__2;
					_003C_003E1__state = 1;
					return true;
				}
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<TreeNode> IEnumerable<TreeNode>.GetEnumerator()
			{
				_003Cget_AllVisibleChildren_003Ed__53 result;
				if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
				{
					_003C_003E1__state = 0;
					result = this;
				}
				else
				{
					result = new _003Cget_AllVisibleChildren_003Ed__53(0)
					{
						_003C_003E4__this = _003C_003E4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<TreeNode>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly TreeList _003CTree_003Ek__BackingField;

		private INotifyCollectionChanged _childrenSource;

		private bool _isExpanded;

		private bool _isSelected;

		private TreeNode _parent;

		private object _tag;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly Collection<TreeNode> _003CChildren_003Ek__BackingField;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private readonly ReadOnlyCollection<TreeNode> _003CNodes_003Ek__BackingField;

		internal TreeList Tree
		{
			[CompilerGenerated]
			get
			{
				return _003CTree_003Ek__BackingField;
			}
		}

		internal INotifyCollectionChanged ChildrenSource
		{
			get
			{
				return _childrenSource;
			}
			set
			{
				if (_childrenSource != null)
				{
					_childrenSource.CollectionChanged -= ChildrenChanged;
				}
				_childrenSource = value;
				if (_childrenSource != null)
				{
					_childrenSource.CollectionChanged += ChildrenChanged;
				}
			}
		}

		public int Index { get; private set; } = -1;


		internal bool IsVisible
		{
			get
			{
				for (TreeNode parent = _parent; parent != null; parent = parent.Parent)
				{
					if (!parent.IsExpanded)
					{
						return false;
					}
				}
				return true;
			}
		}

		public bool IsExpandedOnce { get; internal set; }

		public bool HasChildren { get; internal set; }

		public bool IsExpanded
		{
			get
			{
				return _isExpanded;
			}
			set
			{
				if (value != IsExpanded)
				{
					Tree.SetIsExpanded(this, value);
					OnPropertyChanged("IsExpanded");
					OnPropertyChanged("IsExpandable");
				}
			}
		}

		public bool IsExpandable
		{
			get
			{
				return (HasChildren && !IsExpandedOnce) || Nodes.Count > 0;
			}
		}

		public bool IsSelected
		{
			get
			{
				return _isSelected;
			}
			set
			{
				if (value != _isSelected)
				{
					_isSelected = value;
					OnPropertyChanged("IsSelected");
				}
			}
		}

		public TreeNode Parent
		{
			get
			{
				return _parent;
			}
		}

		public int Level
		{
			get
			{
				if (_parent == null)
				{
					return -1;
				}
				return _parent.Level + 1;
			}
		}

		public TreeNode PreviousNode
		{
			get
			{
				if (_parent != null)
				{
					int index = Index;
					if (index > 0)
					{
						return _parent.Nodes[index - 1];
					}
				}
				return null;
			}
		}

		public TreeNode NextNode
		{
			get
			{
				if (_parent != null)
				{
					int index = Index;
					if (index < _parent.Nodes.Count - 1)
					{
						return _parent.Nodes[index + 1];
					}
				}
				return null;
			}
		}

		internal TreeNode BottomNode
		{
			get
			{
				TreeNode parent = Parent;
				if (parent != null)
				{
					if (parent.NextNode != null)
					{
						return parent.NextNode;
					}
					return parent.BottomNode;
				}
				return null;
			}
		}

		internal TreeNode NextVisibleNode
		{
			get
			{
				if (IsExpanded && Nodes.Count > 0)
				{
					return Nodes[0];
				}
				TreeNode nextNode = NextNode;
				if (nextNode != null)
				{
					return nextNode;
				}
				return BottomNode;
			}
		}

		public int VisibleChildrenCount
		{
			get
			{
				return AllVisibleChildren.Count();
			}
		}

		public IEnumerable<TreeNode> AllVisibleChildren
		{
			[IteratorStateMachine(typeof(_003Cget_AllVisibleChildren_003Ed__53))]
			get
			{
				//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
				_003Cget_AllVisibleChildren_003Ed__53 _003Cget_AllVisibleChildren_003Ed__ = new _003Cget_AllVisibleChildren_003Ed__53(-2);
				_003Cget_AllVisibleChildren_003Ed__._003C_003E4__this = this;
				return _003Cget_AllVisibleChildren_003Ed__;
			}
		}

		public object Tag
		{
			get
			{
				return _tag;
			}
		}

		internal Collection<TreeNode> Children
		{
			[CompilerGenerated]
			get
			{
				return _003CChildren_003Ek__BackingField;
			}
		}

		public ReadOnlyCollection<TreeNode> Nodes
		{
			[CompilerGenerated]
			get
			{
				return _003CNodes_003Ek__BackingField;
			}
		}

		private bool IsFilter { get; set; }

		private bool IsMatch { get; set; }

		private bool HasMatchInTree { get; set; }

		public event PropertyChangedEventHandler PropertyChanged;

		private void OnPropertyChanged(string name)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, new PropertyChangedEventArgs(name));
			}
		}

		internal void AssignIsExpanded(bool value)
		{
			_isExpanded = value;
		}

		internal TreeNode(TreeList tree, object tag)
		{
			if (tree == null)
			{
				throw new ArgumentNullException("tree");
			}
			_003CTree_003Ek__BackingField = tree;
			_003CChildren_003Ek__BackingField = new NodeCollection(this);
			_003CNodes_003Ek__BackingField = new ReadOnlyCollection<TreeNode>(Children);
			_tag = tag;
		}

		public override string ToString()
		{
			if (Tag != null)
			{
				return Tag.ToString();
			}
			return base.ToString();
		}

		private void ChildrenChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			switch (e.Action)
			{
			case NotifyCollectionChangedAction.Add:
			{
				if (e.NewItems == null)
				{
					break;
				}
				int num = e.NewStartingIndex;
				int rowIndex = Tree.Rows.IndexOf(this);
				foreach (object newItem in e.NewItems)
				{
					Tree.InsertNewNode(this, newItem, rowIndex, num);
					num++;
				}
				break;
			}
			case NotifyCollectionChangedAction.Remove:
				if (Children.Count > e.OldStartingIndex)
				{
					RemoveChildAt(e.OldStartingIndex);
				}
				break;
			case NotifyCollectionChangedAction.Replace:
			case NotifyCollectionChangedAction.Move:
			case NotifyCollectionChangedAction.Reset:
				while (Children.Count > 0)
				{
					RemoveChildAt(0);
				}
				Tree.CreateChildrenNodes(this);
				break;
			}
			HasChildren = Children.Count > 0;
			OnPropertyChanged("IsExpandable");
		}

		private void RemoveChildAt(int index)
		{
			TreeNode node = Children[index];
			Tree.DropChildrenRows(node, true);
			ClearChildrenSource(node);
			Children.RemoveAt(index);
		}

		private void ClearChildrenSource(TreeNode node)
		{
			node.ChildrenSource = null;
			foreach (TreeNode child in node.Children)
			{
				ClearChildrenSource(child);
			}
		}

		public void ExpandAll()
		{
			IsExpanded = true;
			foreach (TreeNode child in Children)
			{
				child.ExpandAll();
			}
		}

		public void CollapseAll()
		{
			IsExpanded = false;
			foreach (TreeNode child in Children)
			{
				child.CollapseAll();
			}
		}

		public void Filter()
		{
			bool isFilter = (IsMatch = false);
			IsFilter = isFilter;
			foreach (TreeNode child in Children)
			{
				child.Filter();
				if (child.IsMatch)
				{
					isFilter = (HasMatchInTree = true);
					IsFilter = isFilter;
				}
			}
			if (Tag != null)
			{
				IFilterNode filterNode = Tag as IFilterNode;
				if (filterNode != null)
				{
					IsFilter = true;
					IsMatch = filterNode.IsMatch;
				}
			}
		}
	}
}
