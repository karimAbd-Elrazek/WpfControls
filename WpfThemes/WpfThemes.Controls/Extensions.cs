using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace WpfThemes.Controls
{
	internal static class Extensions
	{
		[CompilerGenerated]
		private sealed class _003CGetLogicalAncestry_003Ed__4 : IEnumerable<DependencyObject>, IEnumerable, IEnumerator<DependencyObject>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private DependencyObject _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private DependencyObject leaf;

			public DependencyObject _003C_003E3__leaf;

			DependencyObject IEnumerator<DependencyObject>.Current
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
			public _003CGetLogicalAncestry_003Ed__4(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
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
					break;
				case 1:
					_003C_003E1__state = -1;
					leaf = LogicalTreeHelper.GetParent(leaf);
					break;
				}
				if (leaf != null)
				{
					_003C_003E2__current = leaf;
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
			IEnumerator<DependencyObject> IEnumerable<DependencyObject>.GetEnumerator()
			{
				_003CGetLogicalAncestry_003Ed__4 _003CGetLogicalAncestry_003Ed__;
				if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
				{
					_003C_003E1__state = 0;
					_003CGetLogicalAncestry_003Ed__ = this;
				}
				else
				{
					_003CGetLogicalAncestry_003Ed__ = new _003CGetLogicalAncestry_003Ed__4(0);
				}
				_003CGetLogicalAncestry_003Ed__.leaf = _003C_003E3__leaf;
				return _003CGetLogicalAncestry_003Ed__;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<DependencyObject>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetVisualAncestry_003Ed__3 : IEnumerable<DependencyObject>, IEnumerable, IEnumerator<DependencyObject>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private DependencyObject _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private DependencyObject leaf;

			public DependencyObject _003C_003E3__leaf;

			DependencyObject IEnumerator<DependencyObject>.Current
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
			public _003CGetVisualAncestry_003Ed__3(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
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
					break;
				case 1:
					_003C_003E1__state = -1;
					leaf = VisualTreeHelper.GetParent(leaf);
					break;
				}
				if (leaf != null)
				{
					_003C_003E2__current = leaf;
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
			IEnumerator<DependencyObject> IEnumerable<DependencyObject>.GetEnumerator()
			{
				_003CGetVisualAncestry_003Ed__3 _003CGetVisualAncestry_003Ed__;
				if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
				{
					_003C_003E1__state = 0;
					_003CGetVisualAncestry_003Ed__ = this;
				}
				else
				{
					_003CGetVisualAncestry_003Ed__ = new _003CGetVisualAncestry_003Ed__3(0);
				}
				_003CGetVisualAncestry_003Ed__.leaf = _003C_003E3__leaf;
				return _003CGetVisualAncestry_003Ed__;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<DependencyObject>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class _003CVisualBreadthFirstTraversal_003Ed__1 : IEnumerable<DependencyObject>, IEnumerable, IEnumerator<DependencyObject>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private DependencyObject _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private DependencyObject node;

			public DependencyObject _003C_003E3__node;

			private int _003Ci_003E5__1;

			private DependencyObject _003Cchild_003E5__2;

			private int _003Ci_003E5__3;

			private DependencyObject _003Cchild_003E5__4;

			private IEnumerator<DependencyObject> _003C_003Es__5;

			private DependencyObject _003Cdescendant_003E5__6;

			DependencyObject IEnumerator<DependencyObject>.Current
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
			public _003CVisualBreadthFirstTraversal_003Ed__1(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == -3 || num == 2)
				{
					try
					{
					}
					finally
					{
						_003C_003Em__Finally1();
					}
				}
				_003Cchild_003E5__2 = null;
				_003Cchild_003E5__4 = null;
				_003C_003Es__5 = null;
				_003Cdescendant_003E5__6 = null;
				_003C_003E1__state = -2;
			}

			private bool MoveNext()
			{
				try
				{
					switch (_003C_003E1__state)
					{
					default:
						return false;
					case 0:
						_003C_003E1__state = -1;
						if (node == null)
						{
							throw new ArgumentNullException("node");
						}
						_003Ci_003E5__1 = 0;
						goto IL_00a5;
					case 1:
						_003C_003E1__state = -1;
						_003Cchild_003E5__2 = null;
						_003Ci_003E5__1++;
						goto IL_00a5;
					case 2:
						{
							_003C_003E1__state = -3;
							_003Cdescendant_003E5__6 = null;
							goto IL_013c;
						}
						IL_016f:
						if (_003Ci_003E5__3 < VisualTreeHelper.GetChildrenCount(node))
						{
							_003Cchild_003E5__4 = VisualTreeHelper.GetChild(node, _003Ci_003E5__3);
							_003C_003Es__5 = _003Cchild_003E5__4.VisualDepthFirstTraversal().GetEnumerator();
							_003C_003E1__state = -3;
							goto IL_013c;
						}
						return false;
						IL_013c:
						if (_003C_003Es__5.MoveNext())
						{
							_003Cdescendant_003E5__6 = _003C_003Es__5.Current;
							_003C_003E2__current = _003Cdescendant_003E5__6;
							_003C_003E1__state = 2;
							return true;
						}
						_003C_003Em__Finally1();
						_003C_003Es__5 = null;
						_003Cchild_003E5__4 = null;
						_003Ci_003E5__3++;
						goto IL_016f;
						IL_00a5:
						if (_003Ci_003E5__1 < VisualTreeHelper.GetChildrenCount(node))
						{
							_003Cchild_003E5__2 = VisualTreeHelper.GetChild(node, _003Ci_003E5__1);
							_003C_003E2__current = _003Cchild_003E5__2;
							_003C_003E1__state = 1;
							return true;
						}
						_003Ci_003E5__3 = 0;
						goto IL_016f;
					}
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				if (_003C_003Es__5 != null)
				{
					_003C_003Es__5.Dispose();
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<DependencyObject> IEnumerable<DependencyObject>.GetEnumerator()
			{
				_003CVisualBreadthFirstTraversal_003Ed__1 _003CVisualBreadthFirstTraversal_003Ed__;
				if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
				{
					_003C_003E1__state = 0;
					_003CVisualBreadthFirstTraversal_003Ed__ = this;
				}
				else
				{
					_003CVisualBreadthFirstTraversal_003Ed__ = new _003CVisualBreadthFirstTraversal_003Ed__1(0);
				}
				_003CVisualBreadthFirstTraversal_003Ed__.node = _003C_003E3__node;
				return _003CVisualBreadthFirstTraversal_003Ed__;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<DependencyObject>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class _003CVisualDepthFirstTraversal_003Ed__0 : IEnumerable<DependencyObject>, IEnumerable, IEnumerator<DependencyObject>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private DependencyObject _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private DependencyObject node;

			public DependencyObject _003C_003E3__node;

			private int _003Ci_003E5__1;

			private DependencyObject _003Cchild_003E5__2;

			private IEnumerator<DependencyObject> _003C_003Es__3;

			private DependencyObject _003Cdescendant_003E5__4;

			DependencyObject IEnumerator<DependencyObject>.Current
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
			public _003CVisualDepthFirstTraversal_003Ed__0(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == -3 || num == 2)
				{
					try
					{
					}
					finally
					{
						_003C_003Em__Finally1();
					}
				}
				_003Cchild_003E5__2 = null;
				_003C_003Es__3 = null;
				_003Cdescendant_003E5__4 = null;
				_003C_003E1__state = -2;
			}

			private bool MoveNext()
			{
				try
				{
					switch (_003C_003E1__state)
					{
					default:
						return false;
					case 0:
						_003C_003E1__state = -1;
						if (node == null)
						{
							throw new ArgumentNullException("node");
						}
						_003C_003E2__current = node;
						_003C_003E1__state = 1;
						return true;
					case 1:
						_003C_003E1__state = -1;
						_003Ci_003E5__1 = 0;
						goto IL_011d;
					case 2:
						{
							_003C_003E1__state = -3;
							_003Cdescendant_003E5__4 = null;
							goto IL_00ea;
						}
						IL_011d:
						if (_003Ci_003E5__1 < VisualTreeHelper.GetChildrenCount(node))
						{
							_003Cchild_003E5__2 = VisualTreeHelper.GetChild(node, _003Ci_003E5__1);
							_003C_003Es__3 = _003Cchild_003E5__2.VisualDepthFirstTraversal().GetEnumerator();
							_003C_003E1__state = -3;
							goto IL_00ea;
						}
						return false;
						IL_00ea:
						if (_003C_003Es__3.MoveNext())
						{
							_003Cdescendant_003E5__4 = _003C_003Es__3.Current;
							_003C_003E2__current = _003Cdescendant_003E5__4;
							_003C_003E1__state = 2;
							return true;
						}
						_003C_003Em__Finally1();
						_003C_003Es__3 = null;
						_003Cchild_003E5__2 = null;
						_003Ci_003E5__1++;
						goto IL_011d;
					}
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void _003C_003Em__Finally1()
			{
				_003C_003E1__state = -1;
				if (_003C_003Es__3 != null)
				{
					_003C_003Es__3.Dispose();
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<DependencyObject> IEnumerable<DependencyObject>.GetEnumerator()
			{
				_003CVisualDepthFirstTraversal_003Ed__0 _003CVisualDepthFirstTraversal_003Ed__;
				if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
				{
					_003C_003E1__state = 0;
					_003CVisualDepthFirstTraversal_003Ed__ = this;
				}
				else
				{
					_003CVisualDepthFirstTraversal_003Ed__ = new _003CVisualDepthFirstTraversal_003Ed__0(0);
				}
				_003CVisualDepthFirstTraversal_003Ed__.node = _003C_003E3__node;
				return _003CVisualDepthFirstTraversal_003Ed__;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<DependencyObject>)this).GetEnumerator();
			}
		}

		[IteratorStateMachine(typeof(_003CVisualDepthFirstTraversal_003Ed__0))]
		public static IEnumerable<DependencyObject> VisualDepthFirstTraversal(this DependencyObject node)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003CVisualDepthFirstTraversal_003Ed__0(-2)
			{
				_003C_003E3__node = node
			};
		}

		[IteratorStateMachine(typeof(_003CVisualBreadthFirstTraversal_003Ed__1))]
		public static IEnumerable<DependencyObject> VisualBreadthFirstTraversal(this DependencyObject node)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003CVisualBreadthFirstTraversal_003Ed__1(-2)
			{
				_003C_003E3__node = node
			};
		}

		public static bool IsAncestorOf(this DependencyObject parent, DependencyObject node)
		{
			return node != null && parent.VisualDepthFirstTraversal().Contains(node);
		}

		[IteratorStateMachine(typeof(_003CGetVisualAncestry_003Ed__3))]
		public static IEnumerable<DependencyObject> GetVisualAncestry(this DependencyObject leaf)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003CGetVisualAncestry_003Ed__3(-2)
			{
				_003C_003E3__leaf = leaf
			};
		}

		[IteratorStateMachine(typeof(_003CGetLogicalAncestry_003Ed__4))]
		public static IEnumerable<DependencyObject> GetLogicalAncestry(this DependencyObject leaf)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003CGetLogicalAncestry_003Ed__4(-2)
			{
				_003C_003E3__leaf = leaf
			};
		}

		public static bool IsDescendantOf(this DependencyObject leaf, DependencyObject ancestor)
		{
			DependencyObject leaf2 = null;
			foreach (DependencyObject item in leaf.GetVisualAncestry())
			{
				if (object.Equals(item, ancestor))
				{
					return true;
				}
				leaf2 = item;
			}
			return leaf2.GetLogicalAncestry().Contains(ancestor);
		}

		public static T Invoke<T>(this DispatcherObject dispatcherObject, Func<T> func)
		{
			if (dispatcherObject == null)
			{
				throw new ArgumentNullException("dispatcherObject");
			}
			if (func == null)
			{
				throw new ArgumentNullException("func");
			}
			if (dispatcherObject.Dispatcher.CheckAccess())
			{
				return func();
			}
			return dispatcherObject.Dispatcher.Invoke((Func<T>)func.Invoke);
		}

		public static void Invoke(this DispatcherObject dispatcherObject, Action invokeAction)
		{
			if (dispatcherObject == null)
			{
				throw new ArgumentNullException("dispatcherObject");
			}
			if (invokeAction == null)
			{
				throw new ArgumentNullException("invokeAction");
			}
			if (dispatcherObject.Dispatcher.CheckAccess())
			{
				invokeAction();
			}
			else
			{
				dispatcherObject.Dispatcher.Invoke(invokeAction);
			}
		}

		public static void BeginInvoke(this DispatcherObject dispatcherObject, Action invokeAction, DispatcherPriority priority = DispatcherPriority.Background)
		{
			if (dispatcherObject == null)
			{
				throw new ArgumentNullException("dispatcherObject");
			}
			if (invokeAction == null)
			{
				throw new ArgumentNullException("invokeAction");
			}
			dispatcherObject.Dispatcher.BeginInvoke(priority, invokeAction);
		}

		public static void ExecuteWhenLoaded(this FrameworkElement element, Action invokeAction)
		{
			if (element.IsLoaded)
			{
				element.Invoke(invokeAction);
				return;
			}
			RoutedEventHandler handler = null;
			handler = delegate
			{
				element.Loaded -= handler;
				element.Invoke(invokeAction);
			};
			element.Loaded += handler;
		}
	}
}
