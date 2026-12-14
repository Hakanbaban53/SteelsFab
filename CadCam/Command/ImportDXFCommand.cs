using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command;

public class ImportDXFCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class2068
	{
		public RectangleF rectangleF_0;

		public ImportDXFCommand importDXFCommand_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(new UnitPoint(0.0 - rectangleF_0.X, 0.0 - rectangleF_0.Y));
		}
	}

	[CompilerGenerated]
	private List<string> list_0;

	[CompilerGenerated]
	private RectangleF rectangleF_0;

	public List<string> ImportFiles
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

	public RectangleF BoundingRectangle
	{
		[CompilerGenerated]
		get
		{
			return rectangleF_0;
		}
		[CompilerGenerated]
		set
		{
			rectangleF_0 = value;
		}
	}

	public override void Execute()
	{
		if (!CanExecute())
		{
			return;
		}
		if (CurrentCanvas is WPFCadCanvas)
		{
			CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFStart;
			method_0();
			if (ImportFiles.Count == 0)
			{
				CurrentCanvas.SetCommand(new NoneCommand());
				return;
			}
			CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFMove;
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
		if (CurrentCanvas is WPFCamCanvas)
		{
			method_2();
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!(CurrentCanvas is WPFCamCanvas))
		{
			MousePoint = mousePoint;
			switch (commandSenderType)
			{
			case CommandEnums.CommandSenderType.MouseDown:
				method_1();
				CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFEnd;
				break;
			case CommandEnums.CommandSenderType.MouseMove:
				CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFMove;
				CurrentCanvas.SelectionRectangle = new SelectionRectangle(MousePoint);
				CurrentCanvas.SelectionRectangle.EndPoint = MousePoint + new UnitPoint(BoundingRectangle.Width, BoundingRectangle.Height);
				CurrentCanvas.DoInvalidate();
				break;
			}
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
	}

	private void method_0()
	{
		ImportFiles = new List<string>();
		string file = FileManager.SelectWindowsFile(CommonEnums.FileExtension.DXF);
		if (file == null)
		{
			return;
		}
		ImportFiles.Add(file);
		BoundingRectangle = RectangleHelper.GetBoundingRectangle(CurrentCanvas.DataModel.Open(ImportFiles.First()));
	}

	private void method_1()
	{
		if (CurrentCanvas is WPFCamCanvas)
		{
			return;
		}
		string text = ImportFiles.First();
		if (File.Exists(text))
		{
			List<IDrawObject> list = CurrentCanvas.DataModel.Open(text);
			RectangleF rectangleF_0 = RectangleHelper.GetBoundingRectangle(list);
			list.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.Move(new UnitPoint(0.0 - rectangleF_0.X, 0.0 - rectangleF_0.Y));
			});
			list.ForEach((IDrawObject idrawObject_0) =>
			{
				idrawObject_0.Move(MousePoint);
			});
			CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list);
			if (CurrentCanvas.SelectionRectangle != null)
			{
				CurrentCanvas.SelectionRectangle.Reset();
			}
			CurrentCanvas.SetCommand(new NoneCommand());
			CurrentCanvas.DoInvalidate();
		}
	}

	private void method_2()
	{
		ImportFiles = new List<string>();
		string file = FileManager.SelectWindowsFile(CommonEnums.FileExtension.DXF);
		if (file == null)
		{
			return;
		}
		ImportFiles.Add(file);
		DXFImportExportExtended dXFImportExportExtended = new DXFImportExportExtended();
		List<CAMShapeTool> list = dXFImportExportExtended.OpenCamShapes(ImportFiles.First());
		for (int i = 0; i < list.Count; i++)
		{
			CAMShapeTool cAMShapeTool = list[i];
			cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
			string fileName = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueTmpStandardPartFileName());
			new CCAImportExport().Save(new List<IDrawObject> { cAMShapeTool }, fileName);
		}
		CurrentCanvas.DataModel.DeleteAllObject();
		CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list.OfType<IDrawObject>().ToList());
		CurrentCanvas.DoInvalidate();
	}

	[CompilerGenerated]
	private void method_3(IDrawObject idrawObject_0)
	{
		idrawObject_0.Move(MousePoint);
	}
}
