using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
    [ProtoContract]
    internal class MarkingShapeLeadPoint : LeadPoint
    {
        public MarkingShapeLeadPoint()
        {
        }

        public MarkingShapeLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        public MarkingShapeLeadPoint(NewLeadPointInput newLeadPointInput0)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings(), bool0: false)
        {
            BuildNew(newLeadPointInput0);
        }

        public MarkingShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0)
            : this((LeadPointInput)updateLeadPointInput0)
        {
        }

        public MarkingShapeLeadPoint(LeadPointInput leadPointInput0)
        {
            ArgumentNullException.ThrowIfNull(leadPointInput0);
            BuildNew(leadPointInput0);
        }

        public MarkingShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput0, bool _)
        {
            SetManualCuttingDirectionSettings(updateLeadPointInput0);
            updateLeadPointInput0.MousePoint = updateLeadPointInput0.RequireOldLeadPoint().LiloPointOnShape;
            BuildUpdated(updateLeadPointInput0);
        }

        private void BuildNew(LeadPointInput leadPointInput_0)
        {
            CloseShapeTool closeShapeTool = leadPointInput_0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = leadPointInput_0.RequireTargetCamShape();
            CuttingDirection = CommonEnums.ERotationDirection.CW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.EOperationMode.Marking;
            IsOuterLead = true;
            DrawObjects = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Select(idrawObject_0 => idrawObject_0.Clone())];
            CamShape = targetCamShape;
            OriginalDrawObject = closeShapeTool;
            UnitPoint unitPoint_ = UnitPoint.Empty;
            Configuration configuration_;
            if (leadPointInput_0 is NewLeadPointInput newLeadPointInput)
            {
                configuration_ = newLeadPointInput.Configuration;
            }
            else if (leadPointInput_0 is NewLeadPointManuallyInput newLeadPointManuallyInput)
            {
                configuration_ = newLeadPointManuallyInput.Configuration;
                unitPoint_ = newLeadPointManuallyInput.MousePoint;
            }
            else if (leadPointInput_0 is UpdateLeadPointInput updateLeadPointInput)
            {
                configuration_ = updateLeadPointInput.Configuration;
                unitPoint_ = updateLeadPointInput.MousePoint;
            }
            else
            {
                throw new InvalidOperationException("The lead input has no configuration.");
            }
            if (!TryPlaceNewMarkingLead(unitPoint_, this, configuration_))
            {
                throw new LeadPointFailedException();
            }
        }

        private void BuildUpdated(UpdateLeadPointInput updateLeadPointInput_0)
        {
            CloseShapeTool originalDrawObject = updateLeadPointInput_0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput_0.RequireTargetCamShape();
            CuttingDirection = CommonEnums.ERotationDirection.CW;
            OperationMode = CommonEnums.EOperationMode.Marking;
            IsOuterLead = true;
            DrawObjects = updateLeadPointInput_0.RequireOldLeadPoint().DrawObjects;
            CamShape = targetCamShape;
            OriginalDrawObject = originalDrawObject;

            Configuration configuration_ = updateLeadPointInput_0.Configuration;
            UnitPoint unitPoint_ = updateLeadPointInput_0.MousePoint;
            SetManualCuttingDirectionSettings(updateLeadPointInput_0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            if (!TryPlaceUpdatedMarkingLead(unitPoint_, this, configuration_))
            {
                throw new LeadPointFailedException();
            }
        }

        private static bool TryPlaceNewMarkingLead(UnitPoint unitPoint_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list_);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            if (!unitPoint_0.IsEmpty && PointHelper.Distance(unitPoint_0, list_.First().ShapeParam.Points.First()) > PointHelper.Distance(unitPoint_0, list_.Last().ShapeParam.Points.Last()))
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            leadPoint_0.DrawObjects = list_;
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.Last();
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    leadPoint_0.IsLiloPointOnShapeDifferent = true;
                    leadPoint_0.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
                    PlaceMarkingLeadOnCurve(drawObject, leadPoint_0, configuration_0);
                    break;
                case CommonEnums.EShape.Line:
                    leadPoint_0.IsLiloPointOnShapeDifferent = true;
                    leadPoint_0.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
                    PlaceMarkingLeadOnLine(drawObject, leadPoint_0, configuration_0);
                    break;
                case CommonEnums.EShape.Circle:
                    leadPoint_0.IsLiloPointOnShapeDifferent = false;
                    PlaceMarkingLeadOnCircle(drawObject, leadPoint_0, configuration_0);
                    break;
                case CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or
                    CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                    CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                    break;
                case CommonEnums.EShape.Ellipse:
                    leadPoint_0.IsLiloPointOnShapeDifferent = false;
                    PlaceMarkingLeadOnEllipse(drawObject, leadPoint_0, configuration_0);
                    break;
            }
            switch (drawObject2.ObjectType)
            {
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.Curve:
                    leadPoint_0.LoPointOnShape = ShapeHelper.GetEndPoint(drawObject2);
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    return true;
                case CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or
                    CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                    CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                    return false;
                case CommonEnums.EShape.Circle:
                case CommonEnums.EShape.Ellipse:
                    leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                    return true;
            }
        }

        private static bool TryPlaceUpdatedMarkingLead(UnitPoint unitPoint_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            List<IDrawObject> list_ = leadPoint_0.DrawObjects.CloneWithSameId();
            List<IDrawObject> list_2 = ShapeHelper.ConvertShapesToLinesAndCurves(list_);
            ShapeHelper.ConnectShapes(ref list_2);
            if (!unitPoint_0.IsEmpty && PointHelper.Distance(unitPoint_0, list_2.First().ShapeParam.Points.First()) > PointHelper.Distance(unitPoint_0, list_2.Last().ShapeParam.Points.Last()))
            {
                ShapeHelper.ReverseShapes(ref list_2);
            }
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_2);
            }
            IDrawObject drawObject = list_2.First();
            IDrawObject drawObject2 = list_2.Last();
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    leadPoint_0.IsLiloPointOnShapeDifferent = true;
                    leadPoint_0.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
                    PlaceMarkingLeadOnCurve(drawObject, leadPoint_0, configuration_0);
                    break;
                case CommonEnums.EShape.Line:
                    leadPoint_0.IsLiloPointOnShapeDifferent = true;
                    leadPoint_0.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
                    PlaceMarkingLeadOnLine(drawObject, leadPoint_0, configuration_0);
                    break;
                case CommonEnums.EShape.Circle:
                    leadPoint_0.IsLiloPointOnShapeDifferent = false;
                    PlaceMarkingLeadOnCircle(drawObject, leadPoint_0, configuration_0);
                    break;
                case CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or
                    CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                    CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                    break;
                case CommonEnums.EShape.Ellipse:
                    leadPoint_0.IsLiloPointOnShapeDifferent = false;
                    PlaceMarkingLeadOnEllipse(drawObject, leadPoint_0, configuration_0);
                    break;
            }
            switch (drawObject2.ObjectType)
            {
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.Curve:
                    leadPoint_0.LoPointOnShape = ShapeHelper.GetEndPoint(drawObject2);
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    return true;
                case CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or CommonEnums.EShape.PolyLine or
                    CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                    CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                    CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                    CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                    CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                    CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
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
                    return false;
                case CommonEnums.EShape.Circle:
                case CommonEnums.EShape.Ellipse:
                    leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                    return true;
            }
        }

        private static void PlaceMarkingLeadOnLine(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            double num = leadPoint_0.LeadInLength;
            double num2 = leadPoint_0.LeadInRadius;
            double leadInAngle = leadPoint_0.LeadInAngle;
            double num3 = leadPoint_0.LeadInLength;
            double num4 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings))
            {
                leadPoint_0.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && num2 != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        num2 = 3.0 * num4;
                        num = num2 * 2.0 * 3.14 / 5.0;
                    }
                    double num5 = num / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool0: false);
                    double num6 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                    if (num != 0.0 && num2 != 0.0)
                    {
                        double double_ = num6 - num5;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_, bool0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                        leadPoint_0.LeadInLength = 0.0;
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    }
                    else
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                    }
                }
                else
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
            }
            else
            {
                double num7 = shapeAngle;
                double num8;
                if (!useManualLeadInLeadOutSettings)
                {
                    num8 = num7 + 180.0;
                    num3 = 2.0 * num4;
                }
                else
                {
                    num8 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num3, num8, bool0: true);
                leadPoint_0.LeadInLength = num3;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                leadPoint_0.PreviousLeadInObjectAngle = leadPoint_0.LeadInAngle;
                leadPoint_0.LeadInLength = 0.0;
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
            }
        }

        private static void PlaceMarkingLeadOnCurve(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            CurveTool? curveTool = idrawObject_0 as CurveTool;
            _ = leadPoint_0.LeadInLength;
            _ = leadPoint_0.LeadInRadius;
            double num = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            double num2 = LineHelper.LineAngle((curveTool ?? throw new UnreachableException("curveTool has no value.")).CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            if (configuration_0.UseManualLeadInLeadOutSettings)
            {
                if (leadPoint_0.IsLeadInAsArcSelected)
                {
                    if (leadPoint_0.LeadInLength == 0.0 && leadPoint_0.LeadInRadius == 0.0)
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                        return;
                    }
                    double num3 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num2), leadPoint_0.LeadInRadius, bool0: false);
                    double double_ = num2 - num3 + 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadInRadius, double_, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                }
                else if (leadPoint_0.LeadInLength == 0.0)
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
                else
                {
                    double double_2 = num2 + 90.0 - leadPoint_0.LeadInAngle;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_2, bool0: true);
                    leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                    leadPoint_0.PreviousLeadInObjectAngle = leadPoint_0.LeadInAngle;
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                }
            }
            else
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                double leadInRadius = 3.0 * num;
                double leadInLength = leadInRadius * 2.0 * 3.14 / 5.0;
                CurveTool curveTool2 = curveTool;
                if (leadInLength != 0.0 && leadInRadius != 0.0)
                {
                    num2 = LineHelper.LineAngle(curveTool2.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
                    double num4 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num2), leadInRadius, bool0: false);
                    double num5 = num2 - num4 + 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadInRadius, num5, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                    leadPoint_0.LeadInLength = leadInLength;
                    leadPoint_0.LeadInRadius = leadInRadius;
                    leadPoint_0.LeadInAngle = num5;
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                }
                else
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
            }
        }

        private static void PlaceMarkingLeadOnCircle(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            CircleTool? circleTool = idrawObject_0 as CircleTool;
            double num;
            double num2;
            int num3 = 0;
            double num4 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            if (configuration_0.UseManualLeadInLeadOutSettings)
            {
                leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle((circleTool ?? throw new UnreachableException("circleTool has no value.")).CircleParam.CenterPoint, circleTool.CircleParam.Radius, num3, bool0: true);
                if (leadPoint_0.IsLeadInAsArcSelected)
                {
                    if (leadPoint_0.LeadInLength == 0.0 && leadPoint_0.LeadInRadius == 0.0)
                    {
                        leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                        leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                        return;
                    }
                    double num5 = leadPoint_0.LeadInLength / (Math.PI * 2.0 * leadPoint_0.LeadInRadius) * 360.0;
                    num5 = num3 + 180 - num5;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num3), leadPoint_0.LeadInRadius, bool0: false);
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadInRadius, num5, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                }
                else if (leadPoint_0.LeadInLength == 0.0 && leadPoint_0.LeadInRadius == 0.0)
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                }
                else
                {
                    leadPoint_0.LeadInLength = 0.0;
                    double double_ = num3 + 90 - leadPoint_0.LeadInAngle;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiloPointOnShape, leadPoint_0.LeadInLength, double_, bool0: true);
                    leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiloPointOnShape);
                    leadPoint_0.PreviousLeadInObjectAngle = leadPoint_0.LeadInAngle;
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                }
            }
            else
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                num = 2.0 * num4;
                num2 = num * 2.0 * 3.14 / 2.0;
                leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle((circleTool ?? throw new UnreachableException("circleTool has no value.")).CircleParam.CenterPoint, circleTool.CircleParam.Radius, num3, bool0: true);
                if (num2 != 0.0 && num != 0.0)
                {
                    double num6 = num2 / (Math.PI * 2.0 * num) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num3), num, bool0: false);
                    num6 = num3 - num6;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num, num6, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                    leadPoint_0.LeadInLength = num2;
                    leadPoint_0.LeadInRadius = num;
                    leadPoint_0.LeadInAngle = num6;
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                }
                else
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                }
            }
        }

        private static void PlaceMarkingLeadOnEllipse(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0)
        {
            EllipseTool ellipseTool = (EllipseTool)idrawObject_0;
            double leadInRadius = 0.0;
            double num;
            leadPoint_0.LeadInRadius = leadInRadius;
            int num2 = 0;
            double num3 = LeadFormulas.Smethod1(configuration_0, leadPoint_0.IsOuterLead);
            _ = configuration_0.UseManualLeadInLeadOutSettings;
            leadPoint_0.IsLeadInAsArcSelected = true;
            leadInRadius = 3.0 * num3;
            num = leadInRadius * 2.0 * 3.14 / 5.0;
            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double num4 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
            num4 += CommonConstants.MMScan;
            LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num4, ellipseTool.EllipseParam.CenterPoint, num2);
            if (ellipsePolyLineAtAngle != null)
            {
                IDrawObject drawObject = ellipsePolyLineAtAngle;
                int num5 = list.IndexOf(ellipsePolyLineAtAngle);
                if (num5 != -1)
                {
                    num5 = (num5 == 0) ? (list.Count - 1) : (num5 - 1);
                    drawObject = list[num5];
                }
                leadPoint_0.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                UnitPoint unitPoint_ = drawObject.ShapeParam.Points[0];
                UnitPoint unitPoint_2 = drawObject.ShapeParam.Points[1];
                double num6 = LineHelper.LineAngle(unitPoint_, unitPoint_2);
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    double num7 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadInRadius, bool0: false);
                    double num8 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiloPointOnShape);
                    double num9 = num8 - num7;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num9, bool0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    leadPoint_0.LeadInLength = num;
                    leadPoint_0.LeadInRadius = leadInRadius;
                    leadPoint_0.LeadInAngle = num9;
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                }
                else
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiloPointOnShape;
                }
                List<IDrawObject> list2 = [];
                int num10 = list.IndexOf(ellipsePolyLineAtAngle);
                list2.Add(ellipsePolyLineAtAngle);
                if (num10 != list.Count - 1)
                {
                    list2.AddRange(list.Skip(num10 + 1));
                }
                if (num10 > 0)
                {
                    list2.AddRange(list.Take(num10));
                }
                leadPoint_0.DrawObjects.Clear();
                leadPoint_0.DrawObjects.AddRange(list2);
                if (LeadHelper.HasLeadInPoint(leadPoint_0))
                {
                    LeadHelper.SetPiercingHoleForLead(leadPoint_0, num3, configuration_0.IsLaserMachine);
                }
            }
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            return base.Move(offset);
        }

        public override bool Mirror(double axisForFlip, CommonEnums.EFlipType flipType)
        {
            bool result;
            if ((result = base.Mirror(axisForFlip, flipType)) && !PiercingHoleCenterPoint.IsEmpty)
            {
                PiercingHoleCenterPoint = GetMirroredPoint(PiercingHoleCenterPoint, axisForFlip, flipType);
            }
            return result;
        }

        protected override LeadPoint CloneMember()
        {
            return new MarkingShapeLeadPoint(this);
        }

        public override void DeleteLead(CamCanvas camCanvas, bool deleteLeadIn, int childLeadPointIndex)
        {
            ArgumentNullException.ThrowIfNull(camCanvas);
            _ = DeleteLeadInLeadOutHelper.DeleteLeadIn(camCanvas.ToolPath, this);
        }

    }
}
