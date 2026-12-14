using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Command.CommandParameter;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmVectorTextDialog : WindowBase, IComponentConnector
{
	private bool bool_0;

	[CompilerGenerated]
	private VectorTextParam vectorTextParam_0;

	[CompilerGenerated]
	private static Func<char, bool> func_0;

	public VectorTextParam VectorTextParam
	{
		[CompilerGenerated]
		get
		{
			return vectorTextParam_0;
		}
		[CompilerGenerated]
		set
		{
			vectorTextParam_0 = value;
		}
	}

	public FrmVectorTextDialog()
	{
		InitializeComponent();
		cmbFontType.SelectedIndex = 0;
		VectorTextParam = null;
	}

	private void btnOK_Click(object sender, RoutedEventArgs e)
	{
		if (method_2())
		{
			VectorTextParam = new VectorTextParam();
			VectorTextParam.Text = txtText.Text;
			VectorTextParam.FontHeight = double.Parse(txtHeight.Text);
			VectorTextParam.FontAngle = double.Parse(txtAngle.Text);
			Close();
		}
	}

	private void btnCancel_Click(object sender, RoutedEventArgs e)
	{
		VectorTextParam = null;
		Close();
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		txtText.Focus();
	}

	private void txtText_TextChanged(object sender, TextChangedEventArgs e)
	{
		method_1();
	}

	private void cmbFontType_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		method_1();
	}

	private void txtAngle_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !smethod_2(e.Text);
		base.OnPreviewTextInput(e);
	}

	private void method_1()
	{
		if (txtText != null && !string.IsNullOrEmpty(txtText.Text))
		{
			VectorTextParam vectorTextParam = new VectorTextParam();
			vectorTextParam.Text = txtText.Text;
			VectorTextParam vectorTextParam2 = vectorTextParam;
			vectorTextParam2.FontHeight = 0.0;
			vectorTextParam2.FontAngle = 0.0;
			if (double.TryParse(txtHeight.Text, out var result))
			{
				vectorTextParam2.FontHeight = result;
			}
			if (double.TryParse(txtAngle.Text, out var result2))
			{
				vectorTextParam2.FontAngle = result2;
			}
			imgTextPreview.SetPreview(VectorTextCommand.GetVectorTextDrawObjs(new UnitPoint(0.0, 0.0), vectorTextParam2));
		}
	}

	private static bool smethod_2(IEnumerable<char> ienumerable_0)
	{
		return ienumerable_0.All((char char_0) => char_0 == '.' || char.IsNumber(char_0));
	}

	private bool method_2()
	{
		if (!double.TryParse(txtAngle.Text, out var result))
		{
			txtAngle.Focus();
			return false;
		}
		if (!double.TryParse(txtHeight.Text, out result))
		{
			txtHeight.Focus();
			return false;
		}
		if (string.IsNullOrEmpty(txtText.Text))
		{
			txtText.Focus();
			return false;
		}
		return true;
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_3(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private static bool smethod_3(char char_0)
	{
		if (char_0 != '.')
		{
			return char.IsNumber(char_0);
		}
		return true;
	}
}
