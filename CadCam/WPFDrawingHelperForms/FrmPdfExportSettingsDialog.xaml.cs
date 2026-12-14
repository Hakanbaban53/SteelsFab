using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmPdfExportSettingsDialog : WindowBase, IComponentConnector
{
	private bool bool_0;

	[CompilerGenerated]
	private static Func<IPartInfo, PdfExportPartInfos> func_0;

	public FrmPdfExportSettingsDialog()
	{
	}

	public FrmPdfExportSettingsDialog(List<CAMShapeTool> list_0, List<IDrawObject> list_1, ToolPath toolPath_0, RemnantTool remnantTool_0, SizeF sizeF_0, List<IPartInfo> list_2, PdfExportSettings pdfExportSettings_0)
	{
		InitializeComponent();
		viewModel.PdfExportSettings = pdfExportSettings_0;
		viewModel.InformerObjs = list_1;
		viewModel.LeadObject = toolPath_0;
		viewModel.RemnantShape = remnantTool_0;
		viewModel.SheetSize = sizeF_0;
		viewModel.CamShapes = list_0;
		imgLogoPreview.Source = pdfExportSettings_0.LoadLogoPreview();
		list_2.Select((IPartInfo ipartInfo_0) => new PdfExportPartInfos(ipartInfo_0)).ToList().ForEach((PdfExportPartInfos pdfExportPartInfos_0) =>
		{
			viewModel.PdfExportPartInfos.Add(pdfExportPartInfos_0);
		});
		viewModel.ClosedDialog += (bool? nullable_0) =>
		{
			DialogResult = nullable_0;
			Close();
		};
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate method_1(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private void method_2(PdfExportPartInfos pdfExportPartInfos_0)
	{
		viewModel.PdfExportPartInfos.Add(pdfExportPartInfos_0);
	}

	[CompilerGenerated]
	private static PdfExportPartInfos smethod_2(IPartInfo ipartInfo_0)
	{
		return new PdfExportPartInfos(ipartInfo_0);
	}

	[CompilerGenerated]
	private void method_3(bool? nullable_0)
	{
		DialogResult = nullable_0;
		Close();
	}
}
