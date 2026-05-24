using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;

namespace WpfThemes.ColorPicker.Core.Input
{
	[TypeConverter(typeof(KeyModifierCollectionConverter))]
	public class KeyModifierCollection : Collection<KeyModifier>
	{
		public bool AreActive
		{
			get
			{
				if (base.Count == 0)
				{
					return true;
				}
				if (Contains(KeyModifier.Blocked))
				{
					return false;
				}
				if (Contains(KeyModifier.Exact))
				{
					return IsExactMatch();
				}
				return MatchAny();
			}
		}

		private static bool IsKeyPressed(KeyModifier modifier, ICollection<Key> keys)
		{
			switch (modifier)
			{
			case KeyModifier.Alt:
				return keys.Contains(Key.LeftAlt) || keys.Contains(Key.RightAlt);
			case KeyModifier.LeftAlt:
				return keys.Contains(Key.LeftAlt);
			case KeyModifier.RightAlt:
				return keys.Contains(Key.RightAlt);
			case KeyModifier.Ctrl:
				return keys.Contains(Key.LeftCtrl) || keys.Contains(Key.RightCtrl);
			case KeyModifier.LeftCtrl:
				return keys.Contains(Key.LeftCtrl);
			case KeyModifier.RightCtrl:
				return keys.Contains(Key.RightCtrl);
			case KeyModifier.Shift:
				return keys.Contains(Key.LeftShift) || keys.Contains(Key.RightShift);
			case KeyModifier.LeftShift:
				return keys.Contains(Key.LeftShift);
			case KeyModifier.RightShift:
				return keys.Contains(Key.RightShift);
			case KeyModifier.None:
				return true;
			default:
				throw new NotSupportedException("Unknown modifier");
			}
		}

		private static bool HasModifier(Key key, ICollection<KeyModifier> modifiers)
		{
			switch (key)
			{
			case Key.LeftAlt:
				return modifiers.Contains(KeyModifier.Alt) || modifiers.Contains(KeyModifier.LeftAlt);
			case Key.RightAlt:
				return modifiers.Contains(KeyModifier.Alt) || modifiers.Contains(KeyModifier.RightAlt);
			case Key.LeftCtrl:
				return modifiers.Contains(KeyModifier.Ctrl) || modifiers.Contains(KeyModifier.LeftCtrl);
			case Key.RightCtrl:
				return modifiers.Contains(KeyModifier.Ctrl) || modifiers.Contains(KeyModifier.RightCtrl);
			case Key.LeftShift:
				return modifiers.Contains(KeyModifier.Shift) || modifiers.Contains(KeyModifier.LeftShift);
			case Key.RightShift:
				return modifiers.Contains(KeyModifier.Shift) || modifiers.Contains(KeyModifier.RightShift);
			default:
				throw new NotSupportedException("Unknown key");
			}
		}

		private bool IsExactMatch()
		{
			HashSet<KeyModifier> keyModifiers = GetKeyModifiers();
			HashSet<Key> keysPressed = GetKeysPressed();
			if (Contains(KeyModifier.None))
			{
				return keyModifiers.Count == 0 && keysPressed.Count == 0;
			}
			foreach (KeyModifier item in keyModifiers)
			{
				if (!IsKeyPressed(item, keysPressed))
				{
					return false;
				}
			}
			foreach (Key item2 in keysPressed)
			{
				if (!HasModifier(item2, keyModifiers))
				{
					return false;
				}
			}
			return true;
		}

		private bool MatchAny()
		{
			if (Contains(KeyModifier.None))
			{
				return true;
			}
			HashSet<KeyModifier> keyModifiers = GetKeyModifiers();
			HashSet<Key> keysPressed = GetKeysPressed();
			foreach (KeyModifier item in keyModifiers)
			{
				if (IsKeyPressed(item, keysPressed))
				{
					return true;
				}
			}
			return false;
		}

		private HashSet<KeyModifier> GetKeyModifiers()
		{
			HashSet<KeyModifier> hashSet = new HashSet<KeyModifier>();
			using (IEnumerator<KeyModifier> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyModifier current = enumerator.Current;
					KeyModifier keyModifier = current;
					KeyModifier keyModifier2 = keyModifier;
					if ((uint)(keyModifier2 - 2) <= 8u && !hashSet.Contains(current))
					{
						hashSet.Add(current);
					}
				}
			}
			return hashSet;
		}

		private HashSet<Key> GetKeysPressed()
		{
			HashSet<Key> hashSet = new HashSet<Key>();
			if (Keyboard.IsKeyDown(Key.LeftAlt))
			{
				hashSet.Add(Key.LeftAlt);
			}
			if (Keyboard.IsKeyDown(Key.RightAlt))
			{
				hashSet.Add(Key.RightAlt);
			}
			if (Keyboard.IsKeyDown(Key.LeftCtrl))
			{
				hashSet.Add(Key.LeftCtrl);
			}
			if (Keyboard.IsKeyDown(Key.RightCtrl))
			{
				hashSet.Add(Key.RightCtrl);
			}
			if (Keyboard.IsKeyDown(Key.LeftShift))
			{
				hashSet.Add(Key.LeftShift);
			}
			if (Keyboard.IsKeyDown(Key.RightShift))
			{
				hashSet.Add(Key.RightShift);
			}
			return hashSet;
		}
	}
}
