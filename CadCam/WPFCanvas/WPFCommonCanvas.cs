using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ExceptionHandling;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCustomControlsLib.RulerControl;
using SteelsCAM.CadCam.WPFCustomControlsLib.ZoomControl;
using SteelsCAM.CadCam.WPFDrawingHelperForms;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;
using SteelsCAM.CommonResources;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.WPFCanvas;

public abstract class WPFCommonCanvas : FrameworkElement, ICanvas
{
	public delegate void MouseLeftButtonUpCallBackDelegate();

	public delegate void DelegateShowCursorImage(CommonEnums.eApplicationMode eApplicationMode_0, System.Windows.Point point_0, string string_0 = "");

	public delegate void DelegateHideCursorImage();

	public delegate void DelegateSetCursorImage(CommonEnums.CursorType cursorType_0);

	public delegate void DelegateHideCursorToolTip();

	public delegate void DelegateSetDrawingInputControl(CommonEnums.eShape eShape_0, CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0);

	public delegate void DelegateSetOtherInputControl(CommonEnums.eCommandType eCommandType_0, CommandEnums.CommandStatusExtended commandStatusExtended_0);

	public delegate UcDrawingInputControlBase DelegateGetDrawingInputControl();

	public delegate void DelegateShowDrawingInputControl(System.Windows.Point point_0);

	public delegate void DelegateHideDrawingInputControl();

	public delegate void DelOnKeyDown(System.Windows.Input.KeyEventArgs keyEventArgs_0);

	public delegate void DelOnMouseWhell(System.Windows.Input.MouseEventArgs mouseEventArgs_0);

	public class ObjectForCorrectContour
	{
		public IDrawObject Shape;

		public UnitPoint StartPoint = UnitPoint.Empty;

		public UnitPoint EndPoint = UnitPoint.Empty;

		public UnitPoint Point = UnitPoint.Empty;

		public bool ChangeStartPoint;
	}

	public class MeetShapesPair
	{
		public ObjectForCorrectContour First;

		public ObjectForCorrectContour Second;
	}

	[CompilerGenerated]
	private sealed class Class2287
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return ((CAMShapeTool)idrawObject_1).GroupId == ((CAMShapeTool)idrawObject_0).GroupId;
		}
	}

	[CompilerGenerated]
	private sealed class Class2288
	{
		public DimensionToolV7 dimensionToolV7_0;

		public bool method_0(DimensionToolV7 dimensionToolV7_1)
		{
			return dimensionToolV7_1 == dimensionToolV7_0;
		}

		public bool method_1(IDrawObject idrawObject_0)
		{
			return idrawObject_0 == dimensionToolV7_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2289
	{
		public UnitPoint unitPoint_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			idrawObject_0.Move(unitPoint_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2290
	{
		private sealed class Class2291
		{
			public Class2290 class2290_0;

			public CAMShapeTool camshapeTool_0;

			public bool method_0(CAMShapeTool camshapeTool_1)
			{
				return camshapeTool_1 == camshapeTool_0;
			}
		}

		private sealed class Class2292
		{
			public Class2290 class2290_0;

			public IDrawObject idrawObject_0;

			public bool method_0(CAMShapeTool camshapeTool_0)
			{
				return camshapeTool_0 == idrawObject_0;
			}
		}

		public CAMShapeTool camshapeTool_0;

		public List<CAMShapeTool> list_0;

		public bool method_0(CAMShapeTool camshapeTool_1)
		{
			return camshapeTool_1.CommoncutGroupId == camshapeTool_0.CommoncutGroupId;
		}

		public bool method_1(CAMShapeTool camshapeTool_1)
		{
			return list_0.Any((CAMShapeTool cAMShapeTool) => cAMShapeTool == camshapeTool_1);
		}

		public bool method_2(IDrawObject idrawObject_0)
		{
			return list_0.Any((CAMShapeTool camshapeTool_0) => camshapeTool_0 == idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class2293
	{
		public DimensionToolV7 dimensionToolV7_0;

		public bool method_0(DimensionToolV7 dimensionToolV7_1)
		{
			return dimensionToolV7_1 == dimensionToolV7_0;
		}
	}

	[CompilerGenerated]
	private sealed class Class2294
	{
		public bool bool_0;

		public Window window_0;

		public void method_0()
		{
			if (bool_0)
			{
				if (window_0 != null)
				{
					Common.ShowMessage(window_0, CommonFunction.GetUIMessage("TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				else
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			else if (window_0 != null)
			{
				Common.ShowMessage(window_0, CommonFunction.GetUIMessage("BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			else
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class2295
	{
		public DimensionToolV7 dimensionToolV7_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return idrawObject_0 == dimensionToolV7_0;
		}
	}

	public static readonly DependencyProperty DirectXCanvasProperty = DependencyProperty.Register("DirectXCanvas", typeof(WPFCanvasDirect2D), typeof(WPFCommonCanvas));

	public static readonly DependencyProperty CurrentApplicationModeProperty = DependencyProperty.Register("CurrentApplicationMode", typeof(CommonEnums.eApplicationMode), typeof(WPFCommonCanvas));

	private static readonly DependencyProperty dependencyProperty_0 = DependencyProperty.Register("CuttingSequence", typeof(BevelCuttingSequence), typeof(WPFCamCanvas));

	private MouseLeftButtonUpCallBackDelegate mouseLeftButtonUpCallBackDelegate_0;

	public static readonly DependencyProperty OriginPointProperty = DependencyProperty.Register("OriginPoint", typeof(UnitPoint), typeof(WPFCommonCanvas), new FrameworkPropertyMetadata(new UnitPoint(0.0, 0.0), FrameworkPropertyMetadataOptions.AffectsRender));

	public DelegateShowCursorImage ShowCursorImage;

	public DelegateHideCursorImage HideCursorImage;

	public DelegateSetCursorImage SetCursorImage;

	public DelegateHideCursorToolTip HideCursorToolTip;

	public DelegateSetDrawingInputControl SetDrawingInputControl;

	public DelegateSetOtherInputControl SetOtherInputControl;

	public DelegateGetDrawingInputControl GetDrawingInputControl;

	public DelegateShowDrawingInputControl ShowDrawingInputControl;

	public DelegateHideDrawingInputControl HideDrawingInputControl;

	private SteelsCAM.CadCam.Command.ICommand icommand_0;

	private string string_0;

	private SteelsCAM.CadCam.Command.ICommand icommand_1;

	private string string_1;

	private bool bool_0;

	private bool bool_1;

	private DataModel dataModel_0;

	private string string_2 = "DEFAULT_FILE_NAME";

	private bool bool_2 = true;

	private bool bool_3;

	private ISnapPoint isnapPoint_0;

	private Dictionary<Keys, Type> dictionary_0 = new Dictionary<Keys, Type>();

	private ResourceManager resourceManager_0 = Property.ResourceManager;

	private bool bool_4 = true;

	protected CommonEnums.eCommandType MCommandType;

	protected SteelsCAM.DrawingGeometry.PointF MMouseDownPoint;

	protected IDrawObject MNewDrawingObject;

	protected IDrawObject currentBevelCamShape;

	protected SteelsCAM.DrawingGeometry.RectangleF MViewRect;

	protected CursorCollection MCursors = new CursorCollection();

	protected FrmInputDialog MFormInputDialog;

	public UnitPoint LastSnapPoint = UnitPoint.Empty;

	public CommonEnums.eShape MCurrentShape;

	public WPFCommandHelper MCommandHelper;

	public PropertyGrid MPropertyGrid;

	public CoOrdinateHelper MCoOrdinateSystem;

	public object mOther1;

	public System.Windows.Size MCanvasSize = new System.Windows.Size(0.0, 0.0);

	public DelOnKeyDown CallKeyDown;

	public DelOnMouseWhell CallMouseWhell;

	public Configuration ObjConfiguration = Configuration.GetConfigurationCloned();

	public SelectionRectangle MSelectionRectangle;

	public ISnapPoint SnapPoint;

	public ResourceManager objResourceManager = CustomResourceManager.CResourceManager();

	public ResourceManager objStatusBarMessagesResourceManager = CustomResourceManager.StatusBarMessagesResourceManager();

	public CultureInfo CurrentUICulture = Thread.CurrentThread.CurrentUICulture;

	internal CanvasOperationArgs canvasOperationArgs_0;

	private EventHandler eventHandler_0;

	private EventHandler eventHandler_1;

	private EventHandler eventHandler_2;

	[CompilerGenerated]
	private Dictionary<CommonEnums.SnapPointType, System.Windows.Media.Geometry> dictionary_1;

	[CompilerGenerated]
	private System.Windows.Input.Cursor cursor_0;

	[CompilerGenerated]
	private UnitPoint unitPoint_0;

	[CompilerGenerated]
	private bool bool_5;

	[CompilerGenerated]
	private ISnapPoint isnapPoint_1;

	[CompilerGenerated]
	private CommonEnums.eOperationStatus eOperationStatus_0;

	[CompilerGenerated]
	private string string_3;

	[CompilerGenerated]
	private SteelsCAM.DrawingGeometry.RectangleF rectangleF_0;

	[CompilerGenerated]
	private CancellationToken cancellationToken_0;

	[CompilerGenerated]
	private SteelsCAM.DrawingGeometry.RectangleF rectangleF_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	[CompilerGenerated]
	private static Func<IDrawObject, ObjectForCorrectContour> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, string> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_3;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_0;

	[CompilerGenerated]
	private static Predicate<IDrawObject> predicate_1;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_5;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_6;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_7;

	[CompilerGenerated]
	private static Func<CommonEnums.CanvasLayers, bool> func_8;

	[CompilerGenerated]
	private static Func<CommonEnums.CanvasLayers, bool> func_9;

	public abstract CommonEnums.CanvasType Type { get; }

	public WPFCanvasDirect2D DirectXCanvas
	{
		get
		{
			return (WPFCanvasDirect2D)GetValue(DirectXCanvasProperty);
		}
		set
		{
			SetValue(DirectXCanvasProperty, value);
		}
	}

	public CommonEnums.eApplicationMode CurrentApplicationMode
	{
		get
		{
			return (CommonEnums.eApplicationMode)GetValue(CurrentApplicationModeProperty);
		}
		set
		{
			SetValue(CurrentApplicationModeProperty, value);
		}
	}

	public BevelCuttingSequence CuttingSequence
	{
		get
		{
			return (BevelCuttingSequence)GetValue(dependencyProperty_0);
		}
		set
		{
			SetValue(dependencyProperty_0, value);
		}
	}

	public UnitPoint DefaultOriginPoint => new UnitPoint(0.0, 0.0);

	public UnitPoint OriginPoint
	{
		get
		{
			return (UnitPoint)Dispatcher.Invoke(() => GetValue(OriginPointProperty));
		}
		set
		{
			SetValue(OriginPointProperty, value);
			if (DirectXCanvas != null)
			{
				DirectXCanvas.SheetOriginPointOffset = value;
			}
		}
	}

	private Dictionary<CommonEnums.SnapPointType, System.Windows.Media.Geometry> _SnapPointGeometries
	{
		[CompilerGenerated]
		get
		{
			return dictionary_1;
		}
		[CompilerGenerated]
		set
		{
			dictionary_1 = value;
		}
	}

	private System.Windows.Input.Cursor _HourGlassCursor
	{
		[CompilerGenerated]
		get
		{
			return cursor_0;
		}
		[CompilerGenerated]
		set
		{
			cursor_0 = value;
		}
	}

	public SteelsCAM.CadCam.Command.ICommand PreviousCommand
	{
		get
		{
			return icommand_0;
		}
		protected set
		{
			icommand_0 = value;
		}
	}

	public string PreviousCommandPostfixKey
	{
		get
		{
			return string_0;
		}
		protected set
		{
			string_0 = value;
		}
	}

	public SteelsCAM.CadCam.Command.ICommand CurrentCommand
	{
		get
		{
			return icommand_1 ?? (icommand_1 = new NoneCommand
			{
				CurrentCanvas = this,
				CurrentOperationStatus = CommandEnums.CommandStatus.None
			});
		}
		set
		{
			icommand_1 = value;
		}
	}

	public string CurrentCommandPostfixKey
	{
		get
		{
			return string_1;
		}
		protected set
		{
			string_1 = value;
		}
	}

	public UnitPoint MousePoint
	{
		[CompilerGenerated]
		get
		{
			return unitPoint_0;
		}
		[CompilerGenerated]
		set
		{
			unitPoint_0 = value;
		}
	}

	public bool CanRotateWithInterval
	{
		get
		{
			return bool_0;
		}
		set
		{
			bool_0 = value;
		}
	}

	public bool CanDrawStraight
	{
		get
		{
			return bool_1;
		}
		set
		{
			bool_1 = value;
		}
	}

	public IDrawObject NewDrawingObject
	{
		get
		{
			return MNewDrawingObject;
		}
		set
		{
			MNewDrawingObject = value;
		}
	}

	public IDrawObject CurrentBevelCamShape
	{
		get
		{
			return currentBevelCamShape;
		}
		set
		{
			currentBevelCamShape = value;
		}
	}

	public CommonEnums.eShape CurrentShape
	{
		get
		{
			return MCurrentShape;
		}
		set
		{
			MCurrentShape = value;
		}
	}

	public bool IsAnySnapPointActive
	{
		[CompilerGenerated]
		get
		{
			return bool_5;
		}
		[CompilerGenerated]
		private set
		{
			bool_5 = value;
		}
	}

	public ISnapPoint SuggestedSnapPoint
	{
		[CompilerGenerated]
		get
		{
			return isnapPoint_1;
		}
		[CompilerGenerated]
		set
		{
			isnapPoint_1 = value;
		}
	}

	public SelectionRectangle SelectionRectangle
	{
		get
		{
			return MSelectionRectangle;
		}
		set
		{
			MSelectionRectangle = value;
		}
	}

	public CommonEnums.eOperationStatus CurrentOperationStatus
	{
		[CompilerGenerated]
		get
		{
			return eOperationStatus_0;
		}
		[CompilerGenerated]
		set
		{
			eOperationStatus_0 = value;
		}
	}

	public CoOrdinateHelper CoOrdinateSys => MCoOrdinateSystem;

	public Action<string> OperationStatus { get; set; }

	public string FileName
	{
		get
		{
			return string_2;
		}
		set
		{
			string_2 = value;
		}
	}

	public IModel DataModel => dataModel_0;

	public CommonEnums.eCommandType CommandType => MCommandType;

	public object Other1
	{
		get
		{
			return mOther1;
		}
		set
		{
			mOther1 = value;
		}
	}

	public bool IsDirty
	{
		get
		{
			return bool_2;
		}
		set
		{
			bool_2 = value;
		}
	}

	public Configuration ConfigurationSettings => ObjConfiguration;

	public SteelsCAM.DrawingGeometry.PointF MouseDownPoint => MMouseDownPoint;

	public bool IsInDesignMode => DesignerProperties.GetIsInDesignMode(this);

	public SteelsCAM.DrawingGeometry.RectangleF CanvasRect => new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, MCanvasSize.Width, MCanvasSize.Height);

	public string NestingGroupId
	{
		[CompilerGenerated]
		get
		{
			return string_3;
		}
		[CompilerGenerated]
		set
		{
			string_3 = value;
		}
	}

	public SteelsCAM.DrawingGeometry.RectangleF ViewPort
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

	public CancellationToken CancellationToken
	{
		[CompilerGenerated]
		get
		{
			return cancellationToken_0;
		}
		[CompilerGenerated]
		set
		{
			cancellationToken_0 = value;
		}
	}

	public SteelsCAM.DrawingGeometry.RectangleF CanvasRectangle
	{
		[CompilerGenerated]
		get
		{
			return rectangleF_1;
		}
		[CompilerGenerated]
		set
		{
			rectangleF_1 = value;
		}
	}

	public event MouseLeftButtonUpCallBackDelegate HandleMouseLeftButtonUpCallBack
	{
		add
		{
			MouseLeftButtonUpCallBackDelegate mouseLeftButtonUpCallBackDelegate = mouseLeftButtonUpCallBackDelegate_0;
			MouseLeftButtonUpCallBackDelegate mouseLeftButtonUpCallBackDelegate2;
			do
			{
				mouseLeftButtonUpCallBackDelegate2 = mouseLeftButtonUpCallBackDelegate;
				MouseLeftButtonUpCallBackDelegate value2 = (MouseLeftButtonUpCallBackDelegate)Delegate.Combine(mouseLeftButtonUpCallBackDelegate2, value);
				mouseLeftButtonUpCallBackDelegate = Interlocked.CompareExchange(ref mouseLeftButtonUpCallBackDelegate_0, value2, mouseLeftButtonUpCallBackDelegate2);
			}
			while ((object)mouseLeftButtonUpCallBackDelegate != mouseLeftButtonUpCallBackDelegate2);
		}
		remove
		{
			MouseLeftButtonUpCallBackDelegate mouseLeftButtonUpCallBackDelegate = mouseLeftButtonUpCallBackDelegate_0;
			MouseLeftButtonUpCallBackDelegate mouseLeftButtonUpCallBackDelegate2;
			do
			{
				mouseLeftButtonUpCallBackDelegate2 = mouseLeftButtonUpCallBackDelegate;
				MouseLeftButtonUpCallBackDelegate value2 = (MouseLeftButtonUpCallBackDelegate)Delegate.Remove(mouseLeftButtonUpCallBackDelegate2, value);
				mouseLeftButtonUpCallBackDelegate = Interlocked.CompareExchange(ref mouseLeftButtonUpCallBackDelegate_0, value2, mouseLeftButtonUpCallBackDelegate2);
			}
			while ((object)mouseLeftButtonUpCallBackDelegate != mouseLeftButtonUpCallBackDelegate2);
		}
	}

	public event EventHandler OnManualNestingPartRemoved
	{
		add
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_0, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler OnCanvasInvalidated
	{
		add
		{
			EventHandler eventHandler = eventHandler_1;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_1;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_1, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler OnCanvasPositionChanged
	{
		add
		{
			EventHandler eventHandler = eventHandler_2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		remove
		{
			EventHandler eventHandler = eventHandler_2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref eventHandler_2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	private bool method_0(SteelsCAM.CadCam.Command.ICommand icommand_2)
	{
		if ((icommand_2 is MoveCommand || icommand_2 is DeleteCommand || icommand_2 is CopyAsArrayByOptionCadCommand || icommand_2 is CopyAsArrayCadCommand || icommand_2 is CopyAsArrayCommand || icommand_2 is MirrorCadCommand || icommand_2 is MirrorCommand || icommand_2 is RotateCadCommand || icommand_2 is RotateCommand || icommand_2 is OffsetCadCommand || icommand_2 is ScaleCommand || icommand_2 is ExplodeCommand || icommand_2 is MarkCommand || icommand_2 is OpenShapeCommand || icommand_2 is CorrectContourCommand || icommand_2 is ConnectPartsAutomaticallyCommand || icommand_2 is DeletePartConnectionAllCommand || icommand_2 is CommonCutCommand || icommand_2 is AutoCommonCutPartCuttingCommand || icommand_2 is AutoLoopCommand || icommand_2 is DeleteLoopAllCommand || icommand_2 is DeleteMicroJointAllCommand || icommand_2 is MakePartGroupCommand || icommand_2 is CommonCutLeadPatternRemoveCommand) && DataModel.SelectedCount == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			CurrentCommand.Cancel();
			SetCommand(new NoneCommand());
			return false;
		}
		return true;
	}

	protected virtual void SetPreviousCommand(SteelsCAM.CadCam.Command.ICommand newCurrentCommand)
	{
	}

	public void SetCurrentCommandPostfixResourceKey(string string_4)
	{
		CurrentCommandPostfixKey = string_4;
	}

	public virtual void SetCurrentCommandFromPreviousCommand()
	{
	}

	public void RemoveUnnecessaryInformerLayerObjects()
	{
		if (!(this is WPFCadCanvas))
		{
			if (!(CurrentCommand is CommonCutLeadPatternSelectionCommand))
			{
				GuideTool.RemoveGuideFromCanvas(this, CommonEnums.eShape.CommonCutLeadGuide);
			}
			if (!(CurrentCommand is CommonCutBySelectionCommand))
			{
				GuideTool.RemoveGuideFromCanvas(this, CommonEnums.eShape.CommonCutGuide);
			}
		}
	}

	public WPFCommonCanvas()
	{
		CallKeyDown = OnKeyDown;
		CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
		string_2 = GetUIMessage("DEFAULT_FILE_NAME");
		MCoOrdinateSystem = new CoOrdinateHelper(this);
		_SnapPointGeometries = SnapPointHelper.smethod_1();
		Loaded += (_, _) => AppTheme.Changed += InvalidateTheme;
		Unloaded += (_, _) => AppTheme.Changed -= InvalidateTheme;
	}

	private void InvalidateTheme(object sender, EventArgs e)
	{
		if (Dispatcher.CheckAccess())
		{
			InvalidateVisual();
		}
		else
		{
			Dispatcher.BeginInvoke(new Action(InvalidateVisual));
		}
	}

	public System.Windows.Media.Geometry GetSnapPointGeometry(CommonEnums.SnapPointType snapPointType_0)
	{
		if (_SnapPointGeometries == null)
		{
			return System.Windows.Media.Geometry.Empty;
		}
		if (_SnapPointGeometries.ContainsKey(snapPointType_0))
		{
			return _SnapPointGeometries[snapPointType_0].Clone();
		}
		return System.Windows.Media.Geometry.Empty;
	}

	public int CommandTypeToIgnore()
	{
		return 0;
	}

	public virtual SteelsCAM.CadCam.Command.ICommand GetCurrentCommand()
	{
		return null;
	}

	private void method_1()
	{
		dataModel_0 = new DataModel();
		method_2(CommonEnums.eCommandType.Draw, CommonEnums.eShape.Line);
		method_3();
		MCommandHelper = new WPFCommandHelper(this);
	}

	private void method_2(CommonEnums.eCommandType eCommandType_0, CommonEnums.eShape eShape_0)
	{
		SetCommand(CommonEnums.eCommandType.Draw);
		MCurrentShape = CommonEnums.eShape.Line;
	}

	private void method_3()
	{
		method_4();
	}

	private void method_4()
	{
	}

	public void SetStatusBarMessage(string string_4)
	{
		Dispatcher.EnsureUIThread(() =>
		{
			if (OperationStatus != null && string_4 != null)
			{
				string_4 = ((string_4 == "IDLE_MODE") ? string.Empty : string_4);
				OperationStatus(string_4.Trim());
			}
		});
	}

	public void SetStatusBarMessage(string string_4, string string_5)
	{
		string_5 = ((string_5 == "IDLE_MODE") ? string.Empty : string_5);
		if (this is WPFCamCanvas)
		{
			WPFCamCanvas wPFCamCanvas = this as WPFCamCanvas;
			if (wPFCamCanvas.RemnantShape != null || !wPFCamCanvas.RemnantShapes.IsNullOrEmpty())
			{
				double remnantSheetArea = (this as WPFCamCanvas).RemnantSheetArea;
				if (remnantSheetArea != -1.0)
				{
					string text = string.Format("{0}: {1}%", GetStatusBarMessage("REMNANT_SHEET_AREA"), remnantSheetArea);
					if (!string.IsNullOrEmpty(text))
					{
						if (string.IsNullOrEmpty(string_5.Trim()))
						{
							string_5 = text;
						}
						else
						{
							string_5 = $"{string_5} | {text}";
						}
					}
				}
			}
		}
		Dispatcher.EnsureUIThread(() =>
		{
			if (OperationStatus != null)
			{
				string_4 = string.Empty;
				string_5 = ((!string.IsNullOrEmpty(string_4)) ? $"{string_4} : {string_5}" : string_5);
				if (string_5 == null)
				{
					string_5 = string.Empty;
				}
				OperationStatus(string_5.Trim());
			}
		});
	}

	public void ClearStatusBarMessage()
	{
		Dispatcher.EnsureUIThread(() =>
		{
			OperationStatus?.Invoke(string.Empty);
		});
	}

	public void SetDrawingShape(CommonEnums.eShape eShape_0)
	{
		method_15();
		MNewDrawingObject = null;
		if (eShape_0 == CommonEnums.eShape.Polygon)
		{
			PolygonSides polygonSides = new PolygonSides();
			polygonSides.Sides = 6;
			PolygonSides polygonSides2 = polygonSides;
			Other1 = polygonSides2.Sides;
		}
		if (eShape_0 == CommonEnums.eShape.Text)
		{
			TextString selectedObject = new TextString();
			MFormInputDialog = new FrmInputDialog
			{
				PropInputDialog = 
				{
					SelectedObject = selectedObject
				}
			};
			MFormInputDialog.ShowDialog();
			if (!MFormInputDialog.IsOkClicked)
			{
				SetCommand(CommonEnums.eCommandType.Select);
				CurrentCommand = new NoneCommand();
				return;
			}
			selectedObject = (TextString)MFormInputDialog.PropInputDialog.SelectedObject;
			Other1 = selectedObject.Text;
			if (string.IsNullOrEmpty(selectedObject.Text))
			{
				SetCommand(CommonEnums.eCommandType.Select);
				CurrentCommand = new NoneCommand();
				return;
			}
		}
		if (MCurrentShape != eShape_0 || MCommandType != CommonEnums.eCommandType.Draw)
		{
			MCurrentShape = eShape_0;
			MNewDrawingObject = null;
			DataModel.RemoveSelectedObjects();
			DoInvalidate();
			SetCommand(CommonEnums.eCommandType.Draw);
		}
	}

	public void SetCommand(CommonEnums.eCommandType eCommandType_0)
	{
		method_15();
		method_7(eCommandType_0);
		if (((uint)CommandTypeToIgnore() & (uint)eCommandType_0) == (uint)eCommandType_0)
		{
			MCommandType = CommonEnums.eCommandType.None;
			method_4();
			return;
		}
		if (MCommandHelper != null)
		{
			MCommandHelper.HandleCancelMove();
		}
		if (eCommandType_0 != CommonEnums.eCommandType.Draw && eCommandType_0 != CommonEnums.eCommandType.Select && eCommandType_0 != CommonEnums.eCommandType.HorizontalDimension && eCommandType_0 != CommonEnums.eCommandType.VerticalDimension && eCommandType_0 != CommonEnums.eCommandType.DiagonalDimension && eCommandType_0 != CommonEnums.eCommandType.EditNode && eCommandType_0 != CommonEnums.eCommandType.AngularDimension && eCommandType_0 != CommonEnums.eCommandType.DiameterDimension && eCommandType_0 != CommonEnums.eCommandType.Trim && eCommandType_0 != CommonEnums.eCommandType.Offset && eCommandType_0 != CommonEnums.eCommandType.MeetLines && eCommandType_0 != CommonEnums.eCommandType.LineToArc && eCommandType_0 != CommonEnums.eCommandType.ZoomWindow && eCommandType_0 != CommonEnums.eCommandType.Edit && eCommandType_0 != CommonEnums.eCommandType.CorrectContours && eCommandType_0 != CommonEnums.eCommandType.DrawRemnant && eCommandType_0 != CommonEnums.eCommandType.DeleteLeadAndAutoGenerate && eCommandType_0 != CommonEnums.eCommandType.ManualCuttingOrder && eCommandType_0 != CommonEnums.eCommandType.ManualNesting && eCommandType_0 != CommonEnums.eCommandType.GroupObjects && eCommandType_0 != CommonEnums.eCommandType.ManualCuttingRepeatOnIdenticalParts && !method_16())
		{
			Common.ShowMessage(GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			SetCommand(CommonEnums.eCommandType.Select);
			method_4();
			return;
		}
		if (eCommandType_0 == CommonEnums.eCommandType.Select)
		{
			ClearSnapPoint();
		}
		MCommandType = eCommandType_0;
		method_4();
		MNewDrawingObject = null;
		DoInvalidate();
	}

	public void SetCommand(SteelsCAM.CadCam.Command.ICommand icommand_2)
	{
		method_6(icommand_2);
		if (!method_0(icommand_2))
		{
			return;
		}
		bool flag = CurrentCommand is DrawCommand;
		SetPreviousCommand(icommand_2);
		if (DataModel != null)
		{
			if (DataModel.UndoRedoBuffer.IsCommandBunchStarted)
			{
				DataModel.UndoRedoBuffer.FlushCommandBunch();
			}
			if (this is WPFCamCanvas)
			{
				if (icommand_2 is NoneCommand || icommand_2 is SelectCommand)
				{
					DataModel.BackgroundLayer.DeleteAll();
					DataModel.TemporaryLayer.DeleteAll();
				}
				if (CurrentCommand is CopyAsArrayCommand)
				{
					CurrentCommand.Cancel();
				}
			}
		}
		MCommandHelper.Reset();
		icommand_2.CurrentCanvas = this;
		if (icommand_2.CanExecute())
		{
			CurrentCommand = icommand_2;
			NewDrawingObject = null;
			method_15();
			ClearSnapPoint();
			method_4();
			MNewDrawingObject = null;
			if (this is WPFCamCanvas)
			{
				(this as WPFCamCanvas).SelectedPanel?.SetStaticSheetImage();
			}
			if (!flag || !(CurrentCommand is DrawCommand))
			{
				TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(this);
			}
			SetCursorAndImage();
			RemoveUnnecessaryInformerLayerObjects();
		}
	}

	private void method_6(SteelsCAM.CadCam.Command.ICommand icommand_2)
	{
		if (this is WPFCamCanvas && !(icommand_2 is BevelCommand) && !(icommand_2 is DeleteBevelCommand))
		{
			if ((this as WPFCamCanvas).IsBevelEdgeSelectionModeOn)
			{
				(this as WPFCamCanvas).IsBevelEdgeSelectionModeOn = false;
			}
			CurrentBevelCamShape = null;
		}
	}

	private void method_7(CommonEnums.eCommandType eCommandType_0)
	{
		if (this is WPFCamCanvas && eCommandType_0 != CommonEnums.eCommandType.Bevel && eCommandType_0 != CommonEnums.eCommandType.DeleteBevel && (this as WPFCamCanvas).IsBevelEdgeSelectionModeOn)
		{
			(this as WPFCamCanvas).IsBevelEdgeSelectionModeOn = false;
		}
	}

	public void SetCurrentOperationStatus(CommandEnums.CommandStatus commandStatus_0)
	{
		SetStatusBarMessage(" ");
		switch (commandStatus_0)
		{
		case CommandEnums.CommandStatus.None:
			SetStatusBarMessage(" ");
			break;
		case CommandEnums.CommandStatus.MeetLinesStarted:
			SetStatusBarMessage(GetUIMessage("MeetLinesSelectFirstLine"));
			break;
		case CommandEnums.CommandStatus.MeetLinesSelectLine1:
			SetStatusBarMessage(GetUIMessage("MeetLinesSelectFirstLine"));
			break;
		case CommandEnums.CommandStatus.MeetLinesSelectLine2:
			SetStatusBarMessage(GetUIMessage("MeetLinesSelectSecondLine"));
			break;
		case CommandEnums.CommandStatus.TrimExtendStarted:
			SetStatusBarMessage(GetUIMessage("TrimExtendSelectObjects"));
			break;
		case CommandEnums.CommandStatus.TrimExtendSelectObjects:
			SetStatusBarMessage(GetUIMessage("TrimExtendSelectObjects"));
			break;
		case CommandEnums.CommandStatus.TrimExtendSelectTrimToLine:
			SetStatusBarMessage(GetUIMessage("TrimExtendSelectTrimToLine"));
			break;
		case CommandEnums.CommandStatus.LineToArcStarted:
		case CommandEnums.CommandStatus.LineToArcSelectObjects:
			SetStatusBarMessage(GetUIMessage("LineToArcSelectObjects"));
			break;
		case CommandEnums.CommandStatus.DimensionPoint1:
			SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_FIRST_POINT"));
			break;
		case CommandEnums.CommandStatus.DimensionPoint2:
			SetStatusBarMessage(string.Format(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SELECT_SECOND_POINT"), ((MeasureDimensionOperationEventArgs)canvasOperationArgs_0).Data.Point1));
			break;
		case CommandEnums.CommandStatus.DimensionCalculate:
		{
			MeasureDimensionOperationEventArgs e2 = (MeasureDimensionOperationEventArgs)canvasOperationArgs_0;
			switch (e2.Data.DimensionType)
			{
			case CommonEnums.DimensionType.Horizontal:
			case CommonEnums.DimensionType.Vertical:
			case CommonEnums.DimensionType.Align:
				SetStatusBarMessage(string.Format(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SECOND_POINT") + ": {1}", e2.Data.Point1, e2.Data.Point2));
				break;
			case CommonEnums.DimensionType.Diagonal:
				break;
			}
			break;
		}
		case CommandEnums.CommandStatus.ManualCuttingOrder:
			SetStatusBarMessage(GetUIMessage("ManualCuttingOrder"));
			break;
		case CommandEnums.CommandStatus.OffsetStarted:
		case CommandEnums.CommandStatus.OffsetSelectObjects:
			SetStatusBarMessage(GetUIMessage("OffsetSelectObjects"));
			break;
		case CommandEnums.CommandStatus.OffsetSelectOffsetValue:
			SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetValue"));
			break;
		case CommandEnums.CommandStatus.OffsetSelectOffsetSide:
			SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetSide"));
			break;
		case CommandEnums.CommandStatus.DrawStart:
			switch (MCurrentShape)
			{
			case CommonEnums.eShape.Line:
				SetStatusBarMessage(GetStatusBarMessage("SELECT_START_POINT"));
				break;
			case CommonEnums.eShape.Circle:
			case CommonEnums.eShape.Arc:
			case CommonEnums.eShape.Ellipse:
			case CommonEnums.eShape.Polygon:
				SetStatusBarMessage(GetUIMessage("Select_Center_Point"));
				break;
			case CommonEnums.eShape.Rectangle:
			case CommonEnums.eShape.PolyLine:
			case CommonEnums.eShape.Text:
			case CommonEnums.eShape.RectangleUsingHeightWidth:
				SetStatusBarMessage(GetUIMessage("SELECT_FIRST_POINT"));
				break;
			}
			break;
		case CommandEnums.CommandStatus.DrawMove:
			if (NewDrawingObject != null)
			{
				SetStatusBarMessage(NewDrawingObject.GetInfoAsString());
			}
			break;
		case CommandEnums.CommandStatus.SelectMove:
			if (DataModel.SelectedCount == 1)
			{
				SetStatusBarMessage(DataModel.SelectedObjects.First().GetInfoAsString());
			}
			break;
		case CommandEnums.CommandStatus.DeletedShape:
			SetStatusBarMessage(GetUIMessage("Shape_Deleted"));
			break;
		case CommandEnums.CommandStatus.AutoToolPathGenerated:
			SetStatusBarMessage(GetUIMessage("Autotoolpath_Generated"));
			break;
		case CommandEnums.CommandStatus.CleardToolPath:
			SetStatusBarMessage(GetUIMessage("Toolpath_Cleared"));
			break;
		case CommandEnums.CommandStatus.RotateSelectReferancePoint:
			SetStatusBarMessage(GetUIMessage("Select_Referance_Point_To_Rotate"));
			break;
		case CommandEnums.CommandStatus.Rotate:
			SetStatusBarMessage(GetUIMessage("Object_Rotated"));
			break;
		case CommandEnums.CommandStatus.DrawWithInputDialog:
			switch (CurrentShape)
			{
			default:
				if (NewDrawingObject != null)
				{
					SetStatusBarMessage(NewDrawingObject.GetInfoAsString());
				}
				break;
			case CommonEnums.eShape.RectangleUsingHeightWidth:
			case CommonEnums.eShape.LineUsingInputDialog:
				SetStatusBarMessage(CommonFunction.GetUIMessage("Select_Start_Point"));
				break;
			case CommonEnums.eShape.CircleUsingInputDialog:
			case CommonEnums.eShape.PolygonUsingInputDialog:
			case CommonEnums.eShape.EllipseUsingInputDialog:
				SetStatusBarMessage(CommonFunction.GetUIMessage("Select_Center_Point"));
				break;
			}
			break;
		case CommandEnums.CommandStatus.SLTextDrawingStarted:
			SetStatusBarMessage(CommonFunction.GetUIMessage("Select_Start_Point"));
			break;
		case CommandEnums.CommandStatus.ManuallyAutotoolpathForPart:
			SetStatusBarMessage(GetUIMessage("ManuallyAutotoolpathForPart"));
			break;
		case CommandEnums.CommandStatus.ImportDXFMove:
			SetStatusBarMessage(GetUIMessage("Select_Location_To_Import_DXF"));
			break;
		case CommandEnums.CommandStatus.ChamferLinesStarted:
			SetStatusBarMessage(GetUIMessage("ChamferLines") + " : " + GetUIMessage("SelectFirstLine"));
			break;
		case CommandEnums.CommandStatus.ChamferLinesSelectLine1:
			SetStatusBarMessage(GetUIMessage("ChamferLines") + " : " + GetUIMessage("SelectSecondLine"));
			break;
		case CommandEnums.CommandStatus.ChamferLinesSelectLine2:
			SetStatusBarMessage(GetUIMessage("ChamferLines") + " : " + GetUIMessage("OperationCompleteSuccuess"));
			break;
		case CommandEnums.CommandStatus.StepLinesStarted:
			SetStatusBarMessage(GetUIMessage("StepLines") + " : " + GetUIMessage("SelectFirstLine"));
			break;
		case CommandEnums.CommandStatus.StepLinesSelectLine1:
			SetStatusBarMessage(GetUIMessage("StepLines") + " : " + GetUIMessage("SelectSecondLine"));
			break;
		case CommandEnums.CommandStatus.StepLinesSelectLine2:
			SetStatusBarMessage(GetUIMessage("StepLines") + " : " + GetUIMessage("OperationCompleteSuccuess"));
			break;
		case CommandEnums.CommandStatus.RoundCornerLinesStarted:
			SetStatusBarMessage(GetUIMessage("RoundLines") + " : " + GetUIMessage("SelectFirstLine"));
			break;
		case CommandEnums.CommandStatus.RoundCornerLinesSelectLine1:
			SetStatusBarMessage(GetUIMessage("RoundLines") + " : " + GetUIMessage("SelectSecondLine"));
			break;
		case CommandEnums.CommandStatus.RoundCornerLinesSelectLine2:
			SetStatusBarMessage(GetUIMessage("RoundLines") + " : " + GetUIMessage("OperationCompleteSuccuess"));
			break;
		case CommandEnums.CommandStatus.ShapeDimensionStartSelect:
			SetStatusBarMessage(GetUIMessage("SELECT_SHAPE"));
			break;
		case CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManually_SelectShape1:
			SetStatusBarMessage(CommonFunction.GetUIMessage("SELECT_FIRST_SHAPE"));
			break;
		case CommandEnums.CommandStatus.CutManyPartsWithSingleLeadInManually_SelectShape2:
			SetStatusBarMessage(CommonFunction.GetUIMessage("SELECT_SECOND_SHAPE"));
			break;
		case CommandEnums.CommandStatus.SelectShapeToEditProperty:
			SetStatusBarMessage(GetUIMessage("SELECT_SHAPE_TO_EDIT_PROPERTY"));
			break;
		case CommandEnums.CommandStatus.OperationFailed:
			SetStatusBarMessage(GetUIMessage("OPERATION_FAILED"));
			break;
		case CommandEnums.CommandStatus.ExtendSpecifyCuttingEdges:
			SetStatusBarMessage(GetUIMessage("ExtendSpecifyCuttingEdges"));
			break;
		case CommandEnums.CommandStatus.ExtendSpecifySegmentToExtend:
			SetStatusBarMessage(GetUIMessage("ExtendSpecifySegmentToExtend"));
			break;
		case CommandEnums.CommandStatus.TrimSpecifyCuttingEdges:
			SetStatusBarMessage(GetUIMessage("TrimSpecifyCuttingEdges"));
			break;
		case CommandEnums.CommandStatus.TrimSpecifySegmentToTrim:
			SetStatusBarMessage(GetUIMessage("TrimSpecifySegmentToTrim"));
			break;
		case CommandEnums.CommandStatus.CommonCutEdgeSelect:
			SetStatusBarMessage(GetUIMessage("SELECT_EDGE_TO_START"));
			break;
		case CommandEnums.CommandStatus.CommonCutEdgeSelected:
			SetStatusBarMessage(GetUIMessage("COMMONCUT_STARTED"));
			break;
		case CommandEnums.CommandStatus.CopyAsArrayCadInit:
			SetStatusBarMessage(GetUIMessage("SELECT_REFERENCE_POINT"));
			break;
		case CommandEnums.CommandStatus.ScaleStarted:
			SetStatusBarMessage(GetUIMessage("SELECT_REFERENCE_POINT"));
			break;
		case CommandEnums.CommandStatus.SelectObject1:
			SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_FIRST_OBJECT"));
			break;
		case CommandEnums.CommandStatus.SelectObject2:
			SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_SECOND_OBJECT"));
			break;
		case CommandEnums.CommandStatus.SelectObject:
			SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_OBJECT"));
			break;
		case CommandEnums.CommandStatus.RotateCadInit:
			SetStatusBarMessage(GetUIMessage("SELECT_REFERENCE_POINT"));
			break;
		case CommandEnums.CommandStatus.RotateCadInited:
		{
			RotateCadOperationEventArgs e = (RotateCadOperationEventArgs)canvasOperationArgs_0;
			SetStatusBarMessage(GetUIMessage("REFERENCE_POINT") + " = " + e.Data.ReferencePoint.X.RoundToThreePrecision() + " : " + e.Data.ReferencePoint.Y.RoundToThreePrecision() + " | " + GetUIMessage("ROTATION_ANGLE") + ": " + e.Data.RotationAngle);
			break;
		}
		case CommandEnums.CommandStatus.Select:
		case CommandEnums.CommandStatus.CopyStart:
		case CommandEnums.CommandStatus.CopyMove:
		case CommandEnums.CommandStatus.CopyEnd:
		case CommandEnums.CommandStatus.MoveStart:
		case CommandEnums.CommandStatus.Moving:
		case CommandEnums.CommandStatus.MoveEnd:
		case CommandEnums.CommandStatus.TrimCompleted:
		case CommandEnums.CommandStatus.LineToArcSelectionDone:
		case CommandEnums.CommandStatus.DimensionReset:
		case CommandEnums.CommandStatus.DeleteLeadsAndAutoGenerate:
		case CommandEnums.CommandStatus.CopyAsArrayStart:
		case CommandEnums.CommandStatus.CopyAsArrayMove:
		case CommandEnums.CommandStatus.CopyAsArrayEnd:
		case CommandEnums.CommandStatus.OffsetSelectionDone:
		case CommandEnums.CommandStatus.DrawEnd:
		case CommandEnums.CommandStatus.SelectStart:
		case CommandEnums.CommandStatus.SelectEnd:
		case CommandEnums.CommandStatus.MoveLeadInLeadOut:
		case CommandEnums.CommandStatus.RotateCamShape:
		case CommandEnums.CommandStatus.DrawRemnant:
		case CommandEnums.CommandStatus.ImportDXFStart:
		case CommandEnums.CommandStatus.ImportDXFEnd:
		case CommandEnums.CommandStatus.ModifyLeadCommandStartSelection:
		case CommandEnums.CommandStatus.ModifyLeadCommandStartEdit:
		case CommandEnums.CommandStatus.ModifyLeadCommandEndEdit:
		case CommandEnums.CommandStatus.CorrectContour_CountContourAndNodes:
		case CommandEnums.CommandStatus.CorrectContour_DoCorrection:
		case CommandEnums.CommandStatus.CopyAsArrayCadInited:
		case CommandEnums.CommandStatus.ScaleEnded:
		case CommandEnums.CommandStatus.MirrorCadInit:
		case CommandEnums.CommandStatus.MirrorCadInited:
			break;
		}
	}

	public void SetCurrentOperationStatus(CommonEnums.eOperationStatus eOperationStatus_1)
	{
		CurrentOperationStatus = eOperationStatus_1;
		SetStatusBarMessage(" ");
		switch (eOperationStatus_1)
		{
		case CommonEnums.eOperationStatus.None:
			SetStatusBarMessage(" ");
			break;
		case CommonEnums.eOperationStatus.TrimExtendStarted:
			SetStatusBarMessage(GetUIMessage("TrimExtendSelectObjects"));
			break;
		case CommonEnums.eOperationStatus.TrimExtendSelectObjects:
			SetStatusBarMessage(GetUIMessage("TrimExtendSelectObjects"));
			break;
		case CommonEnums.eOperationStatus.TrimExtendSelectTrimToLine:
			SetStatusBarMessage(GetUIMessage("TrimExtendSelectTrimToLine"));
			break;
		case CommonEnums.eOperationStatus.OffsetStarted:
		case CommonEnums.eOperationStatus.OffsetSelectObjects:
			SetStatusBarMessage(GetUIMessage("OffsetSelectObjects"));
			break;
		case CommonEnums.eOperationStatus.OffsetSelectOffsetValue:
			SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetValue"));
			break;
		case CommonEnums.eOperationStatus.OffsetSelectOffsetSide:
			SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetSide"));
			break;
		case CommonEnums.eOperationStatus.MeetLinesStarted:
			SetStatusBarMessage(GetUIMessage("MeetLinesSelectFirstLine"));
			break;
		case CommonEnums.eOperationStatus.MeetLinesSelectLine1:
			SetStatusBarMessage(GetUIMessage("MeetLinesSelectFirstLine"));
			break;
		case CommonEnums.eOperationStatus.MeetLinesSelectLine2:
			SetStatusBarMessage(GetUIMessage("MeetLinesSelectSecondLine"));
			break;
		case CommonEnums.eOperationStatus.LineToArcStarted:
		case CommonEnums.eOperationStatus.LineToArcSelectObjects:
			SetStatusBarMessage(GetUIMessage("LineToArcSelectObjects"));
			break;
		case CommonEnums.eOperationStatus.ZoomStarted:
			SetStatusBarMessage(GetUIMessage("ZoomStarted"));
			break;
		case CommonEnums.eOperationStatus.OffsetShapeStarted:
		case CommonEnums.eOperationStatus.OffsetShapeSelectObjects:
			SetStatusBarMessage(GetUIMessage("OffsetShapeSelectObjects"));
			break;
		case CommonEnums.eOperationStatus.OffsetShapeSelectOffsetSide:
			SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetSide"));
			break;
		case CommonEnums.eOperationStatus.OffsetShapeSelectOffsetValue:
			SetStatusBarMessage(GetUIMessage("OffsetSelectOffsetValue"));
			break;
		case CommonEnums.eOperationStatus.CorrectContoursStarted:
			method_11();
			break;
		case CommonEnums.eOperationStatus.CorrectContoursSelectObjects:
			SetStatusBarMessage(GetUIMessage("CorrectContoursSelectObjects"));
			break;
		case CommonEnums.eOperationStatus.DeleteLeadsAndAutoGenerate:
			SetStatusBarMessage(GetUIMessage("DeleteLeadInAndAutoGenerate"));
			break;
		case CommonEnums.eOperationStatus.ManualCuttingOrder:
			SetStatusBarMessage(GetUIMessage("ManualCuttingOrder"));
			break;
		case CommonEnums.eOperationStatus.DimensionPoint1:
			SetStatusBarMessage(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("SELECT_FIRST_POINT"));
			break;
		case CommonEnums.eOperationStatus.DimensionPoint2:
			SetStatusBarMessage(string.Format(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SELECT_SECOND_POINT"), ((MeasureDimensionOperationEventArgs)canvasOperationArgs_0).Data.Point1));
			break;
		case CommonEnums.eOperationStatus.DimensionCalculate:
		{
			MeasureDimensionOperationEventArgs e = (MeasureDimensionOperationEventArgs)canvasOperationArgs_0;
			SetStatusBarMessage(string.Format(GetUIMessage("MEASURE_DIMENSION") + ": " + GetUIMessage("FIRST_POINT") + ": {0} " + GetUIMessage("SECOND_POINT") + ": {1}", e.Data.Point1, e.Data.Point2));
			break;
		}
		case CommonEnums.eOperationStatus.Select:
		case CommonEnums.eOperationStatus.Pan:
		case CommonEnums.eOperationStatus.Move:
		case CommonEnums.eOperationStatus.Draw:
		case CommonEnums.eOperationStatus.Edit:
		case CommonEnums.eOperationStatus.EditNode:
		case CommonEnums.eOperationStatus.Copy:
		case CommonEnums.eOperationStatus.Rotate:
		case CommonEnums.eOperationStatus.Scale:
		case (CommonEnums.eOperationStatus)10:
		case (CommonEnums.eOperationStatus)11:
		case (CommonEnums.eOperationStatus)12:
		case (CommonEnums.eOperationStatus)13:
		case (CommonEnums.eOperationStatus)14:
		case (CommonEnums.eOperationStatus)15:
		case (CommonEnums.eOperationStatus)16:
		case (CommonEnums.eOperationStatus)17:
		case (CommonEnums.eOperationStatus)18:
		case (CommonEnums.eOperationStatus)19:
		case (CommonEnums.eOperationStatus)20:
		case CommonEnums.eOperationStatus.TrimCompleted:
		case (CommonEnums.eOperationStatus)26:
		case (CommonEnums.eOperationStatus)27:
		case (CommonEnums.eOperationStatus)28:
		case (CommonEnums.eOperationStatus)29:
		case (CommonEnums.eOperationStatus)30:
		case CommonEnums.eOperationStatus.OffsetSelectionDone:
		case CommonEnums.eOperationStatus.LineToArcSelectionDone:
		case CommonEnums.eOperationStatus.OffsetShapeSelectionDone:
		case (CommonEnums.eOperationStatus)47:
		case (CommonEnums.eOperationStatus)48:
		case (CommonEnums.eOperationStatus)49:
		case (CommonEnums.eOperationStatus)50:
		case CommonEnums.eOperationStatus.CorrectContoursSelectionDone:
		case CommonEnums.eOperationStatus.RotateCAMShape:
		case CommonEnums.eOperationStatus.MoveLeadInLeadOut:
		case CommonEnums.eOperationStatus.DrawRemnant:
			break;
		}
	}

	private void method_8(object sender, EventArgs e)
	{
		foreach (IDrawObject selectedObject in DataModel.SelectedObjects)
		{
			((CAMShapeTool)selectedObject).GroupId = -1;
		}
	}

	private void method_9(object sender, EventArgs e)
	{
		List<IDrawObject> list = DataModel.SelectedObjects.Distinct().ToList();
		using List<IDrawObject>.Enumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Func<IDrawObject, bool> func = null;
			IDrawObject idrawObject_0 = enumerator.Current;
			List<IDrawObject> drawingObjects = DataModel.DrawingObjects;
			func = (IDrawObject drawObject) => ((CAMShapeTool)drawObject).GroupId == ((CAMShapeTool)idrawObject_0).GroupId;
			List<IDrawObject> list2 = drawingObjects.Where(func).ToList();
			foreach (IDrawObject item in list2)
			{
				((CAMShapeTool)item).GroupId = -1;
			}
		}
	}

	private void method_10(object sender, EventArgs e)
	{
		foreach (IDrawObject drawingObject in DataModel.DrawingObjects)
		{
			((CAMShapeTool)drawingObject).GroupId = -1;
		}
	}

	private static UnitPoint smethod_0(OffsetHelper.DisconnectedPoints disconnectedPoints_0, IDrawObject idrawObject_0)
	{
		return disconnectedPoints_0 switch
		{
			OffsetHelper.DisconnectedPoints.S1S2 => idrawObject_0.ShapeParam.Points[0], 
			OffsetHelper.DisconnectedPoints.E1E2 => idrawObject_0.ShapeParam.Points[idrawObject_0.ShapeParam.Points.Length - 1], 
			OffsetHelper.DisconnectedPoints.S1E2 => idrawObject_0.ShapeParam.Points[0], 
			OffsetHelper.DisconnectedPoints.E1S2 => idrawObject_0.ShapeParam.Points[idrawObject_0.ShapeParam.Points.Length - 1], 
			_ => idrawObject_0.ShapeParam.Points[0], 
		};
	}

	private static IEnumerable<IDrawObject> smethod_1(IDrawObject idrawObject_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		UnitPoint[] points = idrawObject_0.ShapeParam.Points;
		for (int i = 1; i < points.Length; i++)
		{
			list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(points[i - 1], points[i])));
		}
		return list;
	}

	public static OffsetShape GetShapeOffset(double double_0)
	{
		OffsetShape offsetShape = new OffsetShape();
		offsetShape.OffsetBy = double_0;
		offsetShape.OffsetInside = false;
		return DialogHelper.GetDialogInput(offsetShape);
	}

	private void method_11()
	{
		switch (CurrentOperationStatus)
		{
		case CommonEnums.eOperationStatus.CorrectContoursStarted:
		{
			canvasOperationArgs_0 = new CorrectContoursOperationEventArgs();
			CorrectContoursOperationEventArgs e2 = canvasOperationArgs_0 as CorrectContoursOperationEventArgs;
			CorrectContoursOperationData data = smethod_2(0.01);
			e2.Data = data;
			SetCurrentOperationStatus(CommonEnums.eOperationStatus.CorrectContoursSelectObjects);
			DoInvalidate();
			break;
		}
		case CommonEnums.eOperationStatus.CorrectContoursSelectObjects:
			SetCurrentOperationStatus(CommonEnums.eOperationStatus.CorrectContoursSelectObjects);
			break;
		case CommonEnums.eOperationStatus.CorrectContoursSelectionDone:
			if (canvasOperationArgs_0 is CorrectContoursOperationEventArgs e)
			{
				RunCorrectContours(e.Data.CorrectionTolerance, DataModel.SelectedObjects.ToList(), bool_6: true);
				DataModel.RemoveSelectedObjects();
				SetCurrentOperationStatus(CommonEnums.eOperationStatus.None);
				SetCommand(CommonEnums.eCommandType.Select);
				DoInvalidate();
			}
			break;
		}
	}

	private static CorrectContoursOperationData smethod_2(double double_0)
	{
		CorrectContoursOperationData correctContoursOperationData = new CorrectContoursOperationData();
		correctContoursOperationData.CorrectionTolerance = double_0;
		CorrectContoursOperationData dialogInput = DialogHelper.GetDialogInput(correctContoursOperationData);
		CorrectContoursOperationData correctContoursOperationData2 = dialogInput;
		if (correctContoursOperationData2 == null)
		{
			CorrectContoursOperationData correctContoursOperationData3 = new CorrectContoursOperationData();
			correctContoursOperationData3.CorrectionTolerance = double_0;
			correctContoursOperationData2 = correctContoursOperationData3;
		}
		return correctContoursOperationData2;
	}

	private static List<ObjectForCorrectContour> smethod_3(IEnumerable<IDrawObject> ienumerable_0, double double_0)
	{
		List<ObjectForCorrectContour> list = new List<ObjectForCorrectContour>();
		List<ObjectForCorrectContour> list2 = (from idrawObject_0 in ienumerable_0
			where !idrawObject_0.IsCloseShape
			select new ObjectForCorrectContour
			{
				Shape = idrawObject_0,
				StartPoint = idrawObject_0.ShapeParam.Points[0],
				EndPoint = idrawObject_0.ShapeParam.Points[idrawObject_0.ShapeParam.Points.Length - 1]
			}).ToList();
		int num = list2.Count - 1;
		for (int num2 = 0; num2 <= num; num2++)
		{
			bool flag = false;
			for (int num3 = 0; num3 <= num; num3++)
			{
				if (num2 != num3 && (UnitPoint.IsConnected(list2[num2].StartPoint, list2[num3].StartPoint, double_0) || UnitPoint.IsConnected(list2[num2].StartPoint, list2[num3].EndPoint, double_0)))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				ObjectForCorrectContour objectForCorrectContour = list2[num2];
				ObjectForCorrectContour objectForCorrectContour2 = new ObjectForCorrectContour();
				objectForCorrectContour2.Shape = objectForCorrectContour.Shape;
				objectForCorrectContour2.StartPoint = objectForCorrectContour.StartPoint;
				objectForCorrectContour2.EndPoint = objectForCorrectContour.EndPoint;
				objectForCorrectContour2.ChangeStartPoint = true;
				objectForCorrectContour2.Point = objectForCorrectContour.StartPoint;
				ObjectForCorrectContour item = objectForCorrectContour2;
				list.Add(item);
			}
		}
		for (int num4 = num; num4 >= 0; num4--)
		{
			bool flag = false;
			int num5 = num;
			while (num5 >= 0)
			{
				if (num4 == num5 || (!UnitPoint.IsConnected(list2[num4].EndPoint, list2[num5].StartPoint, double_0) && !UnitPoint.IsConnected(list2[num4].EndPoint, list2[num5].EndPoint, double_0)))
				{
					num5--;
					continue;
				}
				flag = true;
				break;
			}
			if (!flag)
			{
				ObjectForCorrectContour objectForCorrectContour3 = list2[num4];
				ObjectForCorrectContour objectForCorrectContour4 = new ObjectForCorrectContour();
				objectForCorrectContour4.Shape = objectForCorrectContour3.Shape;
				objectForCorrectContour4.StartPoint = objectForCorrectContour3.StartPoint;
				objectForCorrectContour4.EndPoint = objectForCorrectContour3.EndPoint;
				objectForCorrectContour4.ChangeStartPoint = false;
				objectForCorrectContour4.Point = objectForCorrectContour3.EndPoint;
				ObjectForCorrectContour item2 = objectForCorrectContour4;
				list.Add(item2);
			}
		}
		return list;
	}

	public void RunCorrectContours(double double_0, List<IDrawObject> list_0, bool bool_6)
	{
		List<ObjectForCorrectContour> list = smethod_3(list_0, 0.5);
		List<MeetShapesPair> list2 = new List<MeetShapesPair>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int num = 0;
		while (true)
		{
			if (num < list.Count)
			{
				if (!dictionary.ContainsKey(num))
				{
					ObjectForCorrectContour objectForCorrectContour = list[num];
					double num2 = double.MinValue;
					int num3 = -1;
					for (int i = 0; i < list.Count; i++)
					{
						if (num == i || dictionary.ContainsKey(i))
						{
							continue;
						}
						ObjectForCorrectContour objectForCorrectContour2 = list[i];
						if (UnitPoint.IsConnected(objectForCorrectContour.Point, objectForCorrectContour2.Point, double_0))
						{
							double num4 = PointHelper.Distance(objectForCorrectContour.Point, objectForCorrectContour2.Point);
							if (double.MinValue == num2 || num4 < num2)
							{
								num3 = i;
								num2 = num4;
							}
						}
					}
					if (num3 == -1)
					{
						break;
					}
					MeetShapesPair meetShapesPair = new MeetShapesPair();
					meetShapesPair.First = objectForCorrectContour;
					meetShapesPair.Second = list[num3];
					MeetShapesPair item = meetShapesPair;
					list2.Add(item);
					dictionary.Add(num, num);
					dictionary.Add(num3, num3);
				}
				num++;
				continue;
			}
			if (list2.Count == 0 && list.Count != 0)
			{
				Common.ShowMessage(GetUIMessage("CAM_SHAPE_INVALID"), GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			bool flag = false;
			foreach (MeetShapesPair item2 in list2)
			{
				if (!method_13(item2.First, item2.Second))
				{
					flag = true;
				}
			}
			list2.Clear();
			dictionary.Clear();
			list.Clear();
			if (flag)
			{
				Common.ShowMessage(GetUIMessage("CAM_SHAPE_INVALID"), GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else if (bool_6)
			{
				CheckClosedShape();
			}
			return;
		}
		Common.ShowMessage(GetUIMessage("CAM_SHAPE_INVALID"), GetUIMessage("OPERATION_FAILED"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void method_12(UnitPoint unitPoint_1)
	{
		if (canvasOperationArgs_0 is MeasureDimensionOperationEventArgs e)
		{
			if (MNewDrawingObject != null)
			{
				DataModel.DeleteObject(MNewDrawingObject);
			}
			switch (CommandType)
			{
			case CommonEnums.eCommandType.HorizontalDimension:
				MNewDrawingObject = ShapeFactory.CreateShape(CommonEnums.eShape.Dimension, new DimensionParameter(e.Data.Point1, e.Data.Point2, unitPoint_1, CommonEnums.DimensionType.Horizontal));
				break;
			case CommonEnums.eCommandType.VerticalDimension:
				MNewDrawingObject = ShapeFactory.CreateShape(CommonEnums.eShape.Dimension, new DimensionParameter(e.Data.Point1, e.Data.Point2, unitPoint_1, CommonEnums.DimensionType.Vertical));
				break;
			case CommonEnums.eCommandType.DiagonalDimension:
				MNewDrawingObject = ShapeFactory.CreateShape(CommonEnums.eShape.Dimension, new DimensionParameter(e.Data.Point1, e.Data.Point2, unitPoint_1, CommonEnums.DimensionType.Diagonal));
				break;
			}
			DataModel.AddObject(DataModel.ActiveLayer, MNewDrawingObject);
			MNewDrawingObject.CompleteDrawingOperation();
			DoInvalidate();
		}
	}

	private bool method_13(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line)
		{
			return smethod_7(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return smethod_8(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return smethod_9(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		if (objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return smethod_9(objectForCorrectContour_1, objectForCorrectContour_0);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Line && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc)
		{
			return smethod_5(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Line)
		{
			return smethod_5(objectForCorrectContour_1, objectForCorrectContour_0);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.PolyLine && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc)
		{
			return smethod_6(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.PolyLine)
		{
			return smethod_6(objectForCorrectContour_1, objectForCorrectContour_0);
		}
		if (objectForCorrectContour_0.Shape.ObjectType == CommonEnums.eShape.Arc && objectForCorrectContour_1.Shape.ObjectType == CommonEnums.eShape.Arc)
		{
			return smethod_4(objectForCorrectContour_0, objectForCorrectContour_1);
		}
		return false;
	}

	private static bool smethod_4(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		ArcParameter arcParameter = objectForCorrectContour_0.Shape.ShapeParam as ArcParameter;
		ArcParameter arcParameter2 = objectForCorrectContour_1.Shape.ShapeParam as ArcParameter;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		int num = CircleHelper.CircleCirlceIntersection(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, arcParameter2.CenterPoint.X, arcParameter2.CenterPoint.Y, arcParameter2.Radius, ref double_, ref double_2, ref double_3, ref double_4);
		if (num == 1)
		{
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			if (!unitPoint.IsEmpty && !unitPoint2.IsEmpty)
			{
				UnitPoint unitPoint3 = (objectForCorrectContour_0.ChangeStartPoint ? objectForCorrectContour_0.StartPoint : objectForCorrectContour_0.EndPoint);
				double num2 = PointHelper.Distance(unitPoint3, unitPoint);
				double num3 = PointHelper.Distance(unitPoint3, unitPoint2);
				unitPoint3 = ((num2 < num3) ? unitPoint : unitPoint2);
				if (objectForCorrectContour_0.ChangeStartPoint)
				{
					arcParameter.StartPoint = unitPoint3;
				}
				else
				{
					arcParameter.EndPoint = unitPoint3;
				}
				arcParameter.UpdatePointFromRAndPoints();
				if (objectForCorrectContour_1.ChangeStartPoint)
				{
					arcParameter2.StartPoint = unitPoint3;
				}
				else
				{
					arcParameter2.EndPoint = unitPoint3;
				}
				arcParameter2.UpdatePointFromRAndPoints();
				return true;
			}
			return false;
		}
		return false;
	}

	private static bool smethod_5(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		LineParameter lineParameter = objectForCorrectContour_0.Shape.ShapeParam as LineParameter;
		ArcParameter arcParameter = objectForCorrectContour_1.Shape.ShapeParam as ArcParameter;
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref double_, ref double_2, ref double_3, ref double_4))
		{
		case 0:
			return false;
		case 1:
			if (objectForCorrectContour_0.ChangeStartPoint)
			{
				lineParameter.StartPoint = new UnitPoint(double_, double_2);
			}
			else
			{
				lineParameter.EndPoint = new UnitPoint(double_, double_2);
			}
			if (objectForCorrectContour_1.ChangeStartPoint)
			{
				arcParameter.StartPoint = new UnitPoint(double_, double_2);
			}
			else
			{
				arcParameter.EndPoint = new UnitPoint(double_, double_2);
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		case 2:
		{
			UnitPoint unitPoint_ = (objectForCorrectContour_0.ChangeStartPoint ? objectForCorrectContour_0.StartPoint : objectForCorrectContour_0.EndPoint);
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			double num = PointHelper.Distance(unitPoint, unitPoint_);
			double num2 = PointHelper.Distance(unitPoint2, unitPoint_);
			unitPoint_ = ((num < num2) ? unitPoint : unitPoint2);
			if (objectForCorrectContour_0.ChangeStartPoint)
			{
				lineParameter.StartPoint = unitPoint_;
			}
			else
			{
				lineParameter.EndPoint = unitPoint_;
			}
			if (objectForCorrectContour_1.ChangeStartPoint)
			{
				arcParameter.StartPoint = unitPoint_;
			}
			else
			{
				arcParameter.EndPoint = unitPoint_;
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		}
		}
		return true;
	}

	private static bool smethod_6(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		PolyLineParameter polyLineParameter = objectForCorrectContour_0.Shape.ShapeParam as PolyLineParameter;
		ArcParameter arcParameter = objectForCorrectContour_1.Shape.ShapeParam as ArcParameter;
		UnitPoint[] points = polyLineParameter.Points;
		LineParameter lineParameter = (objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[1], polyLineParameter.Points[0]) : new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 2], polyLineParameter.Points[polyLineParameter.Points.Length - 1]));
		double double_ = 0.0;
		double double_2 = 0.0;
		double double_3 = 0.0;
		double double_4 = 0.0;
		switch (CircleHelper.FindLineCircleIntersections(arcParameter.CenterPoint.X, arcParameter.CenterPoint.Y, arcParameter.Radius, lineParameter.StartPoint.X, lineParameter.StartPoint.Y, lineParameter.EndPoint.X, lineParameter.EndPoint.Y, ref double_, ref double_2, ref double_3, ref double_4))
		{
		case 0:
			return false;
		case 1:
			if (objectForCorrectContour_0.ChangeStartPoint)
			{
				ref UnitPoint reference = ref points[0];
				reference = new UnitPoint(double_, double_2);
			}
			else
			{
				ref UnitPoint reference2 = ref points[points.Length - 1];
				reference2 = new UnitPoint(double_, double_2);
			}
			polyLineParameter.Points = points;
			if (objectForCorrectContour_1.ChangeStartPoint)
			{
				arcParameter.StartPoint = new UnitPoint(double_, double_2);
			}
			else
			{
				arcParameter.EndPoint = new UnitPoint(double_, double_2);
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		case 2:
		{
			UnitPoint unitPoint_ = (objectForCorrectContour_0.ChangeStartPoint ? lineParameter.StartPoint : lineParameter.EndPoint);
			UnitPoint unitPoint = new UnitPoint(double_, double_2);
			UnitPoint unitPoint2 = new UnitPoint(double_3, double_4);
			double num = PointHelper.Distance(unitPoint, unitPoint_);
			double num2 = PointHelper.Distance(unitPoint2, unitPoint_);
			unitPoint_ = ((num < num2) ? unitPoint : unitPoint2);
			if (objectForCorrectContour_0.ChangeStartPoint)
			{
				points[0] = unitPoint_;
			}
			else
			{
				points[points.Length - 1] = unitPoint_;
			}
			polyLineParameter.Points = points;
			if (objectForCorrectContour_1.ChangeStartPoint)
			{
				arcParameter.StartPoint = unitPoint_;
			}
			else
			{
				arcParameter.EndPoint = unitPoint_;
			}
			arcParameter.UpdatePointFromRAndPoints();
			break;
		}
		}
		return true;
	}

	private static bool smethod_7(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		LineParameter lineParameter = objectForCorrectContour_0.Shape.ShapeParam as LineParameter;
		LineParameter lineParameter2 = objectForCorrectContour_1.Shape.ShapeParam as LineParameter;
		LineParameter lineParameter3 = (objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint));
		LineParameter lineParameter4 = (objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint) : new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint));
		UnitPoint unitPoint = new UnitPoint(lineParameter3.StartPoint);
		UnitPoint unitPoint_ = new UnitPoint(lineParameter3.EndPoint);
		UnitPoint unitPoint_2 = new UnitPoint(lineParameter4.StartPoint);
		UnitPoint unitPoint_3 = new UnitPoint(lineParameter4.EndPoint);
		UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
		if (unitPoint2 == UnitPoint.Empty)
		{
			UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool_0: true, bool_1: true);
			if (unitPoint3 == UnitPoint.Empty)
			{
				return false;
			}
			lineParameter3.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
			lineParameter4.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
		}
		else
		{
			lineParameter3.AdjustEndPointsToInsterSection(objectForCorrectContour_0.StartPoint, unitPoint2, extendToStartPoint: false);
			lineParameter4.AdjustEndPointsToInsterSection(objectForCorrectContour_1.StartPoint, unitPoint2, extendToStartPoint: false);
		}
		if (objectForCorrectContour_0.ChangeStartPoint)
		{
			lineParameter.StartPoint = lineParameter3.EndPoint;
		}
		else
		{
			lineParameter.EndPoint = lineParameter3.EndPoint;
		}
		if (objectForCorrectContour_1.ChangeStartPoint)
		{
			lineParameter2.StartPoint = lineParameter4.EndPoint;
		}
		else
		{
			lineParameter2.EndPoint = lineParameter4.EndPoint;
		}
		return true;
	}

	private static bool smethod_8(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		PolyLineParameter polyLineParameter = objectForCorrectContour_0.Shape.ShapeParam as PolyLineParameter;
		LineParameter lineParameter = (objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]) : new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 1], polyLineParameter.Points[polyLineParameter.Points.Length - 2]));
		PolyLineParameter polyLineParameter2 = objectForCorrectContour_1.Shape.ShapeParam as PolyLineParameter;
		LineParameter lineParameter2 = (objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(polyLineParameter2.Points[0], polyLineParameter2.Points[1]) : new LineParameter(polyLineParameter2.Points[polyLineParameter2.Points.Length - 1], polyLineParameter2.Points[polyLineParameter2.Points.Length - 2]));
		LineParameter lineParameter3 = (objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint));
		LineParameter lineParameter4 = (objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint) : new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint));
		UnitPoint unitPoint = new UnitPoint(lineParameter3.StartPoint);
		UnitPoint unitPoint_ = new UnitPoint(lineParameter3.EndPoint);
		UnitPoint unitPoint_2 = new UnitPoint(lineParameter4.StartPoint);
		UnitPoint unitPoint_3 = new UnitPoint(lineParameter4.EndPoint);
		UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
		if (unitPoint2 == UnitPoint.Empty)
		{
			UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool_0: true, bool_1: true);
			if (unitPoint3 == UnitPoint.Empty)
			{
				return false;
			}
			lineParameter3.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
			lineParameter4.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
		}
		else
		{
			lineParameter3.AdjustEndPointsToInsterSection(objectForCorrectContour_0.StartPoint, unitPoint2, extendToStartPoint: false);
			lineParameter4.AdjustEndPointsToInsterSection(objectForCorrectContour_1.StartPoint, unitPoint2, extendToStartPoint: false);
		}
		UnitPoint[] points = polyLineParameter.Points;
		if (objectForCorrectContour_0.ChangeStartPoint)
		{
			ref UnitPoint reference = ref points[0];
			reference = lineParameter3.EndPoint;
		}
		else
		{
			ref UnitPoint reference2 = ref points[points.Length - 1];
			reference2 = lineParameter3.EndPoint;
		}
		polyLineParameter.Points = points;
		UnitPoint[] points2 = polyLineParameter2.Points;
		if (objectForCorrectContour_1.ChangeStartPoint)
		{
			ref UnitPoint reference3 = ref points2[0];
			reference3 = lineParameter4.EndPoint;
		}
		else
		{
			ref UnitPoint reference4 = ref points2[points2.Length - 1];
			reference4 = lineParameter4.EndPoint;
		}
		polyLineParameter2.Points = points2;
		return true;
	}

	private static bool smethod_9(ObjectForCorrectContour objectForCorrectContour_0, ObjectForCorrectContour objectForCorrectContour_1)
	{
		LineParameter lineParameter = objectForCorrectContour_0.Shape.ShapeParam as LineParameter;
		PolyLineParameter polyLineParameter = objectForCorrectContour_1.Shape.ShapeParam as PolyLineParameter;
		LineParameter lineParameter2 = (objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(polyLineParameter.Points[0], polyLineParameter.Points[1]) : new LineParameter(polyLineParameter.Points[polyLineParameter.Points.Length - 1], polyLineParameter.Points[polyLineParameter.Points.Length - 2]));
		LineParameter lineParameter3 = (objectForCorrectContour_0.ChangeStartPoint ? new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint) : new LineParameter(lineParameter.StartPoint, lineParameter.EndPoint));
		LineParameter lineParameter4 = (objectForCorrectContour_1.ChangeStartPoint ? new LineParameter(lineParameter2.EndPoint, lineParameter2.StartPoint) : new LineParameter(lineParameter2.StartPoint, lineParameter2.EndPoint));
		UnitPoint unitPoint = new UnitPoint(lineParameter3.StartPoint);
		UnitPoint unitPoint_ = new UnitPoint(lineParameter3.EndPoint);
		UnitPoint unitPoint_2 = new UnitPoint(lineParameter4.StartPoint);
		UnitPoint unitPoint_3 = new UnitPoint(lineParameter4.EndPoint);
		UnitPoint unitPoint2 = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3);
		if (unitPoint2 == UnitPoint.Empty)
		{
			UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(unitPoint, unitPoint_, unitPoint_2, unitPoint_3, bool_0: true, bool_1: true);
			if (unitPoint3 == UnitPoint.Empty)
			{
				return false;
			}
			lineParameter3.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
			lineParameter4.ExtendLineToPoint(unitPoint3, extendToStartPoint: false);
		}
		else
		{
			lineParameter3.AdjustEndPointsToInsterSection(objectForCorrectContour_0.StartPoint, unitPoint2, extendToStartPoint: false);
			lineParameter4.AdjustEndPointsToInsterSection(objectForCorrectContour_1.StartPoint, unitPoint2, extendToStartPoint: false);
		}
		if (objectForCorrectContour_0.ChangeStartPoint)
		{
			lineParameter.StartPoint = lineParameter3.EndPoint;
		}
		else
		{
			lineParameter.EndPoint = lineParameter3.EndPoint;
		}
		UnitPoint[] points = polyLineParameter.Points;
		if (objectForCorrectContour_1.ChangeStartPoint)
		{
			ref UnitPoint reference = ref points[0];
			reference = lineParameter4.EndPoint;
		}
		else
		{
			ref UnitPoint reference2 = ref points[polyLineParameter.Points.Length - 1];
			reference2 = lineParameter4.EndPoint;
		}
		polyLineParameter.Points = points;
		return true;
	}

	[DllImport("user32.dll")]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool SetCursorPos(int int_0, int int_1);

	private void method_14()
	{
		if (!(this is WPFCadCanvas))
		{
			DoInvalidate();
		}
	}

	private void method_15()
	{
		Dispatcher.EnsureUIThread(() =>
		{
			Focus();
		});
	}

	protected override void OnInitialized(EventArgs e)
	{
		if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
		{
			method_1();
		}
		base.OnInitialized(e);
	}

	public void RotateShapeOnRightClick(bool bool_6)
	{
		RotateShapesWithRightAngle(bool_6);
	}

	protected virtual void RotateShapesWithRightAngle(bool isReverseRotate)
	{
		List<IDrawObject> list = MCommandHelper.mCanvas.DataModel.SelectedObjects.ToList();
		RectangleLight rectangleLight = null;
		UnitPoint empty = UnitPoint.Empty;
		if (list.Count > 0)
		{
			rectangleLight = RectangleHelper.GetBoundingRectangleLight(list);
			empty = new UnitPoint(rectangleLight.Left + rectangleLight.Width / 2.0, rectangleLight.Top + rectangleLight.Height / 2.0);
			if (isReverseRotate)
			{
				MCommandHelper.HandleRotate(0.0 - Common.RotationAngle, empty, list);
			}
			else
			{
				MCommandHelper.HandleRotate(Common.RotationAngle, empty, list);
			}
			MCommandHelper.mCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			MCommandHelper.mCanvas.DataModel.SetUndoRedoRotatedShapes(MCommandHelper.mCanvas.DataModel.SelectedObjects.Select((IDrawObject idrawObject_0) => (!(idrawObject_0 is CAMShapeTool)) ? idrawObject_0.Id : (idrawObject_0 as CAMShapeTool).UniqueID).ToList(), isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle, empty);
			DimensionUpdateHelper.ReferencePoint = empty;
			DimensionUpdateHelper.RotationAngle = (isReverseRotate ? (0.0 - Common.RotationAngle) : Common.RotationAngle);
			DimensionUpdateHelper.UpdateDimensions(MCommandHelper.mCanvas, MCommandHelper.mCanvas.DataModel.SelectedObjects.ToList(), CommonEnums.eCommandType.Rotate);
			MCommandHelper.mCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		}
		list = MCommandHelper.mCanvas.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsSelected).ToList();
		if (list.Count == 0)
		{
			DoInvalidate();
			return;
		}
		rectangleLight = RectangleHelper.GetBoundingRectangleLight(list);
		empty = new UnitPoint(rectangleLight.Left + rectangleLight.Width / 2.0, rectangleLight.Top + rectangleLight.Height / 2.0);
		if (isReverseRotate)
		{
			MCommandHelper.HandleRotate(0.0 - Common.RotationAngle, empty, list);
		}
		else
		{
			MCommandHelper.HandleRotate(Common.RotationAngle, empty, list);
		}
		DoInvalidate();
	}

	protected virtual void DrawMode_MouseDown(UnitPoint unitPoint_1)
	{
	}

	protected void EditMode_MouseDown(UnitPoint unitPoint_1)
	{
		SetCommand(CommonEnums.eCommandType.Select);
		MNewDrawingObject = null;
	}

	protected virtual void RotateMode_MouseDown(UnitPoint unitPoint_1)
	{
		Rotation selectedObject = new Rotation();
		MFormInputDialog = new FrmInputDialog
		{
			PropInputDialog = 
			{
				SelectedObject = selectedObject
			}
		};
		MFormInputDialog.ShowDialog();
		if (MFormInputDialog.IsOkClicked)
		{
			selectedObject = (Rotation)MFormInputDialog.PropInputDialog.SelectedObject;
			MCommandHelper.HandleRotate(selectedObject.Degree, unitPoint_1);
		}
		SetCommand(CommonEnums.eCommandType.Select);
		DoInvalidate();
	}

	protected void ScaleMode_MouseDown(UnitPoint unitPoint_1)
	{
		ScalingFactor selectedObject = new ScalingFactor();
		MFormInputDialog = new FrmInputDialog
		{
			PropInputDialog = 
			{
				SelectedObject = selectedObject
			}
		};
		MFormInputDialog.ShowDialog();
		if (MFormInputDialog.IsOkClicked)
		{
			selectedObject = (ScalingFactor)MFormInputDialog.PropInputDialog.SelectedObject;
			MCommandHelper.ScaleObjects(new SteelsCAM.DrawingGeometry.SizeF(selectedObject.X, selectedObject.Y), unitPoint_1);
		}
		SetCommand(CommonEnums.eCommandType.Select);
		DoInvalidate();
	}

	protected void SelectMode_MouseDown(UnitPoint unitPoint_1)
	{
		bool flag = false;
		if (MCommandHelper.HandleMouseDown(unitPoint_1, ref flag) && System.Windows.Forms.Control.ModifierKeys != Keys.Control)
		{
			SetCommand(CommonEnums.eCommandType.EditNode);
			MNewDrawingObject = DataModel.ObjectToEdit;
		}
		else
		{
			SetPropertyWindow(bool_6: false);
		}
		if (SelectionRectangle == null)
		{
			SelectionRectangle = new SelectionRectangle(new UnitPoint(unitPoint_1.Point));
		}
	}

	public virtual void MoveMode_MouseDown(UnitPoint unitPoint_1)
	{
		MCommandHelper.HandleMouseDownForMove(unitPoint_1, MCommandType);
	}

	protected virtual void CopyAsArray_MouseDown(UnitPoint unitPoint_1)
	{
	}

	protected virtual void CopyAsArray_MouseUp(UnitPoint unitPoint_1)
	{
	}

	protected virtual void CopyAsArray_MouseMove(UnitPoint unitPoint_1)
	{
	}

	protected void CopyMode_MouseDown(UnitPoint unitPoint_1)
	{
		MoveMode_MouseDown(unitPoint_1);
	}

	public void SetMouseDownForCopyAndGrouping(UnitPoint unitPoint_1)
	{
		CopyMode_MouseDown(unitPoint_1);
	}

	public void AddQuickSnap(Keys keys_0, Type type_0)
	{
		if (!dictionary_0.ContainsKey(keys_0))
		{
			dictionary_0.Add(keys_0, type_0);
		}
	}

	protected void DrawCanvas(System.Windows.Media.Color color_0, System.Windows.Media.Color color_1, System.Windows.Media.Color color_2)
	{
	}

	public virtual void SetSizeOfCanvas(System.Windows.Size size_0)
	{
		MCanvasSize = size_0;
	}

	private bool method_16()
	{
		return DataModel.SelectedCount > 0;
	}

	private void method_17(ICollection<IDrawObject> icollection_0)
	{
		bool flag = System.Windows.Forms.Control.ModifierKeys == Keys.Shift;
		bool flag2 = System.Windows.Forms.Control.ModifierKeys == Keys.Control;
		bool flag3 = false;
		int num = 0;
		if (icollection_0 != null)
		{
			num = icollection_0.Count;
		}
		bool flag4 = dataModel_0.SelectedObjects.Any();
		if (flag2 && num > 0)
		{
			flag3 = true;
			foreach (IDrawObject item in icollection_0)
			{
				if (dataModel_0.IsObjectSelected(item))
				{
					dataModel_0.RemoveFromSelectedObjectList(item);
				}
				else
				{
					dataModel_0.AddObjectToSelectedList(item);
				}
			}
		}
		if (flag && num > 0)
		{
			flag3 = true;
			foreach (IDrawObject item2 in icollection_0)
			{
				dataModel_0.AddObjectToSelectedList(item2);
			}
		}
		if (!flag && !flag2 && num > 0)
		{
			flag3 = true;
			dataModel_0.RemoveSelectedObjects();
			foreach (IDrawObject item3 in icollection_0)
			{
				dataModel_0.AddObjectToSelectedList(item3);
			}
		}
		if (!flag && !flag2 && num == 0 && flag4)
		{
			flag3 = true;
			dataModel_0.RemoveSelectedObjects();
		}
		if (flag3)
		{
			DoInvalidate();
		}
	}

	public void SetPropertyWindow(bool bool_6)
	{
		if (MPropertyGrid == null)
		{
			return;
		}
		if (!bool_6)
		{
			MPropertyGrid.SelectedObject = null;
			Convert.ToInt32(MPropertyGrid.Tag);
			return;
		}
		if (DataModel.SelectedCount > 1)
		{
			Common.ShowMessage(GetUIMessage("PLEASE_SELECT_ONLY_OBJECT_TO_VIEW_PROPERTY"), GetUIMessage("PLEASE_SELECT_ONLY_OBJECT_TO_VIEW_PROPERTY"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			MPropertyGrid.SelectedObject = null;
			return;
		}
		object[] array = new object[DataModel.SelectedCount];
		int num = 0;
		foreach (IDrawObject selectedObject in DataModel.SelectedObjects)
		{
			array[num] = selectedObject.ShapeParam;
			num++;
		}
		MPropertyGrid.SelectedObject = DataModel.SelectedObjects.First().ShapeParam;
	}

	public void DeleteSelectedObjets()
	{
		if (!method_16())
		{
			Common.ShowMessage(GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			SetCommand(CommonEnums.eCommandType.Select);
			return;
		}
		bool flag = false;
		List<CAMShapeTool> list = null;
		if (eventHandler_0 != null)
		{
			list = new List<CAMShapeTool>();
			foreach (CAMShapeTool selectedObject in DataModel.SelectedObjects)
			{
				list.Add(selectedObject);
			}
			flag = true;
		}
		DataModel.DeleteSelectedObject(DataModel.ActiveLayer);
		if (flag)
		{
			eventHandler_0(list, null);
		}
		MNewDrawingObject = null;
		SetCommand(CommonEnums.eCommandType.Select);
		DoInvalidate();
	}

	public virtual void ClearAll()
	{
		DataModel.DeleteAllObject();
		DataModel.UndoRedoBuffer.Clear();
		SetCommand(CommonEnums.eCommandType.Select);
	}

	public void SelectAll()
	{
		DataModel.AddAllToSelectedObjectList();
		if (MCommandType != CommonEnums.eCommandType.CorrectContours)
		{
			SetCommand(CommonEnums.eCommandType.Select);
		}
	}

	private void method_18(UnitPoint unitPoint_1, ref List<IDrawObject> list_0, ref SteelsCAM.DrawingGeometry.RectangleF rectangleF_2)
	{
		if (SelectionRectangle != null)
		{
			rectangleF_2 = SelectionRectangle.ScreenRect();
			SteelsCAM.DrawingGeometry.RectangleF rectangleF = SelectionRectangle.Selection(this);
			CommonEnums.SelectionRectangleType type = SelectionRectangle.Type;
			list_0 = ((rectangleF != SteelsCAM.DrawingGeometry.RectangleF.Empty) ? DataModel.GetHitObjects(rectangleF, type) : dataModel_0.GetHitObjects(this, unitPoint_1));
			if (CommandType != CommonEnums.eCommandType.ZoomWindow && !(icommand_1 is ZoomWindowCommand) && !method_19())
			{
				SelectionRectangle = null;
			}
		}
	}

	private bool method_19()
	{
		if (!(this is WPFCamCanvas wPFCamCanvas))
		{
			return false;
		}
		bool flag = false;
		if (wPFCamCanvas.CurrentCommand is SelectCommand)
		{
			SelectCommand selectCommand = wPFCamCanvas.CurrentCommand as SelectCommand;
			flag = selectCommand.ParentCommand != null && selectCommand.ParentCommand is CutEdgeNotCutEdgeCommandV2;
		}
		if (!wPFCamCanvas.IsBevelEdgeSelectionModeOn && !flag)
		{
			return false;
		}
		return true;
	}

	protected void SetViewRectLocationWithCanvasHeightWidth(SteelsCAM.DrawingGeometry.PointF pointF_0)
	{
		MViewRect.Location = pointF_0;
		MViewRect.Width = Width;
		MViewRect.Height = Height;
	}

	public void UpdateCanvasOnSizeChange()
	{
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_ = new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, RenderSize.Width, RenderSize.Height);
		if (!rectangleF_.IsEmpty)
		{
			method_20(rectangleF_);
		}
	}

	private void method_20(SteelsCAM.DrawingGeometry.RectangleF rectangleF_2)
	{
		MCoOrdinateSystem.SetInitialRectangle(rectangleF_2);
		MCoOrdinateSystem.SetUnitRectangle(new SteelsCAM.DrawingGeometry.RectangleF((0.0 - rectangleF_2.Width) / 2.0, (0.0 - rectangleF_2.Height) / 2.0, rectangleF_2.Width, rectangleF_2.Height));
	}

	protected SteelsCAM.DrawingGeometry.RectangleF GetCanvasViewArea()
	{
		return MCoOrdinateSystem.GetViewRectangle();
	}

	public void ZoomPercentage(int int_0)
	{
		MCoOrdinateSystem.ZoomingFactorInPercentage = int_0;
		MCoOrdinateSystem.ZoomPercentage(int_0);
		DoInvalidate();
	}

	public void ZoomNormal(bool bool_6)
	{
		MCoOrdinateSystem.ZoomNormal();
		if (bool_6)
		{
			DoInvalidate();
		}
	}

	protected void DrawIfNewObject()
	{
		if (CanDrawNewDrawingObject())
		{
			MNewDrawingObject.Draw(this);
		}
	}

	protected void DrawOriginPoint()
	{
		new OriginSnapPoint(this, OriginPoint).DrawGeometry(CommonEnums.eDrawingColorType.OriginPointColor, this, bool_1: false);
	}

	public bool CanDrawNewDrawingObject()
	{
		if (MNewDrawingObject == null)
		{
			return false;
		}
		return true;
	}

	public void DoInvalidate()
	{
		if (!(this is WPFCamCanvas))
		{
			Dispatcher.EnsureUIThread(InvalidateVisual);
		}
		if (eventHandler_1 != null)
		{
			eventHandler_1(this, null);
		}
	}

	public void InvalidateCanvasPosition()
	{
		if (eventHandler_2 != null)
		{
			eventHandler_2(this, null);
		}
	}

	protected void DrawLayersAndObjects()
	{
		if (DataModel != null)
		{
			if (DataModel.ImageLayer != null)
			{
				DataModel.ImageLayer.Draw(this);
			}
			DataModel.CanvasLayers.ForEach((ICanvasLayer icanvasLayer_0) =>
			{
				icanvasLayer_0.Draw(this);
			});
			if (DataModel.DimensionLayer != null)
			{
				DataModel.DimensionLayer.Draw(this);
			}
			if (DataModel.BackgroundLayer != null)
			{
				DataModel.BackgroundLayer.Draw(this);
			}
			if (DataModel.CrossHairLinesLayer != null)
			{
				DataModel.CrossHairLinesLayer.Draw(this);
			}
			if (DataModel.TemporaryLayer != null)
			{
				DataModel.TemporaryLayer.Draw(this);
			}
		}
	}

	protected void QuickDrawLayersAndObjects()
	{
		if (DataModel != null)
		{
			if (DataModel.BackgroundLayer != null)
			{
				DataModel.BackgroundLayer.Draw(this);
			}
			DataModel.CanvasLayers.ForEach((ICanvasLayer icanvasLayer_0) =>
			{
				icanvasLayer_0.QuickDraw(this);
			});
		}
	}

	public virtual void UpdateConfiguration()
	{
		ObjConfiguration = Configuration.GetConfiguration();
		SetSizeOfCanvas(new System.Windows.Size(ObjConfiguration.SheetWidth, ObjConfiguration.SheetHeight));
		CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
		System.Windows.Forms.Application.CurrentInputLanguage = InputLanguage.FromCulture(Thread.CurrentThread.CurrentUICulture);
		DoInvalidate();
	}

	private void method_21()
	{
		MCoOrdinateSystem.ZoomOut();
		DoInvalidate();
	}

	private void method_22()
	{
		MCoOrdinateSystem.ZoomIn();
		DoInvalidate();
	}

	private void method_23()
	{
		DeleteSelectedObjets();
	}

	protected void SelectMode_MouseMove(UnitPoint unitPoint_1)
	{
	}

	public virtual void MoveMode_MouseMove(UnitPoint unitPoint_1)
	{
		if (MCommandHelper.HandleMouseMoveForMove(unitPoint_1))
		{
			DoInvalidate();
		}
	}

	private void method_24(UnitPoint unitPoint_1)
	{
		MNewDrawingObject.OnMouseMove(this, unitPoint_1);
		DoInvalidate();
	}

	private void method_25(UnitPoint unitPoint_1)
	{
		if (MNewDrawingObject != null)
		{
			MNewDrawingObject.OnMouseMove(this, unitPoint_1);
			SetStatusBarMessage(MNewDrawingObject.GetInfoAsString());
			DoInvalidate();
		}
	}

	private void method_26(UnitPoint unitPoint_1)
	{
		MoveMode_MouseMove(unitPoint_1);
	}

	public void CheckClosedShape(double double_0)
	{
		method_27(double_0);
	}

	public bool IsClosedShape(double double_0, ref List<IShapeParameter> list_0)
	{
		if (!method_16())
		{
			Common.ShowMessage(GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return false;
		}
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(new List<IDrawObject>(DataModel.SelectedObjects), double_0, ref list_0);
		DataModel.RemoveSelectedObjects();
		DataModel.DeselectedAllShapes();
		if (closedShapes.Count > 0 && list_0.Count <= 0)
		{
			try
			{
				CAMShapeTool cAMShapeTool = new CAMShapeTool(closedShapes, MarkingHelper.GetMarkingShapes(DataModel.SelectedObjects.ToList()), OpenShapeHelper.GetOpenShapes(DataModel.SelectedObjects.ToList()));
				if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
				{
					Common.ShowMessage(GetUIMessage("SHAPE_IS_CLOSED"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				return true;
			}
			catch (CustomException ex)
			{
				_ = ex.Shapes;
				Common.ShowMessage(ex.Message, GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
			catch (Exception)
			{
				Common.ShowMessage(GetUIMessage("CAM_SHAPE_CHECK_EEROR"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return false;
			}
		}
		Common.ShowMessage(GetUIMessage("CAM_SHAPE_CHECK_EEROR"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		return false;
	}

	private void method_27(double double_0)
	{
		if (!method_16())
		{
			Common.ShowMessage(GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(new List<IDrawObject>(DataModel.SelectedObjects), double_0);
		if (closedShapes.Count <= 0)
		{
			Common.ShowMessage(GetUIMessage("CAM_SHAPE_CHECK_EEROR"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		DataModel.RemoveSelectedObjects();
		DataModel.DeselectedAllShapes();
		try
		{
			CAMShapeTool cAMShapeTool = new CAMShapeTool(closedShapes, MarkingHelper.GetMarkingShapes(DataModel.SelectedObjects.ToList()), OpenShapeHelper.GetOpenShapes(DataModel.SelectedObjects.ToList()));
			if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
			{
				Common.ShowMessage(GetUIMessage("SHAPE_IS_CLOSED"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}
		catch (CustomException ex)
		{
			_ = ex.Shapes;
			Common.ShowMessage(ex.Message, GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		catch (Exception)
		{
			Common.ShowMessage(GetUIMessage("CAM_SHAPE_CHECK_EEROR"), GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public void CheckClosedShape()
	{
		method_27(0.5);
	}

	public string GetUIMessage(string string_4)
	{
		CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
		return objResourceManager.GetString(string_4, CurrentUICulture);
	}

	public string GetStatusBarMessage(string string_4)
	{
		CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
		return objStatusBarMessagesResourceManager.GetString(string_4, CurrentUICulture);
	}

	public CAMShapeTool CreateCAMShape()
	{
		CAMShapeTool cAMShapeTool = null;
		if (!method_16())
		{
			return cAMShapeTool;
		}
		List<IDrawObject> list = new List<IDrawObject>(DataModel.SelectedObjects);
		list.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool);
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(new List<IDrawObject>(list));
		if (closedShapes.Count <= 0)
		{
			return cAMShapeTool;
		}
		try
		{
			CAMShapeTool cAMShapeTool2 = new CAMShapeTool(closedShapes, MarkingHelper.GetMarkingShapes(list), OpenShapeHelper.GetOpenShapes(list));
			return (cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null) ? cAMShapeTool2 : cAMShapeTool;
		}
		catch (Exception)
		{
			return cAMShapeTool;
		}
	}

	public CAMShapeTool CreateCAMShape(List<IDrawObject> list_0)
	{
		CAMShapeTool cAMShapeTool = null;
		list_0.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.MText || idrawObject_0.ObjectType == CommonEnums.eShape.Text || idrawObject_0.ObjectType == CommonEnums.eShape.Insert || idrawObject_0.ObjectType == CommonEnums.eShape.Dimension || idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool);
		List<CloseShapeTool> closedShapes = CloseShapeTool.GetClosedShapes(new List<IDrawObject>(list_0));
		if (closedShapes.Count <= 0)
		{
			return cAMShapeTool;
		}
		try
		{
			CAMShapeTool cAMShapeTool2 = new CAMShapeTool(closedShapes, MarkingHelper.GetMarkingShapes(list_0), OpenShapeHelper.GetOpenShapes(list_0));
			return (cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer != null) ? cAMShapeTool2 : cAMShapeTool;
		}
		catch (Exception)
		{
			return cAMShapeTool;
		}
	}

	public bool SaveCadCommon(ref string string_4, List<IDrawObject> list_0 = null, bool bool_6 = false)
	{
		bool pipe = string.Equals(Path.GetExtension(FileName), ".PIPE", StringComparison.OrdinalIgnoreCase);
		var types = pipe ? new[] { CommonEnums.FileExtension.PIPE, CommonEnums.FileExtension.DXF }
			: new[] { CommonEnums.FileExtension.DXF };
		bool hasExistingFile = File.Exists(FileName);
		string directory = hasExistingFile ? Path.GetDirectoryName(FileName) : ConfigurationSettings.OpenFileDialogFolderPath;
		string name = pipe || hasExistingFile ? Path.GetFileNameWithoutExtension(FileName) : string.Empty;
		string selectedFile = FileManager.SelectWindowsSaveFile(directory, name, types);
		if (selectedFile == null)
		{
			return false;
		}
		FileName = selectedFile;
		try
		{
			if (list_0 == null)
			{
				DataModel.Save(FileName);
			}
			else
			{
				List<DimensionToolV7> list2 = new List<DimensionToolV7>();
				for (int i = 0; i < list_0.Count; i++)
				{
					IDrawObject idrawObject_ = list_0[i];
					List<DimensionToolV7> list3 = DimensionHelper.FindAssociatedDimensions(this, idrawObject_);
					if (list3.IsNullOrEmpty())
					{
						continue;
					}
					for (int j = 0; j < list3.Count; j++)
					{
						DimensionToolV7 dimensionToolV7_0 = list3[j];
						if (!list2.Exists((DimensionToolV7 dimensionToolV) => dimensionToolV == dimensionToolV7_0) && !list_0.Exists((IDrawObject drawObject) => drawObject == dimensionToolV7_0))
						{
							list2.Add(dimensionToolV7_0);
						}
					}
				}
				if (!list2.IsNullOrEmpty())
				{
					list_0.AddRange(list2);
				}
				DataModel.Save(FileName, list_0);
			}
			string_4 = FileName;
			return true;
		}
		catch (Exception ex)
		{
			ExceptionHelper.LogError(ex);
			Common.ShowMessageRemoveInFuture(ex.Message, "CCA_FILE_EXPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		return false;
	}

	private string method_28()
	{
		string text = "SteelsCAM-1";
		if (!string.IsNullOrEmpty(ConfigurationSettings.ExportDirectoryPath.Trim()))
		{
			int num = 0;
			bool flag;
			do
			{
				num++;
				flag = false;
				text = ((num >= 10) ? num.ToString() : ("0" + num));
				string value = text + "1";
				string[] files = Directory.GetFiles(ConfigurationSettings.ExportDirectoryPath.Trim());
				foreach (string path in files)
				{
					if (Path.GetFileNameWithoutExtension(path).Equals(text) || Path.GetFileNameWithoutExtension(path).Equals(value))
					{
						flag = true;
						break;
					}
				}
			}
			while (flag);
		}
		return text;
	}

	[Obsolete]
	private void method_29(bool bool_6)
	{
		string path = string.Empty;
		string text = string.Empty;
		string exportDirectoryPath = ConfigurationSettings.ExportDirectoryPath;
		bool exportEssiOnly = false;
		string fileName = method_28();
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "ESSI & PDF Files .mpg|*.mpg|ESSI Files .mpg|*.mpg|DXF Files .DXF|*.DXF|PDF Files .pdf|*.PDF|CAM Files .CAM|*.CAM|Excel Files .xlsx|*.xlsx";
		saveFileDialog.DefaultExt = "ESSI & PDF Files .mpg|*.mpg";
		saveFileDialog.FileName = fileName;
		using (SaveFileDialog saveFileDialog2 = saveFileDialog)
		{
			if (!string.IsNullOrEmpty(exportDirectoryPath))
			{
				saveFileDialog2.InitialDirectory = exportDirectoryPath;
			}
			if (saveFileDialog2.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			path = saveFileDialog2.FileName;
			text = Path.GetExtension(path).ToUpper();
			exportEssiOnly = saveFileDialog2.FilterIndex == 2;
		}
		try
		{
			if (text == GetUIMessage("DXF_FILE_EXT"))
			{
				GenerateDXFCommand generateDXFCommand = new GenerateDXFCommand();
				generateDXFCommand.IsQuickExport = true;
				generateDXFCommand.ExportDirectory = Path.GetDirectoryName(path);
				generateDXFCommand.ExportFileNameOnly = Path.GetFileNameWithoutExtension(path);
				SetCommand(generateDXFCommand);
				CurrentCommand.Execute();
				return;
			}
			if (!(text == GetUIMessage("ESSI_FILE_EXT")))
			{
				switch (text)
				{
				default:
					return;
				case ".PDF":
				{
					GeneratePDFCommand generatePDFCommand2 = new GeneratePDFCommand();
					generatePDFCommand2.IsQuickExport = true;
					generatePDFCommand2.ExportDirectory = Path.GetDirectoryName(path);
					generatePDFCommand2.ExportFileNameOnly = Path.GetFileNameWithoutExtension(path);
					SetCommand(generatePDFCommand2);
					CurrentCommand.Execute();
					return;
				}
				case ".XLSX":
				{
					GeneratePDFCommand generatePDFCommand = new GeneratePDFCommand(bool_5: true);
					generatePDFCommand.IsQuickExport = true;
					generatePDFCommand.ExportDirectory = Path.GetDirectoryName(path);
					generatePDFCommand.ExportFileNameOnly = Path.GetFileNameWithoutExtension(path);
					SetCommand(generatePDFCommand);
					CurrentCommand.Execute();
					return;
				}
				case ".CAM":
				{
					GenerateGCodeCommand generateGCodeCommand = new GenerateGCodeCommand();
					generateGCodeCommand.IsQuickExport = true;
					generateGCodeCommand.ExportDirectory = Path.GetDirectoryName(path);
					generateGCodeCommand.ExportFileNameOnly = Path.GetFileNameWithoutExtension(path);
					SetCommand(generateGCodeCommand);
					CurrentCommand.Execute();
					return;
				}
				case ".ESSI":
					break;
				}
			}
			GenerateESSICommand generateESSICommand = new GenerateESSICommand();
			generateESSICommand.IsQuickExport = false;
			generateESSICommand.ExportEssiOnly = exportEssiOnly;
			generateESSICommand.ExportDirectory = Path.GetDirectoryName(path);
			generateESSICommand.ExportFileNameOnly = Path.GetFileNameWithoutExtension(path);
			SetCommand(generateESSICommand);
			CurrentCommand.Execute();
		}
		catch (IOException ex)
		{
			Common.ShowMessageRemoveInFuture(ex.Message, "EXPORT_ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		catch (Exception ex2)
		{
			ExceptionHelper.LogError(ex2);
			Common.ShowMessageRemoveInFuture(ex2.Message, "EXPORT_ERROR", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public bool Save()
	{
		if (FileName == GetUIMessage("DEFAULT_FILE_NAME"))
		{
			SaveFileDialogWithPreview saveFileDialogWithPreview = new SaveFileDialogWithPreview(CurrentApplicationMode, CommonEnums.FileExtension.CCA);
			saveFileDialogWithPreview.FileName = FileName;
			saveFileDialogWithPreview.InitialDirectory = Path.GetDirectoryName(FileName);
			using SaveFileDialogWithPreview saveFileDialogWithPreview2 = saveFileDialogWithPreview;
			if (!saveFileDialogWithPreview2.ShowDialog().Value)
			{
				return false;
			}
			FileName = saveFileDialogWithPreview2.GetFilePath();
		}
		try
		{
			DataModel.Save(FileName);
			return true;
		}
		catch (Exception ex)
		{
			ExceptionHelper.LogError(ex);
			Common.ShowMessageRemoveInFuture(ex.Message, "CCA_FILE_EXPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		return false;
	}

	public void SaveToMyGallery(string string_4)
	{
		try
		{
			DataModel.Save(string_4);
			FileName = string_4;
			SetCommand(CommonEnums.eCommandType.Select);
		}
		catch (Exception ex)
		{
			ExceptionHelper.LogError(ex);
			Common.ShowMessageRemoveInFuture(ex.Message, "CCA_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public void Open()
	{
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Multiselect = false;
		openFileDialog.Filter = "CADCAM Files .CCA|*.CCA";
		using (OpenFileDialog openFileDialog2 = openFileDialog)
		{
			openFileDialog2.ShowDialog();
			if (openFileDialog2.FileName != string.Empty)
			{
				if (!File.Exists(openFileDialog2.FileName))
				{
					Common.ShowMessageRemoveInFuture("FILE_NOT_FOUND", "CCA_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					return;
				}
				DataModel.DeleteAllObject();
				try
				{
					SetShapes(DataModel.Open(openFileDialog2.FileName), bool_6: false);
					DataModel.UndoRedoBuffer.Dirty = false;
					IsDirty = false;
				}
				catch (Exception ex)
				{
					Common.ShowMessageRemoveInFuture(ex.Message, "CCA_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
				FileName = openFileDialog2.FileName;
			}
		}
		DoInvalidate();
	}

	public void OpenFromMyGallery(string string_4)
	{
		if (string_4 != string.Empty)
		{
			if (!File.Exists(string_4))
			{
				Common.ShowMessageRemoveInFuture("FILE_NOT_FOUND", "CCA_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			DataModel.DeleteAllObject();
			try
			{
				List<IDrawObject> list_ = DataModel.Open(string_4);
				SetShapes(list_, bool_6: false);
				DataModel.UndoRedoBuffer.Dirty = false;
				IsDirty = false;
			}
			catch (Exception ex)
			{
				Common.ShowMessageRemoveInFuture(ex.Message, "CCA_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			FileName = string_4;
			SetCommand(CommonEnums.eCommandType.Select);
		}
		DoInvalidate();
	}

	public void NewFile()
	{
		if (DataModel.DrawingObjects.Count > 0 && IsDirty)
		{
			switch (Common.ShowMessage(GetUIMessage("DO_YOU_WANT_TO_SAVE_FILE"), GetUIMessage("SAVE_FILE"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.Cancel:
				return;
			case DialogResult.Yes:
				if (Path.GetExtension(FileName).ToUpperInvariant() == GetUIMessage("DXF_FILE_EXT"))
				{
					SaveDXF(bool_6: false);
				}
				else
				{
					Save();
				}
				break;
			}
		}
		DataModel.DeleteAllObject();
		DataModel.UndoRedoBuffer.Clear();
		CoOrdinateSys.Reset();
		DoInvalidate();
		FileName = GetUIMessage("DEFAULT_FILE_NAME");
	}

	public bool NewFileWithExit()
	{
		if (DataModel.DrawingObjects.Count > 0)
		{
			switch (Common.ShowMessage(GetUIMessage("DO_YOU_WANT_TO_SAVE_FILE"), GetUIMessage("SAVE_FILE"), MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
			{
			case DialogResult.Cancel:
				return false;
			case DialogResult.Yes:
				if (Path.GetExtension(FileName).ToUpperInvariant() == GetUIMessage("DXF_FILE_EXT"))
				{
					SaveDXF(bool_6: false);
				}
				else
				{
					Save();
				}
				break;
			}
			DataModel.DeleteAllObject();
			CoOrdinateSys.Reset();
			DoInvalidate();
		}
		FileName = GetUIMessage("DEFAULT_FILE_NAME");
		return true;
	}

	public bool SaveDXF(bool bool_6, bool bool_7 = true)
	{
		if (!FileName.Contains(GetUIMessage("DXF_FILE_EXT")) || bool_6)
		{
			Path.GetDirectoryName(FileName);
			Path.GetFileName(FileName);
		}
		try
		{
			DataModel.Save(FileName);
			IsDirty = false;
			SetCommand(new SelectCommand());
			return true;
		}
		catch (Exception ex)
		{
			ExceptionHelper.LogError(ex);
			Common.ShowMessageRemoveInFuture(ex.Message, "DXF_FILE_EXPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		return false;
	}

	public void ReadDXF()
	{
		string string_ = string.Empty;
		OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Multiselect = false;
		openFileDialog.Filter = "DXF Files .DXF|*.DXF";
		using (OpenFileDialog openFileDialog2 = openFileDialog)
		{
			DialogResult dialogResult = openFileDialog2.ShowDialog();
			if (dialogResult == DialogResult.Cancel || openFileDialog2.FileName == string.Empty)
			{
				return;
			}
			string_ = openFileDialog2.FileName;
		}
		ReadDXF(string_);
	}

	public void ReadImageFile(string string_4)
	{
		if (string.IsNullOrEmpty(string_4))
		{
			Common.ShowMessageRemoveInFuture("DIRECTORY_PATH_ERROR", "IMAGE", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		if (!File.Exists(string_4))
		{
			Common.ShowMessageRemoveInFuture("FILE_NOT_FOUND", "IMAGE", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		BitmapImage bitmapImage = new BitmapImage(new Uri(string_4));
		SteelsCAM.DrawingGeometry.RectangleF rectangleF = new SteelsCAM.DrawingGeometry.RectangleF(0.0, 0.0, bitmapImage.Width, bitmapImage.Height);
		SelectionRectangle = new SelectionRectangle(new UnitPoint(0.0, 0.0))
		{
			EndPoint = MousePoint + new UnitPoint(rectangleF.Width, rectangleF.Height)
		};
		if (File.Exists(string_4))
		{
			if (Class1276.smethod_1(string_4))
			{
				(this as WPFCadCanvas).AddCadImage(string_4, SelectionRectangle.Selection(this));
			}
			if (SelectionRectangle != null)
			{
				SelectionRectangle.Reset();
			}
			SetCommand(new NoneCommand());
			DoInvalidate();
		}
	}

	public void ReadDXF(string string_4)
	{
		if (!File.Exists(string_4))
		{
			Common.ShowMessageRemoveInFuture("FILE_NOT_FOUND", "DXF_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		DataModel.DeleteAllObject();
		try
		{
			DataModel.UndoRedoBuffer.Clear();
			SetShapes(DataModel.Open(string_4), bool_6: true);
			FileName = string_4;
			DataModel.UndoRedoBuffer.Dirty = false;
			IsDirty = false;
			UpdateCanvasOnSizeChange();
		}
		catch (Exception ex)
		{
			ExceptionHelper.LogError(ex);
			Common.ShowMessageRemoveInFuture(ex.Message, "DXF_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		SetCommand(CommonEnums.eCommandType.Select);
	}

	public void ReadCCA(string string_4)
	{
		if (!File.Exists(string_4))
		{
			Common.ShowMessageRemoveInFuture("FILE_NOT_FOUND", "CCA_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		DataModel.DeleteAllObject();
		try
		{
			DataModel.UndoRedoBuffer.Clear();
			SetShapes(DataModel.Open(string_4), bool_6: true);
			FileName = string_4;
			DataModel.UndoRedoBuffer.Dirty = false;
			IsDirty = false;
		}
		catch (Exception ex)
		{
			ExceptionHelper.LogError(ex);
			Common.ShowMessageRemoveInFuture(ex.Message, "CCA_FILE_IMPORT", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		SetCommand(CommonEnums.eCommandType.Select);
	}

	public void SaveGCode()
	{
		SaveFileDialog saveFileDialog = new SaveFileDialog();
		saveFileDialog.Filter = "CAM Files .CAM|*.CAM";
		string fileName;
		using (SaveFileDialog saveFileDialog2 = saveFileDialog)
		{
			if (saveFileDialog2.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			fileName = saveFileDialog2.FileName;
		}
		GCodeExport.ExportToGCode(DataModel.DrawingObjects, fileName);
		SetCommand(CommonEnums.eCommandType.Select);
	}

	public void SetShapes(List<IDrawObject> list_0, bool bool_6)
	{
		lock (this)
		{
			ZoomNormal(bool_6: false);
			bool canCapture = DataModel.UndoRedoBuffer.CanCapture;
			DataModel.UndoRedoBuffer.CanCapture = false;
			if (bool_6)
			{
				SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
				UnitPoint unitPoint_0 = default;
				ref UnitPoint reference = ref unitPoint_0;
				reference = new UnitPoint(0.0 - boundingRectangle.X, 0.0 - boundingRectangle.Y);
				list_0.ForEach((IDrawObject idrawObject_0) =>
				{
					idrawObject_0.Move(unitPoint_0);
				});
				DataModel.AddObjects(DataModel.ActiveLayer, list_0);
			}
			else
			{
				DataModel.AddObjects(DataModel.ActiveLayer, list_0);
			}
			DataModel.UndoRedoBuffer.CanCapture = canCapture;
		}
	}

	public void SetDragOffset(double double_0, double double_1)
	{
		MCoOrdinateSystem.SetDragOffset(new SteelsCAM.DrawingGeometry.PointF(0.0 - double_0, 0.0 - double_1));
		DoInvalidate();
		InvalidateCanvasPosition();
	}

	private static Stream smethod_10(UIElement uielement_0, int int_0, int int_1, CommandEnums.ImageFormats imageFormats_0)
	{
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)uielement_0.RenderSize.Width, (int)uielement_0.RenderSize.Height, int_0, int_1, PixelFormats.Default);
		renderTargetBitmap.Render(uielement_0);
		BitmapEncoder bitmapEncoder = imageFormats_0 switch
		{
			CommandEnums.ImageFormats.PNG => (BitmapEncoder)new PngBitmapEncoder(), 
			CommandEnums.ImageFormats.JPG => new JpegBitmapEncoder(), 
			_ => new PngBitmapEncoder(), 
		};
		bitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		Stream stream = new MemoryStream();
		bitmapEncoder.Save(stream);
		stream.Close();
		return stream;
	}

	[Obsolete("Not in use anymore")]
	public void GrabScreenshot(Rectangle rectangle_0, string string_4)
	{
		UIElement uIElement = new UIElement();
		Matrix transformToDevice = PresentationSource.FromVisual(uIElement).CompositionTarget.TransformToDevice;
		double num = transformToDevice.M11 * 96.0;
		double num2 = transformToDevice.M22 * 96.0;
		smethod_10(uIElement, (int)num, (int)num2, CommandEnums.ImageFormats.BMP);
	}

	public void DeselectShapes()
	{
		DataModel.DeselectedAllShapes();
	}

	internal virtual void OnMouseLeftButtonDownDoubleClick(SteelsCAM.DrawingGeometry.PointF position)
	{
	}

	public virtual bool OnMouseRightButtonDown(object sender, MouseButtonEventArgs e) =>
		OnMouseRightButtonDown(GetMousePoint(e));

	internal virtual bool OnMouseRightButtonDown(SteelsCAM.DrawingGeometry.PointF position)
	{
		return false;
	}

	public void OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		var position = GetMousePoint(e);
		if (e.ClickCount > 1)
			OnMouseLeftButtonDownDoubleClick(position);
		else
			OnMouseLeftButtonDown(position);
	}

	internal void OnMouseLeftButtonDown(SteelsCAM.DrawingGeometry.PointF position)
	{
		method_15();
		MMouseDownPoint = position;
		MousePoint = GetMousePoint(MMouseDownPoint);
		IsDirty = true;
		CurrentCommand.Execute(MousePoint, CommandEnums.CommandSenderType.MouseDown);
		method_14();
	}

	public void OnMouseMove(object sender, System.Windows.Input.MouseEventArgs e) => OnMouseMove(GetMousePoint(e));

	internal void OnMouseMove(SteelsCAM.DrawingGeometry.PointF position)
	{
		try
		{
			if (bool_4)
			{
				UnitPoint unitPoint_ = MCoOrdinateSystem.ToUnit(position);
				UpdateMouseHoverList(unitPoint_);
				unitPoint_ = method_38(unitPoint_);
				MousePoint = unitPoint_;
				CurrentCommand.Execute(MousePoint, CommandEnums.CommandSenderType.MouseMove);
				if (HideCursorToolTip != null && !DataModel.SnapPointLayer.Objects.Any((IDrawObject idrawObject_0) => idrawObject_0.IsMouseHover))
				{
					HideCursorToolTip();
				}
				method_40();
			}
		}
		catch (Exception)
		{
		}
	}

	public void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton != MouseButton.Right)
			OnMouseLeftButtonUp(GetMousePoint(e));
	}

	internal void OnMouseLeftButtonUp(SteelsCAM.DrawingGeometry.PointF position)
	{
		method_15();
		if (GetType().Name.ToUpper() == "SIMULATORCANVAS")
		{
			return;
		}
		List<IDrawObject> list_ = null;
		SteelsCAM.DrawingGeometry.RectangleF rectangleF_ = SteelsCAM.DrawingGeometry.RectangleF.Empty;
		MMouseDownPoint = position;
		MousePoint = GetMousePoint(MMouseDownPoint);
		method_18(MousePoint, ref list_, ref rectangleF_);
		if (list_ == null)
		{
			list_ = dataModel_0.GetHitObjects(this, MousePoint);
		}
		if (this is WPFCamCanvas && list_ != null)
		{
			List<CAMShapeTool> list = DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
			List<IDrawObject> list2 = list_.ToList();
			list_.Clear();
			for (int i = 0; i < list2.Count; i++)
			{
				IDrawObject drawObject = list2[i];
				CAMShapeTool camshapeTool_0 = drawObject as CAMShapeTool;
				if (camshapeTool_0 != null && camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
				{
					List<CAMShapeTool> list_2 = list.Where((CAMShapeTool cAMShapeTool) => cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId).ToList();
					list.RemoveAll((CAMShapeTool cAMShapeTool) => list_2.Any((CAMShapeTool cAMShapeTool2) => cAMShapeTool2 == cAMShapeTool));
					list_.RemoveAll((IDrawObject idrawObject_0) => list_2.Any((CAMShapeTool cAMShapeTool) => cAMShapeTool == idrawObject_0));
					list_.AddRange(list_2);
				}
				else
				{
					list_.Add(drawObject);
				}
			}
		}
		CurrentCommand.Execute(MousePoint, list_, CommandEnums.CommandSenderType.MouseUp);
		if (mouseLeftButtonUpCallBackDelegate_0 != null)
		{
			mouseLeftButtonUpCallBackDelegate_0();
		}
	}

	public SteelsCAM.DrawingGeometry.PointF GetMousePoint(MouseButtonEventArgs mouseButtonEventArgs_0)
	{
		if (DirectXCanvas != null)
		{
			return new SteelsCAM.DrawingGeometry.PointF(DirectXCanvas.MousePoint.X, 0.0 - DirectXCanvas.MousePoint.Y);
		}
		System.Windows.Point position = mouseButtonEventArgs_0.GetPosition(this);
		return new SteelsCAM.DrawingGeometry.PointF(position.X, position.Y);
	}

	public SteelsCAM.DrawingGeometry.PointF GetMousePoint(System.Windows.Input.MouseEventArgs mouseEventArgs_0)
	{
		if (DirectXCanvas != null)
		{
			return new SteelsCAM.DrawingGeometry.PointF(DirectXCanvas.MousePoint.X, 0.0 - DirectXCanvas.MousePoint.Y);
		}
		System.Windows.Point position = mouseEventArgs_0.GetPosition(this);
		return new SteelsCAM.DrawingGeometry.PointF(position.X, position.Y);
	}

	protected UnitPoint GetMousePoint(SteelsCAM.DrawingGeometry.PointF pointF_0)
	{
		if (SnapPoint != null)
		{
			return SnapPoint.SnapPoint;
		}
		return MCoOrdinateSystem.ToUnit(MMouseDownPoint);
	}

	private UnitPoint method_30()
	{
		if (DirectXCanvas != null)
		{
			return DirectXCanvas.MousePoint;
		}
		System.Windows.Point position = Mouse.GetPosition(this);
		return MCoOrdinateSystem.ToUnit(new SteelsCAM.DrawingGeometry.PointF(position.X, position.Y));
	}

	public new System.Windows.Point PointToScreen(System.Windows.Point point_0)
	{
		if (DirectXCanvas != null)
		{
			var screenPoint = DirectXCanvas.PointToScreen(new Avalonia.Point(point_0.X, point_0.Y));
			return new System.Windows.Point(screenPoint.X, screenPoint.Y);
		}
		return base.PointToScreen(point_0);
	}

	public void OnKeyUpHandle(System.Windows.Input.KeyEventArgs keyEventArgs_0)
	{
		OnKeyUp(keyEventArgs_0);
	}

	protected override void OnKeyUp(System.Windows.Input.KeyEventArgs e)
	{
		base.OnKeyUp(e);
		if ((e.Key == Key.LeftCtrl || e.Key == Key.RightCtrl) && this is WPFCadCanvas && ConfigurationSettings.IsCrossHairLinesVisible)
		{
			DoInvalidate();
		}
		if (CurrentCommand is SelectCommand && this is WPFCamCanvas && (e.Key == Key.LeftCtrl || e.Key == Key.RightCtrl) && DataModel.SelectedCount > 0)
		{
			SelectCommand selectCommand = CurrentCommand as SelectCommand;
			if ((this as WPFCamCanvas).IsBevelEdgeSelectionModeOn && selectCommand != null && selectCommand.ParentCommand == null)
			{
				SetCommand(new BevelCommand());
				CurrentCommand.Execute();
			}
			else if (selectCommand != null && selectCommand.ParentCommand != null && selectCommand.ParentCommand is DeleteBevelCommand)
			{
				selectCommand.ParentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
				selectCommand.ParentCommand.Execute();
			}
			else
			{
				SetCommand(new MoveCommand(CommonEnums.eCommandType.Move));
			}
		}
	}

	private bool method_31(Key key_0)
	{
		List<IDrawObject> list = DataModel.SelectedObjects.ToList();
		if (list.Count == 0)
		{
			return false;
		}
		SteelsCAM.DrawingGeometry.RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(DataModel.SelectedObjects.ToList());
		UnitPoint unitPoint = new UnitPoint(boundingRectangle.Left, boundingRectangle.Top);
		double double_ = 0.0;
		double double_2 = 0.0;
		double num = 1.0 * CommonConstants.MMScan;
		switch (key_0)
		{
		default:
			return false;
		case Key.Left:
			double_ = 0.0 - num;
			break;
		case Key.Up:
			double_2 = num;
			break;
		case Key.Right:
			double_ = num;
			break;
		case Key.Down:
			double_2 = 0.0 - num;
			break;
		}
		AllowDrop = false;
		SetCommand(new MoveCommand(CommonEnums.eCommandType.Move));
		CurrentCommand.Execute(unitPoint, CommandEnums.CommandSenderType.MouseDown);
		UnitPoint mousePoint = unitPoint + new UnitPoint(double_, double_2);
		CurrentCommand.Execute(mousePoint, CommandEnums.CommandSenderType.MouseMove);
		CurrentCommand.Execute(mousePoint, CommandEnums.CommandSenderType.MouseDown);
		AllowDrop = true;
		if (this is WPFCamCanvas)
		{
			list.ToList().ForEach(DataModel.AddObjectToSelectedList);
		}
		return true;
	}

	public void OnKeyDownHandle(System.Windows.Input.KeyEventArgs keyEventArgs_0)
	{
		OnKeyDown(keyEventArgs_0);
	}

	protected override void OnKeyDown(System.Windows.Input.KeyEventArgs e)
	{
		base.OnKeyDown(e);
		if ((!(CurrentCommand is DrawCommand) || (MCurrentShape != CommonEnums.eShape.PolyLine && MCurrentShape != CommonEnums.eShape.PolyBezierCurve && MCurrentShape != CommonEnums.eShape.Spline)) && CurrentCommand is MoveCommand && Keyboard.Modifiers == ModifierKeys.Control)
		{
			SetCommand(new SelectCommand());
			CurrentCommand.Execute();
		}
		switch (e.Key)
		{
		case Key.Escape:
			if (HideCursorImage != null)
			{
				HideCursorImage();
			}
			if (HideCursorToolTip != null)
			{
				HideCursorToolTip();
			}
			if (HideDrawingInputControl != null)
			{
				HideDrawingInputControl();
			}
			CurrentCommand.Cancel();
			SelectionRectangle = null;
			DeselectShapes();
			ClearSuggestedSnapPoint();
			MNewDrawingObject = null;
			MCommandHelper.HandleCancelMove();
			DataModel.ClearMouseHoverList();
			method_4();
			DoInvalidate();
			SetCommand(new NoneCommand());
			SetCurrentOperationStatus(CommonEnums.eOperationStatus.None);
			Focus();
			EnableMouseMove();
			e.Handled = true;
			break;
		case Key.Return:
			if (!(CurrentCommand is TrimCommand) && !(CurrentCommand is ExtendCommand))
			{
				if (this is WPFCamCanvas && CurrentCommand is RemnantCommand)
				{
					RemnantCommand remnantCommand = CurrentCommand as RemnantCommand;
					remnantCommand.CompleteCurrentRemnant();
					e.Handled = true;
				}
				CurrentCommand.Execute(MousePoint, CommandEnums.KeySenderType.KeyDown, e.Key);
			}
			else
			{
				CurrentCommand.Execute();
			}
			break;
		case Key.A:
			if (Keyboard.Modifiers != ModifierKeys.Control)
			{
				break;
			}
			SelectAll();
			if (this is WPFCamCanvas)
			{
				if ((this as WPFCamCanvas).IsBevelEdgeSelectionModeOn)
				{
					SetCommand(new BevelCommand());
					(CurrentCommand as SelectCommand).ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
					CurrentCommand.Execute();
				}
				else if (!DataModel.SelectedObjects.IsNullOrEmpty())
				{
					SetCommand(new MoveCommand(CommonEnums.eCommandType.Move));
				}
				DoInvalidate();
			}
			e.Handled = true;
			break;
		case Key.End:
			RotateShapesOnKeyPress(isReverseRotate: true);
			e.Handled = true;
			break;
		case Key.Home:
			RotateShapesOnKeyPress(isReverseRotate: false);
			e.Handled = true;
			break;
		case Key.Left:
		case Key.Up:
		case Key.Right:
		case Key.Down:
			e.Handled = method_31(e.Key);
			break;
		case Key.Delete:
		{
			DeleteCommand deleteCommand = new DeleteCommand();
			deleteCommand.OnManualNestingPartRemoved += eventHandler_0;
			SetCommand(deleteCommand);
			CurrentCommand.Execute();
			SetCommand(new NoneCommand());
			e.Handled = true;
			break;
		}
		case Key.D:
			if (Keyboard.Modifiers == ModifierKeys.Control)
			{
				if (CurrentCommand is TrimExtendCommand)
				{
					SetCurrentOperationStatus(CommandEnums.CommandStatus.TrimCompleted);
					SetCommand(new NoneCommand());
					e.Handled = true;
				}
				else if (CurrentCommand is LineToArcCommand)
				{
					SetCurrentOperationStatus(CommandEnums.CommandStatus.LineToArcSelectionDone);
					SetCommand(new NoneCommand());
					e.Handled = true;
				}
			}
			break;
		case Key.System:
			if (e.SystemKey == Key.F10)
			{
				TemporaryTrackSnapPointHelper.smethod_8(this);
				(CurrentCommand as BaseCommand).ShowCommandStatus();
			}
			e.Handled = true;
			break;
		case Key.LeftShift:
		case Key.RightShift:
			if (this is WPFCadCanvas)
			{
				CanRotateWithInterval = !CanRotateWithInterval;
				CanDrawStraight = false;
				if (!ConfigurationSettings.SnapPointSettings.IsAcquisitionModeAutomatic)
				{
					TemporaryTrackSnapPointHelper.smethod_1(this, SnapPoint, MousePoint);
				}
			}
			e.Handled = true;
			break;
		case Key.LeftCtrl:
		case Key.RightCtrl:
			if (this is WPFCadCanvas cadCanvas && ConfigurationSettings.IsCrossHairLinesVisible)
			{
				TemporaryTrackSnapPointHelper.InitializeCursorCrossHairLines(cadCanvas);
				DoInvalidate();
			}
			break;
		case Key.F8:
			if (this is WPFCadCanvas)
			{
				CanDrawStraight = !CanDrawStraight;
				CanRotateWithInterval = false;
			}
			else if (this is WPFCamCanvas)
			{
				CanDrawStraight = !CanDrawStraight;
			}
			e.Handled = true;
			break;
		case Key.F9:
			TemporaryTrackSnapPointHelper.smethod_0(this);
			e.Handled = true;
			break;
		}
	}

	public System.Drawing.SizeF GetMCanvasSizeInSizeF()
	{
		return new System.Drawing.SizeF((float)MCanvasSize.Width, (float)MCanvasSize.Height);
	}

	[Obsolete("Not in use anymore")]
	public byte[] GetScreenShot(FrameworkElement frameworkElement_0, double double_0, int int_0)
	{
		double height = frameworkElement_0.RenderSize.Height;
		double width = frameworkElement_0.RenderSize.Width;
		double num = height * double_0;
		double num2 = width * double_0;
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)num2, (int)num, 96.0, 96.0, PixelFormats.Pbgra32);
		VisualBrush brush = new VisualBrush(frameworkElement_0);
		DrawingVisual drawingVisual = new DrawingVisual();
		DrawingContext drawingContext = drawingVisual.RenderOpen();
		using (drawingContext)
		{
			drawingContext.PushTransform(new ScaleTransform(double_0, double_0));
			drawingContext.DrawRectangle(brush, null, new Rect(new System.Windows.Point(0.0, 0.0), new System.Windows.Point(width, height)));
		}
		renderTargetBitmap.Render(drawingVisual);
		JpegBitmapEncoder jpegBitmapEncoder = new JpegBitmapEncoder();
		jpegBitmapEncoder.QualityLevel = int_0;
		jpegBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using MemoryStream memoryStream = new MemoryStream();
		jpegBitmapEncoder.Save(memoryStream);
		return memoryStream.ToArray();
	}

	public void UpdateMouseHoverList(UnitPoint unitPoint_1)
	{
		if (!(this is WPFCadCanvas))
		{
			return;
		}
		DataModel.ClearMouseHoverList();
		IEnumerable<RTreeNode> enumerable = DataModel.ActiveLayer.RTree.Search(unitPoint_1.XWhole, unitPoint_1.YWhole, CoOrdinateSys.GetHitWidth());
		if (enumerable.IsNullOrEmpty())
		{
			return;
		}
		foreach (RTreeNode item in enumerable)
		{
			IDrawObject data = item.Data;
			if (ShapeFinder.smethod_21(this, data, unitPoint_1))
			{
				DataModel.AddToMouseHoverList(data);
			}
		}
	}

	public List<CAMShapeTool> GetSelectedCAMShapes()
	{
		return DataModel.SelectedObjects.Where((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool).Cast<CAMShapeTool>().ToList();
	}

	protected virtual void RotateShapesOnKeyPress(bool isReverseRotate)
	{
		if (this is WPFCadCanvas)
		{
			TemporaryTrackSnapPointHelper.ClearAllTrackingPointsAndObjects(this);
		}
		bool flag = false;
		List<IDrawObject> list = MCommandHelper.mCanvas.DataModel.SelectedObjects.ToList();
		if (list.IsNullOrEmpty())
		{
			flag = true;
			list = MCommandHelper.mCanvas.DataModel.BackgroundLayer.Objects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsSelected).ToList();
		}
		if (!list.IsNullOrEmpty())
		{
			List<IDrawObject> list_ = list.Where((IDrawObject idrawObject_0) => !(idrawObject_0 is DimensionToolV7)).ToList();
			UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleLight(list_));
			if (flag)
			{
				method_34(list, unitPoint_, isReverseRotate);
			}
			else
			{
				method_33(list, unitPoint_, isReverseRotate);
			}
			DoInvalidate();
		}
	}

	private void method_32(List<IDrawObject> list_0, UnitPoint unitPoint_1, bool bool_6)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		DataModel.UndoRedoBuffer.StartNewCommandBunch();
		double num = Common.RotationAngle;
		if (bool_6)
		{
			num = 0.0 - Common.RotationAngle;
		}
		List<DimensionToolV7> list = new List<DimensionToolV7>();
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject drawObject = list_0[i];
			if (drawObject == null)
			{
				continue;
			}
			RotationHelper.RotateShapeExtended(num, unitPoint_1, drawObject);
			if (drawObject.ObjectType == CommonEnums.eShape.Image)
			{
				DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateImageSingle(drawObject.Id, num, unitPoint_1));
				drawObject.UpdateInRTree();
				continue;
			}
			List<DimensionToolV7> list2 = DimensionHelper.FindAssociatedDimensions(this, drawObject);
			if (!list2.IsNullOrEmpty())
			{
				for (int j = 0; j < list2.Count; j++)
				{
					DimensionToolV7 dimensionToolV7_0 = list2[j];
					if (dimensionToolV7_0 != null && !list.Exists((DimensionToolV7 dimensionToolV) => dimensionToolV == dimensionToolV7_0))
					{
						dimensionToolV7_0.RotateDimension(num, unitPoint_1);
						list.Add(dimensionToolV7_0);
						DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionSingle(dimensionToolV7_0.Id, num, unitPoint_1));
						dimensionToolV7_0.UpdateInRTree();
					}
				}
			}
			DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateSingle((drawObject is CAMShapeTool) ? (drawObject as CAMShapeTool).UniqueID : drawObject.Id, num, unitPoint_1, bool_0: false));
			drawObject.UpdateInRTree();
		}
		DataModel.UpdateRTree();
		DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private void method_33(List<IDrawObject> list_0, UnitPoint unitPoint_1, bool bool_6)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		double num = Common.RotationAngle;
		if (bool_6)
		{
			num = 0.0 - Common.RotationAngle;
		}
		Dictionary<DimensionToolV7, object> dictionary = new Dictionary<DimensionToolV7, object>();
		foreach (IDrawObject item in list_0)
		{
			item.RotateShape(num, unitPoint_1);
			item.UpdateInRTree();
		}
		List<DimensionToolV7> allDimensionShapes = GetAllDimensionShapes();
		if (!allDimensionShapes.IsNullOrEmpty())
		{
			foreach (IDrawObject item2 in list_0)
			{
				List<DimensionToolV7> list = DimensionHelper.FindAssociatedDimensions(item2, allDimensionShapes);
				if (list.IsNullOrEmpty())
				{
					continue;
				}
				foreach (DimensionToolV7 item3 in list)
				{
					if (!dictionary.ContainsKey(item3))
					{
						dictionary.Add(item3, null);
					}
				}
			}
			if (!dictionary.IsNullOrEmpty())
			{
				foreach (DimensionToolV7 key in dictionary.Keys)
				{
					key.RotateDimension(num, unitPoint_1);
					key.UpdateInRTree();
				}
			}
		}
		DataModel.UpdateRTree();
		DataModel.UndoRedoBuffer.StartNewCommandBunch();
		DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateCAD(num, unitPoint_1, list_0));
		if (!dictionary.IsNullOrEmpty())
		{
			DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRotateDimensionV7(num, unitPoint_1, dictionary.Keys.ToList()));
		}
		DataModel.UndoRedoBuffer.CompleteCommandBunch();
		dictionary.Clear();
		dictionary = new Dictionary<DimensionToolV7, object>();
	}

	private void method_34(List<IDrawObject> list_0, UnitPoint unitPoint_1, bool bool_6)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		MoveCommand moveCommand = null;
		bool flag = false;
		if (this is WPFCadCanvas && CurrentCommand is MoveCommand)
		{
			moveCommand = CurrentCommand as MoveCommand;
			CommonEnums.eCommandType parentCommandType = moveCommand.ParentCommandType;
			if (parentCommandType == CommonEnums.eCommandType.Move || parentCommandType == CommonEnums.eCommandType.Copy)
			{
				flag = true;
			}
		}
		double num = Common.RotationAngle;
		if (bool_6)
		{
			num = 0.0 - Common.RotationAngle;
		}
		foreach (IDrawObject item in list_0)
		{
			item.RotateShape(num, unitPoint_1);
			if (flag)
			{
				item.IsRotateObject = true;
			}
		}
		if (moveCommand != null)
		{
			UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleLight(list_0));
			moveCommand.OffsetToMaintainReferencePointLocation = new UnitPoint(unitPoint_1.X - unitPoint.X, unitPoint_1.Y - unitPoint.Y);
			moveCommand.RotationAngle += num;
			moveCommand.RotationReferencePoint = unitPoint_1;
			moveCommand.MousePointAtTypeOfRotation = MousePoint;
		}
	}

	public void ShowBevelErrorMessage(bool bool_6, Window window_0)
	{
		Dispatcher.EnsureUIThreadSync(() =>
		{
			if (bool_6)
			{
				if (window_0 != null)
				{
					Common.ShowMessage(window_0, CommonFunction.GetUIMessage("TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
				else
				{
					Common.ShowMessage(CommonFunction.GetUIMessage("TOP_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			else if (window_0 != null)
			{
				Common.ShowMessage(window_0, CommonFunction.GetUIMessage("BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			else
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("BOTTOM_BEVEL_IS_NOT_POSSIBLE_FOR_GIVEN_PARAMETERS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		});
	}

	public System.Windows.Input.Cursor GetHourGlassCursor()
	{
		if (_HourGlassCursor == null)
		{
			_HourGlassCursor = CursorHelper.GetCursor(CommonEnums.CursorType.HourGlass);
		}
		return _HourGlassCursor;
	}

	public virtual void SetCursorAndImage()
	{
	}

	public virtual void SetCursor(CommonEnums.CursorType cursorType)
	{
	}

	public virtual CommonEnums.CursorType GetCursorType()
	{
		return CommonEnums.CursorType.None;
	}

	protected void SetCursorDx(CommonEnums.CursorType cursorType_0)
	{
		DirectXCanvas.CanvasD2D.SetCursor(cursorType_0);
	}

	public void SetSnapPointStatus()
	{
		IsAnySnapPointActive = ConfigurationSettings.SnapPointSettings.IsAnySnapPointActive();
	}

	public virtual SnapPointData GetSnapPoint(UnitPoint mousePoint)
	{
		return null;
	}

	public virtual CommonEnums.SnapPointMode GetSnapPointMode(IDrawObject drawingObject)
	{
		return CommonEnums.SnapPointMode.None;
	}

	public void ClearSnapPoint()
	{
		method_35(SnapPoint);
		SnapPoint = null;
	}

	public void ClearSuggestedSnapPoint()
	{
		ClearSnapPoint();
		SuggestedSnapPoint = null;
	}

	private void method_35(ISnapPoint isnapPoint_2)
	{
		if (isnapPoint_2 != null && isnapPoint_2.IsAcquired)
		{
			isnapPoint_2.IsAcquired = false;
			if (HideCursorImage != null)
			{
				HideCursorImage();
			}
		}
	}

	private ISnapPoint method_36(UnitPoint unitPoint_1)
	{
		if (SnapPointHelper.smethod_0(SuggestedSnapPoint.SnapPoint, unitPoint_1, CoOrdinateSys.CurrentSnapHitWidth))
		{
			return SuggestedSnapPoint;
		}
		return null;
	}

	private bool method_37()
	{
		if (ConfigurationSettings.SnapPointSettings.IsAcquisitionModeAutomatic && (ConfigurationSettings.SnapPointSettings.ExtensionSnapPointEnable || ConfigurationSettings.SnapPointSettings.TemporaryTrackSnapPointEnable))
		{
			return true;
		}
		return false;
	}

	private UnitPoint method_38(UnitPoint unitPoint_1)
	{
		if (!CurrentCommand.CaptureSnapPoint)
		{
			return unitPoint_1;
		}
		bool flag = false;
		bool flag2 = false;
		ISnapPoint snapPoint = SnapPoint;
		double currentSnapHitWidth = CoOrdinateSys.CurrentSnapHitWidth;
		CommonEnums.eApplicationMode eApplicationMode = ((!(this is WPFCadCanvas)) ? CommonEnums.eApplicationMode.CAM : CommonEnums.eApplicationMode.CAD);
		ISnapPoint snapPoint2 = null;
		SuggestedSnapPoint = null;
		SnapPointData snapPointData = (IsAnySnapPointActive ? GetSnapPoint(unitPoint_1) : null);
		if (snapPointData != null)
		{
			SuggestedSnapPoint = snapPointData.SnapPoint;
			snapPoint2 = method_36(unitPoint_1);
			if (snapPoint2 != null)
			{
				SuggestedSnapPoint = null;
			}
			if (snapPointData.Mode == CommonEnums.SnapPointMode.NonCalculative)
			{
				SuggestedSnapPoint = null;
			}
		}
		if (snapPoint2 == null)
		{
			snapPoint2 = ((!SnapPointHelper.smethod_0(OriginPoint, unitPoint_1, currentSnapHitWidth)) ? ((SnapPointBase)new GridSnapPoint(this, unitPoint_1)) : ((SnapPointBase)new OriginSnapPoint(this, OriginPoint)));
		}
		if (SnapPoint != null)
		{
			if (snapPoint2 != null)
			{
				bool flag3 = snapPoint2.Type == CommonEnums.SnapPointType.GridSnapPoint;
				bool flag4 = SnapPoint.Type == CommonEnums.SnapPointType.GridSnapPoint;
				if (!flag3 && !flag4 && SnapPointHelper.smethod_0(SnapPoint.SnapPoint, snapPoint2.SnapPoint, currentSnapHitWidth))
				{
					flag2 = true;
					snapPoint2 = SnapPoint;
				}
				if (snapPoint2.Type == SnapPoint.Type)
				{
					if (snapPoint2.SnapPoint != SnapPoint.SnapPoint)
					{
						SnapPoint = snapPoint2;
					}
				}
				else
				{
					if (!flag3)
					{
						flag = true;
					}
					SnapPoint = snapPoint2;
				}
			}
			else
			{
				SnapPoint = snapPoint2;
			}
		}
		else
		{
			SnapPoint = snapPoint2;
		}
		unitPoint_1 = SnapPoint.SnapPoint;
		if (flag)
		{
			if (ShowCursorImage != null)
			{
				SnapPoint.IsAcquired = true;
				ShowCursorImage(eApplicationMode, SnapPoint.SnapPoint.DrawingPoint, SnapPoint.Text);
			}
			if (eApplicationMode == CommonEnums.eApplicationMode.CAD && method_37())
			{
				TemporaryTrackSnapPointHelper.smethod_2(this, SnapPoint);
			}
		}
		else if (!flag2)
		{
			method_35(snapPoint);
		}
		return unitPoint_1;
	}

	public List<DimensionToolV7> GetAllDimensionShapes()
	{
		if (DataModel.DimensionLayer.Objects.IsNullOrEmpty())
		{
			return null;
		}
		return DataModel.DimensionLayer.Objects.OfType<DimensionToolV7>().ToList();
	}

	public List<IDrawObject> GetAllImages()
	{
		if (DataModel.ImageLayer.Objects.IsNullOrEmpty())
		{
			return null;
		}
		return DataModel.ImageLayer.Objects.ToList();
	}

	public virtual List<IDrawObject> GetObjectsForFitToWindow()
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (DataModel.SelectedCount > 0)
		{
			list = DataModel.SelectedObjects.ToList();
			List<IDrawObject> list2 = new List<IDrawObject>();
			for (int i = 0; i < list.Count; i++)
			{
				IDrawObject idrawObject_ = list[i];
				List<DimensionToolV7> list3 = DimensionHelper.FindAssociatedDimensions(this, idrawObject_);
				if (list3.IsNullOrEmpty())
				{
					continue;
				}
				if (list2.IsNullOrEmpty())
				{
					list2.AddRange(list3);
				}
				else
				{
					for (int j = 0; j < list3.Count; j++)
					{
						DimensionToolV7 dimensionToolV7_0 = list3[j];
						if (!list2.Exists((IDrawObject drawObject) => drawObject == dimensionToolV7_0))
						{
							list2.Add(dimensionToolV7_0);
						}
					}
				}
				list.AddRange(list2);
			}
		}
		else
		{
			list = GetAllLayerObjects();
		}
		return list;
	}

	public virtual List<IDrawObject> GetAllLayerObjects(params CommonEnums.CanvasLayers[] canvasLayers_0)
	{
		List<IDrawObject> list = new List<IDrawObject>();
		if (!canvasLayers_0.Any((CommonEnums.CanvasLayers canvasLayers) => canvasLayers == CommonEnums.CanvasLayers.DimensionLayer))
		{
			List<DimensionToolV7> allDimensionShapes = GetAllDimensionShapes();
			if (!allDimensionShapes.IsNullOrEmpty())
			{
				list.AddRange(allDimensionShapes);
			}
		}
		if (!canvasLayers_0.Any((CommonEnums.CanvasLayers canvasLayers) => canvasLayers == CommonEnums.CanvasLayers.ImageLayer))
		{
			List<IDrawObject> allImages = GetAllImages();
			if (!allImages.IsNullOrEmpty())
			{
				list.AddRange(allImages);
			}
		}
		list.AddRange(DataModel.DrawingObjects);
		return list;
	}

	public void UpdateOriginPoint(UnitPoint unitPoint_1)
	{
		method_39(unitPoint_1);
	}

	public void SetDefaultOriginPoint()
	{
		method_39(DefaultOriginPoint);
	}

	public bool HasDefaultOriginPoint()
	{
		return OriginPoint.EqualsInPrecision4(DefaultOriginPoint);
	}

	private void method_39(UnitPoint unitPoint_1)
	{
		Dispatcher.EnsureUIThreadSync(() =>
		{
			OriginPoint = unitPoint_1;
			if (DirectXCanvas is WPFCamCanvasDirect2D camSurface)
			{
				camSurface.SetRulerOrigin(unitPoint_1);
				return;
			}
			FixSizedRulerControlV7 attachedRuler = GetAttachedRuler(enumOrientation.orHorizontal);
			if (attachedRuler != null)
			{
				FixSizedRulerControlV7 attachedRuler2 = GetAttachedRuler(enumOrientation.orVertical);
				if (attachedRuler2 != null)
				{
					attachedRuler.OriginOffset = unitPoint_1.X;
					attachedRuler2.OriginOffset = unitPoint_1.Y;
				}
			}
		});
	}

	public virtual FixSizedRulerControlV7 GetAttachedRuler(enumOrientation type)
	{
		ZoomControl typedParent = WPFCommon.GetTypedParent<ZoomControl>(this);
		if (typedParent == null)
		{
			return null;
		}
		if (type == enumOrientation.orHorizontal)
		{
			return typedParent.LeftRuler as FixSizedRulerControlV7;
		}
		return typedParent.BottomRuler as FixSizedRulerControlV7;
	}

	private void method_40()
	{
		if (ShowDrawingInputControl != null && SnapPoint != null)
		{
			ShowDrawingInputControl(SnapPoint.SnapPoint.DrawingPoint);
		}
		else if (HideDrawingInputControl != null)
		{
			HideDrawingInputControl();
		}
	}

	public void DisableMouseMove()
	{
		bool_4 = false;
	}

	public void EnableMouseMove()
	{
		bool_4 = true;
	}

	[CompilerGenerated]
	private object method_41()
	{
		return GetValue(OriginPointProperty);
	}

	[CompilerGenerated]
	private void method_42()
	{
		OperationStatus?.Invoke(string.Empty);
	}

	[CompilerGenerated]
	private static bool smethod_11(IDrawObject idrawObject_0)
	{
		return !idrawObject_0.IsCloseShape;
	}

	[CompilerGenerated]
	private static ObjectForCorrectContour smethod_12(IDrawObject idrawObject_0)
	{
		return new ObjectForCorrectContour
		{
			Shape = idrawObject_0,
			StartPoint = idrawObject_0.ShapeParam.Points[0],
			EndPoint = idrawObject_0.ShapeParam.Points[idrawObject_0.ShapeParam.Points.Length - 1]
		};
	}

	[CompilerGenerated]
	private void method_43()
	{
		Focus();
	}

	[CompilerGenerated]
	private static string smethod_13(IDrawObject idrawObject_0)
	{
		if (!(idrawObject_0 is CAMShapeTool))
		{
			return idrawObject_0.Id;
		}
		return (idrawObject_0 as CAMShapeTool).UniqueID;
	}

	[CompilerGenerated]
	private static bool smethod_14(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsSelected;
	}

	[CompilerGenerated]
	private void method_44(ICanvasLayer icanvasLayer_0)
	{
		icanvasLayer_0.Draw(this);
	}

	[CompilerGenerated]
	private void method_45(ICanvasLayer icanvasLayer_0)
	{
		icanvasLayer_0.QuickDraw(this);
	}

	[CompilerGenerated]
	private static bool smethod_15(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_16(IDrawObject idrawObject_0)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.MText && idrawObject_0.ObjectType != CommonEnums.eShape.Text && idrawObject_0.ObjectType != CommonEnums.eShape.Insert && idrawObject_0.ObjectType != CommonEnums.eShape.Dimension)
		{
			return idrawObject_0.ObjectType == CommonEnums.eShape.ErrorTool;
		}
		return true;
	}

	[CompilerGenerated]
	private static bool smethod_17(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsMouseHover;
	}

	[CompilerGenerated]
	private static bool smethod_18(IDrawObject idrawObject_0)
	{
		return idrawObject_0 is CAMShapeTool;
	}

	[CompilerGenerated]
	private static bool smethod_19(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsSelected;
	}

	[CompilerGenerated]
	private static bool smethod_20(IDrawObject idrawObject_0)
	{
		return !(idrawObject_0 is DimensionToolV7);
	}

	[CompilerGenerated]
	private static bool smethod_21(CommonEnums.CanvasLayers canvasLayers_0)
	{
		return canvasLayers_0 == CommonEnums.CanvasLayers.DimensionLayer;
	}

	[CompilerGenerated]
	private static bool smethod_22(CommonEnums.CanvasLayers canvasLayers_0)
	{
		return canvasLayers_0 == CommonEnums.CanvasLayers.ImageLayer;
	}
}
