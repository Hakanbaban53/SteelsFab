using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.CadCam.WPFDrawingHelperForms.Base;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Base;
using SteelsCAM.CadCam.WPFDrawingHelperForms.DrawingInputControls.Property;

namespace SteelsCAM.CadCam.WPFDrawingHelperForms;

public partial class FrmPropertyDialogV2 : WindowBase, IComponentConnector
{
	[CompilerGenerated]
	private sealed class Class2343
	{
		public string string_0;

		public FrmPropertyDialogV2 frmPropertyDialogV2_0;

		public bool method_0(KeyValuePair<string, DrawingItem> keyValuePair_0)
		{
			if (keyValuePair_0.Key.StartsWith(frmPropertyDialogV2_0.ucDrawingPropertyInputControlBase_0.ShapeType.ToString()))
			{
				return keyValuePair_0.Value.ShapeType == string_0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private static class Class2344
	{
		public static CallSite<Func<CallSite, object, BaseInputParameterV2>> callSite_0;
	}

	[CompilerGenerated]
	private sealed class Class2345
	{
		public string string_0;

		public FrmPropertyDialogV2 frmPropertyDialogV2_0;

		public bool method_0(KeyValuePair<string, DrawingItem> keyValuePair_0)
		{
			if (keyValuePair_0.Key.StartsWith(frmPropertyDialogV2_0.ucDrawingPropertyInputControlBase_0.ShapeType.ToString()))
			{
				return keyValuePair_0.Value.ShapeType == string_0;
			}
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class Class2346
	{
		public TextParameter firstObjectfromList;

		public bool _003CGetTextPropertyControlWithMatchedValues_003Eb__1a(TextParameter x)
		{
			return x.Text.Equals(firstObjectfromList.Text);
		}

		public bool _003CGetTextPropertyControlWithMatchedValues_003Eb__1b(TextParameter x)
		{
			return x.FontSize.Equals(firstObjectfromList.FontSize);
		}

		public bool _003CGetTextPropertyControlWithMatchedValues_003Eb__1c(TextParameter x)
		{
			return x.TextWidth.Equals(firstObjectfromList.TextWidth);
		}

		public bool _003CGetTextPropertyControlWithMatchedValues_003Eb__1d(TextParameter x)
		{
			return x.ObliqueAngle.Equals(firstObjectfromList.ObliqueAngle);
		}

		public bool _003CGetTextPropertyControlWithMatchedValues_003Eb__1e(TextParameter x)
		{
			return x.Angle.Equals(firstObjectfromList.Angle);
		}

		public bool _003CGetTextPropertyControlWithMatchedValues_003Eb__1f(TextParameter x)
		{
			return x.FontStyle.Equals(firstObjectfromList.FontStyle);
		}

		public bool _003CGetTextPropertyControlWithMatchedValues_003Eb__20(TextParameter x)
		{
			return x.TextFont.FontFamily.Name.Equals(firstObjectfromList.TextFont.FontFamily.Name);
		}
	}

	[CompilerGenerated]
	private sealed class Class2347
	{
		public PointParameter firstPointParam;

		public bool _003CGetPointPropertyInputControlWithMatchedValue_003Eb__2a(PointParameter x)
		{
			return x.X.EqualsInPrecision4(firstPointParam.X);
		}

		public bool _003CGetPointPropertyInputControlWithMatchedValue_003Eb__2b(PointParameter x)
		{
			return x.Y.EqualsInPrecision4(firstPointParam.Y);
		}
	}

	[CompilerGenerated]
	private sealed class Class2348
	{
		public SplineParameter firstSpLineParam;

		public bool _003CGetSplinePropertyInputControlWithMatchedValue_003Eb__33(SplineParameter x)
		{
			return x.ControlPoints.Count.Equals(firstSpLineParam.ControlPoints.Count);
		}
	}

	[CompilerGenerated]
	private sealed class Class2349
	{
		public EllipseParameter firstEllipseParam;

		public bool _003CGetEllipsePropertyInputControlWithMatchedValue_003Eb__37(EllipseParameter x)
		{
			return x.CenterPoint.EqualsInPrecision4(firstEllipseParam.CenterPoint);
		}

		public bool _003CGetEllipsePropertyInputControlWithMatchedValue_003Eb__38(EllipseParameter x)
		{
			return x.XRadius.EqualsInPrecision4(firstEllipseParam.XRadius);
		}

		public bool _003CGetEllipsePropertyInputControlWithMatchedValue_003Eb__39(EllipseParameter x)
		{
			return x.YRadius.EqualsInPrecision4(firstEllipseParam.YRadius);
		}
	}

	[CompilerGenerated]
	private sealed class Class2350
	{
		public LineParameter firstLineParam;

		public bool _003CGetLinePropertyInputControlWithMatchedValue_003Eb__3f(LineParameter x)
		{
			return x.Angle.EqualsInPrecision4(firstLineParam.Angle);
		}

		public bool _003CGetLinePropertyInputControlWithMatchedValue_003Eb__40(LineParameter x)
		{
			return x.StartPoint.EqualsInPrecision4(firstLineParam.StartPoint);
		}

		public bool _003CGetLinePropertyInputControlWithMatchedValue_003Eb__41(LineParameter x)
		{
			return x.EndPoint.EqualsInPrecision4(firstLineParam.EndPoint);
		}

		public bool _003CGetLinePropertyInputControlWithMatchedValue_003Eb__42(LineParameter x)
		{
			return x.Length.EqualsInPrecision4(firstLineParam.Length);
		}
	}

	[CompilerGenerated]
	private sealed class Class2351
	{
		public RectangleParameter firstrectangleParam;

		public bool _003CGetRectanglePropertyInputControlWithMatchedValue_003Eb__49(RectangleParameter x)
		{
			return x.StartPoint.EqualsInPrecision4(firstrectangleParam.StartPoint);
		}

		public bool _003CGetRectanglePropertyInputControlWithMatchedValue_003Eb__4a(RectangleParameter x)
		{
			return x.Angle.EqualsInPrecision4(firstrectangleParam.Angle);
		}

		public bool _003CGetRectanglePropertyInputControlWithMatchedValue_003Eb__4b(RectangleParameter x)
		{
			return x.StartPoint.XWhole.EqualsInPrecision4(firstrectangleParam.StartPoint.XWhole);
		}

		public bool _003CGetRectanglePropertyInputControlWithMatchedValue_003Eb__4c(RectangleParameter x)
		{
			return x.StartPoint.YWhole.EqualsInPrecision4(firstrectangleParam.StartPoint.YWhole);
		}

		public bool _003CGetRectanglePropertyInputControlWithMatchedValue_003Eb__4d(RectangleParameter x)
		{
			return x.EndPoint.EqualsInPrecision4(firstrectangleParam.EndPoint);
		}

		public bool _003CGetRectanglePropertyInputControlWithMatchedValue_003Eb__4e(RectangleParameter x)
		{
			return x.EndPoint.XWhole.EqualsInPrecision4(firstrectangleParam.EndPoint.XWhole);
		}

		public bool _003CGetRectanglePropertyInputControlWithMatchedValue_003Eb__4f(RectangleParameter x)
		{
			return x.EndPoint.YWhole.EqualsInPrecision4(firstrectangleParam.EndPoint.YWhole);
		}

		public bool _003CGetRectanglePropertyInputControlWithMatchedValue_003Eb__50(RectangleParameter x)
		{
			return x.Height.EqualsInPrecision4(firstrectangleParam.Height);
		}

		public bool _003CGetRectanglePropertyInputControlWithMatchedValue_003Eb__51(RectangleParameter x)
		{
			return x.Width.EqualsInPrecision4(firstrectangleParam.Width);
		}
	}

	[CompilerGenerated]
	private sealed class Class2352
	{
		public CircleParameter firstCircleParam;

		public bool _003CGetCirclePropertyInputControlWithMatchedValue_003Eb__5d(CircleParameter x)
		{
			return x.CenterPoint.EqualsInPrecision4(firstCircleParam.CenterPoint);
		}

		public bool _003CGetCirclePropertyInputControlWithMatchedValue_003Eb__5e(CircleParameter x)
		{
			return x.Radius.EqualsInPrecision4(firstCircleParam.Radius);
		}
	}

	[CompilerGenerated]
	private sealed class Class2353
	{
		public PolygonParameter firstPolygonParam;

		public bool _003CGetPolygonPropertyInputControlWithMatchedValue_003Eb__63(PolygonParameter x)
		{
			return x.CenterPoint.EqualsInPrecision4(firstPolygonParam.CenterPoint);
		}

		public bool _003CGetPolygonPropertyInputControlWithMatchedValue_003Eb__64(PolygonParameter x)
		{
			return x.Radius.EqualsInPrecision4(firstPolygonParam.Radius);
		}

		public bool _003CGetPolygonPropertyInputControlWithMatchedValue_003Eb__65(PolygonParameter x)
		{
			return x.Sides.Equals(firstPolygonParam.Sides);
		}
	}

	[CompilerGenerated]
	private sealed class Class2354
	{
		public ArcParameter firstArcParam;

		public bool _003CGetArcPropertyInputControlWithMatchedValue_003Eb__6b(IShapeParameter x)
		{
			return ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).CenterPoint.EqualsInPrecision4(firstArcParam.CenterPoint);
		}

		public bool _003CGetArcPropertyInputControlWithMatchedValue_003Eb__6c(IShapeParameter x)
		{
			return ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).CenterPoint.XWhole.EqualsInPrecision4(firstArcParam.CenterPoint.XWhole);
		}

		public bool _003CGetArcPropertyInputControlWithMatchedValue_003Eb__6d(IShapeParameter x)
		{
			return ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).CenterPoint.YWhole.EqualsInPrecision4(firstArcParam.CenterPoint.YWhole);
		}

		public bool _003CGetArcPropertyInputControlWithMatchedValue_003Eb__6e(IShapeParameter x)
		{
			return ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).Radius.EqualsInPrecision4(firstArcParam.Radius);
		}

		public bool _003CGetArcPropertyInputControlWithMatchedValue_003Eb__6f(IShapeParameter x)
		{
			return ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).StartAngle.EqualsInPrecision4(firstArcParam.StartAngle);
		}

		public bool _003CGetArcPropertyInputControlWithMatchedValue_003Eb__70(IShapeParameter x)
		{
			return ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).EndAngle.EqualsInPrecision4(firstArcParam.EndAngle);
		}
	}

	[CompilerGenerated]
	private sealed class Class2355
	{
		public List<IShapeParameter> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			list_0.Add(idrawObject_0.ShapeParam);
		}
	}

	public const string All = "All";

	private UcPropertyGridControlBase ucPropertyGridControlBase_0;

	private UcDrawingPropertyInputControlBase ucDrawingPropertyInputControlBase_0;

	private bool bool_0;

	[CompilerGenerated]
	private IEnumerable<IDrawObject> ienumerable_0;

	[CompilerGenerated]
	private Dictionary<string, DrawingItem> dictionary_0;

	[CompilerGenerated]
	private WPFCommonCanvas wpfcommonCanvas_0;

	[CompilerGenerated]
	private bool bool_1;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, DrawingItem>, int> func_0;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, DrawingItem>, int> func_1;

	[CompilerGenerated]
	private static Func<IDrawObject, IShapeParameter> func_2;

	[CompilerGenerated]
	private static Func<IDrawObject, string> func_3;

	[CompilerGenerated]
	private static Func<IDrawObject, IShapeParameter> func_4;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, DrawingItem>, bool> func_5;

	public IEnumerable<IDrawObject> SelectedIDrawObjects
	{
		[CompilerGenerated]
		get
		{
			return ienumerable_0;
		}
		[CompilerGenerated]
		set
		{
			ienumerable_0 = value;
		}
	}

	public Dictionary<string, DrawingItem> SelectedDrawingItem
	{
		[CompilerGenerated]
		get
		{
			return dictionary_0;
		}
		[CompilerGenerated]
		set
		{
			dictionary_0 = value;
		}
	}

	public ObservableCollection<KeyValuePair<string, DrawingItem>> UpdateDrawingItems { get; } = new();

	public WPFCommonCanvas CurrentCanvas
	{
		[CompilerGenerated]
		get
		{
			return wpfcommonCanvas_0;
		}
		[CompilerGenerated]
		set
		{
			wpfcommonCanvas_0 = value;
		}
	}

	public UcDrawingPropertyInputControlBase CurrentControl => ucDrawingPropertyInputControlBase_0;

	public bool IsHidden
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

	public FrmPropertyDialogV2(WPFCadCanvas wpfcadCanvas_0, IEnumerable<IDrawObject> ienumerable_1)
	{
		InitializeComponent();
		DataContext = this;
		SelectedIDrawObjects = ienumerable_1;
		FocusManager.SetIsFocusScope(this, value: true);
		KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Cycle);
		Closed += FrmPropertyDialogV2_Closed;
		Activated += FrmPropertyDialogV2_Activated;
		CurrentCanvas = wpfcadCanvas_0;
	}

	private void FrmPropertyDialogV2_Activated(object sender, EventArgs e)
	{
		IsHidden = false;
	}

	private void FrmPropertyDialogV2_Closed(object sender, EventArgs e)
	{
		IsHidden = false;
		if (CurrentControl is UcDimensionInputControl ucDimensionInputControl)
		{
			ucDimensionInputControl.OnFirstPointButton -= method_9;
			ucDimensionInputControl.OnSecondPointButton -= method_10;
			ucDimensionInputControl.OnThirdPointButton -= method_11;
		}
	}

	private void Window_Loaded(object sender, RoutedEventArgs e)
	{
		Top = 200.0;
		Left = Owner.ActualWidth / 2.0 - ActualWidth / 2.0;
		SetButtonEvents(ucButtonsControl);
		method_6();
	}

	private void Window_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Escape)
		{
			DialogResult = false;
			Close();
		}
	}

	private void FrmPropertyDialogV2_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ButtonState == MouseButtonState.Pressed)
		{
			DragMove();
		}
	}

	private void BtnReset_Click(object sender, RoutedEventArgs e)
	{
		if (cmbSelectedObjects.SelectedItem == null)
		{
			return;
		}
		KeyValuePair<string, DrawingItem> keyValuePair_ = (KeyValuePair<string, DrawingItem>)cmbSelectedObjects.SelectedItem;
		if (ucDrawingPropertyInputControlBase_0 != null)
		{
			if (ucDrawingPropertyInputControlBase_0 is UcDimensionInputControl)
			{
				if (CurrentCanvas != null)
				{
					CurrentCanvas.NewDrawingObject = (CurrentCanvas.CurrentCommand as DimensionBaseCommand).ExistingObject;
				}
				UcDimensionInputControl ucDimensionInputControl = ucDrawingPropertyInputControlBase_0 as UcDimensionInputControl;
				CommonEnums.DimensionType dimensionType = ucDimensionInputControl.DimensionType;
				string string_0 = $"{CommonEnums.eShape.Dimension.ToString()}-{dimensionType}";
				UpdateDrawingItems.First((KeyValuePair<string, DrawingItem> keyValuePair) => keyValuePair.Key.StartsWith(ucDrawingPropertyInputControlBase_0.ShapeType.ToString()) && keyValuePair.Value.ShapeType == string_0).Value.MatchedObjectParameter = null;
				method_7(keyValuePair_);
			}
			else
			{
				UpdateDrawingItems.FirstOrDefault((KeyValuePair<string, DrawingItem> keyValuePair) => keyValuePair.Key.Equals(ucDrawingPropertyInputControlBase_0.ShapeType.ToString())).Value.MatchedObjectParameter = null;
				method_7(keyValuePair_);
			}
		}
		if (ucPropertyGridControlBase_0 != null)
		{
			UpdateDrawingItems.FirstOrDefault((KeyValuePair<string, DrawingItem> keyValuePair) => keyValuePair.Key.Equals(ucPropertyGridControlBase_0.ShapeType.ToString())).Value.MatchedObjectParameter = null;
			method_7(keyValuePair_);
		}
	}

	private void cmbSelectedObjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (cmbSelectedObjects.IsLoaded && sender is ComboBox { SelectedItem: not null } comboBox)
		{
			KeyValuePair<string, DrawingItem> keyValuePair_ = (KeyValuePair<string, DrawingItem>)comboBox.SelectedItem;
			if (keyValuePair_.Key.Equals("All"))
			{
				gridContainer.Children.Clear();
				method_1(bool_2: false);
			}
			else
			{
				method_1(bool_2: true);
				method_14();
				method_7(keyValuePair_);
			}
		}
	}

	private void method_1(bool bool_2)
	{
		BtnReset.IsEnabled = bool_2;
	}

	public void SetButtonEvents(UcButtonsControl ucButtonsControl_0)
	{
		if (ucButtonsControl_0 != null)
		{
			ucButtonsControl_0.OnOkButtonClcik -= method_3;
			ucButtonsControl_0.OnCancelButtonClcik -= method_4;
			ucButtonsControl_0.OnOkButtonClcik += method_3;
			ucButtonsControl_0.OnCancelButtonClcik += method_4;
		}
	}

	private Window method_2()
	{
		return Window.GetWindow(this);
	}

	private void method_3()
	{
		if (!IsValid())
		{
			return;
		}
		method_14();
		Window window = method_2();
		if (window != null)
		{
			try
			{
				window.DialogResult = true;
				IsHidden = false;
			}
			catch (InvalidOperationException)
			{
			}
			window.Close();
		}
	}

	private void method_4()
	{
		Window window = method_2();
		if (window != null)
		{
			try
			{
				window.DialogResult = false;
				IsHidden = false;
			}
			catch (InvalidOperationException)
			{
			}
			window.Close();
		}
	}

	public bool IsValid()
	{
		if (gridContainer.Children.Count == 0)
		{
			return true;
		}
		UIElement uIElement = gridContainer.Children[0];
		if (Validation.GetHasError(uIElement))
		{
			return false;
		}
		Control control = WPFCommon.GetTypedChild<Control>(uIElement).FirstOrDefault(Validation.GetHasError);
		if (control != null)
		{
			control.Focus();
			return false;
		}
		return true;
	}

	private string method_5(string string_0)
	{
		try
		{
			if (!string_0.StartsWith("Dimension"))
			{
				object obj = FindResource(string_0);
				return obj.ToString();
			}
			string[] array = string_0.Split(new string[1] { "-" }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Count() > 0)
			{
				object obj2 = FindResource(array[0]);
				return obj2.ToString();
			}
		}
		catch (Exception)
		{
		}
		return string.Empty;
	}

	private void method_6()
	{
		try
		{
			if (SelectedIDrawObjects == null || !SelectedIDrawObjects.Any())
			{
				return;
			}
			DrawingItem drawingItem = new DrawingItem();
			drawingItem.ObjectList = new List<IDrawObject>();
			drawingItem.ShapeTypeAsPerCulture = method_5("All");
			drawingItem.ShapeType = "All";
			drawingItem.Count = UpdateDrawingItems.Sum((KeyValuePair<string, DrawingItem> keyValuePair_0) => keyValuePair_0.Value.ObjectList.Count);
			DrawingItem value = drawingItem;
			var allShapes = new KeyValuePair<string, DrawingItem>("All", value);
			UpdateDrawingItems.Add(allShapes);
			foreach (IDrawObject selectedIDrawObject in SelectedIDrawObjects)
			{
				string text = smethod_2(selectedIDrawObject);
				var group = UpdateDrawingItems.FirstOrDefault(item => item.Key == text).Value;
				if (group == null)
				{
					DrawingItem drawingItem2 = new DrawingItem();
					drawingItem2.ObjectList = new List<IDrawObject> { selectedIDrawObject };
					drawingItem2.ShapeType = smethod_2(selectedIDrawObject);
					drawingItem2.Count = 1;
					drawingItem2.ShapeTypeAsPerCulture = method_5(text);
					DrawingItem drawingItem3 = drawingItem2;
					if (selectedIDrawObject is DimensionToolV7)
					{
						CommonEnums.DimensionType dimensionType = (selectedIDrawObject as DimensionToolV7).DimensionType;
						try
						{
							drawingItem3.ShapeTypeAsPerCulture = $"{method_5(CommonEnums.eShape.Dimension.ToString())}-{method_5(dimensionType.ToString())}";
						}
						catch (Exception)
						{
							drawingItem3.ShapeTypeAsPerCulture = $"{method_5(CommonEnums.eShape.Dimension.ToString())}-{dimensionType.ToString()}";
						}
					}
					UpdateDrawingItems.Add(new KeyValuePair<string, DrawingItem>(text, drawingItem3));
				}
				else
				{
					group.ObjectList.Add(selectedIDrawObject);
					group.Count = group.ObjectList.Count;
				}
			}
			method_15();
			if (UpdateDrawingItems.Count < 3)
			{
				UpdateDrawingItems.Remove(allShapes);
				if (UpdateDrawingItems.Count == 0)
				{
					method_4();
					return;
				}
			}
			else
			{
				allShapes.Value.Count = UpdateDrawingItems.Sum((KeyValuePair<string, DrawingItem> keyValuePair_0) => keyValuePair_0.Value.ObjectList.Count);
			}
			foreach (KeyValuePair<string, DrawingItem> item in UpdateDrawingItems)
			{
				item.Value.ShapeTypeAsPerCulture = FormatTextAsPerCulture(item.Value.ShapeTypeAsPerCulture, item.Value.Count);
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private static string smethod_2(IDrawObject idrawObject_0)
	{
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Dimension:
			if (idrawObject_0 is DimensionToolV7)
			{
				CommonEnums.DimensionType dimensionType = (idrawObject_0 as DimensionToolV7).DimensionType;
				return $"{CommonEnums.eShape.Dimension.ToString()}-{dimensionType.ToString()}";
			}
			return idrawObject_0.ObjectType.ToString();
		default:
			return idrawObject_0.ObjectType.ToString();
		case CommonEnums.eShape.Arc:
		case CommonEnums.eShape.Arc2:
		case CommonEnums.eShape.Arc3:
			return CommonEnums.eShape.Arc.ToString();
		}
	}

	public static string FormatTextAsPerCulture(string string_0, int int_0)
	{
		string arg = $"({int_0})";
		CommonEnums.eLanguare currentLanguage = Configuration.GetConfiguration().CurrentLanguage;
		if (currentLanguage == CommonEnums.eLanguare.Arabic)
		{
			string arg2 = '\u200f'.ToString(CultureInfo.InvariantCulture);
			return $"{string_0} {arg}{arg2}";
		}
		return $"{string_0} {arg}";
	}

	private void method_7(KeyValuePair<string, DrawingItem> keyValuePair_0)
	{
		List<IShapeParameter> list = keyValuePair_0.Value.ObjectList.Select((IDrawObject dObj) => dObj.ShapeParam).ToList();
		ucPropertyGridControlBase_0 = null;
		ucDrawingPropertyInputControlBase_0 = null;
		try
		{
			if (!list.Any())
			{
				return;
			}
			DrawingItem value = keyValuePair_0.Value;
			if (value.ShapeType.Equals(CommonEnums.eShape.Text.ToString()))
			{
				List<TextParameter> selectedObjectShapeParamList = list.Cast<TextParameter>().ToList();
				ucPropertyGridControlBase_0 = GetTextPropertyControlWithMatchedValues(selectedObjectShapeParamList, value.MatchedObjectParameter);
				if (ucPropertyGridControlBase_0 != null)
				{
					gridContainer.Children.Clear();
					gridContainer.Children.Add(ucPropertyGridControlBase_0);
				}
				return;
			}
			if (method_13(value))
			{
				method_1(bool_2: false);
				TextBlock textBlock = new TextBlock();
				textBlock.Text = CommonFunction.GetUIMessage("PROPERTY_NOT_SUPPORTED");
				TextBlock element = textBlock;
				gridContainer.Children.Clear();
				gridContainer.Children.Add(element);
				return;
			}
			ucDrawingPropertyInputControlBase_0 = GetInputControl(value, list, value.MatchedObjectParameter);
			if (ucDrawingPropertyInputControlBase_0 != null)
			{
				if (ucDrawingPropertyInputControlBase_0 is UcDimensionInputControl)
				{
					UcDimensionInputControl ucDimensionInputControl = ucDrawingPropertyInputControlBase_0 as UcDimensionInputControl;
					ucDimensionInputControl.OnFirstPointButton += method_9;
					ucDimensionInputControl.OnSecondPointButton += method_10;
					ucDimensionInputControl.OnThirdPointButton += method_11;
				}
				gridContainer.Children.Clear();
				gridContainer.Children.Add(ucDrawingPropertyInputControlBase_0);
				if (ucDrawingPropertyInputControlBase_0 is UcDimensionInputControl)
				{
					CommonEnums.DimensionType dimensionType = (ucDrawingPropertyInputControlBase_0 as UcDimensionInputControl).DimensionType;
					method_8(dimensionType, value);
				}
			}
		}
		catch (Exception exception_)
		{
			ExceptionHelper.LogError(exception_);
		}
	}

	private void method_8(CommonEnums.DimensionType dimensionType_0, DrawingItem drawingItem_0)
	{
		switch (dimensionType_0)
		{
		case CommonEnums.DimensionType.Angular:
		{
			IDrawObject idrawObject_4 = drawingItem_0.ObjectList.First();
			CurrentCanvas.SetCommand(new AngularDimensionCommand(bool_4: true, idrawObject_4.CloneDrawingObjectWithSameId() as DimensionToolV7, this));
			CurrentCanvas.CurrentCommand.Execute();
			break;
		}
		case CommonEnums.DimensionType.Align:
		{
			IDrawObject idrawObject_3 = drawingItem_0.ObjectList.First();
			CurrentCanvas.SetCommand(new AlignDimensionCommand(bool_4: true, idrawObject_3.CloneDrawingObjectWithSameId() as DimensionToolV7, this));
			CurrentCanvas.CurrentCommand.Execute();
			break;
		}
		case CommonEnums.DimensionType.Diameter:
		case CommonEnums.DimensionType.Radius:
		{
			IDrawObject idrawObject_2 = drawingItem_0.ObjectList.First();
			CurrentCanvas.SetCommand(new SmartDimensionCommand(bool_5: true, idrawObject_2.CloneDrawingObjectWithSameId() as DimensionToolV7, this));
			CurrentCanvas.CurrentCommand.Execute();
			break;
		}
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
		{
			IDrawObject idrawObject_ = drawingItem_0.ObjectList.First();
			CurrentCanvas.SetCommand(new LinearDimensionCommand(bool_5: true, idrawObject_.CloneDrawingObjectWithSameId() as DimensionToolV7, this));
			CurrentCanvas.CurrentCommand.Execute();
			break;
		}
		}
	}

	private void method_9(object object_0)
	{
		if (CurrentCanvas != null)
		{
			CurrentCanvas.CurrentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
			(CurrentCanvas.CurrentCommand as DimensionBaseCommand).UpdateRuntimeDimensionTool();
			method_12();
		}
	}

	private void method_10(object object_0)
	{
		if (CurrentCanvas != null)
		{
			CurrentCanvas.CurrentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
			(CurrentCanvas.CurrentCommand as DimensionBaseCommand).UpdateRuntimeDimensionTool();
			method_12();
		}
	}

	private void method_11(object object_0)
	{
		if (CurrentCanvas != null)
		{
			if (CurrentCanvas.CurrentCommand is SmartDimensionCommand)
			{
				CurrentCanvas.CurrentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
			}
			else
			{
				CurrentCanvas.CurrentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
			}
			(CurrentCanvas.CurrentCommand as DimensionBaseCommand).UpdateRuntimeDimensionTool();
			method_12();
		}
	}

	private void method_12()
	{
		Hide();
		IsHidden = true;
	}

	private bool method_13(DrawingItem drawingItem_0)
	{
		if (!drawingItem_0.ShapeType.Equals(CommonEnums.eShape.JoinTool.ToString()) && !drawingItem_0.ShapeType.Equals(CommonEnums.eShape.PolyLine.ToString()))
		{
			return drawingItem_0.ShapeType.Equals(CommonEnums.eShape.MText.ToString());
		}
		return true;
	}

	private void method_14()
	{
		if (ucPropertyGridControlBase_0 != null)
		{
			TextToolInputDataParameter textToolInputData = ((UcTextToolsInputShapeDialog)ucPropertyGridControlBase_0).TextToolInputData;
			UpdateDrawingItems.First((KeyValuePair<string, DrawingItem> keyValuePair_0) => keyValuePair_0.Key.Equals(ucPropertyGridControlBase_0.ShapeType.ToString())).Value.MatchedObjectParameter = textToolInputData;
		}
		else
		{
			if (ucDrawingPropertyInputControlBase_0 == null)
			{
				return;
			}
			BaseInputParameterV2 matchedObjectParameter = ucDrawingPropertyInputControlBase_0.InputParameter;
			if (ucDrawingPropertyInputControlBase_0 is UcDimensionInputControl)
			{
				CommonEnums.DimensionType dimensionType = (ucDrawingPropertyInputControlBase_0 as UcDimensionInputControl).DimensionType;
				string string_0 = $"{CommonEnums.eShape.Dimension.ToString()}-{dimensionType}";
				KeyValuePair<string, DrawingItem> keyValuePair = UpdateDrawingItems.First((KeyValuePair<string, DrawingItem> keyValuePair_0) => keyValuePair_0.Key.StartsWith(ucDrawingPropertyInputControlBase_0.ShapeType.ToString()) && keyValuePair_0.Value.ShapeType == string_0);
				method_16(dimensionType);
				keyValuePair.Value.MatchedObjectParameter = matchedObjectParameter;
			}
			else
			{
				UpdateDrawingItems.First((KeyValuePair<string, DrawingItem> keyValuePair_0) => keyValuePair_0.Key.Equals(ucDrawingPropertyInputControlBase_0.ShapeType.ToString())).Value.MatchedObjectParameter = matchedObjectParameter;
			}
		}
	}

	private static UcDrawingPropertyInputControlBase GetInputControl(DrawingItem selectedObject, List<IShapeParameter> selectedObjectShapeParamList, BaseInputParameterV2 existingParam)
	{
		IShapeParameter shapeParameter = selectedObjectShapeParamList.FirstOrDefault();
		if (shapeParameter == null)
		{
			return null;
		}
		if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Line.ToString()))
		{
			List<LineParameter> selectedObjectShapeParamList2 = selectedObjectShapeParamList.Cast<LineParameter>().ToList();
			return GetLinePropertyInputControlWithMatchedValue(selectedObjectShapeParamList2, existingParam);
		}
		if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Circle.ToString()))
		{
			List<CircleParameter> selectedObjectShapeParamList3 = selectedObjectShapeParamList.Cast<CircleParameter>().ToList();
			return GetCirclePropertyInputControlWithMatchedValue(selectedObjectShapeParamList3, existingParam);
		}
		if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Rectangle.ToString()))
		{
			List<RectangleParameter> selectedObjectShapeParamList4 = selectedObjectShapeParamList.Cast<RectangleParameter>().ToList();
			return GetRectanglePropertyInputControlWithMatchedValue(selectedObjectShapeParamList4, existingParam);
		}
		if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Polygon.ToString()))
		{
			List<PolygonParameter> selectedObjectShapeParamList5 = selectedObjectShapeParamList.Cast<PolygonParameter>().ToList();
			return GetPolygonPropertyInputControlWithMatchedValue(selectedObjectShapeParamList5, existingParam);
		}
		if (!selectedObject.ShapeType.Equals(CommonEnums.eShape.Arc.ToString()) && !selectedObject.ShapeType.Equals(CommonEnums.eShape.Arc3.ToString()) && !selectedObject.ShapeType.Equals(CommonEnums.eShape.Arc2.ToString()))
		{
			if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Ellipse.ToString()))
			{
				List<EllipseParameter> selectedObjectShapeParamList6 = selectedObjectShapeParamList.Cast<EllipseParameter>().ToList();
				return GetEllipsePropertyInputControlWithMatchedValue(selectedObjectShapeParamList6, existingParam);
			}
			if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Spline.ToString()))
			{
				List<SplineParameter> selectedObjectShapeParamList7 = selectedObjectShapeParamList.Cast<SplineParameter>().ToList();
				return GetSplinePropertyInputControlWithMatchedValue(selectedObjectShapeParamList7, existingParam);
			}
			if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Point.ToString()))
			{
				List<PointParameter> selectedObjectShapeParamList8 = selectedObjectShapeParamList.Cast<PointParameter>().ToList();
				return GetPointPropertyInputControlWithMatchedValue(selectedObjectShapeParamList8, existingParam);
			}
			if (selectedObject.ShapeType.StartsWith(CommonEnums.eShape.Dimension.ToString()))
			{
				List<DimensionParameterV7> dimensionParameterlist = selectedObjectShapeParamList.Cast<DimensionParameterV7>().ToList();
				if (selectedObject.ShapeType.Contains("-"))
				{
					return GetDimensionPropertyInputControlWithMatchedValue(dimensionParameterlist, existingParam);
				}
				return null;
			}
			return null;
		}
		return GetArcPropertyInputControlWithMatchedValue(selectedObjectShapeParamList, existingParam);
	}

	private static UcDrawingPropertyInputControlBase GetDimensionPropertyInputControlWithMatchedValue(List<DimensionParameterV7> dimensionParameterlist, BaseInputParameterV2 existingParam)
	{
		DimensionParameterV7 dimensionParameterV = dimensionParameterlist.FirstOrDefault();
		if (dimensionParameterV == null)
		{
			return null;
		}
		if (existingParam == null)
		{
			if (dimensionParameterlist.Count > 1)
			{
				return null;
			}
			if (dimensionParameterV is HorizontalDimensionParameter)
			{
				HorizontalDimensionParameter horizontalParam = dimensionParameterV as HorizontalDimensionParameter;
				DimensionInputParameter drawingObjectParameter = new DimensionInputParameter(horizontalParam);
				return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter);
			}
			if (dimensionParameterV is VerticalDimensionParameter)
			{
				VerticalDimensionParameter verticalParam = dimensionParameterV as VerticalDimensionParameter;
				DimensionInputParameter drawingObjectParameter2 = new DimensionInputParameter(verticalParam);
				return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter2);
			}
			if (dimensionParameterV is AlignDimensionParameter)
			{
				AlignDimensionParameter alignParam = dimensionParameterV as AlignDimensionParameter;
				DimensionInputParameter drawingObjectParameter3 = new DimensionInputParameter(alignParam);
				return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter3);
			}
			if (dimensionParameterV is AngularDimensionParameter)
			{
				AngularDimensionParameter angularParam = dimensionParameterV as AngularDimensionParameter;
				DimensionInputParameter drawingObjectParameter4 = new DimensionInputParameter(angularParam);
				return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter4);
			}
			if (dimensionParameterV is RadiusDimensionParameter)
			{
				RadiusDimensionParameter radiusParam = dimensionParameterV as RadiusDimensionParameter;
				DimensionInputParameter drawingObjectParameter5 = new DimensionInputParameter(radiusParam);
				return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter5);
			}
			if (dimensionParameterV is DiameterDimensionParameter)
			{
				DiameterDimensionParameter diameterParam = dimensionParameterV as DiameterDimensionParameter;
				DimensionInputParameter drawingObjectParameter6 = new DimensionInputParameter(diameterParam);
				return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter6);
			}
			return null;
		}
		return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, existingParam);
	}

	private UcPropertyGridControlBase GetTextPropertyControlWithMatchedValues(List<TextParameter> selectedObjectShapeParamList, BaseInputParameterV2 existinglineInputParam)
	{
		TextParameter firstObjectfromList = selectedObjectShapeParamList.FirstOrDefault();
		if (firstObjectfromList == null)
		{
			return null;
		}
		if (existinglineInputParam == null)
		{
			TextToolInputDataParameter textToolInputDataParameter = new TextToolInputDataParameter();
			if (selectedObjectShapeParamList.All((TextParameter x) => x.Text.Equals(firstObjectfromList.Text)))
			{
				textToolInputDataParameter.Text = firstObjectfromList.Text;
			}
			bool flag = selectedObjectShapeParamList.All((TextParameter x) => x.FontSize.Equals(firstObjectfromList.FontSize));
			textToolInputDataParameter.FontSize = (flag ? firstObjectfromList.FontSize : double.NaN);
			bool flag2 = selectedObjectShapeParamList.All((TextParameter x) => x.TextWidth.Equals(firstObjectfromList.TextWidth));
			textToolInputDataParameter.TextWidth = (flag2 ? firstObjectfromList.TextWidth : double.NaN);
			bool flag3 = selectedObjectShapeParamList.All((TextParameter x) => x.ObliqueAngle.Equals(firstObjectfromList.ObliqueAngle));
			textToolInputDataParameter.SkewAngle = (flag3 ? firstObjectfromList.ObliqueAngle : double.NaN);
			bool flag4 = selectedObjectShapeParamList.All((TextParameter x) => x.Angle.Equals(firstObjectfromList.Angle));
			textToolInputDataParameter.FontAngle = (flag4 ? firstObjectfromList.Angle : double.NaN);
			if (selectedObjectShapeParamList.All((TextParameter x) => x.FontStyle.Equals(firstObjectfromList.FontStyle)))
			{
				textToolInputDataParameter.FontStyleValue = firstObjectfromList.FontStyle.ToString();
				textToolInputDataParameter.FontStyle = firstObjectfromList.FontStyle;
			}
			if (selectedObjectShapeParamList.All((TextParameter x) => x.TextFont.FontFamily.Name.Equals(firstObjectfromList.TextFont.FontFamily.Name)))
			{
				textToolInputDataParameter.FontFamilyValue = firstObjectfromList.TextFont.FontFamily.Name;
				textToolInputDataParameter.FontFamily = firstObjectfromList.TextFont.FontFamily;
			}
			return new UcTextToolsInputShapeDialog(textToolInputDataParameter);
		}
		return new UcTextToolsInputShapeDialog(existinglineInputParam);
	}

	private static UcDrawingPropertyInputControlBase GetPointPropertyInputControlWithMatchedValue(List<PointParameter> selectedObjectShapeParamList, BaseInputParameterV2 existinglineInputParam)
	{
		PointParameter pointParameter = selectedObjectShapeParamList.FirstOrDefault();
		if (pointParameter == null)
		{
			return null;
		}
		if (existinglineInputParam == null)
		{
			PointParameter pointParameter2 = new PointParameter(UnitPoint.Null);
			PointParameter firstPointParam = pointParameter;
			if (selectedObjectShapeParamList.Count > 1)
			{
				if (selectedObjectShapeParamList.All((PointParameter x) => x.X.EqualsInPrecision4(firstPointParam.X)))
				{
					pointParameter2.X = firstPointParam.X;
				}
				if (selectedObjectShapeParamList.All((PointParameter x) => x.Y.EqualsInPrecision4(firstPointParam.Y)))
				{
					pointParameter2.Y = firstPointParam.Y;
				}
			}
			else
			{
				pointParameter2 = firstPointParam;
			}
			return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Point, new PointInputParameter(pointParameter2));
		}
		return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Point, existinglineInputParam);
	}

	private static UcDrawingPropertyInputControlBase GetSplinePropertyInputControlWithMatchedValue(List<SplineParameter> selectedObjectShapeParamList, BaseInputParameterV2 existinglineInputParam)
	{
		SplineParameter splineParameter = selectedObjectShapeParamList.FirstOrDefault();
		if (splineParameter == null)
		{
			return null;
		}
		if (existinglineInputParam == null)
		{
			SplineParameter splineParam = new SplineParameter(UnitPoint.Null);
			SplineParameter firstSpLineParam = splineParameter;
			if (selectedObjectShapeParamList.Count > 1)
			{
				if (selectedObjectShapeParamList.All((SplineParameter x) => x.ControlPoints.Count.Equals(firstSpLineParam.ControlPoints.Count)))
				{
					UcSplineInputControl ucSplineInputControl = (UcSplineInputControl)DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Spline, new SplineInputParameter(splineParam)
					{
						Select = -1
					});
					ucSplineInputControl.HasControlPointMatched = true;
					ucSplineInputControl.ControlPointsMatchCount = firstSpLineParam.ControlPoints.Count;
					return ucSplineInputControl;
				}
				return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Spline, new SplineInputParameter(splineParam)
				{
					Select = -1
				});
			}
			splineParam = new SplineParameter(firstSpLineParam);
			return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Spline, new SplineInputParameter(splineParam)
			{
				Select = 0
			});
		}
		return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Spline, existinglineInputParam);
	}

	private static UcDrawingPropertyInputControlBase GetEllipsePropertyInputControlWithMatchedValue(List<EllipseParameter> selectedObjectShapeParamList, BaseInputParameterV2 existinglineInputParam)
	{
		EllipseParameter ellipseParameter = selectedObjectShapeParamList.FirstOrDefault();
		if (ellipseParameter == null)
		{
			return null;
		}
		if (existinglineInputParam == null)
		{
			EllipseParameter ellipseParameter2 = new EllipseParameter(UnitPoint.Null);
			EllipseParameter firstEllipseParam = ellipseParameter;
			if (selectedObjectShapeParamList.Count > 1)
			{
				if (selectedObjectShapeParamList.All((EllipseParameter x) => x.CenterPoint.EqualsInPrecision4(firstEllipseParam.CenterPoint)))
				{
					ellipseParameter2.CenterPoint = firstEllipseParam.CenterPoint;
				}
				bool flag = selectedObjectShapeParamList.All((EllipseParameter x) => x.XRadius.EqualsInPrecision4(firstEllipseParam.XRadius));
				ellipseParameter2.XRadius = (flag ? firstEllipseParam.XRadius : double.PositiveInfinity);
				bool flag2 = selectedObjectShapeParamList.All((EllipseParameter x) => x.YRadius.EqualsInPrecision4(firstEllipseParam.YRadius));
				ellipseParameter2.YRadius = (flag2 ? firstEllipseParam.YRadius : double.PositiveInfinity);
			}
			else
			{
				ellipseParameter2 = firstEllipseParam;
			}
			return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Ellipse, new EllipseInputParameter(ellipseParameter2));
		}
		return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Ellipse, existinglineInputParam);
	}

	private static UcDrawingPropertyInputControlBase GetLinePropertyInputControlWithMatchedValue(List<LineParameter> selectedObjectShapeParamList, BaseInputParameterV2 existinglineInputParam)
	{
		LineParameter lineParameter = selectedObjectShapeParamList.FirstOrDefault();
		if (lineParameter == null)
		{
			return null;
		}
		if (existinglineInputParam == null)
		{
			LineParameter lineParameter2 = new LineParameter(UnitPoint.Null, UnitPoint.Null);
			LineParameter firstLineParam = lineParameter;
			if (selectedObjectShapeParamList.Count > 1)
			{
				bool flag = selectedObjectShapeParamList.All((LineParameter x) => x.Angle.EqualsInPrecision4(firstLineParam.Angle));
				lineParameter2.Angle = (flag ? firstLineParam.Angle : double.PositiveInfinity);
				if (selectedObjectShapeParamList.All((LineParameter x) => x.StartPoint.EqualsInPrecision4(firstLineParam.StartPoint)))
				{
					lineParameter2.StartPoint = firstLineParam.StartPoint;
				}
				if (selectedObjectShapeParamList.All((LineParameter x) => x.EndPoint.EqualsInPrecision4(firstLineParam.EndPoint)))
				{
					lineParameter2.EndPoint = firstLineParam.EndPoint;
				}
				if (selectedObjectShapeParamList.All((LineParameter x) => x.Length.EqualsInPrecision4(firstLineParam.Length)))
				{
					lineParameter2.Length = firstLineParam.Length;
				}
			}
			else
			{
				lineParameter2 = firstLineParam;
			}
			return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Line, new LineInputParameter(lineParameter2));
		}
		return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Line, existinglineInputParam);
	}

	private static UcDrawingPropertyInputControlBase GetRectanglePropertyInputControlWithMatchedValue(List<RectangleParameter> selectedObjectShapeParamList, BaseInputParameterV2 existingInputParam)
	{
		RectangleParameter rectangleParameter = selectedObjectShapeParamList.FirstOrDefault();
		if (rectangleParameter == null)
		{
			return null;
		}
		if (existingInputParam == null)
		{
			RectangleInputParameter rectangleInputParameter = new RectangleInputParameter();
			RectangleParameter firstrectangleParam = rectangleParameter;
			if (selectedObjectShapeParamList.Count > 1)
			{
				bool flag = selectedObjectShapeParamList.All((RectangleParameter x) => x.StartPoint.EqualsInPrecision4(firstrectangleParam.StartPoint));
				bool flag2 = selectedObjectShapeParamList.All((RectangleParameter x) => x.Angle.EqualsInPrecision4(firstrectangleParam.Angle));
				rectangleInputParameter.Angle = (flag2 ? firstrectangleParam.Angle : double.PositiveInfinity);
				if (flag)
				{
					rectangleInputParameter.StartPoint = firstrectangleParam.StartPoint;
				}
				else
				{
					double double_ = double.PositiveInfinity;
					double double_2 = double.PositiveInfinity;
					if (selectedObjectShapeParamList.All((RectangleParameter x) => x.StartPoint.XWhole.EqualsInPrecision4(firstrectangleParam.StartPoint.XWhole)))
					{
						double_ = firstrectangleParam.StartPoint.XWhole;
					}
					if (selectedObjectShapeParamList.All((RectangleParameter x) => x.StartPoint.YWhole.EqualsInPrecision4(firstrectangleParam.StartPoint.YWhole)))
					{
						double_2 = firstrectangleParam.StartPoint.YWhole;
					}
					rectangleInputParameter.StartPoint = new UnitPoint(double_, double_2);
				}
				if (selectedObjectShapeParamList.All((RectangleParameter x) => x.EndPoint.EqualsInPrecision4(firstrectangleParam.EndPoint)))
				{
					rectangleInputParameter.EndPoint = firstrectangleParam.EndPoint;
				}
				else
				{
					double double_3 = double.PositiveInfinity;
					double double_4 = double.PositiveInfinity;
					if (selectedObjectShapeParamList.All((RectangleParameter x) => x.EndPoint.XWhole.EqualsInPrecision4(firstrectangleParam.EndPoint.XWhole)))
					{
						double_3 = firstrectangleParam.EndPoint.XWhole;
					}
					if (selectedObjectShapeParamList.All((RectangleParameter x) => x.EndPoint.YWhole.EqualsInPrecision4(firstrectangleParam.EndPoint.YWhole)))
					{
						double_4 = firstrectangleParam.EndPoint.YWhole;
					}
					rectangleInputParameter.EndPoint = new UnitPoint(double_3, double_4);
				}
				bool flag3 = selectedObjectShapeParamList.All((RectangleParameter x) => x.Height.EqualsInPrecision4(firstrectangleParam.Height));
				rectangleInputParameter.Height = (flag3 ? firstrectangleParam.Height : double.PositiveInfinity);
				bool flag4 = selectedObjectShapeParamList.All((RectangleParameter x) => x.Width.EqualsInPrecision4(firstrectangleParam.Width));
				rectangleInputParameter.Width = (flag4 ? firstrectangleParam.Width : double.PositiveInfinity);
				return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Rectangle, new RectangleInputParameter(rectangleInputParameter));
			}
			RectangleParameter rectParam = new RectangleParameter(firstrectangleParam);
			return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Rectangle, new RectangleInputParameter(rectParam));
		}
		return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Rectangle, existingInputParam);
	}

	private static UcDrawingPropertyInputControlBase GetCirclePropertyInputControlWithMatchedValue(List<CircleParameter> selectedObjectShapeParamList, BaseInputParameterV2 existingInputParam)
	{
		CircleParameter circleParameter = selectedObjectShapeParamList.FirstOrDefault();
		if (circleParameter == null)
		{
			return null;
		}
		if (existingInputParam == null)
		{
			CircleParameter circleParameter2 = new CircleParameter(UnitPoint.Empty, 0.0);
			CircleParameter firstCircleParam = circleParameter;
			if (selectedObjectShapeParamList.Count > 1)
			{
				if (selectedObjectShapeParamList.All((CircleParameter x) => x.CenterPoint.EqualsInPrecision4(firstCircleParam.CenterPoint)))
				{
					circleParameter2.CenterPoint = firstCircleParam.CenterPoint;
				}
				bool flag = selectedObjectShapeParamList.All((CircleParameter x) => x.Radius.EqualsInPrecision4(firstCircleParam.Radius));
				circleParameter2.Radius = (flag ? firstCircleParam.Radius : double.PositiveInfinity);
			}
			else
			{
				circleParameter2 = firstCircleParam;
			}
			return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Circle, new CircleInputParameter(circleParameter2));
		}
		return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Circle, existingInputParam);
	}

	private static UcDrawingPropertyInputControlBase GetPolygonPropertyInputControlWithMatchedValue(List<PolygonParameter> selectedObjectShapeParamList, BaseInputParameterV2 existingInputParam)
	{
		PolygonParameter polygonParameter = selectedObjectShapeParamList.FirstOrDefault();
		if (polygonParameter == null)
		{
			return null;
		}
		if (existingInputParam == null)
		{
			PolygonParameter polygonParameter2 = new PolygonParameter(UnitPoint.Empty, 0.0, 0);
			PolygonParameter firstPolygonParam = polygonParameter;
			if (selectedObjectShapeParamList.Count > 1)
			{
				if (selectedObjectShapeParamList.All((PolygonParameter x) => x.CenterPoint.EqualsInPrecision4(firstPolygonParam.CenterPoint)))
				{
					polygonParameter2.CenterPoint = firstPolygonParam.CenterPoint;
				}
				bool flag = selectedObjectShapeParamList.All((PolygonParameter x) => x.Radius.EqualsInPrecision4(firstPolygonParam.Radius));
				polygonParameter2.Radius = (flag ? firstPolygonParam.Radius : double.PositiveInfinity);
				if (selectedObjectShapeParamList.All((PolygonParameter x) => x.Sides.Equals(firstPolygonParam.Sides)))
				{
					polygonParameter2.Sides = firstPolygonParam.Sides;
				}
			}
			else
			{
				polygonParameter2 = firstPolygonParam;
			}
			return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Polygon, new PolygonInputParameter(polygonParameter2));
		}
		return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Polygon, existingInputParam);
	}

	private static UcDrawingPropertyInputControlBase GetArcPropertyInputControlWithMatchedValue(List<IShapeParameter> selectedObjectShapeParamList, BaseInputParameterV2 existingInputParam)
	{
		IShapeParameter shapeParameter = selectedObjectShapeParamList.FirstOrDefault();
		CommonEnums.eShape drawingObjectType = CommonEnums.eShape.Arc;
		if (existingInputParam == null)
		{
			ArcParameter firstArcParam = ((shapeParameter is Arc3Parameter) ? (shapeParameter as Arc3Parameter).GetArcParameter() : (shapeParameter as ArcParameter));
			if (selectedObjectShapeParamList.Count > 1)
			{
				if (firstArcParam == null)
				{
					return null;
				}
				ArcInputParameter arcInputParameter = new ArcInputParameter();
				if (selectedObjectShapeParamList.All((IShapeParameter x) => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).CenterPoint.EqualsInPrecision4(firstArcParam.CenterPoint)))
				{
					arcInputParameter.CenterPoint = firstArcParam.CenterPoint;
				}
				else
				{
					double double_ = double.PositiveInfinity;
					double double_2 = double.PositiveInfinity;
					if (selectedObjectShapeParamList.All((IShapeParameter x) => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).CenterPoint.XWhole.EqualsInPrecision4(firstArcParam.CenterPoint.XWhole)))
					{
						double_ = firstArcParam.CenterPoint.XWhole;
					}
					if (selectedObjectShapeParamList.All((IShapeParameter x) => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).CenterPoint.YWhole.EqualsInPrecision4(firstArcParam.CenterPoint.YWhole)))
					{
						double_2 = firstArcParam.CenterPoint.YWhole;
					}
					arcInputParameter.CenterPoint = new UnitPoint(double_, double_2);
				}
				int num = Enumerable.Count(selectedObjectShapeParamList, (IShapeParameter x) => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).Radius.EqualsInPrecision4(firstArcParam.Radius));
				bool flag = num == selectedObjectShapeParamList.Count;
				arcInputParameter.Radius = (flag ? firstArcParam.Radius : double.NaN);
				int num2 = Enumerable.Count(selectedObjectShapeParamList, (IShapeParameter x) => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).StartAngle.EqualsInPrecision4(firstArcParam.StartAngle));
				bool flag2 = num2 == selectedObjectShapeParamList.Count;
				arcInputParameter.StartAngle = (flag2 ? firstArcParam.StartAngle : double.NaN);
				int num3 = Enumerable.Count(selectedObjectShapeParamList, (IShapeParameter x) => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).EndAngle.EqualsInPrecision4(firstArcParam.EndAngle));
				bool flag3 = num3 == selectedObjectShapeParamList.Count;
				arcInputParameter.EndAngle = (flag3 ? firstArcParam.EndAngle : double.NaN);
				return DrawingInputControlHelper.GetPropertyInputControlV2(drawingObjectType, new ArcInputParameter(arcInputParameter));
			}
			ArcInputParameter drawingObjectParameter = new ArcInputParameter(firstArcParam);
			return DrawingInputControlHelper.GetPropertyInputControlV2(drawingObjectType, drawingObjectParameter);
		}
		return DrawingInputControlHelper.GetPropertyInputControlV2(drawingObjectType, existingInputParam);
	}

	public void UpdateAllSelectedItems()
	{
		WPFCadCanvas wPFCadCanvas = CurrentCanvas as WPFCadCanvas;
		IEnumerable<IDrawObject> selectedIDrawObjects = SelectedIDrawObjects;
		CurrentCanvas.DataModel.RemoveSelectedObjects();
		selectedIDrawObjects.ToList().ForEach((IDrawObject idrawObject_0) =>
		{
			CurrentCanvas.DataModel.AddObjectToSelectedList(idrawObject_0);
		});
		wPFCadCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		foreach (KeyValuePair<string, DrawingItem> updateDrawingItem in UpdateDrawingItems)
		{
			BaseInputParameterV2 matchedObjectParameter = updateDrawingItem.Value.MatchedObjectParameter;
			if (updateDrawingItem.Key.Equals("All"))
			{
				continue;
			}
			if (updateDrawingItem.Value.ObjectList != null && matchedObjectParameter != null)
			{
				List<string> list_ = updateDrawingItem.Value.ObjectList.Select((IDrawObject idrawObject_0) => idrawObject_0.Id).ToList();
				List<IShapeParameter> list = new List<IShapeParameter>();
				List<IShapeParameter> collection = updateDrawingItem.Value.ObjectList.Select((IDrawObject dObj) => dObj.ShapeParam.CloneParameter()).ToList();
				list.AddRange(collection);
				if (matchedObjectParameter is TextToolInputDataParameter)
				{
					(matchedObjectParameter as TextToolInputDataParameter).UpdateOriginalObjects(updateDrawingItem.Value.ObjectList, CurrentCanvas);
				}
				else if (matchedObjectParameter is DimensionInputParameter)
				{
					(matchedObjectParameter as DimensionInputParameter).UpdateOriginalObjects(updateDrawingItem.Value.ObjectList, CurrentCanvas);
				}
				else
				{
					matchedObjectParameter.UpdateOriginalObjects(updateDrawingItem.Value.ObjectList);
				}
				List<IShapeParameter> list_2 = new List<IShapeParameter>();
				updateDrawingItem.Value.ObjectList.ForEach((IDrawObject idrawObject_0) =>
				{
					list_2.Add(idrawObject_0.ShapeParam);
				});
				wPFCadCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPropertyEditV2(list_, list, list_2));
			}
			CurrentCanvas.DataModel.UpdateRTree();
		}
		wPFCadCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	private void method_15()
	{
		if (UpdateDrawingItems.Count <= 0)
		{
			return;
		}
		List<KeyValuePair<string, DrawingItem>> list = UpdateDrawingItems.Where((KeyValuePair<string, DrawingItem> keyValuePair_0) => keyValuePair_0.Key.StartsWith("Dimension") && keyValuePair_0.Value.Count > 1).ToList();
		foreach (KeyValuePair<string, DrawingItem> item in list)
		{
			UpdateDrawingItems.Remove(item);
		}
	}

	private void method_16(CommonEnums.DimensionType dimensionType_0)
	{
		if (!(CurrentCanvas.CurrentCommand is DimensionBaseCommand))
		{
			return;
		}
		switch (dimensionType_0)
		{
		case CommonEnums.DimensionType.Angular:
			if (CurrentCanvas.CurrentCommand is AngularDimensionCommand angularDimensionCommand)
			{
				angularDimensionCommand.UpdateDimensionToolAndParameter();
			}
			break;
		case CommonEnums.DimensionType.Align:
			if (CurrentCanvas.CurrentCommand is AlignDimensionCommand alignDimensionCommand)
			{
				alignDimensionCommand.UpdateDimensionToolAndParameter();
			}
			break;
		case CommonEnums.DimensionType.Diameter:
		case CommonEnums.DimensionType.Radius:
			if (CurrentCanvas.CurrentCommand is SmartDimensionCommand smartDimensionCommand)
			{
				smartDimensionCommand.UpdateDimensionToolAndParameter();
			}
			break;
		case CommonEnums.DimensionType.Horizontal:
		case CommonEnums.DimensionType.Vertical:
			if (CurrentCanvas.CurrentCommand is LinearDimensionCommand linearDimensionCommand)
			{
				linearDimensionCommand.UpdateDimensionToolAndParameter();
			}
			break;
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate method_17(Type type_0, string string_0)
	{
		return Delegate.CreateDelegate(type_0, this, string_0);
	}

	[CompilerGenerated]
	private bool method_18(KeyValuePair<string, DrawingItem> keyValuePair_0)
	{
		return keyValuePair_0.Key.Equals(ucDrawingPropertyInputControlBase_0.ShapeType.ToString());
	}

	[CompilerGenerated]
	private bool method_19(KeyValuePair<string, DrawingItem> keyValuePair_0)
	{
		return keyValuePair_0.Key.Equals(ucPropertyGridControlBase_0.ShapeType.ToString());
	}

	[CompilerGenerated]
	private static int smethod_3(KeyValuePair<string, DrawingItem> keyValuePair_0)
	{
		return keyValuePair_0.Value.ObjectList.Count;
	}

	[CompilerGenerated]
	private static int smethod_4(KeyValuePair<string, DrawingItem> keyValuePair_0)
	{
		return keyValuePair_0.Value.ObjectList.Count;
	}

	[CompilerGenerated]
	private bool method_20(KeyValuePair<string, DrawingItem> keyValuePair_0)
	{
		return keyValuePair_0.Key.Equals(ucPropertyGridControlBase_0.ShapeType.ToString());
	}

	[CompilerGenerated]
	private bool method_21(KeyValuePair<string, DrawingItem> keyValuePair_0)
	{
		return keyValuePair_0.Key.Equals(ucDrawingPropertyInputControlBase_0.ShapeType.ToString());
	}

	[CompilerGenerated]
	private void method_22(IDrawObject idrawObject_0)
	{
		CurrentCanvas.DataModel.AddObjectToSelectedList(idrawObject_0);
	}

	[CompilerGenerated]
	private static string smethod_5(IDrawObject idrawObject_0)
	{
		return idrawObject_0.Id;
	}

	[CompilerGenerated]
	private static bool smethod_6(KeyValuePair<string, DrawingItem> keyValuePair_0)
	{
		if (keyValuePair_0.Key.StartsWith("Dimension"))
		{
			return keyValuePair_0.Value.Count > 1;
		}
		return false;
	}
}
