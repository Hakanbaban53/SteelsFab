using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcTextToolsInputShapeDialog : UcPropertyGridControlBase, IComponentConnector
{
	[CompilerGenerated]
	private sealed class Class2449
	{
		public string string_0;

		public bool method_0(string string_1)
		{
			return string_1.Equals(string_0);
		}

		public bool method_1(string string_1)
		{
			return string_1.Equals(string_0);
		}
	}

	private bool bool_0;

	[CompilerGenerated]
	private TextToolInputDataParameter textToolInputDataParameter_0;

	[CompilerGenerated]
	private List<string> list_0;

	[CompilerGenerated]
	private List<string> list_1;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	[CompilerGenerated]
	private static Func<FontFamily, bool> func_0;

	[CompilerGenerated]
	private static Func<FontFamily, string> func_1;

	public TextToolInputDataParameter TextToolInputData
	{
		[CompilerGenerated]
		get
		{
			return textToolInputDataParameter_0;
		}
		[CompilerGenerated]
		set
		{
			textToolInputDataParameter_0 = value;
		}
	}

	public List<string> ListFonts
	{
		[CompilerGenerated]
		get
		{
			return list_0;
		}
		[CompilerGenerated]
		set
		{
			list_0 = value;
		}
	}

	public List<string> ListFontStyle
	{
		[CompilerGenerated]
		get
		{
			return list_1;
		}
		[CompilerGenerated]
		set
		{
			list_1 = value;
		}
	}

	public string FontStyleOldValue
	{
		[CompilerGenerated]
		get
		{
			return string_0;
		}
		[CompilerGenerated]
		set
		{
			string_0 = value;
		}
	}

	public string FontFamilyOldValue
	{
		[CompilerGenerated]
		get
		{
			return string_1;
		}
		[CompilerGenerated]
		set
		{
			string_1 = value;
		}
	}

	public UcTextToolsInputShapeDialog(BaseInputParameterV2 baseInputParameterV2_0)
	{
		InitializeComponent();
		ShapeType = CommonEnums.eShape.Text;
		ListFonts = new List<string>();
		TextToolInputData = (TextToolInputDataParameter)baseInputParameterV2_0;
		if (string.IsNullOrEmpty(TextToolInputData.Text))
		{
			TextToolInputData.Text = "*VARIES*";
		}
		if (string.IsNullOrEmpty(TextToolInputData.FontFamilyValue) || TextToolInputData.FontFamilyValue.Equals("*VARIES*"))
		{
			TextToolInputData.FontFamilyValue = string.Empty;
		}
		if (string.IsNullOrEmpty(TextToolInputData.FontStyleValue) || TextToolInputData.FontStyleValue.Equals("*VARIES*"))
		{
			TextToolInputData.FontStyleValue = string.Empty;
		}
		DataContext = this;
		ListFontStyle = Enum.GetNames(typeof(System.Drawing.FontStyle)).ToList();
		ListFonts = method_1();
		if (string.IsNullOrEmpty(TextToolInputData.FontStyleValue))
		{
			ListFontStyle.Insert(0, "*VARIES*");
			TextToolInputData.FontStyleValue = "*VARIES*";
		}
		if (string.IsNullOrEmpty(TextToolInputData.FontFamilyValue))
		{
			ListFonts.Insert(0, "*VARIES*");
			TextToolInputData.FontFamilyValue = "*VARIES*";
		}
	}

	private void UcTextToolsInputDialog_Loaded(object sender, RoutedEventArgs e)
	{
		cbVectorType.ItemsSource = method_0();
		FocusControl(txtText);
	}

	private List<string> method_0()
	{
		return Enum.GetNames(typeof(VectorTextParam.VectorType)).ToList();
	}

	private List<string> method_1()
	{
		return (from fontFamily_0 in System.Drawing.FontFamily.Families
			where !string.IsNullOrEmpty(fontFamily_0.Name)
			select fontFamily_0.Name).ToList();
	}

	private void cbTextStyle2_GotFocus(object sender, RoutedEventArgs e)
	{
		method_2(e);
	}

	private void cbTextStyle2_LostFocus(object sender, RoutedEventArgs e)
	{
		method_3(e);
	}

	private void cbFontFamily_GotFocus(object sender, RoutedEventArgs e)
	{
		method_2(e);
	}

	private void cbFontFamily_LostFocus(object sender, RoutedEventArgs e)
	{
		method_3(e);
	}

	private void method_2(RoutedEventArgs routedEventArgs_0)
	{
		if (routedEventArgs_0.Source is ComboBox comboBox)
		{
			if (comboBox.Name.Equals("cbTextStyle2"))
			{
				FontStyleOldValue = comboBox.Text;
			}
			else if (comboBox.Name.Equals("cbFontFamily"))
			{
				FontFamilyOldValue = comboBox.Text;
			}
		}
	}

	private void method_3(RoutedEventArgs routedEventArgs_0)
	{
		if (!(routedEventArgs_0.Source is ComboBox comboBox))
		{
			return;
		}
		string string_0 = comboBox.Text;
		if (comboBox.Name.Equals("cbTextStyle2"))
		{
			bool flag = ListFontStyle.Any((string text) => text.Equals(string_0));
			if (string.IsNullOrEmpty(string_0) || !flag)
			{
				comboBox.Text = FontStyleOldValue;
			}
		}
		else if (comboBox.Name.Equals("cbFontFamily"))
		{
			bool flag2 = ListFonts.Any((string text) => text.Equals(string_0));
			if (string.IsNullOrEmpty(string_0) || !flag2)
			{
				comboBox.Text = FontFamilyOldValue;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_4(Type type_0, string string_2)
	{
		return Delegate.CreateDelegate(type_0, this, string_2);
	}

	[CompilerGenerated]
	private static bool smethod_0(FontFamily fontFamily_0)
	{
		return !string.IsNullOrEmpty(fontFamily_0.Name);
	}

	[CompilerGenerated]
	private static string smethod_1(FontFamily fontFamily_0)
	{
		return fontFamily_0.Name;
	}
}
