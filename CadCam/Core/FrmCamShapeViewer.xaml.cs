using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Markup;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam;

public partial class FrmCamShapeViewer : Window, IComponentConnector
{
	private bool bool_0;

	[CompilerGenerated]
	private CAMShapeTool camshapeTool_0;

	private CAMShapeTool _CamShape
	{
		[CompilerGenerated]
		get
		{
			return camshapeTool_0;
		}
		[CompilerGenerated]
		set
		{
			camshapeTool_0 = value;
		}
	}

	private FrmCamShapeViewer()
	{
		InitializeComponent();
	}

	public FrmCamShapeViewer(CAMShapeTool camshapeTool_1)
	{
		InitializeComponent();
		_CamShape = camshapeTool_1;
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		method_0(_CamShape);
	}

	private void method_0(CAMShapeTool camshapeTool_1)
	{
		if (camshapeTool_1 != null)
		{
			previewCanvas.DataModel.AddObject(camshapeTool_1);
			RectangleF rectangleF_ = camshapeTool_1.BoundingBox;
			if (camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
			{
				rectangleF_ = RectangleF.Union(rectangleF_, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.BoundingBox);
			}
			previewCanvas.SetUpCanvas(new RectangleF(rectangleF_.Left, rectangleF_.Top, rectangleF_.Width, rectangleF_.Height), bool_8: false, bool_9: true, CommonEnums.SheetPosition.Type1);
			previewCanvas.DoInvalidate();
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_1(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}
}
