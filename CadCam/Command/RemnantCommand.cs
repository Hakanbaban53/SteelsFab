using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.DrawingGeometry;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command;

public class RemnantCommand : BaseCommand
{
	public delegate bool SaveSheetStockDelegate(StockUsedSheetInfo stockUsedSheetInfo_0, bool bool_0);

	[CompilerGenerated]
	private sealed class Class1022
	{
		private sealed class Class1023
		{
			public Class1022 class1022_0;

			public WPFCamCanvas camCanvas;

			public SheetInfo sheetInfo_0;

			public void method_0()
			{
				camCanvas.DataModel.DeleteAllObject();
				camCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
				camCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
				camCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
				camCanvas.RebuildCanvasGeometry();
			}
		}

		private sealed class Class1024
		{
			public Class1022 class1022_0;

			public WPFCamCanvas camCanvas;

			public SheetInfo sheetInfo_0;

			public void method_0()
			{
				camCanvas.DataModel.DeleteAllObject();
				camCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
				camCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
				camCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
				camCanvas.RebuildCanvasGeometry();
			}
		}

		public WPFCamCanvas wpfcamCanvas_0;

		public RemnantCommand remnantCommand_0;

		public void method_0(WPFCamCanvas wpfcamCanvas_1, SheetInfo sheetInfo_0, int int_0, bool bool_0)
		{
			if (bool_0)
			{
				wpfcamCanvas_1.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_1.DataModel.DeleteAllObject();
					wpfcamCanvas_1.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
					wpfcamCanvas_1.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
					wpfcamCanvas_1.LoadRemnantFromSheetInfo(sheetInfo_0);
					wpfcamCanvas_1.RebuildCanvasGeometry();
				});
			}
			wpfcamCanvas_1.ToolPath = sheetInfo_0.ToolPath;
			wpfcamCanvas_1.DoInvalidate();
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			remnantCommand_0.method_4();
			sheetInfo_0.DeleteAllRemnant();
			List<CAMShapeTool> list_ = sheetInfo_0.ActiveLayer.Objects.OfType<CAMShapeTool>().ToList();
			List<RemnantTool> list = remnantCommand_0.method_1(list_, new RectangleF(0.0, 0.0, sheetInfo_0.SheetSize.Width, sheetInfo_0.SheetSize.Height));
			wpfcamCanvas_1.AddRemnants(list, bool_12: true);
			sheetInfo_0.AddRemnants(list);
			if (wpfcamCanvas_1.RemnantShapes != null && wpfcamCanvas_1.RemnantShapes.Count > 0)
			{
				LeadHelper.InitializeLeadValidationParameters(wpfcamCanvas_1);
				LeadHelper.SetLeadValidationParameters();
				wpfcamCanvas_1.ToolPath.GenerateToolPathAsPerSequence();
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}

		public void method_1(WPFCamCanvas wpfcamCanvas_1, SheetInfo sheetInfo_0, int int_0)
		{
			wpfcamCanvas_1.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_1.DataModel.DeleteAllObject();
				wpfcamCanvas_1.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
				wpfcamCanvas_1.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
				wpfcamCanvas_1.LoadRemnantFromSheetInfo(sheetInfo_0);
				wpfcamCanvas_1.RebuildCanvasGeometry();
			});
			wpfcamCanvas_1.ToolPath = sheetInfo_0.ToolPath;
			wpfcamCanvas_1.DoInvalidate();
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			remnantCommand_0.method_4();
			sheetInfo_0.DeleteAllRemnant();
			List<CAMShapeTool> list_ = sheetInfo_0.ActiveLayer.Objects.OfType<CAMShapeTool>().ToList();
			List<RemnantTool> list = remnantCommand_0.method_1(list_, new RectangleF(0.0, 0.0, sheetInfo_0.SheetSize.Width, sheetInfo_0.SheetSize.Height));
			wpfcamCanvas_1.AddRemnants(list, bool_12: true);
			sheetInfo_0.AddRemnants(list);
			if (wpfcamCanvas_1.RemnantShapes != null && wpfcamCanvas_1.RemnantShapes.Count > 0)
			{
				LeadHelper.InitializeLeadValidationParameters(wpfcamCanvas_1);
				LeadHelper.SetLeadValidationParameters();
				wpfcamCanvas_1.ToolPath.GenerateToolPathAsPerSequence();
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}
	}

	[CompilerGenerated]
	private sealed class Class1025
	{
		private sealed class Class1026
		{
			public Class1025 class1025_0;

			public WPFCamCanvas camCanvas;

			public SheetInfo sheetInfo_0;

			public void method_0()
			{
				camCanvas.DataModel.DeleteAllObject();
				camCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
				camCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
				camCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
			}
		}

		private sealed class Class1027
		{
			public Class1025 class1025_0;

			public WPFCamCanvas camCanvas;

			public SheetInfo sheetInfo_0;

			public void method_0()
			{
				camCanvas.DataModel.DeleteAllObject();
				camCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
				camCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
				camCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
			}
		}

		public WPFCamCanvas wpfcamCanvas_0;

		public RemnantCommand remnantCommand_0;

		public void method_0(WPFCamCanvas wpfcamCanvas_1, SheetInfo sheetInfo_0, int int_0, bool bool_0)
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			if (bool_0)
			{
				wpfcamCanvas_1.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wpfcamCanvas_1.DataModel.DeleteAllObject();
					wpfcamCanvas_1.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
					wpfcamCanvas_1.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
					wpfcamCanvas_1.LoadRemnantFromSheetInfo(sheetInfo_0);
				});
			}
			wpfcamCanvas_1.ToolPath = sheetInfo_0.ToolPath;
			remnantCommand_0.method_4();
			sheetInfo_0.DeleteAllRemnant();
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool_0: true);
		}

		public void method_1(WPFCamCanvas wpfcamCanvas_1, SheetInfo sheetInfo_0, int int_0)
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			wpfcamCanvas_1.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wpfcamCanvas_1.DataModel.DeleteAllObject();
				wpfcamCanvas_1.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
				wpfcamCanvas_1.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
				wpfcamCanvas_1.LoadRemnantFromSheetInfo(sheetInfo_0);
			});
			wpfcamCanvas_1.ToolPath = sheetInfo_0.ToolPath;
			remnantCommand_0.method_4();
			sheetInfo_0.DeleteAllRemnant();
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool_0: true);
		}
	}

	[CompilerGenerated]
	private sealed class Class1028
	{
		public ToolPath toolPath_0;

		public void method_0(LeadPoint leadPoint_0)
		{
			toolPath_0.Remove(leadPoint_0);
		}
	}

	private WPFCamCanvas camCanvas;

	private Configuration configuration_0;

	private bool bool_3 = true;

	private SaveSheetStockDelegate saveSheetStockDelegate_0;

	[CompilerGenerated]
	private CommandEnums.CommandType commandType_0;

	[CompilerGenerated]
	private RectangleF rectangleF_0;

	[CompilerGenerated]
	private bool bool_4;

	[CompilerGenerated]
	private List<UsedPortionTool> list_0;

	[CompilerGenerated]
	private static Func<LeadPoint, bool> func_0;

	[CompilerGenerated]
	private static Func<RemnantTool, bool> func_1;

	private CommandEnums.CommandType RemnantType
	{
		[CompilerGenerated]
		get
		{
			return commandType_0;
		}
		[CompilerGenerated]
		set
		{
			commandType_0 = value;
		}
	}

	private RectangleF sheetBoundRect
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

	private bool updateSheetStock
	{
		[CompilerGenerated]
		get
		{
			return bool_4;
		}
		[CompilerGenerated]
		set
		{
			bool_4 = value;
		}
	}

	private List<UsedPortionTool> UsedPortions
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

	public event SaveSheetStockDelegate SaveSheetStockEvent
	{
		add
		{
			SaveSheetStockDelegate saveSheetStockDelegate = saveSheetStockDelegate_0;
			SaveSheetStockDelegate saveSheetStockDelegate2;
			do
			{
				saveSheetStockDelegate2 = saveSheetStockDelegate;
				SaveSheetStockDelegate value2 = (SaveSheetStockDelegate)Delegate.Combine(saveSheetStockDelegate2, value);
				saveSheetStockDelegate = Interlocked.CompareExchange(ref saveSheetStockDelegate_0, value2, saveSheetStockDelegate2);
			}
			while ((object)saveSheetStockDelegate != saveSheetStockDelegate2);
		}
		remove
		{
			SaveSheetStockDelegate saveSheetStockDelegate = saveSheetStockDelegate_0;
			SaveSheetStockDelegate saveSheetStockDelegate2;
			do
			{
				saveSheetStockDelegate2 = saveSheetStockDelegate;
				SaveSheetStockDelegate value2 = (SaveSheetStockDelegate)Delegate.Remove(saveSheetStockDelegate2, value);
				saveSheetStockDelegate = Interlocked.CompareExchange(ref saveSheetStockDelegate_0, value2, saveSheetStockDelegate2);
			}
			while ((object)saveSheetStockDelegate != saveSheetStockDelegate2);
		}
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			camCanvas = (WPFCamCanvas)CurrentCanvas;
			if (camCanvas.DataModel.SelectedCount > 0)
			{
				camCanvas.DataModel.DeselectedAllShapes();
				camCanvas.DoInvalidate();
			}
			switch (RemnantType)
			{
			case CommandEnums.CommandType.RemnantAuto:
				method_0();
				CurrentOperationStatus = CommandEnums.CommandStatus.None;
				break;
			case CommandEnums.CommandType.RemnantManual:
				ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
				method_9();
				break;
			case CommandEnums.CommandType.RemnantDeleteAll:
				method_3();
				CurrentOperationStatus = CommandEnums.CommandStatus.None;
				break;
			case CommandEnums.CommandType.RemnantSave:
				method_6();
				CurrentOperationStatus = CommandEnums.CommandStatus.None;
				break;
			case CommandEnums.CommandType.RemnantDelete:
				break;
			}
		}
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		if (!CanExecute())
		{
			return;
		}
		ShowCommandStatus();
		camCanvas = (WPFCamCanvas)CurrentCanvas;
		switch (commandSenderType)
		{
		case CommandEnums.CommandSenderType.MouseDown:
			if (RemnantType == CommandEnums.CommandType.RemnantDelete)
			{
				method_2(mousePoint);
			}
			else
			{
				method_10(mousePoint);
			}
			break;
		case CommandEnums.CommandSenderType.MouseMove:
			method_11(mousePoint);
			break;
		}
	}

	public CommandEnums.CommandType GetRemnantType()
	{
		return RemnantType;
	}

	public RemnantCommand(CommandEnums.CommandType commandType_1)
	{
		camCanvas = (WPFCamCanvas)CurrentCanvas;
		configuration_0 = Configuration.GetConfiguration();
		RemnantType = commandType_1;
		double sheetWidth = configuration_0.SheetWidth;
		double sheetHeight = configuration_0.SheetHeight;
		sheetBoundRect = new RectangleF(0.0, 0.0, sheetWidth, sheetHeight);
		CurrentOperationStatus = CommandEnums.CommandStatus.DrawRemnant;
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
		CaptureSnapPoint = true;
	}

	private void method_0()
	{
		WPFCamCanvas wpfcamCanvas_0 = CurrentCanvas as WPFCamCanvas;
		SheetHelper.ExecuteOnSheets(wpfcamCanvas_0, (WPFCamCanvas wPFCamCanvas, SheetInfo sheetInfo_0, int int_0, bool bool_0) =>
		{
			if (bool_0)
			{
				wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wPFCamCanvas.DataModel.DeleteAllObject();
					wPFCamCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
					wPFCamCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
					wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
					wPFCamCanvas.RebuildCanvasGeometry();
				});
			}
			wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
			wPFCamCanvas.DoInvalidate();
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			method_4();
			sheetInfo_0.DeleteAllRemnant();
			List<CAMShapeTool> list_ = sheetInfo_0.ActiveLayer.Objects.OfType<CAMShapeTool>().ToList();
			List<RemnantTool> list_2 = method_1(list_, new RectangleF(0.0, 0.0, sheetInfo_0.SheetSize.Width, sheetInfo_0.SheetSize.Height));
			wPFCamCanvas.AddRemnants(list_2, bool_12: true);
			sheetInfo_0.AddRemnants(list_2);
			if (wPFCamCanvas.RemnantShapes != null && wPFCamCanvas.RemnantShapes.Count > 0)
			{
				LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
				LeadHelper.SetLeadValidationParameters();
				wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}, (WPFCamCanvas wPFCamCanvas, SheetInfo sheetInfo_0, int int_0) =>
		{
			wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wPFCamCanvas.DataModel.DeleteAllObject();
				wPFCamCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
				wPFCamCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
				wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
				wPFCamCanvas.RebuildCanvasGeometry();
			});
			wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
			wPFCamCanvas.DoInvalidate();
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			method_4();
			sheetInfo_0.DeleteAllRemnant();
			List<CAMShapeTool> list_ = sheetInfo_0.ActiveLayer.Objects.OfType<CAMShapeTool>().ToList();
			List<RemnantTool> list_2 = method_1(list_, new RectangleF(0.0, 0.0, sheetInfo_0.SheetSize.Width, sheetInfo_0.SheetSize.Height));
			wPFCamCanvas.AddRemnants(list_2, bool_12: true);
			sheetInfo_0.AddRemnants(list_2);
			if (wPFCamCanvas.RemnantShapes != null && wPFCamCanvas.RemnantShapes.Count > 0)
			{
				LeadHelper.InitializeLeadValidationParameters(wPFCamCanvas);
				LeadHelper.SetLeadValidationParameters();
				wPFCamCanvas.ToolPath.GenerateToolPathAsPerSequence();
			}
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		});
		wpfcamCanvas_0.CalculateRemnantSheetArea();
		wpfcamCanvas_0.DoInvalidate();
	}

	public List<RemnantTool> CreateAutoRemnantForPdfExport(List<CAMShapeTool> list_1, RectangleF rectangleF_1)
	{
		return method_1(list_1, rectangleF_1);
	}

	private List<RemnantTool> method_1(List<CAMShapeTool> list_1, RectangleF rectangleF_1)
	{
		List<IDrawObject> list_2 = ((IEnumerable<IDrawObject>)camCanvas.DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()).ToList();
		return RemnantHelper.CreateAutoRemnantOptimized(list_1, list_2, rectangleF_1);
	}

	private void method_2(UnitPoint unitPoint_1)
	{
		WPFCamCanvas wPFCamCanvas = CurrentCanvas as WPFCamCanvas;
		RemnantTool remnantTool = RemnantHelper.smethod_34(wPFCamCanvas, unitPoint_1);
		if (remnantTool != null)
		{
			wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			wPFCamCanvas.DeleteRemnant(remnantTool, bool_12: true);
			LeadPoint leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(remnantTool);
			if (leadPoint != null)
			{
				wPFCamCanvas.ToolPath.Remove(leadPoint);
			}
			wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			wPFCamCanvas.CalculateRemnantSheetArea();
			ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
			wPFCamCanvas.DoInvalidate();
		}
	}

	private void method_3()
	{
		WPFCamCanvas wpfcamCanvas_0 = CurrentCanvas as WPFCamCanvas;
		SheetHelper.ExecuteOnSheets(wpfcamCanvas_0, (WPFCamCanvas wPFCamCanvas, SheetInfo sheetInfo_0, int int_0, bool bool_0) =>
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			if (bool_0)
			{
				wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
				{
					wPFCamCanvas.DataModel.DeleteAllObject();
					wPFCamCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
					wPFCamCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
					wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
				});
			}
			wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
			method_4();
			sheetInfo_0.DeleteAllRemnant();
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool_0: true);
		}, (WPFCamCanvas wPFCamCanvas, SheetInfo sheetInfo_0, int int_0) =>
		{
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			wPFCamCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
			{
				wPFCamCanvas.DataModel.DeleteAllObject();
				wPFCamCanvas.DataModel.ActiveLayer.AddObject(sheetInfo_0.ActiveLayer.Objects.ToList());
				wPFCamCanvas.DataModel.InformerLayer.AddObject(sheetInfo_0.InformerLayer.Objects.ToList());
				wPFCamCanvas.LoadRemnantFromSheetInfo(sheetInfo_0);
			});
			wPFCamCanvas.ToolPath = sheetInfo_0.ToolPath;
			method_4();
			sheetInfo_0.DeleteAllRemnant();
			wpfcamCanvas_0.DataModel.UndoRedoBuffer.CompleteCommandBunch(bool_0: true);
		});
		wpfcamCanvas_0.CalculateRemnantSheetArea();
		wpfcamCanvas_0.DoInvalidate();
	}

	private void method_4()
	{
		if (camCanvas.RemnantShapes == null || camCanvas.RemnantShapes.Count == 0)
		{
			return;
		}
		ToolPath toolPath = camCanvas.ToolPath;
		foreach (RemnantTool item in camCanvas.RemnantShapes.ToList())
		{
			LeadPoint leadPoint = toolPath.FindLeadPoint(item);
			camCanvas.DeleteRemnant(item, bool_12: true);
			if (leadPoint != null)
			{
				toolPath.Remove(leadPoint);
			}
		}
	}

	private void method_5(ToolPath toolPath_0)
	{
		if (toolPath_0 == null || toolPath_0.Count == 0)
		{
			return;
		}
		List<LeadPoint> list = toolPath_0.Where((LeadPoint leadPoint_0) => leadPoint_0 is RemnantLeadPoint).ToList();
		if (list != null && list.Count != 0)
		{
			list.ForEach((LeadPoint leadPoint_0) =>
			{
				toolPath_0.Remove(leadPoint_0);
			});
		}
	}

	private void method_6()
	{
		if (camCanvas.RemnantShapes != null && camCanvas.RemnantShapes.Count != 0)
		{
			if (camCanvas.RemnantShapes.Any((RemnantTool remnantTool_0) => !remnantTool_0.IsValidRemnant))
			{
				MessageBoxResult dialogResult = Common.ShowMessage(string.Format("{0} {1}", CommonFunction.GetUIMessage("INVALID_REMNANT_EXIST_ON_SHEET"), CommonFunction.GetUIMessage("DO_YOU_WANT_TO_CONTINUE")), CommonFunction.GetUIMessage("REMNANT"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
				if (dialogResult != MessageBoxResult.Yes)
				{
					return;
				}
			}
			SheetHelper.SaveSheet(camCanvas);
			StockHelper.DummyUsedSheetInfo dummyUsedSheetInfo = StockHelper.smethod_7(camCanvas);
			if (dummyUsedSheetInfo == null)
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				return;
			}
			updateSheetStock = false;
			FrmStockSheetSaveDialogNew frmStockSheetSaveDialogNew = new FrmStockSheetSaveDialogNew(dummyUsedSheetInfo);
			SaveSheetStockEvent += method_7;
			frmStockSheetSaveDialogNew.SaveSheetStockDelegate = saveSheetStockDelegate_0;
			try
			{
				DialogHelper.ShowAvaloniaDialog(null, frmStockSheetSaveDialogNew);
			}
			finally
			{
				SaveSheetStockEvent -= method_7;
				Display.IsFillCamShapes = configuration_0.IsFillPartsWithColor;
			}
		}
		else
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("REMNANT_IS_REQUIRED"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
		}
	}

	private bool method_7(StockUsedSheetInfo stockUsedSheetInfo_0, bool bool_5)
	{
		if (!updateSheetStock)
		{
			StockHelper.UpdateSheetStock(camCanvas, bool_5);
			updateSheetStock = true;
		}
		if (method_8(camCanvas, stockUsedSheetInfo_0))
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("REMAINING_SHEET_SAVED_TO_STOCK"));
			return true;
		}
		Common.ShowMessage(CommonFunction.GetUIMessage("FAILED_TO_SAVE_SHEET"), CommonFunction.GetUIMessage("ERROR"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
		return false;
	}

	private bool method_8(WPFCamCanvas wpfcamCanvas_0, StockUsedSheetInfo stockUsedSheetInfo_0)
	{
		SheetHelper.LoadSheet(wpfcamCanvas_0.CurrentSheetName, out var sheetInfo_);
		if (sheetInfo_ == null)
		{
			return false;
		}
		SheetHelper.LoadSheetToCanvas(wpfcamCanvas_0.CurrentSheetName, wpfcamCanvas_0);
		if (wpfcamCanvas_0.RemnantShapes == null)
		{
			return false;
		}
		bool flag = true;
		SaveRemnantInput saveRemnantInput = new SaveRemnantInput();
		saveRemnantInput.Code = stockUsedSheetInfo_0.Code;
		saveRemnantInput.UserData = stockUsedSheetInfo_0.UserData;
		saveRemnantInput.Width = stockUsedSheetInfo_0.Width;
		saveRemnantInput.Height = stockUsedSheetInfo_0.Height;
		saveRemnantInput.UsedPortionInfo = stockUsedSheetInfo_0.UsedPortionInfo;
		saveRemnantInput.RemnantMarkTextInfos = stockUsedSheetInfo_0.RemnantMarkingTexts;
		SaveRemnantInput saveRemnantInput_ = saveRemnantInput;
		StockSheetInfo stockSheetInfo = StockHelper.FindStockSheetInfo(sheetInfo_.StockSheetId);
		if (stockSheetInfo == null)
		{
			return StockHelper.SaveStockUsedSheet(camCanvas, saveRemnantInput_);
		}
		return StockHelper.SaveStockUsedSheet(camCanvas, saveRemnantInput_, stockSheetInfo);
	}

	private void method_9()
	{
		method_5(camCanvas.ToolPath);
		UsedPortions = RemnantHelper.GetExistingUsedPortionTools(camCanvas);
		camCanvas.RemnantShape = null;
		camCanvas.CurrentShape = CommonEnums.eShape.Remnant;
	}

	private void method_10(UnitPoint unitPoint_1)
	{
		if (camCanvas.CurrentShape != CommonEnums.eShape.Remnant)
		{
			return;
		}
		unitPoint_1 = RemnantHelper.StickPointInsideRectBorder(sheetBoundRect, unitPoint_1);
		if (camCanvas.RemnantShape == null)
		{
			if (camCanvas.RemnantShapes == null)
			{
				camCanvas.RemnantShapes = new List<RemnantTool>();
			}
			camCanvas.RemnantShape = ShapeFactory.smethod_0(CommonEnums.eShape.Remnant, unitPoint_1) as RemnantTool;
			camCanvas.RemnantShape.OnMouseDown(camCanvas, unitPoint_1);
		}
		else
		{
			CommonEnums.eDrawObjectMouseDown eDrawObjectMouseDown = camCanvas.RemnantShape.OnMouseDown(camCanvas, unitPoint_1);
			if (eDrawObjectMouseDown == CommonEnums.eDrawObjectMouseDown.Continue)
			{
				camCanvas.DoInvalidate();
			}
		}
	}

	private void method_11(UnitPoint unitPoint_1)
	{
		if (camCanvas.RemnantShape != null)
		{
			unitPoint_1 = method_12(unitPoint_1);
			unitPoint_1 = RemnantHelper.StickPointInsideRectBorder(sheetBoundRect, unitPoint_1);
			camCanvas.RemnantShape.OnMouseMove(camCanvas, unitPoint_1);
			camCanvas.DoInvalidate();
		}
	}

	private UnitPoint method_12(UnitPoint unitPoint_1)
	{
		RemnantTool remnantShape = camCanvas.RemnantShape;
		UnitPoint unitPoint = ((remnantShape.PointToDraw < remnantShape.RemnantParam.Points.Count()) ? remnantShape.RemnantParam.Points[remnantShape.RemnantParam.Points.Length - 2] : remnantShape.RemnantParam.Points[remnantShape.RemnantParam.Points.Length - 1]);
		double num = LineHelper.LineAngle(unitPoint, unitPoint_1);
		double double_ = PointHelper.Distance(unitPoint, unitPoint_1);
		double double_2 = num;
		if ((num > 0.0 && num <= 10.0) || (num >= 350.0 && num <= 360.0))
		{
			double_2 = 0.0;
		}
		else if (num >= 80.0 && num <= 100.0)
		{
			double_2 = 90.0;
		}
		else if (num >= 170.0 && num <= 190.0)
		{
			double_2 = 180.0;
		}
		else if (num >= 260.0 && num <= 280.0)
		{
			double_2 = 270.0;
		}
		return HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(double_2), double_);
	}

	public void CompleteCurrentRemnant()
	{
		if (camCanvas.RemnantShape == null)
		{
			return;
		}
		camCanvas.RemnantShape.OnKeyDown(camCanvas, Avalonia.Input.Key.Enter);
		if (!RemnantHelper.smethod_38(camCanvas.RemnantShape))
		{
			camCanvas.RemnantShape = null;
			camCanvas.DoInvalidate();
			return;
		}
		List<RemnantTool> list = RemnantHelper.ResolveRemnants(camCanvas.RemnantShape, camCanvas.RemnantShapes, UsedPortions, camCanvas.CanvasRect, configuration_0.LeadCuttingOffset);
		if (list.IsNullOrEmpty())
		{
			camCanvas.RemnantShape = null;
			camCanvas.DoInvalidate();
			return;
		}
		camCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		method_4();
		list.ForEach((RemnantTool remnantTool_0) =>
		{
			camCanvas.AddRemnant(remnantTool_0, bool_12: true);
		});
		camCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		camCanvas.RemnantShape = null;
		camCanvas.ClearSnapPoint();
		camCanvas.CalculateRemnantSheetArea();
		ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
		if (!bool_3)
		{
			CurrentCanvas.SetCommand(new NoneCommand());
		}
		camCanvas.DoInvalidate();
	}

	public override void Cancel()
	{
		CompleteCurrentRemnant();
		camCanvas.RemnantShape = null;
		camCanvas.ClearSnapPoint();
		CurrentCanvas.SetCommand(new NoneCommand());
		camCanvas.DoInvalidate();
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string empty = string.Empty;
		CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
		if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
		{
			CommandEnums.CommandType remnantType = GetRemnantType();
			string_ = ((remnantType != CommandEnums.CommandType.RemnantDelete) ? CurrentCanvas.GetStatusBarMessage("DRAW_REMNANT_PATH") : CurrentCanvas.GetStatusBarMessage("DELETE_REMNANT_PATH"));
		}
		CurrentCanvas.SetStatusBarMessage(empty, string_);
	}

	[CompilerGenerated]
	private static bool smethod_0(LeadPoint leadPoint_0)
	{
		return leadPoint_0 is RemnantLeadPoint;
	}

	[CompilerGenerated]
	private static bool smethod_1(RemnantTool remnantTool_0)
	{
		return !remnantTool_0.IsValidRemnant;
	}

	[CompilerGenerated]
	private void method_13(RemnantTool remnantTool_0)
	{
		camCanvas.AddRemnant(remnantTool_0, bool_12: true);
	}
}
