using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract]
    public sealed class AutoOrderedCommonCutLeadPoint : LeadPoint
    {
        [ProtoMember(1)]
        private bool mIsSliceCut;

        [ProtoMember(2, AsReference = true)]
        public CloseShapeTool OriginalSideCloseShape { get; set; }

        [ProtoMember(3)]
        public UnitPoint OriginalLiPointOnShape { get; set; }

        [ProtoMember(4)]
        public UnitPoint OriginalLoPointOnShape { get; set; }

        public bool IsSliceCut
        {
            get
            {
                return mIsSliceCut;
            }
            set
            {
                mIsSliceCut = value;
            }
        }

        public AutoOrderedCommonCutLeadPoint()
        {
            CuttingDirection = CommonEnums.eRotationDirection.CW;
        }

        public AutoOrderedCommonCutLeadPoint(AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0)
            : base(autoOrderedCommonCutLeadPoint_0)
        {
            CuttingDirection = CommonEnums.eRotationDirection.CW;
        }

        internal AutoOrderedCommonCutLeadPoint(bool bool_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, List<IDrawObject> list_0 = null)
            : base(newLeadPointInput_0.GetLeadSettings(), idrawObject_0 is CloseShapeTool && !(idrawObject_0 as CloseShapeTool).IsOuterShape)
        {
            mIsSliceCut = bool_0;
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            bool bool_1 = false;
            IsOuterLead = true;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW;
            LeadCuttingDirection.SetDirection(CuttingDirection);
            OperationMode = CommonEnums.eOperationMode.OpenShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.OriginalSideCloseShape);
            double double_ = Class208.smethod_6(newLeadPointInput_0.Configuration, bool_0: true);
            if (closeShapeTool.IsOuterShape)
            {
                if (!method_9(bool_0, this, double_, list_0))
                {
                    throw new LeadPointFailedException();
                }
            }
            else if (!method_27(bool_0, newLeadPointInput_0, this, list_0))
            {
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            Tuple<bool, bool> tuple = LeadHelper.smethod_118(autoOrderedCommonCutCloseShapeLeadPoint_0, this, newLeadPointInput_0.NestedShapes, ref bool_1);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!bool_1 || newLeadPointInput_0.WarnIntersectionAction == null)
                {
                    throw new LeadPointFailedException();
                }
                newLeadPointInput_0.WarnIntersectionAction();
                if (!Class206.bool_3)
                {
                    throw new LeadPointFailedException();
                }
            }
            method_6(newLeadPointInput_0);
        }

        internal AutoOrderedCommonCutLeadPoint(bool bool_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0)
        {
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            bool bool_1 = false;
            IsOuterLead = true;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW;
            OperationMode = CommonEnums.eOperationMode.OpenShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.OriginalSideCloseShape);
            double double_ = Class208.smethod_6(newLeadPointInput_0.Configuration, bool_0: true);
            if (closeShapeTool.IsOuterShape)
            {
                if (!method_9(bool_0, this, double_))
                {
                    throw new LeadPointFailedException();
                }
            }
            else if (!method_27(bool_0, newLeadPointInput_0, this))
            {
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            Tuple<bool, bool> tuple = LeadHelper.smethod_118(autoOrderedCommonCutCloseShapeLeadPoint_0, this, newLeadPointInput_0.NestedShapes, ref bool_1);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!bool_1 || newLeadPointInput_0.WarnIntersectionAction == null)
                {
                    throw new LeadPointFailedException();
                }
                newLeadPointInput_0.WarnIntersectionAction();
                if (!Class206.bool_3)
                {
                    throw new LeadPointFailedException();
                }
            }
            method_6(newLeadPointInput_0);
        }

        internal AutoOrderedCommonCutLeadPoint(CamCanvas wpfcamCanvas_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0, List<IDrawObject> list_0 = null)
            : base(newLeadPointInput_0.GetLeadSettings(), idrawObject_0 is CloseShapeTool && !(idrawObject_0 as CloseShapeTool).IsOuterShape)
        {
            mIsSliceCut = true;
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            bool bool_ = false;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW;
            OperationMode = CommonEnums.eOperationMode.OpenShape;
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.OriginalSideCloseShape);
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId(), bool_0: true);
            ShapeHelper.ConnectShapes(ref list_1);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
            if (closeShapeTool.IsOuterShape)
            {
                if (direction == CommonEnums.eArc3PDirection.kCCW)
                {
                    ShapeHelper.ReverseShapes(ref list_1);
                }
            }
            else if (direction == CommonEnums.eArc3PDirection.kCW)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            IDrawObject drawObject = null;
            UnitPoint unitPoint = UnitPoint.Empty;
            foreach (IDrawObject item in list_1)
            {
                switch (item.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        if ((item as CurveTool).PointInObject(wpfcamCanvas_0, unitPoint_0))
                        {
                            drawObject = item;
                            _ = item.ShapeParam.Points[0];
                            _ = item.ShapeParam.Points[1];
                            CurveTool curveTool = item as CurveTool;
                            unitPoint = CircleHelper.NearestPointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, unitPoint_0, 0.0001);
                        }
                        break;
                    case CommonEnums.eShape.Line:
                        if ((item as LineTool).PointInObject(wpfcamCanvas_0, unitPoint_0))
                        {
                            drawObject = item;
                            UnitPoint unitPoint_1 = item.ShapeParam.Points[0];
                            UnitPoint unitPoint_2 = item.ShapeParam.Points[1];
                            unitPoint = LineHelper.NearestPointOnLineShortExtended(ref unitPoint_1, ref unitPoint_2, ref unitPoint_0, bool_0: false);
                        }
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
                List<IDrawObject> list = new();
                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                {
                    LineTool lineTool = drawObject as LineTool;
                    if (!lineTool.LineParam.StartPoint.EqualsInPrecision4(unitPoint) && !lineTool.LineParam.EndPoint.EqualsInPrecision4(unitPoint))
                    {
                        flag = true;
                        IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool.LineParam.StartPoint, unitPoint));
                        drawObject2.OperationMode.Mode = drawObject.OperationMode.Mode;
                        list.Add(drawObject2);
                        IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, lineTool.LineParam.EndPoint));
                        drawObject3.OperationMode.Mode = drawObject.OperationMode.Mode;
                        list.Add(drawObject3);
                    }
                    else if (!(flag3 = lineTool.LineParam.StartPoint.EqualsInPrecision4(unitPoint)))
                    {
                        flag4 = lineTool.LineParam.EndPoint.EqualsInPrecision4(unitPoint);
                    }
                }
                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    CurveTool curveTool2 = drawObject as CurveTool;
                    if (!curveTool2.CurveParam.StartPoint.EqualsInPrecision4(unitPoint) && !curveTool2.CurveParam.EndPoint.EqualsInPrecision4(unitPoint))
                    {
                        flag = true;
                        CurveParameter shapeParam = new(curveTool2.CurveParam.CenterPoint, curveTool2.CurveParam.Radius, curveTool2.CurveParam.StartPoint, unitPoint, curveTool2.CurveParam.Direction);
                        IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam);
                        drawObject4.OperationMode.Mode = drawObject.OperationMode.Mode;
                        list.Add(drawObject4);
                        CurveParameter shapeParam2 = new(curveTool2.CurveParam.CenterPoint, curveTool2.CurveParam.Radius, unitPoint, curveTool2.CurveParam.EndPoint, curveTool2.CurveParam.Direction);
                        IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2);
                        drawObject5.OperationMode.Mode = drawObject.OperationMode.Mode;
                        list.Add(drawObject5);
                    }
                    else if (!(flag3 = curveTool2.CurveParam.StartPoint.EqualsInPrecision4(unitPoint)))
                    {
                        flag4 = curveTool2.CurveParam.EndPoint.EqualsInPrecision4(unitPoint);
                    }
                }
                bool flag2 = flag3 || flag4;
                int num = list_1.IndexOf(drawObject);
                if (num < 0)
                {
                    throw new LeadPointFailedException();
                }
                List<IDrawObject> list2 = new();
                if (flag)
                {
                    list2.Add(list.Last());
                    if (num != list_1.Count - 1)
                    {
                        list2.AddRange(list_1.Skip(num + 1));
                    }
                    if (num > 0)
                    {
                        list2.AddRange(list_1.Take(num));
                    }
                    list2.Add(list.First());
                }
                else
                {
                    if (flag4)
                    {
                        num = ShapeHelper.GetNextIndex(num, list_1.Count);
                        drawObject = list_1[num];
                    }
                    list2.Add(drawObject);
                    if (num != list_1.Count - 1)
                    {
                        list2.AddRange(list_1.Skip(num + 1));
                    }
                    if (num > 0)
                    {
                        list2.AddRange(list_1.Take(num));
                    }
                }
                DrawObjects = list2;
                double double_ = Class208.smethod_6(newLeadPointInput_0.Configuration, bool_0: true);
                if (closeShapeTool.IsOuterShape)
                {
                    IsOuterLead = true;
                    if (!method_12(bool_0: true, flag2, this, double_, list_0))
                    {
                        throw new LeadPointFailedException();
                    }
                }
                else
                {
                    IsOuterLead = false;
                    if (flag2 && !newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        if (!method_28(newLeadPointInput_0, this))
                        {
                            throw new LeadPointFailedException();
                        }
                    }
                    else if (!method_29(newLeadPointInput_0, this))
                    {
                        throw new LeadPointFailedException();
                    }
                }
                SetLeadObject();
                Tuple<bool, bool> tuple = LeadHelper.smethod_118(autoOrderedCommonCutCloseShapeLeadPoint_0, this, newLeadPointInput_0.NestedShapes, ref bool_);
                if (!tuple.Item1 || !tuple.Item2)
                {
                    if (!bool_ || newLeadPointInput_0.WarnIntersectionAction == null)
                    {
                        throw new LeadPointFailedException();
                    }
                    newLeadPointInput_0.WarnIntersectionAction();
                    if (!Class206.bool_3)
                    {
                        throw new LeadPointFailedException();
                    }
                }
                method_6(newLeadPointInput_0);
                IsModified = true;
                return;
            }
            throw new LeadPointFailedException();
        }

        internal AutoOrderedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0 = true)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            CuttingDirection = CommonEnums.eRotationDirection.CW;
            OperationMode = CommonEnums.eOperationMode.OpenShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.Select((IDrawObject drawObject) => drawObject.Clone()).ToList();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            UnitPoint[] polylinePoints = closeShapeTool.GetPolylinePoints(isAllPoints: true);
            if (!smethod_24(this, Class208.smethod_1(newLeadPointInput_0.Configuration, bool_0: true)))
            {
                throw new LeadPointFailedException();
            }
            method_6(newLeadPointInput_0);
        }

        internal AutoOrderedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, List<IDrawObject> list_0 = null)
            : base(newLeadPointInput_0.GetLeadSettings(), idrawObject_0 is CloseShapeTool && !(idrawObject_0 as CloseShapeTool).IsOuterShape)
        {
            mIsSliceCut = bool_0;
            IsLiloPointOnShapeDifferent = true;
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            CAMShapeTool targetCamShape = newLeadPointInput_0.TargetCamShape;
            bool bool_1 = false;
            IsOuterLead = true;
            CuttingDirection = closeShapeTool.IsOuterShape ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW;
            OperationMode = CommonEnums.eOperationMode.OpenShape;
            DrawObjects = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
            CamShape = targetCamShape;
            OriginalDrawObject = idrawObject_0;
            OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(newLeadPointInput_0.OriginalSideCloseShape);
            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = leadPoint_0 as AutoOrderedCommonCutLeadPoint;
            if (leadPoint_0 != null && leadPoint_0.IsModified)
            {
                CopyValuesFromLeadPoint(leadPoint_0);
            }
            double double_ = Class208.smethod_6(newLeadPointInput_0.Configuration, bool_0: true);
            SetManualCuttingDirectionSettings(newLeadPointInput_0);
            LeadCuttingDirection.SetDirection((LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? CommonEnums.eRotationDirection.CW : CommonEnums.eRotationDirection.CCW);
            IDrawObject idrawObject_1 = DrawObjects.First();
            IDrawObject idrawObject_2 = DrawObjects.Last();
            bool flag = method_5(idrawObject_1, idrawObject_2, autoOrderedCommonCutLeadPoint);
            if (leadPoint_0.IsModified && closeShapeTool.OperationMode.Mode.Equals(CommonEnums.eOperationMode.OpenShape) && !flag)
            {
                GetMovedSlicedCommonCutLeadPoint(newLeadPointInput_0, autoOrderedCommonCutLeadPoint, list_0);
            }
            else if (closeShapeTool.IsOuterShape)
            {
                if (!method_10(bool_0, this, double_, list_0))
                {
                    LeadCuttingDirection = newLeadPointInput_0.LeadObjectCuttingDirection;
                    throw new LeadPointFailedException();
                }
            }
            else if (!method_27(bool_0, newLeadPointInput_0, this, list_0))
            {
                LeadCuttingDirection = newLeadPointInput_0.LeadObjectCuttingDirection;
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            Tuple<bool, bool> tuple = LeadHelper.smethod_118(autoOrderedCommonCutCloseShapeLeadPoint_0, this, newLeadPointInput_0.NestedShapes, ref bool_1);
            if (!tuple.Item1 || !tuple.Item2)
            {
                if (!bool_1 || newLeadPointInput_0.WarnIntersectionAction == null)
                {
                    throw new LeadPointFailedException();
                }
                newLeadPointInput_0.WarnIntersectionAction();
                if (!Class206.bool_3)
                {
                    throw new LeadPointFailedException();
                }
            }
            method_6(newLeadPointInput_0);
        }

        private bool method_5(IDrawObject idrawObject_0, IDrawObject idrawObject_1, AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint_0)
        {
            bool flag = false;
            bool result = false;
            UnitPoint originalLiPointOnShape = autoOrderedCommonCutLeadPoint_0.OriginalLiPointOnShape;
            if (idrawObject_0 is LineTool)
            {
                LineTool lineTool = idrawObject_0 as LineTool;
                if ((lineTool.LineParam.StartPoint.EqualsInPrecision4(originalLiPointOnShape) || lineTool.LineParam.EndPoint.EqualsInPrecision4(originalLiPointOnShape)) && !(flag = lineTool.LineParam.StartPoint.EqualsInPrecision4(originalLiPointOnShape)))
                {
                    result = lineTool.LineParam.EndPoint.EqualsInPrecision4(originalLiPointOnShape);
                }
            }
            else if (idrawObject_1 is CurveTool)
            {
                CurveTool curveTool = idrawObject_1 as CurveTool;
                if (!curveTool.CurveParam.StartPoint.EqualsInPrecision4(originalLiPointOnShape) && !curveTool.CurveParam.EndPoint.EqualsInPrecision4(originalLiPointOnShape) && !(flag = curveTool.CurveParam.StartPoint.EqualsInPrecision4(originalLiPointOnShape)))
                {
                    result = curveTool.CurveParam.EndPoint.EqualsInPrecision4(originalLiPointOnShape);
                }
            }
            if (!flag)
            {
                return result;
            }
            return true;
        }

        private void method_6(NewLeadPointInput newLeadPointInput_0)
        {
            if (LeadHelper.smethod_108(this))
            {
                LeadHelper.smethod_109(this, Class208.smethod_1(newLeadPointInput_0.Configuration, bool_0: true));
            }
        }

        public void GetMovedSlicedCommonCutLeadPoint(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, List<IDrawObject> list_0 = null)
        {
            CloseShapeTool closeShapeTool = newLeadPointInput_0.TargetShape as CloseShapeTool;
            double double_ = Class208.smethod_6(newLeadPointInput_0.Configuration, bool_0: true);
            DrawObjects = leadPoint_0.DrawObjects.CloneWithSameId();
            if (closeShapeTool.IsOuterShape)
            {
                IsOuterLead = true;
                if (!method_11(bool_0: true, bool_1: false, this, list_0))
                {
                    throw new LeadPointFailedException();
                }
            }
        }

        private static bool smethod_24(LeadPoint leadPoint_0, double double_0)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            IDrawObject idrawObject_ = list_.First();
            IDrawObject idrawObject_2 = list_.Last();
            smethod_25(idrawObject_, list_);
            smethod_25(idrawObject_2, list_);
            leadPoint_0.DrawObjects = list_;
            if (!CommonCutHelper.GetTrimmedShapes(bool_0: true, double_0, leadPoint_0.DrawObjects))
            {
                return false;
            }
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.Last();
            switch (drawObject.ObjectType)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint_0.LiPointOnShape = lineParameter.StartPoint;
                        leadPoint_0.LeadInPoint = lineParameter.StartPoint;
                        leadPoint_0.LeadOutPoint = drawObject2.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint_0.LoPointOnShape = leadPoint_0.LeadOutPoint;
                        return true;
                    }
                case CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = (CurveTool)drawObject;
                        leadPoint_0.LiPointOnShape = curveTool.CurveParam.StartPoint;
                        leadPoint_0.LeadInPoint = curveTool.CurveParam.StartPoint;
                        leadPoint_0.LeadOutPoint = drawObject2.GetPolylinePoints(isAllPoints: false).Last();
                        leadPoint_0.LoPointOnShape = leadPoint_0.LeadOutPoint;
                        return true;
                    }
                case CommonEnums.eShape.Circle:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        leadPoint_0.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, 0.0, bool_0: true);
                        leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                        leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                        return true;
                    }
            }
        }

        private bool method_8(bool bool_0, IDrawObject idrawObject_0, List<IDrawObject> list_0)
        {
            if (idrawObject_0 != null && list_0 != null && list_0.Count != 0)
            {
                double double_ = 0.01;
                UnitPoint unitPoint_ = bool_0 ? ShapeHelper.GetStartPoint(idrawObject_0) : ShapeHelper.GetEndPoint(idrawObject_0);
                int num = 0;
                while (true)
                {
                    if (num < list_0.Count)
                    {
                        IDrawObject drawObject = list_0[num];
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

        private bool method_9(bool bool_0, LeadPoint leadPoint_0, double double_0, List<IDrawObject> list_0 = null)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, bool_0: true);
            ShapeHelper.ConnectShapes(ref list_1);
            IDrawObject idrawObject_ = list_1.First();
            IDrawObject idrawObject_2 = list_1.Last();
            smethod_25(idrawObject_, list_1);
            smethod_25(idrawObject_2, list_1);
            leadPoint_0.DrawObjects = list_1;
            bool flag = method_8(bool_0: true, leadPoint_0.DrawObjects.FirstOrDefault(), list_0);
            bool flag2 = method_8(bool_0: false, leadPoint_0.DrawObjects.LastOrDefault(), list_0);
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint_0.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint_0.DrawObjects.LastOrDefault());
            if (!flag && !CommonCutHelper.GetTrimmedShapes(bool_0: true, double_0, leadPoint_0.DrawObjects))
            {
                return false;
            }
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool bool_1 = drawObject.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider && flag;
            bool bool_2 = drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider && flag2;
            if (!method_13(BevelCuttingType.Side, drawObject, leadPoint_0, configuration, bool_0, flag, bool_1))
            {
                return false;
            }
            if (!method_16(BevelCuttingType.Side, drawObject2, leadPoint_0, configuration, bool_0, flag2, bool_2))
            {
                return false;
            }
            return true;
        }

        private bool method_10(bool bool_0, LeadPoint leadPoint_0, double double_0, List<IDrawObject> list_0 = null)
        {
            List<IDrawObject> list_1 = leadPoint_0.DrawObjects.CloneWithSameId();
            List<IDrawObject> list_2 = ShapeHelper.ConvertShapesToLinesAndCurves(list_1, bool_0: true);
            ShapeHelper.ConnectShapes(ref list_2);
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_2);
            }
            IDrawObject drawObject = list_2.First();
            IDrawObject drawObject2 = list_2.Last();
            smethod_25(drawObject, list_2);
            smethod_25(drawObject2, list_2);
            bool flag = method_8(bool_0: true, drawObject, list_0);
            bool flag2 = method_8(bool_0: false, drawObject2, list_0);
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(drawObject);
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(drawObject2);
            if (!flag && !CommonCutHelper.GetTrimmedShapes(bool_0: true, double_0, list_2))
            {
                return false;
            }
            IDrawObject drawObject3 = drawObject;
            IDrawObject drawObject4 = drawObject2;
            Configuration configuration = Configuration.GetConfiguration();
            bool bool_1 = drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider && flag;
            bool bool_2 = drawObject4.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider && flag2;
            if (!method_13(BevelCuttingType.Side, drawObject3, leadPoint_0, configuration, bool_0, flag, bool_1))
            {
                return false;
            }
            if (!method_16(BevelCuttingType.Side, drawObject4, leadPoint_0, configuration, bool_0, flag2, bool_2))
            {
                return false;
            }
            return true;
        }

        private bool method_11(bool bool_0, bool bool_1, LeadPoint leadPoint_0, List<IDrawObject> list_0 = null)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, bool_0: true);
            ShapeHelper.ConnectShapes(ref list_1);
            ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
            if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != leadPoint_0.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            IDrawObject idrawObject_ = list_1.First();
            IDrawObject idrawObject_2 = list_1.Last();
            smethod_25(idrawObject_, list_1);
            smethod_25(idrawObject_2, list_1);
            leadPoint_0.DrawObjects = list_1;
            bool flag = false;
            bool flag2 = false;
            if (bool_0)
            {
                flag = method_8(bool_0: true, leadPoint_0.DrawObjects.FirstOrDefault(), list_0);
                flag2 = method_8(bool_0: false, leadPoint_0.DrawObjects.LastOrDefault(), list_0);
            }
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint_0.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint_0.DrawObjects.LastOrDefault());
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool bool_2 = drawObject.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider && flag;
            bool bool_3 = drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider && flag2;
            if (bool_1)
            {
                if (!method_13(BevelCuttingType.Side, drawObject, leadPoint_0, configuration, bool_0, flag, bool_2))
                {
                    return false;
                }
                if (!method_16(BevelCuttingType.Side, drawObject2, leadPoint_0, configuration, bool_0, flag2, bool_3))
                {
                    return false;
                }
            }
            else
            {
                if (!method_15(BevelCuttingType.Side, drawObject, leadPoint_0, configuration, bool_0, flag))
                {
                    return false;
                }
                if (!method_18(BevelCuttingType.Side, drawObject2, leadPoint_0, configuration, bool_0, flag2))
                {
                    return false;
                }
            }
            return true;
        }

        private bool method_12(bool bool_0, bool bool_1, LeadPoint leadPoint_0, double double_0, List<IDrawObject> list_0 = null)
        {
            List<IDrawObject> drawObjects = leadPoint_0.DrawObjects;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects, bool_0: true);
            ShapeHelper.ConnectShapes(ref list_1);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            IDrawObject idrawObject_ = list_1.First();
            IDrawObject idrawObject_2 = list_1.Last();
            smethod_25(idrawObject_, list_1);
            smethod_25(idrawObject_2, list_1);
            leadPoint_0.DrawObjects = list_1;
            bool flag = false;
            bool flag2 = false;
            if (bool_0)
            {
                flag = method_8(bool_0: true, leadPoint_0.DrawObjects.FirstOrDefault(), list_0);
                flag2 = method_8(bool_0: false, leadPoint_0.DrawObjects.LastOrDefault(), list_0);
            }
            OriginalLiPointOnShape = ShapeHelper.GetStartPoint(leadPoint_0.DrawObjects.FirstOrDefault());
            OriginalLoPointOnShape = ShapeHelper.GetEndPoint(leadPoint_0.DrawObjects.LastOrDefault());
            if (!CommonCutHelper.GetTrimmedShapes(bool_0: true, double_0, leadPoint_0.DrawObjects))
            {
                return false;
            }
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            IDrawObject drawObject2 = leadPoint_0.DrawObjects.Last();
            Configuration configuration = Configuration.GetConfiguration();
            bool bool_2 = drawObject.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider && flag;
            bool bool_3 = drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.CommonCutConsider && flag2;
            if (bool_1)
            {
                if (!method_13(BevelCuttingType.Side, drawObject, leadPoint_0, configuration, bool_0, flag, bool_2))
                {
                    return false;
                }
                if (!method_16(BevelCuttingType.Side, drawObject2, leadPoint_0, configuration, bool_0, flag2, bool_3))
                {
                    return false;
                }
            }
            else
            {
                if (!method_14(BevelCuttingType.Side, drawObject, leadPoint_0, configuration, bool_0, flag))
                {
                    return false;
                }
                if (!method_17(BevelCuttingType.Side, drawObject2, leadPoint_0, configuration, bool_0, flag2))
                {
                    return false;
                }
            }
            return true;
        }

        private bool method_13(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, bool bool_0, bool bool_1, bool bool_2)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = ShapeHelper.GetStartPoint(idrawObject_0);
            bool bool_3 = false;
            if (bool_2 || (!bool_0 && !bool_1))
            {
                bool_3 = true;
            }
            if (idrawObject_0 is LineTool)
            {
                method_19(idrawObject_0 as LineTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_3, bool_1);
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                method_25(idrawObject_0 as CurveTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_3);
            }
            return true;
        }

        private bool method_14(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, bool bool_0, bool bool_1)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = ShapeHelper.GetStartPoint(idrawObject_0);
            if (bool_0 && bool_1)
            {
                bool_0 = false;
            }
            if (idrawObject_0 is LineTool)
            {
                method_21(idrawObject_0 as LineTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_0);
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                method_25(idrawObject_0 as CurveTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_0);
            }
            return true;
        }

        private bool method_15(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, bool bool_0, bool bool_1)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LiPointOnShape = ShapeHelper.GetStartPoint(idrawObject_0);
            if (bool_0 && bool_1)
            {
                bool_0 = false;
            }
            if (idrawObject_0 is LineTool)
            {
                method_23(idrawObject_0 as LineTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_0);
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                method_25(idrawObject_0 as CurveTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_0);
            }
            return true;
        }

        private bool method_16(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, bool bool_0, bool bool_1, bool bool_2)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = ShapeHelper.GetEndPoint(idrawObject_0);
            bool bool_3 = false;
            if (bool_2 || (!bool_0 && !bool_1))
            {
                bool_3 = true;
            }
            if (idrawObject_0 is LineTool)
            {
                method_20(idrawObject_0 as LineTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_3, bool_1);
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                method_26(idrawObject_0 as CurveTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_3);
            }
            return true;
        }

        private bool method_17(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, bool bool_0, bool bool_1)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = ShapeHelper.GetEndPoint(idrawObject_0);
            if (bool_0 && bool_1)
            {
                bool_0 = false;
            }
            if (idrawObject_0 is LineTool)
            {
                method_22(idrawObject_0 as LineTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_0);
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                method_26(idrawObject_0 as CurveTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_0);
            }
            return true;
        }

        private bool method_18(BevelCuttingType bevelCuttingType_0, IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, bool bool_0, bool bool_1)
        {
            double extraOffsetDistance = LeadStrategyHelper.GetExtraOffsetDistance(idrawObject_0, bevelCuttingType_0);
            leadPoint_0.LoPointOnShape = ShapeHelper.GetEndPoint(idrawObject_0);
            if (bool_0 && bool_1)
            {
                bool_0 = false;
            }
            if (idrawObject_0 is LineTool)
            {
                method_24(idrawObject_0 as LineTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_0);
            }
            else
            {
                if (!(idrawObject_0 is CurveTool))
                {
                    throw new NotImplementedException();
                }
                method_26(idrawObject_0 as CurveTool, leadPoint_0, configuration_0, extraOffsetDistance, bool_0);
            }
            return true;
        }

        private void method_19(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, double double_0, bool bool_0, bool bool_1)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            double double_1 = leadPoint_0.LeadInLength;
            double double_2 = leadPoint_0.LeadInRadius;
            double leadInAngle = leadPoint_0.LeadInAngle;
            double double_3 = leadPoint_0.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = Class208.smethod_1(configuration_0, bool_0: true);
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_2, ref double_1, ref double_3, ref double_4, ref double_5, ref double_6);
            }
            if (!useManualLeadInLeadOutSettings)
            {
                leadPoint_0.IsLeadInAsArcSelected = false;
                isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (double_1 != 0.0 && double_2 != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        double_2 = 3.0 * num;
                        double_1 = double_2 * 2.0 * 3.14 / 5.0 + double_0;
                    }
                    double num2 = double_1 / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool_0: false);
                    double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                    if (double_1 != 0.0 && double_2 != 0.0)
                    {
                        double double_7 = num3 - num2;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_7, bool_0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                        if (bool_0)
                        {
                            leadPoint_0.LeadInLength = 0.0;
                            leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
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
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
            }
            else
            {
                double num4 = shapeAngle;
                double num5;
                if (!useManualLeadInLeadOutSettings)
                {
                    int num6 = bool_1 ? 90 : 180;
                    num5 = (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CCW) ? (num4 + num6) : (num4 - num6);
                    double_3 = (!isModified) ? (2.0 * num + double_0) : double_3;
                }
                else
                {
                    num5 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, double_3, num5, bool_0: true);
                leadPoint_0.LeadInLength = double_3;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                leadPoint_0.PreviousLeadInObjectAngle = leadPoint_0.LeadInAngle;
                if (bool_0)
                {
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                }
            }
        }

        private void method_20(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, double double_0, bool bool_0, bool bool_1)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            double double_1 = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            double num = Class208.smethod_1(configuration_0, bool_0: true);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings))
            {
                leadPoint_0.IsLeadOutAsArcSelected = false;
                isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            }
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_4, ref double_5, ref double_6, ref double_2, ref double_1, ref double_3);
            }
            if (isLeadOutAsArcSelected)
            {
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.smethod_73(ref double_1, ref double_2, ref double_3);
                    LeadStrategyHelper.smethod_70(leadPoint_0);
                }
                if (double_1 != 0.0 && double_2 != 0.0)
                {
                    double num2 = double_1 / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool_0: false);
                    double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
                    double double_7 = num3 + num2;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_7, bool_0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                    if (bool_0)
                    {
                        leadPoint_0.LeadOutLength = 0.0;
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    }
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
            }
            else
            {
                double num4 = shapeAngle + leadPoint_0.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    int num5 = bool_1 ? 90 : 0;
                    num4 = (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CCW) ? (shapeAngle + num5) : (shapeAngle - num5);
                    double_3 = (!isModified) ? (num + double_0) : double_3;
                }
                else
                {
                    num4 = shapeAngle - num4;
                }
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.smethod_73(ref double_3, ref double_2, ref double_1);
                    LeadStrategyHelper.smethod_70(leadPoint_0);
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, num4, bool_0: true);
                leadPoint_0.LeadOutLength = double_3;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
                if (bool_0)
                {
                    leadPoint_0.LeadOutLength = 0.0;
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                }
            }
        }

        private void method_21(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, double double_0, bool bool_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            double num = leadPoint_0.LeadInLength;
            double num2 = leadPoint_0.LeadInRadius;
            double leadInAngle = leadPoint_0.LeadInAngle;
            double num3 = leadPoint_0.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num4 = Class208.smethod_1(configuration_0, bool_0: true);
            if (!useManualLeadInLeadOutSettings)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && num2 != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        num2 = 3.0 * num4;
                        num = num2 * 2.0 * 3.14 / 5.0 + double_0;
                    }
                    double num5 = num / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool_0: false);
                    double num6 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                    if (num != 0.0 && num2 != 0.0)
                    {
                        double double_1 = num6 - num5;
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_1, bool_0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                        if (!bool_0)
                        {
                            leadPoint_0.LeadInLength = 0.0;
                            leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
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
                    num3 = 2.0 * num4 + double_0;
                }
                else
                {
                    num8 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num3, num8, bool_0: true);
                leadPoint_0.LeadInLength = num3;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                leadPoint_0.PreviousLeadInObjectAngle = leadPoint_0.LeadInAngle;
                if (!bool_0)
                {
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                }
            }
        }

        private void method_22(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, double double_0, bool bool_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            double double_1 = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            double num = Class208.smethod_1(configuration_0, bool_0: true);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings))
            {
                leadPoint_0.IsLeadOutAsArcSelected = true;
                isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            }
            if (isLeadOutAsArcSelected)
            {
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.smethod_73(ref double_1, ref double_2, ref double_3);
                    LeadStrategyHelper.smethod_70(leadPoint_0);
                }
                if (double_1 != 0.0 && double_2 != 0.0)
                {
                    double num2 = double_1 / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool_0: false);
                    double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
                    double double_4 = num3 + num2;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_4, bool_0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                    if (!bool_0)
                    {
                        leadPoint_0.LeadOutLength = 0.0;
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    }
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
            }
            else
            {
                double double_5 = shapeAngle + leadPoint_0.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    double_5 = shapeAngle + 180.0;
                    double_3 = num + double_0;
                }
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.smethod_73(ref double_3, ref double_2, ref double_1);
                    LeadStrategyHelper.smethod_70(leadPoint_0);
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, double_5, bool_0: true);
                leadPoint_0.LeadOutLength = double_3;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
                if (!bool_0)
                {
                    leadPoint_0.LeadOutLength = 0.0;
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                }
            }
        }

        private void method_23(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, double double_0, bool bool_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            double num = leadPoint_0.LeadInLength;
            double num2 = leadPoint_0.LeadInRadius;
            double leadInAngle = leadPoint_0.LeadInAngle;
            double num3 = leadPoint_0.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num4 = Class208.smethod_1(configuration_0, bool_0: true);
            if (!useManualLeadInLeadOutSettings)
            {
                leadPoint_0.IsLeadInAsArcSelected = true;
                isLeadInAsArcSelected = leadPoint_0.IsLeadInAsArcSelected;
            }
            if (isLeadInAsArcSelected)
            {
                if (num != 0.0 && num2 != 0.0)
                {
                    if (!useManualLeadInLeadOutSettings)
                    {
                        num2 = 3.0 * num4;
                        num = num2 * 2.0 * 3.14 / 5.0 + double_0;
                    }
                    double num5 = num / (Math.PI * 2.0 * num2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num2, bool_0: false);
                    if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), num2, bool_0: false);
                    }
                    double num6 = LineHelper.LineAngle(unitPoint, leadPoint_0.LiPointOnShape);
                    if (num != 0.0 && num2 != 0.0)
                    {
                        double double_1 = num6 - num5;
                        if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                        {
                            double_1 = num6 + num5;
                        }
                        leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, double_1, bool_0: true);
                        leadPoint_0.LeadInArcCenterPoint = unitPoint;
                        if (!bool_0)
                        {
                            leadPoint_0.LeadInLength = 0.0;
                            leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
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
                    num3 = 2.0 * num4 + double_0;
                }
                else
                {
                    num8 = shapeAngle + 180.0 - leadInAngle;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, num3, num8, bool_0: true);
                leadPoint_0.LeadInLength = num3;
                leadPoint_0.LeadInAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                leadPoint_0.PreviousLeadInObjectAngle = leadPoint_0.LeadInAngle;
                if (!bool_0)
                {
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                }
            }
        }

        private void method_24(IDrawObject idrawObject_0, LeadPoint leadPoint_0, Configuration configuration_0, double double_0, bool bool_0)
        {
            double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_0);
            bool isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            double double_1 = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            double num = Class208.smethod_1(configuration_0, bool_0: true);
            bool useManualLeadInLeadOutSettings;
            if (!(useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings))
            {
                leadPoint_0.IsLeadOutAsArcSelected = true;
                isLeadOutAsArcSelected = leadPoint_0.IsLeadOutAsArcSelected;
            }
            if (isLeadOutAsArcSelected)
            {
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.smethod_73(ref double_1, ref double_2, ref double_3);
                    LeadStrategyHelper.smethod_70(leadPoint_0);
                }
                if (double_1 != 0.0 && double_2 != 0.0)
                {
                    double num2 = double_1 / (Math.PI * 2.0 * double_2) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_2, bool_0: false);
                    if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), double_2, bool_0: false);
                    }
                    double num3 = LineHelper.LineAngle(unitPoint, leadPoint_0.LoPointOnShape);
                    double double_4 = num3 + num2;
                    if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        double_4 = num3 - num2;
                    }
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, double_4, bool_0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                    if (!bool_0)
                    {
                        leadPoint_0.LeadOutLength = 0.0;
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    }
                }
                else
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                }
            }
            else
            {
                double double_5 = shapeAngle + leadPoint_0.LeadOutAngle;
                if (!useManualLeadInLeadOutSettings)
                {
                    shapeAngle += 180.0;
                    double_5 = shapeAngle + 180.0;
                    double_3 = num + double_0;
                }
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.smethod_73(ref double_3, ref double_2, ref double_1);
                    LeadStrategyHelper.smethod_70(leadPoint_0);
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, double_3, double_5, bool_0: true);
                leadPoint_0.LeadOutLength = double_3;
                leadPoint_0.LeadOutAngle = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutPoint);
                if (!bool_0)
                {
                    leadPoint_0.LeadOutLength = 0.0;
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                }
            }
        }

        private void method_25(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0, double double_0, bool bool_0)
        {
            double double_1 = leadPoint_0.LeadInLength;
            double double_2 = leadPoint_0.LeadInRadius;
            double double_3 = leadPoint_0.LeadInLength;
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
            CloseShapeTool closeShapeTool_ = leadPoint_0.OriginalDrawObject as CloseShapeTool;
            double num2 = Class208.smethod_1(configuration_0, bool_0: true);
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_2, ref double_1, ref double_3, ref double_4, ref double_5, ref double_6);
            }
            if (useManualLeadInLeadOutSettings)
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
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, curveTool_0))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num), leadPoint_0.LeadInRadius, bool_0: false);
                    double double_7 = num - num3 + 180.0;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadInRadius, double_7, bool_0: true);
                    leadPoint_0.LeadInArcCenterPoint = unitPoint;
                    if (bool_0)
                    {
                        leadPoint_0.LeadInLength = 0.0;
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    }
                }
                else if (leadPoint_0.LeadInLength == 0.0)
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
                }
                else
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, curveTool_0))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double double_8 = num + 90.0 - leadPoint_0.LeadInAngle;
                    leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_0.LiPointOnShape, leadPoint_0.LeadInLength, double_8, bool_0: true);
                    if (bool_0)
                    {
                        leadPoint_0.LeadInLength = 0.0;
                        leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                        leadPoint_0.PreviousLeadInObjectAngle = LineHelper.LineAngle(leadPoint_0.LeadInPoint, leadPoint_0.LiPointOnShape);
                    }
                }
                return;
            }
            leadPoint_0.IsLeadInAsArcSelected = true;
            double_2 = 3.0 * num2;
            double_1 = double_2 * 2.0 * 3.14 / 5.0 + double_0;
            if (double_1 != 0.0 && double_2 != 0.0)
            {
                num = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LiPointOnShape);
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0, closeShapeTool_);
                double double_9 = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_9 = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, originalSideObject as CurveTool, double_9))
                    {
                        num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(closeShapeTool_, originalSideObject as ArcTool, double_9))
                {
                    num = LineHelper.LineAngle(leadPoint_0.LiPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num4 = double_1 / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LiPointOnShape, ConversionHelper.DegressToRadians(num), double_2, bool_0: false);
                double num5 = num - num4 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    num5 = num + num4 + 180.0;
                }
                leadPoint_0.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, num5, bool_0: true);
                leadPoint_0.LeadInArcCenterPoint = unitPoint2;
                leadPoint_0.LeadInLength = double_1;
                leadPoint_0.LeadInRadius = double_2;
                leadPoint_0.LeadInAngle = num5;
                if (bool_0)
                {
                    leadPoint_0.LeadInLength = 0.0;
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                }
            }
            else
            {
                leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                leadPoint_0.LeadInArcCenterPoint = leadPoint_0.LiPointOnShape;
            }
        }

        private void method_26(CurveTool curveTool_0, LeadPoint leadPoint_0, Configuration configuration_0, double double_0, bool bool_0)
        {
            double double_1 = leadPoint_0.LeadOutLength;
            double double_2 = leadPoint_0.LeadOutRadius;
            double double_3 = leadPoint_0.LeadOutLength;
            bool useManualLeadInLeadOutSettings = configuration_0.UseManualLeadInLeadOutSettings;
            double num = Class208.smethod_1(configuration_0, bool_0: true);
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
            CloseShapeTool closeShapeTool_ = leadPoint_0.OriginalDrawObject as CloseShapeTool;
            bool isModified = leadPoint_0.IsModified;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (isModified)
            {
                LeadStrategyHelper.GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(leadPoint_0, ref double_4, ref double_5, ref double_6, ref double_2, ref double_1, ref double_3);
            }
            if (useManualLeadInLeadOutSettings)
            {
                if (leadPoint_0.IsLeadOutAsArcSelected)
                {
                    if (configuration_0.IsLaserMachine)
                    {
                        LeadStrategyHelper.smethod_73(ref double_1, ref double_2, ref double_3);
                        LeadStrategyHelper.smethod_70(leadPoint_0);
                    }
                    if (leadPoint_0.LeadOutLength == 0.0 && leadPoint_0.LeadOutRadius == 0.0)
                    {
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                        leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                        return;
                    }
                    double num3 = leadPoint_0.LeadOutLength / (Math.PI * 2.0 * leadPoint_0.LeadOutRadius) * 360.0;
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, curveTool_0))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num2), leadPoint_0.LeadOutRadius, bool_0: false);
                    double double_7 = num2 + num3 + 180.0;
                    leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadPoint_0.LeadOutRadius, double_7, bool_0: true);
                    leadPoint_0.LeadOutArcCenterPoint = unitPoint;
                    if (bool_0)
                    {
                        leadPoint_0.LeadOutLength = 0.0;
                        leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    }
                    return;
                }
                if (configuration_0.IsLaserMachine)
                {
                    LeadStrategyHelper.smethod_73(ref double_3, ref double_2, ref double_1);
                    LeadStrategyHelper.smethod_70(leadPoint_0);
                }
                if (leadPoint_0.LeadOutLength == 0.0)
                {
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                    leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
                    return;
                }
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, curveTool_0))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double double_8 = num2 - 90.0 + leadPoint_0.LeadOutAngle;
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_0.LoPointOnShape, leadPoint_0.LeadOutLength, double_8, bool_0: true);
                if (bool_0)
                {
                    leadPoint_0.LeadOutLength = 0.0;
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                }
                return;
            }
            leadPoint_0.IsLeadOutAsArcSelected = true;
            double_2 = 3.0 * num;
            double_1 = 1.5 * num + double_0;
            if (configuration_0.IsLaserMachine)
            {
                LeadStrategyHelper.smethod_73(ref double_3, ref double_2, ref double_1);
                LeadStrategyHelper.smethod_70(leadPoint_0);
            }
            if (double_1 != 0.0 && double_2 != 0.0)
            {
                num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_0.LoPointOnShape);
                IDrawObject originalSideObject = GetOriginalSideObject(curveTool_0, closeShapeTool_);
                double double_9 = -1.0;
                if (originalSideObject == curveTool_0)
                {
                    double_9 = BevelShapeHelper.smethod_10(originalSideObject, leadPoint_0.Type);
                }
                if (originalSideObject.ObjectType == CommonEnums.eShape.Curve)
                {
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_, originalSideObject as CurveTool, double_9))
                    {
                        num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                }
                else if (originalSideObject.ObjectType == CommonEnums.eShape.Arc && !ArcHelper.IsArcCenterPointInsideShape(closeShapeTool_, originalSideObject as ArcTool, double_9))
                {
                    num2 = LineHelper.LineAngle(leadPoint_0.LoPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                double num4 = double_1 / (Math.PI * 2.0 * double_2) * 360.0;
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_0.LoPointOnShape, ConversionHelper.DegressToRadians(num2), double_2, bool_0: false);
                double num5 = num2 + num4 + 180.0;
                if (leadPoint_0.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    num5 = num2 - num4 + 180.0;
                }
                leadPoint_0.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, num5, bool_0: true);
                leadPoint_0.LeadOutArcCenterPoint = unitPoint2;
                leadPoint_0.LeadOutLength = double_1;
                leadPoint_0.LeadOutRadius = double_2;
                leadPoint_0.LeadOutAngle = num5;
                if (bool_0)
                {
                    leadPoint_0.LeadOutLength = 0.0;
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                }
            }
            else
            {
                leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                leadPoint_0.LeadOutArcCenterPoint = leadPoint_0.LoPointOnShape;
            }
        }

        public IDrawObject GetOriginalSideObject(IDrawObject idrawObject_0, CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return idrawObject_0;
            }
            IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects.FirstOrDefault((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id);
            if (drawObject == null)
            {
                return idrawObject_0;
            }
            return drawObject;
        }

        private static void smethod_25(IDrawObject idrawObject_0, List<IDrawObject> list_0)
        {
            if (idrawObject_0 == null || list_0 == null || idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
            {
                return;
            }
            List<List<IDrawObject>> loops = LoopHelper.GetLoops(list_0);
            List<IDrawObject> list = null;
            foreach (List<IDrawObject> item in loops)
            {
                if (item.Any((IDrawObject drawObject) => drawObject == idrawObject_0))
                {
                    list = item;
                    break;
                }
            }
            list?.ForEach((IDrawObject item) =>
            {
                list_0.Remove(item);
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
            if (OriginalSideCloseShape != null)
            {
                OriginalSideCloseShape.Move(offset);
            }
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
            if (OriginalSideCloseShape != null)
            {
                OriginalSideCloseShape.RotateShape(degree, refPoint);
            }
            return base.Rotate(degree, refPoint);
        }

        protected override LeadPoint CloneMember()
        {
            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint = new(this);
            autoOrderedCommonCutLeadPoint.CuttingDirection = CuttingDirection;
            autoOrderedCommonCutLeadPoint.IsOuterLead = IsOuterLead;
            autoOrderedCommonCutLeadPoint.OriginalLiPointOnShape = OriginalLiPointOnShape;
            autoOrderedCommonCutLeadPoint.OriginalLoPointOnShape = OriginalLoPointOnShape;
            autoOrderedCommonCutLeadPoint.OriginalSideCloseShape = ShapeHelper.CloneCloseShapeWithSameId(OriginalSideCloseShape);
            return autoOrderedCommonCutLeadPoint;
        }

        private bool method_27(bool bool_0, NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, List<IDrawObject> list_0 = null)
        {
            bool flag = false;
            List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
            bool flag2 = list_0 != null && list_0.Count > 0;
            leadPoint_0.IsOuterLead = false;
            leadPoint_0.IsLiloPointOnShapeDifferent = flag2 ? true : false;
            if (flag2)
            {
                flag = MicroJointLeadPoint.smethod_24(bool_0: true, bool_1: false, newLeadPointInput_0, this, newLeadPointInput_0.OriginalSideCloseShape);
            }
            else
            {
                flag = (!newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings) ? LeadStrategyHelper.GetInnerCloseShapeLeadPoint(newLeadPointInput_0.BevelType, leadPoint_0, nestedShapes, newLeadPointInput_0.Configuration, newLeadPointInput_0.WarnIntersectionAction, newLeadPointInput_0.IsAllowedToValidate, newLeadPointInput_0.CanUseAlternativeLeadSettings) : ManualLeadStrategyHelper.GetInnerCloseShapeLeadPoint(leadPoint_0, nestedShapes, newLeadPointInput_0.IsAllowedToValidate, newLeadPointInput_0.CanUseAlternativeLeadSettings, newLeadPointInput_0.WarnIntersectionAction);
            }
            if (flag && !bool_0)
            {
                leadPoint_0.LeadInLength = 0.0;
                leadPoint_0.LeadOutLength = 0.0;
                if (flag2)
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiPointOnShape;
                    leadPoint_0.LeadOutPoint = leadPoint_0.LoPointOnShape;
                }
                else
                {
                    leadPoint_0.LeadInPoint = leadPoint_0.LiloPointOnShape;
                    leadPoint_0.LeadOutPoint = leadPoint_0.LiloPointOnShape;
                }
            }
            leadPoint_0.IsOuterLead = false;
            return flag;
        }

        private bool method_28(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0)
        {
            List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
            leadPoint_0.IsOuterLead = false;
            leadPoint_0.IsLiloPointOnShapeDifferent = false;
            newLeadPointInput_0.CanUseAlternativeLeadSettings = false;
            List<IDrawObject> list = leadPoint_0.DrawObjects.ToList();
            CloseShapeTool closeShapeTool = (CloseShapeTool)OriginalSideCloseShape.Clone();
            closeShapeTool.Id = OriginalSideCloseShape.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list);
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)OriginalSideCloseShape.Clone();
            closeShapeTool2.Id = OriginalSideCloseShape.Id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list);
            bool bool_ = false;
            bool bool_2 = false;
            bool flag = LeadStrategyHelper.smethod_21(newLeadPointInput_0.BevelType, list, 0, closeShapeTool2, closeShapeTool, nestedShapes, newLeadPointInput_0.Configuration, ref leadPoint_0, ref bool_, ref bool_2);
            leadPoint_0.IsOuterLead = false;
            return flag;
        }

        private bool method_29(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0)
        {
            List<CAMShapeTool> nestedShapes = newLeadPointInput_0.NestedShapes;
            leadPoint_0.IsOuterLead = false;
            leadPoint_0.IsLiloPointOnShapeDifferent = false;
            List<IDrawObject> list = leadPoint_0.DrawObjects.ToList();
            CloseShapeTool closeShapeTool = (CloseShapeTool)OriginalSideCloseShape.Clone();
            closeShapeTool.Id = OriginalSideCloseShape.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list);
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)OriginalSideCloseShape.Clone();
            closeShapeTool2.Id = OriginalSideCloseShape.Id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list);
            bool bool_ = false;
            bool flag = LeadStrategyHelper.smethod_22(newLeadPointInput_0.BevelType, list, 0, closeShapeTool2, closeShapeTool, nestedShapes, newLeadPointInput_0.Configuration, ref leadPoint_0, ref bool_, newLeadPointInput_0.CanUseAlternativeLeadSettings);
            leadPoint_0.IsOuterLead = false;
            return flag;
        }

    }
}
