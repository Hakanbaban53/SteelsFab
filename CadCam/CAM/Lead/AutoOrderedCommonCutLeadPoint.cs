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

        internal AutoOrderedCommonCutLeadPoint(bool bool_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, List<IDrawObject>? list_0 = null)
            : base(newLeadPointInput_0.GetLeadSettings(), idrawObject_0 is CloseShapeTool closeShape && !closeShape.IsOuterShape)
        {
            IsSliceCut = bool_0;
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool ?? throw new InvalidOperationException("An ordered common-cut lead requires a closed target shape.");
            CAMShapeTool targetCamShape = newLeadPointInput_0.RequireTargetCamShape();
            bool bool_1 = false;
            IsOuterLead = true;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.OriginalSideCloseShape);
            double double_ = LeadFormulas.Smethod_6(newLeadPointInput_0.Configuration, isOuterLead: true);
            if (closeShapeTool.IsOuterShape)
            {
                if (!TryPlaceSliceLeads(bool_0, this, double_, list_0))
                {
                    throw new LeadPointFailedException();
                }
            }
            else if (!TryPlaceContourLead(bool_0, newLeadPointInput_0, this, list_0))
            {
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint_0, this, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_1);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!bool_1 || newLeadPointInput_0.WarnIntersectionAction == null)
                {
                    throw new LeadPointFailedException();
                }
                _ = newLeadPointInput_0.WarnIntersectionAction();
                if (!LeadPartCheckState.bool_3)
                {
                    throw new LeadPointFailedException();
                }
            }
            UpdatePiercingHole(newLeadPointInput_0);
        }

        internal AutoOrderedCommonCutLeadPoint(bool bool_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0)
        {
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool ?? throw new InvalidOperationException("An ordered common-cut lead requires a closed target shape.");
            CAMShapeTool targetCamShape = newLeadPointInput_0.RequireTargetCamShape();
            bool bool_1 = false;
            IsOuterLead = true;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.OriginalSideCloseShape);
            double double_ = LeadFormulas.Smethod_6(newLeadPointInput_0.Configuration, isOuterLead: true);
            if (closeShapeTool.IsOuterShape)
            {
                if (!TryPlaceSliceLeads(bool_0, this, double_))
                {
                    throw new LeadPointFailedException();
                }
            }
            else if (!TryPlaceContourLead(bool_0, newLeadPointInput_0, this))
            {
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint_0, this, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_1);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!bool_1 || newLeadPointInput_0.WarnIntersectionAction == null)
                {
                    throw new LeadPointFailedException();
                }
                _ = newLeadPointInput_0.WarnIntersectionAction();
                if (!LeadPartCheckState.bool_3)
                {
                    throw new LeadPointFailedException();
                }
            }
            UpdatePiercingHole(newLeadPointInput_0);
        }

        internal AutoOrderedCommonCutLeadPoint(CamCanvas wpfcamCanvas_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject? idrawObject_0, UnitPoint unitPoint_0, List<IDrawObject>? list_0 = null)
            : base(newLeadPointInput_0.GetLeadSettings(), idrawObject_0 is CloseShapeTool closeShape && !closeShape.IsOuterShape)
        {
            IsSliceCut = true;
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput_0.RequireTargetCamShape();
            bool bool_ = false;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.OriginalSideCloseShape);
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
                        if (curve.PointInObject(wpfcamCanvas_0, unitPoint_0))
                        {
                            drawObject = item;
                            _ = item.ShapeParam.Points[0];
                            _ = item.ShapeParam.Points[1];
                            CurveTool? curveTool = curve;
                            unitPoint = CircleHelper.NearestPointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, unitPoint_0, 0.0001);
                        }
                        break;
                    case { ObjectType: CommonEnums.EShape.Line }:
                        if (((LineTool)item).PointInObject(wpfcamCanvas_0, unitPoint_0))
                        {
                            drawObject = item;
                            UnitPoint start = item.ShapeParam.Points[0];
                            UnitPoint end = item.ShapeParam.Points[1];
                            unitPoint = LineHelper.NearestPointOnLineShortExtended(ref start, ref end, ref unitPoint_0, bool0: false);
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
                double double_ = LeadFormulas.Smethod_6(newLeadPointInput_0.Configuration, isOuterLead: true);
                if (closeShapeTool.IsOuterShape)
                {
                    IsOuterLead = true;
                    if (!TryReverseSliceLeads(bool_0: true, flag2, this, double_, list_0))
                    {
                        throw new LeadPointFailedException();
                    }
                }
                else
                {
                    IsOuterLead = false;
                    if (flag2 && !newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        if (!TryPlaceInnerCommonCutLead(newLeadPointInput_0, this))
                        {
                            throw new LeadPointFailedException();
                        }
                    }
                    else if (!TryPlaceAlternativeInnerCommonCutLead(newLeadPointInput_0, this))
                    {
                        throw new LeadPointFailedException();
                    }
                }
                SetLeadObject();
                Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint_0, this, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_);
                if (!tuple.Item1 || !tuple.Item2)
                {
                    if (!bool_ || newLeadPointInput_0.WarnIntersectionAction == null)
                    {
                        throw new LeadPointFailedException();
                    }
                    _ = newLeadPointInput_0.WarnIntersectionAction();
                    if (!LeadPartCheckState.bool_3)
                    {
                        throw new LeadPointFailedException();
                    }
                }
                UpdatePiercingHole(newLeadPointInput_0);
                IsModified = true;
                return;
            }
            throw new LeadPointFailedException();
        }

        internal AutoOrderedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput_0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput_0.RequireTargetCamShape();
            CuttingDirection = CommonEnums.ERotationDirection.CW;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            DrawObjects = [.. closeShapeTool.CloseShapeParam.DrawingObjects.Select(drawObject => drawObject.Clone())];
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            UnitPoint[] polylinePoints = closeShapeTool.GetPolylinePoints(isAllPoints: true);
            if (!TryTrimLeadStart(this, LeadFormulas.GetCuttingOffset(newLeadPointInput_0.Configuration, isOuterLead: true)))
            {
                throw new LeadPointFailedException();
            }
            UpdatePiercingHole(newLeadPointInput_0);
        }

        internal AutoOrderedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, List<IDrawObject>? list_0 = null)
            : base(newLeadPointInput_0.GetLeadSettings(), idrawObject_0 is CloseShapeTool closeShape && !closeShape.IsOuterShape)
        {
            IsSliceCut = bool_0;
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.RequireTargetCloseShape();
            CAMShapeTool targetCamShape = newLeadPointInput_0.RequireTargetCamShape();
            bool bool_1 = false;
            IsOuterLead = true;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW;
            OperationMode = CommonEnums.EOperationMode.OpenShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.OriginalSideCloseShape);
            AutoOrderedCommonCutLeadPoint? autoOrderedCommonCutLeadPoint = leadPoint_0 as AutoOrderedCommonCutLeadPoint;
            if (leadPoint_0 != null && leadPoint_0.IsModified)
            {
                CopyValuesFromLeadPoint(leadPoint_0);
            }
            double double_ = LeadFormulas.Smethod_6(newLeadPointInput_0.Configuration, isOuterLead: true);
            SetManualCuttingDirectionSettings(newLeadPointInput_0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CW) ? CommonEnums.ERotationDirection.CW : CommonEnums.ERotationDirection.CCW);
            IDrawObject firstDrawObject = DrawObjects.First();
            IDrawObject secondDrawObject = DrawObjects.Last();
            bool flag = IsAttachedToOriginalLeadInPoint(firstDrawObject, secondDrawObject, autoOrderedCommonCutLeadPoint ?? throw new UnreachableException("autoOrderedCommonCutLeadPoint has no value."));
            if ((leadPoint_0 ?? throw new UnreachableException("leadPoint_0 has no value.")).IsModified && closeShapeTool.OperationMode.Mode.Equals(CommonEnums.EOperationMode.OpenShape) && !flag)
            {
                GetMovedSlicedCommonCutLeadPoint(newLeadPointInput_0, autoOrderedCommonCutLeadPoint, list_0);
            }
            else if (closeShapeTool.IsOuterShape)
            {
                if (!TryRestoreSliceLeads(bool_0, this, double_, list_0))
                {
                    SetLeadCuttingDirection(newLeadPointInput_0.LeadObjectCuttingDirection);
                    throw new LeadPointFailedException();
                }
            }
            else if (!TryPlaceContourLead(bool_0, newLeadPointInput_0, this, list_0))
            {
                SetLeadCuttingDirection(newLeadPointInput_0.LeadObjectCuttingDirection);
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            Tuple<bool, bool> tuple = LeadHelper.ValidateNewCommonCutLead(autoOrderedCommonCutCloseShapeLeadPoint_0, this, newLeadPointInput_0.NestedShapesOrEmpty, ref bool_1);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!bool_1 || newLeadPointInput_0.WarnIntersectionAction == null)
                {
                    throw new LeadPointFailedException();
                }
                _ = newLeadPointInput_0.WarnIntersectionAction();
                if (!LeadPartCheckState.bool_3)
                {
                    throw new LeadPointFailedException();
                }
            }
            UpdatePiercingHole(newLeadPointInput_0);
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
            _ = LeadFormulas.Smethod_6(newLeadPointInput0.Configuration, isOuterLead: true);
            ArgumentNullException.ThrowIfNull(leadPoint);
            DrawObjects = leadPoint.DrawObjects.CloneWithSameId();
            if (closeShapeTool.IsOuterShape)
            {
                IsOuterLead = true;
                if (!TryMoveSliceLeads(bool_0: true, bool_1: false, this, drawObjects))
                {
                    throw new LeadPointFailedException();
                }
            }
        }

        private static bool TryTrimLeadStart(LeadPoint leadPoint, double double_0)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(list_, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            IDrawObject idrawObject_ = list_.First();
            IDrawObject otherDrawObject = list_.Last();
            RemoveLoopsContaining(idrawObject_, list_);
            RemoveLoopsContaining(otherDrawObject, list_);
            leadPoint.DrawObjects = list_;
            if (!CommonCutHelper.GetTrimmedShapes(bool0: true, double_0, leadPoint.DrawObjects))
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

        private static bool IsConnectedToAnyShape(bool bool_0, IDrawObject? idrawObject_0, List<IDrawObject>? drawObjects)
        {
            if (idrawObject_0 != null && drawObjects != null && drawObjects.Count != 0)
            {
                double double_ = 0.01;
                UnitPoint unitPoint_ = bool_0 ? ShapeHelper.GetStartPoint(idrawObject_0) : ShapeHelper.GetEndPoint(idrawObject_0);
                int num = 0;
                while (true)
                {
                    if (num < drawObjects.Count)
                    {
                        IDrawObject drawObject = drawObjects[num];
                        if (drawObject != null)
                        {
                            bool flag;
                            if (!(flag = ShapeHelper.GetStartPoint(drawObject).EqualsInPrecision(unitPoint_, double_)))
                            {
                                flag = ShapeHelper.GetEndPoint(drawObject).EqualsInPrecision(unitPoint_, double_);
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

        private bool TryPlaceSliceLeads(bool bool_0, LeadPoint leadPoint, double double_0, List<IDrawObject>? list_0 = null)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, bool0: true);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            IDrawObject idrawObject_ = otherDrawObjects.First();
            IDrawObject otherDrawObject = otherDrawObjects.Last();
            RemoveLoopsContaining(idrawObject_, otherDrawObjects);
            RemoveLoopsContaining(otherDrawObject, otherDrawObjects);
            leadPoint.DrawObjects = otherDrawObjects;
            bool flag = IsConnectedToAnyShape(bool_0: true, leadPoint.DrawObjects.FirstOrDefault(), list_0);
            bool isConnectedToAnyShape = IsConnectedToAnyShape(bool_0: false, leadPoint.DrawObjects.LastOrDefault(), list_0);
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint.DrawObjects.LastOrDefault());
            if (!flag && !CommonCutHelper.GetTrimmedShapes(bool0: true, double_0, leadPoint.DrawObjects))
            {
                return false;
            }
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject thirdDrawObject = leadPoint.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool bool_1 = drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool bool_2 = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            return TryPlaceSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, bool_0, flag, bool_1) && TryPlaceSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, bool_0, isConnectedToAnyShape, bool_2);
        }

        private bool TryRestoreSliceLeads(bool bool_0, LeadPoint leadPoint, double double_0, List<IDrawObject>? drawObjects = null)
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
            bool flag = IsConnectedToAnyShape(bool_0: true, drawObject, drawObjects);
            bool isConnectedToAnyShape = IsConnectedToAnyShape(bool_0: false, otherDrawObject, drawObjects);
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(otherDrawObject);
            if (!flag && !CommonCutHelper.GetTrimmedShapes(bool0: true, double_0, thirdDrawObjects))
            {
                return false;
            }
            IDrawObject thirdDrawObject = drawObject;
            IDrawObject fourthDrawObject = otherDrawObject;
            Configuration configuration = Configuration.GetConfiguration();
            bool bool_1 = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool bool_2 = fourthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            return TryPlaceSliceLeadIn(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, bool_0, flag, bool_1) && TryPlaceSliceLeadOut(BevelCuttingType.Side, fourthDrawObject, leadPoint, configuration, bool_0, isConnectedToAnyShape, bool_2);
        }

        private bool TryMoveSliceLeads(bool bool_0, bool bool_1, LeadPoint leadPoint, List<IDrawObject>? list_0 = null)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, bool0: true);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            _ = ShapeHelper.GetDirection(otherDrawObjects, [CommonEnums.EOperationMode.Loop]);
            if (leadPoint.LeadCuttingDirection.ManualCuttingDirection != leadPoint.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref otherDrawObjects);
            }
            IDrawObject idrawObject_ = otherDrawObjects.First();
            IDrawObject otherDrawObject = otherDrawObjects.Last();
            RemoveLoopsContaining(idrawObject_, otherDrawObjects);
            RemoveLoopsContaining(otherDrawObject, otherDrawObjects);
            leadPoint.DrawObjects = otherDrawObjects;
            bool flag = false;
            bool isConnectedToAnyShape = false;
            if (bool_0)
            {
                flag = IsConnectedToAnyShape(bool_0: true, leadPoint.DrawObjects.FirstOrDefault(), list_0);
                isConnectedToAnyShape = IsConnectedToAnyShape(bool_0: false, leadPoint.DrawObjects.LastOrDefault(), list_0);
            }
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint.DrawObjects.LastOrDefault());
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject thirdDrawObject = leadPoint.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool bool_2 = drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool bool_3 = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            if (bool_1)
            {
                if (!TryPlaceSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, bool_0, flag, bool_2))
                {
                    return false;
                }
                if (!TryPlaceSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, bool_0, isConnectedToAnyShape, bool_3))
                {
                    return false;
                }
            }
            else
            {
                if (!TryPlaceMovedSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, bool_0, flag))
                {
                    return false;
                }
                if (!TryPlaceMovedSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, bool_0, isConnectedToAnyShape))
                {
                    return false;
                }
            }
            return true;
        }

        private bool TryReverseSliceLeads(bool bool_0, bool bool_1, LeadPoint leadPoint, double double_0, List<IDrawObject>? list_0 = null)
        {
            List<IDrawObject> drawObjects = leadPoint.DrawObjects;
            List<IDrawObject> otherDrawObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, bool0: true);
            ShapeHelper.ConnectShapes(ref otherDrawObjects);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(otherDrawObjects, [CommonEnums.EOperationMode.Loop]);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref otherDrawObjects);
            }
            IDrawObject idrawObject_ = otherDrawObjects.First();
            IDrawObject otherDrawObject = otherDrawObjects.Last();
            RemoveLoopsContaining(idrawObject_, otherDrawObjects);
            RemoveLoopsContaining(otherDrawObject, otherDrawObjects);
            leadPoint.DrawObjects = otherDrawObjects;
            bool flag = false;
            bool isConnectedToAnyShape = false;
            if (bool_0)
            {
                flag = IsConnectedToAnyShape(bool_0: true, leadPoint.DrawObjects.FirstOrDefault(), list_0);
                isConnectedToAnyShape = IsConnectedToAnyShape(bool_0: false, leadPoint.DrawObjects.LastOrDefault(), list_0);
            }
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint.DrawObjects.LastOrDefault());
            if (!CommonCutHelper.GetTrimmedShapes(bool0: true, double_0, leadPoint.DrawObjects))
            {
                return false;
            }
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            IDrawObject thirdDrawObject = leadPoint.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool bool_2 = drawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && flag;
            bool bool_3 = thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.CommonCutConsider && isConnectedToAnyShape;
            if (bool_1)
            {
                if (!TryPlaceSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, bool_0, flag, bool_2))
                {
                    return false;
                }
                if (!TryPlaceSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, bool_0, isConnectedToAnyShape, bool_3))
                {
                    return false;
                }
            }
            else
            {
                if (!TryPlaceReversedSliceLeadIn(BevelCuttingType.Side, drawObject, leadPoint, configuration, bool_0, flag))
                {
                    return false;
                }
                if (!TryPlaceReversedSliceLeadOut(BevelCuttingType.Side, thirdDrawObject, leadPoint, configuration, bool_0, isConnectedToAnyShape))
                {
                    return false;
                }
            }
            return true;
        }

        private static bool TryPlaceSliceLeadIn(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool bool_0, bool bool_1, bool bool_2)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            bool bool_3 = false;
            if (bool_2 || (!bool_0 && !bool_1))
            {
                bool_3 = true;
            }
            if (drawObject is LineTool line)
            {
                PlaceLeadInOnLine(line, leadPoint, configuration, extraOffsetDistance, bool_3, bool_1);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadInOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, bool_3);
            }
            return true;
        }

        private static bool TryPlaceReversedSliceLeadIn(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool bool_0, bool bool_1)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            if (bool_0 && bool_1)
            {
                bool_0 = false;
            }
            if (drawObject is LineTool line2)
            {
                PlaceReversedLeadInOnLine(line2, leadPoint, configuration, extraOffsetDistance, bool_0);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadInOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, bool_0);
            }
            return true;
        }

        private static bool TryPlaceMovedSliceLeadIn(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool bool_0, bool bool_1)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            if (bool_0 && bool_1)
            {
                bool_0 = false;
            }
            if (drawObject is LineTool line3)
            {
                PlaceMovedLeadInOnLine(line3, leadPoint, configuration, extraOffsetDistance, bool_0);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadInOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, bool_0);
            }
            return true;
        }

        private static bool TryPlaceSliceLeadOut(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool bool_0, bool isConnectedToAnyShape, bool bool_2)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(drawObject);
            bool bool_3 = false;
            if (bool_2 || (!bool_0 && !isConnectedToAnyShape))
            {
                bool_3 = true;
            }
            if (drawObject is LineTool line4)
            {
                PlaceLeadOutOnLine(line4, leadPoint, configuration, extraOffsetDistance, bool_3, isConnectedToAnyShape);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, bool_3);
            }
            return true;
        }

        private static bool TryPlaceReversedSliceLeadOut(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool bool_0, bool isConnectedToAnyShape)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(drawObject);
            if (bool_0 && isConnectedToAnyShape)
            {
                bool_0 = false;
            }
            if (drawObject is LineTool line5)
            {
                PlaceReversedLeadOutOnLine(line5, leadPoint, configuration, extraOffsetDistance, bool_0);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, bool_0);
            }
            return true;
        }

        private static bool TryPlaceMovedSliceLeadOut(BevelCuttingType bevelCuttingType, IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, bool bool_0, bool isConnectedToAnyShape)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(drawObject, bevelCuttingType);
            leadPoint.LoPointOnShape = ShapeHelper.GetEndPoint(drawObject);
            if (bool_0 && isConnectedToAnyShape)
            {
                bool_0 = false;
            }
            if (drawObject is LineTool line6)
            {
                PlaceMovedLeadOutOnLine(line6, leadPoint, configuration, extraOffsetDistance, bool_0);
            }
            else
            {
                if (drawObject is not CurveTool curveTool)
                {
                    throw new NotImplementedException();
                }
                PlaceLeadOutOnCurve(curveTool, leadPoint, configuration, extraOffsetDistance, bool_0);
            }
            return true;
        }

        private static void PlaceLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool bool_0, bool bool_1)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double double_1 = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double double_3 = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool isModified = leadPoint.IsModified;
            double leadOutRadius = 0.0;
            double double_5 = 0.0;
            double leadOutLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref double_1, ref double_3, ref leadOutRadius, ref double_5, ref leadOutLength);
            }
            if (!useManualLeadInLeadOutSettings)
            {
                leadPoint.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (double_1 != 0.0 && leadInRadius != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        leadInRadius = 3.0 * num;
                        double_1 = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    }
                    double num2 = double_1 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (double_1 != 0.0 && leadInRadius != 0.0)
                    {
                        double double_7 = lineAngle - num2;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, double_7, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        if (bool_0)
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
                    int num6 = bool_1 ? 90 : 180;
                    num5 = (leadPoint.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.ERotationDirection.CCW) ? (num4 + num6) : (num4 - num6);
                    double_3 = (!isModified) ? ((2.0 * num) + extraOffsetDistance) : double_3;
                }
                else
                {
                    num5 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, double_3, num5, bool0: true);
                leadPoint.LeadInLength = double_3;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                if (bool_0)
                {
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
        }

        private static void PlaceLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool bool_0, bool isConnectedToAnyShape)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double double_1 = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double double_3 = leadPoint.LeadOutLength;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings))
            {
                leadPoint.IsLeadOutAsArcSelected = false;
                isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            }
            bool isModified = leadPoint.IsModified;
            double leadInRadius = 0.0;
            double double_5 = 0.0;
            double leadInLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref double_5, ref leadInLength, ref leadOutRadius, ref double_1, ref double_3);
            }
            if (isLeadOutAsArcSelected)
            {
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref double_1, ref leadOutRadius, ref double_3);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (double_1 != 0.0 && leadOutRadius != 0.0)
                {
                    double num2 = double_1 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, bool0: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                    double double_7 = lineAngle + num2;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, double_7, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (bool_0)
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
                    double_3 = (!isModified) ? (num + extraOffsetDistance) : double_3;
                }
                else
                {
                    num4 = shapeAngle - num4;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref double_3, ref leadOutRadius, ref double_1);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, double_3, num4, bool0: true);
                leadPoint.LeadOutLength = double_3;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                if (bool_0)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
            }
        }

        private static void PlaceReversedLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool bool_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double num = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double leadInLength = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num4 = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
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
                        leadInRadius = 3.0 * num4;
                        num = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
                    }
                    double num5 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool0: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LiPointOnShape);
                    if (num != 0.0 && leadInRadius != 0.0)
                    {
                        double double_1 = lineAngle - num5;
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, double_1, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        if (!bool_0)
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
                    leadInLength = (2.0 * num4) + extraOffsetDistance;
                }
                else
                {
                    num8 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, num8, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                if (!bool_0)
                {
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
        }

        private static void PlaceReversedLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool bool_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double double_1 = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double double_3 = leadPoint.LeadOutLength;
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
                    LeadStrategyHelper.ResetValues(ref double_1, ref leadOutRadius, ref double_3);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (double_1 != 0.0 && leadOutRadius != 0.0)
                {
                    double num2 = double_1 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, bool0: false);
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                    double double_4 = lineAngle + num2;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, double_4, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (!bool_0)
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
                double double_5 = shapeAngle + leadPoint.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    double_5 = shapeAngle + 180.0;
                    double_3 = num + extraOffsetDistance;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref double_3, ref leadOutRadius, ref double_1);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, double_3, double_5, bool0: true);
                leadPoint.LeadOutLength = double_3;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                if (!bool_0)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
            }
        }

        private static void PlaceMovedLeadInOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool bool_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadInAsArcSelected = leadPoint.IsLeadInAsArcSelected;
            double num = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double leadInAngle = leadPoint.LeadInAngle;
            double leadInLength = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num4 = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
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
                        leadInRadius = 3.0 * num4;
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
                        double double_1 = lineAngle - num5;
                        if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                        {
                            double_1 = lineAngle + num5;
                        }
                        leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, double_1, bool0: true);
                        leadPoint.LeadInArcCenterPoint = unitPoint;
                        if (!bool_0)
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
                    leadInLength = (2.0 * num4) + extraOffsetDistance;
                }
                else
                {
                    num8 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadInLength, num8, bool0: true);
                leadPoint.LeadInLength = leadInLength;
                leadPoint.LeadInAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                leadPoint.PreviousLeadInObjectAngle = leadPoint.LeadInAngle;
                if (!bool_0)
                {
                    leadPoint.LeadInLength = 0.0;
                    leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                }
            }
        }

        private static void PlaceMovedLeadOutOnLine(IDrawObject drawObject, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool bool_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
            bool isLeadOutAsArcSelected = leadPoint.IsLeadOutAsArcSelected;
            double double_1 = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double double_3 = leadPoint.LeadOutLength;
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
                    LeadStrategyHelper.ResetValues(ref double_1, ref leadOutRadius, ref double_3);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (double_1 != 0.0 && leadOutRadius != 0.0)
                {
                    double num2 = double_1 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadOutRadius, bool0: false);
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), leadOutRadius, bool0: false);
                    }
                    double lineAngle = LineHelper.LineAngle(unitPoint, leadPoint.LoPointOnShape);
                    double double_4 = lineAngle + num2;
                    if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                    {
                        double_4 = lineAngle - num2;
                    }
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, double_4, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (!bool_0)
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
                double double_5 = shapeAngle + leadPoint.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    double_5 = shapeAngle + 180.0;
                    double_3 = num + extraOffsetDistance;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref double_3, ref leadOutRadius, ref double_1);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, double_3, double_5, bool0: true);
                leadPoint.LeadOutLength = double_3;
                leadPoint.LeadOutAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, leadPoint.LeadOutPoint);
                if (!bool_0)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
            }
        }

        private static void PlaceLeadInOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool bool_0)
        {
            double double_1 = leadPoint.LeadInLength;
            double leadInRadius = leadPoint.LeadInRadius;
            double double_3 = leadPoint.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
            CloseShapeTool? closeShapeTool_ = leadPoint.OriginalDrawObject as CloseShapeTool;
            double num2 = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            bool isModified = leadPoint.IsModified;
            double leadOutRadius = 0.0;
            double double_5 = 0.0;
            double leadOutLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref double_1, ref double_3, ref leadOutRadius, ref double_5, ref leadOutLength);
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
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, curve))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num), leadPoint.LeadInRadius, bool0: false);
                    double double_7 = num - num3 + 180.0;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadInRadius, double_7, bool0: true);
                    leadPoint.LeadInArcCenterPoint = unitPoint;
                    if (bool_0)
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
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, curve))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    double double_8 = num + 90.0 - leadPoint.LeadInAngle;
                    leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadPoint.LiPointOnShape, leadPoint.LeadInLength, double_8, bool0: true);
                    if (bool_0)
                    {
                        leadPoint.LeadInLength = 0.0;
                        leadPoint.LeadInPoint = leadPoint.LiPointOnShape;
                        leadPoint.PreviousLeadInObjectAngle = LineHelper.LineAngle(leadPoint.LeadInPoint, leadPoint.LiPointOnShape);
                    }
                }
                return;
            }
            leadPoint.IsLeadInAsArcSelected = true;
            leadInRadius = 3.0 * num2;
            double_1 = (leadInRadius * 2.0 * 3.14 / 5.0) + extraOffsetDistance;
            if (double_1 != 0.0 && leadInRadius != 0.0)
            {
                num = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LiPointOnShape);
                IDrawObject originalSideObject = GetOriginalSideObject(curve, closeShapeTool_);
                double double_9 = -1.0;
                if (originalSideObject == curve)
                {
                    double_9 = BevelShapeHelper.GetBevelOffset(originalSideObject, leadPoint.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, (CurveTool)originalSideObject, double_9))
                    {
                        num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(closeShapeTool_, originalSideObject as ArcTool, double_9))
                {
                    num = LineHelper.LineAngle(leadPoint.LiPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num4 = double_1 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                UnitPoint leadInArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LiPointOnShape, ConversionHelper.DegressToRadians(num), leadInRadius, bool0: false);
                double leadInAngle = num - num4 + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadInAngle = num + num4 + 180.0;
                }
                leadPoint.LeadInPoint = CircleHelper.PointOnCircle(leadInArcCenterPoint, leadInRadius, leadInAngle, bool0: true);
                leadPoint.LeadInArcCenterPoint = leadInArcCenterPoint;
                leadPoint.LeadInLength = double_1;
                leadPoint.LeadInRadius = leadInRadius;
                leadPoint.LeadInAngle = leadInAngle;
                if (bool_0)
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

        private static void PlaceLeadOutOnCurve(CurveTool curve, LeadPoint leadPoint, Configuration configuration, double extraOffsetDistance, bool bool_0)
        {
            double double_1 = leadPoint.LeadOutLength;
            double leadOutRadius = leadPoint.LeadOutRadius;
            double double_3 = leadPoint.LeadOutLength;
            bool useManualLeadInLeadOutSettings = configuration.UseManualLeadInLeadOutSettings;
            double num = LeadFormulas.GetCuttingOffset(configuration, isOuterLead: true);
            double lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
            CloseShapeTool? closeShapeTool_ = leadPoint.OriginalDrawObject as CloseShapeTool;
            bool isModified = leadPoint.IsModified;
            double leadInRadius = 0.0;
            double double_5 = 0.0;
            double leadInLength = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint, ref leadInRadius, ref double_5, ref leadInLength, ref leadOutRadius, ref double_1, ref double_3);
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint.IsLeadOutAsArcSelected)
                {
                    if (configuration.IsLaserMachine)
                    {
                        LeadStrategyHelper.ResetValues(ref double_1, ref leadOutRadius, ref double_3);
                        LeadStrategyHelper.ResetLeadOut(leadPoint);
                    }
                    if (leadPoint.LeadOutLength == 0.0 && leadPoint.LeadOutRadius == 0.0)
                    {
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                        leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                        return;
                    }
                    double num3 = leadPoint.LeadOutLength / (Math.PI * 2.0 * leadPoint.LeadOutRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, curve))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadPoint.LeadOutRadius, bool0: false);
                    double double_7 = lineAngle + num3 + 180.0;
                    leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint.LeadOutRadius, double_7, bool0: true);
                    leadPoint.LeadOutArcCenterPoint = unitPoint;
                    if (bool_0)
                    {
                        leadPoint.LeadOutLength = 0.0;
                        leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    }
                    return;
                }
                if (configuration.IsLaserMachine)
                {
                    LeadStrategyHelper.ResetValues(ref double_3, ref leadOutRadius, ref double_1);
                    LeadStrategyHelper.ResetLeadOut(leadPoint);
                }
                if (leadPoint.LeadOutLength == 0.0)
                {
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                    leadPoint.LeadOutArcCenterPoint = leadPoint.LoPointOnShape;
                    return;
                }
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, curve))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double double_8 = lineAngle - 90.0 + leadPoint.LeadOutAngle;
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint.LoPointOnShape, leadPoint.LeadOutLength, double_8, bool0: true);
                if (bool_0)
                {
                    leadPoint.LeadOutLength = 0.0;
                    leadPoint.LeadOutPoint = leadPoint.LoPointOnShape;
                }
                return;
            }
            leadPoint.IsLeadOutAsArcSelected = true;
            leadOutRadius = 3.0 * num;
            double_1 = (1.5 * num) + extraOffsetDistance;
            if (configuration.IsLaserMachine)
            {
                LeadStrategyHelper.ResetValues(ref double_3, ref leadOutRadius, ref double_1);
                LeadStrategyHelper.ResetLeadOut(leadPoint);
            }
            if (double_1 != 0.0 && leadOutRadius != 0.0)
            {
                lineAngle = LineHelper.LineAngle(curve.CurveParam.CenterPoint, leadPoint.LoPointOnShape);
                IDrawObject originalSideObject = GetOriginalSideObject(curve, closeShapeTool_);
                double double_9 = -1.0;
                if (originalSideObject == curve)
                {
                    double_9 = BevelShapeHelper.GetBevelOffset(originalSideObject, leadPoint.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.EShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, (CurveTool)originalSideObject, double_9))
                    {
                        lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.EShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(closeShapeTool_, originalSideObject as ArcTool, double_9))
                {
                    lineAngle = LineHelper.LineAngle(leadPoint.LoPointOnShape, curve.CurveParam.CenterPoint);
                }
                double num4 = double_1 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                UnitPoint leadOutArcCenterPoint = HitUtil.LineEndpoint(leadPoint.LoPointOnShape, ConversionHelper.DegressToRadians(lineAngle), leadOutRadius, bool0: false);
                double leadOutAngle = lineAngle + num4 + 180.0;
                if (leadPoint.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.ERotationDirection.CCW)
                {
                    leadOutAngle = lineAngle - num4 + 180.0;
                }
                leadPoint.LeadOutPoint = CircleHelper.PointOnCircle(leadOutArcCenterPoint, leadOutRadius, leadOutAngle, bool0: true);
                leadPoint.LeadOutArcCenterPoint = leadOutArcCenterPoint;
                leadPoint.LeadOutLength = double_1;
                leadPoint.LeadOutRadius = leadOutRadius;
                leadPoint.LeadOutAngle = leadOutAngle;
                if (bool_0)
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

        private static void RemoveLoopsContaining(IDrawObject idrawObject_0, List<IDrawObject> drawObjects)
        {
            if (idrawObject_0 == null || drawObjects == null || idrawObject_0.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
            {
                return;
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(drawObjects);
            List<IDrawObject>? list = null;
            foreach (List<IDrawObject> item in loops)
            {
                if (item.Any(drawObject => drawObject == idrawObject_0))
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

        private bool TryPlaceContourLead(bool bool_0, NewLeadPointInput newLeadPointInput, LeadPoint leadPoint, List<IDrawObject>? drawObjects = null)
        {
            bool flag = false;
            List<CAMShapeTool> nestedShapes = newLeadPointInput.NestedShapesOrEmpty;
            bool flag2 = drawObjects != null && drawObjects.Count > 0;
            leadPoint.IsOuterLead = false;
            leadPoint.IsLiloPointOnShapeDifferent = flag2;
            flag = flag2
                ? MicroJointLeadPoint.TryApplyLead(bool_0: true, bool_1: false, newLeadPointInput, this, newLeadPointInput.OriginalSideCloseShape)
                : (!newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings) ? LeadStrategyHelper.GetInnerCloseShapeLeadPoint(newLeadPointInput.BevelType, leadPoint, nestedShapes, newLeadPointInput.Configuration, newLeadPointInput.WarnIntersectionAction, newLeadPointInput.IsAllowedToValidate, newLeadPointInput.CanUseAlternativeLeadSettings) : ManualLeadStrategyHelper.GetInnerCloseShapeLeadPoint(leadPoint, nestedShapes, newLeadPointInput.IsAllowedToValidate, newLeadPointInput.CanUseAlternativeLeadSettings, newLeadPointInput.WarnIntersectionAction);
            if (flag && !bool_0)
            {
                leadPoint.LeadInLength = 0.0;
                leadPoint.LeadOutLength = 0.0;
                if (flag2)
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
            bool bool_ = false;
            bool bool_2 = false;
            bool flag = LeadStrategyHelper.TryPlaceCommonCutInnerLeads(newLeadPointInput.BevelType, list, 0, closeShape, closeShapeTool, nestedShapes, newLeadPointInput.Configuration, ref leadPoint, ref bool_, ref bool_2);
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
            bool bool_ = false;
            bool flag = LeadStrategyHelper.TryPlaceAlternativeCommonCutInnerLeads(newLeadPointInput.BevelType, list, 0, closeShape, closeShapeTool, nestedShapes, newLeadPointInput.Configuration, ref leadPoint, ref bool_, newLeadPointInput.CanUseAlternativeLeadSettings);
            leadPoint.IsOuterLead = false;
            return flag;
        }

    }
}
