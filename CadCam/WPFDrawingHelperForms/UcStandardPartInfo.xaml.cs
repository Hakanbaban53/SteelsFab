using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Controls;
using System.Windows.Markup;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class UcStandardPartInfo : UserControl, IComponentConnector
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

	public UcStandardPartInfo()
	{
		InitializeComponent();
	}

	public UcStandardPartInfo(string string_2)
	{
		InitializeComponent();
		List<IDrawObject> list = StandardPartLibHelper.ReadStandradPart(string_2);
		CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(list);
		if (cAMShapeTool == null)
		{
			imgPart.SetPreview(list);
		}
		else
		{
			cAMShapeTool.DrawingFillColor = ShapeHelper.ConvertColotToHexString(Color.FromArgb(208, 0, 0));
			bool isFillCamShapes = Display.IsFillCamShapes;
			Display.IsFillCamShapes = true;
			imgPart.SetPreview(new List<IDrawObject> { cAMShapeTool });
			Display.IsFillCamShapes = isFillCamShapes;
		}
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(string_2);
		txtPartName.Text = new CultureInfo("en-US", useUserOverride: false).TextInfo.ToTitleCase(fileNameWithoutExtension);
		FilePath = string_2;
		FileName = Path.GetFileName(string_2);
	}

	public void DisposeResources()
	{
		if (imgPart != null)
		{
			imgPart.SetNULLImageSource();
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_0(Type type_0, string string_2)
	{
		return Delegate.CreateDelegate(type_0, this, string_2);
	}
}
