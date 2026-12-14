using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.DrawingGeometry;
using Microsoft.Win32;

namespace SteelsCAM.CadCam.WPFCanvas;

public class WPFCamCanvas : WPFCommonCanvas
{
	public enum PartSort
	{
		Manual,
		Name,
		Size,
		Quantity,
		RemainingQuantity
	}

	private PartSort partSort;
	private bool partSortAscending;
	private bool applyingPartSort;
	private DispatcherOperation pendingPartSort;
	private readonly HashSet<INotifyPropertyChanged> observedParts = new HashSet<INotifyPropertyChanged>();

	[CompilerGenerated]
	private sealed class Class2299
	{
		public Transform transform_0;

		public WPFCamCanvas wpfcamCanvas_0;

		public void method_0()
		{
			wpfcamCanvas_0.canvasRenderEngine_0.Render(wpfcamCanvas_0, transform_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2300
	{
		public CAMShapeTool camshapeTool_0;
	}

	[CompilerGenerated]
	private sealed class Class2301
	{
		public Class2300 class2300_0;

		public int int_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return class2300_0.camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[int_0].IsPointInside(closeShapeTool_0.CenterOfGravityPoint);
		}

		public bool method_1(CloseShapeTool closeShapeTool_0)
		{
			return class2300_0.camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[int_0].BoundingArea > closeShapeTool_0.BoundingArea;
		}
	}

	[CompilerGenerated]
	private sealed class Class2302
	{
		public Class2301 class2301_0;

		public Class2300 class2300_0;

		public double double_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.BoundingArea == double_0;
		}

		public bool method_1(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.BoundingArea == double_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2303
	{
		public string string_0;

		public bool method_0(string string_1)
		{
			return string_1.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class Class2304
	{
		public string string_0;

		public bool method_0(string string_1)
		{
			return string_1.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
		}
	}

	[CompilerGenerated]
	private sealed class Class2305
	{
		private sealed class Class2306
		{
			public Class2305 class2305_0;

			public string string_0;

			public bool method_0(string string_1)
			{
				return string_1.Equals(string_0, StringComparison.InvariantCultureIgnoreCase);
			}
		}

		public List<string> list_0;

		public int method_0(string string_0)
		{
			return Enumerable.Count(list_0, (string text) => text.Equals(string_0, StringComparison.InvariantCultureIgnoreCase));
		}
	}

	[CompilerGenerated]
	private sealed class Class2307
	{
		public CAMShapeTool camshapeTool_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return object.Equals(camshapeTool_1.Data, camshapeTool_0.Data);
		}
	}

	[CompilerGenerated]
	private sealed class Class2308
	{
		public Configuration configuration_0;

		public StockSheetInfo stockSheetInfo_0;

		public WPFCamCanvas wpfcamCanvas_0;

		public void method_0()
		{
			if (stockSheetInfo_0 is StockUsedSheetInfo)
			{
				List<UsedPortionTool> list = StockHelper.CreateUsedPortionTools(stockSheetInfo_0 as StockUsedSheetInfo);
				list.ForEach((UsedPortionTool usedPortionTool_0) =>
				{
					wpfcamCanvas_0.DataModel.InformerLayer.AddObject(usedPortionTool_0);
				});
			}
			wpfcamCanvas_0.StockSheetId = stockSheetInfo_0.StockSheetInfoId;
			wpfcamCanvas_0.SetSizeOfCanvas(new Size(configuration_0.SheetWidth, configuration_0.SheetHeight));
			wpfcamCanvas_0.CurrentSheetReplicateCount = 1;
		}

		private void method_1(UsedPortionTool usedPortionTool_0)
		{
			wpfcamCanvas_0.DataModel.InformerLayer.AddObject(usedPortionTool_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2309
	{
		public UnitPoint unitPoint_0;

		public UnitPoint unitPoint_1;

		public void method_0(CAMShapeTool camshapeTool_0)
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_0);
		}

		public void method_1(CAMShapeTool camshapeTool_0)
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_1);
		}

		public void method_2(CAMShapeTool camshapeTool_0)
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_0);
		}

		public void method_3(CAMShapeTool camshapeTool_0)
		{
			WPFCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_1);
		}
	}

	[CompilerGenerated]
	private sealed class Class2310
	{
		public RemnantHelper.Class2260 class2260_0;
	}

	[CompilerGenerated]
	private sealed class Class2311
	{
		public Class2310 class2310_0;

		public int int_0;

		public bool method_0(CloseShapeTool closeShapeTool_0)
		{
			return closeShapeTool_0.FamilyId == class2310_0.class2260_0.List_0[int_0].FamilyId;
		}
	}

	private double double_0 = -1.0;

	private System.Windows.Input.Cursor cursor_1;

	private System.Windows.Input.Cursor cursor_2;

	private System.Windows.Input.Cursor cursor_3;

	private bool bool_6;

	private EventHandler eventHandler_3;

	private EventHandler<UpdateSheetPreviewEventArgs> eventHandler_4;

	private bool bool_7;

	public RemnantTool RemnantShape;

	private readonly double double_1;

	private readonly double double_2;

	public CrossSheetCommands CrossSheetCommandHelper;

	public Point ViewPortSP;

	public Point ViewPortEP;

	private CanvasRenderEngine canvasRenderEngine_0 = new CanvasRenderEngine();

	private Geometry geometry_0;

	public bool isManualNesting;

	public List<string> MultiSheetFileNames = new List<string>();

	public int CurrentSheetIndex;

	private int int_0 = 1;

	private int int_1 = 1;

	private ToolPath toolPath_0;

	private bool bool_8;

	[CompilerGenerated]
	private static WPFCamCanvas wpfcamCanvas_0;

	[CompilerGenerated]
	private List<RemnantTool> list_0;

	[CompilerGenerated]
	private List<TextMarkTool> list_1;

	[CompilerGenerated]
	private DrawingGroup drawingGroup_0;

	[CompilerGenerated]
	private ObservableCollection<IPartInfo> observableCollection_0;

	[CompilerGenerated]
	private ObservableCollection<IPartInfo> observableCollection_1;

	[CompilerGenerated]
	private UcSheetInfo ucSheetInfo_0;

	internal bool CrossSheetDragInProgress { get; set; }

	[CompilerGenerated]
	private double double_3;

	[CompilerGenerated]
	private double double_4;

	[CompilerGenerated]
	private double double_5;

	[CompilerGenerated]
	private double double_6;

	[CompilerGenerated]
	private int int_2;

	[CompilerGenerated]
	private int int_3;

	[CompilerGenerated]
	private int int_4;

	[CompilerGenerated]
	private bool bool_9;

	[CompilerGenerated]
	private bool bool_10;

	[CompilerGenerated]
	private List<CAMShapeTool> list_2;

	[CompilerGenerated]
	private int int_5;

	[CompilerGenerated]
	private bool bool_11;

	[CompilerGenerated]
	private string string_4;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_10;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_11;

	[CompilerGenerated]
	private static Func<IDrawObject, CloseShapeTool> func_12;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_13;

	[CompilerGenerated]
	private static Func<CloseShapeTool, bool> func_14;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_15;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_16;

	[CompilerGenerated]
	private static Func<CAMShapeTool, double> func_17;

	[CompilerGenerated]
	private static Func<CAMShapeTool, int> func_18;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_19;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_20;

	[CompilerGenerated]
	private static Func<CAMShapeTool, string> func_21;

	[CompilerGenerated]
	private static Func<string, string> func_22;

	[CompilerGenerated]
	private static Func<UsedPortionTool, UsedPortionTool> func_23;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_24;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_25;

	[CompilerGenerated]
	private static Func<UsedPortionTool, UsedPortionTool> func_26;

	[CompilerGenerated]
	private static Func<CloseShapeTool, double> func_27;

	[CompilerGenerated]
	private static Action<ICanvasLayer> action_0;

	[CompilerGenerated]
	private static Func<ISnapPoint, bool> func_28;

	[CompilerGenerated]
	private static Predicate<ISnapPoint> predicate_2;

	public static WPFCamCanvas CurrentInstance
	{
		[CompilerGenerated]
		get
		{
			return wpfcamCanvas_0;
		}
		[CompilerGenerated]
		private set
		{
			wpfcamCanvas_0 = value;
		}
	}

	public override CommonEnums.CanvasType Type => CommonEnums.CanvasType.CAM;

	public double RemnantSheetArea => double_0;

	public List<RemnantTool> RemnantShapes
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

	public List<TextMarkTool> RemanantMarkingTexts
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

	public DrawingGroup CanvasDrawing
	{
		[CompilerGenerated]
		get
		{
			return drawingGroup_0;
		}
		[CompilerGenerated]
		set
		{
			drawingGroup_0 = value;
		}
	}

	public Geometry CanvasGeometry
	{
		get
		{
			if (geometry_0 == null)
			{
				geometry_0 = method_48();
			}
			return geometry_0;
		}
		set
		{
			geometry_0 = value;
		}
	}

	public ObservableCollection<IPartInfo> PartsCollection
	{
		[CompilerGenerated]
		get
		{
			return observableCollection_0;
		}
		[CompilerGenerated]
		set
		{
			observableCollection_0 = value;
		}
	}

	public ObservableCollection<IPartInfo> ActivePartsCollection
	{
		[CompilerGenerated]
		get
		{
			return observableCollection_1;
		}
		[CompilerGenerated]
		set
		{
			observableCollection_1 = value;
		}
	}

	public UcSheetInfo SelectedPanel
	{
		[CompilerGenerated]
		get
		{
			return ucSheetInfo_0;
		}
		[CompilerGenerated]
		set
		{
			ucSheetInfo_0 = value;
		}
	}

	public double WidthForCopyAsArray
	{
		[CompilerGenerated]
		get
		{
			return double_3;
		}
		[CompilerGenerated]
		set
		{
			double_3 = value;
		}
	}

	public double HeightForCopyAsArray
	{
		[CompilerGenerated]
		get
		{
			return double_4;
		}
		[CompilerGenerated]
		set
		{
			double_4 = value;
		}
	}

	public double MinWidthForCopyAsArray
	{
		[CompilerGenerated]
		get
		{
			return double_5;
		}
		[CompilerGenerated]
		set
		{
			double_5 = value;
		}
	}

	public double MinHeightForCopyAsArray
	{
		[CompilerGenerated]
		get
		{
			return double_6;
		}
		[CompilerGenerated]
		set
		{
			double_6 = value;
		}
	}

	public int XOffset
	{
		[CompilerGenerated]
		get
		{
			return int_2;
		}
		[CompilerGenerated]
		set
		{
			int_2 = value;
		}
	}

	public int YOffset
	{
		[CompilerGenerated]
		get
		{
			return int_3;
		}
		[CompilerGenerated]
		set
		{
			int_3 = value;
		}
	}

	public int TopOfRect
	{
		[CompilerGenerated]
		get
		{
			return int_4;
		}
		[CompilerGenerated]
		set
		{
			int_4 = value;
		}
	}

	public bool IsCancelNesting
	{
		[CompilerGenerated]
		get
		{
			return bool_9;
		}
		[CompilerGenerated]
		set
		{
			bool_9 = value;
		}
	}

	public bool IsAddPart
	{
		[CompilerGenerated]
		get
		{
			return bool_10;
		}
		[CompilerGenerated]
		set
		{
			bool_10 = value;
		}
	}

	public List<CAMShapeTool> LstCamShapes
	{
		[CompilerGenerated]
		get
		{
			return list_2;
		}
		[CompilerGenerated]
		set
		{
			list_2 = value;
		}
	}

	public string CurrentSheetName
	{
		get
		{
			if (!method_55(CurrentSheetIndex))
			{
				return string.Empty;
			}
			return MultiSheetFileNames[CurrentSheetIndex];
		}
		set
		{
			int num = MultiSheetFileNames.FindIndex((string string_1) => string_1.Equals(value, StringComparison.InvariantCultureIgnoreCase));
			if (num > -1)
			{
				CurrentSheetIndex = num;
				return;
			}
			MultiSheetFileNames.Add(value);
			CurrentSheetIndex = MultiSheetFileNames.Count - 1;
		}
	}

	public int CurrentSheetReplicateCount
	{
		get
		{
			return int_0;
		}
		set
		{
			int_1 = int_0;
			int_0 = value;
		}
	}

	public int PreviousSheetReplicateCount => int_1;

	public ToolPath ToolPath
	{
		get
		{
			return toolPath_0;
		}
		set
		{
			toolPath_0 = value;
			toolPath_0.ParentCamCanvas = this;
		}
	}

	public List<IDrawObject> ActiveWithInformerDrawingObjects => DataModel.ActiveDrawingObjects.Union(DataModel.InformerDrawingObjects).ToList();

	public int ActiveWithInformerDrawingObjectsCount => DataModel.ActiveDrawingObjects.Count + DataModel.InformerDrawingObjects.Count;

	public int StockSheetId
	{
		[CompilerGenerated]
		get
		{
			return int_5;
		}
		[CompilerGenerated]
		set
		{
			int_5 = value;
		}
	}

	public bool IsStockSheetQtyUpdated
	{
		[CompilerGenerated]
		get
		{
			return bool_11;
		}
		[CompilerGenerated]
		set
		{
			bool_11 = value;
		}
	}

	public string CurrentBevelCamShapeId
	{
		[CompilerGenerated]
		get
		{
			return string_4;
		}
		[CompilerGenerated]
		set
		{
			string_4 = value;
		}
	}

	public bool IsBevelEdgeSelectionModeOn
	{
		get
		{
			return bool_8;
		}
		set
		{
			bool_8 = value;
			method_65();
		}
	}

	public event EventHandler OnManualNestingPartRotated
	{
		add
		{
			EventHandler eventHandler = eventHandler_3;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_3, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_3;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_3, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler<UpdateSheetPreviewEventArgs> OnUpdateSheetPreview
	{
		add
		{
			EventHandler<UpdateSheetPreviewEventArgs> eventHandler = eventHandler_4;
			EventHandler<UpdateSheetPreviewEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<UpdateSheetPreviewEventArgs> value2 = (EventHandler<UpdateSheetPreviewEventArgs>)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_4, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler<UpdateSheetPreviewEventArgs> eventHandler = eventHandler_4;
			EventHandler<UpdateSheetPreviewEventArgs> eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler<UpdateSheetPreviewEventArgs> value2 = (EventHandler<UpdateSheetPreviewEventArgs>)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_4, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public WPFCamCanvas()
	{
		double_1 = ConfigurationSettings.SheetWidth;
		double_2 = ConfigurationSettings.SheetHeight;
		Height = double_2;
		Width = double_1;
		RenderSize = new Size(double_1, double_2);
		SetSizeOfCanvas(new Size(double_1, double_2));
		SetCommand(CommonEnums.eCommandType.Select);
		Configuration configuration = Configuration.GetConfiguration();
		bool_6 = configuration.RoundESSI;
		AllowDrop = true;
		PartsCollection = new ObservableCollection<IPartInfo>();
		PartsCollection.CollectionChanged += method_52;
		ActivePartsCollection = new ObservableCollection<IPartInfo>();
		ToolPath = new ToolPath(this);
		StockSheetId = -1;
		IsStockSheetQtyUpdated = false;
		cursor_1 = CursorHelper.GetCursor(CommonEnums.CursorType.DefaultArrow);
		cursor_2 = CursorHelper.GetCursor(CommonEnums.CursorType.Move);
		cursor_3 = CursorHelper.GetCursor(CommonEnums.CursorType.Rotate);
		CurrentInstance = this;
	}

	public WPFCamCanvas(bool bool_12)
	{
		double_1 = ConfigurationSettings.SheetWidth;
		double_2 = ConfigurationSettings.SheetHeight;
		Height = double_2;
		Width = double_1;
		RenderSize = new Size(double_1, double_2);
		MCanvasSize = new Size(double_1, double_2);
		SetCommand(CommonEnums.eCommandType.Select);
		Configuration configuration = Configuration.GetConfiguration();
		bool_6 = configuration.RoundESSI;
		AllowDrop = true;
		PartsCollection = new ObservableCollection<IPartInfo>();
		PartsCollection.CollectionChanged += method_52;
		ActivePartsCollection = new ObservableCollection<IPartInfo>();
		ToolPath = new ToolPath(this);
		StockSheetId = -1;
		IsStockSheetQtyUpdated = false;
	}

	public new int CommandTypeToIgnore()
	{
		return 60;
	}

	protected override void OnRender(DrawingContext drawingContext)
	{
		try
		{
			base.OnRender(drawingContext);
			if (LicenseManager.UsageMode != LicenseUsageMode.Designtime && CanvasDrawing != null)
			{
				Display.IsFillCamShapes = ConfigurationSettings.IsFillPartsWithColor;
				drawingContext.DrawDrawing(CanvasDrawing);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	internal override void OnMouseLeftButtonDownDoubleClick(PointF position)
	{
		if (CurrentCommand is ModifyLeadParentCommand)
		{
			if (CurrentCommand is ModifyLeadParentCommand modifyLeadParentCommand)
			{
				MMouseDownPoint = position;
				UnitPoint unitPoint = MCoOrdinateSystem.ToUnit(MMouseDownPoint);
				SelectedLeadPoint leadPointBasedOnPiercingHole = LeadSelectionHelper.GetLeadPointBasedOnPiercingHole(this, unitPoint);
				if (leadPointBasedOnPiercingHole != null)
				{
					modifyLeadParentCommand.ModifyLeadViaInputDialog(leadPointBasedOnPiercingHole);
					CommonEnums.ApplyOperationMode operationMode = modifyLeadParentCommand.GetOperationMode();
					SetCommand(new ModifyLeadParentCommand(operationMode));
				}
			}
		}
		else
		{
			base.OnMouseLeftButtonDownDoubleClick(position);
		}
	}

	public override bool OnMouseRightButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (CurrentCommand is ZoomCommand)
			e.Handled = true;
		return base.OnMouseRightButtonDown(sender, e);
	}

	internal override bool OnMouseRightButtonDown(PointF position)
	{
		MMouseDownPoint = position;
		UnitPoint unitPoint = (MousePoint = MCoOrdinateSystem.ToUnit(position));
		if (CurrentCommand is ZoomCommand)
		{
			CurrentCommand.Execute(unitPoint, CommandEnums.CommandSenderType.MouseDownRight);
		}
		else
		{
			method_46();
		}
		return true;
	}

	private void method_46()
	{
		if (CurrentCommand is MoveCommand)
		{
			(CurrentCommand as MoveCommand).ToggleRotation();
		}
		else if (CurrentCommand is ManualNestingCommand)
		{
			(CurrentCommand as ManualNestingCommand).ToggleRotation(new UnitPoint(MousePoint));
		}
	}

	public bool DrawCanvasImage(ref DrawingContext drawingContext_0)
	{
		try
		{
			if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
			{
				using var screenColors = Display.UseScreenColors(ConfigurationSettings);
				Display.SetDrawingContext(ref drawingContext_0);
				if (Parent is ZoomControl { ScaleTransform: not null } zoomControl)
				{
					Transform transform_ = zoomControl.ScaleTransform.Inverse as Transform;
					Display.PushTransform(transform_);
				}
				if (CancellationToken.IsCancellationRequested)
				{
					return false;
				}
				method_49(drawingContext_0);
				if (CancellationToken.IsCancellationRequested)
				{
					return false;
				}
				DrawLayersAndObjects();
				method_47();
				DrawIfNewObject();
				DrawOriginPoint();
				if (CancellationToken.IsCancellationRequested)
				{
					return false;
				}
				if (SnapPoint != null)
				{
					SnapPoint.DrawGeometry(this);
				}
				if (SuggestedSnapPoint != null)
				{
					SuggestedSnapPoint.DrawGeometry(this);
				}
				if (ToolPath != null)
				{
					ToolPath.DrawLeadPoints(this);
				}
				if (RemnantShape != null)
				{
					RemnantShape.DrawShapeWithNodes(RemnantShape.IsValidRemnant ? CommonEnums.eDrawingColorType.RemnantColor : CommonEnums.eDrawingColorType.InvalidRemnantColor, this);
				}
				if (RemnantShapes != null)
				{
					foreach (RemnantTool remnantShape in RemnantShapes)
					{
						remnantShape?.DrawShapeWithNodes(remnantShape.IsValidRemnant ? CommonEnums.eDrawingColorType.RemnantColor : CommonEnums.eDrawingColorType.InvalidRemnantColor, this);
					}
				}
				if (SelectionRectangle != null)
				{
					SelectionRectangle.Draw();
				}
				Display.PopTransform();
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
		return true;
	}

	private void method_47()
	{
		if (!IsBevelEdgeSelectionModeOn || DataModel == null || DataModel.SelectedCount == 0)
		{
			return;
		}
		foreach (IDrawObject selectedObject in DataModel.SelectedObjects)
		{
			selectedObject.DrawShape(CommonEnums.eDrawingColorType.BevelSelectedObjectColor, this);
		}
	}

	private Geometry method_48()
	{
		Rect rect = new Rect(0.0, 0.0 - Height, Width, Height);
		if (DataModel.InformerDrawingObjects.Count == 0)
		{
			return new RectangleGeometry(rect);
		}
		Geometry geometry = new RectangleGeometry(rect);
		IEnumerable<UsedPortionTool> source = DataModel.InformerDrawingObjects.OfType<UsedPortionTool>();
		foreach (UsedPortionTool item in source.ToList())
		{
			Geometry geometry2 = item.CloseShapesGeometryFrozen.Clone();
			geometry2.Transform = Display.CurrentTransform as Transform;
			geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
		}
		return geometry;
	}

	private void method_49(DrawingContext drawingContext_0)
	{
		Rect transformedRectangle = Display.GetTransformedRectangle(new Rect(0.0, 0.0 - Height, Width, Height), bool_2: false);
		if (DataModel.InformerDrawingObjects.Count == 0)
		{
			drawingContext_0.DrawRectangle(CanvasTheme.SheetBrush(ConfigurationSettings), new Pen(new SolidColorBrush(CanvasTheme.Ink(Colors.Black, ConfigurationSettings)), 0.5), transformedRectangle);
			return;
		}
		Geometry geometry = new RectangleGeometry(transformedRectangle);
		IEnumerable<UsedPortionTool> source = DataModel.InformerDrawingObjects.OfType<UsedPortionTool>();
		foreach (UsedPortionTool item in source.ToList())
		{
			Geometry geometry2 = item.CloseShapesGeometryFrozen.Clone();
			geometry2.Transform = Display.CurrentTransform as Transform;
			geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
		}
		drawingContext_0.DrawGeometry(CanvasTheme.SheetBrush(ConfigurationSettings), new Pen(new SolidColorBrush(CanvasTheme.Ink(Colors.Black, ConfigurationSettings)), 0.5), geometry);
	}

	public void InvalidateVisualEx()
	{
		Transform transform_0 = null;
		if (Parent is ZoomControl { ScaleTransform: not null } zoomControl)
		{
			Transform scaleTransform = zoomControl.ScaleTransform;
			if (!(zoomControl.ScaleTransform.Inverse is Transform transform))
			{
				transform_0 = null;
			}
			else
			{
				transform.Freeze();
				transform_0 = transform;
			}
			Point point = zoomControl.TranslatePoint(new Point(0.0, zoomControl.ActualHeight), this);
			Point point2 = zoomControl.TranslatePoint(new Point(zoomControl.ActualWidth, 0.0), this);
			double num = point2.X - point.X;
			double num2 = point.Y - point2.Y;
			ViewPort = new RectangleF(point.X, 0.0 - point.Y, num, num2);
			Rect gparam_ = new Rect(point, point2);
			gparam_ = Display.GetTransformedRectangle(gparam_, scaleTransform, bool_2: false);
			ViewPortSP = point;
			ViewPortEP = point2;
		}
		Task.Factory.StartNew(() =>
		{
			canvasRenderEngine_0.Render(this, transform_0);
		});
	}

	private void method_50()
	{
		List<CloseShapeTool> list = (from idrawObject_0 in DataModel.DrawingObjects
			where idrawObject_0.ObjectType == CommonEnums.eShape.CAMShape
			where ((CAMShapeTool)idrawObject_0).OffsettedPart != null
			select ((CAMShapeTool)idrawObject_0).OffsettedPart).ToList();
		foreach (CloseShapeTool item in list)
		{
			item.QuickDraw(this);
		}
	}

	private void method_51()
	{
		IEnumerable<IDrawObject> enumerable = DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.ClosedShape);
		foreach (IDrawObject item in enumerable)
		{
			DataModel.DeleteObject(item);
		}
	}

	public void SetPanOffSetForCam()
	{
		RectangleF canvasViewArea = GetCanvasViewArea();
		CoOrdinateSys.CurrentPanOffset = new PointF(0.0 - (canvasViewArea.Width / 2.0 - 50.0), 0.0 - (canvasViewArea.Height / 2.0 + 50.0));
	}

	public List<CAMShapeTool> GetCurrentCamShapes()
	{
		return DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().ToList();
	}

	public IEnumerable<CAMShapeTool> GetCamShapes()
	{
		return DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>();
	}

	public IEnumerable<CAMShapeTool> UnGroupCamShapes(List<IDrawObject> list_3)
	{
		return UnGroupCamShapes(list_3.Cast<CAMShapeTool>().ToList());
	}

	public IEnumerable<CAMShapeTool> UnGroupCamShapes(List<CAMShapeTool> list_3)
	{
		List<CAMShapeTool> list = list_3.ToList();
		int count = list.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			CAMShapeTool item = list[i];
			CAMShapeTool camshapeTool_0 = (CAMShapeTool)list[i].Clone();
			if (camshapeTool_0.GroupId == -1)
			{
				continue;
			}
			List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
			if (camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count < 2 && closedShapes.Count == 1)
			{
				continue;
			}
			List<CloseShapeTool> list2 = new List<CloseShapeTool>();
			int int_0;
			for (int_0 = 0; int_0 < camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count; int_0++)
			{
				if (!camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[int_0].IsOuterShape)
				{
					continue;
				}
				List<CloseShapeTool> list3 = new List<CloseShapeTool>();
				list3.Add(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[int_0]);
				list2.Add(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[int_0]);
				List<CloseShapeTool> list4 = (from closeShapeTool_0 in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects
					where !closeShapeTool_0.IsOuterShape
					where camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[int_0].IsPointInside(closeShapeTool_0.CenterOfGravityPoint)
					where camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[int_0].BoundingArea > closeShapeTool_0.BoundingArea
					select closeShapeTool_0).ToList();
				if (list4.Count > 0)
				{
					double double_0 = list4.Max((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingArea);
					list3.Add(list4.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingArea == double_0).ToList()[0]);
					list2.Add(list4.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.BoundingArea == double_0).ToList()[0]);
				}
				CAMShapeTool cAMShapeTool = new CAMShapeTool(list3, camshapeTool_0.CAMShapeParam.MarkingShapes, camshapeTool_0.CAMShapeParam.OpenShapes);
				cAMShapeTool.Rotation = 1;
				closedShapes.Remove(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
				if (num == 0 && i < list.Count)
				{
					list.RemoveAt(i);
				}
				if (i + num < list.Count)
				{
					list.Insert(i + num, cAMShapeTool);
				}
				else
				{
					list.Add(cAMShapeTool);
				}
				num++;
			}
			foreach (CloseShapeTool item2 in list2)
			{
				camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Remove(item2);
			}
			for (int num2 = 0; num2 < closedShapes.Count; num2++)
			{
				CAMShapeTool cAMShapeTool2 = new CAMShapeTool();
				cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer = closedShapes[num2];
				cAMShapeTool2.Rotation = 1;
				foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects)
				{
					if (cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(closedShapeInnerObject.CenterOfGravity()))
					{
						cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Add(closedShapeInnerObject);
					}
				}
				list.Insert(i, cAMShapeTool2);
				num++;
			}
			if (count < list.Count)
			{
				list.Remove(item);
			}
			count = list.Count;
		}
		int num3 = -1;
		List<IDrawObject> list5 = (from IDrawObject idrawObject_0 in list
			where ((CAMShapeTool)idrawObject_0).HasHoles
			select idrawObject_0).ToList();
		List<CAMShapeTool> list6 = list.Skip(1).ToList();
		for (int num4 = 0; num4 < list5.Count; num4++)
		{
			bool flag = true;
			IDrawObject drawObject = list5[num4];
			List<CloseShapeTool> list7 = ((CAMShapeTool)drawObject).CAMShapeParam.ClosedShapeInnerObjects.ToList();
			for (int num5 = 0; num5 < list7.Count; num5++)
			{
				CloseShapeTool closeShapeTool = list7[num5];
				for (int num6 = 0; num6 < list6.Count; num6++)
				{
					if (list5[num4] == list6[num6])
					{
						continue;
					}
					CAMShapeTool cAMShapeTool3 = list6[num6];
					if (!(cAMShapeTool3.Id != drawObject.Id))
					{
						continue;
					}
					ShapeIntersectionResult shapeIntersectionResult = ShapeIntersectionRemovalHelper.CheckAndRemoveCollisionQuickly(closeShapeTool, cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer, (int)Height);
					if (shapeIntersectionResult.IntersectionResult == CommonEnums.eIntersectionResult.IsInSide && closeShapeTool.BoundingArea > cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer.BoundingArea && closeShapeTool.IsPointInside(cAMShapeTool3.CenterOfGravityPoint))
					{
						if (flag)
						{
							num3++;
						}
						cAMShapeTool3.ShapeIndex = num3;
						cAMShapeTool3.HoleIndex = num5;
						flag = false;
					}
				}
			}
		}
		return from cAMShapeTool4 in list
			orderby cAMShapeTool4.CurrentLocation.X
			orderby cAMShapeTool4.ShapeIndex
			select cAMShapeTool4;
	}

	public void SaveCam()
	{
		if (FileName == GetUIMessage("DEFAULT_FILE_NAME"))
		{
			using SaveFileDialogWithPreview saveFileDialogWithPreview = new SaveFileDialogWithPreview(CurrentApplicationMode, CommonEnums.FileExtension.CAM);
			if (!saveFileDialogWithPreview.ShowDialog().Value)
			{
				return;
			}
			FileName = saveFileDialogWithPreview.GetFilePath();
		}
		try
		{
			SheetInfo sheet = SheetHelper.GetSheet(this);
			sheet.FileName = FileName;
			SheetHelper.SaveSheet(sheet);
		}
		catch (Exception ex)
		{
			Common.ShowMessageRemoveInFuture(ex.Message, "CCM_FILE_EXPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public void SaveEssi()
	{
		try
		{
			NewDrawingObject = null;
			MCommandHelper.HandleCancelMove();
			Configuration configuration = Configuration.GetConfiguration();
			if (configuration.RoundESSI)
			{
				GenerateESSICommand generateESSICommand = new GenerateESSICommand();
				generateESSICommand.CurrentCanvas = this;
				generateESSICommand.GenerateEssiCodeWithLeadInLeadOutWithOriginalShapesExtended(FileName);
			}
			else
			{
				GenerateESSICommand generateESSICommand2 = new GenerateESSICommand();
				generateESSICommand2.CurrentCanvas = this;
				generateESSICommand2.GenerateEssiCodeAsPerV6OrV7(FileName);
			}
		}
		catch (Exception ex)
		{
			Common.ShowMessageRemoveInFuture(ex.Message, GetUIMessage("ESSI_FILE_EXT"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public void OpenCam()
	{
		Microsoft.Win32.OpenFileDialog openFileDialog = new Microsoft.Win32.OpenFileDialog();
		openFileDialog.Multiselect = false;
		openFileDialog.Filter = "CAM Files .CCM|*.CCM";
		Microsoft.Win32.OpenFileDialog openFileDialog2 = openFileDialog;
		openFileDialog2.ShowDialog();
		if (!string.IsNullOrEmpty(openFileDialog2.FileName))
		{
			if (!File.Exists(openFileDialog2.FileName))
			{
				Common.ShowMessageRemoveInFuture("FILE_NOT_FOUND", "CCM_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			DataModel.DeleteAllObject();
			try
			{
				SheetHelper.LoadSheetToCanvas(openFileDialog2.FileName, this);
				IsDirty = false;
			}
			catch (Exception ex)
			{
				Common.ShowMessageRemoveInFuture(ex.Message, "CCM_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			FileName = openFileDialog2.FileName;
		}
		DoInvalidate();
	}

	public new void NewFile()
	{
		if (DataModel.DrawingObjects.Count > 0 && IsDirty)
		{
			switch (Common.ShowMessage(GetUIMessage("DO_YOU_WANT_TO_SAVE_FILE"), GetUIMessage("SAVE_FILE"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.Cancel:
				return;
			case DialogResult.Yes:
				if (!string.IsNullOrEmpty(FileName))
				{
					string text = Path.GetExtension(FileName).ToUpperInvariant();
					if (text == GetUIMessage("ESSI_FILE_EXT"))
					{
						SaveEssi();
					}
				}
				else
				{
					SaveCam();
				}
				break;
			}
		}
		DataModel.DeleteAllObject();
		DataModel.UndoRedoBuffer.Clear();
		DataModel.ClearAllRTree();
		ToolPath.Clear();
		DoInvalidate();
		FileName = GetUIMessage("DEFAULT_FILE_NAME");
	}

	private void method_52(object sender, NotifyCollectionChangedEventArgs e)
	{
		Dispatcher.EnsureUIThread(() =>
		{
			if (applyingPartSort)
			{
				return;
			}
			if (partSort == PartSort.Manual)
			{
				method_53();
			}
			else
			{
				QueuePartSort();
			}
		});
	}

	public void SetPartSort(PartSort sort, bool ascending = true)
	{
		pendingPartSort?.Abort();
		pendingPartSort = null;
		partSort = sort;
		partSortAscending = ascending;
		ApplyPartSort();
	}

	private void PartSortPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		Dispatcher.EnsureUIThread(() =>
		{
			string sortProperty = partSort switch
			{
				PartSort.Name => nameof(IPartInfo.Title),
				PartSort.Size => nameof(IPartInfo.Part),
				PartSort.Quantity => nameof(IPartInfo.TotalParts),
				PartSort.RemainingQuantity => nameof(IPartInfo.RemainingParts),
				_ => null
			};
			if (sortProperty != null && (string.IsNullOrEmpty(e.PropertyName) || e.PropertyName == sortProperty))
			{
				QueuePartSort();
			}
		});
	}

	private void QueuePartSort()
	{
		// Quantity changes can be raised while a caller is enumerating the parts.
		if (pendingPartSort == null)
		{
			pendingPartSort = Dispatcher.BeginInvoke(DispatcherPriority.DataBind, new Action(() =>
			{
				pendingPartSort = null;
				ApplyPartSort();
			}));
		}
	}

	private void ApplyPartSort()
	{
		var currentParts = partSort == PartSort.Manual
			? new HashSet<INotifyPropertyChanged>()
			: new HashSet<INotifyPropertyChanged>(PartsCollection.OfType<INotifyPropertyChanged>());
		foreach (var part in observedParts.Except(currentParts))
		{
			part.PropertyChanged -= PartSortPropertyChanged;
		}
		foreach (var part in currentParts.Except(observedParts))
		{
			part.PropertyChanged += PartSortPropertyChanged;
		}
		observedParts.Clear();
		observedParts.UnionWith(currentParts);

		applyingPartSort = true;
		try
		{
			if (partSort != PartSort.Manual)
			{
				var order = GetSortedParts().ToList();
				for (int index = 0; index < order.Count; index++)
				{
					if (!ReferenceEquals(order[index], PartsCollection[index]))
					{
						int currentIndex = index + 1;
						while (!ReferenceEquals(order[index], PartsCollection[currentIndex]))
						{
							currentIndex++;
						}
						PartsCollection.Move(currentIndex, index);
					}
				}
			}
		}
		finally
		{
			applyingPartSort = false;
			method_53();
		}
	}

	private IEnumerable<IPartInfo> GetSortedParts()
	{
		if (partSort == PartSort.Name)
		{
			return partSortAscending ? PartsCollection.OrderByNatural(part => part.Title ?? string.Empty)
				: PartsCollection.OrderByNaturalDescending(part => part.Title ?? string.Empty);
		}
		if (partSort == PartSort.Size)
		{
			var parts = PartsCollection.Select(part => (Part: part, Shape: part.Part as CAMShapeTool));
			var sizedParts = parts.Where(item => item.Shape?.CAMShapeParam?.ClosedShapeOuterLayer != null);
			var sorted = partSortAscending
				? sizedParts.OrderBy(item => item.Shape.BoundingBox.Width).ThenBy(item => item.Shape.BoundingBox.Height)
				: sizedParts.OrderByDescending(item => item.Shape.BoundingBox.Width).ThenByDescending(item => item.Shape.BoundingBox.Height);
			return sorted.Select(item => item.Part)
				.Concat(parts.Where(item => item.Shape?.CAMShapeParam?.ClosedShapeOuterLayer == null).Select(item => item.Part));
		}
		Func<IPartInfo, int> quantity = part => partSort == PartSort.Quantity ? part.TotalParts : part.RemainingParts;
		var singleParts = PartsCollection.Where(part => part is SinglePartInfo);
		var quantities = partSortAscending ? singleParts.OrderBy(quantity) : singleParts.OrderByDescending(quantity);
		return quantities.Concat(PartsCollection.Where(part => part is not SinglePartInfo));
	}

	private void method_53()
	{
		Dispatcher.EnsureUIThread(() =>
		{
			ActivePartsCollection.Clear();
			foreach (IPartInfo item in PartsCollection)
			{
				if (item.IsVisible)
				{
					ActivePartsCollection.Add(item);
				}
			}
		});
	}

	public void SetShapeAndHoleIndex()
	{
		List<IDrawObject> list = DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => ((CAMShapeTool)idrawObject_0).HasHoles).ToList();
		List<IDrawObject> list2 = DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsCopyAsArrayObject).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			int shapeIndex = num;
			IDrawObject drawObject = list[num];
			List<CloseShapeTool> closedShapeInnerObjects = ((CAMShapeTool)drawObject).CAMShapeParam.ClosedShapeInnerObjects;
			for (int num2 = 0; num2 < closedShapeInnerObjects.Count; num2++)
			{
				int holeIndex = num2;
				CloseShapeTool closeShapeTool = closedShapeInnerObjects[num2];
				for (int num3 = 0; num3 < list2.Count; num3++)
				{
					IDrawObject drawObject2 = list2[num3];
					if (drawObject2.Id != drawObject.Id && closeShapeTool.BoundingArea > ((CAMShapeTool)drawObject2).CAMShapeParam.ClosedShapeOuterLayer.BoundingArea && closeShapeTool.IsPointInside(((CAMShapeTool)drawObject2).CenterOfGravityPoint))
					{
						((CAMShapeTool)drawObject2).ShapeIndex = shapeIndex;
						((CAMShapeTool)drawObject2).HoleIndex = holeIndex;
					}
				}
			}
		}
	}

	public void SaveShapesToMultiSheetDirectory()
	{
		string name = SelectedPanel.Name;
		string currentSheetName = Path.Combine(ApplicationExtensions.MultiSheetDirectory(), name);
		CurrentSheetName = currentSheetName;
		SheetHelper.SaveSheet(this);
	}

	private string method_54(int int_6)
	{
		string path = string.Format("{0}_{1}{2}", DateTime.Now.Ticks, int_6, ".CCM");
		string result = (CurrentSheetName = Path.Combine(ApplicationExtensions.MultiSheetDirectory(), path));
		SheetHelper.SaveSheet(this, result);
		return result;
	}

	public void SetFitToScreen()
	{
	}

	public new void SetSizeOfCanvas(Size size_0)
	{
		MCanvasSize = size_0;
		Height = size_0.Height;
		Width = size_0.Width;
		Configuration configuration = Configuration.GetConfiguration();
		configuration.SheetHeight = size_0.Height;
		configuration.SheetWidth = size_0.Width;
		Configuration.Save(configuration);
		Configuration.ReadAndUpdateLastJobConfig();
		if (DirectXCanvas is WPFCamCanvasDirect2D surface)
		{
			surface.UpdateSheetViewport();
		}
	}

	public override void UpdateConfiguration()
	{
		ObjConfiguration = Configuration.GetConfiguration();
		SetSizeOfCanvas(new Size(ObjConfiguration.SheetWidth, ObjConfiguration.SheetHeight));
		DoInvalidate();
	}

	public void UpdateSheetName(string string_5, string string_6)
	{
		if (!string.IsNullOrEmpty(string_5) && !string.IsNullOrEmpty(string_6))
		{
			int num = MultiSheetFileNames.FindIndex((string text) => text.Equals(string_5, StringComparison.InvariantCultureIgnoreCase));
			if (num >= 0)
			{
				MultiSheetFileNames[num] = string_6;
			}
		}
	}

	public void UpdateSheetPreview(int int_6)
	{
		if (eventHandler_4 != null)
		{
			eventHandler_4(this, new UpdateSheetPreviewEventArgs
			{
				SheetIndexInPanel = int_6
			});
		}
	}

	protected void DrawNestingGrid()
	{
	}

	public void CheckIntersaction()
	{
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(DataModel.DrawingObjects);
		TestInstersaction(closedShapes, this);
	}

	public static void TestInstersaction(List<CloseShapeTool> list_3, ICanvas icanvas_0)
	{
		for (int i = 0; i < list_3.Count; i++)
		{
			for (int j = 0; j < list_3.Count; j++)
			{
				if (i != j && list_3[i].IsIntersectWith(list_3[j]))
				{
					Tracing.WriteLine(101, "++++++++++++ Interscation found for follwing");
					Tracing.WriteLine(101, list_3[i].GetInfoAsString());
					Tracing.WriteLine(101, list_3[j].GetInfoAsString());
					Tracing.WriteLine(101, "++++++++++++++++");
				}
			}
		}
	}

	private bool method_55(int int_6)
	{
		if (MultiSheetFileNames.IsNullOrEmpty())
		{
			return false;
		}
		return int_6 <= MultiSheetFileNames.Count - 1;
	}

	public void RunNestingAlgorithm(INestingAlgorithm inestingAlgorithm_0, List<CAMShapeTool> list_3, NestingTaskContext nestingTaskContext_0)
	{
		if (!IsAddPart && !isManualNesting)
		{
			MultiSheetFileNames.ForEach(File.Delete);
			MultiSheetFileNames.Clear();
		}
		if (IsAddPart)
		{
			UpdateShapesToMultiSheetDirectory();
		}
		ClearAll();
		FileManager.CheckDirectoryExistsOrCreate(ApplicationExtensions.MultiSheetDirectory());
		List<CAMShapeTool> list = new List<CAMShapeTool>();
		list = inestingAlgorithm_0.GetNestedShapes(list_3, this, nestingTaskContext_0);
		if (list_3.Count <= 0)
		{
			return;
		}
		foreach (CAMShapeTool item in list)
		{
			item.IsSelected = false;
			DataModel.AddObject(item);
		}
		DoInvalidate();
	}

	public void UpdateShapesToMultiSheetDirectory()
	{
		if (!string.IsNullOrEmpty(CurrentSheetName))
		{
			SheetHelper.SaveSheet(this);
		}
	}

	public override void ClearAll()
	{
		DataModel.DeleteAllObject();
		ToolPath.Clear();
		DataModel.UndoRedoBuffer.Clear();
		DataModel.ClearAllRTree();
		DeleteAllRemnant();
		DeleteAllTextMarkShapes();
		SetCommand(CommonEnums.eCommandType.Select);
	}

	public void ClearAllExceptInformerLayer()
	{
		DataModel.DeleteAllObject(includeInformerlayer: false);
		ToolPath.Clear();
		DataModel.UndoRedoBuffer.Clear();
		DeleteAllRemnant();
		DeleteAllTextMarkShapes();
		SetCommand(CommonEnums.eCommandType.Select);
	}

	public void ClearObjectsWithoutSelection()
	{
		DataModel.ActiveLayer.DeleteAll();
		ToolPath.Clear();
		RemnantShape = null;
		RemnantShapes = null;
		RemanantMarkingTexts = null;
	}

	protected override void RotateShapesWithRightAngle(bool isReverseRotate)
	{
		if (isReverseRotate)
		{
			method_56(0.0 - Common.RotationAngle);
		}
		else
		{
			method_56(Common.RotationAngle);
		}
		DoInvalidate();
	}

	private void method_56(double double_7)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (WPFManualNesting.CurrentShape != null)
		{
			list.Add(WPFManualNesting.CurrentShapeOffsetted);
			list.Add(WPFManualNesting.CurrentShapeShadow);
			WPFManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
			WPFManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
			WPFManualNesting.CurrentShapeShadow.UpdateMeasurementsAndLocation();
			UnitPoint boundingBoxCenter = WPFManualNesting.CurrentShapeShadow.BoundingBoxCenter;
			MCommandHelper.HandleRotate(double_7, boundingBoxCenter, list);
			list.Clear();
			list.Add(WPFManualNesting.CurrentShape);
			boundingBoxCenter = WPFManualNesting.CurrentShape.BoundingBoxCenter;
			MCommandHelper.HandleRotate(double_7, boundingBoxCenter, list);
			UnitPoint shapeLastPosition = new UnitPoint(WPFManualNesting.CurrentShapeShadow.CurrentLocation.Location);
			WPFManualNesting.ShapeLastPosition = shapeLastPosition;
			if (eventHandler_3 != null)
			{
				eventHandler_3(null, null);
			}
		}
		else if (CurrentCommand is MoveCommand)
		{
			switch ((CurrentCommand as MoveCommand).ParentCommandType)
			{
			case CommonEnums.eCommandType.Copy:
				method_57(double_7);
				break;
			default:
				method_59(double_7);
				break;
			case CommonEnums.eCommandType.Move:
			case CommonEnums.eCommandType.GroupObjects:
			case CommonEnums.eCommandType.ConnectObjects:
				method_58(double_7);
				break;
			}
		}
		else if (DataModel.SelectedObjects.Count() > 0)
		{
			method_59(double_7);
		}
	}

	private void method_57(double double_7)
	{
		method_60(MCommandHelper.CopyOfCAMShapes.ToList(), double_7);
		method_60(MCommandHelper.ShadowCopyOfCAMShapes.ToList(), double_7);
	}

	private void method_58(double double_7)
	{
		method_60(MCommandHelper.CopyOfCAMShapes.ToList(), double_7);
		method_60(MCommandHelper.ShadowCopyOfCAMShapes.ToList(), double_7);
		method_59(double_7);
	}

	private void method_59(double double_7)
	{
		RotationHelper.RotateSelectedOnly(this, double_7);
	}

	private void method_60(List<CAMShapeTool> list_3, double double_7)
	{
		RotationHelper.RotateParts(this, list_3, double_7);
	}

	public List<IPartInfo> GetRelevantParts()
	{
		List<IPartInfo> clonedParts = PartPanelHelper.GetClonedParts(PartsCollection);
		List<string> list_0 = (from camshapeTool_0 in GetCamShapes()
			select camshapeTool_0.Data as string).ToList();
		Dictionary<string, int> dictionary = list_0.Distinct().ToDictionary((string string_5) => string_5, (string string_0) => Enumerable.Count(list_0, (string text) => text.Equals(string_0, StringComparison.InvariantCultureIgnoreCase)));
		for (int num = clonedParts.Count - 1; num >= 0; num--)
		{
			clonedParts[num].NestedParts = 0;
			clonedParts[num].TotalParts = 0;
		}
		for (int num2 = clonedParts.Count - 1; num2 >= 0; num2--)
		{
			if (dictionary.ContainsKey(clonedParts[num2].Data))
			{
				clonedParts[num2].UpdateNestedPartQuantity(dictionary[clonedParts[num2].Data], CurrentSheetReplicateCount);
			}
		}
		for (int num3 = 0; num3 < clonedParts.Count; num3++)
		{
			clonedParts[num3].TotalParts = clonedParts[num3].NestedParts;
			if (clonedParts[num3].NestedParts == 0)
			{
				clonedParts.RemoveAt(num3);
				num3--;
			}
		}
		return clonedParts;
	}

	public void RaiseUndoRedoPartsQuantityChanged(IEnumerable<CAMShapeTool> ienumerable_0, bool bool_12)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		foreach (CAMShapeTool item in ienumerable_0)
		{
			if (item.Data == null)
			{
				continue;
			}
			if (item.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
			{
				PartPanelHelper.GetPartInfoFromData(item.Data.ToString(), this)?.UpdateNestedPartQuantity(bool_12 ? 1 : (-1), CurrentSheetReplicateCount);
				continue;
			}
			foreach (CAMShapeTool participantCamShape in item.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes)
			{
				string text = Convert.ToString(participantCamShape.Data);
				PartPanelHelper.GetPartInfoFromData(text, this)?.UpdateNestedPartQuantity(bool_12 ? 1 : (-1), CurrentSheetReplicateCount);
			}
		}
		UpdateShapesToMultiSheetDirectory();
	}

	public void RaiseOnUndoRedoConnectedPartsQuantityChanged(IEnumerable<CAMShapeTool> ienumerable_0)
	{
		if (ienumerable_0 == null)
		{
			return;
		}
		using (IEnumerator<CAMShapeTool> enumerator = ienumerable_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Func<CAMShapeTool, bool> func = null;
				CAMShapeTool camshapeTool_0 = enumerator.Current;
				IPartInfo partInfoFromData = PartPanelHelper.GetPartInfoFromData(camshapeTool_0.Data.ToString(), this);
				IEnumerable<CAMShapeTool> source = DataModel.DrawingObjects.OfType<CAMShapeTool>();
				func = (CAMShapeTool cAMShapeTool) => object.Equals(cAMShapeTool.Data, camshapeTool_0.Data);
				int num = source.Count(func);
				if (partInfoFromData != null && partInfoFromData is ConnectedPartInfo)
				{
					ConnectedPartInfo connectedPartInfo = partInfoFromData as ConnectedPartInfo;
					connectedPartInfo.NestedParts = CurrentSheetReplicateCount * num;
				}
			}
		}
		UpdateShapesToMultiSheetDirectory();
	}

	public override SteelsCAM.CadCam.Command.ICommand GetCurrentCommand()
	{
		return CurrentCommand;
	}

	public void InitNewSheet()
	{
		Configuration configuration_0 = Configuration.GetConfiguration();
		IsStockSheetQtyUpdated = false;
		StockSheetInfo stockSheetInfo_0 = StockManager.GetStockSheetInfo();
		if (stockSheetInfo_0 == null)
		{
			StockSheetId = -1;
			return;
		}
		Dispatcher.EnsureUIThreadSync(() =>
		{
			if (stockSheetInfo_0 is StockUsedSheetInfo)
			{
				List<UsedPortionTool> list = StockHelper.CreateUsedPortionTools(stockSheetInfo_0 as StockUsedSheetInfo);
				list.ForEach((UsedPortionTool usedPortionTool_0) =>
				{
					DataModel.InformerLayer.AddObject(usedPortionTool_0);
				});
			}
			StockSheetId = stockSheetInfo_0.StockSheetInfoId;
			SetSizeOfCanvas(new Size(configuration_0.SheetWidth, configuration_0.SheetHeight));
			CurrentSheetReplicateCount = 1;
		});
	}

	protected override void RotateShapesOnKeyPress(bool isReverseRotate)
	{
		double num = (isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle);
		UnitPoint unitPoint_0 = MCommandHelper.ManualNestingMovingCamShapeData.Offset;
		UnitPoint unitPoint_1 = MCommandHelper.ManualNestingMovingCamShapeData.ShadowOffset;
		if (WPFManualNesting.CurrentShape != null)
		{
			WPFCommandHelper.MoveExceptOuter(WPFManualNesting.CurrentShapeShadow, unitPoint_1);
			WPFCommandHelper.MoveExceptOuter(WPFManualNesting.CurrentShape, unitPoint_0);
			List<CAMShapeTool> list = new List<CAMShapeTool>();
			list.Add(WPFManualNesting.CurrentShapeShadow);
			WPFManualNesting.CurrentShape.UpdateMeasurementsAndLocation();
			WPFManualNesting.CurrentShapeOffsetted.UpdateMeasurementsAndLocation();
			WPFManualNesting.CurrentShapeShadow.UpdateMeasurementsAndLocation();
			method_64(list, num, bool_12: false);
			list.Clear();
			list.Add(WPFManualNesting.CurrentShape);
			method_64(list, num, bool_12: false);
			UnitPoint shapeLastPosition = new UnitPoint(WPFManualNesting.CurrentShapeShadow.CurrentLocation.Location);
			WPFManualNesting.ShapeLastPosition = shapeLastPosition;
			if (eventHandler_3 != null)
			{
				eventHandler_3(null, null);
			}
		}
		else if (CurrentCommand is MoveCommand)
		{
			MoveCommand moveCommand = CurrentCommand as MoveCommand;
			moveCommand.RotationAngle += num;
			switch (moveCommand.ParentCommandType)
			{
			case CommonEnums.eCommandType.Copy:
				MCommandHelper.CopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
				{
					WPFCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_0);
				});
				MCommandHelper.ShadowCopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
				{
					WPFCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_1);
				});
				method_62(num);
				break;
			default:
				method_61(num);
				break;
			case CommonEnums.eCommandType.Move:
			case CommonEnums.eCommandType.GroupObjects:
			case CommonEnums.eCommandType.ConnectObjects:
				MCommandHelper.CopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
				{
					WPFCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_0);
				});
				MCommandHelper.ShadowCopyOfCAMShapes.ForEach((CAMShapeTool camshapeTool_0) =>
				{
					WPFCommandHelper.MoveExceptOuter(camshapeTool_0, unitPoint_1);
				});
				method_63(num);
				break;
			}
		}
		else if (DataModel.SelectedObjects.Count() > 0)
		{
			method_61(num);
		}
		CAxisHelper.ShowInvalidCAxisWarningMessage(this);
		DataModel.TemporaryLayer.LayerGeometry.ForceUpdateGeometry();
		MCommandHelper.ManualNestingMovingCamShapeData.method_1();
		MCommandHelper.ResetMoveOffsetData();
		DoInvalidate();
	}

	private void method_61(double double_7)
	{
		List<CAMShapeTool> list = DataModel.SelectedObjects.OfType<CAMShapeTool>().ToList();
		if (list != null && list.Count != 0)
		{
			method_64(list, double_7, bool_12: true, bool_13: true);
		}
	}

	private void method_62(double double_7)
	{
		method_64(MCommandHelper.CopyOfCAMShapes.ToList(), double_7, bool_12: false, bool_13: true);
		method_64(MCommandHelper.ShadowCopyOfCAMShapes.ToList(), double_7, bool_12: false, bool_13: true);
	}

	private void method_63(double double_7)
	{
		method_64(MCommandHelper.CopyOfCAMShapes.ToList(), double_7, bool_12: false, bool_13: true);
		method_64(MCommandHelper.ShadowCopyOfCAMShapes.ToList(), double_7, bool_12: false);
		method_61(double_7);
	}

	private void method_64(List<CAMShapeTool> list_3, double double_7, bool bool_12, bool bool_13 = false)
	{
		RotationHelper.RotateParts(this, list_3, double_7, bool_12, bool_13);
	}

	private void method_65()
	{
		CurrentBevelCamShapeId = string.Empty;
		if (DataModel != null)
		{
			DataModel.RemoveSelectedObjects();
		}
	}

	public void AddRemnant(RemnantTool remnantTool_0, bool bool_12 = false)
	{
		if (remnantTool_0 == null)
		{
			return;
		}
		if (RemnantShapes == null)
		{
			RemnantShapes = new List<RemnantTool>();
		}
		if (!RemnantShapes.Contains(remnantTool_0))
		{
			RemnantShapes.Add(remnantTool_0);
			DataModel.ActiveLayer.IsDirty = true;
			if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
			{
				UndoRedoRemnantAdd iundoRedoBase_ = new UndoRedoRemnantAdd(remnantTool_0, RemnantShapes.IndexOf(remnantTool_0));
				DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
			}
		}
	}

	public void AddRemnants(List<RemnantTool> list_3, bool bool_12 = false)
	{
		if (list_3 == null)
		{
			return;
		}
		if (RemnantShapes == null)
		{
			RemnantShapes = new List<RemnantTool>();
		}
		RemnantShapes.AddRange(list_3);
		DataModel.ActiveLayer.IsDirty = true;
		if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
		{
			for (int i = 0; i < list_3.Count; i++)
			{
				RemnantTool remnantTool = list_3[i];
				DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemnantAdd(remnantTool, RemnantShapes.IndexOf(remnantTool)));
			}
		}
	}

	public void DeleteRemnant(RemnantTool remnantTool_0, bool bool_12 = false)
	{
		if (remnantTool_0 != null && !RemnantShapes.IsNullOrEmpty())
		{
			if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
			{
				UndoRedoRemnantRemove iundoRedoBase_ = new UndoRedoRemnantRemove(remnantTool_0, RemnantShapes.IndexOf(remnantTool_0));
				DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
			}
			RemnantShape = null;
			RemnantShapes.Remove(remnantTool_0);
			DataModel.ActiveLayer.IsDirty = true;
		}
	}

	public void DeleteAllRemnant(bool bool_12 = false)
	{
		if (RemnantShape != null)
		{
			RemnantShape = null;
		}
		if (RemnantShapes.IsNullOrEmpty())
		{
			return;
		}
		if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
		{
			for (int i = 0; i < RemnantShapes.Count; i++)
			{
				RemnantTool remnantTool_ = RemnantShapes[i];
				UndoRedoRemnantRemove iundoRedoBase_ = new UndoRedoRemnantRemove(remnantTool_, i);
				DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
			}
		}
		RemnantShape = null;
		RemnantShapes = null;
	}

	public void LoadRemnantFromSheetInfo(SheetInfo sheetInfo_0)
	{
		RemnantShape = sheetInfo_0.RemnantTool;
		RemnantShapes = sheetInfo_0.RemnantTools;
		if (RemnantShape != null)
		{
			if (RemnantShapes == null)
			{
				RemnantShapes = new List<RemnantTool>();
			}
			RemnantShapes.Add(RemnantShape);
			RemnantShape = null;
		}
		RemanantMarkingTexts = sheetInfo_0.RemnantTextMarkTools;
	}

	public void CalculateRemnantSheetAreaOld()
	{
		double_0 = -1.0;
		if (RemnantShapes == null || RemnantShapes.Count == 0)
		{
			return;
		}
		List<UsedPortionTool> list = (from usedPortionTool_0 in DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()
			select usedPortionTool_0.Clone() as UsedPortionTool).ToList();
		List<RemnantHelper.Class2260> list2 = RemnantHelper.smethod_19(CanvasRect, GetCamShapes().ToList(), RemnantShapes, list);
		if (list2 == null || list2.Count == 0)
		{
			return;
		}
		List<CloseShapeTool> list3 = new List<CloseShapeTool>();
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		for (int num = 0; num < list2.Count; num++)
		{
			RemnantHelper.Class2260 class2260_0 = list2[num];
			if (class2260_0 == null || class2260_0.List_0 == null)
			{
				continue;
			}
			int int_0;
			for (int_0 = 0; int_0 < class2260_0.List_0.Count; int_0++)
			{
				if (!list3.Exists((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.FamilyId == class2260_0.List_0[int_0].FamilyId))
				{
					list3.Add(class2260_0.List_0[int_0]);
				}
			}
			list4.Add(class2260_0.CloseShapeTool_0);
		}
		double num2 = list3.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetNetArea());
		double num3 = list4.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetNetArea());
		double num4 = num2 + num3;
		double_0 = Math.Round(num3 * 100.0 / num4);
	}

	public void CalculateRemnantSheetArea()
	{
		double_0 = -1.0;
		if (RemnantShapes == null || RemnantShapes.Count == 0)
		{
			return;
		}
		CAMShapeTool cAMShapeTool = RemnantHelper.smethod_36(CanvasRect, Brushes.White);
		if (cAMShapeTool == null)
		{
			return;
		}
		List<UsedPortionTool> list = (from usedPortionTool_0 in DataModel.InformerDrawingObjects.OfType<UsedPortionTool>()
			select usedPortionTool_0.Clone() as UsedPortionTool).ToList();
		if (list != null && list.Count > 0)
		{
			Geometry geometry = cAMShapeTool.CloseShapesGeometry.Clone();
			foreach (UsedPortionTool item in list)
			{
				if (item != null)
				{
					Geometry geometry2 = item.CloseShapesGeometry.Clone();
					if (!geometry2.IsEmpty())
					{
						geometry = Geometry.Combine(geometry, geometry2, GeometryCombineMode.Exclude, Transform.Identity);
					}
				}
			}
			if (!geometry.IsEmpty())
			{
				cAMShapeTool.CloseShapesGeometry = geometry;
			}
		}
		Geometry geometry3 = cAMShapeTool.CloseShapesGeometry.Clone();
		List<CloseShapeTool> list2 = CloseShapeTool.CreateCloseShapeUsingGeometry(geometry3);
		if (list2 == null || list2.Count != 1)
		{
			return;
		}
		List<RemnantHelper.Class2260> list3 = RemnantHelper.smethod_19(CanvasRect, GetCamShapes().ToList(), RemnantShapes, list);
		if (list3 == null || list3.Count == 0)
		{
			return;
		}
		List<CloseShapeTool> list4 = new List<CloseShapeTool>();
		for (int num = 0; num < list3.Count; num++)
		{
			RemnantHelper.Class2260 @class = list3[num];
			if (@class != null && @class.List_0 != null)
			{
				list4.Add(@class.CloseShapeTool_0);
			}
		}
		double num2 = list4.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetNetArea());
		double netArea = list2.First().GetNetArea();
		double_0 = Math.Round(num2 * 100.0 / netArea);
	}

	public void AddTextMark(TextMarkTool textMarkTool_0, bool bool_12 = false)
	{
		if (textMarkTool_0 != null)
		{
			if (RemanantMarkingTexts == null)
			{
				RemanantMarkingTexts = new List<TextMarkTool>();
			}
			RemanantMarkingTexts.Add(textMarkTool_0);
			DataModel.ActiveLayer.IsDirty = true;
			if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
			{
				UnDoRedoTextMarkAdd iundoRedoBase_ = new UnDoRedoTextMarkAdd(textMarkTool_0, RemanantMarkingTexts.IndexOf(textMarkTool_0));
				DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
			}
		}
	}

	public void CreateRemnantMarkingTexts(StockSheetInfo stockSheetInfo_0 = null)
	{
		if (StockSheetId == -1)
		{
			return;
		}
		if (stockSheetInfo_0 == null && StockSheetId != -1)
		{
			stockSheetInfo_0 = StockManager.GetStockSheetInfo();
		}
		if (stockSheetInfo_0 is StockUsedSheetInfo)
		{
			List<RemnantTextMarkInfo> remnantMarkingTexts = (stockSheetInfo_0 as StockUsedSheetInfo).RemnantMarkingTexts;
			if (!remnantMarkingTexts.IsNullOrEmpty())
			{
				TextCommandCAM textCommandCAM = new TextCommandCAM(TextCommand.TextToolsCommandType.VectorTextTool, CommonEnums.TextMarkOperationType.InsertTextMark);
				textCommandCAM.CreateAndAddRemnantTextsToCanvas(this, remnantMarkingTexts);
			}
		}
	}

	public void DeleteTextMarkShape(TextMarkTool textMarkTool_0, bool bool_12 = false)
	{
		if (textMarkTool_0 != null && !RemanantMarkingTexts.IsNullOrEmpty())
		{
			if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
			{
				UnDoRedoTextMarkRemove iundoRedoBase_ = new UnDoRedoTextMarkRemove(textMarkTool_0, RemanantMarkingTexts.IndexOf(textMarkTool_0));
				DataModel.UndoRedoBuffer.AddCommand(iundoRedoBase_);
			}
			RemanantMarkingTexts.Remove(textMarkTool_0);
			DataModel.ActiveLayer.IsDirty = true;
		}
	}

	public void DeleteAllTextMarkShapes(bool bool_12 = false)
	{
		if (RemanantMarkingTexts != null)
		{
			RemanantMarkingTexts = null;
		}
		if (RemanantMarkingTexts.IsNullOrEmpty())
		{
			return;
		}
		if (bool_12 && DataModel.UndoRedoBuffer.CanCapture)
		{
			for (int i = 0; i < RemanantMarkingTexts.Count; i++)
			{
				_ = RemanantMarkingTexts[i];
			}
		}
		RemanantMarkingTexts = null;
	}

	public void RebuildCanvasGeometry()
	{
		CanvasGeometry = null;
		DataModel.AllCanvasLayers.ForEach((ICanvasLayer icanvasLayer_0) =>
		{
			icanvasLayer_0.IsDirty = true;
		});
	}

	public override void SetCursor(CommonEnums.CursorType cursorType)
	{
		SetCursorDx(cursorType);
	}

	public override void SetCursorAndImage()
	{
		if (HideCursorImage != null)
		{
			HideCursorImage();
		}
		CommonEnums.CursorType cursorType = GetCursorType();
		SetCursor(cursorType);
		if (SetCursorImage != null)
		{
			SetCursorImage(cursorType);
		}
	}

	public override CommonEnums.CursorType GetCursorType()
	{
		if (CurrentCommand is MoveCommand)
		{
			if (CurrentCommand is MoveCommand moveCommand)
			{
				if (moveCommand.InRotationMode())
				{
					return CommonEnums.CursorType.Rotate;
				}
				if (moveCommand.CanShowMoveCursor())
				{
					return CommonEnums.CursorType.Move;
				}
			}
			return CommonEnums.CursorType.DefaultArrow;
		}
		if (CurrentCommand is RotateCommand)
		{
			return CommonEnums.CursorType.Rotate;
		}
		return CommonEnums.CursorType.DefaultArrow;
	}

	public override SnapPointData GetSnapPoint(UnitPoint mousePoint)
	{
		bool flag = false;
		List<IDrawObject> list = method_66(mousePoint);
		if (list.IsNullOrEmpty())
		{
			if (!(CurrentCommand is MoveOriginCommand))
			{
				return null;
			}
			if (!(CurrentCommand is MoveOriginCommand moveOriginCommand))
			{
				return null;
			}
			List<CloseShapeTool> sheetCloseShapes = moveOriginCommand.GetSheetCloseShapes();
			if (sheetCloseShapes.IsNullOrEmpty())
			{
				return null;
			}
			list = sheetCloseShapes.Cast<IDrawObject>().ToList();
			flag = true;
		}
		SnapPointSettings snapPointSettings = ConfigurationSettings.SnapPointSettings;
		List<SnapPointData> list2 = new List<SnapPointData>();
		for (int i = 0; i < list.Count; i++)
		{
			IDrawObject drawObject = list[i];
			if (drawObject == null)
			{
				continue;
			}
			CommonEnums.SnapPointMode snapPointMode = GetSnapPointMode(drawObject);
			List<ISnapPoint> list3 = null;
			if (CurrentCommand is RemnantCommand && RemnantShape != null)
			{
				IDrawObject drawObject2 = PolyLineTool.GetLines(RemnantShape.ShapeParam.Points).LastOrDefault();
				if (drawObject2 != null)
				{
					list3 = drawObject.GetSnapPoints(snapPointMode, this, snapPointSettings, mousePoint, drawObject2);
					if (list3.Any((ISnapPoint isnapPoint_2) => isnapPoint_2 is PerpendicularSnapPoint))
					{
						list3.RemoveAll((ISnapPoint isnapPoint_2) => !(isnapPoint_2 is PerpendicularSnapPoint));
					}
				}
			}
			else
			{
				list3 = drawObject.GetSnapPoints(snapPointMode, this, snapPointSettings, mousePoint, null);
			}
			if (list3.IsNullOrEmpty())
			{
				continue;
			}
			for (int num = 0; num < list3.Count; num++)
			{
				ISnapPoint snapPoint = list3[num];
				if (snapPoint != null)
				{
					list2.Add(new SnapPointData
					{
						Mode = snapPointMode,
						SnapPoint = snapPoint
					});
				}
			}
		}
		if (list2.Count == 0)
		{
			return null;
		}
		if (flag && !HasDefaultOriginPoint())
		{
			SnapPointData snapPointData = list2.FirstOrDefault((SnapPointData snapPointData_0) => snapPointData_0.SnapPoint.SnapPoint.EqualsInPrecision4(OriginPoint));
			if (snapPointData != null)
			{
				list2.Remove(snapPointData);
			}
			list2.Insert(0, new SnapPointData
			{
				Mode = CommonEnums.SnapPointMode.Calculative,
				SnapPoint = new OriginSnapPoint(this, OriginPoint)
			});
			if (!list2.Exists((SnapPointData snapPointData_0) => snapPointData_0.SnapPoint.SnapPoint.EqualsInPrecision4(DefaultOriginPoint)))
			{
				list2.Add(new SnapPointData
				{
					Mode = CommonEnums.SnapPointMode.Calculative,
					SnapPoint = new VertextSnapPoint(this, null, DefaultOriginPoint)
				});
			}
		}
		return SnapPointHelper.smethod_7(list2, mousePoint);
	}

	private List<IDrawObject> method_66(UnitPoint unitPoint_1)
	{
		List<CAMShapeTool> list = ShapeFinder.smethod_12(this, unitPoint_1);
		List<CloseShapeTool> list2 = ShapeFinder.smethod_14(list, unitPoint_1);
		return ShapeFinder.smethod_17(this, list2, unitPoint_1);
	}

	public override CommonEnums.SnapPointMode GetSnapPointMode(IDrawObject drawingObject)
	{
		bool isSelected = drawingObject.IsSelected;
		if (CurrentCommand is NoneCommand && isSelected)
		{
			return CommonEnums.SnapPointMode.NonCalculative;
		}
		if (CurrentCommand is SelectCommand && isSelected)
		{
			return CommonEnums.SnapPointMode.NonCalculative;
		}
		return CommonEnums.SnapPointMode.Calculative;
	}

	protected override void SetPreviousCommand(SteelsCAM.CadCam.Command.ICommand newCurrentCommand)
	{
		if (newCurrentCommand != null && newCurrentCommand is UndoRedoCommand && (CurrentCommand is ManualToolPathCommand || CurrentCommand is ManuallyAutoToolPathForPartCommand || CurrentCommand is RepeatLeadOnIdenticalPartsCommand || CurrentCommand is MoveLeadCommand || CurrentCommand is DeleteLeadCommand || CurrentCommand is ModifyLeadOnCanvasCommand || CurrentCommand is ConnectPartsManuallyCommand || CurrentCommand is DeletePartConnectionCommand || CurrentCommand is CommonCutBySelectionCommand || CurrentCommand is ManualLoopCommand || CurrentCommand is DeleteLoopCommand || CurrentCommand is MicroJointCommand || CurrentCommand is DeleteMicroJointCommand || CurrentCommand is DimensionCommand))
		{
			PreviousCommand = CurrentCommand;
		}
	}

	public override void SetCurrentCommandFromPreviousCommand()
	{
		if (PreviousCommand != null)
		{
			CurrentCommand = PreviousCommand;
			PreviousCommand = null;
		}
	}

	[CompilerGenerated]
	private static bool smethod_23(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.CAMShape;
	}

	[CompilerGenerated]
	private static bool smethod_24(IDrawObject idrawObject_0)
	{
		return ((CAMShapeTool)idrawObject_0).OffsettedPart != null;
	}

	[CompilerGenerated]
	private static CloseShapeTool smethod_25(IDrawObject idrawObject_0)
	{
		return ((CAMShapeTool)idrawObject_0).OffsettedPart;
	}

	[CompilerGenerated]
	private static bool smethod_26(IDrawObject idrawObject_0)
	{
		return idrawObject_0.ObjectType == CommonEnums.eShape.ClosedShape;
	}

	[CompilerGenerated]
	private static bool smethod_27(CloseShapeTool closeShapeTool_0)
	{
		return !closeShapeTool_0.IsOuterShape;
	}

	[CompilerGenerated]
	private static double smethod_28(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.BoundingArea;
	}

	[CompilerGenerated]
	private static bool smethod_29(IDrawObject idrawObject_0)
	{
		return ((CAMShapeTool)idrawObject_0).HasHoles;
	}

	[CompilerGenerated]
	private static double smethod_30(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.CurrentLocation.X;
	}

	[CompilerGenerated]
	private static int smethod_31(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.ShapeIndex;
	}

	[CompilerGenerated]
	private void method_67()
	{
		ActivePartsCollection.Clear();
		foreach (IPartInfo item in PartsCollection)
		{
			if (item.IsVisible)
			{
				ActivePartsCollection.Add(item);
			}
		}
	}

	[CompilerGenerated]
	private static bool smethod_32(IDrawObject idrawObject_0)
	{
		return ((CAMShapeTool)idrawObject_0).HasHoles;
	}

	[CompilerGenerated]
	private static bool smethod_33(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsCopyAsArrayObject;
	}

	[CompilerGenerated]
	private static string smethod_34(CAMShapeTool camshapeTool_0)
	{
		return camshapeTool_0.Data as string;
	}

	[CompilerGenerated]
	private static string smethod_35(string string_5)
	{
		return string_5;
	}

	[CompilerGenerated]
	private static UsedPortionTool smethod_36(UsedPortionTool usedPortionTool_0)
	{
		return usedPortionTool_0.Clone() as UsedPortionTool;
	}

	[CompilerGenerated]
	private static double smethod_37(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.GetNetArea();
	}

	[CompilerGenerated]
	private static double smethod_38(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.GetNetArea();
	}

	[CompilerGenerated]
	private static UsedPortionTool smethod_39(UsedPortionTool usedPortionTool_0)
	{
		return usedPortionTool_0.Clone() as UsedPortionTool;
	}

	[CompilerGenerated]
	private static double smethod_40(CloseShapeTool closeShapeTool_0)
	{
		return closeShapeTool_0.GetNetArea();
	}

	[CompilerGenerated]
	private static void smethod_41(ICanvasLayer icanvasLayer_0)
	{
		icanvasLayer_0.IsDirty = true;
	}

	[CompilerGenerated]
	private static bool smethod_42(ISnapPoint isnapPoint_2)
	{
		return isnapPoint_2 is PerpendicularSnapPoint;
	}

	[CompilerGenerated]
	private static bool smethod_43(ISnapPoint isnapPoint_2)
	{
		return !(isnapPoint_2 is PerpendicularSnapPoint);
	}

	[CompilerGenerated]
	private bool method_68(SnapPointData snapPointData_0)
	{
		return snapPointData_0.SnapPoint.SnapPoint.EqualsInPrecision4(OriginPoint);
	}

	[CompilerGenerated]
	private bool method_69(SnapPointData snapPointData_0)
	{
		return snapPointData_0.SnapPoint.SnapPoint.EqualsInPrecision4(DefaultOriginPoint);
	}
}
                    