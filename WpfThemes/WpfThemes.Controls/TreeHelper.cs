using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace WpfThemes.Controls
{
	internal static class TreeHelper
	{
		[CompilerGenerated]
		private sealed class _003CFindChildren_003Ed__7<T> : IEnumerable<T>, IEnumerable, IEnumerator<T>, IDisposable, IEnumerator where T : DependencyObject
		{
			private int _003C_003E1__state;

			private T _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private DependencyObject source;

			public DependencyObject _003C_003E3__source;

			private bool forceUsingTheVisualTreeHelper;

			public bool _003C_003E3__forceUsingTheVisualTreeHelper;

			private IEnumerable<DependencyObject> _003Cchilds_003E5__1;

			private IEnumerator<DependencyObject> _003C_003Es__2;

			private DependencyObject _003Cchild_003E5__3;

			private IEnumerator<T> _003C_003Es__4;

			private T _003Cdescendant_003E5__5;

			T IEnumerator<T>.Current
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
			public _003CFindChildren_003Ed__7(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if ((uint)(num - -4) <= 1u || (uint)(num - 1) <= 1u)
				{
					try
					{
						if (num == -4 || num == 2)
						{
							try
							{
							}
							finally
							{
								_003C_003Em__Finally2();
							}
						}
					}
					finally
					{
						_003C_003Em__Finally1();
					}
				}
				_003Cchilds_003E5__1 = null;
				_003C_003Es__2 = null;
				_003Cchild_003E5__3 = null;
				_003C_003Es__4 = null;
				_003Cdescendant_003E5__5 = null;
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
						if (source == null)
						{
							break;
						}
						_003Cchilds_003E5__1 = source.GetChildObjects(forceUsingTheVisualTreeHelper);
						_003C_003Es__2 = _003Cchilds_003E5__1.GetEnumerator();
						_003C_003E1__state = -3;
						goto IL_015d;
					case 1:
						_003C_003E1__state = -3;
						goto IL_00d5;
					case 2:
						{
							_003C_003E1__state = -4;
							_003Cdescendant_003E5__5 = null;
							goto IL_013a;
						}
						IL_013a:
						if (_003C_003Es__4.MoveNext())
						{
							_003Cdescendant_003E5__5 = _003C_003Es__4.Current;
							_003C_003E2__current = _003Cdescendant_003E5__5;
							_003C_003E1__state = 2;
							return true;
						}
						_003C_003Em__Finally2();
						_003C_003Es__4 = null;
						_003Cchild_003E5__3 = null;
						goto IL_015d;
						IL_015d:
						if (_003C_003Es__2.MoveNext())
						{
							_003Cchild_003E5__3 = _003C_003Es__2.Current;
							if (_003Cchild_003E5__3 != null && _003Cchild_003E5__3 is T)
							{
								_003C_003E2__current = (T)_003Cchild_003E5__3;
								_003C_003E1__state = 1;
								return true;
							}
							goto IL_00d5;
						}
						_003C_003Em__Finally1();
						_003C_003Es__2 = null;
						_003Cchilds_003E5__1 = null;
						break;
						IL_00d5:
						_003C_003Es__4 = _003Cchild_003E5__3.FindChildren<T>(forceUsingTheVisualTreeHelper).GetEnumerator();
						_003C_003E1__state = -4;
						goto IL_013a;
					}
					return false;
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
				if (_003C_003Es__2 != null)
				{
					_003C_003Es__2.Dispose();
				}
			}

			private void _003C_003Em__Finally2()
			{
				_003C_003E1__state = -3;
				if (_003C_003Es__4 != null)
				{
					_003C_003Es__4.Dispose();
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<T> IEnumerable<T>.GetEnumerator()
			{
				_003CFindChildren_003Ed__7<T> _003CFindChildren_003Ed__;
				if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
				{
					_003C_003E1__state = 0;
					_003CFindChildren_003Ed__ = this;
				}
				else
				{
					_003CFindChildren_003Ed__ = new _003CFindChildren_003Ed__7<T>(0);
				}
				_003CFindChildren_003Ed__.source = _003C_003E3__source;
				_003CFindChildren_003Ed__.forceUsingTheVisualTreeHelper = _003C_003E3__forceUsingTheVisualTreeHelper;
				return _003CFindChildren_003Ed__;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<T>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetAncestors_003Ed__4 : IEnumerable<DependencyObject>, IEnumerable, IEnumerator<DependencyObject>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private DependencyObject _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private DependencyObject child;

			public DependencyObject _003C_003E3__child;

			private DependencyObject _003Cparent_003E5__1;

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
			public _003CGetAncestors_003Ed__4(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_003Cparent_003E5__1 = null;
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
					_003Cparent_003E5__1 = VisualTreeHelper.GetParent(child);
					break;
				case 1:
					_003C_003E1__state = -1;
					_003Cparent_003E5__1 = VisualTreeHelper.GetParent(_003Cparent_003E5__1);
					break;
				}
				if (_003Cparent_003E5__1 != null)
				{
					_003C_003E2__current = _003Cparent_003E5__1;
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
				_003CGetAncestors_003Ed__4 _003CGetAncestors_003Ed__;
				if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
				{
					_003C_003E1__state = 0;
					_003CGetAncestors_003Ed__ = this;
				}
				else
				{
					_003CGetAncestors_003Ed__ = new _003CGetAncestors_003Ed__4(0);
				}
				_003CGetAncestors_003Ed__.child = _003C_003E3__child;
				return _003CGetAncestors_003Ed__;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<DependencyObject>)this).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetChildObjects_003Ed__8 : IEnumerable<DependencyObject>, IEnumerable, IEnumerator<DependencyObject>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private DependencyObject _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			private DependencyObject parent;

			public DependencyObject _003C_003E3__parent;

			private bool forceUsingTheVisualTreeHelper;

			public bool _003C_003E3__forceUsingTheVisualTreeHelper;

			private IEnumerator _003C_003Es__1;

			private object _003Cobj_003E5__2;

			private DependencyObject _003CdepObj_003E5__3;

			private int _003Ccount_003E5__4;

			private int _003Ci_003E5__5;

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
			public _003CGetChildObjects_003Ed__8(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
				_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = _003C_003E1__state;
				if (num == -3 || num == 1)
				{
					try
					{
					}
					finally
					{
						_003C_003Em__Finally1();
					}
				}
				_003C_003Es__1 = null;
				_003Cobj_003E5__2 = null;
				_003CdepObj_003E5__3 = null;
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
						if (parent == null)
						{
							return false;
						}
						if (!forceUsingTheVisualTreeHelper && (parent is ContentElement || parent is FrameworkElement))
						{
							_003C_003Es__1 = LogicalTreeHelper.GetChildren(parent).GetEnumerator();
							_003C_003E1__state = -3;
							goto IL_0104;
						}
						if (!(parent is Visual) && !(parent is Visual3D))
						{
							break;
						}
						_003Ccount_003E5__4 = VisualTreeHelper.GetChildrenCount(parent);
						_003Ci_003E5__5 = 0;
						goto IL_01a1;
					case 1:
						_003C_003E1__state = -3;
						goto IL_00f5;
					case 2:
						{
							_003C_003E1__state = -1;
							_003Ci_003E5__5++;
							goto IL_01a1;
						}
						IL_0104:
						if (_003C_003Es__1.MoveNext())
						{
							_003Cobj_003E5__2 = _003C_003Es__1.Current;
							_003CdepObj_003E5__3 = _003Cobj_003E5__2 as DependencyObject;
							if (_003CdepObj_003E5__3 != null)
							{
								_003C_003E2__current = (DependencyObject)_003Cobj_003E5__2;
								_003C_003E1__state = 1;
								return true;
							}
							goto IL_00f5;
						}
						_003C_003Em__Finally1();
						_003C_003Es__1 = null;
						break;
						IL_01a1:
						if (_003Ci_003E5__5 < _003Ccount_003E5__4)
						{
							_003C_003E2__current = VisualTreeHelper.GetChild(parent, _003Ci_003E5__5);
							_003C_003E1__state = 2;
							return true;
						}
						break;
						IL_00f5:
						_003CdepObj_003E5__3 = null;
						_003Cobj_003E5__2 = null;
						goto IL_0104;
					}
					return false;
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
				IDisposable disposable = _003C_003Es__1 as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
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
				_003CGetChildObjects_003Ed__8 _003CGetChildObjects_003Ed__;
				if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
				{
					_003C_003E1__state = 0;
					_003CGetChildObjects_003Ed__ = this;
				}
				else
				{
					_003CGetChildObjects_003Ed__ = new _003CGetChildObjects_003Ed__8(0);
				}
				_003CGetChildObjects_003Ed__.parent = _003C_003E3__parent;
				_003CGetChildObjects_003Ed__.forceUsingTheVisualTreeHelper = _003C_003E3__forceUsingTheVisualTreeHelper;
				return _003CGetChildObjects_003Ed__;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<DependencyObject>)this).GetEnumerator();
			}
		}

		public static double GetVisibleWidth(FrameworkElement element, UIElement parent)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			Point point = element.TransformToAncestor(parent).Transform(new Point(0.0, 0.0));
			int num = (int)Math.Floor(element.ActualWidth);
			IInputElement inputElement = parent.InputHitTest(new Point(point.X + (double)num, point.Y));
			if (IsAncestorTill(inputElement as FrameworkElement, element, parent))
			{
				return num;
			}
			int num2 = (int)Math.Floor(element.ActualWidth);
			int num3 = 0;
			while (num3 < num2)
			{
				num = (num2 + num3) / 2;
				inputElement = parent.InputHitTest(new Point(point.X + (double)num, point.Y));
				if (IsAncestorTill(inputElement as FrameworkElement, element, parent))
				{
					inputElement = parent.InputHitTest(new Point(point.X + (double)num + 1.0, point.Y));
					if (!IsAncestorTill(inputElement as FrameworkElement, element, parent))
					{
						return num;
					}
					num3 = num;
				}
				else
				{
					num2 = num;
				}
			}
			return element.ActualWidth;
		}

		private static bool IsAncestorTill(FrameworkElement element, object ancestor, object container)
		{
			if (element == null)
			{
				return false;
			}
			FrameworkElement frameworkElement = element;
			do
			{
				if (frameworkElement == ancestor)
				{
					return true;
				}
				if (frameworkElement == container)
				{
					return false;
				}
			}
			while ((frameworkElement = (frameworkElement.Parent ?? VisualTreeHelper.GetParent(frameworkElement)) as FrameworkElement) != null);
			return false;
		}

		public static Visual FindMainTreeVisual(Visual visual)
		{
			DependencyObject dependencyObject = null;
			for (DependencyObject dependencyObject2 = visual; dependencyObject2 != null; dependencyObject2 = VisualTreeHelper.GetParent(dependencyObject2))
			{
				dependencyObject = dependencyObject2;
			}
			return dependencyObject as Visual;
		}

		public static T TryFindParent<T>(this DependencyObject child) where T : DependencyObject
		{
			DependencyObject parentObject = child.GetParentObject();
			if (parentObject == null)
			{
				return null;
			}
			T val = parentObject as T;
			return val ?? parentObject.TryFindParent<T>();
		}

		[IteratorStateMachine(typeof(_003CGetAncestors_003Ed__4))]
		public static IEnumerable<DependencyObject> GetAncestors(this DependencyObject child)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003CGetAncestors_003Ed__4(-2)
			{
				_003C_003E3__child = child
			};
		}

		public static T FindChild<T>(this DependencyObject parent, string childName) where T : DependencyObject
		{
			if (parent == null)
			{
				return null;
			}
			T val = null;
			int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
			for (int i = 0; i < childrenCount; i++)
			{
				DependencyObject child = VisualTreeHelper.GetChild(parent, i);
				T val2 = child as T;
				if (val2 == null)
				{
					val = child.FindChild<T>(childName);
					if (val != null)
					{
						break;
					}
					continue;
				}
				if (!string.IsNullOrEmpty(childName))
				{
					IFrameworkInputElement frameworkInputElement = child as IFrameworkInputElement;
					if (frameworkInputElement != null && frameworkInputElement.Name == childName)
					{
						val = (T)child;
						break;
					}
					val = child.FindChild<T>(childName);
					if (val != null)
					{
						break;
					}
					continue;
				}
				val = (T)child;
				break;
			}
			return val;
		}

		public static DependencyObject GetParentObject(this DependencyObject child)
		{
			if (child == null)
			{
				return null;
			}
			ContentElement contentElement = child as ContentElement;
			if (contentElement != null)
			{
				DependencyObject parent = ContentOperations.GetParent(contentElement);
				if (parent != null)
				{
					return parent;
				}
				FrameworkContentElement frameworkContentElement = contentElement as FrameworkContentElement;
				return (frameworkContentElement != null) ? frameworkContentElement.Parent : null;
			}
			DependencyObject parent2 = VisualTreeHelper.GetParent(child);
			if (parent2 != null)
			{
				return parent2;
			}
			FrameworkElement frameworkElement = child as FrameworkElement;
			if (frameworkElement != null)
			{
				DependencyObject parent3 = frameworkElement.Parent;
				if (parent3 != null)
				{
					return parent3;
				}
			}
			return null;
		}

		[IteratorStateMachine(typeof(_003CFindChildren_003Ed__7<>))]
		public static IEnumerable<T> FindChildren<T>(this DependencyObject source, bool forceUsingTheVisualTreeHelper = false) where T : DependencyObject
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003CFindChildren_003Ed__7<T>(-2)
			{
				_003C_003E3__source = source,
				_003C_003E3__forceUsingTheVisualTreeHelper = forceUsingTheVisualTreeHelper
			};
		}

		[IteratorStateMachine(typeof(_003CGetChildObjects_003Ed__8))]
		public static IEnumerable<DependencyObject> GetChildObjects(this DependencyObject parent, bool forceUsingTheVisualTreeHelper = false)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003CGetChildObjects_003Ed__8(-2)
			{
				_003C_003E3__parent = parent,
				_003C_003E3__forceUsingTheVisualTreeHelper = forceUsingTheVisualTreeHelper
			};
		}

		public static T TryFindFromPoint<T>(UIElement reference, Point point) where T : DependencyObject
		{
			DependencyObject dependencyObject = reference.InputHitTest(point) as DependencyObject;
			if (dependencyObject == null)
			{
				return null;
			}
			if (dependencyObject is T)
			{
				return (T)dependencyObject;
			}
			return dependencyObject.TryFindParent<T>();
		}
	}
}
