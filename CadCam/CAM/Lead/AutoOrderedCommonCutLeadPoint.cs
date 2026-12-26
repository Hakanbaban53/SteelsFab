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

        public AutoOrderedCommonCutLeadPoint(AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint0)
            : base(autoOrderedCommonCutLeadPoint0)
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
            bool flag9 = false;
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
            Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint, this, newLeadPointInput.NestedShapesOrEmpty, ref flag9);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!flag9 || newLeadPointInput.WarnIntersectionAction == null)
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
            bool flag10 = false;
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
            Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint, this, newLeadPointInput.NestedShapesOrEmpty, ref flag10);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!flag10 || newLeadPointInput.WarnIntersectionAction == null)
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

        internal AutoOrderedCommonCutLeadPoint(CamCanvas camCanvas2, NewLeadPointInput newLeadPointInput, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject? drawObject2, UnitPoint point, List<IDrawObject>? drawObjects7 = null)
            : base(newLeadPointInput.GetLeadSettings(), drawObject2 is CloseShapeTool closeShape && !closeShape.IsOuterShape)
        {
            IsSliceCut = true;
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            bool flag9 = false;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            CamShape = targetCamShape;
            OriginalDrawObject = drawObject2;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput.OriginalSideCloseShape);
            List<IDrawObject> drawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId(), bool0: true);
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
                        if (curve.PointInObject(camCanvas2, point))
                        {
                            drawObject = item;
                            _ = item.ShapeParam.Points[0];
                            _ = item.ShapeParam.Points[1];
                            CurveTool? curveTool = curve;
                            unitPoint = CircleHelper.NearestPointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, point, 0.0001);
                        }
                        break;
                    case { ObjectType: CommonEnums.EShape.Line }:
                        if (((LineTool)item).PointInObject(camCanvas2, point))
                        {
                            drawObject = item;
                            UnitPoint start = item.ShapeParam.Points[0];
                            UnitPoint end = item.ShapeParam.Points[1];
                            unitPoint = LineHelper.NearestPointOnLineShortExtended(ref start, ref end, ref point, bool0: false);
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
                bool flag3 = false;
                bool flag4 = false;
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
                    else if (!(flag3 = lineTool.LineParam.StartPoint.EqualsInPrecision4(unitPoint)))
                    {
                        flag4 = lineTool.LineParam.EndPoint.EqualsInPrecision4(unitPoint);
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
                        CurveParameter shapeParam2 = new(otherCurve.CurveParam.CenterPoint, otherCurve.CurveParam.Radius, unitPoint, otherCurve.CurveParam.EndPoint, otherCurve.CurveParam.Direction);
                        IDrawObject fourthShape = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam2);
                        fourthShape.OperationMode.Mode = drawObject.OperationMode.Mode;
                        list.Add(fourthShape);
                    }
                    else if (!(flag3 = otherCurve.CurveParam.StartPoint.EqualsInPrecision4(unitPoint)))
                    {
                        flag4 = otherCurve.CurveParam.EndPoint.EqualsInPrecision4(unitPoint);
                    }
                }
                bool flag2 = flag3 || flag4;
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
                    if (flag4)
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
                    if (!TryReverseSliceLeads(isSliceCut: true, flag2, this, commonCutLeadLength, drawObjects7))
                    {
                        throw new LeadPointFailedException();
                    }
                }
                else
                {
                    IsOuterLead = false;
                    if (flag2 && !newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings)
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
                Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint, this, newLeadPointInput.NestedShapesOrEmpty, ref flag9);
                if (!tuple.Item1 || !tuple.Item2)
                {
                    if (!flag9 || newLeadPointInput.WarnIntersectionAction == null)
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

        internal AutoOrderedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput, IDrawObject drawObject2)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            CuttingDirection = CommonEnums.ERotationDirection.CW;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            DrawObjects = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Select(drawObject => drawObject.Clone())];
            CamShape = targetCamShape;
            OriginalDrawObject = drawObject2;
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
            bool flag9 = false;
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
            Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint, this, newLeadPointInput.NestedShapesOrEmpty, ref flag9);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!flag9 || newLeadPointInput.WarnIntersectionAction == null)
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

        public void GetMovedSlicedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput0, LeadPoint leadPoint, List<IDrawObject>? drawObjects = null)
        {
            ArgumentNullException.ThrowIfNull(newLeadPointInput0);
            CloseShapeTool closeShapeTool = newLeadPointInput0.RequireTargetCloseShape();
            ArgumentNullException.ThrowIfNull(leadPoint);
            DrawObjects = leadPoint.DrawObjects.CloneWithSameId();
            if (closeShapeTool.IsOuterShape)
            {
                IsOuterLead = true;
                if (!TryMoveSliceLeads(isSliceCut: true, flag10: false, this, drawObjects))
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
            IDrawObject drawObject2 = shapesToLinesAndCurves.First();
            IDrawObject otherDrawObject = shapesToLinesAndCurves.Last();
            RemoveLoopsContaining(drawObject2, shapesToLinesAndCurves);
            RemoveLoopsContaining(otherDrawObject, shapesToLinesAndCurves);
            leadPoint.DrawObjects = shapesToLinesAndCurves;
            if (!CommonCutHelper.GetTrimmedShapes(bool0: true, cuttingOffset, leadPoint.DrawObjects))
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
                        leadPoint.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, 0.0, bool0: true);
                        leadPoint.LeadInPoint = leadPoint.LiloPointOnShape;
                        leadPoint.LeadOutPoint = leadPoint.LiloPointOnShape;
                        return true;
                    }
            }
        }

        private static bool IsConnectedToAnyShape(bool flag9, IDrawObject? drawObject2, List<IDrawObject>? drawObjects)
        {
            if (drawObject2 != null && drawObjects != null && drawObjects.Count != 0)
            {
                double value6 = 0.01;
                UnitPoint secondUnitPoint = flag9 ? ShapeHelper.GetStartPoint(drawObject2) : ShapeHelper.GetEndPoint(drawObject2);
                int num = 0;
                while (true)
                {
                    if (num < drawObjects.Count)
                    {
                        IDrawObject drawObject = drawObjects[num];
                        if (drawObject != null)
                        {
                            bool flag;
                            if (!(flag = ShapeHelper.GetStartPoint(drawObject).EqualsInPrecision(secondUnitPoint, value6)))
                            {
                                flag = ShapeHelper.GetEndPoint(drawObject).EqualsInPrecision(secondUnitPoint, value6);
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

        private bool TryPlaceSliceLeads(bool isSliceCut, LeadPoint leadPoint, double commonCutLeadLength, List<IDrawObject>? drawObjects7 = null)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, bool0: true);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            IDrawObject drawObject2 = otherDrawObjects.First();
            IDrawObject otherDrawObject = otherDrawObjects.Last();
            RemoveLoopsContaining(drawObject2, otherDrawObjects);
            RemoveLoopsContaining(otherDrawObject, otherDrawObjects);
            leadPoint.DrawObjects = otherDrawObjects;
            bool flag = IsConnectedToAnyShape(flag9: true, leadPoint.DrawObjects.FirstOrDefault(), drawObjects7);
            bool isConnectedToAnyShape = IsConnectedToAnyShape(flag9: false, leadPoint.DrawObjects.LastOrDefault(), drawObjects7);
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint.DrawObjects.LastOrDefault());
            if (!flag && !CommonCutHelper.GetTrimmedShapes(bool0: true, commonCutLeadLength, leadPoint.DrawObjects))
            {
                return false;
            }
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject thirdDrawObject = leadPoint.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool flag10 = drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool flag11 = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            return TryPlaceSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, isSliceCut, flag, flag10) && TryPlaceSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, isSliceCut, isConnectedToAnyShape, flag11);
        }

        private bool TryRestoreSliceLeads(bool isSliceCut, LeadPoint leadPoint, double commonCutLeadLength, List<IDrawObject>? drawObjects = null)
        {
            List<IDrawObject> otherDrawObjects = leadPoint.DrawObjects.CloneWithSameId();
            List<IDrawObject> thirdDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(otherDrawObjects, bool0: true);
            ShapeHelper.ConnectShapes(ref thirdDrawObjects);
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref thirdDrawObjects);
            }
            IDrawObject drawObject = thirdDrawObjects.First();
            IDrawObject otherDrawObject = thirdDrawObjects.Last();
            RemoveLoopsContaining(drawObject, thirdDrawObjects);
            RemoveLoopsContaining(otherDrawObject, thirdDrawObjects);
            bool flag = IsConnectedToAnyShape(flag9: true, drawObject, drawObjects);
            bool isConnectedToAnyShape = IsConnectedToAnyShape(flag9: false, otherDrawObject, drawObjects);
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(otherDrawObject);
            if (!flag && !CommonCutHelper.GetTrimmedShapes(bool0: true, commonCutLeadLength, thirdDrawObjects))
            {
                return false;
            }
            IDrawObject thirdDrawObject = drawObject;
            IDrawObject fourthDrawObject = otherDrawObject;
            Configuration configuration = Configuration.GetConfiguration();
            bool flag10 = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool flag11 = fourthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            return TryPlaceSliceLeadIn(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, isSliceCut, flag, flag10) && TryPlaceSliceLeadOut(BevelCuttingType.Side, fourthDrawObject, leadPoint, configuration, isSliceCut, isConnectedToAnyShape, flag11);
        }

        private bool TryMoveSliceLeads(bool isSliceCut, bool flag10, LeadPoint leadPoint, List<IDrawObject>? drawObjects7 = null)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, bool0: true);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            _ = ShapeHelper.GetDirection(otherDrawObjects, [CommonEnums.EOperationMode.Loop]);
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref otherDrawObjects);
            }
            IDrawObject drawObject2 = otherDrawObjects.First();
            IDrawObject otherDrawObject = otherDrawObjects.Last();
            RemoveLoopsContaining(drawObject2, otherDrawObjects);
            RemoveLoopsContaining(otherDrawObject, otherDrawObjects);
            leadPoint.DrawObjects = otherDrawObjects;
            bool flag = false;
            bool isConnectedToAnyShape = false;
            if (isSliceCut)
            {
                flag = IsConnectedToAnyShape(flag9: true, leadPoint.DrawObjects.FirstOrDefault(), drawObjects7);
                isConnectedToAnyShape = IsConnectedToAnyShape(flag9: false, leadPoint.DrawObjects.LastOrDefault(), drawObjects7);
            }
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint.DrawObjects.LastOrDefault());
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject thirdDrawObject = leadPoint.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool flag11 = drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool flag12 = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            if (flag10)
            {
                if (!TryPlaceSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, isSliceCut, flag, flag11))
                {
                    return false;
                }
                if (!TryPlaceSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, isSliceCut, isConnectedToAnyShape, flag12))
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

        private bool TryReverseSliceLeads(bool isSliceCut, bool flag10, LeadPoint leadPoint, double commonCutLeadLength, List<IDrawObject>? drawObjects7 = null)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, bool0: true);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(otherDrawObjects, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref otherDrawObjects);
            }
            IDrawObject drawObject2 = otherDrawObjects.First();
            IDrawObject otherDrawObject = otherDrawObjects.Last();
            RemoveLoopsContaining(drawObject2, otherDrawObjects);
            RemoveLoopsContaining(otherDrawObject, otherDrawObjects);
            leadPoint.DrawObjects = otherDrawObjects;
            bool flag = false;
            bool isConnectedToAnyShape = false;
            if (isSliceCut)
            {
                flag = IsConnectedToAnyShape(flag9: true, leadPoint.DrawObjects.FirstOrDefault(), drawObjects7);
                isConnectedToAnyShape = IsConnectedToAnyShape(flag9: false, leadPoint.DrawObjects.LastOrDefault(), drawObjects7);
            }
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint.DrawObjects.LastOrDefault());
            if (!CommonCutHelper.GetTrimmedShapes(bool0: true, commonCutLeadLength, leadPoint.DrawObjects))
            {
                return false;
            }
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject thirdDrawObject = leadPoint.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool flag11 = drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool flag12 = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            if (flag10)
            {
                if (!TryPlaceSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, isSliceCut, flag, flag11))
                {
                    return false;
                }
                if (!TryPlaceSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, isSliceCut, isConnectedToAnyShape, flag12))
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

        private static bool TryPlaceSliceLeadIn(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool isSliceCut, bool flag10, bool flag11)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            bool flag12 = false;
            if (flag11 || (!isSliceCut && !flag10))
            {
                flag12 = true;
            }
            if (drawObject is LineTool line)
            {
                PlaceLeadInOnLine(line, leadPoint, configuration, extraOffsetDistance, flag12, flag10);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadInOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, flag12);
            }
            return true;
        }

        private static bool TryPlaceReversedSliceLeadIn(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool isSliceCut, bool flag10)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            if (isSliceCut && flag10)
            {
                isSliceCut = false;
            }
            if (drawObject is LineTool line2)
            {
                PlaceReversedLeadInOnLine(line2, leadPoint, configuration, extraOffsetDistance, isSliceCut);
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

        private static bool TryPlaceMovedSliceLeadIn(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool isSliceCut, bool flag10)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            if (isSliceCut && flag10)
            {
                isSliceCut = false;
            }
            if (drawObject is LineTool line3)
            {
                PlaceMovedLeadInOnLine(line3, leadPoint, configuration, extraOffsetDistance, isSliceCut);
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

        private static bool TryPlaceSliceLeadOut(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool isSliceCut, bool isConnectedToAnyShape, bool flag10)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(drawObject);
            bool flag11 = false;
            if (flag10 || (!isSliceCut && !isConnectedToAnyShape))
            {
                flag11 = true;
            }
            if (drawObject is LineTool line4)
            {
                PlaceLeadOutOnLine(line4, leadPoint, configuration, extraOffsetDistance, flag11, isConnectedToAnyShape);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, flag11);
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
            if (drawObject is LineTool line5)
            {
                PlaceReversedLeadOutOnLine(line5, leadPoint, configuration, extraOffsetDistance, isSliceCut);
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
            if (drawObject is LineTool line6)
            {
                PlaceMovedLeadOutOnLine(line6, leadPoint, configuration, extraOffsetDistance, isSliceCut);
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

        private static void PlaceLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool flag9, bool flag10)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double leadInLength = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double leadInLength2 = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool isModified = leadPoint.IsModified;
            double leadOutRadius = 0.0;
            double value6 = 0.0;
            double leadOutLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref leadInLength, ref leadInLength2, ref leadOutRadius, ref value6, ref leadOutLength);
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
                    double num2 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (leadInLength != 0.0 && leadInRadius != 0.0)
                    {
                        double value7 = lineAngle - num2;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, value7, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        if (flag9)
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
                double num4 = shapeAngle;
                double num5;
                if (!useManualLeadInLeadOutSettings)
                {
                    int num6 = flag10 ? 90 : 180;
                    num5 = (leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CCW) ? (num4 + num6) : (num4 - num6);
                    leadInLength2 = (!isModified) ? ((2.0 * num) + extraOffsetDistance) : leadInLength2;
                }
                else
                {
                    num5 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength2, num5, bool0: true);
                leadPoint.LeadInLength = leadInLength2;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                if (flag9)
                {
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
        }

        private static void PlaceLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool flag9, bool isConnectedToAnyShape)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double leadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadOutLength2 = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings))
            {
                leadPoint.IsLeadOutAsArcSelected = false;
                isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            }
            bool isModified = leadPoint.IsModified;
            double leadInRadius = 0.0;
            double value6 = 0.0;
            double leadInLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref value6, ref leadInLength, ref leadOutRadius, ref leadOutLength, ref leadOutLength2);
            }
            if (isLeadOutAsArcSelected)
            {
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength, ref leadOutRadius, ref leadOutLength2);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double num2 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, bool0: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                    double value7 = lineAngle + num2;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, value7, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (flag9)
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
                double num4 = shapeAngle + leadPoint.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    int num5 = isConnectedToAnyShape ? 90 : 0;
                    num4 = (leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CCW) ? (shapeAngle + num5) : (shapeAngle - num5);
                    leadOutLength2 = (!isModified) ? (num + extraOffsetDistance) : leadOutLength2;
                }
                else
                {
                    num4 = shapeAngle - num4;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength2, ref leadOutRadius, ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength2, num4, bool0: true);
                leadPoint.LeadOutLength = leadOutLength2;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                if (flag9)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
            }
        }

        private static void PlaceReversedLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool flag9)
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
                    double num5 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (num != 0.0 && leadInRadius != 0.0)
                    {
                        double value6 = lineAngle - num5;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, value6, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        if (!flag9)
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
                double num7 = shapeAngle;
                double num8;
                if (!useManualLeadInLeadOutSettings)
                {
                    num8 = num7 + 180.0;
                    leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance;
                }
                else
                {
                    num8 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, num8, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                if (!flag9)
                {
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
        }

        private static void PlaceReversedLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool flag9)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double leadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadOutLength2 = leadPoint.LeadOutLength;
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
                    LeadStrategyHelper.ResetValues(ref leadOutLength, ref leadOutRadius, ref leadOutLength2);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double num2 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, bool0: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                    double value6 = lineAngle + num2;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, value6, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (!flag9)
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
                double value7 = shapeAngle + leadPoint.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    value7 = shapeAngle + 180.0;
                    leadOutLength2 = num + extraOffsetDistance;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength2, ref leadOutRadius, ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength2, value7, bool0: true);
                leadPoint.LeadOutLength = leadOutLength2;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                if (!flag9)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
            }
        }

        private static void PlaceMovedLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool flag9)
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
                    double num5 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), leadInRadius, bool0: false);
                    }
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (num != 0.0 && leadInRadius != 0.0)
                    {
                        double value6 = lineAngle - num5;
                        if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            value6 = lineAngle + num5;
                        }
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, value6, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        if (!flag9)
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
                double num7 = shapeAngle;
                double num8;
                if (!useManualLeadInLeadOutSettings)
                {
                    num8 = num7 + 180.0;
                    leadInLength = (2.0 * cuttingOffset) + extraOffsetDistance;
                }
                else
                {
                    num8 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, num8, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                if (!flag9)
                {
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
        }

        private static void PlaceMovedLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool flag9)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double leadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadOutLength2 = leadPoint.LeadOutLength;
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
                    LeadStrategyHelper.ResetValues(ref leadOutLength, ref leadOutRadius, ref leadOutLength2);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                {
                    double num2 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, bool0: false);
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), leadOutRadius, bool0: false);
                    }
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                    double value6 = lineAngle + num2;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        value6 = lineAngle - num2;
                    }
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, value6, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (!flag9)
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
                double value7 = shapeAngle + leadPoint.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    value7 = shapeAngle + 180.0;
                    leadOutLength2 = num + extraOffsetDistance;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength2, ref leadOutRadius, ref leadOutLength);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadOutLength2, value7, bool0: true);
                leadPoint.LeadOutLength = leadOutLength2;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                if (!flag9)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
            }
        }

        private static void PlaceLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool flag9)
        {
            double leadInLength = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInLength2 = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            CloseShapeTool? contour = leadPoint.OriginalDrawObject as CloseShapeTool;
            double cuttingOffset = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool isModified = leadPoint.IsModified;
            double leadOutRadius = 0.0;
            double value6 = 0.0;
            double leadOutLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref leadInLength, ref leadInLength2, ref leadOutRadius, ref value6, ref leadOutLength);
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
                    double num3 = leadPoint.LeadInLength / (Math.PI * 2.0 * leadPoint.LeadInRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, curve))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num), leadPoint.LeadInRadius, bool0: false);
                    double value7 = num - num3 + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, value7, bool0: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                    if (flag9)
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
                    double value8 = num + 90.0 - leadPoint.LeadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, value8, bool0: true);
                    if (flag9)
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
                double value9 = -1.0;
                if (originalSideObject == curve)
                {
                    value9 = BevelShapeHelper.GetBevelOffset(originalSideObject, leadPoint.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, (CurveTool)originalSideObject, value9))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(contour, originalSideObject as ArcTool, value9))
                {
                    num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num4 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, bool0: false);
                double leadInAngle = num - num4 + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadInAngle = num + num4 + 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInAngle, bool0: true);
                leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
                if (flag9)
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

        private static void PlaceLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool flag9)
        {
            double leadOutLength = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double leadOutLength2 = leadPoint.LeadOutLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            CloseShapeTool? contour = leadPoint.OriginalDrawObject as CloseShapeTool;
            bool isModified = leadPoint.IsModified;
            double leadInRadius = 0.0;
            double value6 = 0.0;
            double leadInLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref value6, ref leadInLength, ref leadOutRadius, ref leadOutLength, ref leadOutLength2);
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint.IsLeadOutAsArcSelected)
                {
                    if (configuration.IsLaserMachine)
                    {
                        LeadStrategyHelper.ResetValues(ref leadOutLength, ref leadOutRadius, ref leadOutLength2);
                        LeadStrategyHelper.ResetLeadOut(leadPoint);
                    }
                    if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                        return;
                    }
                    double num3 = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, curve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadPoint.LeadOutRadius, bool0: false);
                    double value7 = lineAngle + num3 + 180.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadOutRadius, value7, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (flag9)
                    {
                        leadPoint.LeadOutLength = 0.0;
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    }
                    return;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref leadOutLength2, ref leadOutRadius, ref leadOutLength);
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
                double value8 = lineAngle - 90.0 + leadPoint.LeadOutAngle;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadPoint.LeadOutLength, value8, bool0: true);
                if (flag9)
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
                LeadStrategyHelper.ResetValues(ref leadOutLength2, ref leadOutRadius, ref leadOutLength);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
            {
                lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                IDrawObject originalSideObject = GetOriginalSideObject(curve, contour);
                double value9 = -1.0;
                if (originalSideObject == curve)
                {
                    value9 = BevelShapeHelper.GetBevelOffset(originalSideObject, leadPoint.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(contour, (CurveTool)originalSideObject, value9))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(contour, originalSideObject as ArcTool, value9))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num4 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, bool0: false);
                double leadOutAngle = lineAngle + num4 + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadOutAngle = lineAngle - num4 + 180.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                leadPoint.LeadOutLength = leadOutLength;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutAngle = leadOutAngle;
                if (flag9)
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
            IDrawObject? drawObject = closeShape.CloseShapeParam.DrawingObjects.FirstOrDefault(drawObject2 => drawObject2.Id == curve.Id);
            return drawObject ?? curve;
        }

        private static void RemoveLoopsContaining(IDrawObject drawObject2, List<IDrawObject> drawObjects)
        {
            if (drawObject2 == null || drawObjects == null || drawObject2.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
            {
                return;
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(drawObjects);
            List<IDrawObject>? list = null;
            foreach (List<IDrawObject> item in loops)
            {
                if (item.Any(drawObject => drawObject == drawObject2))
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
                ? MicroJointLeadPoint.TryApplyLead(flag9: true, flag10: false, newLeadPointInput, this, newLeadPointInput.OriginalSideCloseShape)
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
            bool flag9 = false;
            bool leadRejected = false;
            bool flag = LeadStrategyHelper.TryPlaceCommonCutInnerLeads(newLeadPointInput.BevelType, list, 0, closeShape, closeShapeTool, nestedShapes, newLeadPointInput.Configuration, ref leadPoint, ref flag9, ref leadRejected);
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
            bool flag9 = false;
            bool flag = LeadStrategyHelper.TryPlaceAlternativeCommonCutInnerLeads(newLeadPointInput.BevelType, list, 0, closeShape, closeShapeTool, nestedShapes, newLeadPointInput.Configuration, ref leadPoint, ref flag9, newLeadPointInput.CanUseAlternativeLeadSettings);
            leadPoint.IsOuterLead = false;
            return flag;
        }

    }
}
