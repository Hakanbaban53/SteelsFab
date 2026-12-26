using SteelsFab.CadCam.CAD.Canvases;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs.Base;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Base;
using SteelsFab.CadCam.Shared.DrawingDialogs.DrawingInputControls.Property;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.CAD.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.DrawingDialogs
{
    internal partial class DrawingProperties : UserControl
    {

        private UcPropertyGridControlBase? ucPropertyGridControlBase;

        private readonly IEnumerable<IDrawObject>? selectedIDrawObjects;

        public ObservableCollection<KeyValuePair<string, DrawingItem>> UpdateDrawingItems { get; } = [];

        private readonly CommonCanvas? currentCanvas;

        private CommonCanvas CurrentCanvas => currentCanvas ?? throw new UnreachableException("CurrentCanvas has no value.");

        public UcDrawingPropertyInputControlBase? CurrentControl { get; private set; }

        public bool IsHidden { get; set; }

        private bool initialized;
        private bool populating;
        private Control? pointSelectionButton;

        internal bool Accepted { get; private set; }
        internal event Action? Finished;
        internal Action? SelectPoint { get; set; }
        internal Func<bool>? ShowNative { get; set; }
        internal Action<Control?>? ResumeEmbedded { get; set; }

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
            selectedIDrawObjects = selection;
            currentCanvas = canvas;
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

        internal Control? TakePointSelectionButton()
        {
            Control? button = pointSelectionButton;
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
                dimension.OnFirstPointButton -= OnFirstPointButton;
                dimension.OnSecondPointButton -= OnSecondPointButton;
                dimension.OnThirdPointButton -= OnThirdPointButton;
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
                BuildSelectionGroups();
                if (UpdateDrawingItems.Count > 0)
                {
                    cmbSelectedObjects.SelectedIndex = 0;
                }
            }
            finally
            {
                populating = false;
            }
            OnSelectedObjectsSelectionChanged(cmbSelectedObjects, null);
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
            KeyValuePair<string, DrawingItem> selected = (KeyValuePair<string, DrawingItem>)cmbSelectedObjects.SelectedItem;
            if (CurrentControl != null)
            {
                if (CurrentControl is UcDimensionInputControl)
                {
                    if (currentCanvas is { CurrentCommand: DimensionBaseCommand { ExistingObject: CompositeDimensionTool existing } } canvas)
                    {
                        canvas.NewDrawingObject = existing;
                    }
                    UcDimensionInputControl dimensionControl = (UcDimensionInputControl)CurrentControl;
                    CommonEnums.DimensionType dimensionType = dimensionControl.DimensionType;
                    string groupType = $"{CommonEnums.EShape.Dimension}-{dimensionType}";
                    UpdateDrawingItems.First(pair => pair.Key.StartsWith(CurrentControl.ShapeType.ToString(), StringComparison.Ordinal) && pair.Value.ShapeType == groupType).Value.MatchedObjectParameter = null;
                    ShowPropertiesFor(selected);
                }
                else
                {
                    UpdateDrawingItems.FirstOrDefault(pair => pair.Key.Equals(CurrentControl.ShapeType.ToString(), StringComparison.Ordinal)).Value.MatchedObjectParameter = null;
                    ShowPropertiesFor(selected);
                }
            }
            if (ucPropertyGridControlBase != null)
            {
                UpdateDrawingItems.FirstOrDefault(pair => pair.Key.Equals(ucPropertyGridControlBase.ShapeType.ToString(), StringComparison.Ordinal)).Value.MatchedObjectParameter = null;
                ShowPropertiesFor(selected);
            }
        }

        private void OnSelectedObjectsSelectionChanged(object sender, SelectionChangedEventArgs? e)
        {
            if (!populating && sender is ComboBox { SelectedItem: not null } comboBox)
            {
                KeyValuePair<string, DrawingItem> selected = (KeyValuePair<string, DrawingItem>)comboBox.SelectedItem;
                if (selected.Key.Equals("All", StringComparison.Ordinal))
                {
                    gridContainer.Children.Clear();
                    SetResetEnabled(enabled: false);
                }
                else
                {
                    SetResetEnabled(enabled: true);
                    StoreEditedValues();
                    ShowPropertiesFor(selected);
                }
            }
        }

        private void SetResetEnabled(bool enabled)
        {
            BtnReset.IsEnabled = enabled;
        }

        public void SetButtonEvents(UcButtonsControl? buttons)
        {
            if (buttons != null)
            {
                buttons.OnOkButtonClcik -= OnOkClicked;
                buttons.OnCancelButtonClcik -= OnCancelClicked;
                buttons.OnOkButtonClcik += OnOkClicked;
                buttons.OnCancelButtonClcik += OnCancelClicked;
            }
        }

        private void OnOkClicked()
        {
            if (!IsValid())
            {
                return;
            }

            StoreEditedValues();
            Accepted = true;
            Close();
        }

        private void OnCancelClicked()
        {
            Close();
        }

        public bool IsValid()
        {
            if (ucPropertyGridControlBase is UcTextToolsInputShapeDialog text && !text.ValidateInput())
            {
                return false;
            }

            Control? invalid = gridContainer.GetVisualDescendants().OfType<Control>().FirstOrDefault(DataValidationErrors.GetHasErrors);
            if (invalid == null)
            {
                return true;
            }

            _ = invalid.Focus();
            return false;
        }

        private string GetLocalizedShapeName(string key)
        {
            if (key.StartsWith("Dimension-", StringComparison.Ordinal))
            {
                key = "Dimension";
            }

            return Resources.TryGetResource(key, ActualThemeVariant, out object? value) ? value?.ToString() ?? string.Empty : string.Empty;
        }
        private void BuildSelectionGroups()
        {
            try
            {
                if (selectedIDrawObjects == null || !selectedIDrawObjects.Any())
                {
                    return;
                }
                KeyValuePair<string, DrawingItem> allShapes = new("All", new DrawingItem
                {
                    ObjectList = [],
                    ShapeTypeAsPerCulture = GetLocalizedShapeName("All"),
                    ShapeType = "All",
                    Count = 0
                });
                UpdateDrawingItems.Add(allShapes);
                foreach (IDrawObject drawObject in selectedIDrawObjects)
                {
                    string key = GetGroupKey(drawObject);
                    DrawingItem group = UpdateDrawingItems.FirstOrDefault(item => item.Key == key).Value;
                    if (group == null)
                    {
                        DrawingItem added = new()
                        {
                            ObjectList = [drawObject],
                            ShapeType = key,
                            Count = 1,
                            ShapeTypeAsPerCulture = GetLocalizedShapeName(key)
                        };
                        if (drawObject is CompositeDimensionTool compositeDimension)
                        {
                            CommonEnums.DimensionType dimensionType = compositeDimension.DimensionType;
                            try
                            {
                                added.ShapeTypeAsPerCulture = $"{GetLocalizedShapeName(CommonEnums.EShape.Dimension.ToString())}-{GetLocalizedShapeName(dimensionType.ToString())}";
                            }
                            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                            {
                                added.ShapeTypeAsPerCulture = $"{GetLocalizedShapeName(CommonEnums.EShape.Dimension.ToString())}-{dimensionType}";
                            }
                        }
                        UpdateDrawingItems.Add(new KeyValuePair<string, DrawingItem>(key, added));
                    }
                    else
                    {
                        group.ObjectList.Add(drawObject);
                        group.Count = group.ObjectList.Count;
                    }
                }
                RemoveMultiDimensionGroups();
                if (UpdateDrawingItems.Count < 3)
                {
                    _ = UpdateDrawingItems.Remove(allShapes);
                    if (UpdateDrawingItems.Count == 0)
                    {
                        OnCancelClicked();
                        return;
                    }
                }
                else
                {
                    allShapes.Value.Count = UpdateDrawingItems.Sum(pair => pair.Value.ObjectList.Count);
                }
                foreach (KeyValuePair<string, DrawingItem> item in UpdateDrawingItems)
                {
                    item.Value.ShapeTypeAsPerCulture = FormatTextAsPerCulture(item.Value.ShapeTypeAsPerCulture, item.Value.Count);
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private static string GetGroupKey(IDrawObject drawObject)
        {
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Dimension:
                    if (drawObject is CompositeDimensionTool dimension)
                    {
                        CommonEnums.DimensionType dimensionType = dimension.DimensionType;
                        return $"{CommonEnums.EShape.Dimension}-{dimensionType}";
                    }
                    return drawObject.ObjectType.ToString();
                case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                    CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                    CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                    CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    return drawObject.ObjectType.ToString();
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                    return CommonEnums.EShape.Arc.ToString();
            }
        }

        public static string FormatTextAsPerCulture(string? shapeTypeAsPerCulture, int count)
        {
            string suffix = $"({count})";
            CommonEnums.ELanguare currentLanguage = Configuration.GetConfiguration().CurrentLanguage;
            if (currentLanguage == CommonEnums.ELanguare.Arabic)
            {
                string rightToLeftMark = '\u200f'.ToString(CultureInfo.InvariantCulture);
                return $"{shapeTypeAsPerCulture} {suffix}{rightToLeftMark}";
            }
            return $"{shapeTypeAsPerCulture} {suffix}";
        }

        private void ShowPropertiesFor(KeyValuePair<string, DrawingItem> selected)
        {
            List<IShapeParameter> parameters = [.. selected.Value.ObjectList.Select(dObj => dObj.ShapeParam)];
            DetachDimensionControls();
            ucPropertyGridControlBase = null;
            CurrentControl = null;
            try
            {
                if (parameters.Count == 0)
                {
                    return;
                }
                DrawingItem item = selected.Value;
                if (item.ShapeType.Equals(CommonEnums.EShape.Text.ToString(), StringComparison.Ordinal))
                {
                    List<TextParameter> texts = [.. parameters.Cast<TextParameter>()];
                    ucPropertyGridControlBase = GetTextPropertyControlWithMatchedValues(texts, item.MatchedObjectParameter);
                    if (ucPropertyGridControlBase != null)
                    {
                        gridContainer.Children.Clear();
                        gridContainer.Children.Add(ucPropertyGridControlBase);
                    }
                    return;
                }
                if (IsEditingUnsupported(item))
                {
                    SetResetEnabled(enabled: false);
                    TextBlock message = new()
                    {
                        Text = CommonFunction.GetUIMessage("PROPERTY_NOT_SUPPORTED")
                    };
                    gridContainer.Children.Clear();
                    gridContainer.Children.Add(message);
                    return;
                }
                CurrentControl = GetInputControl(item, parameters, item.MatchedObjectParameter);
                if (CurrentControl != null)
                {
                    if (CurrentControl is UcDimensionInputControl dimensionControl)
                    {
                        dimensionControl.OnFirstPointButton += OnFirstPointButton;
                        dimensionControl.OnSecondPointButton += OnSecondPointButton;
                        dimensionControl.OnThirdPointButton += OnThirdPointButton;
                    }
                    gridContainer.Children.Clear();
                    gridContainer.Children.Add(CurrentControl);
                    if (CurrentControl is UcDimensionInputControl)
                    {
                        CommonEnums.DimensionType dimensionType = ((UcDimensionInputControl)CurrentControl).DimensionType;
                        StartDimensionEdit(dimensionType, item);
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        private void StartDimensionEdit(CommonEnums.DimensionType dimensionType, DrawingItem drawingItem)
        {
            switch (dimensionType)
            {
                case CommonEnums.DimensionType.Angular:
                    {
                        IDrawObject drawObject = drawingItem.ObjectList.First();
                        CurrentCanvas.SetCommand(new AngularDimensionCommand(isEditMode: true, drawObject.CloneDrawingObjectWithSameId() as CompositeDimensionTool, this));
                        CurrentCanvas.CurrentCommand.Execute();
                        break;
                    }
                case CommonEnums.DimensionType.Align:
                    {
                        IDrawObject drawObject = drawingItem.ObjectList.First();
                        CurrentCanvas.SetCommand(new AlignDimensionCommand(isEditMode: true, drawObject.CloneDrawingObjectWithSameId() as CompositeDimensionTool, this));
                        CurrentCanvas.CurrentCommand.Execute();
                        break;
                    }
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                    {
                        IDrawObject drawObject = drawingItem.ObjectList.First();
                        CurrentCanvas.SetCommand(new SmartDimensionCommand(isEditMode: true, drawObject.CloneDrawingObjectWithSameId() as CompositeDimensionTool, this));
                        CurrentCanvas.CurrentCommand.Execute();
                        break;
                    }
                case CommonEnums.DimensionType.Horizontal:
                case CommonEnums.DimensionType.Vertical:
                    {
                        IDrawObject otherDrawObject = drawingItem.ObjectList.First();
                        CurrentCanvas.SetCommand(new LinearDimensionCommand(isEditMode: true, otherDrawObject.CloneDrawingObjectWithSameId() as CompositeDimensionTool, this));
                        CurrentCanvas.CurrentCommand.Execute();
                        break;
                    }
                case CommonEnums.DimensionType.Diagonal:
                default:
                    break;
            }
        }

        private void OnFirstPointButton(object sender)
        {
            if (currentCanvas != null)
            {
                CurrentCanvas.CurrentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                ((DimensionBaseCommand)CurrentCanvas.CurrentCommand).UpdateRuntimeDimensionTool();
                HideForPointSelection(((UcDimensionInputControl)sender).BtnFirstPoint);
            }
        }

        private void OnSecondPointButton(object sender)
        {
            if (currentCanvas != null)
            {
                CurrentCanvas.CurrentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                ((DimensionBaseCommand)CurrentCanvas.CurrentCommand).UpdateRuntimeDimensionTool();
                HideForPointSelection(((UcDimensionInputControl)sender).BtnSecondPoint);
            }
        }

        private void OnThirdPointButton(object sender)
        {
            if (currentCanvas != null)
            {
                if (CurrentCanvas.CurrentCommand is SmartDimensionCommand)
                {
                    CurrentCanvas.CurrentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                }
                else
                {
                    CurrentCanvas.CurrentCommand.CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                }
                ((DimensionBaseCommand)CurrentCanvas.CurrentCommand).UpdateRuntimeDimensionTool();
                HideForPointSelection(((UcDimensionInputControl)sender).BtnThirdPoint);
            }
        }

        private void HideForPointSelection(Control button)
        {
            pointSelectionButton = button;
            IsHidden = true;
            SelectPoint?.Invoke();
        }

        private static bool IsEditingUnsupported(DrawingItem drawingItem)
        {
            return drawingItem.ShapeType.Equals(CommonEnums.EShape.JoinTool.ToString(), StringComparison.Ordinal) || drawingItem.ShapeType.Equals(CommonEnums.EShape.PolyLine.ToString(), StringComparison.Ordinal) || drawingItem.ShapeType.Equals(CommonEnums.EShape.MText.ToString(), StringComparison.Ordinal);
        }

        private void StoreEditedValues()
        {
            if (ucPropertyGridControlBase != null)
            {
                TextToolInputDataParameter textToolInputData = ((UcTextToolsInputShapeDialog)ucPropertyGridControlBase).TextToolInputData;
                UpdateDrawingItems.First(pair => pair.Key.Equals(ucPropertyGridControlBase.ShapeType.ToString(), StringComparison.Ordinal)).Value.MatchedObjectParameter = textToolInputData;
            }
            else
            {
                if (CurrentControl is not { InputParameter: ShapeEditInputParameters matchedObjectParameter } control)
                {
                    return;
                }
                if (control is UcDimensionInputControl dimensionControl)
                {
                    CommonEnums.DimensionType dimensionType = dimensionControl.DimensionType;
                    string groupType = $"{CommonEnums.EShape.Dimension}-{dimensionType}";
                    KeyValuePair<string, DrawingItem> group = UpdateDrawingItems.First(pair => pair.Key.StartsWith(control.ShapeType.ToString(), StringComparison.Ordinal) && pair.Value.ShapeType == groupType);
                    UpdateDimensionFromEditor(dimensionType);
                    group.Value.MatchedObjectParameter = matchedObjectParameter;
                }
                else
                {
                    UpdateDrawingItems.First(pair => pair.Key.Equals(control.ShapeType.ToString(), StringComparison.Ordinal)).Value.MatchedObjectParameter = matchedObjectParameter;
                }
            }
        }

        private static UcDrawingPropertyInputControlBase? GetInputControl(DrawingItem selectedObject, List<IShapeParameter> selectedObjectShapeParamList, ShapeEditInputParameters? existingParam)
        {
            IShapeParameter? shapeParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (shapeParameter == null)
            {
                return null;
            }
            if (selectedObject.ShapeType.Equals(CommonEnums.EShape.Line.ToString(), StringComparison.Ordinal))
            {
                return GetLinePropertyInputControlWithMatchedValue([.. selectedObjectShapeParamList.Cast<LineParameter>()], existingParam);
            }
            if (selectedObject.ShapeType.Equals(CommonEnums.EShape.Circle.ToString(), StringComparison.Ordinal))
            {
                return GetCirclePropertyInputControlWithMatchedValue([.. selectedObjectShapeParamList.Cast<CircleParameter>()], existingParam);
            }
            if (selectedObject.ShapeType.Equals(CommonEnums.EShape.Rectangle.ToString(), StringComparison.Ordinal))
            {
                return GetRectanglePropertyInputControlWithMatchedValue([.. selectedObjectShapeParamList.Cast<RectangleParameter>()], existingParam);
            }
            if (selectedObject.ShapeType.Equals(CommonEnums.EShape.Polygon.ToString(), StringComparison.Ordinal))
            {
                return GetPolygonPropertyInputControlWithMatchedValue([.. selectedObjectShapeParamList.Cast<PolygonParameter>()], existingParam);
            }
            if (!selectedObject.ShapeType.Equals(CommonEnums.EShape.Arc.ToString(), StringComparison.Ordinal) && !selectedObject.ShapeType.Equals(CommonEnums.EShape.Arc3.ToString(), StringComparison.Ordinal) && !selectedObject.ShapeType.Equals(CommonEnums.EShape.Arc2.ToString(), StringComparison.Ordinal))
            {
                if (selectedObject.ShapeType.Equals(CommonEnums.EShape.Ellipse.ToString(), StringComparison.Ordinal))
                {
                    return GetEllipsePropertyInputControlWithMatchedValue([.. selectedObjectShapeParamList.Cast<EllipseParameter>()], existingParam);
                }
                if (selectedObject.ShapeType.Equals(CommonEnums.EShape.Spline.ToString(), StringComparison.Ordinal))
                {
                    return GetSplinePropertyInputControlWithMatchedValue([.. selectedObjectShapeParamList.Cast<SplineParameter>()], existingParam);
                }
                if (selectedObject.ShapeType.Equals(CommonEnums.EShape.Point.ToString(), StringComparison.Ordinal))
                {
                    return GetPointPropertyInputControlWithMatchedValue([.. selectedObjectShapeParamList.Cast<PointParameter>()], existingParam);
                }
                if (selectedObject.ShapeType.StartsWith(CommonEnums.EShape.Dimension.ToString(), StringComparison.Ordinal))
                {
                    List<CompositeDimensionParameter> dimensionParameterlist = [.. selectedObjectShapeParamList.Cast<CompositeDimensionParameter>()];
                    return selectedObject.ShapeType.Contains('-', StringComparison.Ordinal)
                        ? GetDimensionPropertyInputControlWithMatchedValue(dimensionParameterlist, existingParam)
                        : null;
                }
                return null;
            }
            return GetArcPropertyInputControlWithMatchedValue(selectedObjectShapeParamList, existingParam);
        }

        private static UcDrawingPropertyInputControlBase? GetDimensionPropertyInputControlWithMatchedValue(List<CompositeDimensionParameter> dimensionParameterlist, ShapeEditInputParameters? existingParam)
        {
            CompositeDimensionParameter? dimensionParameterV = dimensionParameterlist.FirstOrDefault();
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
                if (dimensionParameterV is HorizontalDimensionParameter horizontalParam)
                {
                    DimensionInputParameter drawingObjectParameter = new(horizontalParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Dimension, drawingObjectParameter);
                }
                if (dimensionParameterV is VerticalDimensionParameter verticalParam)
                {
                    DimensionInputParameter otherDrawingObjectParameter = new(verticalParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Dimension, otherDrawingObjectParameter);
                }
                if (dimensionParameterV is AlignDimensionParameter alignParam)
                {
                    DimensionInputParameter secondDrawingObjectParameter = new(alignParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Dimension, secondDrawingObjectParameter);
                }
                if (dimensionParameterV is AngularDimensionParameter angularParam)
                {
                    DimensionInputParameter thirdDrawingObjectParameter = new(angularParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Dimension, thirdDrawingObjectParameter);
                }
                if (dimensionParameterV is RadiusDimensionParameter radiusParam)
                {
                    DimensionInputParameter fourthDrawingObjectParameter = new(radiusParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Dimension, fourthDrawingObjectParameter);
                }
                if (dimensionParameterV is DiameterDimensionParameter diameterParam)
                {
                    DimensionInputParameter fifthDrawingObjectParameter = new(diameterParam);
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Dimension, fifthDrawingObjectParameter);
                }
                return null;
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Dimension, existingParam);
        }

        private static UcTextToolsInputShapeDialog? GetTextPropertyControlWithMatchedValues(List<TextParameter> selectedObjectShapeParamList, ShapeEditInputParameters? existinglineInputParam)
        {
            TextParameter? firstObjectfromList = selectedObjectShapeParamList.FirstOrDefault();
            if (firstObjectfromList == null)
            {
                return null;
            }
            if (existinglineInputParam == null)
            {
                TextToolInputDataParameter textToolInputDataParameter = new();
                if (selectedObjectShapeParamList.All(x => (x.Text ?? throw new UnreachableException("Text has no value.")).Equals(firstObjectfromList.Text, StringComparison.Ordinal)))
                {
                    textToolInputDataParameter.Text = firstObjectfromList.Text;
                }
                bool flag = selectedObjectShapeParamList.All(x => x.FontSize.Equals(firstObjectfromList.FontSize));
                textToolInputDataParameter.FontSize = flag ? firstObjectfromList.FontSize : double.NaN;
                bool hasSameWidth = selectedObjectShapeParamList.All(x => x.TextWidth.Equals(firstObjectfromList.TextWidth));
                textToolInputDataParameter.TextWidth = hasSameWidth ? firstObjectfromList.TextWidth : double.NaN;
                bool hasSameSkew = selectedObjectShapeParamList.All(x => x.ObliqueAngle.Equals(firstObjectfromList.ObliqueAngle));
                textToolInputDataParameter.SkewAngle = hasSameSkew ? firstObjectfromList.ObliqueAngle : double.NaN;
                bool hasSameAngle = selectedObjectShapeParamList.All(x => x.Angle.Equals(firstObjectfromList.Angle));
                textToolInputDataParameter.FontAngle = hasSameAngle ? firstObjectfromList.Angle : double.NaN;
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

        private static UcDrawingPropertyInputControlBase? GetPointPropertyInputControlWithMatchedValue(List<PointParameter> selectedObjectShapeParamList, ShapeEditInputParameters? existinglineInputParam)
        {
            PointParameter? pointParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (pointParameter == null)
            {
                return null;
            }
            if (existinglineInputParam == null)
            {
                PointParameter otherPointParameter = new(UnitPoint.Null);
                PointParameter firstPointParam = pointParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (selectedObjectShapeParamList.All(x => x.X.EqualsInPrecision4(firstPointParam.X)))
                    {
                        otherPointParameter.X = firstPointParam.X;
                    }
                    if (selectedObjectShapeParamList.All(x => x.Y.EqualsInPrecision4(firstPointParam.Y)))
                    {
                        otherPointParameter.Y = firstPointParam.Y;
                    }
                }
                else
                {
                    otherPointParameter = firstPointParam;
                }
                return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Point, new PointInputParameter(otherPointParameter));
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Point, existinglineInputParam);
        }

        private static UcDrawingPropertyInputControlBase? GetSplinePropertyInputControlWithMatchedValue(List<SplineParameter> selectedObjectShapeParamList, ShapeEditInputParameters? existinglineInputParam)
        {
            SplineParameter? splineParameter = selectedObjectShapeParamList.FirstOrDefault();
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
                        UcSplineInputControl ucSplineInputControl = (UcSplineInputControl)DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Spline, new SplineInputParameter(splineParam)
                        {
                            Select = -1
                        });
                        ucSplineInputControl.HasControlPointMatched = true;
                        ucSplineInputControl.ControlPointsMatchCount = firstSpLineParam.ControlPoints.Count;
                        return ucSplineInputControl;
                    }
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Spline, new SplineInputParameter(splineParam)
                    {
                        Select = -1
                    });
                }
                splineParam = new SplineParameter(firstSpLineParam);
                return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Spline, new SplineInputParameter(splineParam)
                {
                    Select = 0
                });
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Spline, existinglineInputParam);
        }

        private static UcDrawingPropertyInputControlBase? GetEllipsePropertyInputControlWithMatchedValue(List<EllipseParameter> selectedObjectShapeParamList, ShapeEditInputParameters? existinglineInputParam)
        {
            EllipseParameter? ellipseParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (ellipseParameter == null)
            {
                return null;
            }
            if (existinglineInputParam == null)
            {
                EllipseParameter otherEllipseParameter = new(UnitPoint.Null);
                EllipseParameter firstEllipseParam = ellipseParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (selectedObjectShapeParamList.All(x => x.CenterPoint.EqualsInPrecision4(firstEllipseParam.CenterPoint)))
                    {
                        otherEllipseParameter.CenterPoint = firstEllipseParam.CenterPoint;
                    }
                    bool flag = selectedObjectShapeParamList.All(x => x.XRadius.EqualsInPrecision4(firstEllipseParam.XRadius));
                    otherEllipseParameter.XRadius = flag ? firstEllipseParam.XRadius : double.PositiveInfinity;
                    bool hasSameRadius = selectedObjectShapeParamList.All(x => x.YRadius.EqualsInPrecision4(firstEllipseParam.YRadius));
                    otherEllipseParameter.YRadius = hasSameRadius ? firstEllipseParam.YRadius : double.PositiveInfinity;
                }
                else
                {
                    otherEllipseParameter = firstEllipseParam;
                }
                return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Ellipse, new EllipseInputParameter(otherEllipseParameter));
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Ellipse, existinglineInputParam);
        }

        private static UcDrawingPropertyInputControlBase? GetLinePropertyInputControlWithMatchedValue(List<LineParameter> selectedObjectShapeParamList, ShapeEditInputParameters? existinglineInputParam)
        {
            LineParameter? lineParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (lineParameter == null)
            {
                return null;
            }
            if (existinglineInputParam == null)
            {
                LineParameter lineParam = new(UnitPoint.Null, UnitPoint.Null);
                LineParameter firstLineParam = lineParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    bool flag = selectedObjectShapeParamList.All(x => x.Angle.EqualsInPrecision4(firstLineParam.Angle));
                    lineParam.Angle = flag ? firstLineParam.Angle : double.PositiveInfinity;
                    if (selectedObjectShapeParamList.All(x => x.StartPoint.EqualsInPrecision4(firstLineParam.StartPoint)))
                    {
                        lineParam.StartPoint = firstLineParam.StartPoint;
                    }
                    if (selectedObjectShapeParamList.All(x => x.EndPoint.EqualsInPrecision4(firstLineParam.EndPoint)))
                    {
                        lineParam.EndPoint = firstLineParam.EndPoint;
                    }
                    if (selectedObjectShapeParamList.All(x => x.Length.EqualsInPrecision4(firstLineParam.Length)))
                    {
                        lineParam.Length = firstLineParam.Length;
                    }
                }
                else
                {
                    lineParam = firstLineParam;
                }
                return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Line, new LineInputParameter(lineParam));
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Line, existinglineInputParam);
        }

        private static UcDrawingPropertyInputControlBase? GetRectanglePropertyInputControlWithMatchedValue(List<RectangleParameter> selectedObjectShapeParamList, ShapeEditInputParameters? existingInputParam)
        {
            RectangleParameter? rectangleParameter = selectedObjectShapeParamList.FirstOrDefault();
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
                    bool hasSameAngle = selectedObjectShapeParamList.All(x => x.Angle.EqualsInPrecision4(firstrectangleParam.Angle));
                    rectangleInputParameter.Angle = hasSameAngle ? firstrectangleParam.Angle : double.PositiveInfinity;
                    if (flag)
                    {
                        rectangleInputParameter.StartPoint = firstrectangleParam.StartPoint;
                    }
                    else
                    {
                        double positiveInfinity = double.PositiveInfinity;
                        double otherPositiveInfinity = double.PositiveInfinity;
                        if (selectedObjectShapeParamList.All(x => x.StartPoint.XWhole.EqualsInPrecision4(firstrectangleParam.StartPoint.XWhole)))
                        {
                            positiveInfinity = firstrectangleParam.StartPoint.XWhole;
                        }
                        if (selectedObjectShapeParamList.All(x => x.StartPoint.YWhole.EqualsInPrecision4(firstrectangleParam.StartPoint.YWhole)))
                        {
                            otherPositiveInfinity = firstrectangleParam.StartPoint.YWhole;
                        }
                        rectangleInputParameter.StartPoint = new UnitPoint(positiveInfinity, otherPositiveInfinity);
                    }
                    if (selectedObjectShapeParamList.All(x => x.EndPoint.EqualsInPrecision4(firstrectangleParam.EndPoint)))
                    {
                        rectangleInputParameter.EndPoint = firstrectangleParam.EndPoint;
                    }
                    else
                    {
                        double secondPositiveInfinity = double.PositiveInfinity;
                        double thirdPositiveInfinity = double.PositiveInfinity;
                        if (selectedObjectShapeParamList.All(x => x.EndPoint.XWhole.EqualsInPrecision4(firstrectangleParam.EndPoint.XWhole)))
                        {
                            secondPositiveInfinity = firstrectangleParam.EndPoint.XWhole;
                        }
                        if (selectedObjectShapeParamList.All(x => x.EndPoint.YWhole.EqualsInPrecision4(firstrectangleParam.EndPoint.YWhole)))
                        {
                            thirdPositiveInfinity = firstrectangleParam.EndPoint.YWhole;
                        }
                        rectangleInputParameter.EndPoint = new UnitPoint(secondPositiveInfinity, thirdPositiveInfinity);
                    }
                    bool hasSameHeight = selectedObjectShapeParamList.All(x => x.Height.EqualsInPrecision4(firstrectangleParam.Height));
                    rectangleInputParameter.Height = hasSameHeight ? firstrectangleParam.Height : double.PositiveInfinity;
                    bool hasSameWidth = selectedObjectShapeParamList.All(x => x.Width.EqualsInPrecision4(firstrectangleParam.Width));
                    rectangleInputParameter.Width = hasSameWidth ? firstrectangleParam.Width : double.PositiveInfinity;
                    return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Rectangle, new RectangleInputParameter(rectangleInputParameter));
                }
                RectangleParameter rectParam = new(firstrectangleParam);
                return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Rectangle, new RectangleInputParameter(rectParam));
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Rectangle, existingInputParam);
        }

        private static UcDrawingPropertyInputControlBase? GetCirclePropertyInputControlWithMatchedValue(List<CircleParameter> selectedObjectShapeParamList, ShapeEditInputParameters? existingInputParam)
        {
            CircleParameter? circleParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (circleParameter == null)
            {
                return null;
            }
            if (existingInputParam == null)
            {
                CircleParameter otherCircleParameter = new(UnitPoint.Empty, 0.0);
                CircleParameter firstCircleParam = circleParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (selectedObjectShapeParamList.All(x => x.CenterPoint.EqualsInPrecision4(firstCircleParam.CenterPoint)))
                    {
                        otherCircleParameter.CenterPoint = firstCircleParam.CenterPoint;
                    }
                    bool flag = selectedObjectShapeParamList.All(x => x.Radius.EqualsInPrecision4(firstCircleParam.Radius));
                    otherCircleParameter.Radius = flag ? firstCircleParam.Radius : double.PositiveInfinity;
                }
                else
                {
                    otherCircleParameter = firstCircleParam;
                }
                return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Circle, new CircleInputParameter(otherCircleParameter));
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Circle, existingInputParam);
        }

        private static UcDrawingPropertyInputControlBase? GetPolygonPropertyInputControlWithMatchedValue(List<PolygonParameter> selectedObjectShapeParamList, ShapeEditInputParameters? existingInputParam)
        {
            PolygonParameter? polygonParameter = selectedObjectShapeParamList.FirstOrDefault();
            if (polygonParameter == null)
            {
                return null;
            }
            if (existingInputParam == null)
            {
                PolygonParameter otherPolygonParameter = new(UnitPoint.Empty, 0.0, 0);
                PolygonParameter firstPolygonParam = polygonParameter;
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (selectedObjectShapeParamList.All(x => x.CenterPoint.EqualsInPrecision4(firstPolygonParam.CenterPoint)))
                    {
                        otherPolygonParameter.CenterPoint = firstPolygonParam.CenterPoint;
                    }
                    bool flag = selectedObjectShapeParamList.All(x => x.Radius.EqualsInPrecision4(firstPolygonParam.Radius));
                    otherPolygonParameter.Radius = flag ? firstPolygonParam.Radius : double.PositiveInfinity;
                    if (selectedObjectShapeParamList.All(x => x.Sides.Equals(firstPolygonParam.Sides)))
                    {
                        otherPolygonParameter.Sides = firstPolygonParam.Sides;
                    }
                }
                else
                {
                    otherPolygonParameter = firstPolygonParam;
                }
                return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Polygon, new PolygonInputParameter(otherPolygonParameter));
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(CommonEnums.EShape.Polygon, existingInputParam);
        }

        private static UcDrawingPropertyInputControlBase? GetArcPropertyInputControlWithMatchedValue(List<IShapeParameter> selectedObjectShapeParamList, ShapeEditInputParameters? existingInputParam)
        {
            IShapeParameter? shapeParameter = selectedObjectShapeParamList.FirstOrDefault();
            CommonEnums.EShape drawingObjectType = CommonEnums.EShape.Arc;
            if (existingInputParam == null)
            {
                ArcParameter? firstArcParam = (shapeParameter is Arc3Parameter arc3Parameter) ? arc3Parameter.GetArcParameter() : (shapeParameter as ArcParameter);
                if (selectedObjectShapeParamList.Count > 1)
                {
                    if (firstArcParam == null)
                    {
                        return null;
                    }
                    ArcInputParameter arcInputParameter = new();
                    if (selectedObjectShapeParamList.All(x => ((x is ArcParameter) ? (ArcParameter)x : ((Arc3Parameter)x).GetArcParameter()).CenterPoint.EqualsInPrecision4(firstArcParam.CenterPoint)))
                    {
                        arcInputParameter.CenterPoint = firstArcParam.CenterPoint;
                    }
                    else
                    {
                        double otherPositiveInfinity = double.PositiveInfinity;
                        double positiveInfinity = double.PositiveInfinity;
                        if (selectedObjectShapeParamList.All(x => ((x is ArcParameter) ? (ArcParameter)x : ((Arc3Parameter)x).GetArcParameter()).CenterPoint.XWhole.EqualsInPrecision4(firstArcParam.CenterPoint.XWhole)))
                        {
                            otherPositiveInfinity = firstArcParam.CenterPoint.XWhole;
                        }
                        if (selectedObjectShapeParamList.All(x => ((x is ArcParameter) ? (ArcParameter)x : ((Arc3Parameter)x).GetArcParameter()).CenterPoint.YWhole.EqualsInPrecision4(firstArcParam.CenterPoint.YWhole)))
                        {
                            positiveInfinity = firstArcParam.CenterPoint.YWhole;
                        }
                        arcInputParameter.CenterPoint = new UnitPoint(otherPositiveInfinity, positiveInfinity);
                    }
                    int num = Enumerable.Count(selectedObjectShapeParamList, x => ((x is ArcParameter) ? (ArcParameter)x : ((Arc3Parameter)x).GetArcParameter()).Radius.EqualsInPrecision4(firstArcParam.Radius));
                    bool flag = num == selectedObjectShapeParamList.Count;
                    arcInputParameter.Radius = flag ? firstArcParam.Radius : double.NaN;
                    int startMatches = Enumerable.Count(selectedObjectShapeParamList, x => ((x is ArcParameter) ? (ArcParameter)x : ((Arc3Parameter)x).GetArcParameter()).StartAngle.EqualsInPrecision4(firstArcParam.StartAngle));
                    bool hasSameStart = startMatches == selectedObjectShapeParamList.Count;
                    arcInputParameter.StartAngle = hasSameStart ? firstArcParam.StartAngle : double.NaN;
                    int endMatches = Enumerable.Count(selectedObjectShapeParamList, x => ((x is ArcParameter) ? (ArcParameter)x : ((Arc3Parameter)x).GetArcParameter()).EndAngle.EqualsInPrecision4(firstArcParam.EndAngle));
                    bool hasSameEnd = endMatches == selectedObjectShapeParamList.Count;
                    arcInputParameter.EndAngle = hasSameEnd ? firstArcParam.EndAngle : double.NaN;
                    return DrawingInputControlHelper.GetPropertyInputControlV2(drawingObjectType, new ArcInputParameter(arcInputParameter));
                }
                ArcInputParameter drawingObjectParameter = new(firstArcParam);
                return DrawingInputControlHelper.GetPropertyInputControlV2(drawingObjectType, drawingObjectParameter);
            }
            return DrawingInputControlHelper.GetPropertyInputControlV2(drawingObjectType, existingInputParam);
        }

        public void UpdateAllSelectedItems()
        {
            CadCanvas? wPFCadCanvas = currentCanvas as CadCanvas;
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            (selectedIDrawObjects ?? throw new UnreachableException("selectedIDrawObjects has no value.")).ToList().ForEach(CurrentCanvas.DataModel.AddObjectToSelectedList);
            (wPFCadCanvas ?? throw new UnreachableException("wPFCadCanvas has no value.")).DataModel.UndoRedoBuffer.StartNewCommandBunch();
            foreach (KeyValuePair<string, DrawingItem> updateDrawingItem in UpdateDrawingItems)
            {
                ShapeEditInputParameters? matchedObjectParameter = updateDrawingItem.Value.MatchedObjectParameter;
                if (updateDrawingItem.Key.Equals("All", StringComparison.Ordinal))
                {
                    continue;
                }
                if (updateDrawingItem.Value.ObjectList != null && matchedObjectParameter != null)
                {
                    List<string> texts = [.. updateDrawingItem.Value.ObjectList.Select(drawObject => drawObject.Id)];
                    List<IShapeParameter> list = [];
                    List<IShapeParameter> collection = [.. updateDrawingItem.Value.ObjectList.Select(dObj => dObj.ShapeParam.CloneParameter())];
                    list.AddRange(collection);
                    if (matchedObjectParameter is TextToolInputDataParameter textToolInputDataParameter)
                    {
                        textToolInputDataParameter.UpdateOriginalObjects(updateDrawingItem.Value.ObjectList, CurrentCanvas);
                    }
                    else if (matchedObjectParameter is DimensionInputParameter dimensionInputParameter)
                    {
                        dimensionInputParameter.UpdateOriginalObjects(updateDrawingItem.Value.ObjectList, CurrentCanvas);
                    }
                    else
                    {
                        matchedObjectParameter.UpdateOriginalObjects(updateDrawingItem.Value.ObjectList);
                    }
                    List<IShapeParameter> shapeParameters = [];
                    updateDrawingItem.Value.ObjectList.ForEach(otherDrawObject =>
                    {
                        shapeParameters.Add(otherDrawObject.ShapeParam);
                    });
                    wPFCadCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoDrawingPropertyEdit(texts, list, shapeParameters));
                }
                CurrentCanvas.DataModel.UpdateRTree();
            }
            wPFCadCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void RemoveMultiDimensionGroups()
        {
            if (UpdateDrawingItems.Count <= 0)
            {
                return;
            }
            List<KeyValuePair<string, DrawingItem>> groups = [.. UpdateDrawingItems.Where(pair => pair.Key.StartsWith("Dimension", StringComparison.Ordinal) && pair.Value.Count > 1)];
            foreach (KeyValuePair<string, DrawingItem> group in groups)
            {
                _ = UpdateDrawingItems.Remove(group);
            }
        }

        private void UpdateDimensionFromEditor(CommonEnums.DimensionType dimensionType)
        {
            if (CurrentCanvas.CurrentCommand is not DimensionBaseCommand)
            {
                return;
            }
            switch (dimensionType)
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
                case CommonEnums.DimensionType.Diagonal:
                default:
                    break;
            }
        }

    }
}
