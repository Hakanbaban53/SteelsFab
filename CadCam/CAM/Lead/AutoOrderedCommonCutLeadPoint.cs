using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.CommonCut;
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
    internal sealed class AutoOrderedCommonCutLeadPoint : LeadPoint
    {
        [ProtoMember(2, AsReference = true)]
        public CloseShapeTool? OriginalSideCloseShape { get; set; }

        internal CloseShapeTool RequireOriginalSideCloseShape()
        {
            return OriginalSideCloseShape
                ?? throw new InvalidOperationException("The lead point has no original side shape.");
        }

        [ProtoMember(3)]
        public UnitPoint OriginalLiPointOnShape { get; set; }

        [ProtoMember(4)]
        public UnitPoint OriginalLoPointOnShape { get; set; }

        [field: ProtoMember(1)]
        [LegacyName("mIsSliceCut")]
        public bool IsSliceCut { get; set; }

        public AutoOrderedCommonCutLeadPoint()
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        public AutoOrderedCommonCutLeadPoint(AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
            : base(autoOrderedCommonCutLeadPoint)
        {
            CuttingDirection = CommonEnums.ERotationDirection.CW;
        }

        internal AutoOrderedCommonCutLeadPoint(bool isSliceCut, NewLeadPointInput newLeadPointInput, AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject, List<IDrawObject>? drawObjects = null)
            : base(newLeadPointInput.GetLeadSettings(), drawObject is CloseShapeTool closeShape && !closeShape.IsOuterShape)
        {
            IsSliceCut = isSliceCut;
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput.TargetShape as CloseShapeTool ?? throw new InvalidOperationException("An ordered common-cut lead requires a closed target shape.");
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            bool hasIntersection = false;
            IsOuterLead = true;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = drawObject;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput.OriginalSideCloseShape);
            double commonCutLeadLength = LeadFormulas.GetCommonCutLeadLength(newLeadPointInput.Configuration, isOuterLead: true);
            if (closeShapeTool.IsOuterShape)
            {
                if (!TryPlaceSliceLeads(isSliceCut, this, commonCutLeadLength, drawObjects))
                {
                    throw new LeadPointFailedException();
                }
            }
            else if (!TryPlaceContourLead(isSliceCut, newLeadPointInput, this, drawObjects))
            {
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint, this, newLeadPointInput.NestedShapesOrEmpty, ref hasIntersection);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!hasIntersection || newLeadPointInput.WarnIntersectionAction == null)
                {
                    throw new LeadPointFailedException();
                }
                _ = newLeadPointInput.WarnIntersectionAction();
                if (!LeadPartCheckState.AllowPiercingOverlap)
                {
                    throw new LeadPointFailedException();
                }
            }
            UpdatePiercingHole(newLeadPointInput);
        }

        internal AutoOrderedCommonCutLeadPoint(bool isSliceCut, NewLeadPointInput newLeadPointInput, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject)
        {
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput.TargetShape as CloseShapeTool ?? throw new InvalidOperationException("An ordered common-cut lead requires a closed target shape.");
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            bool hasIntersection = false;
            IsOuterLead = true;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = drawObject;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput.OriginalSideCloseShape);
            double commonCutLeadLength = LeadFormulas.GetCommonCutLeadLength(newLeadPointInput.Configuration, isOuterLead: true);
            if (closeShapeTool.IsOuterShape)
            {
                if (!TryPlaceSliceLeads(isSliceCut, this, commonCutLeadLength))
                {
                    throw new LeadPointFailedException();
                }
            }
            else if (!TryPlaceContourLead(isSliceCut, newLeadPointInput, this))
            {
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint, this, newLeadPointInput.NestedShapesOrEmpty, ref hasIntersection);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!hasIntersection || newLeadPointInput.WarnIntersectionAction == null)
                {
                    throw new LeadPointFailedException();
                }
                _ = newLeadPointInput.WarnIntersectionAction();
                if (!LeadPartCheckState.AllowPiercingOverlap)
                {
                    throw new LeadPointFailedException();
                }
            }
            UpdatePiercingHole(newLeadPointInput);
        }

        internal AutoOrderedCommonCutLeadPoint(CamCanvas camCanvas, NewLeadPointInput newLeadPointInput, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject? otherDrawObject, UnitPoint point, List<IDrawObject>? secondDrawObjects = null)
            : base(newLeadPointInput.GetLeadSettings(), otherDrawObject is CloseShapeTool closeShape && !closeShape.IsOuterShape)
        {
            IsSliceCut = true;
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            bool hasIntersection = false;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            CamShape = targetCamShape;
            OriginalDrawObject = otherDrawObject;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput.OriginalSideCloseShape);
            List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId(), keepArcIds: true);
            ShapeHelper.ConnectShapes(ref drawObjects);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(drawObjects, [CommonEnums.EOperationMode.Loop]);
            if (closeShapeTool.IsOuterShape)
            {
                if (direction == CommonEnums.EArc3PDirection.kCCW)
                {
                    ShapeHelper.ReverseShapes(ref drawObjects);
                }
            }
            else if (direction == CommonEnums.EArc3PDirection.kCW)
            {
                ShapeHelper.ReverseShapes(ref drawObjects);
            }
            IDrawObject? drawObject = null;
            UnitPoint unitPoint = UnitPoint.Empty;
            foreach (IDrawObject item in drawObjects)
            {
                switch (item)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        if (curve.PointInObject(camCanvas, point))
                        {
                            drawObject = item;
                            _ = item.ShapeParam.Points[0];
                            _ = item.ShapeParam.Points[1];
                            CurveTool? curveTool = curve;
                            unitPoint = CircleHelper.NearestPointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, point, 0.0001);
                        }
                        break;
                    case { ObjectType: CommonEnums.EShape.Line }:
                        if (((LineTool)item).PointInObject(camCanvas, point))
                        {
                            drawObject = item;
                            UnitPoint start = item.ShapeParam.Points[0];
                            UnitPoint end = item.ShapeParam.Points[1];
                            unitPoint = LineHelper.NearestPointOnLineShortExtended(ref start, ref end, ref point, isUnbounded: false);
                        }
                        break;
                    default:
                        break;
                }
                if (drawObject != null)
                {
                    break;
                }
            }
            if (drawObject != null && !(unitPoint == UnitPoint.Empty))
            {
                bool flag = false;
                bool isAtLineStart = false;
                bool isAtLineEnd = false;
                List<IDrawObject> list = [];
                if (drawObject.ObjectType == CommonEnums.EShape.Line)
                {
                    LineTool? lineTool = drawObject as LineTool;
                    if (!(lineTool ?? throw new UnreachableException("lineTool has no value.")).LineParam.StartPoint.EqualsInPrecision4(unitPoint) && !lineTool.LineParam.EndPoint.EqualsInPrecision4(unitPoint))
                    {
                        flag = true;
                        IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineTool.LineParam.StartPoint, unitPoint));
                        shape.OperationMode.Mode = drawObject.OperationMode.Mode;
                        list.Add(shape);
                        IDrawObject otherShape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(unitPoint, lineTool.LineParam.EndPoint));
                        otherShape.OperationMode.Mode = drawObject.OperationMode.Mode;
                        list.Add(otherShape);
                    }
                    else if (!(isAtLineStart = lineTool.LineParam.StartPoint.EqualsInPrecision4(unitPoint)))
                    {
                        isAtLineEnd = lineTool.LineParam.EndPoint.EqualsInPrecision4(unitPoint);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    CurveTool otherCurve = (CurveTool)drawObject;
                    if (!otherCurve.CurveParam.StartPoint.EqualsInPrecision4(unitPoint) && !otherCurve.CurveParam.EndPoint.EqualsInPrecision4(unitPoint))
                    {
                        flag = true;
                        CurveParameter shapeParam = new(otherCurve.CurveParam.CenterPoint, otherCurve.CurveParam.Radius, otherCurve.CurveParam.StartPoint, unitPoint, otherCurve.CurveParam.Direction);
                        IDrawObject thirdShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                        thirdShape.OperationMode.Mode = drawObject.OperationMode.Mode;
                        list.Add(thirdShape);
                        CurveParameter otherShapeParam = new(otherCurve.CurveParam.CenterPoint, otherCurve.CurveParam.Radius, unitPoint, otherCurve.CurveParam.EndPoint, otherCurve.CurveParam.Direction);
                        IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, otherShapeParam);
                        fourthShape.OperationMode.Mode = drawObject.OperationMode.Mode;
                        list.Add(fourthShape);
                    }
                    else if (!(isAtLineStart = otherCurve.CurveParam.StartPoint.EqualsInPrecision4(unitPoint)))
                    {
                        isAtLineEnd = otherCurve.CurveParam.EndPoint.EqualsInPrecision4(unitPoint);
                    }
                }
                bool isAtEndpoint = isAtLineStart || isAtLineEnd;
                int num = drawObjects.IndexOf(drawObject);
                if (num < 0)
                {
                    throw new LeadPointFailedException();
                }
                List<IDrawObject> otherDrawObjects = [];
                if (flag)
                {
                    otherDrawObjects.Add(list.Last());
                    if (num != drawObjects.Count - 1)
                    {
                        otherDrawObjects.AddRange(drawObjects.Skip(num + 1));
                    }
                    if (num > 0)
                    {
                        otherDrawObjects.AddRange(drawObjects.Take(num));
                    }
                    otherDrawObjects.Add(list.First());
                }
                else
                {
                    if (isAtLineEnd)
                    {
                        num = ShapeHelper.GetNextIndex(num, drawObjects.Count);
                        drawObject = drawObjects[num];
                    }
                    otherDrawObjects.Add(drawObject);
                    if (num != drawObjects.Count - 1)
                    {
                        otherDrawObjects.AddRange(drawObjects.Skip(num + 1));
                    }
                    if (num > 0)
                    {
                        otherDrawObjects.AddRange(drawObjects.Take(num));
                    }
                }
                DrawObjects = otherDrawObjects;
                double commonCutLeadLength = LeadFormulas.GetCommonCutLeadLength(newLeadPointInput.Configuration, isOuterLead: true);
                if (closeShapeTool.IsOuterShape)
                {
                    IsOuterLead = true;
                    if (!TryReverseSliceLeads(isSliceCut: true, isAtEndpoint, this, commonCutLeadLength, secondDrawObjects))
                    {
                        throw new LeadPointFailedException();
                    }
                }
                else
                {
                    IsOuterLead = false;
                    if (isAtEndpoint && !newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        if (!TryPlaceInnerCommonCutLead(newLeadPointInput, this))
                        {
                            throw new LeadPointFailedException();
                        }
                    }
                    else if (!TryPlaceAlternativeInnerCommonCutLead(newLeadPointInput, this))
                    {
                        throw new LeadPointFailedException();
                    }
                }
                SetLeadObject();
                Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint, this, newLeadPointInput.NestedShapesOrEmpty, ref hasIntersection);
                if (!tuple.Item1 || !tuple.Item2)
                {
                    if (!hasIntersection || newLeadPointInput.WarnIntersectionAction == null)
                    {
                        throw new LeadPointFailedException();
                    }
                    _ = newLeadPointInput.WarnIntersectionAction();
                    if (!LeadPartCheckState.AllowPiercingOverlap)
                    {
                        throw new LeadPointFailedException();
                    }
                }
                UpdatePiercingHole(newLeadPointInput);
                IsModified = true;
                return;
            }
            throw new LeadPointFailedException();
        }

        internal AutoOrderedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput, IDrawObject otherDrawObject)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            CuttingDirection = CommonEnums.ERotationDirection.CW;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            DrawObjects = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Select(drawObject => drawObject.Clone())];
            CamShape = targetCamShape;
            OriginalDrawObject = otherDrawObject;
            UnitPoint[] polylinePoints = closeShapeTool.GetPolylinePoints(isAllPoints: true);
            if (!TryTrimLeadStart(this, LeadFormulas.GetCuttingOffset(newLeadPointInput.Configuration, isOuterLead: true)))
            {
                throw new LeadPointFailedException();
            }
            UpdatePiercingHole(newLeadPointInput);
        }

        internal AutoOrderedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput, LeadPoint leadPoint, bool isSliceCut, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject, List<IDrawObject>? drawObjects = null)
            : base(newLeadPointInput.GetLeadSettings(), drawObject is CloseShapeTool closeShape && !closeShape.IsOuterShape)
        {
            IsSliceCut = isSliceCut;
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            bool hasIntersection = false;
            IsOuterLead = true;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = drawObject;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput.OriginalSideCloseShape);
            AutoOrderedCommonCutLeadPoint? autoOrderedCommonCutLeadPoint = leadPoint as AutoOrderedCommonCutLeadPoint;
            if (leadPoint != null && leadPoint.IsModified)
            {
                CopyValuesFromLeadPoint(leadPoint);
            }
            double commonCutLeadLength = LeadFormulas.GetCommonCutLeadLength(newLeadPointInput.Configuration, isOuterLead: true);
            SetManualCuttingDirectionSettings(newLeadPointInput);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            IDrawObject firstDrawObject = DrawObjects.First();
            IDrawObject secondDrawObject = DrawObjects.Last();
            bool flag = IsAttachedToOriginalLeadInPoint(firstDrawObject, secondDrawObject, autoOrderedCommonCutLeadPoint ?? throw new UnreachableException("autoOrderedCommonCutLeadPoint has no value."));
            if ((leadPoint ?? throw new UnreachableException("leadPoint has no value.")).IsModified && closeShapeTool.OperationMode.Mode.Equals(CommonEnums.EOperationMode.OpenShape) && !flag)
            {
                GetMovedSlicedCommonCutLeadPoint(newLeadPointInput, autoOrderedCommonCutLeadPoint, drawObjects);
            }
            else if (closeShapeTool.IsOuterShape)
            {
                if (!TryRestoreSliceLeads(isSliceCut, this, commonCutLeadLength, drawObjects))
                {
                    SetLeadCuttingDirection(newLeadPointInput.LeadObjectCuttingDirection);
                    throw new LeadPointFailedException();
                }
            }
            else if (!TryPlaceContourLead(isSliceCut, newLeadPointInput, this, drawObjects))
            {
                SetLeadCuttingDirection(newLeadPointInput.LeadObjectCuttingDirection);
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint, this, newLeadPointInput.NestedShapesOrEmpty, ref hasIntersection);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!hasIntersection || newLeadPointInput.WarnIntersectionAction == null)
                {
                    throw new LeadPointFailedException();
                }
                _ = newLeadPointInput.WarnIntersectionAction();
                if (!LeadPartCheckState.AllowPiercingOverlap)
                {
                    throw new LeadPointFailedException();
                }
            }
            UpdatePiercingHole(newLeadPointInput);
        }

        private static bool IsAttachedToOriginalLeadInPoint(IDrawObject firstDrawObject, IDrawObject secondDrawObject, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint)
        {
            bool flag = false;
            bool result = false;
            UnitPoint originalLiPointOnShape = autoOrderedCommonCutLeadPoint.OriginalLiPointOnShape;
            if (firstDrawObject is LineTool lineTool)
            {
                if ((lineTool.LineParam.StartPoint.EqualsInPrecision4(originalLiPointOnShape) || lineTool.LineParam.EndPoint.EqualsInPrecision4(originalLiPointOnShape)) && !(flag = lineTool.LineParam.StartPoint.EqualsInPrecision4(originalLiPointOnShape)))
                {
                    result = lineTool.LineParam.EndPoint.EqualsInPrecision4(originalLiPointOnShape);
                }
            }
            else if (secondDrawObject is CurveTool curveTool)
            {
                if (!curveTool.CurveParam.StartPoint.EqualsInPrecision4(originalLiPointOnShape) && !curveTool.CurveParam.EndPoint.EqualsInPrecision4(originalLiPointOnShape) && !(flag = curveTool.CurveParam.StartPoint.EqualsInPrecision4(originalLiPointOnShape)))
                {
                    result = curveTool.CurveParam.EndPoint.EqualsInPrecision4(originalLiPointOnShape);
                }
            }
            return flag || result;
        }

        private void UpdatePiercingHole(NewLeadPointInput newLeadPointInput)
        {
            if (LeadHelper.HasLeadInPoint(this))
            {
                LeadHelper.SetPiercingHole(this, LeadFormulas.GetCuttingOffset(newLeadPointInput.Configuration, isOuterLead: true));
            }
        }

        public void GetMovedSlicedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput, LeadPoint leadPoint, List<IDrawObject>? drawObjects = null)
        {
            ArgumentNullException.ThrowIfNull(newLeadPointInput);
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            ArgumentNullException.ThrowIfNull(leadPoint);
            DrawObjects = leadPoint.DrawObjects.CloneWithSameId();
            if (closeShapeTool.IsOuterShape)
            {
                IsOuterLead = true;
                if (!TryMoveSliceLeads(isSliceCut: true, isAtEndpoint: false, this, drawObjects))
                {
                    throw new LeadPointFailedException();
                }
            }
        }

        private static bool TryTrimLeadStart(LeadPoint leadPoint, double cuttingOffset)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(shapesToLinesAndCurves, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref shapesToLinesAndCurves);
            }
            IDrawObject secondDrawObject = shapesToLinesAndCurves.First();
            IDrawObject otherDrawObject = shapesToLinesAndCurves.Last();
            RemoveLoopsContaining(secondDrawObject, shapesToLinesAndCurves);
            RemoveLoopsContaining(otherDrawObject, shapesToLinesAndCurves);
            leadPoint.DrawObjects = shapesToLinesAndCurves;
            if (!CommonCutHelper.GetTrimmedShapes(fromStart: true, cuttingOffset, leadPoint.DrawObjects))
            {
                return false;
            }
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject thirdDrawObject = leadPoint.DrawObjects.Last();
            switch (drawObject)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint.LiPointOnShape = lineParameter.StartPoint;
                        leadPoint.LeadInPoint = lineParameter.StartPoint;
                        leadPoint.LeadOutPoint = thirdDrawObject.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint.LoPointOnShape = leadPoint.LeadOutPoint;
                        return true;
                    }
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        leadPoint.LiPointOnShape = curveTool.CurveParam.StartPoint;
                        leadPoint.LeadInPoint = curveTool.CurveParam.StartPoint;
                        leadPoint.LeadOutPoint = thirdDrawObject.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint.LoPointOnShape = leadPoint.LeadOutPoint;
                        return true;
                    }
                case { ObjectType: CommonEnums.EShape.Circle }:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, 0.0, isDegrees: true);
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        return true;
                    }
            }
        }

        private static bool IsConnectedToAnyShape(bool useStartPoint, IDrawObject? otherDrawObject, List<IDrawObject>? drawObjects)
        {
            if (otherDrawObject != null && drawObjects != null && drawObjects.Count != 0)
            {
                double connectionTolerance = 0.01;
                UnitPoint secondUnitPoint = useStartPoint ? ShapeHelper.GetStartPoint(otherDrawObject) : ShapeHelper.GetEndPoint(otherDrawObject);
                int num = 0;
                while (true)
                {
                    if (num < drawObjects.Count)
                    {
                        IDrawObject drawObject = drawObjects[num];
                        if (drawObject != null)
                        {
                            bool flag;
                            if (!(flag = ShapeHelper.GetStartPoint(drawObject).EqualsInPrecision(secondUnitPoint, connectionTolerance)))
                            {
                                flag = ShapeHelper.GetEndPoint(drawObject).EqualsInPrecision(secondUnitPoint, connectionTolerance);
                            }
                            if (flag)
                            {
                                break;
                            }
                        }
                        num++;
                        continue;
                    }
                    return false;
                }
                return true;
            }
            return false;
        }

        private bool TryPlaceSliceLeads(bool isSliceCut, LeadPoint leadPoint, double commonCutLeadLength, List<IDrawObject>? secondDrawObjects = null)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, keepArcIds: true);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            IDrawObject secondDrawObject = otherDrawObjects.First();
            IDrawObject otherDrawObject = otherDrawObjects.Last();
            RemoveLoopsContaining(secondDrawObject, otherDrawObjects);
            RemoveLoopsContaining(otherDrawObject, otherDrawObjects);
            leadPoint.DrawObjects = otherDrawObjects;
            bool flag = IsConnectedToAnyShape(useStartPoint: true, leadPoint.DrawObjects.FirstOrDefault(), secondDrawObjects);
            bool isConnectedToAnyShape = IsConnectedToAnyShape(useStartPoint: false, leadPoint.DrawObjects.LastOrDefault(), secondDrawObjects);
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint.DrawObjects.LastOrDefault());
            if (!flag && !CommonCutHelper.GetTrimmedShapes(fromStart: true, commonCutLeadLength, leadPoint.DrawObjects))
            {
                return false;
            }
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject thirdDrawObject = leadPoint.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool isConsideredCut = drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool isOutConsideredCut = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            return TryPlaceSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, isSliceCut, flag, isConsideredCut) && TryPlaceSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, isSliceCut, isConnectedToAnyShape, isOutConsideredCut);
        }

        private bool TryRestoreSliceLeads(bool isSliceCut, LeadPoint leadPoint, double commonCutLeadLength, List<IDrawObject>? drawObjects = null)
        {
            List<IDrawObject> otherDrawObjects = leadPoint.DrawObjects.CloneWithSameId();
            List<IDrawObject> thirdDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(otherDrawObjects, keepArcIds: true);
            ShapeHelper.ConnectShapes(ref thirdDrawObjects);
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref thirdDrawObjects);
            }
            IDrawObject drawObject = thirdDrawObjects.First();
            IDrawObject otherDrawObject = thirdDrawObjects.Last();
            RemoveLoopsContaining(drawObject, thirdDrawObjects);
            RemoveLoopsContaining(otherDrawObject, thirdDrawObjects);
            bool flag = IsConnectedToAnyShape(useStartPoint: true, drawObject, drawObjects);
            bool isConnectedToAnyShape = IsConnectedToAnyShape(useStartPoint: false, otherDrawObject, drawObjects);
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(otherDrawObject);
            if (!flag && !CommonCutHelper.GetTrimmedShapes(fromStart: true, commonCutLeadLength, thirdDrawObjects))
            {
                return false;
            }
            IDrawObject thirdDrawObject = drawObject;
            IDrawObject fourthDrawObject = otherDrawObject;
            Configuration configuration = Configuration.GetConfiguration();
            bool isConsideredCut = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool isOutConsideredCut = fourthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            return TryPlaceSliceLeadIn(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, isSliceCut, flag, isConsideredCut) && TryPlaceSliceLeadOut(BevelCuttingType.Side, fourthDrawObject, leadPoint, configuration, isSliceCut, isConnectedToAnyShape, isOutConsideredCut);
        }

        private bool TryMoveSliceLeads(bool isSliceCut, bool isAtEndpoint, LeadPoint leadPoint, List<IDrawObject>? secondDrawObjects = null)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, keepArcIds: true);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            _ = ShapeHelper.GetDirection(otherDrawObjects, [CommonEnums.EOperationMode.Loop]);
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref otherDrawObjects);
            }
            IDrawObject secondDrawObject = otherDrawObjects.First();
            IDrawObject otherDrawObject = otherDrawObjects.Last();
            RemoveLoopsContaining(secondDrawObject, otherDrawObjects);
            RemoveLoopsContaining(otherDrawObject, otherDrawObjects);
            leadPoint.DrawObjects = otherDrawObjects;
            bool flag = false;
            bool isConnectedToAnyShape = false;
            if (isSliceCut)
            {
                flag = IsConnectedToAnyShape(useStartPoint: true, leadPoint.DrawObjects.FirstOrDefault(), secondDrawObjects);
                isConnectedToAnyShape = IsConnectedToAnyShape(useStartPoint: false, leadPoint.DrawObjects.LastOrDefault(), secondDrawObjects);
            }
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint.DrawObjects.LastOrDefault());
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject thirdDrawObject = leadPoint.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool isConsideredCut = drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool isOutConsideredCut = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            if (isAtEndpoint)
            {
                if (!TryPlaceSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, isSliceCut, flag, isConsideredCut))
                {
                    return false;
                }
                if (!TryPlaceSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, isSliceCut, isConnectedToAnyShape, isOutConsideredCut))
                {
                    return false;
                }
            }
            else
            {
                if (!TryPlaceMovedSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, isSliceCut, flag))
                {
                    return false;
                }
                if (!TryPlaceMovedSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, isSliceCut, isConnectedToAnyShape))
                {
                    return false;
                }
            }
            return true;
        }

        private bool TryReverseSliceLeads(bool isSliceCut, bool isAtEndpoint, LeadPoint leadPoint, double commonCutLeadLength, List<IDrawObject>? secondDrawObjects = null)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, keepArcIds: true);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(otherDrawObjects, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref otherDrawObjects);
            }
            IDrawObject secondDrawObject = otherDrawObjects.First();
            IDrawObject otherDrawObject = otherDrawObjects.Last();
            RemoveLoopsContaining(secondDrawObject, otherDrawObjects);
            RemoveLoopsContaining(otherDrawObject, otherDrawObjects);
            leadPoint.DrawObjects = otherDrawObjects;
            bool flag = false;
            bool isConnectedToAnyShape = false;
            if (isSliceCut)
            {
                flag = IsConnectedToAnyShape(useStartPoint: true, leadPoint.DrawObjects.FirstOrDefault(), secondDrawObjects);
                isConnectedToAnyShape = IsConnectedToAnyShape(useStartPoint: false, leadPoint.DrawObjects.LastOrDefault(), secondDrawObjects);
            }
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint.DrawObjects.LastOrDefault());
            if (!CommonCutHelper.GetTrimmedShapes(fromStart: true, commonCutLeadLength, leadPoint.DrawObjects))
            {
                return false;
            }
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject thirdDrawObject = leadPoint.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool isConsideredCut = drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool isOutConsideredCut = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            if (isAtEndpoint)
            {
                if (!TryPlaceSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, isSliceCut, flag, isConsideredCut))
                {
                    return false;
                }
                if (!TryPlaceSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, isSliceCut, isConnectedToAnyShape, isOutConsideredCut))
                {
                    return false;
                }
            }
            else
            {
                if (!TryPlaceReversedSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, isSliceCut, flag))
                {
                    return false;
                }
                if (!TryPlaceReversedSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, isSliceCut, isConnectedToAnyShape))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool TryPlaceSliceLeadIn(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool isSliceCut, bool isStartConnected, bool isConsideredCut)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            bool omitLead = false;
            if (isConsideredCut || (!isSliceCut && !isStartConnected))
            {
                omitLead = true;
            }
            if (drawObject is LineTool line)
            {
                PlaceLeadInOnLine(line, leadPoint, configuration, extraOffsetDistance, omitLead, isStartConnected);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadInOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, omitLead);
            }
            return true;
        }

        private static bool TryPlaceReversedSliceLeadIn(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool isSliceCut, bool isStartConnected)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            if (isSliceCut && isStartConnected)
            {
                isSliceCut = false;
            }
            if (drawObject is LineTool line)
            {
                PlaceReversedLeadInOnLine(line, leadPoint, configuration, extraOffsetDistance, isSliceCut);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadInOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, isSliceCut);
            }
            return true;
        }

        private static bool TryPlaceMovedSliceLeadIn(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool isSliceCut, bool isStartConnected)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            if (isSliceCut && isStartConnected)
            {
                isSliceCut = false;
            }
            if (drawObject is LineTool line)
            {
                PlaceMovedLeadInOnLine(line, leadPoint, configuration, extraOffsetDistance, isSliceCut);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadInOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, isSliceCut);
            }
            return true;
        }

        private static bool TryPlaceSliceLeadOut(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool isSliceCut, bool isConnectedToAnyShape, bool isConsideredCut)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(drawObject);
            bool omitLead = false;
            if (isConsideredCut || (!isSliceCut && !isConnectedToAnyShape))
            {
                omitLead = true;
            }
            if (drawObject is LineTool line)
            {
                PlaceLeadOutOnLine(line, leadPoint, configuration, extraOffsetDistance, omitLead, isConnectedToAnyShape);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, omitLead);
            }
            return true;
        }

        private static bool TryPlaceReversedSliceLeadOut(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool isSliceCut, bool isConnectedToAnyShape)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(drawObject);
            if (isSliceCut && isConnectedToAnyShape)
            {
                isSliceCut = false;
            }
            if (drawObject is LineTool line)
            {
                PlaceReversedLeadOutOnLine(line, leadPoint, configuration, extraOffsetDistance, isSliceCut);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, isSliceCut);
            }
            return true;
        }

        private static bool TryPlaceMovedSliceLeadOut(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool isSliceCut, bool isConnectedToAnyShape)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(drawObject);
            if (isSliceCut && isConnectedToAnyShape)
            {
                isSliceCut = false;
            }
            if (drawObject is LineTool line)
            {
                PlaceMovedLeadOutOnLine(line, leadPoint, configuration, extraOffsetDistance, isSliceCut);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, isSliceCut);
            }
            return true;
        }

        private static void PlaceLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool omitLead, bool isStartConnected)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double leadInLength = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double otherLeadInLength = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool isModified = leadPoint.IsModified;
            double leadOutRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadOutLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref leadInLength, ref otherLeadInLength, ref leadOutRadius, ref secondLeadOutLength, ref leadOutLength);
            }
            if (!useManualLeadInLeadOutSettings)
            {
                leadPoint.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (leadInLength != 0.0 && leadInRadius != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        leadInRadius = 3.0 * num;
                        leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    }
                    double sweepAngle = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (leadInLength != 0.0 && leadInRadius != 0.0)
                    {
                        double startAngle = lineAngle - sweepAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, startAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        if (omitLead)
                        {
                            leadPoint.LeadInLength = 0.0;
                            leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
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
                    int angleOffset = isStartConnected ? 90 : 180;
                    leadAngle = (leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CCW) ? (baseAngle + angleOffset) : (baseAngle - angleOffset);
                    otherLeadInLength = (!isModified) ? ((2.0 * num) + extraOffsetDistance) : otherLeadInLength;
                }
                else
                {
                    leadAngle = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, otherLeadInLength, leadAngle, isDegrees: true);
                leadPoint.LeadInLength = otherLeadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                if (omitLead)
                {
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
        }

        private static void PlaceLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool omitLead, bool isConnectedToAnyShape)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double leadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings))
            {
                leadPoint.IsLeadOutAsArcSelected = false;
                isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            }
            bool isModified = leadPoint.IsModified;
            double leadInRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadInLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref secondLeadOutLength, ref leadInLength, ref leadOutRadius, ref leadOutLength, ref otherLeadOutLength);
            }
            if (isLeadOutAsArcSelected)
            {
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength, ref leadOutRadius, ref otherLeadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double sweepAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, isRounded: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                    double endAngle = lineAngle + sweepAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, endAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (omitLead)
                    {
                        leadPoint.LeadOutLength = 0.0;
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    }
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                }
            }
            else
            {
                double leadAngle = shapeAngle + leadPoint.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    int angleOffset = isConnectedToAnyShape ? 90 : 0;
                    leadAngle = (leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CCW) ? (shapeAngle + angleOffset) : (shapeAngle - angleOffset);
                    otherLeadOutLength = (!isModified) ? (num + extraOffsetDistance) : otherLeadOutLength;
                }
                else
                {
                    leadAngle = shapeAngle - leadAngle;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, otherLeadOutLength, leadAngle, isDegrees: true);
                leadPoint.LeadOutLength = otherLeadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                if (omitLead)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
            }
        }

        private static void PlaceReversedLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool isSliceCut)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double num = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double leadInLength = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (!useManualLeadInLeadOutSettings)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        leadInRadius = 3.0 * cuttingOffset;
                        num = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    }
                    double sweepAngle = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (num != 0.0 && leadInRadius != 0.0)
                    {
                        double startAngle = lineAngle - sweepAngle;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, startAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        if (!isSliceCut)
                        {
                            leadPoint.LeadInLength = 0.0;
                            leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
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
                    leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance;
                }
                else
                {
                    leadAngle = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadAngle, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                if (!isSliceCut)
                {
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
        }

        private static void PlaceReversedLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool isSliceCut)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double leadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings))
            {
                leadPoint.IsLeadOutAsArcSelected = true;
                isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            }
            if (isLeadOutAsArcSelected)
            {
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength, ref leadOutRadius, ref otherLeadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double sweepAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, isRounded: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                    double endAngle = lineAngle + sweepAngle;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, endAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (!isSliceCut)
                    {
                        leadPoint.LeadOutLength = 0.0;
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    }
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                }
            }
            else
            {
                double leadAngle = shapeAngle + leadPoint.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    leadAngle = shapeAngle + 180.0;
                    otherLeadOutLength = num + extraOffsetDistance;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, otherLeadOutLength, leadAngle, isDegrees: true);
                leadPoint.LeadOutLength = otherLeadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                if (!isSliceCut)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
            }
        }

        private static void PlaceMovedLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool isSliceCut)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double num = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double leadInLength = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            if (!useManualLeadInLeadOutSettings)
            {
                leadPoint.IsLeadInAsArcSelected = true;
                isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        leadInRadius = 3.0 * cuttingOffset;
                        num = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    }
                    double sweepAngle = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, isRounded: false);
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), leadInRadius, isRounded: false);
                    }
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (num != 0.0 && leadInRadius != 0.0)
                    {
                        double startAngle = lineAngle - sweepAngle;
                        if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            startAngle = lineAngle + sweepAngle;
                        }
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, startAngle, isDegrees: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        if (!isSliceCut)
                        {
                            leadPoint.LeadInLength = 0.0;
                            leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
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
                    leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance;
                }
                else
                {
                    leadAngle = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, leadAngle, isDegrees: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                if (!isSliceCut)
                {
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
        }

        private static void PlaceMovedLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool isSliceCut)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double leadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double otherLeadOutLength = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings))
            {
                leadPoint.IsLeadOutAsArcSelected = true;
                isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            }
            if (isLeadOutAsArcSelected)
            {
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength, ref leadOutRadius, ref otherLeadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double sweepAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, isRounded: false);
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), leadOutRadius, isRounded: false);
                    }
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                    double endAngle = lineAngle + sweepAngle;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        endAngle = lineAngle - sweepAngle;
                    }
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, endAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (!isSliceCut)
                    {
                        leadPoint.LeadOutLength = 0.0;
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    }
                }
                else
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                }
            }
            else
            {
                double leadAngle = shapeAngle + leadPoint.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    leadAngle = shapeAngle + 180.0;
                    otherLeadOutLength = num + extraOffsetDistance;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, otherLeadOutLength, leadAngle, isDegrees: true);
                leadPoint.LeadOutLength = otherLeadOutLength;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                if (!isSliceCut)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
            }
        }

        private static void PlaceLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool omitLead)
        {
            double leadInLength = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double otherLeadInLength = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            CloseShapeTool? contour = leadPoint.OriginalDrawObject as CloseShapeTool;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool isModified = leadPoint.IsModified;
            double leadOutRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadOutLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref leadInLength, ref otherLeadInLength, ref leadOutRadius, ref secondLeadOutLength, ref leadOutLength);
            }
            if (useManualLeadInLeadOutSettings)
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
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, curve))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num), leadPoint.LeadInRadius, isRounded: false);
                    double startAngle = num - sweepAngle + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, startAngle, isDegrees: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                    if (omitLead)
                    {
                        leadPoint.LeadInLength = 0.0;
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                    }
                }
                else if (leadPoint.LeadInLength == 0.0)
                {
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                    leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
                }
                else
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, curve))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double lineLeadAngle = num + 90.0 - leadPoint.LeadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, lineLeadAngle, isDegrees: true);
                    if (omitLead)
                    {
                        leadPoint.LeadInLength = 0.0;
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                        leadPoint.PreviousLeadInObjectAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                    }
                }
                return;
            }
            leadPoint.IsLeadInAsArcSelected = true;
            leadInRadius = 3.0 * cuttingOffset;
            leadInLength = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
            if (leadInLength != 0.0 && leadInRadius != 0.0)
            {
                num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
                IDrawObject originalSideObject = GetOriginalSideObject(curve, contour);
                double bevelOffset = -1.0;
                if (originalSideObject == curve)
                {
                    bevelOffset = BevelShapeHelper.GetBevelOffset(originalSideObject, leadPoint.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, (CurveTool)originalSideObject, bevelOffset))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(contour, originalSideObject as ArcTool, bevelOffset))
                {
                    num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double curveSweepAngle = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, isRounded: false);
                double leadInAngle = num - curveSweepAngle + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadInAngle = num + curveSweepAngle + 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInAngle, isDegrees: true);
                leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
                if (omitLead)
                {
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
            else
            {
                leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                leadPoint.LeadInArcCenterPoint = leadPoint.LiPointOnShape;
            }
        }

        private static void PlaceLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool omitLead)
        {
            double leadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double otherLeadOutLength = leadPoint.LeadOutLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            CloseShapeTool? contour = leadPoint.OriginalDrawObject as CloseShapeTool;
            bool isModified = leadPoint.IsModified;
            double leadInRadius = 0.0;
            double secondLeadOutLength = 0.0;
            double leadInLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref secondLeadOutLength, ref leadInLength, ref leadOutRadius, ref leadOutLength, ref otherLeadOutLength);
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint.IsLeadOutAsArcSelected)
                {
                    if (configuration.IsLaserMachine)
                    {
                        LeadStrategyHelper.ResetValues(ref leadOutLength, ref leadOutRadius, ref otherLeadOutLength);
                        LeadStrategyHelper.ResetLeadOut(leadPoint);
                    }
                    if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                        return;
                    }
                    double sweepAngle = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, curve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadPoint.LeadOutRadius, isRounded: false);
                    double endAngle = lineAngle + sweepAngle + 180.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadOutRadius, endAngle, isDegrees: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (omitLead)
                    {
                        leadPoint.LeadOutLength = 0.0;
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    }
                    return;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadPoint.LeadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                    return;
                }
                if (!ArcHelper.IsCurveCenterPointInsideShape(contour, curve))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double lineLeadAngle = lineAngle - 90.0 + leadPoint.LeadOutAngle;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadPoint.LeadOutLength, lineLeadAngle, isDegrees: true);
                if (omitLead)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
                return;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            leadOutRadius = 3.0 * num;
            leadOutLength = (1.5 * num) + extraOffsetDistance;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref otherLeadOutLength, ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
            {
                lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                IDrawObject originalSideObject = GetOriginalSideObject(curve, contour);
                double bevelOffset = -1.0;
                if (originalSideObject == curve)
                {
                    bevelOffset = BevelShapeHelper.GetBevelOffset(originalSideObject, leadPoint.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, (CurveTool)originalSideObject, bevelOffset))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(contour, originalSideObject as ArcTool, bevelOffset))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double curveSweepAngle = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, isRounded: false);
                double leadOutAngle = lineAngle + curveSweepAngle + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadOutAngle = lineAngle - curveSweepAngle + 180.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, isDegrees: true);
                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutAngle = leadOutAngle;
                if (omitLead)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
            }
            else
            {
                leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
            }
        }

        public static IDrawObject GetOriginalSideObject(IDrawObject curve, CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return curve;
            }
            IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(otherDrawObject => otherDrawObject.Id == curve.Id);
            return drawObject ?? curve;
        }

        private static void RemoveLoopsContaining(IDrawObject otherDrawObject, List<IDrawObject> drawObjects)
        {
            if (otherDrawObject == null || drawObjects == null || otherDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
            {
                return;
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(drawObjects);
            List<IDrawObject>? list = null;
            foreach (List<IDrawObject> item in loops)
            {
                if (item.Any(drawObject => drawObject == otherDrawObject))
                {
                    list = item;
                    break;
                }
            }
            list?.ForEach(item =>
            {
                _ = drawObjects.Remove(item);
            });
        }

        public override bool Move(UnitPoint offset)
        {
            LiPointOnShape += offset;
            LoPointOnShape += offset;
            if (!OriginalLiPointOnShape.IsEmpty)
            {
                OriginalLiPointOnShape += offset;
            }
            if (!OriginalLoPointOnShape.IsEmpty)
            {
                OriginalLoPointOnShape += offset;
            }
            OriginalSideCloseShape?.Move(offset);
            return base.Move(offset);
        }

        public override bool Rotate(double degree, UnitPoint refPoint)
        {
            if (!OriginalLiPointOnShape.IsEmpty)
            {
                OriginalLiPointOnShape = PointHelper.GetRotatedPoint(OriginalLiPointOnShape, refPoint, degree);
            }
            if (!OriginalLoPointOnShape.IsEmpty)
            {
                OriginalLoPointOnShape = PointHelper.GetRotatedPoint(OriginalLoPointOnShape, refPoint, degree);
            }
            OriginalSideCloseShape?.RotateShape(degree, refPoint);
            return base.Rotate(degree, refPoint);
        }

        protected override LeadPoint CloneMember()
        {
            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = new(this)
            {
                CuttingDirection = CuttingDirection,
                IsOuterLead = IsOuterLead,
                OriginalLiPointOnShape = OriginalLiPointOnShape,
                OriginalLoPointOnShape = OriginalLoPointOnShape,
                OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(OriginalSideCloseShape)
            };
            return autoOrderedCommonCutLeadPoint;
        }

        private bool TryPlaceContourLead(bool isSliceCut, NewLeadPointInput newLeadPointInput, LeadPoint leadPoint, List<IDrawObject>? drawObjects = null)
        {
            bool flag = false;
            List<CAMShapeTool> nestedShapes = newLeadPointInput.NestedShapesOrEmpty;
            bool isLiloPointOnShapeDifferent = drawObjects != null && drawObjects.Count > 0;
            leadPoint.IsOuterLead = false;
            leadPoint.IsLiloPointOnShapeDifferent = isLiloPointOnShapeDifferent;
            flag = isLiloPointOnShapeDifferent
                ? MicroJointLeadPoint.TryApplyLead(isAutomatic: true, skipManual: false, newLeadPointInput, this, newLeadPointInput.OriginalSideCloseShape)
                : (!newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings) ? LeadStrategyHelper.GetInnerCloseShapeLeadPoint(newLeadPointInput.BevelType, leadPoint, nestedShapes, newLeadPointInput.Configuration, newLeadPointInput.WarnIntersectionAction, newLeadPointInput.IsAllowedToValidate, newLeadPointInput.CanUseAlternativeLeadSettings) : ManualLeadStrategyHelper.GetInnerCloseShapeLeadPoint(leadPoint, nestedShapes, newLeadPointInput.IsAllowedToValidate, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.WarnIntersectionAction);
            if (flag && !isSliceCut)
            {
                leadPoint.LeadInLength = 0.0;
                leadPoint.LeadOutLength = 0.0;
                if (isLiloPointOnShapeDifferent)
                {
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
                else
                {
                    leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                    leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                }
            }
            leadPoint.IsOuterLead = false;
            return flag;
        }

        private bool TryPlaceInnerCommonCutLead(NewLeadPointInput newLeadPointInput, LeadPoint leadPoint)
        {
            List<CAMShapeTool> nestedShapes = newLeadPointInput.NestedShapesOrEmpty;
            leadPoint.IsOuterLead = false;
            leadPoint.IsLiloPointOnShapeDifferent = false;
            newLeadPointInput.CanUseAlternativeLeadSettings = false;
            List<IDrawObject> list = [.. leadPoint.DrawObjects];
            CloseShapeTool closeShapeTool = (CloseShapeTool)(OriginalSideCloseShape ?? throw new UnreachableException("OriginalSideCloseShape has no value.")).Clone();
            closeShapeTool.Id = OriginalSideCloseShape.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(list);
            CloseShapeTool closeShape = (CloseShapeTool)OriginalSideCloseShape.Clone();
            closeShape.Id = OriginalSideCloseShape.Id;
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(list);
            bool validate = false;
            bool leadRejected = false;
            bool flag = LeadStrategyHelper.TryPlaceCommonCutInnerLeads(newLeadPointInput.BevelType, list, 0, closeShape, closeShapeTool, nestedShapes, newLeadPointInput.Configuration, ref leadPoint, ref validate, ref leadRejected);
            leadPoint.IsOuterLead = false;
            return flag;
        }

        private bool TryPlaceAlternativeInnerCommonCutLead(NewLeadPointInput newLeadPointInput, LeadPoint leadPoint)
        {
            List<CAMShapeTool> nestedShapes = newLeadPointInput.NestedShapesOrEmpty;
            leadPoint.IsOuterLead = false;
            leadPoint.IsLiloPointOnShapeDifferent = false;
            List<IDrawObject> list = [.. leadPoint.DrawObjects];
            CloseShapeTool closeShapeTool = (CloseShapeTool)(OriginalSideCloseShape ?? throw new UnreachableException("OriginalSideCloseShape has no value.")).Clone();
            closeShapeTool.Id = OriginalSideCloseShape.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(list);
            CloseShapeTool closeShape = (CloseShapeTool)OriginalSideCloseShape.Clone();
            closeShape.Id = OriginalSideCloseShape.Id;
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(list);
            bool validate = false;
            bool flag = LeadStrategyHelper.TryPlaceAlternativeCommonCutInnerLeads(newLeadPointInput.BevelType, list, 0, closeShape, closeShapeTool, nestedShapes, newLeadPointInput.Configuration, ref leadPoint, ref validate, newLeadPointInput.CanUseAlternativeLeadSettings);
            leadPoint.IsOuterLead = false;
            return flag;
        }

    }
}
