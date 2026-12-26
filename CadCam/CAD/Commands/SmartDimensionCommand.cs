using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics.CodeAnalysis;
using SteelsFab.CadCam.CAD.Input.InputParamClasses;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAD.Commands
{
    internal class SmartDimensionCommand : DimensionBaseCommand
    {
        private IDrawObject? pickedOwner;

        private IDrawObject? pickedChild;

        private UnitPoint firstPoint;

        private UnitPoint secondPoint;

        private UnitPoint textPoint;

        private bool isTypeAutomatic;

        public SmartDimensionCommand()
        {
            isTypeAutomatic = true;
            CaptureSnapPoint = true;
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        internal SmartDimensionCommand(bool isEditMode, CompositeDimensionTool? compositeDimensionTool, DrawingProperties form)
        {
            IsEditMode = isEditMode;
            ExistingObject = compositeDimensionTool;
            PropertyDialog = form;
            CaptureSnapPoint = true;
            isTypeAutomatic = false;
        }

        public override void Execute()
        {
            if (IsEditMode && ExistingObject is { ShapeParam: DiameterDimensionParameter or RadiusDimensionParameter } existing)
            {
                CurrentCanvas.NewDrawingObject = existing.Clone();
                LoadExisting(existing.ShapeParam);
            }
        }

        public override void Cancel()
        {
            CancelDimensionCommand(CommandEnums.CommandStatusExtended.Step2);
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.OperationFailed, "OPERATION_FAILED"),
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_OBJECT"));
        }

        protected override void OnPlaceClick(UnitPoint mousePoint)
        {
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    PickObject(mousePoint);
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    CompleteDimensionTool(CurrentCanvas);
                    ClearPicks();
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
        }

        protected override void OnEditClick(UnitPoint mousePoint)
        {
            if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step2)
            {
                EditDimension(() => EditTextPoint(mousePoint));
            }
        }

        protected override void OnMouseMove(UnitPoint mousePoint)
        {
            if (CurrentCommandStatusExtended != CommandEnums.CommandStatusExtended.Step2)
            {
                return;
            }

            if (!IsEditMode)
            {
                DragNewSmartDimension(mousePoint);
            }
            else if (CurrentCanvas.NewDrawingObject is CompositeDimensionTool dimension)
            {
                dimension.UpdateDimensionTool(mousePoint);
                textPoint = mousePoint;
            }
        }

        private void PickObject(UnitPoint mousePoint)
        {
            IDrawObject? drawingObjectToMeasure = GetDrawingObjectToMeasure(mousePoint, CurrentCanvas);
            if (CanMeasure(drawingObjectToMeasure))
            {
                IDrawObject? childDrawingObject = GetChildDrawingObject(mousePoint, drawingObjectToMeasure, CurrentCanvas);
                // A part is only measured by one of its edges or holes.
                if (drawingObjectToMeasure.ObjectType != CommonEnums.EShape.CAMShape || childDrawingObject != null)
                {
                    MeasurePicked(mousePoint, drawingObjectToMeasure, childDrawingObject);
                }
            }
        }

        private void MeasurePicked(UnitPoint mousePoint, IDrawObject otherDrawObject, IDrawObject? secondDrawObject)
        {
            IDrawObject drawObject = secondDrawObject ?? otherDrawObject;
            pickedOwner = otherDrawObject;
            pickedChild = secondDrawObject;
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Circle:
                    ShowDiameterDimension(mousePoint, otherDrawObject, secondDrawObject);
                    break;
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.Rectangle:
                case CommonEnums.EShape.PolyLine:
                case CommonEnums.EShape.Polygon:
                    {
                        firstPoint = ShapeHelper.GetStartPoint(drawObject);
                        secondPoint = ShapeHelper.GetEndPoint(drawObject);
                        OrderBottomUp(ref firstPoint, ref secondPoint);
                        CommonEnums.DimensionType? onlyAxis = OnlyAxis(firstPoint, secondPoint);
                        isTypeAutomatic &= onlyAxis == null;
                        CommonEnums.DimensionType dimensionType = onlyAxis ?? CommonEnums.DimensionType.Horizontal;
                        ShowLinearDimension(dimensionType, mousePoint, otherDrawObject, secondDrawObject);
                        break;
                    }
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                case CommonEnums.EShape.Curve:
                    ShowRadiusDimension(mousePoint, otherDrawObject, secondDrawObject);
                    break;
                case CommonEnums.EShape.Ellipse or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                    CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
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
                    break;
            }
        }

        private void ShowLinearDimension(CommonEnums.DimensionType current, UnitPoint mousePoint, IDrawObject? firstDrawObject, IDrawObject? secondDrawObject)
        {
            if (firstDrawObject is null)
            {
                return;
            }
            CompositeDimensionTool? dimensionToolV = null;
            switch (current)
            {
                case CommonEnums.DimensionType.Horizontal:
                    {
                        HorizontalDimensionParameter horizontalDimensionParameter = new(mousePoint, firstDrawObject, secondDrawObject)
                        {
                            Step1point = firstPoint,
                            Step2point = secondPoint
                        };
                        dimensionToolV = HorizontalDimensionTool.GetDimesion(horizontalDimensionParameter);
                        break;
                    }
                case CommonEnums.DimensionType.Vertical:
                    {
                        VerticalDimensionParameter verticalDimensionParameter = new(mousePoint, firstDrawObject, secondDrawObject)
                        {
                            Step1point = firstPoint,
                            Step2point = secondPoint,
                            Step3point = mousePoint
                        };
                        dimensionToolV = VerticalDimensionTool.GetDimesion(verticalDimensionParameter);
                        break;
                    }
                case CommonEnums.DimensionType.Align:
                    {
                        AlignDimensionParameter alignDimensionParameter = new(mousePoint, firstDrawObject, secondDrawObject)
                        {
                            Step1point = firstPoint,
                            Step2point = secondPoint,
                            Step3point = mousePoint
                        };
                        dimensionToolV = AlignDimensionTool.GetDimesion(alignDimensionParameter);
                        break;
                    }
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Angular:
                case CommonEnums.DimensionType.Diameter:
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
            if (dimensionToolV != null)
            {
                CurrentCanvas.NewDrawingObject = dimensionToolV;
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
            }
        }

        private void ShowRadiusDimension(UnitPoint mousePoint, IDrawObject firstDrawObject, IDrawObject? secondDrawObject = null)
        {
            RadiusDimensionParameter radiusDimensionParameter = new(mousePoint, firstDrawObject, secondDrawObject)
            {
                Step1point = mousePoint,
                Step3point = mousePoint
            };
            CompositeDimensionTool dimesion = RadiusDimensionTool.GetDimesion(radiusDimensionParameter);
            if (dimesion != null)
            {
                CurrentCanvas.NewDrawingObject = dimesion;
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
            }
        }

        private void ShowDiameterDimension(UnitPoint mousePoint, IDrawObject firstDrawObject, IDrawObject? secondDrawObject = null)
        {
            DiameterDimensionParameter diameterDimensionParameter = new(mousePoint, firstDrawObject, secondDrawObject);
            CompositeDimensionTool dimesion = DiameterDimensionTool.GetDimesion(diameterDimensionParameter);
            diameterDimensionParameter.Step3point = mousePoint;
            if (dimesion != null)
            {
                CurrentCanvas.NewDrawingObject = dimesion;
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
            }
        }

        private void DragNewSmartDimension(UnitPoint mousePoint)
        {
            if (CurrentCanvas.NewDrawingObject is not CompositeDimensionTool { DimensionType: var dimensionType } dimensionToolV)
            {
                ClearPicks();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            CommonEnums.DimensionType otherDimensionType = TypeForTextAt(dimensionType, mousePoint, firstPoint, secondPoint);
            if (dimensionType == otherDimensionType)
            {
                dimensionToolV.UpdateDimensionTool(mousePoint);
            }
            else
            {
                ShowLinearDimension(otherDimensionType, mousePoint, pickedOwner, pickedChild);
            }
        }

        private CommonEnums.DimensionType TypeForTextAt(CommonEnums.DimensionType current, UnitPoint mousePoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            if (!isTypeAutomatic)
            {
                return current;
            }
            if (current is not CommonEnums.DimensionType.Radius and not CommonEnums.DimensionType.Diameter)
            {
                bool flag = IsBetween(mousePoint.X, firstUnitPoint.X, secondUnitPoint.X);
                bool isBetween = IsBetween(mousePoint.Y, firstUnitPoint.Y, secondUnitPoint.Y);
                return current == CommonEnums.DimensionType.Horizontal && flag
                    ? CommonEnums.DimensionType.Horizontal
                    : current == CommonEnums.DimensionType.Vertical && isBetween
                    ? CommonEnums.DimensionType.Vertical
                    : current == CommonEnums.DimensionType.Align && IsBesideSegment(mousePoint, firstUnitPoint, secondUnitPoint)
                    ? CommonEnums.DimensionType.Align
                    : flag ? CommonEnums.DimensionType.Horizontal : isBetween ? CommonEnums.DimensionType.Vertical : CommonEnums.DimensionType.Align;
            }
            return current;
        }

        /// <returns>Whether the point lies beside the line between the two points, not past either end.</returns>
        private static bool IsBesideSegment(UnitPoint mousePoint, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return IsBesideEnd(mousePoint, firstUnitPoint, secondUnitPoint) && IsBesideEnd(mousePoint, secondUnitPoint, firstUnitPoint);
        }

        /// <returns>Whether the point is within a right angle of the line, seen from <paramref name="end"/>.</returns>
        private static bool IsBesideEnd(UnitPoint point, UnitPoint end, UnitPoint other)
        {
            double along = LineHelper.LineAngle(end, other) % 360.0;
            double direction = LineHelper.LineAngle(end, point) % 360.0;
            return LineHelper.IsAngleInBetween(direction, (along - 90.0 + 360.0) % 360.0, along)
                || LineHelper.IsAngleInBetween(direction, along, (along + 90.0 + 360.0) % 360.0);
        }

        private static bool CanMeasure([NotNullWhen(true)] IDrawObject? drawObject)
        {
            return drawObject != null && drawObject.ObjectType switch
            {
                CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or CommonEnums.EShape.CAMShape or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or CommonEnums.EShape.Curve or CommonEnums.EShape.JoinTool => true,
                CommonEnums.EShape.Ellipse
                    or CommonEnums.EShape.Text
                    or CommonEnums.EShape.ClosedShape
                    or CommonEnums.EShape.LeadInLeadOut
                    or CommonEnums.EShape.CuttingTool
                    or CommonEnums.EShape.BezierCurve
                    or CommonEnums.EShape.PolyBezierCurve
                    or CommonEnums.EShape.Remnant
                    or CommonEnums.EShape.Dimension
                    or CommonEnums.EShape.Insert
                    or CommonEnums.EShape.Spline
                    or CommonEnums.EShape.MText
                    or CommonEnums.EShape.RectangleUsingHeightWidth
                    or CommonEnums.EShape.RectangleUsingStartPointEndPoint
                    or CommonEnums.EShape.LineUsingInputDialog
                    or CommonEnums.EShape.CircleUsingInputDialog
                    or CommonEnums.EShape.PolygonUsingInputDialog
                    or CommonEnums.EShape.EllipseUsingInputDialog
                    or CommonEnums.EShape.ErrorTool
                    or CommonEnums.EShape.Point
                    or CommonEnums.EShape.Oval
                    or CommonEnums.EShape.RadiusSlot
                    or CommonEnums.EShape.CommonCutGuide
                    or CommonEnums.EShape.CommonCutLeadGuide
                    or CommonEnums.EShape.CommonCutLeadDirectionGuide
                    or CommonEnums.EShape.Square
                    or CommonEnums.EShape.EquilateralTriangle
                    or CommonEnums.EShape.Triangle
                    or CommonEnums.EShape.IrregularShape
                    or CommonEnums.EShape.Image
                    or CommonEnums.EShape.TextMark => false,
                _ => false,
            };
        }

        private static void OrderBottomUp(ref UnitPoint mousePoint, ref UnitPoint unitPoint)
        {
            if (mousePoint.YWhole > unitPoint.YWhole)
            {
                (unitPoint, mousePoint) = (mousePoint, unitPoint);
            }
        }

        protected override void ClearPicks()
        {
            pickedChild = null;
            pickedOwner = null;
            firstPoint = UnitPoint.Empty;
            secondPoint = UnitPoint.Empty;
            isTypeAutomatic = true;
            textPoint = UnitPoint.Empty;
        }

        private void LoadExisting(IShapeParameter parameter)
        {
            DimensionInputParameter? input = parameter switch
            {
                DiameterDimensionParameter first => new DimensionInputParameter(first),
                RadiusDimensionParameter second => new DimensionInputParameter(second),
                _ => null
            };
            if (input != null)
            {
                LocalDimensionInputParameter = input;
                SetLocalMembers(input);
            }
        }

        private void SetLocalMembers(DimensionInputParameter dimensionInputParam)
        {
            UnitPoint unitPoint = new(dimensionInputParam.Xs, dimensionInputParam.Ys);
            UnitPoint otherSecondPoint = new(dimensionInputParam.Xe, dimensionInputParam.Ye);
            UnitPoint otherTextPoint = new(dimensionInputParam.XLocationPoint, dimensionInputParam.YLocationPoint);
            firstPoint = unitPoint;
            secondPoint = otherSecondPoint;
            textPoint = otherTextPoint;
        }

        protected override void ReadPoints(DimensionInputParameter input, UnitPoint clicked)
        {
            textPoint = clicked;
            firstPoint = new UnitPoint(input.Xs, input.Ys);
            secondPoint = new UnitPoint(input.Xe, input.Ye);
        }

        public void UpdateDimensionToolAndParameter()
        {
            if (!TryReadDimensionInput())
            {
                return;
            }

            bool flag = RefreshTextPoint(LocalDimensionInputParameter);
            if (CurrentCanvas.NewDrawingObject is not CompositeDimensionTool dimension)
            {
                return;
            }

            if (flag)
            {
                NewDimensionTool = dimension;
                dimension.UpdateDimensionTool(textPoint);
                RememberTextPoint(dimension, textPoint);
            }
            SetUpdatedParameter(dimension);
        }

        public override void UpdateRuntimeDimensionTool()
        {
            if (!TryReadDimensionInput())
            {
                return;
            }

            if (RefreshTextPoint(LocalDimensionInputParameter) && NewDimensionTool != null)
            {
                NewDimensionTool.UpdateDimensionTool(textPoint);
                CurrentCanvas.NewDrawingObject = NewDimensionTool;
            }
        }

        private bool RefreshTextPoint(DimensionInputParameter input)
        {
            UnitPoint moved = new(input.XLocationPoint, input.YLocationPoint);
            if (!IsPointChanged(textPoint, moved))
            {
                return false;
            }

            textPoint = moved;
            return true;
        }

        private static void RememberTextPoint(CompositeDimensionTool compositeDimensionTool, UnitPoint unitPoint)
        {
            if (compositeDimensionTool.ShapeParam is RadiusDimensionParameter radiusDimensionParameter)
            {
                radiusDimensionParameter.Step3point = unitPoint;
            }
            if (compositeDimensionTool.ShapeParam is DiameterDimensionParameter diameterDimensionParameter)
            {
                diameterDimensionParameter.Step3point = unitPoint;
            }
        }
    }
}
