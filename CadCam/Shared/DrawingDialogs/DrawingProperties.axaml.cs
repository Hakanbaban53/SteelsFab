using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.CadCam.DrawingDialogs.Base;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Base;
using SteelsCAM.CadCam.DrawingDialogs.DrawingInputControls.Property;

namespace SteelsCAM.CadCam.DrawingDialogs
{
    public partial class DrawingProperties : UserControl
    {
        [CompilerGenerated]
        private static class Class2344
        {
            public static CallSite<Func<CallSite, object, ShapeEditInputParameters>> callSite_0;
        }

        public const string All = "All";

        private UcPropertyGridControlBase ucPropertyGridControlBase_0;

        [field: CompilerGenerated]
        public IEnumerable<IDrawObject> SelectedIDrawObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public Dictionary<string, DrawingItem> SelectedDrawingItem
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public ObservableCollection<KeyValuePair<string, DrawingItem>> UpdateDrawingItems { get; } = [];

        [field: CompilerGenerated]
        public CommonCanvas CurrentCanvas
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public UcDrawingPropertyInputControlBase CurrentControl { get; private set; }

        [field: CompilerGenerated]
        public bool IsHidden
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        private bool initialized;
        private bool populating;
        private Control pointSelectionButton;

        internal bool Accepted { get; private set; }
        internal event Action Finished;
        internal Action SelectPoint { get; set; }
        internal Func<bool> ShowNative { get; set; }
        internal Action<Control> ResumeEmbedded { get; set; }

        public DrawingProperties()
        {
            InitializeComponent();
            DialogHelper.ApplyLocalizedResources(this, "frmpropertydialogv2");
            FlowDirection = CultureInfo.CurrentUICulture.TextInfo.IsRightToLeft ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
            DataContext = this;
            KeyboardNavigation.SetTabNavigation(this, KeyboardNavigationMode.Cycle);
        }

        internal DrawingProperties(CadCanvas canvas, IEnumerable<IDrawObject> selection) : this()
        {
            SelectedIDrawObjects = selection;
            CurrentCanvas = canvas;
        }

        internal bool ShowModal()
        {
            if (ResumeEmbedded != null)
            {
                IsHidden = false;
                ResumeEmbedded(TakePointSelectionButton());
                return false;
            }
            Accepted = false;
            return ShowNative?.Invoke() == true;
        }

        internal Control TakePointSelectionButton()
        {
            Control button = pointSelectionButton;
            pointSelectionButton = null;
            return button;
        }

        internal void Close()
        {
            Finished?.Invoke();
        }

        internal void ReleasePointSelection()
        {
            IsHidden = false;
            pointSelectionButton = null;
            DetachDimensionControls();
        }

        private void DetachDimensionControls()
        {
            if (CurrentControl is UcDimensionInputControl dimension)
            {
                dimension.OnFirstPointButton -= method_9;
                dimension.OnSecondPointButton -= method_10;
                dimension.OnThirdPointButton -= method_11;
            }
        }

        internal void Init()
        {
            if (initialized)
            {
                return;
            }

            initialized = true;
            SetButtonEvents(ucButtonsControl);
            populating = true;
            try
            {
                method_6();
                if (UpdateDrawingItems.Count > 0)
                {
                    cmbSelectedObjects.SelectedIndex = 0;
                }
            }
            finally
            {
                populating = false;
            }
            cmbSelectedObjects_SelectionChanged(cmbSelectedObjects, null);
        }

        internal void FocusSelection()
        {
            _ = cmbSelectedObjects.Focus();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            if (cmbSelectedObjects.SelectedItem == null)
            {
                return;
            }
            KeyValuePair<string, DrawingItem> keyValuePair_ = (KeyValuePair<string, DrawingItem>)cmbSelectedObjects.SelectedItem;
            if (CurrentControl != null)
            {
                if (CurrentControl is UcDimensionInputControl)
                {
                    if (CurrentCanvas != null)
                    {
                        CurrentCanvas.NewDrawingObject = (CurrentCanvas.CurrentCommand as DimensionBaseCommand).ExistingObject;
                    }
                    UcDimensionInputControl ucDimensionInputControl = CurrentControl as UcDimensionInputControl;
                    CommonEnums.DimensionType dimensionType = ucDimensionInputControl.DimensionType;
                    string string_0 = $"{CommonEnums.eShape.Dimension}-{dimensionType}";
                    UpdateDrawingItems.First(keyValuePair => keyValuePair.Key.StartsWith(CurrentControl.ShapeType.ToString()) && keyValuePair.Value.ShapeType == string_0).Value.MatchedObjectParameter = null;
                    method_7(keyValuePair_);
                }
                else
                {
                    UpdateDrawingItems.FirstOrDefault(keyValuePair => keyValuePair.Key.Equals(CurrentControl.ShapeType.ToString(), StringComparison.Ordinal)).Value.MatchedObjectParameter = null;
                    method_7(keyValuePair_);
                }
            }
            if (ucPropertyGridControlBase_0 != null)
            {
                UpdateDrawingItems.FirstOrDefault(keyValuePair => keyValuePair.Key.Equals(ucPropertyGridControlBase_0.ShapeType.ToString(), StringComparison.Ordinal)).Value.MatchedObjectParameter = null;
                method_7(keyValuePair_);
            }
        }

        private void cmbSelectedObjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!populating && sender is ComboBox { SelectedItem: not null } comboBox)
            {
                KeyValuePair<string, DrawingItem> keyValuePair_ = (KeyValuePair<string, DrawingItem>)comboBox.SelectedItem;
                if (keyValuePair_.Key.Equals("All", StringComparison.Ordinal))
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

        public void SetButtonEvents(UcButtonsControl ucButtonsControl0)
        {
            if (ucButtonsControl0 != null)
            {
                ucButtonsControl0.OnOkButtonClcik -= method_3;
                ucButtonsControl0.OnCancelButtonClcik -= method_4;
                ucButtonsControl0.OnOkButtonClcik += method_3;
                ucButtonsControl0.OnCancelButtonClcik += method_4;
            }
        }

        private void method_3()
        {
            if (!IsValid())
            {
                return;
            }

            method_14();
            Accepted = true;
            Close();
        }

        private void method_4()
        {
            Close();
        }

        public bool IsValid()
        {
            if (ucPropertyGridControlBase_0 is UcTextToolsInputShapeDialog text && !text.ValidateInput())
            {
                return false;
            }

            Control invalid = gridContainer.GetVisualDescendants().OfType<Control>().FirstOrDefault(DataValidationErrors.GetHasErrors);
            if (invalid == null)
            {
                return true;
            }

            _ = invalid.Focus();
            return false;
        }

        private string method_5(string key)
        {
            if (key.StartsWith("Dimension-", StringComparison.Ordinal))
            {
                key = "Dimension";
            }

            return Resources.TryGetResource(key, ActualThemeVariant, out object value) ? value?.ToString() ?? string.Empty : string.Empty;
        }
        private void method_6()
        {
            try
            {
                if (SelectedIDrawObjects == null || !SelectedIDrawObjects.Any())
                {
                    return;
                }
                DrawingItem drawingItem = new()
                {
                    ObjectList = [],
                    ShapeTypeAsPerCulture = method_5("All"),
                    ShapeType = "All",
                    Count = UpdateDrawingItems.Sum(keyValuePair_0 => keyValuePair_0.Value.ObjectList.Count)
                };
                DrawingItem value = drawingItem;
                KeyValuePair<string, DrawingItem> allShapes = new("All", value);
                UpdateDrawingItems.Add(allShapes);
                foreach (IDrawObject selectedIDrawObject in SelectedIDrawObjects)
                {
                    string text = smethod_2(selectedIDrawObject);
                    DrawingItem group = UpdateDrawingItems.FirstOrDefault(item => item.Key == text).Value;
                    if (group == null)
                    {
                        DrawingItem drawingItem2 = new()
                        {
                            ObjectList = [selectedIDrawObject],
                            ShapeType = smethod_2(selectedIDrawObject),
                            Count = 1,
                            ShapeTypeAsPerCulture = method_5(text)
                        };
                        DrawingItem drawingItem3 = drawingItem2;
                        if (selectedIDrawObject is CompositeDimensionTool)
                        {
                            CommonEnums.DimensionType dimensionType = (selectedIDrawObject as CompositeDimensionTool).DimensionType;
                            try
                            {
                                drawingItem3.ShapeTypeAsPerCulture = $"{method_5(CommonEnums.eShape.Dimension.ToString())}-{method_5(dimensionType.ToString())}";
                            }
                            catch (Exception)
                            {
                                drawingItem3.ShapeTypeAsPerCulture = $"{method_5(CommonEnums.eShape.Dimension.ToString())}-{dimensionType}";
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
                    _ = UpdateDrawingItems.Remove(allShapes);
                    if (UpdateDrawingItems.Count == 0)
                    {
                        method_4();
                        return;
                    }
                }
                else
                {
                    allShapes.Value.Count = UpdateDrawingItems.Sum(keyValuePair_0 => keyValuePair_0.Value.ObjectList.Count);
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
                    if (idrawObject_0 is CompositeDimensionTool)
                    {
                        CommonEnums.DimensionType dimensionType = (idrawObject_0 as CompositeDimensionTool).DimensionType;
                        return $"{CommonEnums.eShape.Dimension}-{dimensionType}";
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

        public static string FormatTextAsPerCulture(string string0, int int0)
        {
            string arg = $"({int0})";
            CommonEnums.eLanguare currentLanguage = Configuration.GetConfiguration().CurrentLanguage;
            if (currentLanguage == CommonEnums.eLanguare.Arabic)
            {
                string arg2 = '\u200f'.ToString(CultureInfo.InvariantCulture);
                return $"{string0} {arg}{arg2}";
            }
            return $"{string0} {arg}";
        }

        private void method_7(KeyValuePair<string, DrawingItem> keyValuePair_0)
        {
            List<IShapeParameter> list = [.. keyValuePair_0.Value.ObjectList.Select(dObj => dObj.ShapeParam)];
            DetachDimensionControls();
            ucPropertyGridControlBase_0 = null;
            CurrentControl = null;
            try
            {
                if (list.Count == 0)
                {
                    return;
                }
                DrawingItem value = keyValuePair_0.Value;
                if (value.ShapeType.Equals(CommonEnums.eShape.Text.ToString(), StringComparison.Ordinal))
                {
                    List<TextParameter> selectedObjectShapeParamList = [.. list.Cast<TextParameter>()];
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
                    TextBlock textBlock = new()
                    {
                        Text = CommonFunction.GetUIMessage("PROPERTY_NOT_SUPPORTED")
                    };
                    TextBlock element = textBlock;
                    gridContainer.Children.Clear();
                    gridContainer.Children.Add(element);
                    return;
                }
                CurrentControl = GetInputControl(value, list, value.MatchedObjectParameter);
                if (CurrentControl != null)
                {
                    if (CurrentControl is UcDimensionInputControl)
                    {
                        UcDimensionInputControl ucDimensionInputControl = CurrentControl as UcDimensionInputControl;
                        ucDimensionInputControl.OnFirstPointButton += method_9;
                        ucDimensionInputControl.OnSecondPointButton += method_10;
                        ucDimensionInputControl.OnThirdPointButton += method_11;
                    }
                    gridContainer.Children.Clear();
                    gridContainer.Children.Add(CurrentControl);
                    if (CurrentControl is UcDimensionInputControl)
                    {
                        CommonEnums.DimensionType dimensionType = (CurrentControl as UcDimensionInputControl).DimensionType;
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
                        CurrentCanvas.SetCommand(new AngularDimensionCommand(bool_4: true, idrawObject_4.CloneDrawingObjectWithSameId() as CompositeDimensionTool, this));
                        CurrentCanvas.CurrentCommand.Execute();
                        break;
                    }
                case CommonEnums.DimensionType.Align:
                    {
                        IDrawObject idrawObject_3 = drawingItem_0.ObjectList.First();
                        CurrentCanvas.SetCommand(new AlignDimensionCommand(bool_4: true, idrawObject_3.CloneDrawingObjectWithSameId() as CompositeDimensionTool, this));
                        CurrentCanvas.CurrentCommand.Execute();
                        break;
                    }
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                    {
                        IDrawObject idrawObject_2 = drawingItem_0.ObjectList.First();
                        CurrentCanvas.SetCommand(new SmartDimensionCommand(bool_5: true, idrawObject_2.CloneDrawingObjectWithSameId() as CompositeDimensionTool, this));
                        CurrentCanvas.CurrentCommand.Execute();
                        break;
                    }
                case CommonEnums.DimensionType.Horizontal:
                case CommonEnums.DimensionType.Vertical:
                    {
                        IDrawObject idrawObject_ = drawingItem_0.ObjectList.First();
                        CurrentCanvas.SetCommand(new LinearDimensionCommand(bool_5: true, idrawObject_.CloneDrawingObjectWithSameId() as CompositeDimensionTool, this));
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
                HideForPointSelection(((UcDimensionInputControl)object_0).BtnFirstPoint);
            }
        }

        private void method_10(object object_0)
        {
            if (CurrentCanvas != null)
            {
                CurrentCanvas.CurrentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                (CurrentCanvas.CurrentCommand as DimensionBaseCommand).UpdateRuntimeDimensionTool();
                HideForPointSelection(((UcDimensionInputControl)object_0).BtnSecondPoint);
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
                HideForPointSelection(((UcDimensionInputControl)object_0).BtnThirdPoint);
            }
        }

        private void HideForPointSelection(Control button)
        {
            pointSelectionButton = button;
            IsHidden = true;
            SelectPoint?.Invoke();
        }

        private static bool method_13(DrawingItem drawingItem_0)
        {
            return drawingItem_0.ShapeType.Equals(CommonEnums.eShape.JoinTool.ToString(), StringComparison.Ordinal) || drawingItem_0.ShapeType.Equals(CommonEnums.eShape.PolyLine.ToString(), StringComparison.Ordinal) || drawingItem_0.ShapeType.Equals(CommonEnums.eShape.MText.ToString(), StringComparison.Ordinal);
        }

        private void method_14()
        {
            if (ucPropertyGridControlBase_0 != null)
            {
                TextToolInputDataParameter textToolInputData = ((UcTextToolsInputShapeDialog)ucPropertyGridControlBase_0).TextToolInputData;
                UpdateDrawingItems.First(keyValuePair_0 => keyValuePair_0.Key.Equals(ucPropertyGridControlBase_0.ShapeType.ToString(), StringComparison.Ordinal)).Value.MatchedObjectParameter = textToolInputData;
            }
            else
            {
                if (CurrentControl == null)
                {
                    return;
                }
                ShapeEditInputParameters matchedObjectParameter = CurrentControl.InputParameter;
                if (CurrentControl is UcDimensionInputControl)
                {
                    CommonEnums.DimensionType dimensionType = (CurrentControl as UcDimensionInputControl).DimensionType;
                    string string_0 = $"{CommonEnums.eShape.Dimension}-{dimensionType}";
                    KeyValuePair<string, DrawingItem> keyValuePair = UpdateDrawingItems.First(keyValuePair_0 => keyValuePair_0.Key.StartsWith(CurrentControl.ShapeType.ToString()) && keyValuePair_0.Value.ShapeType == string_0);
                    method_16(dimensionType);
                    keyValuePair.Value.MatchedObjectParameter = matchedObjectParameter;
                }
                else
                {
                    UpdateDrawingItems.First(keyValuePair_0 => keyValuePair_0.Key.Equals(CurrentControl.ShapeType.ToString(), StringComparison.Ordinal)).Value.MatchedObjectParameter = matchedObjectParameter;
                }
            }
        }

        private static UcDrawingPropertyInputControlBase GetInputControl(DrawingItem selectedObject, List<IShapeParameter> selectedObjectShapeParamList, ShapeEditInputParameters existingParam)
        {
            IShapeParameter shapeParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (shapeParameter == null)
            {
                return null;
            }
            if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Line.ToString(), StringComparison.Ordinal))
            {
                List<LineParameter> selectedObjectShapeParamList2 = [.. selectedObjectShapeParamList.Cast<LineParameter>()];
                return GetLinePropertyInputControlWithMatchedValue(selectedObjectShapeParamList2, existingParam);
            }
            if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Circle.ToString(), StringComparison.Ordinal))
            {
                List<CircleParameter> selectedObjectShapeParamList3 = [.. selectedObjectShapeParamList.Cast<CircleParameter>()];
                return GetCirclePropertyInputControlWithMatchedValue(selectedObjectShapeParamList3, existingParam);
            }
            if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Rectangle.ToString(), StringComparison.Ordinal))
            {
                List<RectangleParameter> selectedObjectShapeParamList4 = [.. selectedObjectShapeParamList.Cast<RectangleParameter>()];
                return GetRectanglePropertyInputControlWithMatchedValue(selectedObjectShapeParamList4, existingParam);
            }
            if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Polygon.ToString(), StringComparison.Ordinal))
            {
                List<PolygonParameter> selectedObjectShapeParamList5 = [.. selectedObjectShapeParamList.Cast<PolygonParameter>()];
                return GetPolygonPropertyInputControlWithMatchedValue(selectedObjectShapeParamList5, existingParam);
            }
            if (!selectedObject.ShapeType.Equals(CommonEnums.eShape.Arc.ToString(), StringComparison.Ordinal) && !selectedObject.ShapeType.Equals(CommonEnums.eShape.Arc3.ToString(), StringComparison.Ordinal) && !selectedObject.ShapeType.Equals(CommonEnums.eShape.Arc2.ToString(), StringComparison.Ordinal))
            {
                if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Ellipse.ToString(), StringComparison.Ordinal))
                {
                    List<EllipseParameter> selectedObjectShapeParamList6 = [.. selectedObjectShapeParamList.Cast<EllipseParameter>()];
                    return GetEllipsePropertyInputControlWithMatchedValue(selectedObjectShapeParamList6, existingParam);
                }
                if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Spline.ToString(), StringComparison.Ordinal))
                {
                    List<SplineParameter> selectedObjectShapeParamList7 = [.. selectedObjectShapeParamList.Cast<SplineParameter>()];
                    return GetSplinePropertyInputControlWithMatchedValue(selectedObjectShapeParamList7, existingParam);
                }
                if (selectedObject.ShapeType.Equals(CommonEnums.eShape.Point.ToString(), StringComparison.Ordinal))
                {
                    List<PointParameter> selectedObjectShapeParamList8 = [.. selectedObjectShapeParamList.Cast<PointParameter>()];
                    return GetPointPropertyInputControlWithMatchedValue(selectedObjectShapeParamList8, existingParam);
                }
                if (selectedObject.ShapeType.StartsWith(CommonEnums.eShape.Dimension.ToString()))
                {
                    List<CompositeDimensionParameter> dimensionParameterlist = [.. selectedObjectShapeParamList.Cast<CompositeDimensionParameter>()];
                    return selectedObject.ShapeType.Contains('-')
                        ? GetDimensionPropertyInputControlWithMatchedValue(dimensionParameterlist, existingParam)
                        : null;
                }
                return null;
            }
            return GetArcPropertyInputControlWithMatchedValue(selectedObjectShapeParamList, existingParam);
        }

        private static UcDrawingPropertyInputControlBase GetDimensionPropertyInputControlWithMatchedValue(List<CompositeDimensionParameter> dimensionParameterlist, ShapeEditInputParameters existingParam)
        {
            CompositeDimensionParameter dimensionParameterV = dimensionParameterlist.FirstOrDefault();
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
                    DimensionInputParameter drawingObjectParameter = new(horizontalParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter);
                }
                if (dimensionParameterV is VerticalDimensionParameter)
                {
                    VerticalDimensionParameter verticalParam = dimensionParameterV as VerticalDimensionParameter;
                    DimensionInputParameter drawingObjectParameter2 = new(verticalParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter2);
                }
                if (dimensionParameterV is AlignDimensionParameter)
                {
                    AlignDimensionParameter alignParam = dimensionParameterV as AlignDimensionParameter;
                    DimensionInputParameter drawingObjectParameter3 = new(alignParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter3);
                }
                if (dimensionParameterV is AngularDimensionParameter)
                {
                    AngularDimensionParameter angularParam = dimensionParameterV as AngularDimensionParameter;
                    DimensionInputParameter drawingObjectParameter4 = new(angularParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter4);
                }
                if (dimensionParameterV is RadiusDimensionParameter)
                {
                    RadiusDimensionParameter radiusParam = dimensionParameterV as RadiusDimensionParameter;
                    DimensionInputParameter drawingObjectParameter5 = new(radiusParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter5);
                }
                if (dimensionParameterV is DiameterDimensionParameter)
                {
                    DiameterDimensionParameter diameterParam = dimensionParameterV as DiameterDimensionParameter;
                    DimensionInputParameter drawingObjectParameter6 = new(diameterParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, drawingObjectParameter6);
                }
                return null;
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Dimension, existingParam);
        }

        private static UcPropertyGridControlBase GetTextPropertyControlWithMatchedValues(List<TextParameter> selectedObjectShapeParamList, ShapeEditInputParameters existinglineInputParam)
        {
            TextParameter firstObjectfromList = selectedObjectShapeParamList.FirstOrDefault();
            if (firstObjectfromList == null)
            {
                return null;
            }
            if (existinglineInputParam == null)
            {
                TextToolInputDataParameter textToolInputDataParameter = new();
                if (selectedObjectShapeParamList.All(x => x.Text.Equals(firstObjectfromList.Text, StringComparison.Ordinal)))
                {
                    textToolInputDataParameter.Text = firstObjectfromList.Text;
                }
                bool flag = selectedObjectShapeParamList.All(x => x.FontSize.Equals(firstObjectfromList.FontSize));
                textToolInputDataParameter.FontSize = flag ? firstObjectfromList.FontSize : double.NaN;
                bool flag2 = selectedObjectShapeParamList.All(x => x.TextWidth.Equals(firstObjectfromList.TextWidth));
                textToolInputDataParameter.TextWidth = flag2 ? firstObjectfromList.TextWidth : double.NaN;
                bool flag3 = selectedObjectShapeParamList.All(x => x.ObliqueAngle.Equals(firstObjectfromList.ObliqueAngle));
                textToolInputDataParameter.SkewAngle = flag3 ? firstObjectfromList.ObliqueAngle : double.NaN;
                bool flag4 = selectedObjectShapeParamList.All(x => x.Angle.Equals(firstObjectfromList.Angle));
                textToolInputDataParameter.FontAngle = flag4 ? firstObjectfromList.Angle : double.NaN;
                if (selectedObjectShapeParamList.All(x => x.FontStyle.Equals(firstObjectfromList.FontStyle)))
                {
                    textToolInputDataParameter.FontStyleValue = firstObjectfromList.FontStyle.ToString();
                    textToolInputDataParameter.FontStyle = firstObjectfromList.FontStyle;
                }
                if (selectedObjectShapeParamList.All(x => x.TextFont.FamilyName.Equals(firstObjectfromList.TextFont.FamilyName, StringComparison.Ordinal)))
                {
                    textToolInputDataParameter.FontFamilyValue = firstObjectfromList.TextFont.FamilyName;
                    textToolInputDataParameter.FontFamily = firstObjectfromList.TextFont.FamilyName;
                }
                return new UcTextToolsInputShapeDialog(textToolInputDataParameter);
            }
            return new UcTextToolsInputShapeDialog(existinglineInputParam);
        }

        private static UcDrawingPropertyInputControlBase GetPointPropertyInputControlWithMatchedValue(List<PointParameter> selectedObjectShapeParamList, ShapeEditInputParameters existinglineInputParam)
        {
            PointParameter pointParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (pointParameter == null)
            {
                return null;
            }
            if (existinglineInputParam == null)
            {
                PointParameter pointParameter2 = new(UnitPoint.Null);
                PointParameter firstPointParam = pointParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (selectedObjectShapeParamList.All(x => x.X.EqualsInPrecision4(firstPointParam.X)))
                    {
                        pointParameter2.X = firstPointParam.X;
                    }
                    if (selectedObjectShapeParamList.All(x => x.Y.EqualsInPrecision4(firstPointParam.Y)))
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

        private static UcDrawingPropertyInputControlBase GetSplinePropertyInputControlWithMatchedValue(List<SplineParameter> selectedObjectShapeParamList, ShapeEditInputParameters existinglineInputParam)
        {
            SplineParameter splineParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (splineParameter == null)
            {
                return null;
            }
            if (existinglineInputParam == null)
            {
                SplineParameter splineParam = new(UnitPoint.Null);
                SplineParameter firstSpLineParam = splineParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (selectedObjectShapeParamList.All(x => x.ControlPoints.Count.Equals(firstSpLineParam.ControlPoints.Count)))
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

        private static UcDrawingPropertyInputControlBase GetEllipsePropertyInputControlWithMatchedValue(List<EllipseParameter> selectedObjectShapeParamList, ShapeEditInputParameters existinglineInputParam)
        {
            EllipseParameter ellipseParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (ellipseParameter == null)
            {
                return null;
            }
            if (existinglineInputParam == null)
            {
                EllipseParameter ellipseParameter2 = new(UnitPoint.Null);
                EllipseParameter firstEllipseParam = ellipseParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (selectedObjectShapeParamList.All(x => x.CenterPoint.EqualsInPrecision4(firstEllipseParam.CenterPoint)))
                    {
                        ellipseParameter2.CenterPoint = firstEllipseParam.CenterPoint;
                    }
                    bool flag = selectedObjectShapeParamList.All(x => x.XRadius.EqualsInPrecision4(firstEllipseParam.XRadius));
                    ellipseParameter2.XRadius = flag ? firstEllipseParam.XRadius : double.PositiveInfinity;
                    bool flag2 = selectedObjectShapeParamList.All(x => x.YRadius.EqualsInPrecision4(firstEllipseParam.YRadius));
                    ellipseParameter2.YRadius = flag2 ? firstEllipseParam.YRadius : double.PositiveInfinity;
                }
                else
                {
                    ellipseParameter2 = firstEllipseParam;
                }
                return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Ellipse, new EllipseInputParameter(ellipseParameter2));
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Ellipse, existinglineInputParam);
        }

        private static UcDrawingPropertyInputControlBase GetLinePropertyInputControlWithMatchedValue(List<LineParameter> selectedObjectShapeParamList, ShapeEditInputParameters existinglineInputParam)
        {
            LineParameter lineParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (lineParameter == null)
            {
                return null;
            }
            if (existinglineInputParam == null)
            {
                LineParameter lineParameter2 = new(UnitPoint.Null, UnitPoint.Null);
                LineParameter firstLineParam = lineParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    bool flag = selectedObjectShapeParamList.All(x => x.Angle.EqualsInPrecision4(firstLineParam.Angle));
                    lineParameter2.Angle = flag ? firstLineParam.Angle : double.PositiveInfinity;
                    if (selectedObjectShapeParamList.All(x => x.StartPoint.EqualsInPrecision4(firstLineParam.StartPoint)))
                    {
                        lineParameter2.StartPoint = firstLineParam.StartPoint;
                    }
                    if (selectedObjectShapeParamList.All(x => x.EndPoint.EqualsInPrecision4(firstLineParam.EndPoint)))
                    {
                        lineParameter2.EndPoint = firstLineParam.EndPoint;
                    }
                    if (selectedObjectShapeParamList.All(x => x.Length.EqualsInPrecision4(firstLineParam.Length)))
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

        private static UcDrawingPropertyInputControlBase GetRectanglePropertyInputControlWithMatchedValue(List<RectangleParameter> selectedObjectShapeParamList, ShapeEditInputParameters existingInputParam)
        {
            RectangleParameter rectangleParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (rectangleParameter == null)
            {
                return null;
            }
            if (existingInputParam == null)
            {
                RectangleInputParameter rectangleInputParameter = new();
                RectangleParameter firstrectangleParam = rectangleParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    bool flag = selectedObjectShapeParamList.All(x => x.StartPoint.EqualsInPrecision4(firstrectangleParam.StartPoint));
                    bool flag2 = selectedObjectShapeParamList.All(x => x.Angle.EqualsInPrecision4(firstrectangleParam.Angle));
                    rectangleInputParameter.Angle = flag2 ? firstrectangleParam.Angle : double.PositiveInfinity;
                    if (flag)
                    {
                        rectangleInputParameter.StartPoint = firstrectangleParam.StartPoint;
                    }
                    else
                    {
                        double double_ = double.PositiveInfinity;
                        double double_2 = double.PositiveInfinity;
                        if (selectedObjectShapeParamList.All(x => x.StartPoint.XWhole.EqualsInPrecision4(firstrectangleParam.StartPoint.XWhole)))
                        {
                            double_ = firstrectangleParam.StartPoint.XWhole;
                        }
                        if (selectedObjectShapeParamList.All(x => x.StartPoint.YWhole.EqualsInPrecision4(firstrectangleParam.StartPoint.YWhole)))
                        {
                            double_2 = firstrectangleParam.StartPoint.YWhole;
                        }
                        rectangleInputParameter.StartPoint = new UnitPoint(double_, double_2);
                    }
                    if (selectedObjectShapeParamList.All(x => x.EndPoint.EqualsInPrecision4(firstrectangleParam.EndPoint)))
                    {
                        rectangleInputParameter.EndPoint = firstrectangleParam.EndPoint;
                    }
                    else
                    {
                        double double_3 = double.PositiveInfinity;
                        double double_4 = double.PositiveInfinity;
                        if (selectedObjectShapeParamList.All(x => x.EndPoint.XWhole.EqualsInPrecision4(firstrectangleParam.EndPoint.XWhole)))
                        {
                            double_3 = firstrectangleParam.EndPoint.XWhole;
                        }
                        if (selectedObjectShapeParamList.All(x => x.EndPoint.YWhole.EqualsInPrecision4(firstrectangleParam.EndPoint.YWhole)))
                        {
                            double_4 = firstrectangleParam.EndPoint.YWhole;
                        }
                        rectangleInputParameter.EndPoint = new UnitPoint(double_3, double_4);
                    }
                    bool flag3 = selectedObjectShapeParamList.All(x => x.Height.EqualsInPrecision4(firstrectangleParam.Height));
                    rectangleInputParameter.Height = flag3 ? firstrectangleParam.Height : double.PositiveInfinity;
                    bool flag4 = selectedObjectShapeParamList.All(x => x.Width.EqualsInPrecision4(firstrectangleParam.Width));
                    rectangleInputParameter.Width = flag4 ? firstrectangleParam.Width : double.PositiveInfinity;
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Rectangle, new RectangleInputParameter(rectangleInputParameter));
                }
                RectangleParameter rectParam = new(firstrectangleParam);
                return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Rectangle, new RectangleInputParameter(rectParam));
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Rectangle, existingInputParam);
        }

        private static UcDrawingPropertyInputControlBase GetCirclePropertyInputControlWithMatchedValue(List<CircleParameter> selectedObjectShapeParamList, ShapeEditInputParameters existingInputParam)
        {
            CircleParameter circleParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (circleParameter == null)
            {
                return null;
            }
            if (existingInputParam == null)
            {
                CircleParameter circleParameter2 = new(UnitPoint.Empty, 0.0);
                CircleParameter firstCircleParam = circleParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (selectedObjectShapeParamList.All(x => x.CenterPoint.EqualsInPrecision4(firstCircleParam.CenterPoint)))
                    {
                        circleParameter2.CenterPoint = firstCircleParam.CenterPoint;
                    }
                    bool flag = selectedObjectShapeParamList.All(x => x.Radius.EqualsInPrecision4(firstCircleParam.Radius));
                    circleParameter2.Radius = flag ? firstCircleParam.Radius : double.PositiveInfinity;
                }
                else
                {
                    circleParameter2 = firstCircleParam;
                }
                return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Circle, new CircleInputParameter(circleParameter2));
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.eShape.Circle, existingInputParam);
        }

        private static UcDrawingPropertyInputControlBase GetPolygonPropertyInputControlWithMatchedValue(List<PolygonParameter> selectedObjectShapeParamList, ShapeEditInputParameters existingInputParam)
        {
            PolygonParameter polygonParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (polygonParameter == null)
            {
                return null;
            }
            if (existingInputParam == null)
            {
                PolygonParameter polygonParameter2 = new(UnitPoint.Empty, 0.0, 0);
                PolygonParameter firstPolygonParam = polygonParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (selectedObjectShapeParamList.All(x => x.CenterPoint.EqualsInPrecision4(firstPolygonParam.CenterPoint)))
                    {
                        polygonParameter2.CenterPoint = firstPolygonParam.CenterPoint;
                    }
                    bool flag = selectedObjectShapeParamList.All(x => x.Radius.EqualsInPrecision4(firstPolygonParam.Radius));
                    polygonParameter2.Radius = flag ? firstPolygonParam.Radius : double.PositiveInfinity;
                    if (selectedObjectShapeParamList.All(x => x.Sides.Equals(firstPolygonParam.Sides)))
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

        private static UcDrawingPropertyInputControlBase GetArcPropertyInputControlWithMatchedValue(List<IShapeParameter> selectedObjectShapeParamList, ShapeEditInputParameters existingInputParam)
        {
            IShapeParameter shapeParameter = selectedObjectShapeParamList.FirstOrDefault();
            CommonEnums.eShape drawingObjectType = CommonEnums.eShape.Arc;
            if (existingInputParam == null)
            {
                ArcParameter firstArcParam = (shapeParameter is Arc3Parameter) ? (shapeParameter as Arc3Parameter).GetArcParameter() : (shapeParameter as ArcParameter);
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (firstArcParam == null)
                    {
                        return null;
                    }
                    ArcInputParameter arcInputParameter = new();
                    if (selectedObjectShapeParamList.All(x => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).CenterPoint.EqualsInPrecision4(firstArcParam.CenterPoint)))
                    {
                        arcInputParameter.CenterPoint = firstArcParam.CenterPoint;
                    }
                    else
                    {
                        double double_ = double.PositiveInfinity;
                        double double_2 = double.PositiveInfinity;
                        if (selectedObjectShapeParamList.All(x => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).CenterPoint.XWhole.EqualsInPrecision4(firstArcParam.CenterPoint.XWhole)))
                        {
                            double_ = firstArcParam.CenterPoint.XWhole;
                        }
                        if (selectedObjectShapeParamList.All(x => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).CenterPoint.YWhole.EqualsInPrecision4(firstArcParam.CenterPoint.YWhole)))
                        {
                            double_2 = firstArcParam.CenterPoint.YWhole;
                        }
                        arcInputParameter.CenterPoint = new UnitPoint(double_, double_2);
                    }
                    int num = Enumerable.Count(selectedObjectShapeParamList, x => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).Radius.EqualsInPrecision4(firstArcParam.Radius));
                    bool flag = num == selectedObjectShapeParamList.Count;
                    arcInputParameter.Radius = flag ? firstArcParam.Radius : double.NaN;
                    int num2 = Enumerable.Count(selectedObjectShapeParamList, x => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).StartAngle.EqualsInPrecision4(firstArcParam.StartAngle));
                    bool flag2 = num2 == selectedObjectShapeParamList.Count;
                    arcInputParameter.StartAngle = flag2 ? firstArcParam.StartAngle : double.NaN;
                    int num3 = Enumerable.Count(selectedObjectShapeParamList, x => ((x is ArcParameter) ? (x as ArcParameter) : (x as Arc3Parameter).GetArcParameter()).EndAngle.EqualsInPrecision4(firstArcParam.EndAngle));
                    bool flag3 = num3 == selectedObjectShapeParamList.Count;
                    arcInputParameter.EndAngle = flag3 ? firstArcParam.EndAngle : double.NaN;
                    return DrawingInputControlHelper.GetPropertyInputControlV2(drawingObjectType, new ArcInputParameter(arcInputParameter));
                }
                ArcInputParameter drawingObjectParameter = new(firstArcParam);
                return DrawingInputControlHelper.GetPropertyInputControlV2(drawingObjectType, drawingObjectParameter);
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(drawingObjectType, existingInputParam);
        }

        public void UpdateAllSelectedItems()
        {
            CadCanvas wPFCadCanvas = CurrentCanvas as CadCanvas;
            IEnumerable<IDrawObject> selectedIDrawObjects = SelectedIDrawObjects;
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            selectedIDrawObjects.ToList().ForEach(CurrentCanvas.DataModel.AddObjectToSelectedList);
            wPFCadCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (KeyValuePair<string, DrawingItem> updateDrawingItem in UpdateDrawingItems)
            {
                ShapeEditInputParameters matchedObjectParameter = updateDrawingItem.Value.MatchedObjectParameter;
                if (updateDrawingItem.Key.Equals("All", StringComparison.Ordinal))
                {
                    continue;
                }
                if (updateDrawingItem.Value.ObjectList != null && matchedObjectParameter != null)
                {
                    List<string> list_ = [.. updateDrawingItem.Value.ObjectList.Select(idrawObject_0 => idrawObject_0.Id)];
                    List<IShapeParameter> list = [];
                    List<IShapeParameter> collection = [.. updateDrawingItem.Value.ObjectList.Select(dObj => dObj.ShapeParam.CloneParameter())];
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
                    List<IShapeParameter> list_2 = [];
                    updateDrawingItem.Value.ObjectList.ForEach(idrawObject_0 =>
                    {
                        list_2.Add(idrawObject_0.ShapeParam);
                    });
                    wPFCadCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoDrawingPropertyEdit(list_, list, list_2));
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
            List<KeyValuePair<string, DrawingItem>> list = [.. UpdateDrawingItems.Where(keyValuePair_0 => keyValuePair_0.Key.StartsWith("Dimension") && keyValuePair_0.Value.Count > 1)];
            foreach (KeyValuePair<string, DrawingItem> item in list)
            {
                _ = UpdateDrawingItems.Remove(item);
            }
        }

        private void method_16(CommonEnums.DimensionType dimensionType_0)
        {
            if (CurrentCanvas.CurrentCommand is not DimensionBaseCommand)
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

    }
}
