using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command;

public class OpenFileCommand : BaseCommand
{
	public enum eFileType
	{
		DXF = 1,
		ESSI
	}

	public class EssiImportEventArgs : EventArgs
	{
		[CompilerGenerated]
		private string string_0;

		[CompilerGenerated]
		private bool bool_0;

		[CompilerGenerated]
		private bool bool_1;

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

		public bool IsAllowAddPartsToPanel
		{
			[CompilerGenerated]
			get
			{
				return bool_0;
			}
			[CompilerGenerated]
			set
			{
				bool_0 = value;
			}
		}

		public bool IsNewSheet
		{
			[CompilerGenerated]
			get
			{
				return bool_1;
			}
			[CompilerGenerated]
			set
			{
				bool_1 = value;
			}
		}
	}

	public class OpenNestingEventArgs : EventArgs
	{
		[CompilerGenerated]
		private List<string> list_0;

		[CompilerGenerated]
		private int int_0;

		[CompilerGenerated]
		private List<SheetStockDetails> list_1;

		public List<string> SelectedFiles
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

		public int MaterialThicknessId
		{
			[CompilerGenerated]
			get
			{
				return int_0;
			}
			[CompilerGenerated]
			set
			{
				int_0 = value;
			}
		}

		public List<SheetStockDetails> SelectedSSHFiles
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
	}

	[CompilerGenerated]
	private sealed class Class2010
	{
		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
		}

		public void method_1(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
		}
	}

	private CommonEnums.FileExtension[] fileExtension_0;

	private EventHandler<EssiImportEventArgs> eventHandler_0;

	private EventHandler<OpenNestingEventArgs> eventHandler_1;

	private List<IDrawObject> list_0;

	[CompilerGenerated]
	private List<string> list_1;

	[CompilerGenerated]
	private RectangleF rectangleF_0;

	[CompilerGenerated]
	private eFileType eFileType_0;

	[CompilerGenerated]
	private int int_0;

	[CompilerGenerated]
	private static Func<string, string, string> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	public List<string> ImportFiles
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

	public eFileType SupportedFileTypes
	{
		[CompilerGenerated]
		get
		{
			return eFileType_0;
		}
		[CompilerGenerated]
		set
		{
			eFileType_0 = value;
		}
	}

	public int MaterialThicknessId
	{
		[CompilerGenerated]
		get
		{
			return int_0;
		}
		[CompilerGenerated]
		set
		{
			int_0 = value;
		}
	}

	public event EventHandler<EssiImportEventArgs> EssiImported
	{
		add
		{
			EventHandler<EssiImportEventArgs> eventHandler = eventHandler_0;
			EventHandler<EssiImportEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<EssiImportEventArgs> value2 = (EventHandler<EssiImportEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<EssiImportEventArgs> eventHandler = eventHandler_0;
			EventHandler<EssiImportEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<EssiImportEventArgs> value2 = (EventHandler<EssiImportEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<OpenNestingEventArgs> OpenNesting
	{
		add
		{
			EventHandler<OpenNestingEventArgs> eventHandler = eventHandler_1;
			EventHandler<OpenNestingEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<OpenNestingEventArgs> value2 = (EventHandler<OpenNestingEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<OpenNestingEventArgs> eventHandler = eventHandler_1;
			EventHandler<OpenNestingEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<OpenNestingEventArgs> value2 = (EventHandler<OpenNestingEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public OpenFileCommand()
	{
		SupportedFileTypes = eFileType.DXF;
	}

	public OpenFileCommand(CommonEnums.FileExtension[] fileExtension_1)
		: this()
	{
		fileExtension_0 = fileExtension_1;
	}

	public override void Execute()
	{
		if (!CanExecute())
		{
			return;
		}
		if (CurrentCanvas is WPFCadCanvas)
		{
			SupportedFileTypes = (eFileType)3;
			CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFStart;
			method_1();
			if (ImportFiles.Count == 0)
			{
				CurrentCanvas.SetCommand(new NoneCommand());
				return;
			}
			CaptureSnapPoint = true;
			CurrentOperationStatus = CommandEnums.CommandStatus.ImportDXFMove;
			CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
		}
		if (CurrentCanvas is WPFCamCanvas)
		{
			SupportedFileTypes = eFileType.ESSI;
			method_7();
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
				method_5();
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

	private static string smethod_0(eFileType eFileType_1)
	{
		List<string> list = new List<string>();
		if ((eFileType_1 & eFileType.DXF) == eFileType.DXF)
		{
			list.Add("DXF Files .DXF|*.DXF");
		}
		if ((eFileType_1 & eFileType.ESSI) == eFileType.ESSI)
		{
			list.Add("ESSI Files .mpg|*.mpg");
		}
		return list.Aggregate((string string_0, string string_1) => string_0 + "|" + string_1);
	}

	private CommonEnums.FileExtension[] method_0()
	{
		return new CommonEnums.FileExtension[4]
		{
			CommonEnums.FileExtension.DXF,
			CommonEnums.FileExtension.ESSI,
			CommonEnums.FileExtension.IMAGE,
			CommonEnums.FileExtension.NC
		};
	}

	private void method_1()
	{
		ImportFiles = new List<string>();
		list_0 = null;
		string file = FileManager.SelectWindowsFile(fileExtension_0 ?? method_0());
		if (file == null)
		{
			return;
		}

		ImportFiles.Add(file);
		if (Class1276.smethod_1(file))
		{
			method_2();
		}
		else
		{
			using (new OverrideCursor(CurrentCanvas.GetHourGlassCursor()))
			{
				list_0 = WPFStaticCanvas.OpenFile(file);
			}
			if (list_0.IsNullOrEmpty())
			{
				ImportFiles.Clear();
				return;
			}
			BoundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
		}
		MostRecentlyUsedList.AddToRecentCategory(file);
		CurrentCanvas.FileName = file;
	}

	private void method_2()
	{
		BitmapImage bitmapImage = new BitmapImage(new Uri(ImportFiles.First()));
		BoundingRectangle = new RectangleF(0.0, 0.0, bitmapImage.Width, bitmapImage.Height);
	}

	private void method_5()
	{
		if (CurrentCanvas is WPFCamCanvas)
		{
			return;
		}
		string text = ImportFiles.FirstOrDefault();
		if (!File.Exists(text))
		{
			return;
		}
		if (Class1276.smethod_1(text))
		{
			(CurrentCanvas as WPFCadCanvas).AddCadImage(text, CurrentCanvas.SelectionRectangle.Selection(CurrentCanvas));
		}
		else
		{
			List<IDrawObject> list = list_0;
			if (!list.IsNullOrEmpty())
			{
				RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
				UnitPoint unitPoint_0 = default;
				ref UnitPoint reference = ref unitPoint_0;
				reference = new UnitPoint(MousePoint.XWhole - boundingRectangle.X, MousePoint.YWhole - boundingRectangle.Y);
				List<IDrawObject> list2 = list.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType != CommonEnums.eShape.Dimension).ToList();
				List<IDrawObject> list3 = list.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Dimension).ToList();
				list2.ForEach((IDrawObject idrawObject_0) =>
				{
					idrawObject_0.Move(unitPoint_0);
				});
				list3.ForEach((IDrawObject idrawObject_0) =>
				{
					idrawObject_0.Move(unitPoint_0);
				});
				if (!list2.IsNullOrEmpty())
				{
					CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list2);
				}
				if (!list3.IsNullOrEmpty())
				{
					CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.DimensionLayer, list3);
				}
				foreach (DimensionToolV7 item in list3)
				{
					item.UpdateDimensionPropertiesForOpenedDXF(list2);
				}
			}
		}
		if (CurrentCanvas.SelectionRectangle != null)
		{
			CurrentCanvas.SelectionRectangle.Reset();
		}
		CurrentCanvas.SetCommand(new NoneCommand());
		CurrentCanvas.DoInvalidate();
		list_0 = null;
	}

	private void method_7()
	{
		ImportFiles = new List<string>();
		var types = fileExtension_0 ?? new[] { CommonEnums.FileExtension.ESSI };
		if (!types.Contains(CommonEnums.FileExtension.CCA))
		{
			string file = FileManager.SelectWindowsFile(types);
			if (file == null)
			{
				return;
			}
			ImportFiles.Add(file);
			MostRecentlyUsedList.AddToRecentCategory(file);
			using (new OverrideCursor(CurrentCanvas.GetHourGlassCursor()))
			{
				if (Path.GetExtension(file).Equals(".DXF", StringComparison.OrdinalIgnoreCase))
				{
					method_8();
				}
				else
				{
					method_9();
				}
			}
			return;
		}

		using OpenFileDialogWithPreview openFileDialogWithPreview = new OpenFileDialogWithPreview(CurrentCanvas as WPFCamCanvas, types);
		openFileDialogWithPreview.OpenForSelection();
		if (openFileDialogWithPreview.SelectedFiles.Count == 0)
		{
			return;
		}
		using (new OverrideCursor(CurrentCanvas.GetHourGlassCursor()))
		{
			MaterialThicknessId = openFileDialogWithPreview.MaterialThicknessId;
			ImportFiles.AddRange(openFileDialogWithPreview.SelectedFiles);
			if (openFileDialogWithPreview.SelectedFiles.Count == 1)
			{
				MostRecentlyUsedList.AddToRecentCategory(openFileDialogWithPreview.SelectedFiles[0]);
			}
			switch (Path.GetExtension(openFileDialogWithPreview.SelectedFiles[0]).ToUpperInvariant())
			{
			case ".DXF":
				method_8();
				break;
			case ".MPG":
				method_9();
				break;
			case ".CCA":
			case ".NEST":
				method_10(openFileDialogWithPreview.SelectedSSHFilesStockInfo);
				break;
			}
		}
	}

	private void method_8()
	{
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

	private void method_9()
	{
		string text = ImportFiles.First();
		WPFCamCanvas wpfcamCanvas_ = CurrentCanvas as WPFCamCanvas;
		bool isNewSheet = false;
		if (CurrentCanvas.DataModel.DrawingObjects.Count > 0)
		{
			SheetHelper.SaveSheet(wpfcamCanvas_);
			isNewSheet = true;
		}
		bool isAllowAddPartsToPanel = false;
		if (!new ESSIImportExport().Open(text, ref wpfcamCanvas_, ref isAllowAddPartsToPanel))
		{
			wpfcamCanvas_.DoInvalidate();
		}
		else if (eventHandler_0 != null)
		{
			eventHandler_0(this, new EssiImportEventArgs
			{
				FileName = text,
				IsAllowAddPartsToPanel = isAllowAddPartsToPanel,
				IsNewSheet = isNewSheet
			});
		}
	}

	private void method_10(List<SheetStockDetails> list_2)
	{
		if (eventHandler_1 != null)
		{
			eventHandler_1(this, new OpenNestingEventArgs
			{
				SelectedFiles = ImportFiles,
				MaterialThicknessId = MaterialThicknessId,
				SelectedSSHFiles = list_2
			});
		}
	}

	[CompilerGenerated]
	private static string smethod_1(string string_0, string string_1)
	{
		return string_0 + "|" + string_1;
	}

	[CompilerGenerated]
	private static bool smethod_2(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Dimension;
	}

	[CompilerGenerated]
	private static bool smethod_3(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType != CommonEnums.eShape.Dimension;
	}

	[CompilerGenerated]
	private static bool smethod_4(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.Dimension;
	}
}
