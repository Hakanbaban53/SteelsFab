using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcGalleryPart : UserControl, IComponentConnector
{
	private bool bool_0;

	[CompilerGenerated]
	private string string_0;

	[CompilerGenerated]
	private string string_1;

	public string FileName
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

	public string FilePath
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

	public UcGalleryPart()
	{
		InitializeComponent();
	}

	public UcGalleryPart(string string_2)
	{
		InitializeComponent();
		imgPart.SetPreview(string_2);
		txtPartName.Text = Path.GetFileNameWithoutExtension(string_2);
		FilePath = string_2;
		FileName = Path.GetFileName(string_2);
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_0(Type type_0, string string_2)
	{
		return Delegate.CreateDelegate(type_0, this, string_2);
	}
}
