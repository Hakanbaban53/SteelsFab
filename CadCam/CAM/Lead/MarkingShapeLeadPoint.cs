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

        public MarkingShapeLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
        }

        public MarkingShapeLeadPoint(NewLeadPointInput newLeadPointInput)
            : base((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings(), isInner: false)
        {
            BuildNew(newLeadPointInput);
        }

        public MarkingShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput)
            : this((LeadPointInput)updateLeadPointInput)
        {
        }

        public MarkingShapeLeadPoint(LeadPointInput leadPointInput)
        {
            ArgumentNullException.ThrowIfNull(leadPointInput);
            BuildNew(leadPointInput);
        }

        public MarkingShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput, bool _)
        {
            SetManualCuttingDirectionSettings(updateLeadPointInput);
            updateLeadPointInput.MousePoint = updateLeadPointInput.RequireOldLeadPoint().LiloPointOnShape;
            BuildUpdated(updateLeadPointInput);
        }

        private void BuildNew(LeadPointInput leadPointInput)
        {
            CloseShapeTool closeShapeTool = leadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = leadPointInput.RequireTargetCamShape();
            CuttingDirection = CommonEnums.ERotationDirection.CW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.EOperationMode.Marking;
            IsOuterLead = true;
            DrawObjects = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Select(drawObject => drawObject.Clone())];
            CamShape = targetCamShape;
            OriginalDrawObject = closeShapeTool;
            UnitPoint unitPoint = UnitPoint.Empty;
            Configuration configuration;
            if (leadPointInput is NewLeadPointInput newLeadPointInput)
            {
                configuration = newLeadPointInput.Configuration;
            }
            else if (leadPointInput is NewLeadPointManuallyInput newLeadPointManuallyInput)
            {
                configuration = newLeadPointManuallyInput.Configuration;
                unitPoint = newLeadPointManuallyInput.MousePoint;
            }
            else if (leadPointInput is UpdateLeadPointInput updateLeadPointInput)
            {
                configuration = updateLeadPointInput.Configuration;
                unitPoint = updateLeadPointInput.MousePoint;
            }
            else
            {
                throw new InvalidOperationException("The lead input has no configuration.");
            }
            if (!TryPlaceNewMarkingLead(unitPoint, this, configuration))
            {
                throw new LeadPointFailedException();
            }
        }

        private void BuildUpdated(UpdateLeadPointInput updateLeadPointInput)
        {
            CloseShapeTool originalDrawObject = updateLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = updateLeadPointInput.RequireTargetCamShape();
            CuttingDirection = CommonEnums.ERotationDirection.CW;
            OperationMode = CommonEnums.EOperationMode.Marking;
            IsOuterLead = true;
            DrawObjects = updateLeadPointInput.RequireOldLeadPoint().DrawObjects;
            CamShape = targetCamShape;
            OriginalDrawObject = originalDrawObject;

            Configuration configuration = updateLeadPointInput.Configuration;
            UnitPoint mousePoint = updateLeadPointInput.MousePoint;
            SetManualCuttingDirectionSettings(updateLeadPointInput);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            if (!TryPlaceUpdatedMarkingLead(mousePoint, this, configuration))
            {
                throw new LeadPointFailedException();
            }
        }

        private static bool TryPlaceNewMarkingLead(UnitPoint unitPoint, LeadPoint leadPoint, Configuration configuration)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(shapesToLinesAndCurves);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref shapesToLinesAndCurves);
            }
            if (!unitPoint.IsEmpty && PointHelper.Distance(unitPoint, shapesToLinesAndCurves.First().ShapeParam.Points.First()) > PointHelper.Distance(unitPoint, shapesToLinesAndCurves.Last().ShapeParam.Points.Last()))
            {
                ShapeHelper.ReverseShapes(ref shapesToLinesAndCurves);
            }
            leadPoint.DrawObjects = shapesToLinesAndCurves;
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject otherDrawObject = leadPoint.DrawObjects.Last();
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    leadPoint.IsLiloPointOnShapeDifferent = true;
                    leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
                    PlaceMarkingLeadOnCurve(drawObject, leadPoint, configuration);
                    break;
                case CommonEnums.EShape.Line:
                    leadPoint.IsLiloPointOnShapeDifferent = true;
                    leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
                    PlaceMarkingLeadOnLine(drawObject, leadPoint, configuration);
                    break;
                case CommonEnums.EShape.Circle:
                    leadPoint.IsLiloPointOnShapeDifferent = false;
                    PlaceMarkingLeadOnCircle(drawObject, leadPoint, configuration);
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
                    leadPoint.IsLiloPointOnShapeDifferent = false;
                    PlaceMarkingLeadOnEllipse(drawObject, leadPoint, configuration);
                    break;
            }
            switch (otherDrawObject.ObjectType)
            {
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.Curve:
                    leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(otherDrawObject);
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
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
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    return true;
            }
        }

        private static bool TryPlaceUpdatedMarkingLead(UnitPoint unitPoint, LeadPoint leadPoint, Configuration configuration)
        {
            List<IDrawObject> otherDrawObjects = leadPoint.DrawObjects.CloneWithSameId();
            List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(otherDrawObjects);
            ShapeHelper.ConnectShapes(ref drawObjects);
            if (!unitPoint.IsEmpty && PointHelper.Distance(unitPoint, drawObjects.First().ShapeParam.Points.First()) > PointHelper.Distance(unitPoint, drawObjects.Last().ShapeParam.Points.Last()))
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            IDrawObject drawObject = drawObjects.First();
            IDrawObject otherDrawObject = drawObjects.Last();
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Curve:
                    leadPoint.IsLiloPointOnShapeDifferent = true;
                    leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
                    PlaceMarkingLeadOnCurve(drawObject, leadPoint, configuration);
                    break;
                case CommonEnums.EShape.Line:
                    leadPoint.IsLiloPointOnShapeDifferent = true;
                    leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
                    PlaceMarkingLeadOnLine(drawObject, leadPoint, configuration);
                    break;
                case CommonEnums.EShape.Circle:
                    leadPoint.IsLiloPointOnShapeDifferent = false;
                    PlaceMarkingLeadOnCircle(drawObject, leadPoint, configuration);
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
                    leadPoint.IsLiloPointOnShapeDifferent = false;
                    PlaceMarkingLeadOnEllipse(drawObject, leadPoint, configuration);
                    break;
            }
            switch (otherDrawObject.ObjectType)
            {
                case CommonEnums.EShape.Line:
                case CommonEnums.EShape.Curve:
                    leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(otherDrawObject);
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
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
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                    return true;
            }
        }

        private static void PlaceMarkingLeadOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double num = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double leadInLength = leadPoint.LeadInLength;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings))
            {
                leadPoint.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        leadInRadius = 3.0 * cuttingOffset;
                        num = leadInRadius * 2.0 * 3.14 / 5.0;
                    }
                    double sweepAngle = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (num != 0.0 && leadInRadius != 0.0)
                    {
                        double startAngle = lineAngle - sweepAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, startAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        leadPoint.LeadInLength = 0.0;
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                    }
                    else
                    {
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                    }
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                }
            }
            else
            {
                double baseAngle = shapeAngle;
                double leadAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    leadAngle = baseAngle + 180.0;
                    leadInLength = 2.0 * cuttingOffset;
                }
                else
                {
                    leadAngle = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadAngle, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                leadPoint.LeadInLength = 0.0;
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
            }
        }

        private static void PlaceMarkingLeadOnCurve(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            CurveTool? curveTool = drawObject as CurveTool;
            _ = leadPoint.LeadInLength;
            _ = leadPoint.LeadInRadius;
            double num = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            double lineAngle = LineHelper.LineAngle((curveTool ?? throw new UnreachableException("curveTool has no value.")).CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            if (configuration.UseManualLeadInLeadOutSettings)
            {
                if (leadPoint.IsLeadInAsArcSelected)
                {
                    if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                        return;
                    }
                    double sweepAngle = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadPoint.LeadInRadius, isRounded: false);
                    double startAngle = lineAngle - sweepAngle + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, startAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
                else if (leadPoint.LeadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                }
                else
                {
                    double lineLeadAngle = lineAngle + 90.0 - leadPoint.LeadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, lineLeadAngle, isDegrees: true);
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                    leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
            else
            {
                leadPoint.IsLeadInAsArcSelected = true;
                double leadInRadius = 3.0 * num;
                double leadInLength = leadInRadius * 2.0 * 3.14 / 5.0;
                CurveTool curve = curveTool;
                if (leadInLength != 0.0 && leadInRadius != 0.0)
                {
                    lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
                    double curveSweep = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadInRadius, isRounded: false);
                    double leadInAngle = lineAngle - curveSweep + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInAngle = leadInAngle;
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                }
            }
        }

        private static void PlaceMarkingLeadOnCircle(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration)
        {
            CircleTool? circleTool = drawObject as CircleTool;
            double num;
            double leadInLength;
            int baseAngle = 0;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            if (configuration.UseManualLeadInLeadOutSettings)
            {
                leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle((circleTool ?? throw new UnreachableException("circleTool has no value.")).CircleParam.CenterPoint, circleTool.CircleParam.Radius, baseAngle, isDegrees: true);
                if (leadPoint.IsLeadInAsArcSelected)
                {
                    if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                    {
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                        return;
                    }
                    double sweepAngle = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                    sweepAngle = baseAngle + 180 - sweepAngle;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(baseAngle), leadPoint.LeadInRadius, isRounded: false);
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, sweepAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                }
                else if (leadPoint.LeadInLength == 0.0 && leadPoint.LeadInRadius == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadInLength = 0.0;
                    double lineLeadAngle = baseAngle + 90 - leadPoint.LeadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiloPointOnShape, leadPoint.LeadInLength, lineLeadAngle, isDegrees: true);
                    leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiloPointOnShape);
                    leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                }
            }
            else
            {
                leadPoint.IsLeadInAsArcSelected = true;
                num = 2.0 * cuttingOffset;
                leadInLength = num * 2.0 * 3.14 / 2.0;
                leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle((circleTool ?? throw new UnreachableException("circleTool has no value.")).CircleParam.CenterPoint, circleTool.CircleParam.Radius, baseAngle, isDegrees: true);
                if (leadInLength != 0.0 && num != 0.0)
                {
                    double leadInAngle = leadInLength / (Math.PI * 2.0 * num) * 360.0;
                    UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(baseAngle), num, isRounded: false);
                    leadInAngle = baseAngle - leadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, num, leadInAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                    leadPoint.LeadInLength = leadInLength;
                    leadPoint.LeadInRadius = num;
                    leadPoint.LeadInAngle = leadInAngle;
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
            }
        }

        private static void PlaceMarkingLeadOnEllipse(IDrawObject otherDrawObject, LeadPoint leadPoint, Configuration configuration)
        {
            EllipseTool ellipseTool = (EllipseTool)otherDrawObject;
            double leadInRadius = 0.0;
            double num;
            leadPoint.LeadInRadius = leadInRadius;
            int baseIndex = 0;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, leadPoint.IsOuterLead);
            _ = configuration.UseManualLeadInLeadOutSettings;
            leadPoint.IsLeadInAsArcSelected = true;
            leadInRadius = 3.0 * cuttingOffset;
            num = leadInRadius * 2.0 * 3.14 / 5.0;
            List<IDrawObject> list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW);
            double length = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
            length += CommonConstants.MMScan;
            LineTool? ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, length, ellipseTool.EllipseParam.CenterPoint, baseIndex);
            if (ellipsePolyLineAtAngle != null)
            {
                IDrawObject drawObject = ellipsePolyLineAtAngle;
                int polyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
                if (polyLineIndex != -1)
                {
                    polyLineIndex = (polyLineIndex == 0) ? (list.Count - 1) : (polyLineIndex - 1);
                    drawObject = list[polyLineIndex];
                }
                leadPoint.LiloPointOnShape = ellipsePolyLineAtAngle.LineParam.StartPoint;
                UnitPoint firstUnitPoint = drawObject.ShapeParam.Points[0];
                UnitPoint secondUnitPoint = drawObject.ShapeParam.Points[1];
                double tangentAngle = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    double sweepAngle = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiloPointOnShape, ConversionHelper.DegressToRadians(tangentAngle + 90.0), leadInRadius, isRounded: false);
                    double centerAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiloPointOnShape);
                    double leadInAngle = centerAngle - sweepAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                    leadPoint.LeadInLength = num;
                    leadPoint.LeadInRadius = leadInRadius;
                    leadPoint.LeadInAngle = leadInAngle;
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiloPointOnShape;
                }
                List<IDrawObject> drawObjects = [];
                int lastPolyLineIndex = list.IndexOf(ellipsePolyLineAtAngle);
                drawObjects.Add(ellipsePolyLineAtAngle);
                if (lastPolyLineIndex != list.Count - 1)
                {
                    drawObjects.AddRange(list.Skip(lastPolyLineIndex + 1));
                }
                if (lastPolyLineIndex > 0)
                {
                    drawObjects.AddRange(list.Take(lastPolyLineIndex));
                }
                leadPoint.DrawObjects.Clear();
                leadPoint.DrawObjects.AddRange(drawObjects);
                if (LeadHelper.HasLeadInPoint(leadPoint))
                {
                    LeadHelper.SetPiercingHoleForLead(leadPoint, cuttingOffset, configuration.IsLaserMachine);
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
