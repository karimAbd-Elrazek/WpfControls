using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Win32;

namespace Localization
{
	public static class LanguageStorage
	{
		private static string _langDir;

		private static string _previousLanguageName;

		public static readonly Dictionary<string, XmlDocument> FullDocuments = new Dictionary<string, XmlDocument>();

		public static readonly Dictionary<string, Dictionary<string, XmlDocument>> SeparatedDocuments = new Dictionary<string, Dictionary<string, XmlDocument>>();

		public static XmlDocument GetLanguageDocument(string xPath)
		{
			string currentLanguage = GetCurrentLanguage();
			string text = xPath.Replace("Localization/", string.Empty);
			Dictionary<string, XmlDocument> value;
			if (SeparatedDocuments.TryGetValue(currentLanguage, out value))
			{
				XmlDocument value2;
				if (value.TryGetValue(text, out value2))
				{
					return value2;
				}
				XmlDocument fullDocument = GetFullDocument();
				value2 = CreateSeparated(fullDocument, text);
				if (value2 != null)
				{
					value[text] = value2;
					return value2;
				}
				return fullDocument;
			}
			XmlDocument fullDocument2 = GetFullDocument();
			XmlDocument xmlDocument = CreateSeparated(fullDocument2, text);
			if (xmlDocument != null)
			{
				SeparatedDocuments[currentLanguage] = new Dictionary<string, XmlDocument> { { text, xmlDocument } };
				return xmlDocument;
			}
			return fullDocument2;
		}

		public static string GetItem(string nodeName, string key)
		{
			string currentLanguage = GetCurrentLanguage();
			Dictionary<string, XmlDocument> value;
			if (SeparatedDocuments.TryGetValue(currentLanguage, out value))
			{
				XmlDocument value2;
				if (value.TryGetValue(nodeName, out value2))
				{
					return GetItem(value2, nodeName, key);
				}
				XmlDocument fullDocument = GetFullDocument();
				value2 = CreateSeparated(fullDocument, nodeName);
				if (value2 != null)
				{
					value[nodeName] = value2;
					return GetItem(value2, nodeName, key);
				}
				return GetItem(fullDocument, nodeName, key);
			}
			XmlDocument fullDocument2 = GetFullDocument();
			XmlDocument xmlDocument = CreateSeparated(fullDocument2, nodeName);
			if (xmlDocument != null)
			{
				SeparatedDocuments[currentLanguage] = new Dictionary<string, XmlDocument> { { nodeName, xmlDocument } };
				return GetItem(xmlDocument, nodeName, key);
			}
			return GetItem(fullDocument2, nodeName, key);
		}

		public static string GetAttributeValue(string nodeName, string attributeName)
		{
			string currentLanguage = GetCurrentLanguage();
			Dictionary<string, XmlDocument> value;
			if (SeparatedDocuments.TryGetValue(currentLanguage, out value))
			{
				XmlDocument value2;
				if (value.TryGetValue(nodeName, out value2))
				{
					return GetAttributeValue(value2, nodeName, attributeName);
				}
				XmlDocument fullDocument = GetFullDocument();
				value2 = CreateSeparated(fullDocument, nodeName);
				if (value2 != null)
				{
					value[nodeName] = value2;
					return GetAttributeValue(value2, nodeName, attributeName);
				}
				return GetAttributeValue(fullDocument, nodeName, attributeName);
			}
			XmlDocument fullDocument2 = GetFullDocument();
			XmlDocument xmlDocument = CreateSeparated(fullDocument2, nodeName);
			if (xmlDocument != null)
			{
				SeparatedDocuments[currentLanguage] = new Dictionary<string, XmlDocument> { { nodeName, xmlDocument } };
				return GetAttributeValue(xmlDocument, nodeName, attributeName);
			}
			return GetAttributeValue(fullDocument2, nodeName, attributeName);
		}

		private static string GetItem(XmlDocument document, string nodeName, string key)
		{
			XmlNode xmlNode = document.SelectSingleNode("/Localization/" + nodeName + "/" + key);
			string result = "Localization error";
			if (xmlNode != null)
			{
				result = xmlNode.InnerText.ReplaceSymbols();
			}
			return result;
		}

		private static string GetAttributeValue(XmlDocument document, string nodeName, string attributeName)
		{
			XmlNode xmlNode = document.SelectSingleNode("/Localization/" + nodeName);
			string result = "Localization error";
			if (xmlNode != null)
			{
				XmlAttributeCollection attributes = xmlNode.Attributes;
				if (attributes != null)
				{
					XmlAttribute xmlAttribute = attributes[attributeName];
					if (xmlAttribute != null)
					{
						result = xmlAttribute.Value.ReplaceSymbols();
					}
				}
			}
			return result;
		}

		private static XmlDocument GetFullDocument()
		{
			string languagesDirectory = GetLanguagesDirectory();
			string currentLanguage = GetCurrentLanguage();
			XmlDocument value;
			if (!FullDocuments.TryGetValue(currentLanguage, out value))
			{
				value = new XmlDocument();
				value.Load(Path.Combine(languagesDirectory, currentLanguage + ".xml"));
				FullDocuments[currentLanguage] = value;
			}
			return value;
		}

		private static XmlDocument CreateSeparated(XmlDocument fullDocument, string nodeName)
		{
			XmlElement documentElement = fullDocument.DocumentElement;
			XmlNodeList xmlNodeList = ((documentElement != null) ? documentElement.GetElementsByTagName(nodeName) : null);
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				XmlDocument xmlDocument = new XmlDocument();
				XmlElement xmlElement = xmlDocument.CreateElement(string.Empty, "Localization", string.Empty);
				xmlDocument.AppendChild(xmlElement);
				XmlNode newChild = xmlDocument.ImportNode(xmlNodeList[0], true);
				xmlElement.AppendChild(newChild);
				return xmlDocument;
			}
			return null;
		}

		private static string GetCurrentLanguage()
		{
			string text = GetRegistryValue("CurrentLanguage");
			if (text == _previousLanguageName)
			{
				return text;
			}
			string languagesDirectory = GetLanguagesDirectory();
			if (string.IsNullOrEmpty(text))
			{
				string name = CultureInfo.InstalledUICulture.Name;
				string path = Path.Combine(languagesDirectory, name + ".xml");
				text = (File.Exists(path) ? name : "ru-RU");
			}
			else
			{
				string path2 = Path.Combine(languagesDirectory, text + ".xml");
				if (!File.Exists(path2))
				{
					text = "ru-RU";
				}
			}
			_previousLanguageName = text;
			return text;
		}

		/// <summary>
		/// Override to point at a custom Languages folder. If unset, falls back to a "Languages"
		/// sub-folder next to the assembly (or one level up, for legacy layouts).
		/// </summary>
		public static string LanguagesDirectory
		{
			get { return GetLanguagesDirectory(); }
			set { _langDir = value; }
		}

		private static string GetLanguagesDirectory()
		{
			if (!string.IsNullOrEmpty(_langDir))
			{
				return _langDir;
			}
			string asmDir = Path.GetDirectoryName(typeof(LanguageStorage).Assembly.Location);
			string sideBySide = Path.Combine(asmDir, "Languages");
			if (Directory.Exists(sideBySide))
			{
				_langDir = sideBySide;
				return _langDir;
			}
			string oneUp = Path.Combine(Directory.GetParent(asmDir).FullName, "Languages");
			_langDir = oneUp;
			return _langDir;
		}

		private static string ReplaceSymbols(this string item)
		{
			return item.Replace("\\n", Environment.NewLine).Replace("&qout;", "\"").Replace("&#x0a;", Environment.NewLine)
				.Replace("&lt;", "<")
				.Replace("&gt;", ">");
		}

		private static string GetRegistryValue(string name)
		{
			RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Localization") ?? Registry.CurrentUser.OpenSubKey("Localization");
			if (registryKey == null)
			{
				return string.Empty;
			}
			using (registryKey)
			{
				return registryKey.GetValue(name, string.Empty).ToString();
			}
		}
	}
}
