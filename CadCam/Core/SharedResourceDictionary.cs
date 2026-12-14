using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Windows;
using SteelsCAM.Data;
using SteelsCAM.Localization;

namespace SteelsCAM.CadCam;

public class SharedResourceDictionary : ResourceDictionary
{
	public static Dictionary<Uri, ResourceDictionary> _sharedDictionaries = new Dictionary<Uri, ResourceDictionary>();
	private Uri uri_0;

	public new Uri Source
	{
		get => uri_0;
		set
		{
			uri_0 = value;
			if (_sharedDictionaries.TryGetValue(value, out ResourceDictionary dictionary))
			{
				MergedDictionaries.Add(dictionary);
				return;
			}

			LoadDictionary(value);
			if (!IsInDesignMode)
			{
				_sharedDictionaries.Add(value, this);
			}
		}
	}

	private void LoadDictionary(Uri source)
	{
		string path = source.OriginalString;
		if (path.IndexOf("/resources/", StringComparison.OrdinalIgnoreCase) < 0
			|| !path.EndsWith(".xaml", StringComparison.OrdinalIgnoreCase))
		{
			base.Source = source;
			return;
		}

		string[] name = Path.GetFileNameWithoutExtension(path.Substring(path.LastIndexOf('/') + 1))
			.ToLowerInvariant().Split('.');
		string section = name[0];
		CultureInfo culture = name.Length == 1
			? CultureInfo.InvariantCulture
			: CultureInfo.GetCultureInfo(name[1] == "ar-ar" ? "ar-AE" : name[1]);
		var strings = LocalizedText.GetSection("Wpf." + section, culture);
		if (section is "addstandardpart" or "mainwindow" or "ucoptiondialog")
		{
			base.Source = new Uri(path.Substring(0, path.LastIndexOf('/') + 1) + "layout.xaml");
		}
		else if (strings.Count == 0)
		{
			base.Source = source;
		}
		if (section is "ucoptiondialog" or "ucpipesizeinputdialog")
		{
			AddLocalizedStrings(LocalizedText.GetSection("Wpf.ucpipemargininputdialog", culture));
		}
		AddLocalizedStrings(strings);
	}

	private void AddLocalizedStrings(IReadOnlyDictionary<string, string> strings)
	{
		foreach (var entry in strings)
		{
			const string uppercase = "uppercase.";
			string key = entry.Key.StartsWith(uppercase, StringComparison.Ordinal)
				? entry.Key.Substring(uppercase.Length)
				: entry.Key;
			this[key] = entry.Value.Replace("%PRODUCT%", ProductIdentity.Name);
		}
	}

	private static bool IsInDesignMode => (bool)DependencyPropertyDescriptor.FromProperty(DesignerProperties.IsInDesignModeProperty, typeof(DependencyObject)).Metadata.DefaultValue;
}
