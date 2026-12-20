using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.Data.Providers;
using SteelsCAM.Data.Model;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadStrategyHelper
    {
        private class Class282
        {

            [CompilerGenerated]
            private Class283 class283_0;

            [CompilerGenerated]
            private Class283 class283_1;

            public Class283 Class283_0
            {
                [CompilerGenerated]
                get
                {
                    return class283_0;
                }
                [CompilerGenerated]
                set
                {
                    class283_0 = value;
                }
            }

            public Class283 Class283_1
            {
                [CompilerGenerated]
                get
                {
                    return class283_1;
                }
                [CompilerGenerated]
                set
                {
                    class283_1 = value;
                }
            }
        }

        private class Class283
        {
            [CompilerGenerated]
            private IDrawObject idrawObject_0;

            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [CompilerGenerated]
            private UnitPoint unitPoint_1;

            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get
                {
                    return idrawObject_0;
                }
                [CompilerGenerated]
                set
                {
                    idrawObject_0 = value;
                }
            }

            public UnitPoint StartPoint
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_0;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_0 = value;
                }
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_1;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_1 = value;
                }
            }
        }

        private class Class284
        {
            [CompilerGenerated]
            private int int_0;

            [CompilerGenerated]
            private IDrawObject idrawObject_0;

            public int Index
            {
                [CompilerGenerated]
                get
                {
                    return int_0;
                }
                [CompilerGenerated]
                set
                {
                    int_0 = value;
                }
            }

            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get
                {
                    return idrawObject_0;
                }
                [CompilerGenerated]
                set
                {
                    idrawObject_0 = value;
                }
            }
        }

        private static Class282 class282_0;

        [CompilerGenerated]
        private static LeadPoint leadPoint_0;
        [CompilerGenerated]
        private static double double_1;

        private static LeadPoint mOldLeadPoint
        {
            [CompilerGenerated]
            get
            {
                return leadPoint_0;
            }
            [CompilerGenerated]
            set
            {
                leadPoint_0 = value;
            }
        }

        private static double mExtraOffsetDistance
        {
            [CompilerGenerated]
            get
            {
                return double_1;
            }
            [CompilerGenerated]
            set
            {
                double_1 = value;
            }
        }

        public static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType_0, LeadPoint leadPoint_1, List<CAMShapeTool> list_0, ref bool bool_0, Func<bool> func_27, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0, bool bool_1, bool bool_2, bool bool_3 = false)
        {
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects);
            bool flag = closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Ellipse;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            bool flag2 = LoopHelper.HasLoops(leadPoint_1.DrawObjects);
            string id = closeShapeTool.Id;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(list_1);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
            int count = list_1.Count;
            bool bool_4 = false;
            List<LoopDetails> list_2 = new();
            if (flag2)
            {
                list_2 = LeadHelper.GetLoopDetails(closeShapeTool2);
                LeadHelper.RemoveLoops(list_2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, list_1);
            }
            List<IDrawObject> list = new();
            if (leadLocationStrategy_0 != CuttingOrderHelper.smethod_34())
            {
                list = CuttingOrderHelper.smethod_39(leadLocationStrategy_0, list_1);
            }
            else
            {
                list = CuttingOrderHelper.GetRightBottomObjects(list_1);
                list = list.Where((IDrawObject idrawObject_0) => !LeadHelper.HasMicroJoint(idrawObject_0)).ToList();
            }
            if (list.Count == 0)
            {
                list = list_1;
            }
            if (bool_3)
            {
                Dictionary<int, IDrawObject> dictionary = new();
                bool flag3 = false;
                List<IDrawObject> list2 = closeShapeTool2.CloseShapeParam.DrawingObjects.ToList();
                for (int num = 0; num < list2.Count; num++)
                {
                    IDrawObject drawObject = list2[num];
                    if (LeadPoint.IsSideAndBevelTransitionApplicable(drawObject) != flag3)
                    {
                        dictionary.Add(num, drawObject);
                        flag3 = !flag3;
                    }
                }
                if (dictionary.Count > 1)
                {
                    KeyValuePair<int, IDrawObject> keyValuePair = dictionary.First();
                    KeyValuePair<int, IDrawObject> keyValuePair2 = dictionary.Last();
                    if (LeadPoint.IsSideAndBevelTransitionApplicable(keyValuePair.Value) == LeadPoint.IsSideAndBevelTransitionApplicable(keyValuePair2.Value))
                    {
                        dictionary.Remove(keyValuePair.Key);
                    }
                    Dictionary<int, IDrawObject> dictionary2 = (from keyValuePair_0 in dictionary.ToList()
                                                                orderby ShapeHelper.GetStartPoint(keyValuePair_0.Value).YWhole
                                                                select keyValuePair_0).ToDictionary((KeyValuePair<int, IDrawObject> keyValuePair_0) => keyValuePair_0.Key, (KeyValuePair<int, IDrawObject> keyValuePair_0) => keyValuePair_0.Value);
                    dictionary = dictionary2;
                }
                int num2 = -1;
                foreach (KeyValuePair<int, IDrawObject> item in dictionary)
                {
                    num2++;
                    IDrawObject value = item.Value;
                    int num3 = (!flag2 || num2 == 0) ? item.Key : closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(value);
                    LoopDetails loopDetails = null;
                    UnitPoint unitPoint = CuttingOrderHelper.smethod_37(leadLocationStrategy_0, value, tryLeadAt_0);
                    if (flag2)
                    {
                        loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(unitPoint, list_2);
                        if (num2 == 0)
                        {
                            LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool2.CloseShapeParam.DrawingObjects);
                            LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                            LeadHelper.AddLoops(list_2, loopDetails, list_1);
                        }
                        else
                        {
                            LeadHelper.RemoveLoop(loopDetails, closeShapeTool2.CloseShapeParam.DrawingObjects);
                            LeadHelper.RemoveLoop(loopDetails, closeShapeTool.CloseShapeParam.DrawingObjects);
                            LeadHelper.RemoveLoop(loopDetails, list_1);
                        }
                        closeShapeTool.InvalidateContourRegion();
                    }
                    num3 = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(value);
                    if (flag2 && loopDetails != null)
                    {
                        _ = list_1[num3];
                        if (!loopDetails.MeetPoint.EqualsInPrecision4(unitPoint))
                        {
                            loopDetails = null;
                            smethod_2(list_2, loopDetails, closeShapeTool2, closeShapeTool, list_1);
                            num3 = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(value);
                        }
                    }
                    bool flag4 = GetOuterCloseShapeLeadPoint(bevelCuttingType_0, list_1, num3, closeShapeTool, closeShapeTool2, list_0, ref leadPoint_1, ref bool_0, ref bool_4, bool_1, bool_2, leadLocationStrategy_0, tryLeadAt_0, bool_5: false);
                    if (bool_3 && flag4)
                    {
                        List<IDrawObject> list3 = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint_1.DrawObjects, leadPoint_1.CuttingDirection, bool_2: true, bool_3: false);
                        if (list3 == null)
                        {
                            flag4 = false;
                        }
                        if (flag4)
                        {
                            leadPoint_1.DrawObjects.Clear();
                            leadPoint_1.DrawObjects.AddRange(list3);
                            flag4 = smethod_69(leadPoint_1);
                        }
                        if (!flag4)
                        {
                            leadPoint_1.DrawObjects.Clear();
                            leadPoint_1.DrawObjects.AddRange(list_1);
                            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                        }
                    }
                    if (flag4)
                    {
                        return flag4;
                    }
                }
                list_2 = new List<LoopDetails>();
                if (flag2)
                {
                    list_2 = LeadHelper.GetLoopDetails(closeShapeTool2);
                    LeadHelper.RemoveLoops(list_2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                    LeadHelper.RemoveLoops(list_2, closeShapeTool.CloseShapeParam.DrawingObjects);
                    LeadHelper.RemoveLoops(list_2, list_1);
                }
            }
            count = list.Count;
            int num4 = 0;
            bool flag5;
            while (true)
            {
                if (num4 < count)
                {
                    IDrawObject drawObject2 = list[num4];
                    if (!flag)
                    {
                        LoopDetails loopDetails2 = null;
                        UnitPoint unitPoint2 = CuttingOrderHelper.smethod_37(leadLocationStrategy_0, drawObject2, tryLeadAt_0);
                        if (flag2)
                        {
                            loopDetails2 = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(unitPoint2, list_2);
                            if (num4 == 0)
                            {
                                LeadHelper.AddLoops(list_2, loopDetails2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                                LeadHelper.AddLoops(list_2, loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                                LeadHelper.AddLoops(list_2, loopDetails2, list_1);
                            }
                            else
                            {
                                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                                LeadHelper.RemoveLoop(loopDetails2, list_1);
                            }
                            closeShapeTool.InvalidateContourRegion();
                        }
                        int num5 = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                        if (flag2 && loopDetails2 != null)
                        {
                            _ = list_1[num5];
                            if (!loopDetails2.MeetPoint.EqualsInPrecision4(unitPoint2))
                            {
                                loopDetails2 = null;
                                smethod_2(list_2, loopDetails2, closeShapeTool2, closeShapeTool, list_1);
                                num5 = closeShapeTool2.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                            }
                        }
                        flag5 = GetOuterCloseShapeLeadPoint(bevelCuttingType_0, list_1, num5, closeShapeTool, closeShapeTool2, list_0, ref leadPoint_1, ref bool_0, ref bool_4, bool_1, bool_2, leadLocationStrategy_0, tryLeadAt_0);
                        if (bool_3 && flag5)
                        {
                            List<IDrawObject> list4 = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint_1.DrawObjects, leadPoint_1.CuttingDirection, bool_2: true, bool_3: false);
                            if (list4 == null)
                            {
                                flag5 = false;
                            }
                            if (flag5)
                            {
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(list4);
                                flag5 = smethod_69(leadPoint_1);
                            }
                            if (!flag5)
                            {
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(list_1);
                                closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                            }
                        }
                        if (flag5)
                        {
                            break;
                        }
                        smethod_78(list_1);
                        leadPoint_1.DrawObjects.Clear();
                        leadPoint_1.DrawObjects.AddRange(list_1);
                        closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                        if (flag2)
                        {
                            smethod_2(list_2, loopDetails2, closeShapeTool2, closeShapeTool, list_1);
                        }
                        if (bool_4 && bool_0 && num4 == count - 1 && func_27 != null)
                        {
                            func_27();
                            if (Class206.bool_3)
                            {
                                num4 = -1;
                                bool_0 = false;
                            }
                        }
                        num4++;
                        continue;
                    }
                    bool bool_5 = !closeShapeTool.IsOuterShape;
                    LineParameter lineParameter = drawObject2.ShapeParam as LineParameter;
                    UnitPoint unitPoint_ = LineHelper.LineMidpointWhole(lineParameter.StartPoint, lineParameter.EndPoint);
                    return smethod_0(leadPoint_1, closeShapeTool2, ref unitPoint_, bool_5, 0.0);
                }
                throw new LeadPointFailedException();
            }
            return flag5;
        }

        private static bool smethod_0(LeadPoint leadPoint_1, CloseShapeTool closeShapeTool_0, ref UnitPoint unitPoint_0, bool bool_0, double double_2, NewLeadPointManuallyInput newLeadPointManuallyInput_0 = null, UpdateLeadPointInput updateLeadPointInput_0 = null)
        {
            bool flag = true;
            Func<bool> func = null;
            if (newLeadPointManuallyInput_0 != null)
            {
                flag = newLeadPointManuallyInput_0.IsAllowedToValidate;
                func = newLeadPointManuallyInput_0.WarnIntersectionAction;
            }
            else if (updateLeadPointInput_0 != null)
            {
                flag = updateLeadPointInput_0.IsAllowedToValidate;
                func = updateLeadPointInput_0.WarnIntersectionAction;
            }
            List<IDrawObject> drawObjects = leadPoint_1.DrawObjects;
            bool flag2 = leadPoint_1.DrawObjects.Any((IDrawObject drawObject8) => drawObject8.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
            double num = 0.0;
            double double_3 = 0.01;
            bool flag3 = false;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> list = new();
            bool flag4 = false;
            bool flag5 = false;
            if (bool_0 && updateLeadPointInput_0 != null && updateLeadPointInput_0.OldLeadPoint != null)
            {
                flag5 = LastCutEdgeHelper.IsLastCutApplied(updateLeadPointInput_0.OldLeadPoint.DrawObjects);
            }
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
            bool flag6 = false;
            if (bool_0 && direction == CommonEnums.eArc3PDirection.kCW)
            {
                flag6 = true;
            }
            else if (!bool_0 && direction == CommonEnums.eArc3PDirection.kCCW)
            {
                flag6 = true;
            }
            if (flag6)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
            closeShapeTool.Id = closeShapeTool_0.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_);
            double num2 = leadPoint_1.LeadInAngle;
            double num3 = leadPoint_1.LeadOutAngle;
            double num4 = leadPoint_1.LeadInLength;
            double num5 = leadPoint_1.LeadOutLength;
            double double_4 = leadPoint_1.LeadInRadius;
            double double_5 = leadPoint_1.LeadOutRadius;
            double double_6 = leadPoint_1.LeadInLength;
            double double_7 = leadPoint_1.LeadOutLength;
            bool flag7 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag8 = leadPoint_1.IsLeadOutAsArcSelected;
            bool flag9 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag10 = leadPoint_1.IsLeadOutAsArcSelected;
            leadPoint_1.CuttingDirection = CommonEnums.eRotationDirection.CCW;
            if (!bool_0)
            {
                leadPoint_1.CuttingDirection = CommonEnums.eRotationDirection.CW;
            }
            if (leadPoint_1.IsModified)
            {
                if (leadPoint_1.LeadInObject != null)
                {
                    switch (leadPoint_1.LeadInObject.ObjectType)
                    {
                        case CommonEnums.eShape.Line:
                            {
                                LineParameter lineParameter = leadPoint_1.LeadInObject.ShapeParam as LineParameter;
                                num4 = lineParameter.Length;
                                IDrawObject drawObject = null;
                                for (int num6 = 0; num6 < list_.Count; num6++)
                                {
                                    bool flag11 = false;
                                    IDrawObject drawObject2 = list_[num6];
                                    UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                                    for (int num7 = 0; num7 < polylinePoints.Length - 1; num7++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints[num7], polylinePoints[num7 + 1], leadPoint_1.LiloPointOnShape, double_2))
                                        {
                                            drawObject = drawObject2;
                                            flag11 = true;
                                            break;
                                        }
                                    }
                                    if (flag11)
                                    {
                                        break;
                                    }
                                }
                                if (drawObject != null && drawObject.ObjectType == CommonEnums.eShape.Line)
                                {
                                    double angle = (drawObject.ShapeParam as LineParameter).Angle;
                                    double num8 = angle - lineParameter.Angle;
                                    num2 = num8;
                                }
                                break;
                            }
                        case CommonEnums.eShape.Arc:
                            {
                                ArcParameter arcParameter = leadPoint_1.LeadInObject.ShapeParam as ArcParameter;
                                double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                                double_4 = arcParameter.Radius;
                                double_6 = arcLenght;
                                break;
                            }
                    }
                }
                if (leadPoint_1.LeadOutObject != null)
                {
                    switch (leadPoint_1.LeadOutObject.ObjectType)
                    {
                        case CommonEnums.eShape.Line:
                            {
                                LineParameter lineParameter2 = leadPoint_1.LeadOutObject.ShapeParam as LineParameter;
                                num5 = lineParameter2.Length;
                                IDrawObject drawObject3 = null;
                                for (int num9 = 0; num9 < list_.Count; num9++)
                                {
                                    bool flag12 = false;
                                    IDrawObject drawObject4 = list_[num9];
                                    UnitPoint[] polylinePoints2 = drawObject4.GetPolylinePoints(isAllPoints: true);
                                    for (int num10 = 0; num10 < polylinePoints2.Length - 1; num10++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints2[num10], polylinePoints2[num10 + 1], leadPoint_1.LiloPointOnShape, double_2))
                                        {
                                            drawObject3 = drawObject4;
                                            flag12 = true;
                                            break;
                                        }
                                    }
                                    if (flag12)
                                    {
                                        break;
                                    }
                                }
                                if (drawObject3 != null && drawObject3.ObjectType == CommonEnums.eShape.Line)
                                {
                                    double angle2 = (drawObject3.ShapeParam as LineParameter).Angle;
                                    double num11 = 0.0 - angle2 + lineParameter2.Angle;
                                    num3 = num11;
                                }
                                break;
                            }
                        case CommonEnums.eShape.Arc:
                            {
                                ArcParameter arcParameter2 = leadPoint_1.LeadOutObject.ShapeParam as ArcParameter;
                                double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                                double_5 = arcParameter2.Radius;
                                double_7 = arcLenght2;
                                break;
                            }
                    }
                }
            }
            IDrawObject drawObject5 = null;
            int num12 = -1;
            Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_91(list_, unitPoint_0, double_2);
            if (tuple == null)
            {
                return false;
            }
            num12 = tuple.Item1;
            drawObject5 = tuple.Item2;
            if (drawObject5 == null)
            {
                return false;
            }
            Configuration configuration = Configuration.GetConfiguration();
            double num13 = Class208.smethod_1(configuration, !bool_0);
            CommonEnums.eShape eShape_ = ShapeHelper.smethod_97(list_);
            ShapeHelper.smethod_98(eShape_, list_);
            bool flag13 = false;
            while (true)
            {
                if (!bool_0)
                {
                    bool flag14 = false;
                    if (flag2)
                    {
                        OuterCloseShapeLeadPoint.HitWidth = double_2;
                        OuterCloseShapeLeadPoint.IsClickedOnLoop = false;
                        LoopDetails loopDetails = null;
                        List<LoopDetails> loopDetails2 = LeadHelper.GetLoopDetails(closeShapeTool);
                        if (drawObject5.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnLoopObject(drawObject5, loopDetails2);
                            if (loopDetails != null)
                            {
                                flag14 = true;
                            }
                        }
                        else
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(unitPoint_0, loopDetails2, double_2);
                            if (loopDetails != null)
                            {
                                flag14 = true;
                            }
                        }
                        if (flag14)
                        {
                            OuterCloseShapeLeadPoint.IsClickedOnLoop = true;
                        }
                    }
                    if (newLeadPointManuallyInput_0 != null)
                    {
                        UnitPoint unitPoint_1 = UnitPoint.Empty;
                        if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_2, ref unitPoint_1) || flag14)
                        {
                            if (unitPoint_1 == UnitPoint.Empty && flag14)
                            {
                                unitPoint_1 = unitPoint_0;
                            }
                            LeadPoint leadPoint = LeadPointFactory.smethod_11(newLeadPointManuallyInput_0, num12, unitPoint_1);
                            if (leadPoint != null)
                            {
                                LeadHelper.smethod_105(ref leadPoint_1, leadPoint);
                                return true;
                            }
                        }
                    }
                    leadPoint_1.CuttingDirection = CommonEnums.eRotationDirection.CW;
                    num2 = leadPoint_1.LeadInAngle;
                    num3 = leadPoint_1.LeadOutAngle;
                    num4 = leadPoint_1.LeadInLength;
                    num5 = leadPoint_1.LeadOutLength;
                    double_4 = leadPoint_1.LeadInRadius;
                    double_5 = leadPoint_1.LeadOutRadius;
                    double_6 = leadPoint_1.LeadInLength;
                    double_7 = leadPoint_1.LeadOutLength;
                    flag7 = leadPoint_1.IsLeadInAsArcSelected;
                    flag8 = leadPoint_1.IsLeadOutAsArcSelected;
                    flag9 = leadPoint_1.IsLeadInAsArcSelected;
                    flag10 = leadPoint_1.IsLeadOutAsArcSelected;
                }
                if (!bool_0)
                {
                    if (drawObject5.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                    {
                        return false;
                    }
                    if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                    {
                        flag9 = true;
                        flag10 = true;
                        leadPoint_1.IsLeadInAsArcSelected = true;
                        leadPoint_1.IsLeadOutAsArcSelected = true;
                        if (!flag13 && configuration != null)
                        {
                            if (drawObject5.ObjectType == CommonEnums.eShape.Circle)
                            {
                                double_4 = 2.0 * num13;
                                double_6 = double_4 * 2.0 * 3.14 / 2.0;
                                double_5 = 2.0 * num13;
                                double_7 = double_5 * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                double_4 = 3.0 * num13;
                                double_6 = double_4 * 2.0 * 3.14 / 5.0;
                                double_5 = 3.0 * num13;
                                double_7 = 1.5 * num13;
                            }
                            leadPoint_1.LeadInRadius = double_4;
                            leadPoint_1.LeadOutRadius = double_5;
                            leadPoint_1.LeadInLength = double_6;
                            leadPoint_1.LeadOutLength = double_7;
                        }
                    }
                }
                if (bool_0 && !configuration.UseManualLeadInLeadOutSettings && ShapeHelper.smethod_100(list_, bool_0: true) == CommonEnums.DrawingObjectCollectionType.OnlyLines)
                {
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_2, ref unitPoint_2))
                    {
                        if (unitPoint_2 == UnitPoint.Empty)
                        {
                            unitPoint_2 = unitPoint_0;
                        }
                        if (newLeadPointManuallyInput_0 != null)
                        {
                            LeadPoint leadPoint2 = LeadPointFactory.smethod_7(newLeadPointManuallyInput_0, num12, unitPoint_2);
                            if (leadPoint2 != null)
                            {
                                LeadHelper.smethod_105(ref leadPoint_1, leadPoint2);
                                leadPoint_1.CamShape.InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                        if (updateLeadPointInput_0 != null)
                        {
                            LeadPoint leadPoint3 = LeadPointFactory.smethod_9(updateLeadPointInput_0, num12, unitPoint_2);
                            if (leadPoint3 != null)
                            {
                                LeadHelper.smethod_105(ref leadPoint_1, leadPoint3);
                                leadPoint_1.CamShape.InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                    }
                }
                if (bool_0 && !configuration.UseManualLeadInLeadOutSettings)
                {
                    flag7 = true;
                    flag8 = true;
                    leadPoint_1.IsLeadInAsArcSelected = true;
                    leadPoint_1.IsLeadOutAsArcSelected = true;
                    flag8 = false;
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    if (!leadPoint_1.IsModified && !flag13 && configuration != null)
                    {
                        double_4 = 3.0 * num13;
                        double_6 = double_4 * 2.0 * 3.14 / 5.0;
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Side;
                        if (newLeadPointManuallyInput_0 != null)
                        {
                            bevelCuttingType = newLeadPointManuallyInput_0.BevelType;
                        }
                        if (updateLeadPointInput_0 != null)
                        {
                            bevelCuttingType = updateLeadPointInput_0.BevelType;
                        }
                        if (bevelCuttingType != BevelCuttingType.Side)
                        {
                            double_7 = 0.0;
                            double_5 = 0.0;
                        }
                        else
                        {
                            flag8 = false;
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            double_7 = CommonConstants.MMScan;
                            double_5 = double_7;
                            num5 = double_7;
                        }
                        leadPoint_1.LeadInRadius = double_4;
                        leadPoint_1.LeadOutRadius = double_5;
                        leadPoint_1.LeadInLength = double_6;
                        leadPoint_1.LeadOutLength = double_7;
                        if (configuration.IsLaserMachine)
                        {
                            smethod_72(ref double_7, ref double_5);
                            smethod_70(leadPoint_1);
                        }
                        if (drawObject5.ObjectType == CommonEnums.eShape.Circle)
                        {
                            if (!configuration.UseManualLeadInLeadOutSettings && !leadPoint_1.IsModified)
                            {
                                CircleParameter circleParameter = (CircleParameter)drawObject5.ShapeParam;
                                double radius = circleParameter.Radius;
                                double num14 = radius * 2.0;
                                if (configuration.IsLaserMachine)
                                {
                                    if (num14 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        double_4 = radius / 2.0;
                                        double_6 = Math.PI * 2.0 * double_4 / 2.0;
                                        leadPoint_1.LeadInRadius = double_4;
                                        leadPoint_1.LeadInLength = double_6;
                                    }
                                }
                                else if (num14.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    double_4 = num14 / 4.0;
                                    double_6 = 0.79 * num14;
                                    leadPoint_1.LeadInRadius = double_4;
                                    leadPoint_1.LeadInLength = double_6;
                                }
                            }
                        }
                        else if (drawObject5.ObjectType == CommonEnums.eShape.Curve && !configuration.UseManualLeadInLeadOutSettings && !leadPoint_1.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject5.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double num15 = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (num15 <= 3.0 * CommonConstants.MMScan)
                                {
                                    double_4 = radius2 / 2.0;
                                    double_6 = Math.PI * 2.0 * double_4 / 2.0;
                                    leadPoint_1.LeadInRadius = double_4;
                                    leadPoint_1.LeadInLength = double_6;
                                }
                            }
                            else if (num15.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                double_4 = num15 / 4.0;
                                double_6 = 0.79 * num15;
                                leadPoint_1.LeadInRadius = double_4;
                                leadPoint_1.LeadInLength = double_6;
                            }
                        }
                    }
                }
                if (flag5)
                {
                    break;
                }
                bool flag15 = false;
                bool flag16 = false;
                if (!bool_0)
                {
                    flag16 = LeadPoint.smethod_3(closeShapeTool_0);
                }
                if (flag16)
                {
                    flag15 = LeadPoint.IsSideAndBevelTransitionApplicable(drawObject5);
                }
                if (flag15)
                {
                    if (bool_0)
                    {
                        flag7 = false;
                        flag8 = false;
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        flag9 = false;
                        flag10 = false;
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        num2 = 90.0;
                        num3 = 45.0;
                    }
                }
                while (true)
                {
                    switch (drawObject5.ObjectType)
                    {
                        case CommonEnums.eShape.Line:
                            {
                                UnitPoint unitPoint_5 = drawObject5.ShapeParam.Points[0];
                                UnitPoint unitPoint_6 = drawObject5.ShapeParam.Points[1];
                                unitPoint = LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref unitPoint_5, ref unitPoint_6, ref unitPoint_0, bool_0: false);
                                if (unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_6.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_6.Y, double_3))
                                {
                                    if (num12 == list_.Count - 1)
                                    {
                                        num12 = 0;
                                        drawObject5 = list_[0];
                                    }
                                    else
                                    {
                                        num12++;
                                        drawObject5 = list_[num12];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_5.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_5.Y, double_3))
                                {
                                    int count = list_.Count;
                                    IDrawObject drawObject7 = list_[num12];
                                    IDrawObject idrawObject_ = list_[(count + num12 - 1) % count];
                                    LineParameter lineParameter3 = (LineParameter)drawObject7.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject7);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                                    leadPoint_1.LiloPointOnShape = lineParameter3.StartPoint;
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num38 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint14 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_4, bool_0: false);
                                            double num39 = LineHelper.LineAngle(unitPoint14, leadPoint_1.LiloPointOnShape);
                                            double num20 = num39 - num38;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint14, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint14;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num40 = shapeAngle + 180.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num40, bool_0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num40 += 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num40, bool_0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num41 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint15 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), double_5, bool_0: false);
                                            double num42 = LineHelper.LineAngle(unitPoint15, leadPoint_1.LiloPointOnShape);
                                            double num23 = num42 + num41;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint15, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint15;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num43 = shapeAngle2 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num43, bool_0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num43 += 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num43, bool_0: true);
                                        }
                                    }
                                    if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        smethod_70(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        func();
                                        if (Class206.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(unitPoint_5, unitPoint_6);
                                    leadPoint_1.LiloPointOnShape = unitPoint;
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num44 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint16 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool_0: false);
                                            double num45 = LineHelper.LineAngle(unitPoint16, leadPoint_1.LiloPointOnShape);
                                            double num20 = num45 - num44;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint16, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint16;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num20 = num + 180.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                        CloseShapeTool closeShapeTool4 = closeShapeTool_0;
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool closeShapeTool5 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                            if (closeShapeTool5 != null)
                                            {
                                                closeShapeTool5.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool4 = closeShapeTool5;
                                            }
                                        }
                                        if (!closeShapeTool4.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num20 += 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num46 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint17 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool_0: false);
                                            double num47 = LineHelper.LineAngle(unitPoint17, leadPoint_1.LiloPointOnShape);
                                            double num23 = num47 + num46;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint17, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint17;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                        CloseShapeTool closeShapeTool6 = closeShapeTool_0;
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool closeShapeTool7 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                            if (closeShapeTool7 != null)
                                            {
                                                closeShapeTool7.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool6 = closeShapeTool7;
                                            }
                                        }
                                        if (!closeShapeTool6.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num23 += 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                        }
                                    }
                                    if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        smethod_70(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        func();
                                        if (Class206.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (flag3)
                                    {
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint_6)
                                        {
                                            IsGenerated = drawObject5.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject5.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject5.ShapeParam.Bevel),
                                            IsLastCut = drawObject5.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_5, unitPoint)
                                        {
                                            IsGenerated = drawObject5.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject5.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject5.ShapeParam.Bevel),
                                            IsLastCut = drawObject5.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        flag4 = true;
                                    }
                                }
                                goto IL_27c8;
                            }
                        case CommonEnums.eShape.Curve:
                            {
                                bool flag17 = false;
                                CurveTool curveTool = (CurveTool)drawObject5;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, unitPoint_0, 0.0001);
                                bool flag18;
                                if (!(flag18 = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, double_2)))
                                {
                                    flag18 = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, double_3);
                                }
                                if (flag18)
                                {
                                    if (num12 == list_.Count - 1)
                                    {
                                        num12 = 0;
                                        drawObject5 = list_[0];
                                    }
                                    else
                                    {
                                        num12++;
                                        drawObject5 = list_[num12];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, double_3))
                                {
                                    unitPoint = curveParam.StartPoint;
                                    num = curveParam.StartAngle;
                                    flag17 = true;
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(curveParam.CenterPoint, unitPoint);
                                }
                                leadPoint_1.LiloPointOnShape = unitPoint;
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref double_4, ref double_6);
                                            leadPoint_1.LeadInRadius = double_4;
                                            leadPoint_1.LeadInLength = double_6;
                                        }
                                        bool flag19 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num29 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint6 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag19 ? (num + 180.0) : num), double_4, bool_0: false);
                                            double num20 = flag19 ? (num - num29) : (num + 180.0 - num29);
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint6, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint6;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                            if (closeShapeTool2 != null)
                                            {
                                                closeShapeTool2.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                        }
                                        double num20 = num - 90.0 - num2;
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                                        {
                                            num20 += 180.0;
                                        }
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                    }
                                    if (flag8)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            CloseShapeTool closeShapeTool_1 = closeShapeTool;
                                            if (flag16 && flag15)
                                            {
                                                CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                                if (closeShapeTool3 != null)
                                                {
                                                    closeShapeTool3.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                    closeShapeTool_1 = closeShapeTool3;
                                                }
                                            }
                                            bool flag20 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_1, curveTool);
                                            double num30 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint7 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag20 ? (num + 180.0) : num), double_5, bool_0: false);
                                            double num23 = flag20 ? (num + num30) : (num + 180.0 + num30);
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint7, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint7;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + 90.0 + num3;
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                                        {
                                            num23 += 180.0;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        bool flag21 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num31 = double_6 * 360.0 / (Math.PI * 2.0 * double_4);
                                            UnitPoint unitPoint8 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag21 ? num : (num + 180.0)), double_4, bool_0: false);
                                            double num20 = flag21 ? (num + 180.0 - num31) : (num - num31);
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint8, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint8;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 * 360.0 / (Math.PI * 2.0 * double_4);
                                        }
                                        double num20 = num + 90.0 - num2;
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
                                        {
                                            num20 += 180.0;
                                        }
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            bool flag22 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                            double num32 = double_7 * 360.0 / (Math.PI * 2.0 * double_5);
                                            UnitPoint unitPoint9 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag22 ? num : (num + 180.0)), double_5, bool_0: false);
                                            double num23 = flag22 ? (num + 180.0 + num32) : (num + num32);
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint9, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint9;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 * 360.0 / (Math.PI * 2.0 * double_5);
                                        }
                                        double num23 = num - 90.0 + num3;
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
                                        {
                                            num23 += 180.0;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                    }
                                }
                                if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3 && func != null)
                                {
                                    func();
                                    if (Class206.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3 && !flag17)
                                {
                                    CurveParameter curveParameter2 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, leadPoint_1.LiloPointOnShape, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
                                    curveParameter2.IsGenerated = curveTool.CurveParam.IsGenerated;
                                    curveParameter2.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                                    curveParameter2.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                                    curveParameter2.IsLastCut = curveTool.CurveParam.IsLastCut;
                                    curveParameter2.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter curveParameter3 = curveParameter2;
                                    CurveParameter curveParameter4 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, leadPoint_1.LiloPointOnShape, curveTool.CurveParam.Direction);
                                    curveParameter4.IsGenerated = curveTool.CurveParam.IsGenerated;
                                    curveParameter4.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                                    curveParameter4.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                                    curveParameter4.IsLastCut = curveTool.CurveParam.IsLastCut;
                                    curveParameter4.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter curveParameter5 = curveParameter4;
                                    if (Math.Abs(curveParameter3.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle) || Math.Abs(curveParameter5.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle))
                                    {
                                        if (num12 == list_.Count - 1)
                                        {
                                            num12 = 0;
                                            drawObject5 = list_[0];
                                        }
                                        else
                                        {
                                            num12++;
                                            drawObject5 = list_[num12];
                                        }
                                        break;
                                    }
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter3));
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter5));
                                    flag4 = true;
                                }
                                goto IL_27c8;
                            }
                        case CommonEnums.eShape.Circle:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject5.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, unitPoint_0, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, bool_0: true);
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref double_4, ref double_6);
                                            leadPoint_1.LeadInRadius = double_4;
                                            leadPoint_1.LeadInLength = double_6;
                                        }
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num33 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint10 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_4, bool_0: false);
                                            double num20 = num - num33;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint10, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint10;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                        }
                                        double num20 = num - 90.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                    }
                                    if (leadPoint_1.IsLeadOutAsArcSelected)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            double num34 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint11 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_5, bool_0: false);
                                            double num23 = num + num34;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint11, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint11;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + 90.0 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num35 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint12 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_4, bool_0: false);
                                            double num20 = num - num35 + 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint12, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint12;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num20 = num + 90.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            double num36 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint13 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_5, bool_0: false);
                                            double num23 = num + num36 + 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint13, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint13;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num23 = num - 90.0 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                    }
                                }
                                if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3 && func != null)
                                {
                                    func();
                                    if (Class206.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3)
                                {
                                    double num37 = num + 180.0;
                                    CommonEnums.eArc3PDirection direction2 = bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                    CurveParameter curveParameter6 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num, num37);
                                    curveParameter6.Direction = direction2;
                                    curveParameter6.IsGenerated = circleParameter2.IsGenerated;
                                    curveParameter6.IsConvertedToNormal = circleParameter2.IsConvertedToNormal;
                                    curveParameter6.Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel);
                                    curveParameter6.IsLastCut = circleParameter2.IsLastCut;
                                    curveParameter6.CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter shapeParam = curveParameter6;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
                                    CurveParameter curveParameter7 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num37, num);
                                    curveParameter7.Direction = direction2;
                                    curveParameter7.IsGenerated = circleParameter2.IsGenerated;
                                    curveParameter7.IsConvertedToNormal = circleParameter2.IsConvertedToNormal;
                                    curveParameter7.Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel);
                                    curveParameter7.IsLastCut = circleParameter2.IsLastCut;
                                    curveParameter7.CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter shapeParam2 = curveParameter7;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                                    flag4 = true;
                                }
                                goto IL_27c8;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints3 = drawObject5.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int num48 = 0; num48 < polylinePoints3.Length - 1; num48++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints3[num48], polylinePoints3[num48 + 1], unitPoint_0, double_2))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints3[num48], polylinePoints3[num48 + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints3[num48], polylinePoints3[num48 + 1], unitPoint_0, bool_0: false);
                                        count2 = num48;
                                        break;
                                    }
                                }
                                double num20;
                                double num23;
                                if (bool_0)
                                {
                                    num20 = 180.0 + num - num2;
                                    num23 = num + num3;
                                }
                                else
                                {
                                    num20 = 180.0 + num - num2;
                                    num23 = num + num3;
                                }
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_6, num20, bool_0: true);
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_7, num23, bool_0: true);
                                if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3)
                                {
                                    flag3 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                }
                                if (!flag3 && func != null)
                                {
                                    func();
                                    if (Class206.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3)
                                {
                                    List<UnitPoint> list4 = new();
                                    list4.Add(unitPoint);
                                    list4.AddRange(polylinePoints3.Skip(count2));
                                    UnitPoint[] P = list4.ToArray();
                                    PolyLineParameter shapeParam3 = new(ref P);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam3));
                                    list4.Clear();
                                    list4.AddRange(polylinePoints3.Take(count2));
                                    list4.Add(unitPoint);
                                    P = list4.ToArray();
                                    shapeParam3 = new PolyLineParameter(ref P);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam3));
                                    flag4 = true;
                                }
                                goto IL_27c8;
                            }
                        case CommonEnums.eShape.Ellipse:
                            {
                                EllipseTool ellipseTool = drawObject5 as EllipseTool;
                                CommonEnums.eArc3PDirection eArc3PDirection_ = bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint_0);
                                double num16 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                                num16 += CommonConstants.MMScan;
                                List<IDrawObject> list2 = new();
                                list2 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                                list2 = ShapeHelper.ArrangeShapesInContinuousOrder(list2, eArc3PDirection_);
                                IDrawObject ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list2, num16, ellipseTool.EllipseParam.CenterPoint, num);
                                if (ellipsePolyLineAtAngle != null)
                                {
                                    IDrawObject drawObject6 = ellipsePolyLineAtAngle;
                                    int num17 = list2.IndexOf(ellipsePolyLineAtAngle);
                                    if (num17 != -1)
                                    {
                                        num17 = (num17 == 0) ? (list2.Count - 1) : (num17 - 1);
                                        drawObject6 = list2[num17];
                                    }
                                    leadPoint_1.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                                    UnitPoint unitPoint_3 = drawObject6.ShapeParam.Points[0];
                                    UnitPoint unitPoint_4 = drawObject6.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(unitPoint_3, unitPoint_4);
                                    if (bool_0)
                                    {
                                        if (flag7)
                                        {
                                            if (double_6 != 0.0 && double_4 != 0.0)
                                            {
                                                double num18 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool_0: false);
                                                double num19 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                                                double num20 = num19 - num18;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, num20, bool_0: true);
                                                leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                        if (leadPoint_1.IsLeadOutAsArcSelected)
                                        {
                                            if (double_5 != 0.0 && double_7 != 0.0)
                                            {
                                                double num21 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool_0: false);
                                                double num22 = LineHelper.LineAngle(unitPoint3, leadPoint_1.LiloPointOnShape);
                                                double num23 = num22 + num21;
                                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_5, num23, bool_0: true);
                                                leadPoint_1.LeadOutArcCenterPoint = unitPoint3;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (flag9)
                                        {
                                            if (double_6 != 0.0 && double_4 != 0.0)
                                            {
                                                double num24 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool_0: false);
                                                double num25 = LineHelper.LineAngle(unitPoint4, leadPoint_1.LiloPointOnShape);
                                                double num20 = num25 - num24;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_4, num20, bool_0: true);
                                                leadPoint_1.LeadInArcCenterPoint = unitPoint4;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                        if (flag10)
                                        {
                                            if (double_5 != 0.0 && double_7 != 0.0)
                                            {
                                                double num26 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                                UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool_0: false);
                                                double num27 = LineHelper.LineAngle(unitPoint5, leadPoint_1.LiloPointOnShape);
                                                double num23 = num27 + num26;
                                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint5, double_5, num23, bool_0: true);
                                                leadPoint_1.LeadOutArcCenterPoint = unitPoint5;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        smethod_70(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        func();
                                        if (Class206.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (flag3)
                                    {
                                        int num28 = list2.IndexOf(ellipsePolyLineAtAngle);
                                        list.Add(ellipsePolyLineAtAngle);
                                        if (num28 != list2.Count - 1)
                                        {
                                            list.AddRange(list2.Skip(num28 + 1));
                                        }
                                        if (num28 > 0)
                                        {
                                            list.AddRange(list2.Take(num28));
                                        }
                                    }
                                    goto IL_27c8;
                                }
                                return false;
                            }
                        IL_27c8:
                            if (flag3)
                            {
                                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                                switch (drawObject5.ObjectType)
                                {
                                    default:
                                        if (flag4)
                                        {
                                            closeShapeTool.CloseShapeParam.DrawingObjects.Add(list[0]);
                                            if (num12 != list_.Count - 1)
                                            {
                                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Skip(num12 + 1));
                                            }
                                            if (num12 > 0)
                                            {
                                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Take(num12));
                                            }
                                            closeShapeTool.CloseShapeParam.DrawingObjects.Add(list[1]);
                                        }
                                        else
                                        {
                                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Skip(num12));
                                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Take(num12));
                                        }
                                        break;
                                    case CommonEnums.eShape.Ellipse:
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                        break;
                                    case CommonEnums.eShape.Circle:
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                        break;
                                }
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                                if (flag16)
                                {
                                    List<IDrawObject> list3 = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint_1.DrawObjects, leadPoint_1.CuttingDirection, bool_2: true, bool_3: false);
                                    if (list3 == null)
                                    {
                                        flag3 = false;
                                    }
                                    if (flag3)
                                    {
                                        leadPoint_1.DrawObjects.Clear();
                                        leadPoint_1.DrawObjects.AddRange(list3);
                                        flag3 = smethod_69(leadPoint_1);
                                    }
                                    if (!flag3)
                                    {
                                        return false;
                                    }
                                }
                                if (LeadHelper.smethod_108(leadPoint_1))
                                {
                                    LeadHelper.smethod_110(leadPoint_1, num13, configuration.IsLaserMachine);
                                }
                                if (leadPoint_1.IsGeneratedBasedOnNewStrategy)
                                {
                                    leadPoint_1.IsGeneratedBasedOnNewStrategy = false;
                                }
                            }
                            if (bool_0 || updateLeadPointInput_0 == null || !updateLeadPointInput_0.OldLeadPoint.IsGeneratedBasedOnNewStrategy || flag3 || flag13)
                            {
                                if (flag3 && configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                return flag3;
                            }
                            goto end_IL_1339;
                    }
                    continue;
                end_IL_1339:
                    break;
                }
                flag13 = true;
            }
            LeadPoint leadPoint4 = LeadPointFactory.smethod_8(updateLeadPointInput_0);
            if (leadPoint4 == null)
            {
                return false;
            }
            LeadHelper.smethod_105(ref leadPoint_1, leadPoint4);
            return true;
        }

        private static bool smethod_1(LeadPoint leadPoint_1, CloseShapeTool closeShapeTool_0, ref UnitPoint unitPoint_0, bool bool_0, double double_2, NewLeadPointManuallyInput newLeadPointManuallyInput_0 = null, UpdateLeadPointInput updateLeadPointInput_0 = null)
        {
            bool flag = true;
            Func<bool> func = null;
            if (newLeadPointManuallyInput_0 != null)
            {
                flag = newLeadPointManuallyInput_0.IsAllowedToValidate;
                func = newLeadPointManuallyInput_0.WarnIntersectionAction;
            }
            else if (updateLeadPointInput_0 != null)
            {
                flag = updateLeadPointInput_0.IsAllowedToValidate;
                func = updateLeadPointInput_0.WarnIntersectionAction;
            }
            List<IDrawObject> drawObjects = leadPoint_1.DrawObjects;
            bool flag2 = leadPoint_1.DrawObjects.Any((IDrawObject drawObject8) => drawObject8.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
            double num = 0.0;
            double double_3 = 0.01;
            bool flag3 = false;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> list = new();
            bool flag4 = false;
            bool flag5 = false;
            if (bool_0 && updateLeadPointInput_0 != null && updateLeadPointInput_0.OldLeadPoint != null)
            {
                flag5 = LastCutEdgeHelper.IsLastCutApplied(updateLeadPointInput_0.OldLeadPoint.DrawObjects);
            }
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
            bool flag6 = false;
            if (bool_0 && direction == CommonEnums.eArc3PDirection.kCW)
            {
                flag6 = true;
            }
            else if (!bool_0 && direction == CommonEnums.eArc3PDirection.kCCW)
            {
                flag6 = true;
            }
            if (flag6)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
            closeShapeTool.Id = closeShapeTool_0.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_);
            double num2 = leadPoint_1.LeadInAngle;
            double num3 = leadPoint_1.LeadOutAngle;
            double num4 = leadPoint_1.LeadInLength;
            double num5 = leadPoint_1.LeadOutLength;
            double double_4 = leadPoint_1.LeadInRadius;
            double double_5 = leadPoint_1.LeadOutRadius;
            double double_6 = leadPoint_1.LeadInLength;
            double double_7 = leadPoint_1.LeadOutLength;
            bool flag7 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag8 = leadPoint_1.IsLeadOutAsArcSelected;
            bool flag9 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag10 = leadPoint_1.IsLeadOutAsArcSelected;
            leadPoint_1.CuttingDirection = CommonEnums.eRotationDirection.CCW;
            if (!bool_0)
            {
                leadPoint_1.CuttingDirection = CommonEnums.eRotationDirection.CW;
            }
            if (leadPoint_1.IsModified)
            {
                if (leadPoint_1.LeadInObject != null)
                {
                    switch (leadPoint_1.LeadInObject.ObjectType)
                    {
                        case CommonEnums.eShape.Line:
                            {
                                LineParameter lineParameter = leadPoint_1.LeadInObject.ShapeParam as LineParameter;
                                num4 = lineParameter.Length;
                                IDrawObject drawObject = null;
                                for (int num6 = 0; num6 < list_.Count; num6++)
                                {
                                    bool flag11 = false;
                                    IDrawObject drawObject2 = list_[num6];
                                    UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                                    for (int num7 = 0; num7 < polylinePoints.Length - 1; num7++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints[num7], polylinePoints[num7 + 1], leadPoint_1.LiloPointOnShape, double_2))
                                        {
                                            drawObject = drawObject2;
                                            flag11 = true;
                                            break;
                                        }
                                    }
                                    if (flag11)
                                    {
                                        break;
                                    }
                                }
                                if (drawObject != null && drawObject.ObjectType == CommonEnums.eShape.Line)
                                {
                                    double angle = (drawObject.ShapeParam as LineParameter).Angle;
                                    double num8 = angle - lineParameter.Angle;
                                    num2 = num8;
                                }
                                break;
                            }
                        case CommonEnums.eShape.Arc:
                            {
                                ArcParameter arcParameter = leadPoint_1.LeadInObject.ShapeParam as ArcParameter;
                                double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                                double_4 = arcParameter.Radius;
                                double_6 = arcLenght;
                                break;
                            }
                    }
                }
                if (leadPoint_1.LeadOutObject != null)
                {
                    switch (leadPoint_1.LeadOutObject.ObjectType)
                    {
                        case CommonEnums.eShape.Line:
                            {
                                LineParameter lineParameter2 = leadPoint_1.LeadOutObject.ShapeParam as LineParameter;
                                num5 = lineParameter2.Length;
                                IDrawObject drawObject3 = null;
                                for (int num9 = 0; num9 < list_.Count; num9++)
                                {
                                    bool flag12 = false;
                                    IDrawObject drawObject4 = list_[num9];
                                    UnitPoint[] polylinePoints2 = drawObject4.GetPolylinePoints(isAllPoints: true);
                                    for (int num10 = 0; num10 < polylinePoints2.Length - 1; num10++)
                                    {
                                        if (LineHelper.IsFloatingPointInLine(polylinePoints2[num10], polylinePoints2[num10 + 1], leadPoint_1.LiloPointOnShape, double_2))
                                        {
                                            drawObject3 = drawObject4;
                                            flag12 = true;
                                            break;
                                        }
                                    }
                                    if (flag12)
                                    {
                                        break;
                                    }
                                }
                                if (drawObject3 != null && drawObject3.ObjectType == CommonEnums.eShape.Line)
                                {
                                    double angle2 = (drawObject3.ShapeParam as LineParameter).Angle;
                                    double num11 = 0.0 - angle2 + lineParameter2.Angle;
                                    num3 = num11;
                                }
                                break;
                            }
                        case CommonEnums.eShape.Arc:
                            {
                                ArcParameter arcParameter2 = leadPoint_1.LeadOutObject.ShapeParam as ArcParameter;
                                double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                                double_5 = arcParameter2.Radius;
                                double_7 = arcLenght2;
                                break;
                            }
                    }
                }
            }
            IDrawObject drawObject5 = null;
            int num12 = -1;
            Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_91(list_, unitPoint_0, double_2);
            if (tuple == null)
            {
                return false;
            }
            num12 = tuple.Item1;
            drawObject5 = tuple.Item2;
            if (drawObject5 == null)
            {
                return false;
            }
            Configuration configuration = Configuration.GetConfiguration();
            double num13 = Class208.smethod_1(configuration, !bool_0);
            CommonEnums.eShape eShape_ = ShapeHelper.smethod_97(list_);
            ShapeHelper.smethod_98(eShape_, list_);
            bool flag13 = false;
            while (true)
            {
                if (!bool_0)
                {
                    bool flag14 = false;
                    if (flag2)
                    {
                        OuterCloseShapeLeadPoint.HitWidth = double_2;
                        OuterCloseShapeLeadPoint.IsClickedOnLoop = false;
                        LoopDetails loopDetails = null;
                        List<LoopDetails> loopDetails2 = LeadHelper.GetLoopDetails(closeShapeTool);
                        if (drawObject5.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnLoopObject(drawObject5, loopDetails2);
                            if (loopDetails != null)
                            {
                                flag14 = true;
                            }
                        }
                        else
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(unitPoint_0, loopDetails2, double_2);
                            if (loopDetails != null)
                            {
                                flag14 = true;
                            }
                        }
                        if (flag14)
                        {
                            OuterCloseShapeLeadPoint.IsClickedOnLoop = true;
                        }
                    }
                    if (newLeadPointManuallyInput_0 != null)
                    {
                        UnitPoint unitPoint_1 = UnitPoint.Empty;
                        if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_2, ref unitPoint_1) || flag14)
                        {
                            if (unitPoint_1 == UnitPoint.Empty && flag14)
                            {
                                unitPoint_1 = unitPoint_0;
                            }
                            LeadPoint leadPoint = LeadPointFactory.smethod_11(newLeadPointManuallyInput_0, num12, unitPoint_1);
                            if (leadPoint != null)
                            {
                                LeadHelper.smethod_105(ref leadPoint_1, leadPoint);
                                return true;
                            }
                        }
                    }
                }
                if (!bool_0)
                {
                    if (drawObject5.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                    {
                        return false;
                    }
                    if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                    {
                        flag9 = true;
                        flag10 = true;
                        leadPoint_1.IsLeadInAsArcSelected = true;
                        leadPoint_1.IsLeadOutAsArcSelected = true;
                        if (!flag13 && configuration != null)
                        {
                            if (drawObject5.ObjectType == CommonEnums.eShape.Circle)
                            {
                                double_4 = 2.0 * num13;
                                double_6 = double_4 * 2.0 * 3.14 / 2.0;
                                double_5 = 2.0 * num13;
                                double_7 = double_5 * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                double_4 = 3.0 * num13;
                                double_6 = double_4 * 2.0 * 3.14 / 5.0;
                                double_5 = 3.0 * num13;
                                double_7 = 1.5 * num13;
                            }
                            leadPoint_1.LeadInRadius = double_4;
                            leadPoint_1.LeadOutRadius = double_5;
                            leadPoint_1.LeadInLength = double_6;
                            leadPoint_1.LeadOutLength = double_7;
                        }
                    }
                }
                if (bool_0 && !configuration.UseManualLeadInLeadOutSettings && ShapeHelper.smethod_100(list_, bool_0: true) == CommonEnums.DrawingObjectCollectionType.OnlyLines)
                {
                    UnitPoint unitPoint_2 = UnitPoint.Empty;
                    if (LeadHelper.CanGenerateLeadPointUsingExtensionMethod(drawObject5, unitPoint_0, double_2, ref unitPoint_2))
                    {
                        if (unitPoint_2 == UnitPoint.Empty)
                        {
                            unitPoint_2 = unitPoint_0;
                        }
                        if (newLeadPointManuallyInput_0 != null)
                        {
                            LeadPoint leadPoint2 = LeadPointFactory.smethod_7(newLeadPointManuallyInput_0, num12, unitPoint_2);
                            if (leadPoint2 != null)
                            {
                                LeadHelper.smethod_105(ref leadPoint_1, leadPoint2);
                                leadPoint_1.CamShape.InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                        if (updateLeadPointInput_0 != null)
                        {
                            LeadPoint leadPoint3 = LeadPointFactory.smethod_9(updateLeadPointInput_0, num12, unitPoint_2);
                            if (leadPoint3 != null)
                            {
                                LeadHelper.smethod_105(ref leadPoint_1, leadPoint3);
                                leadPoint_1.CamShape.InvalidateOverlayGeometry();
                                return true;
                            }
                        }
                    }
                }
                if (bool_0 && !configuration.UseManualLeadInLeadOutSettings)
                {
                    flag7 = true;
                    flag8 = true;
                    leadPoint_1.IsLeadInAsArcSelected = true;
                    leadPoint_1.IsLeadOutAsArcSelected = true;
                    flag8 = false;
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    if (!leadPoint_1.IsModified && !flag13 && configuration != null)
                    {
                        double_4 = 3.0 * num13;
                        double_6 = double_4 * 2.0 * 3.14 / 5.0;
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Side;
                        if (newLeadPointManuallyInput_0 != null)
                        {
                            bevelCuttingType = newLeadPointManuallyInput_0.BevelType;
                        }
                        if (updateLeadPointInput_0 != null)
                        {
                            bevelCuttingType = updateLeadPointInput_0.BevelType;
                        }
                        if (bevelCuttingType != BevelCuttingType.Side)
                        {
                            double_7 = 0.0;
                            double_5 = 0.0;
                        }
                        else
                        {
                            flag8 = false;
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            double_7 = CommonConstants.MMScan;
                            double_5 = double_7;
                            num5 = double_7;
                        }
                        leadPoint_1.LeadInRadius = double_4;
                        leadPoint_1.LeadOutRadius = double_5;
                        leadPoint_1.LeadInLength = double_6;
                        leadPoint_1.LeadOutLength = double_7;
                        if (configuration.IsLaserMachine)
                        {
                            smethod_72(ref double_7, ref double_5);
                            smethod_70(leadPoint_1);
                        }
                        if (drawObject5.ObjectType == CommonEnums.eShape.Circle)
                        {
                            if (!configuration.UseManualLeadInLeadOutSettings && !leadPoint_1.IsModified)
                            {
                                CircleParameter circleParameter = (CircleParameter)drawObject5.ShapeParam;
                                double radius = circleParameter.Radius;
                                double num14 = radius * 2.0;
                                if (configuration.IsLaserMachine)
                                {
                                    if (num14 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        double_4 = radius / 2.0;
                                        double_6 = Math.PI * 2.0 * double_4 / 2.0;
                                        leadPoint_1.LeadInRadius = double_4;
                                        leadPoint_1.LeadInLength = double_6;
                                    }
                                }
                                else if (num14.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    double_4 = num14 / 4.0;
                                    double_6 = 0.79 * num14;
                                    leadPoint_1.LeadInRadius = double_4;
                                    leadPoint_1.LeadInLength = double_6;
                                }
                            }
                        }
                        else if (drawObject5.ObjectType == CommonEnums.eShape.Curve && !configuration.UseManualLeadInLeadOutSettings && !leadPoint_1.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject5.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double num15 = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (num15 <= 3.0 * CommonConstants.MMScan)
                                {
                                    double_4 = radius2 / 2.0;
                                    double_6 = Math.PI * 2.0 * double_4 / 2.0;
                                    leadPoint_1.LeadInRadius = double_4;
                                    leadPoint_1.LeadInLength = double_6;
                                }
                            }
                            else if (num15.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                double_4 = num15 / 4.0;
                                double_6 = 0.79 * num15;
                                leadPoint_1.LeadInRadius = double_4;
                                leadPoint_1.LeadInLength = double_6;
                            }
                        }
                    }
                }
                if (flag5)
                {
                    break;
                }
                bool flag15 = false;
                bool flag16 = false;
                if (!bool_0)
                {
                    flag16 = LeadPoint.smethod_3(closeShapeTool_0);
                }
                if (flag16)
                {
                    flag15 = LeadPoint.IsSideAndBevelTransitionApplicable(drawObject5);
                }
                if (flag15)
                {
                    if (bool_0)
                    {
                        flag7 = false;
                        flag8 = false;
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        flag9 = false;
                        flag10 = false;
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        num2 = 90.0;
                        num3 = 45.0;
                    }
                }
                while (true)
                {
                    switch (drawObject5.ObjectType)
                    {
                        case CommonEnums.eShape.Line:
                            {
                                UnitPoint unitPoint_5 = drawObject5.ShapeParam.Points[0];
                                UnitPoint unitPoint_6 = drawObject5.ShapeParam.Points[1];
                                unitPoint = (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero) ? LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref unitPoint_5, ref unitPoint_6, ref unitPoint_0, bool_0: false) : leadPoint_1.LiloPointOnShape;
                                if (unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_6.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_6.Y, double_3))
                                {
                                    if (num12 == list_.Count - 1)
                                    {
                                        num12 = 0;
                                        drawObject5 = list_[0];
                                    }
                                    else
                                    {
                                        num12++;
                                        drawObject5 = list_[num12];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_5.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_5.Y, double_3))
                                {
                                    int count = list_.Count;
                                    IDrawObject drawObject7 = list_[num12];
                                    IDrawObject idrawObject_ = list_[(count + num12 - 1) % count];
                                    LineParameter lineParameter3 = (LineParameter)drawObject7.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject7);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                                    if (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero)
                                    {
                                        leadPoint_1.LiloPointOnShape = lineParameter3.StartPoint;
                                    }
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num38 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint14 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_4, bool_0: false);
                                            double num39 = LineHelper.LineAngle(unitPoint14, leadPoint_1.LiloPointOnShape);
                                            double num20 = (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? (num39 + num38) : (num39 - num38);
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint14, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint14;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num40 = shapeAngle + 180.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num40, bool_0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num40 += 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num40, bool_0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num41 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint15 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), double_5, bool_0: false);
                                            double num42 = LineHelper.LineAngle(unitPoint15, leadPoint_1.LiloPointOnShape);
                                            double num23 = num42 + num41;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                                            {
                                                num23 = num42 - num41;
                                            }
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint15, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint15;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num43 = shapeAngle2 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num43, bool_0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num43 += 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num43, bool_0: true);
                                        }
                                    }
                                    if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        smethod_70(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        func();
                                        if (Class206.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(unitPoint_5, unitPoint_6);
                                    if (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero)
                                    {
                                        leadPoint_1.LiloPointOnShape = unitPoint;
                                    }
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num44 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint16 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool_0: false);
                                            double num45 = LineHelper.LineAngle(unitPoint16, leadPoint_1.LiloPointOnShape);
                                            double num20;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                            {
                                                num20 = num45 - num44;
                                            }
                                            else
                                            {
                                                num45 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, unitPoint16);
                                                num20 = num45 + num44;
                                            }
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint16, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint16;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num20 = num + 180.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                        CloseShapeTool closeShapeTool4 = closeShapeTool_0;
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool closeShapeTool5 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                            if (closeShapeTool5 != null)
                                            {
                                                closeShapeTool5.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool4 = closeShapeTool5;
                                            }
                                        }
                                        if (!closeShapeTool4.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num20 += 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_5 == 0.0 || double_7 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num46 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint17 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool_0: false);
                                            double num47 = LineHelper.LineAngle(unitPoint17, leadPoint_1.LiloPointOnShape);
                                            double num23;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                            {
                                                num23 = num47 + num46;
                                            }
                                            else
                                            {
                                                num47 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, unitPoint17);
                                                num23 = num47 - num46;
                                            }
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint17, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint17;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                        CloseShapeTool closeShapeTool6 = closeShapeTool_0;
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool closeShapeTool7 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                            if (closeShapeTool7 != null)
                                            {
                                                closeShapeTool7.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool6 = closeShapeTool7;
                                            }
                                        }
                                        if (!closeShapeTool6.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num23 += 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                        }
                                    }
                                    if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        smethod_70(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        func();
                                        if (Class206.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (flag3)
                                    {
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint_6)
                                        {
                                            IsGenerated = drawObject5.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject5.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject5.ShapeParam.Bevel),
                                            IsLastCut = drawObject5.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_5, unitPoint)
                                        {
                                            IsGenerated = drawObject5.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject5.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject5.ShapeParam.Bevel),
                                            IsLastCut = drawObject5.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject5.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        flag4 = true;
                                    }
                                }
                                goto IL_28ee;
                            }
                        case CommonEnums.eShape.Curve:
                            {
                                bool flag17 = false;
                                CurveTool curveTool = (CurveTool)drawObject5;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, unitPoint_0, 0.0001);
                                bool flag18;
                                if (!(flag18 = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, double_2)))
                                {
                                    flag18 = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, double_3);
                                }
                                if (flag18)
                                {
                                    if (num12 == list_.Count - 1)
                                    {
                                        num12 = 0;
                                        drawObject5 = list_[0];
                                    }
                                    else
                                    {
                                        num12++;
                                        drawObject5 = list_[num12];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, double_3))
                                {
                                    unitPoint = curveParam.StartPoint;
                                    num = curveParam.StartAngle;
                                    flag17 = true;
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(curveParam.CenterPoint, unitPoint);
                                }
                                leadPoint_1.LiloPointOnShape = unitPoint;
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref double_4, ref double_6);
                                            leadPoint_1.LeadInRadius = double_4;
                                            leadPoint_1.LeadInLength = double_6;
                                        }
                                        bool flag19 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num29 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint6 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag19 ? (num + 180.0) : num), double_4, bool_0: false);
                                            double num20 = flag19 ? (num - num29) : (num + 180.0 - num29);
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint6, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint6;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        if (flag16 && flag15)
                                        {
                                            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                            if (closeShapeTool2 != null)
                                            {
                                                closeShapeTool2.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                        }
                                        double num20 = num - 90.0 - num2;
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                                        {
                                            num20 += 180.0;
                                        }
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                    }
                                    if (flag8)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            CloseShapeTool closeShapeTool_1 = closeShapeTool;
                                            if (flag16 && flag15)
                                            {
                                                CloseShapeTool closeShapeTool3 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                                if (closeShapeTool3 != null)
                                                {
                                                    closeShapeTool3.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                    closeShapeTool_1 = closeShapeTool3;
                                                }
                                            }
                                            bool flag20 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_1, curveTool);
                                            double num30 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint7 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag20 ? (num + 180.0) : num), double_5, bool_0: false);
                                            double num23 = flag20 ? (num + num30) : (num + 180.0 + num30);
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint7, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint7;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + 90.0 + num3;
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                                        {
                                            num23 += 180.0;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        bool flag21 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num31 = double_6 * 360.0 / (Math.PI * 2.0 * double_4);
                                            UnitPoint unitPoint8 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag21 ? num : (num + 180.0)), double_4, bool_0: false);
                                            double num20 = flag21 ? (num + 180.0 - num31) : (num - num31);
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint8, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint8;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 * 360.0 / (Math.PI * 2.0 * double_4);
                                        }
                                        double num20 = num + 90.0 - num2;
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
                                        {
                                            num20 += 180.0;
                                        }
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            bool flag22 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool, curveTool);
                                            double num32 = double_7 * 360.0 / (Math.PI * 2.0 * double_5);
                                            UnitPoint unitPoint9 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag22 ? num : (num + 180.0)), double_5, bool_0: false);
                                            double num23 = flag22 ? (num + 180.0 + num32) : (num + num32);
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint9, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint9;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 * 360.0 / (Math.PI * 2.0 * double_5);
                                        }
                                        double num23 = num - 90.0 + num3;
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
                                        {
                                            num23 += 180.0;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                    }
                                }
                                if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3 && func != null)
                                {
                                    func();
                                    if (Class206.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3 && !flag17)
                                {
                                    CurveParameter curveParameter2 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, leadPoint_1.LiloPointOnShape, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
                                    curveParameter2.IsGenerated = curveTool.CurveParam.IsGenerated;
                                    curveParameter2.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                                    curveParameter2.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                                    curveParameter2.IsLastCut = curveTool.CurveParam.IsLastCut;
                                    curveParameter2.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter curveParameter3 = curveParameter2;
                                    CurveParameter curveParameter4 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, leadPoint_1.LiloPointOnShape, curveTool.CurveParam.Direction);
                                    curveParameter4.IsGenerated = curveTool.CurveParam.IsGenerated;
                                    curveParameter4.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                                    curveParameter4.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                                    curveParameter4.IsLastCut = curveTool.CurveParam.IsLastCut;
                                    curveParameter4.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter curveParameter5 = curveParameter4;
                                    if (Math.Abs(curveParameter3.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle) || Math.Abs(curveParameter5.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle))
                                    {
                                        if (num12 == list_.Count - 1)
                                        {
                                            num12 = 0;
                                            drawObject5 = list_[0];
                                        }
                                        else
                                        {
                                            num12++;
                                            drawObject5 = list_[num12];
                                        }
                                        break;
                                    }
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter3));
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter5));
                                    flag4 = true;
                                }
                                goto IL_28ee;
                            }
                        case CommonEnums.eShape.Circle:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject5.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, unitPoint_0, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, bool_0: true);
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject5, ref double_4, ref double_6);
                                            leadPoint_1.LeadInRadius = double_4;
                                            leadPoint_1.LeadInLength = double_6;
                                        }
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num33 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint10 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_4, bool_0: false);
                                            double num20 = num - num33;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint10, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint10;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num2 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                        }
                                        double num20 = num - 90.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                    }
                                    if (leadPoint_1.IsLeadOutAsArcSelected)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            double num34 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint11 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_5, bool_0: false);
                                            double num23 = num + num34;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint11, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint11;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag13 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                        }
                                        double num23 = num + 90.0 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        if (double_6 != 0.0 && double_4 != 0.0)
                                        {
                                            double num35 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                            UnitPoint unitPoint12 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_4, bool_0: false);
                                            double num20 = num - num35 + 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint12, double_4, num20, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint12;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num20 = num + 90.0 - num2;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num20, bool_0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_5 != 0.0 && double_7 != 0.0)
                                        {
                                            double num36 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                            UnitPoint unitPoint13 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_5, bool_0: false);
                                            double num23 = num + num36 + 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint13, double_5, num23, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint13;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num23 = num - 90.0 + num3;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num5, num23, bool_0: true);
                                    }
                                }
                                if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3 && func != null)
                                {
                                    func();
                                    if (Class206.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3)
                                {
                                    double num37 = num + 180.0;
                                    CommonEnums.eArc3PDirection direction2 = bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                    CurveParameter curveParameter6 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num, num37);
                                    curveParameter6.Direction = direction2;
                                    curveParameter6.IsGenerated = circleParameter2.IsGenerated;
                                    curveParameter6.IsConvertedToNormal = circleParameter2.IsConvertedToNormal;
                                    curveParameter6.Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel);
                                    curveParameter6.IsLastCut = circleParameter2.IsLastCut;
                                    curveParameter6.CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter shapeParam = curveParameter6;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
                                    CurveParameter curveParameter7 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num37, num);
                                    curveParameter7.Direction = direction2;
                                    curveParameter7.IsGenerated = circleParameter2.IsGenerated;
                                    curveParameter7.IsConvertedToNormal = circleParameter2.IsConvertedToNormal;
                                    curveParameter7.Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel);
                                    curveParameter7.IsLastCut = circleParameter2.IsLastCut;
                                    curveParameter7.CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter shapeParam2 = curveParameter7;
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                                    flag4 = true;
                                }
                                goto IL_28ee;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints3 = drawObject5.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int num48 = 0; num48 < polylinePoints3.Length - 1; num48++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints3[num48], polylinePoints3[num48 + 1], unitPoint_0, double_2))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints3[num48], polylinePoints3[num48 + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints3[num48], polylinePoints3[num48 + 1], unitPoint_0, bool_0: false);
                                        count2 = num48;
                                        break;
                                    }
                                }
                                double num20;
                                double num23;
                                if (bool_0)
                                {
                                    num20 = 180.0 + num - num2;
                                    num23 = num + num3;
                                }
                                else
                                {
                                    num20 = 180.0 + num - num2;
                                    num23 = num + num3;
                                }
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_6, num20, bool_0: true);
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_7, num23, bool_0: true);
                                if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                if (!flag3)
                                {
                                    flag3 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                }
                                if (!flag3 && func != null)
                                {
                                    func();
                                    if (Class206.bool_3)
                                    {
                                        flag3 = true;
                                    }
                                }
                                if (flag3)
                                {
                                    List<UnitPoint> list4 = new();
                                    list4.Add(unitPoint);
                                    list4.AddRange(polylinePoints3.Skip(count2));
                                    UnitPoint[] P = list4.ToArray();
                                    PolyLineParameter shapeParam3 = new(ref P);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam3));
                                    list4.Clear();
                                    list4.AddRange(polylinePoints3.Take(count2));
                                    list4.Add(unitPoint);
                                    P = list4.ToArray();
                                    shapeParam3 = new PolyLineParameter(ref P);
                                    list.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam3));
                                    flag4 = true;
                                }
                                goto IL_28ee;
                            }
                        case CommonEnums.eShape.Ellipse:
                            {
                                EllipseTool ellipseTool = drawObject5 as EllipseTool;
                                CommonEnums.eArc3PDirection eArc3PDirection_ = bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint_0);
                                double num16 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                                num16 += CommonConstants.MMScan;
                                List<IDrawObject> list2 = new();
                                list2 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                                list2 = ShapeHelper.ArrangeShapesInContinuousOrder(list2, eArc3PDirection_);
                                IDrawObject ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list2, num16, ellipseTool.EllipseParam.CenterPoint, num);
                                if (ellipsePolyLineAtAngle != null)
                                {
                                    IDrawObject drawObject6 = ellipsePolyLineAtAngle;
                                    int num17 = list2.IndexOf(ellipsePolyLineAtAngle);
                                    if (num17 != -1)
                                    {
                                        num17 = (num17 == 0) ? (list2.Count - 1) : (num17 - 1);
                                        drawObject6 = list2[num17];
                                    }
                                    leadPoint_1.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                                    UnitPoint unitPoint_3 = drawObject6.ShapeParam.Points[0];
                                    UnitPoint unitPoint_4 = drawObject6.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(unitPoint_3, unitPoint_4);
                                    if (bool_0)
                                    {
                                        if (flag7)
                                        {
                                            if (double_6 != 0.0 && double_4 != 0.0)
                                            {
                                                double num18 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool_0: false);
                                                double num19 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                                                double num20 = num19 - num18;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_4, num20, bool_0: true);
                                                leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                        if (leadPoint_1.IsLeadOutAsArcSelected)
                                        {
                                            if (double_5 != 0.0 && double_7 != 0.0)
                                            {
                                                double num21 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool_0: false);
                                                double num22 = LineHelper.LineAngle(unitPoint3, leadPoint_1.LiloPointOnShape);
                                                double num23 = num22 + num21;
                                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_5, num23, bool_0: true);
                                                leadPoint_1.LeadOutArcCenterPoint = unitPoint3;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (flag9)
                                        {
                                            if (double_6 != 0.0 && double_4 != 0.0)
                                            {
                                                double num24 = double_6 / (Math.PI * 2.0 * double_4) * 360.0;
                                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_4, bool_0: false);
                                                double num25 = LineHelper.LineAngle(unitPoint4, leadPoint_1.LiloPointOnShape);
                                                double num20 = num25 - num24;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_4, num20, bool_0: true);
                                                leadPoint_1.LeadInArcCenterPoint = unitPoint4;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                        if (flag10)
                                        {
                                            if (double_5 != 0.0 && double_7 != 0.0)
                                            {
                                                double num26 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                                                UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool_0: false);
                                                double num27 = LineHelper.LineAngle(unitPoint5, leadPoint_1.LiloPointOnShape);
                                                double num23 = num27 + num26;
                                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint5, double_5, num23, bool_0: true);
                                                leadPoint_1.LeadOutArcCenterPoint = unitPoint5;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        smethod_70(leadPoint_1);
                                    }
                                    flag3 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_1, bool_0);
                                    if (!flag3 && func != null)
                                    {
                                        func();
                                        if (Class206.bool_3)
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (flag3)
                                    {
                                        int num28 = list2.IndexOf(ellipsePolyLineAtAngle);
                                        list.Add(ellipsePolyLineAtAngle);
                                        if (num28 != list2.Count - 1)
                                        {
                                            list.AddRange(list2.Skip(num28 + 1));
                                        }
                                        if (num28 > 0)
                                        {
                                            list.AddRange(list2.Take(num28));
                                        }
                                    }
                                    goto IL_28ee;
                                }
                                return false;
                            }
                        IL_28ee:
                            if (flag3)
                            {
                                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                                switch (drawObject5.ObjectType)
                                {
                                    default:
                                        if (flag4)
                                        {
                                            closeShapeTool.CloseShapeParam.DrawingObjects.Add(list[0]);
                                            if (num12 != list_.Count - 1)
                                            {
                                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Skip(num12 + 1));
                                            }
                                            if (num12 > 0)
                                            {
                                                closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Take(num12));
                                            }
                                            closeShapeTool.CloseShapeParam.DrawingObjects.Add(list[1]);
                                        }
                                        else
                                        {
                                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Skip(num12));
                                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_.Take(num12));
                                        }
                                        break;
                                    case CommonEnums.eShape.Ellipse:
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                        break;
                                    case CommonEnums.eShape.Circle:
                                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                                        break;
                                }
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool.CloseShapeParam.DrawingObjects);
                                if (flag16)
                                {
                                    List<IDrawObject> list3 = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint_1.DrawObjects, leadPoint_1.CuttingDirection, bool_2: true, bool_3: false);
                                    if (list3 == null)
                                    {
                                        flag3 = false;
                                    }
                                    if (flag3)
                                    {
                                        leadPoint_1.DrawObjects.Clear();
                                        leadPoint_1.DrawObjects.AddRange(list3);
                                        flag3 = smethod_69(leadPoint_1);
                                    }
                                    if (!flag3)
                                    {
                                        return false;
                                    }
                                }
                                if (LeadHelper.smethod_108(leadPoint_1))
                                {
                                    LeadHelper.smethod_110(leadPoint_1, num13, configuration.IsLaserMachine);
                                }
                                if (leadPoint_1.IsGeneratedBasedOnNewStrategy)
                                {
                                    leadPoint_1.IsGeneratedBasedOnNewStrategy = false;
                                }
                            }
                            if (bool_0 || updateLeadPointInput_0 == null || !updateLeadPointInput_0.OldLeadPoint.IsGeneratedBasedOnNewStrategy || flag3 || flag13)
                            {
                                if (flag3 && configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                return flag3;
                            }
                            goto end_IL_1377;
                    }
                    continue;
                end_IL_1377:
                    break;
                }
                flag13 = true;
            }
            LeadPoint leadPoint4 = LeadPointFactory.smethod_8(updateLeadPointInput_0);
            if (leadPoint4 == null)
            {
                return false;
            }
            LeadHelper.smethod_105(ref leadPoint_1, leadPoint4);
            return true;
        }

        internal static void smethod_2(List<LoopDetails> list_0, LoopDetails loopDetails_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<IDrawObject> list_1)
        {
            LeadHelper.RemoveLoops(list_0, closeShapeTool_0.CloseShapeParam.DrawingObjects);
            LeadHelper.RemoveLoops(list_0, closeShapeTool_1.CloseShapeParam.DrawingObjects);
            LeadHelper.RemoveLoops(list_0, list_1);
            loopDetails_0 = null;
            LeadHelper.AddLoops(list_0, loopDetails_0, closeShapeTool_0.CloseShapeParam.DrawingObjects);
            LeadHelper.AddLoops(list_0, loopDetails_0, closeShapeTool_1.CloseShapeParam.DrawingObjects);
            LeadHelper.AddLoops(list_0, loopDetails_0, list_1);
            closeShapeTool_1.InvalidateContourRegion();
        }

        public static bool GetOuterCloseShapeLeadPointForCuttingDirection(LeadPoint leadPoint_1, UpdateLeadPointInput updateLeadPointInput_0, ref bool bool_0, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, bool bool_1, bool bool_2, double double_2, bool bool_3 = false)
        {
            CloseShapeTool closeShapeTool = leadPoint_1.OriginalDrawObject as CloseShapeTool;
            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects);
            bool flag = closeShapeTool.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Ellipse;
            bool flag2 = closeShapeTool2.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Circle;
            string id = closeShapeTool2.Id;
            bool bool_4 = updateLeadPointInput_0.IsAllowedToValidate;
            List<IDrawObject> collection = ShapeHelper.ConvertShapesToLinesAndCurves(leadPoint_1.DrawObjects);
            List<IDrawObject> list_ = updateLeadPointInput_0.OldLeadPoint.DrawObjects.CloneWithSameId();
            mOldLeadPoint = updateLeadPointInput_0.OldLeadPoint;
            CloseShapeTool closeShapeTool3 = (CloseShapeTool)closeShapeTool2.Clone();
            IDrawObject idrawObject_ = list_.First();
            IDrawObject idrawObject_2 = list_.Last();
            bool_2 = IsBisectPoint(idrawObject_, idrawObject_2, updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape);
            bool flag3;
            if (bool_2)
            {
                list_ = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
                collection = closeShapeTool.CloseShapeParam.DrawingObjects.CloneWithSameId();
                collection = ShapeHelper.ConvertShapesToLinesAndCurves(collection);
                ShapeHelper.ReverseShapes(ref list_);
                closeShapeTool3.Id = id;
                closeShapeTool3.CloseShapeParam.DrawingObjects.Clear();
                leadPoint_1.CuttingDrawingObjects.Clear();
                closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                if (flag)
                {
                    closeShapeTool3.CloseShapeParam.DrawingObjects.AddRange(list_);
                    leadPoint_1.CuttingDrawingObjects.AddRange(list_);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_);
                }
                else
                {
                    closeShapeTool3.CloseShapeParam.DrawingObjects.AddRange(collection);
                    leadPoint_1.CuttingDrawingObjects.AddRange(collection);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(collection);
                }
                Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_91(collection, updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape, double_2);
                if (tuple == null)
                {
                    return false;
                }
                int item = tuple.Item1;
                flag3 = (!flag) ? smethod_7(updateLeadPointInput_0, closeShapeTool3.CloseShapeParam.DrawingObjects, item, collection, closeShapeTool2, closeShapeTool3, ref leadPoint_1, ref bool_4, ref bool_0, bool_1, bool_2, CuttingOrderHelper.smethod_34()) : smethod_1(leadPoint_1, closeShapeTool3, ref updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape, bool_0: false, double_2);
            }
            else
            {
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                {
                    ShapeHelper.ReverseShapes(ref list_);
                }
                closeShapeTool3.Id = id;
                closeShapeTool3.CloseShapeParam.DrawingObjects.Clear();
                leadPoint_1.CuttingDrawingObjects.Clear();
                closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                if (flag2)
                {
                    closeShapeTool3.CloseShapeParam.DrawingObjects.AddRange(collection);
                    leadPoint_1.CuttingDrawingObjects.AddRange(collection);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(collection);
                }
                else
                {
                    closeShapeTool3.CloseShapeParam.DrawingObjects.AddRange(list_);
                    leadPoint_1.CuttingDrawingObjects.AddRange(list_);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_);
                }
                if (flag)
                {
                    return smethod_1(leadPoint_1, closeShapeTool3, ref updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape, bool_0: false, double_2);
                }
                flag3 = smethod_7(updateLeadPointInput_0, closeShapeTool3.CloseShapeParam.DrawingObjects, 0, list_, closeShapeTool2, closeShapeTool3, ref leadPoint_1, ref bool_4, ref bool_0, bool_1, bool_2, CuttingOrderHelper.smethod_34());
            }
            if (!flag3)
            {
                flag3 = MoveLeadInLeadOutPointsWithOriginalShapesV2(leadPoint_1, updateLeadPointInput_0.TargetShape as CloseShapeTool, closeShapeTool3, ref leadPoint_1.LiloPointOnShape, bool_0: false, double_2, null, updateLeadPointInput_0);
            }
            if (bool_3 && flag3)
            {
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(leadPoint_1.DrawObjects, leadPoint_1.LeadCuttingDirection.ManualCuttingDirection, bool_2: true, bool_3: false);
                if (list == null)
                {
                    throw new LeadPointFailedException();
                }
            }
            mOldLeadPoint = null;
            return flag3;
        }

        public static bool MoveLeadInLeadOutPointsWithOriginalShapesV2(LeadPoint leadPoint_1, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref UnitPoint unitPoint_0, bool bool_0, double double_2, NewLeadPointManuallyInput newLeadPointManuallyInput_0 = null, UpdateLeadPointInput updateLeadPointInput_0 = null)
        {
            bool flag = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Ellipse;
            bool flag2 = true;
            Func<bool> func = null;
            if (newLeadPointManuallyInput_0 != null)
            {
                flag2 = newLeadPointManuallyInput_0.IsAllowedToValidate;
                func = newLeadPointManuallyInput_0.WarnIntersectionAction;
            }
            else if (updateLeadPointInput_0 != null)
            {
                flag2 = updateLeadPointInput_0.IsAllowedToValidate;
                func = updateLeadPointInput_0.WarnIntersectionAction;
            }
            List<IDrawObject> list = (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.CloneWithSameId() : leadPoint_1.DrawObjects;
            bool flag3 = leadPoint_1.DrawObjects.Any((IDrawObject drawObject4) => drawObject4.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
            double num = 0.0;
            double double_3 = 0.01;
            bool flag4 = false;
            UnitPoint unitPoint = UnitPoint.Empty;
            List<IDrawObject> list2 = new();
            bool flag5 = false;
            bool flag6 = false;
            if (bool_0 && updateLeadPointInput_0 != null && updateLeadPointInput_0.OldLeadPoint != null)
            {
                flag6 = LastCutEdgeHelper.IsLastCutApplied(updateLeadPointInput_0.OldLeadPoint.DrawObjects);
            }
            List<IDrawObject> list3 = list;
            double double_4 = leadPoint_1.LeadInAngle;
            double double_5 = leadPoint_1.LeadOutAngle;
            double double_6 = leadPoint_1.LeadInLength;
            double double_7 = leadPoint_1.LeadOutLength;
            double double_8 = leadPoint_1.LeadInRadius;
            double double_9 = leadPoint_1.LeadOutRadius;
            double double_10 = leadPoint_1.LeadInLength;
            double double_11 = leadPoint_1.LeadOutLength;
            bool flag7 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag8 = leadPoint_1.IsLeadOutAsArcSelected;
            bool flag9 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag10 = leadPoint_1.IsLeadOutAsArcSelected;
            leadPoint_1.CuttingDirection = CommonEnums.eRotationDirection.CCW;
            if (!bool_0)
            {
                leadPoint_1.CuttingDirection = CommonEnums.eRotationDirection.CW;
            }
            if (leadPoint_1.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_1, list3, ref double_8, ref double_10, ref double_6, ref double_4, ref double_9, ref double_11, ref double_7, ref double_5);
            }
            IDrawObject drawObject = null;
            int num2 = -1;
            Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_91(list3, unitPoint_0, double_2);
            if (tuple == null)
            {
                return false;
            }
            num2 = tuple.Item1;
            drawObject = tuple.Item2;
            if (drawObject == null)
            {
                return false;
            }
            Configuration configuration = null;
            if (newLeadPointManuallyInput_0 != null)
            {
                configuration = newLeadPointManuallyInput_0.Configuration;
            }
            if (updateLeadPointInput_0 != null)
            {
                configuration = updateLeadPointInput_0.Configuration;
            }
            double num3 = Class208.smethod_1(configuration, !bool_0);
            CommonEnums.eShape eShape_ = ShapeHelper.smethod_97(list3);
            ShapeHelper.smethod_98(eShape_, list3);
            bool flag11 = false;
            while (true)
            {
                if (!bool_0)
                {
                    bool flag12 = false;
                    if (flag3)
                    {
                        OuterCloseShapeLeadPoint.HitWidth = double_2;
                        OuterCloseShapeLeadPoint.IsClickedOnLoop = false;
                        LoopDetails loopDetails = null;
                        List<LoopDetails> loopDetails2 = LeadHelper.GetLoopDetails(closeShapeTool_1);
                        if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnLoopObject(drawObject, loopDetails2);
                            if (loopDetails != null)
                            {
                                flag12 = true;
                            }
                        }
                        else
                        {
                            loopDetails = LeadHelper.FindLoopBasedOnPoint(unitPoint_0, loopDetails2, double_2);
                            if (loopDetails != null)
                            {
                                flag12 = true;
                            }
                        }
                        if (flag12)
                        {
                            OuterCloseShapeLeadPoint.IsClickedOnLoop = true;
                        }
                    }
                    if (updateLeadPointInput_0 != null && updateLeadPointInput_0.OldLeadPoint.IsGeneratedBasedOnNewStrategy)
                    {
                        if (!leadPoint_1.IsModified || updateLeadPointInput_0.OldLeadPoint.IsGeneratedBasedOnNewStrategy)
                        {
                            if (!flag11)
                            {
                                LeadHelper.smethod_104(ref leadPoint_1, updateLeadPointInput_0.Configuration.DefaultLeadSettings);
                            }
                            else
                            {
                                LeadHelper.smethod_104(ref leadPoint_1, updateLeadPointInput_0.Configuration.AlternativeLeadSettings);
                            }
                        }
                        leadPoint_1.CuttingDirection = CommonEnums.eRotationDirection.CW;
                        double_4 = leadPoint_1.LeadInAngle;
                        double_5 = leadPoint_1.LeadOutAngle;
                        double_6 = leadPoint_1.LeadInLength;
                        double_7 = leadPoint_1.LeadOutLength;
                        double_8 = leadPoint_1.LeadInRadius;
                        double_9 = leadPoint_1.LeadOutRadius;
                        double_10 = leadPoint_1.LeadInLength;
                        double_11 = leadPoint_1.LeadOutLength;
                        flag7 = leadPoint_1.IsLeadInAsArcSelected;
                        flag8 = leadPoint_1.IsLeadOutAsArcSelected;
                        flag9 = leadPoint_1.IsLeadInAsArcSelected;
                        flag10 = leadPoint_1.IsLeadOutAsArcSelected;
                    }
                }
                if (!bool_0)
                {
                    if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                    {
                        return false;
                    }
                    if ((!leadPoint_1.IsModified || updateLeadPointInput_0.OldLeadPoint.IsGeneratedBasedOnNewStrategy) && !configuration.UseManualLeadInLeadOutSettings)
                    {
                        flag9 = true;
                        flag10 = true;
                        leadPoint_1.IsLeadInAsArcSelected = true;
                        leadPoint_1.IsLeadOutAsArcSelected = true;
                        if (!flag11 && configuration != null)
                        {
                            if (drawObject.ObjectType == CommonEnums.eShape.Circle)
                            {
                                double_8 = 2.0 * num3;
                                double_10 = double_8 * 2.0 * 3.14 / 2.0;
                                double_9 = 2.0 * num3;
                                double_11 = double_9 * 2.0 * 3.14 / 4.0;
                            }
                            else
                            {
                                double_8 = 3.0 * num3;
                                double_10 = double_8 * 2.0 * 3.14 / 5.0;
                                double_9 = 3.0 * num3;
                                double_11 = 1.5 * num3;
                            }
                            leadPoint_1.LeadInRadius = double_8;
                            leadPoint_1.LeadOutRadius = double_9;
                            leadPoint_1.LeadInLength = double_10;
                            leadPoint_1.LeadOutLength = double_11;
                        }
                    }
                }
                if (bool_0 && !configuration.UseManualLeadInLeadOutSettings)
                {
                    flag7 = true;
                    flag8 = true;
                    leadPoint_1.IsLeadInAsArcSelected = true;
                    leadPoint_1.IsLeadOutAsArcSelected = true;
                    flag8 = false;
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    if (!leadPoint_1.IsModified && !flag11 && configuration != null)
                    {
                        double_8 = 3.0 * num3;
                        double_10 = double_8 * 2.0 * 3.14 / 5.0;
                        BevelCuttingType bevelCuttingType = BevelCuttingType.Side;
                        if (newLeadPointManuallyInput_0 != null)
                        {
                            bevelCuttingType = newLeadPointManuallyInput_0.BevelType;
                        }
                        if (updateLeadPointInput_0 != null)
                        {
                            bevelCuttingType = updateLeadPointInput_0.BevelType;
                        }
                        if (bevelCuttingType != BevelCuttingType.Side)
                        {
                            double_11 = 0.0;
                            double_9 = 0.0;
                        }
                        else
                        {
                            flag8 = false;
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            double_11 = CommonConstants.MMScan;
                            double_9 = double_11;
                            double_7 = double_11;
                        }
                        leadPoint_1.LeadInRadius = double_8;
                        leadPoint_1.LeadOutRadius = double_9;
                        leadPoint_1.LeadInLength = double_10;
                        leadPoint_1.LeadOutLength = double_11;
                        if (configuration.IsLaserMachine)
                        {
                            smethod_72(ref double_11, ref double_9);
                            smethod_70(leadPoint_1);
                        }
                        Configuration configuration2 = Configuration.GetConfiguration();
                        if (IsValidConfigurationForInnnerLeadOutZero(configuration2.MachineId, configuration2.MaterialId, configuration2.MaterialTypeId, configuration2.MaterialThicknessId))
                        {
                            double_11 = 0.0;
                            double_9 = leadPoint_1.LeadOutRadius = 0.0;
                            leadPoint_1.LeadOutLength = double_11;
                        }
                        if (drawObject.ObjectType == CommonEnums.eShape.Circle)
                        {
                            if (!configuration.UseManualLeadInLeadOutSettings && !leadPoint_1.IsModified)
                            {
                                CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                                double radius = circleParameter.Radius;
                                double num4 = radius * 2.0;
                                if (configuration.IsLaserMachine)
                                {
                                    if (num4 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        double_8 = radius / 2.0;
                                        double_10 = Math.PI * 2.0 * double_8 / 2.0;
                                        leadPoint_1.LeadInRadius = double_8;
                                        leadPoint_1.LeadInLength = double_10;
                                    }
                                }
                                else if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    double_8 = num4 / 4.0;
                                    double_10 = 0.79 * num4;
                                    leadPoint_1.LeadInRadius = double_8;
                                    leadPoint_1.LeadInLength = double_10;
                                }
                            }
                        }
                        else if (drawObject.ObjectType == CommonEnums.eShape.Curve && !configuration.UseManualLeadInLeadOutSettings && !leadPoint_1.IsModified)
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                            double radius2 = curveParameter.Radius;
                            double num5 = radius2 * 2.0;
                            if (configuration.IsLaserMachine)
                            {
                                if (num5 <= 3.0 * CommonConstants.MMScan)
                                {
                                    double_8 = radius2 / 2.0;
                                    double_10 = Math.PI * 2.0 * double_8 / 2.0;
                                    leadPoint_1.LeadInRadius = double_8;
                                    leadPoint_1.LeadInLength = double_10;
                                }
                            }
                            else if (num5.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                double_8 = num5 / 4.0;
                                double_10 = 0.79 * num5;
                                leadPoint_1.LeadInRadius = double_8;
                                leadPoint_1.LeadInLength = double_10;
                            }
                        }
                    }
                }
                if (flag6)
                {
                    break;
                }
                bool flag13 = false;
                bool flag14 = false;
                if (!bool_0)
                {
                    flag14 = LeadPoint.smethod_3(closeShapeTool_0);
                }
                if (flag14)
                {
                    flag13 = LeadPoint.IsSideAndBevelTransitionApplicable(drawObject);
                }
                if (flag13)
                {
                    if (bool_0)
                    {
                        flag7 = false;
                        flag8 = false;
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                    }
                    else
                    {
                        flag9 = false;
                        flag10 = false;
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        double_4 = 90.0;
                        double_5 = 45.0;
                    }
                }
                while (true)
                {
                    switch (drawObject.ObjectType)
                    {
                        case CommonEnums.eShape.Line:
                            {
                                UnitPoint unitPoint_3 = drawObject.ShapeParam.Points[0];
                                UnitPoint unitPoint_4 = drawObject.ShapeParam.Points[1];
                                unitPoint = LineHelper.NearestPointOnLineShortExtendedWithoutCastingToFloat(ref unitPoint_3, ref unitPoint_4, ref unitPoint_0, bool_0: false);
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_4.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_4.Y, double_3))
                                {
                                    if (num2 == list3.Count - 1)
                                    {
                                        num2 = 0;
                                        drawObject = list3[0];
                                    }
                                    else
                                    {
                                        num2++;
                                        drawObject = list3[num2];
                                    }
                                    break;
                                }
                                if (!flag && unitPoint.X.AbsoluteEqualsInPrecision(unitPoint_3.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(unitPoint_3.Y, double_3))
                                {
                                    int count = list3.Count;
                                    IDrawObject drawObject3 = list3[num2];
                                    IDrawObject idrawObject_ = list3[(count + num2 - 1) % count];
                                    LineParameter lineParameter = (LineParameter)drawObject3.ShapeParam;
                                    double shapeAngle = ShapeHelper.GetShapeAngle(drawObject3);
                                    double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                                    leadPoint_1.LiloPointOnShape = lineParameter.StartPoint;
                                    while (true)
                                    {
                                        if ((!flag9 || bool_0) && (!flag7 || !bool_0))
                                        {
                                            double num19 = shapeAngle + 180.0 - double_4;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_6, num19, bool_0: true);
                                            if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead))
                                            {
                                                num19 += 180.0;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_6, num19, bool_0: true);
                                            }
                                            if (!leadPoint_1.IsModified || mOldLeadPoint.LeadInObject.ObjectType != CommonEnums.eShape.Arc || flag9)
                                            {
                                                break;
                                            }
                                            LeadPoint leadPoint = leadPoint_1;
                                            flag9 = true;
                                            leadPoint.IsLeadInAsArcSelected = true;
                                            continue;
                                        }
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num20 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                            UnitPoint unitPoint6 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_8, bool_0: false);
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                            {
                                                unitPoint6 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle - 90.0), double_8, bool_0: false);
                                            }
                                            double num21 = LineHelper.LineAngle(unitPoint6, leadPoint_1.LiloPointOnShape);
                                            double num10 = num21 - num20;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                            {
                                                num10 = num21 + num20;
                                            }
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint6, double_8, num10, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint6;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        break;
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_9 == 0.0 || double_11 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_9 == 0.0 || double_11 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num22 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                            UnitPoint unitPoint7 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), double_9, bool_0: false);
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                            {
                                                unitPoint7 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 - 90.0), double_9, bool_0: false);
                                            }
                                            double num23 = LineHelper.LineAngle(unitPoint7, leadPoint_1.LiloPointOnShape);
                                            double num13 = num23 + num22;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                            {
                                                num13 = num23 - num22;
                                            }
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint7, double_9, num13, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint7;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            double_5 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                        }
                                        double num24 = shapeAngle2 + double_5;
                                        if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                        {
                                            num24 = shapeAngle2 - double_5;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_7, num24, bool_0: true);
                                        if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num24 += 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_7, num24, bool_0: true);
                                        }
                                    }
                                    if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        smethod_70(leadPoint_1);
                                    }
                                    flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0);
                                    if (!flag4 && func != null)
                                    {
                                        func();
                                        if (Class206.bool_3)
                                        {
                                            flag4 = true;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadCuttingDirection.ManualCuttingDirection = updateLeadPointInput_0.ManualCuttingDirection;
                                            updateLeadPointInput_0.Validity.IsAllowedToContinue = false;
                                            updateLeadPointInput_0.IsAllowedToValidate = false;
                                        }
                                    }
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(unitPoint_3, unitPoint_4);
                                    leadPoint_1.LiloPointOnShape = unitPoint;
                                    if ((flag9 && !bool_0) || (flag7 && bool_0))
                                    {
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num25 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                            UnitPoint unitPoint8 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_8, bool_0: false);
                                            double num26 = LineHelper.LineAngle(unitPoint8, leadPoint_1.LiloPointOnShape);
                                            double num10 = num26 - num25;
                                            if ((!bool_0 && leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW) || (bool_0 && leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW))
                                            {
                                                num10 = num26 + num25;
                                            }
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint8, double_8, num10, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint8;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num10 = num + 180.0 - double_4;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_6, num10, bool_0: true);
                                        CloseShapeTool closeShapeTool = closeShapeTool_0;
                                        if (flag14 && flag13)
                                        {
                                            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                            if (closeShapeTool2 != null)
                                            {
                                                closeShapeTool2.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool = closeShapeTool2;
                                            }
                                        }
                                        if (!closeShapeTool.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num10 += 180.0;
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_6, num10, bool_0: true);
                                        }
                                    }
                                    if ((flag10 && !bool_0) || (flag8 && bool_0))
                                    {
                                        if (flag10 && !bool_0 && (double_9 == 0.0 || double_11 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else if (flag8 && bool_0 && (double_9 == 0.0 || double_11 == 0.0))
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        else
                                        {
                                            double num27 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                            UnitPoint unitPoint9 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_9, bool_0: false);
                                            double num28 = LineHelper.LineAngle(unitPoint9, leadPoint_1.LiloPointOnShape);
                                            double num13 = num28 + num27;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                            {
                                                num13 = num28 - num27;
                                            }
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint9, double_9, num13, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint9;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            double_5 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                        }
                                        double num13 = num + double_5;
                                        if (!leadPoint_1.IsModified && leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                        {
                                            num13 = num - double_5;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_7, num13, bool_0: true);
                                        CloseShapeTool closeShapeTool3 = closeShapeTool_0;
                                        if (flag14 && flag13)
                                        {
                                            CloseShapeTool closeShapeTool4 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                            if (closeShapeTool4 != null)
                                            {
                                                closeShapeTool4.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                closeShapeTool3 = closeShapeTool4;
                                            }
                                        }
                                        if (!closeShapeTool3.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                                        {
                                            num13 += 180.0;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_7, num13, bool_0: true);
                                        }
                                    }
                                    if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        smethod_70(leadPoint_1);
                                    }
                                    flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0);
                                    if (!flag4 && func != null)
                                    {
                                        func();
                                        if (Class206.bool_3)
                                        {
                                            flag4 = true;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadCuttingDirection.ManualCuttingDirection = updateLeadPointInput_0.ManualCuttingDirection;
                                            updateLeadPointInput_0.Validity.IsAllowedToContinue = false;
                                            updateLeadPointInput_0.IsAllowedToValidate = false;
                                        }
                                    }
                                    if (flag4)
                                    {
                                        list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint, unitPoint_4)
                                        {
                                            IsGenerated = drawObject.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel),
                                            IsLastCut = drawObject.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(unitPoint_3, unitPoint)
                                        {
                                            IsGenerated = drawObject.ShapeParam.IsGenerated,
                                            IsConvertedToNormal = drawObject.ShapeParam.IsConvertedToNormal,
                                            Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel),
                                            IsLastCut = drawObject.ShapeParam.IsLastCut,
                                            CutEdgeNotCutEdgeInfo = drawObject.ShapeParam.CutEdgeNotCutEdgeInfo.Clone()
                                        }));
                                        flag5 = true;
                                    }
                                }
                                goto IL_293e;
                            }
                        case CommonEnums.eShape.Curve:
                            {
                                bool flag15 = false;
                                CurveTool curveTool = (CurveTool)drawObject;
                                CurveParameter curveParam = curveTool.CurveParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(curveParam.CenterPoint, curveParam.Radius, unitPoint_0, 0.0001);
                                bool flag16;
                                if (!(flag16 = !ArcHelper.IsPointOnCurve(curveParam, unitPoint, double_2)))
                                {
                                    flag16 = unitPoint.X.AbsoluteEqualsInPrecision(curveParam.EndPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.EndPoint.Y, double_3);
                                }
                                if (flag16)
                                {
                                    if (num2 == list3.Count - 1)
                                    {
                                        num2 = 0;
                                        drawObject = list3[0];
                                    }
                                    else
                                    {
                                        num2++;
                                        drawObject = list3[num2];
                                    }
                                    break;
                                }
                                if (unitPoint.X.AbsoluteEqualsInPrecision(curveParam.StartPoint.X, double_3) && unitPoint.Y.AbsoluteEqualsInPrecision(curveParam.StartPoint.Y, double_3))
                                {
                                    unitPoint = curveParam.StartPoint;
                                    num = curveParam.StartAngle;
                                    flag15 = true;
                                }
                                else
                                {
                                    num = LineHelper.LineAngle(curveParam.CenterPoint, unitPoint);
                                }
                                leadPoint_1.LiloPointOnShape = unitPoint;
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_1.IsModified && !flag11 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject, ref double_8, ref double_10);
                                            leadPoint_1.LeadInRadius = double_8;
                                            leadPoint_1.LeadInLength = double_10;
                                        }
                                        bool flag17 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_1, curveTool);
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num34 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                            UnitPoint unitPoint14 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag17 ? (num + 180.0) : num), double_8, bool_0: false);
                                            double num10 = flag17 ? (num - num34) : (num + 180.0 - num34);
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                            {
                                                num10 = flag17 ? (num + num34) : (num + 180.0 + num34);
                                            }
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint14, double_8, num10, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint14;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        if (flag14 && flag13)
                                        {
                                            CloseShapeTool closeShapeTool5 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                            if (closeShapeTool5 != null)
                                            {
                                                closeShapeTool5.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag11 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            double_4 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                        }
                                        double num10 = num - 90.0 - double_4;
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                                        {
                                            num10 += 180.0;
                                        }
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_6, num10, bool_0: true);
                                    }
                                    if (flag8)
                                    {
                                        if (double_9 != 0.0 && double_11 != 0.0)
                                        {
                                            CloseShapeTool closeShapeTool_2 = closeShapeTool_1;
                                            if (flag14 && flag13)
                                            {
                                                CloseShapeTool closeShapeTool6 = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects.ToList());
                                                if (closeShapeTool6 != null)
                                                {
                                                    closeShapeTool6.IsOuterShape = closeShapeTool_0.IsOuterShape;
                                                    closeShapeTool_2 = closeShapeTool6;
                                                }
                                            }
                                            bool flag18 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_2, curveTool);
                                            double num35 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                            UnitPoint unitPoint15 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag18 ? (num + 180.0) : num), double_9, bool_0: false);
                                            double num13 = flag18 ? (num + num35) : (num + 180.0 + num35);
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint15, double_9, num13, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint15;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag11 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            double_5 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                        }
                                        double num13 = num + 90.0 + double_5;
                                        if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                        {
                                            num13 = num - 90.0 - double_5;
                                        }
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                                        {
                                            num13 += 180.0;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_7, num13, bool_0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        bool flag19 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_1, curveTool);
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num36 = double_10 * 360.0 / (Math.PI * 2.0 * double_8);
                                            UnitPoint unitPoint16 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag19 ? num : (num + 180.0)), double_8, bool_0: false);
                                            double num10 = flag19 ? (num + 180.0 - num36) : (num - num36);
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                                            {
                                                num10 = flag19 ? (num + num36 + 180.0) : (num + num36);
                                            }
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint16, double_8, num10, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint16;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag11 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            double_4 = double_10 * 360.0 / (Math.PI * 2.0 * double_8);
                                        }
                                        double num10 = num + 90.0 - double_4;
                                        if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
                                        {
                                            num10 += 180.0;
                                        }
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_6, num10, bool_0: true);
                                    }
                                    while (true)
                                    {
                                        if (!flag10)
                                        {
                                            if (!leadPoint_1.IsModified && !flag11 && !configuration.UseManualLeadInLeadOutSettings)
                                            {
                                                double_5 = double_11 * 360.0 / (Math.PI * 2.0 * double_9);
                                            }
                                            double num13 = num - 90.0 + double_5;
                                            if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
                                            {
                                                num13 += 180.0;
                                            }
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_7, num13, bool_0: true);
                                            if (!leadPoint_1.IsModified || mOldLeadPoint.LeadOutObject.ObjectType != CommonEnums.eShape.Arc || flag10)
                                            {
                                                break;
                                            }
                                            LeadPoint leadPoint2 = leadPoint_1;
                                            flag10 = true;
                                            leadPoint2.IsLeadOutAsArcSelected = true;
                                            continue;
                                        }
                                        if (double_9 != 0.0 && double_11 != 0.0)
                                        {
                                            bool flag20 = ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_1, curveTool);
                                            double num37 = double_11 * 360.0 / (Math.PI * 2.0 * double_9);
                                            UnitPoint unitPoint17 = HitUtil.LineEndpoint(unitPoint, ConversionHelper.DegressToRadians(flag20 ? num : (num + 180.0)), double_9, bool_0: false);
                                            double num13 = flag20 ? (num + 180.0 + num37) : (num + num37);
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                                            {
                                                num13 = flag20 ? (num - num37 + 180.0) : (num - num37);
                                            }
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint17, double_9, num13, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint17;
                                            leadPoint_1.LeadOutAngle = num13;
                                            leadPoint_1.LeadOutRadius = double_9;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                        break;
                                    }
                                }
                                if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0);
                                if (!flag4 && func != null)
                                {
                                    func();
                                    if (Class206.bool_3)
                                    {
                                        flag4 = true;
                                    }
                                    else
                                    {
                                        leadPoint_1.LeadCuttingDirection.ManualCuttingDirection = updateLeadPointInput_0.ManualCuttingDirection;
                                        updateLeadPointInput_0.Validity.IsAllowedToContinue = false;
                                        updateLeadPointInput_0.IsAllowedToValidate = false;
                                    }
                                }
                                if (flag4 && !flag15)
                                {
                                    CurveParameter curveParameter4 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, leadPoint_1.LiloPointOnShape, curveTool.CurveParam.EndPoint, curveTool.CurveParam.Direction);
                                    curveParameter4.IsGenerated = curveTool.CurveParam.IsGenerated;
                                    curveParameter4.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                                    curveParameter4.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                                    curveParameter4.IsLastCut = curveTool.CurveParam.IsLastCut;
                                    curveParameter4.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter curveParameter5 = curveParameter4;
                                    CurveParameter curveParameter6 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartPoint, leadPoint_1.LiloPointOnShape, curveTool.CurveParam.Direction);
                                    curveParameter6.IsGenerated = curveTool.CurveParam.IsGenerated;
                                    curveParameter6.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                                    curveParameter6.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                                    curveParameter6.IsLastCut = curveTool.CurveParam.IsLastCut;
                                    curveParameter6.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter curveParameter7 = curveParameter6;
                                    if (Math.Abs(curveParameter5.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle) || Math.Abs(curveParameter7.SweepAngle) > Math.Abs(curveTool.CurveParam.SweepAngle))
                                    {
                                        if (num2 == list3.Count - 1)
                                        {
                                            num2 = 0;
                                            drawObject = list3[0];
                                        }
                                        else
                                        {
                                            num2++;
                                            drawObject = list3[num2];
                                        }
                                        break;
                                    }
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter5));
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter7));
                                    flag5 = true;
                                }
                                goto IL_293e;
                            }
                        case CommonEnums.eShape.Circle:
                            {
                                CircleParameter circleParameter2 = (CircleParameter)drawObject.ShapeParam;
                                unitPoint = CircleHelper.NearestPointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, unitPoint_0, 0.0001);
                                num = LineHelper.LineAngle(circleParameter2.CenterPoint, unitPoint);
                                leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter2.CenterPoint, circleParameter2.Radius, num, bool_0: true);
                                if (bool_0)
                                {
                                    if (flag7)
                                    {
                                        if (!leadPoint_1.IsModified && !flag11 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            GetInnerLeadInRadiusAndLengthForSmallCurvyObject(flag7, drawObject, ref double_8, ref double_10);
                                            leadPoint_1.LeadInRadius = double_8;
                                            leadPoint_1.LeadInLength = double_10;
                                        }
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num29 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                            UnitPoint unitPoint10 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_8, bool_0: false);
                                            double num10 = num - num29;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                            {
                                                num10 = num + num29;
                                            }
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint10, double_8, num10, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint10;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag11 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            double_4 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                        }
                                        double num10 = num - 90.0 - double_4;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_6, num10, bool_0: true);
                                    }
                                    if (leadPoint_1.IsLeadOutAsArcSelected)
                                    {
                                        if (double_9 != 0.0 && double_11 != 0.0)
                                        {
                                            double num30 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                            UnitPoint unitPoint11 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 180.0), double_9, bool_0: false);
                                            double num13 = num + num30;
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint11, double_9, num13, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint11;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        if (!leadPoint_1.IsModified && !flag11 && !configuration.UseManualLeadInLeadOutSettings)
                                        {
                                            double_5 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                        }
                                        double num13 = num + 90.0 + double_5;
                                        if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                        {
                                            num13 = num - 90.0 - double_5;
                                        }
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_7, num13, bool_0: true);
                                    }
                                }
                                else
                                {
                                    if (flag9)
                                    {
                                        if (double_10 != 0.0 && double_8 != 0.0)
                                        {
                                            double num31 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                            UnitPoint unitPoint12 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_8, bool_0: false);
                                            double num10 = num - num31 + 180.0;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                            {
                                                num10 = num - 180.0 + num31;
                                            }
                                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint12, double_8, num10, bool_0: true);
                                            leadPoint_1.LeadInArcCenterPoint = unitPoint12;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num10 = num + 90.0 - double_4;
                                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_6, num10, bool_0: true);
                                    }
                                    if (flag10)
                                    {
                                        if (double_9 != 0.0 && double_11 != 0.0)
                                        {
                                            double num32 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                            UnitPoint unitPoint13 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num), double_9, bool_0: false);
                                            double num13 = num + num32 + 180.0;
                                            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                                            {
                                                num13 = num + 180.0 - num32;
                                            }
                                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint13, double_9, num13, bool_0: true);
                                            leadPoint_1.LeadOutArcCenterPoint = unitPoint13;
                                        }
                                        else
                                        {
                                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                        }
                                    }
                                    else
                                    {
                                        double num13 = num - 90.0 + double_5;
                                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_7, num13, bool_0: true);
                                    }
                                }
                                if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0);
                                if (!flag4 && func != null)
                                {
                                    func();
                                    if (Class206.bool_3)
                                    {
                                        flag4 = true;
                                    }
                                    else
                                    {
                                        leadPoint_1.LeadCuttingDirection.ManualCuttingDirection = updateLeadPointInput_0.ManualCuttingDirection;
                                        updateLeadPointInput_0.Validity.IsAllowedToContinue = false;
                                        updateLeadPointInput_0.IsAllowedToValidate = false;
                                    }
                                }
                                if (flag4)
                                {
                                    double num33 = num + 180.0;
                                    CommonEnums.eArc3PDirection direction = bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                    CurveParameter curveParameter2 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num, num33);
                                    curveParameter2.Direction = direction;
                                    curveParameter2.IsGenerated = circleParameter2.IsGenerated;
                                    curveParameter2.IsConvertedToNormal = circleParameter2.IsConvertedToNormal;
                                    curveParameter2.Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel);
                                    curveParameter2.IsLastCut = circleParameter2.IsLastCut;
                                    curveParameter2.CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter shapeParam = curveParameter2;
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
                                    CurveParameter curveParameter3 = new(circleParameter2.CenterPoint, circleParameter2.Radius, num33, num);
                                    curveParameter3.Direction = direction;
                                    curveParameter3.IsGenerated = circleParameter2.IsGenerated;
                                    curveParameter3.IsConvertedToNormal = circleParameter2.IsConvertedToNormal;
                                    curveParameter3.Bevel = BevelShapeHelper.CloneBevelParameters(circleParameter2.Bevel);
                                    curveParameter3.IsLastCut = circleParameter2.IsLastCut;
                                    curveParameter3.CutEdgeNotCutEdgeInfo = circleParameter2.CutEdgeNotCutEdgeInfo.Clone();
                                    CurveParameter shapeParam2 = curveParameter3;
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                                    flag5 = true;
                                }
                                goto IL_293e;
                            }
                        default:
                            {
                                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                                int count2 = 0;
                                for (int num38 = 0; num38 < polylinePoints.Length - 1; num38++)
                                {
                                    if (LineHelper.IsPointInLine(polylinePoints[num38], polylinePoints[num38 + 1], unitPoint_0, double_2))
                                    {
                                        num = LineHelper.LineAngle(polylinePoints[num38], polylinePoints[num38 + 1]);
                                        unitPoint = LineHelper.NearestPointOnLine(polylinePoints[num38], polylinePoints[num38 + 1], unitPoint_0, bool_0: false);
                                        count2 = num38;
                                        break;
                                    }
                                }
                                double num10;
                                double num13;
                                if (bool_0)
                                {
                                    num10 = 180.0 + num - double_4;
                                    num13 = num + double_5;
                                }
                                else
                                {
                                    num10 = 180.0 + num - double_4;
                                    num13 = num + double_5;
                                }
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_10, num10, bool_0: true);
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_11, num13, bool_0: true);
                                if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0);
                                if (!flag4)
                                {
                                    leadPoint_1.LeadInPoint = smethod_3(unitPoint, double_10, num10);
                                    leadPoint_1.LeadOutPoint = smethod_3(unitPoint, double_11, num13);
                                    flag4 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0);
                                }
                                if (!flag4 && func != null)
                                {
                                    func();
                                    if (Class206.bool_3)
                                    {
                                        flag4 = true;
                                    }
                                    else
                                    {
                                        leadPoint_1.LeadCuttingDirection.ManualCuttingDirection = updateLeadPointInput_0.ManualCuttingDirection;
                                        updateLeadPointInput_0.Validity.IsAllowedToContinue = false;
                                        updateLeadPointInput_0.IsAllowedToValidate = false;
                                    }
                                }
                                if (flag4)
                                {
                                    List<UnitPoint> list6 = new();
                                    list6.Add(unitPoint);
                                    list6.AddRange(polylinePoints.Skip(count2));
                                    UnitPoint[] P = list6.ToArray();
                                    PolyLineParameter shapeParam3 = new(ref P);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam3));
                                    list6.Clear();
                                    list6.AddRange(polylinePoints.Take(count2));
                                    list6.Add(unitPoint);
                                    P = list6.ToArray();
                                    shapeParam3 = new PolyLineParameter(ref P);
                                    list2.Add(ShapeFactory.CreateShape(CommonEnums.eShape.PolyLine, shapeParam3));
                                    flag5 = true;
                                }
                                goto IL_293e;
                            }
                        case CommonEnums.eShape.Ellipse:
                            {
                                EllipseTool ellipseTool = drawObject as EllipseTool;
                                CommonEnums.eArc3PDirection eArc3PDirection_ = bool_0 ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                                num = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint_0);
                                double num6 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                                num6 += CommonConstants.MMScan;
                                List<IDrawObject> list4 = new();
                                list4 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                                list4 = ShapeHelper.ArrangeShapesInContinuousOrder(list4, eArc3PDirection_);
                                IDrawObject ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list4, num6, ellipseTool.EllipseParam.CenterPoint, num);
                                if (ellipsePolyLineAtAngle != null)
                                {
                                    IDrawObject drawObject2 = ellipsePolyLineAtAngle;
                                    int num7 = list4.IndexOf(ellipsePolyLineAtAngle);
                                    if (num7 != -1)
                                    {
                                        num7 = (num7 == 0) ? (list4.Count - 1) : (num7 - 1);
                                        drawObject2 = list4[num7];
                                    }
                                    leadPoint_1.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                                    UnitPoint unitPoint_1 = drawObject2.ShapeParam.Points[0];
                                    UnitPoint unitPoint_2 = drawObject2.ShapeParam.Points[1];
                                    num = LineHelper.LineAngle(unitPoint_1, unitPoint_2);
                                    if (bool_0)
                                    {
                                        if (flag7)
                                        {
                                            if (double_10 != 0.0 && double_8 != 0.0)
                                            {
                                                double num8 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_8, bool_0: false);
                                                double num9 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                                                double num10 = num9 - num8;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_8, num10, bool_0: true);
                                                leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                        if (leadPoint_1.IsLeadOutAsArcSelected)
                                        {
                                            if (double_9 != 0.0 && double_11 != 0.0)
                                            {
                                                double num11 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_9, bool_0: false);
                                                double num12 = LineHelper.LineAngle(unitPoint3, leadPoint_1.LiloPointOnShape);
                                                double num13 = num12 + num11;
                                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_9, num13, bool_0: true);
                                                leadPoint_1.LeadOutArcCenterPoint = unitPoint3;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        if (flag9)
                                        {
                                            if (double_10 != 0.0 && double_8 != 0.0)
                                            {
                                                double num14 = double_10 / (Math.PI * 2.0 * double_8) * 360.0;
                                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_8, bool_0: false);
                                                double num15 = LineHelper.LineAngle(unitPoint4, leadPoint_1.LiloPointOnShape);
                                                double num10 = num15 - num14;
                                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_8, num10, bool_0: true);
                                                leadPoint_1.LeadInArcCenterPoint = unitPoint4;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                        if (flag10)
                                        {
                                            if (double_9 != 0.0 && double_11 != 0.0)
                                            {
                                                double num16 = double_11 / (Math.PI * 2.0 * double_9) * 360.0;
                                                UnitPoint unitPoint5 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_9, bool_0: false);
                                                double num17 = LineHelper.LineAngle(unitPoint5, leadPoint_1.LiloPointOnShape);
                                                double num13 = num17 + num16;
                                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint5, double_9, num13, bool_0: true);
                                                leadPoint_1.LeadOutArcCenterPoint = unitPoint5;
                                            }
                                            else
                                            {
                                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                                            }
                                        }
                                    }
                                    if (configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                    {
                                        smethod_70(leadPoint_1);
                                    }
                                    flag4 = !flag2 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0);
                                    if (!flag4 && func != null)
                                    {
                                        func();
                                        if (Class206.bool_3)
                                        {
                                            flag4 = true;
                                        }
                                    }
                                    if (flag4)
                                    {
                                        int num18 = list4.IndexOf(ellipsePolyLineAtAngle);
                                        list2.Add(ellipsePolyLineAtAngle);
                                        if (num18 != list4.Count - 1)
                                        {
                                            list2.AddRange(list4.Skip(num18 + 1));
                                        }
                                        if (num18 > 0)
                                        {
                                            list2.AddRange(list4.Take(num18));
                                        }
                                    }
                                    goto IL_293e;
                                }
                                return false;
                            }
                        IL_293e:
                            if (flag4)
                            {
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                switch (drawObject.ObjectType)
                                {
                                    default:
                                        if (flag5)
                                        {
                                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(list2[0]);
                                            if (num2 != list3.Count - 1)
                                            {
                                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list3.Skip(num2 + 1));
                                            }
                                            if (num2 > 0)
                                            {
                                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list3.Take(num2));
                                            }
                                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(list2[1]);
                                        }
                                        else
                                        {
                                            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list3.Skip(num2));
                                            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list3.Take(num2));
                                        }
                                        break;
                                    case CommonEnums.eShape.Ellipse:
                                        closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
                                        break;
                                    case CommonEnums.eShape.Circle:
                                        closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
                                        break;
                                }
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                if (flag14)
                                {
                                    List<IDrawObject> list5 = CAxisHelper.CalculateCAxisForTranistLeadPointObjectsV2(leadPoint_1.DrawObjects, leadPoint_1.CuttingDirection, bool_2: true, bool_3: false);
                                    if (list5 == null)
                                    {
                                        flag4 = false;
                                    }
                                    if (flag4)
                                    {
                                        leadPoint_1.DrawObjects.Clear();
                                        leadPoint_1.DrawObjects.AddRange(list5);
                                        flag4 = smethod_69(leadPoint_1);
                                    }
                                    if (!flag4)
                                    {
                                        return false;
                                    }
                                }
                                if (LeadHelper.smethod_108(leadPoint_1))
                                {
                                    LeadHelper.smethod_110(leadPoint_1, num3, configuration.IsLaserMachine);
                                }
                                if (leadPoint_1.IsGeneratedBasedOnNewStrategy)
                                {
                                    leadPoint_1.IsGeneratedBasedOnNewStrategy = false;
                                }
                            }
                            if (bool_0 || updateLeadPointInput_0 == null || !updateLeadPointInput_0.OldLeadPoint.IsGeneratedBasedOnNewStrategy || flag4 || flag11)
                            {
                                if (flag4 && configuration != null && !configuration.UseManualLeadInLeadOutSettings && configuration.IsLaserMachine)
                                {
                                    smethod_70(leadPoint_1);
                                }
                                return flag4;
                            }
                            goto end_IL_11db;
                    }
                    continue;
                end_IL_11db:
                    break;
                }
                flag11 = true;
            }
            LeadPoint leadPoint3 = LeadPointFactory.smethod_15(updateLeadPointInput_0, double_2, bool_0: true);
            if (leadPoint3 == null)
            {
                return false;
            }
            LeadHelper.smethod_105(ref leadPoint_1, leadPoint3);
            return true;
        }

        private static UnitPoint smethod_3(UnitPoint unitPoint_0, double double_2, double double_3)
        {
            return CircleHelper.PointOnCircle(unitPoint_0, double_2, 180.0 + double_3, bool_0: true);
        }

        public static bool IsBisectPoint(IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_0)
        {
            if ((smethod_5(bool_0: true, 0.001, unitPoint_0, idrawObject_0) || smethod_5(bool_0: false, 0.001, unitPoint_0, idrawObject_0)) && (smethod_5(bool_0: true, 0.001, unitPoint_0, idrawObject_0) || smethod_5(bool_0: false, 0.001, unitPoint_0, idrawObject_1)))
            {
                if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
                {
                    LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
                    LineParameter lineParameter2 = idrawObject_1.ShapeParam as LineParameter;
                    if (lineParameter.Angle.EqualsInPrecision(lineParameter2.Angle, 0.001))
                    {
                        return true;
                    }
                }
                else if (idrawObject_0 is CurveTool && idrawObject_1 is CurveTool)
                {
                    CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
                    CurveParameter curveParameter2 = idrawObject_1.ShapeParam as CurveParameter;
                    if (curveParameter.CenterPoint.EqualsInPrecision(curveParameter2.CenterPoint, 0.001) && curveParameter.Radius.EqualsInPrecision(curveParameter2.Radius, 0.001))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0, bool bool_5 = true)
        {
            IDrawObject idrawObject_ = list_0[int_0];
            UnitPoint unitPoint_ = ShapeHelper.GetStartPoint(idrawObject_);
            if (bool_5)
            {
                unitPoint_ = CuttingOrderHelper.smethod_37(leadLocationStrategy_0, idrawObject_, tryLeadAt_0);
            }
            return smethod_6(bevelCuttingType_0, list_0, int_0, unitPoint_, closeShapeTool_0, closeShapeTool_1, list_1, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, bool_3, leadLocationStrategy_0, tryLeadAt_0);
        }

        public static bool GetBevelOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3)
        {
            bool flag = leadPoint_1.DrawObjects.Any((IDrawObject drawObject3) => drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
            if (bool_3)
            {
                flag = false;
            }
            List<LoopDetails> list_2 = new();
            if (flag)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_1);
                list_2 = LeadHelper.GetLoopDetails(closeShapeTool_1);
                LeadHelper.RemoveLoops(list_2, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, closeShapeTool_0.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, list_0);
                int num = -1;
                if (int_0 >= list_0.Count)
                {
                    for (int num2 = int_0; num2 < closeShapeTool.CloseShapeParam.DrawingObjects.Count; num2++)
                    {
                        IDrawObject idrawObject_0 = closeShapeTool.CloseShapeParam.DrawingObjects[num2];
                        IDrawObject drawObject = list_0.FirstOrDefault((IDrawObject drawObject3) => drawObject3.FamilyId == idrawObject_0.FamilyId);
                        if (drawObject != null)
                        {
                            num = list_0.IndexOf(drawObject);
                            break;
                        }
                    }
                }
                if (num != -1)
                {
                    int_0 = num;
                }
            }
            if (int_0 >= 0 && int_0 < list_0.Count)
            {
                IDrawObject drawObject2 = list_0[int_0];
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
                LoopDetails loopDetails = null;
                if (flag)
                {
                    loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(startPoint, list_2);
                    LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool_0.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(list_2, loopDetails, list_0);
                    closeShapeTool_0.InvalidateContourRegion();
                }
                if (flag && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(startPoint))
                {
                    loopDetails = null;
                    smethod_2(list_2, loopDetails, closeShapeTool_1, closeShapeTool_0, list_0);
                }
                int_0 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                bool flag2 = false;
                if ((flag2 = smethod_44(bevelCuttingType_0, list_0, int_0, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, bool_3)) && (list_0.Count != 1 || list_0[0].ObjectType != CommonEnums.eShape.Circle))
                {
                    flag2 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, bevelCuttingType_0, bool_2: true, bool_3: false, bool_4: false);
                }
                if (!flag2)
                {
                    smethod_78(list_0);
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_0);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_0);
                    if (flag)
                    {
                        smethod_2(list_2, loopDetails, closeShapeTool_1, closeShapeTool_0, list_0);
                    }
                }
                smethod_81();
                return flag2;
            }
            if (flag)
            {
                smethod_2(list_2, null, closeShapeTool_1, closeShapeTool_0, list_0);
            }
            return false;
        }

        public static bool GetBevelOuterCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3)
        {
            List<IDrawObject> list_2 = updateLeadPointInput_0.OldLeadPoint.DrawObjects.CloneWithSameId();
            bool flag = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Ellipse;
            bool flag2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Circle;
            List<IDrawObject> list_3 = list_0;
            mOldLeadPoint = updateLeadPointInput_0.OldLeadPoint;
            bool flag3 = leadPoint_1.DrawObjects.Any((IDrawObject drawObject3) => drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
            if (bool_3)
            {
                flag3 = false;
            }
            List<LoopDetails> list_4 = new();
            if (flag3)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_1);
                list_4 = LeadHelper.GetLoopDetails(closeShapeTool_1);
                LeadHelper.RemoveLoops(list_4, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_4, closeShapeTool_0.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_4, list_0);
                int num = -1;
                if (int_0 >= list_0.Count)
                {
                    for (int num2 = int_0; num2 < closeShapeTool.CloseShapeParam.DrawingObjects.Count; num2++)
                    {
                        IDrawObject idrawObject_0 = closeShapeTool.CloseShapeParam.DrawingObjects[num2];
                        IDrawObject drawObject = list_0.FirstOrDefault((IDrawObject drawObject3) => drawObject3.FamilyId == idrawObject_0.FamilyId);
                        if (drawObject != null)
                        {
                            num = list_0.IndexOf(drawObject);
                            break;
                        }
                    }
                }
                if (num != -1)
                {
                    int_0 = num;
                }
            }
            if (int_0 >= 0 && int_0 < list_0.Count)
            {
                IDrawObject drawObject2 = list_0[int_0];
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
                LoopDetails loopDetails = null;
                if (flag3)
                {
                    loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(startPoint, list_4);
                    LeadHelper.AddLoops(list_4, loopDetails, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(list_4, loopDetails, closeShapeTool_0.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(list_4, loopDetails, list_0);
                    closeShapeTool_0.InvalidateContourRegion();
                }
                if (flag3 && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(startPoint))
                {
                    loopDetails = null;
                    smethod_2(list_4, loopDetails, closeShapeTool_1, closeShapeTool_0, list_0);
                }
                bool flag4 = false;
                int_0 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                IDrawObject idrawObject_1 = list_2.First();
                IDrawObject idrawObject_2 = list_2.Last();
                bool_3 = IsBisectPoint(idrawObject_1, idrawObject_2, updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape);
                if (!flag2 && bool_3)
                {
                    ShapeHelper.ReverseShapes(ref list_2);
                    ShapeHelper.ReverseShapes(ref list_3);
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                    if (flag)
                    {
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_2);
                    }
                    else
                    {
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_3);
                    }
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    if (flag)
                    {
                        closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_2);
                    }
                    else
                    {
                        closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_3);
                    }
                    if (flag2)
                    {
                        leadPoint_1.LiloPointOnShape = updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape;
                    }
                    Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_91(list_3, updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape, 3.0);
                    if (tuple == null)
                    {
                        return false;
                    }
                    int item = tuple.Item1;
                    flag4 = smethod_7(updateLeadPointInput_0, closeShapeTool_1.CloseShapeParam.DrawingObjects, item, list_3, closeShapeTool_0, closeShapeTool_1, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, bool_3, CuttingOrderHelper.smethod_34());
                }
                else
                {
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                    {
                        ShapeHelper.ReverseShapes(ref list_2);
                    }
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                    if (flag2)
                    {
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_3);
                    }
                    else
                    {
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_2);
                    }
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    if (flag2)
                    {
                        closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_3);
                    }
                    else
                    {
                        closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_2);
                    }
                    flag4 = smethod_7(updateLeadPointInput_0, list_3, 0, list_2, closeShapeTool_0, closeShapeTool_1, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, bool_3, CuttingOrderHelper.smethod_34());
                }
                if (flag4)
                {
                    flag2 = list_0.Count == 1 && list_0[0].ObjectType == CommonEnums.eShape.Circle;
                    flag4 = (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == leadPoint_1.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, updateLeadPointInput_0.BevelType, bool_2: true, bool_3: false, bool_4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint_1, updateLeadPointInput_0.BevelType, bool_2: true, bool_3: false, bool_4: false);
                }
                smethod_81();
                mOldLeadPoint = null;
                return flag4;
            }
            if (flag3)
            {
                smethod_2(list_4, null, closeShapeTool_1, closeShapeTool_0, list_0);
            }
            return false;
        }

        public static bool GetBevelInnerCloseShapeLeadPoint(UpdateLeadPointInput updateLeadPointInput_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref bool bool_0, ref LeadPoint leadPoint_1, ref bool bool_1)
        {
            bool flag;
            _ = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Ellipse;
            bool flag2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Circle;
            bool bool_3 = false;
            Configuration.GetConfiguration();
            bool flag3;
            List<IDrawObject> list_1 = updateLeadPointInput_0.OldLeadPoint.DrawObjects.CloneWithSameId(bool_0: true);
            if (!updateLeadPointInput_0.MousePoint.IsEmpty && closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1)
            {
                CommonEnums.eShape objectType = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType;
                if (objectType == CommonEnums.eShape.Circle)
                {
                }
            }
            IDrawObject idrawObject_ = list_1.First();
            IDrawObject idrawObject_2 = list_1.Last();
            IsBisectPoint(idrawObject_, idrawObject_2, updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape);
            flag3 = false;
            if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_91(list_1, updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape, 3.0);
            if (tuple == null)
            {
                return false;
            }
            int item = tuple.Item1;
            int_0 = item;
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            if (flag2)
            {
                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_0);
            }
            else
            {
                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_1);
            }
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            if (flag2)
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_0);
            }
            else
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_1);
            }
            if (flag = GetBevelInnerCloseShapeLeadPointUsingFormulasV2(updateLeadPointInput_0, list_0, int_0, updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape, list_1, closeShapeTool_0, closeShapeTool_1, updateLeadPointInput_0.NestedShapes, ref leadPoint_1, ref bool_1, ref bool_3, bool_0, flag3, CuttingOrderHelper.smethod_34(), updateLeadPointInput_0.TryLeadAt))
            {
                return flag;
            }
            return flag;
        }

        public static bool GetBevelOuterCloseShapeLeadPointOnMove(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3)
        {
            bool flag = leadPoint_1.DrawObjects.Any((IDrawObject drawObject3) => drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
            if (bool_3)
            {
                flag = false;
            }
            List<LoopDetails> list_2 = new();
            if (flag)
            {
                CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_1);
                list_2 = LeadHelper.GetLoopDetails(closeShapeTool_1);
                LeadHelper.RemoveLoops(list_2, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, closeShapeTool_0.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoops(list_2, list_0);
                int num = -1;
                if (int_0 >= list_0.Count)
                {
                    for (int num2 = int_0; num2 < closeShapeTool.CloseShapeParam.DrawingObjects.Count; num2++)
                    {
                        IDrawObject idrawObject_0 = closeShapeTool.CloseShapeParam.DrawingObjects[num2];
                        IDrawObject drawObject = list_0.FirstOrDefault((IDrawObject drawObject3) => drawObject3.FamilyId == idrawObject_0.FamilyId);
                        if (drawObject != null)
                        {
                            num = list_0.IndexOf(drawObject);
                            break;
                        }
                    }
                }
                if (num != -1)
                {
                    int_0 = num;
                }
            }
            if (int_0 >= 0 && int_0 < list_0.Count)
            {
                IDrawObject drawObject2 = list_0[int_0];
                UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
                LoopDetails loopDetails = null;
                if (flag)
                {
                    loopDetails = LeadHelper.FindLoopBasedOnLoopObjectMeetPoint(startPoint, list_2);
                    LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(list_2, loopDetails, closeShapeTool_0.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoops(list_2, loopDetails, list_0);
                    closeShapeTool_0.InvalidateContourRegion();
                }
                if (flag && loopDetails != null && !loopDetails.MeetPoint.EqualsInPrecision4(startPoint))
                {
                    loopDetails = null;
                    smethod_2(list_2, loopDetails, closeShapeTool_1, closeShapeTool_0, list_0);
                }
                int_0 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                bool flag2 = false;
                if ((flag2 = smethod_45(bevelCuttingType_0, list_0, int_0, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, bool_3)) && (list_0.Count != 1 || list_0[0].ObjectType != CommonEnums.eShape.Circle))
                {
                    flag2 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, bevelCuttingType_0, bool_2: true, bool_3: false, bool_4: false);
                }
                if (!flag2)
                {
                    smethod_78(list_0);
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_0);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_0);
                    if (flag)
                    {
                        smethod_2(list_2, loopDetails, closeShapeTool_1, closeShapeTool_0, list_0);
                    }
                }
                smethod_81();
                return flag2;
            }
            if (flag)
            {
                smethod_2(list_2, null, closeShapeTool_1, closeShapeTool_0, list_0);
            }
            return false;
        }

        public static bool GetOuterCloseShapeLeadPoint(BevelCuttingType bevelCuttingType_0, LeadPoint leadPoint_1, LeadPoint leadPoint_2, List<CAMShapeTool> list_0, double double_2, int int_0, UnitPoint unitPoint_0, ref bool bool_0, Func<bool> func_27, bool bool_1, bool bool_2, bool bool_3, CommonEnums.TryLeadAt tryLeadAt_0, bool bool_4 = false)
        {
            mOldLeadPoint = leadPoint_2;
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects);
            bool flag = leadPoint_1.DrawObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
            string id = closeShapeTool.Id;
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop });
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(list_1);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
            bool bool_5 = false;
            int num = int_0;
            UnitPoint unitPoint = unitPoint_0;
            if (bool_2 && flag)
            {
                List<LoopDetails> loopDetails = LeadHelper.GetLoopDetails(closeShapeTool2);
                LoopDetails loopDetails2 = LeadHelper.FindLoopBasedOnPoint(unitPoint_0, loopDetails, double_2);
                if (loopDetails2 == null)
                {
                    return false;
                }
                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                LeadHelper.RemoveLoop(loopDetails2, list_1);
                closeShapeTool.InvalidateContourRegion();
                unitPoint_0 = loopDetails2.MeetPoint;
                int_0 = ShapeHelper.smethod_85(list_1, unitPoint_0);
                if (int_0 == -1)
                {
                    int_0 = num;
                    unitPoint_0 = unitPoint;
                    LeadHelper.AddLoop(loopDetails2, closeShapeTool2.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoop(loopDetails2, closeShapeTool.CloseShapeParam.DrawingObjects);
                    LeadHelper.AddLoop(loopDetails2, list_1);
                    closeShapeTool.InvalidateContourRegion();
                    bool_2 = false;
                    if (list_1[int_0].OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                    {
                        return false;
                    }
                }
            }
            bool flag2 = smethod_6(bevelCuttingType_0, list_1, int_0, unitPoint_0, closeShapeTool, closeShapeTool2, list_0, ref leadPoint_1, ref bool_0, ref bool_5, bool_1, bool_3, CuttingOrderHelper.smethod_34(), tryLeadAt_0);
            mOldLeadPoint = null;
            if (bool_4 && flag2)
            {
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint_1.DrawObjects, leadPoint_1.CuttingDirection, bool_2: true, bool_3: false);
                if (list == null)
                {
                    flag2 = false;
                }
                if (flag2)
                {
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(list);
                    flag2 = smethod_69(leadPoint_1);
                }
                if (!flag2)
                {
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(list_1);
                    closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                }
            }
            if (!flag2)
            {
                if (bool_5 && bool_1)
                {
                    if (!func_27())
                    {
                        throw new LeadPointFailedException();
                    }
                    bool_0 = false;
                }
                throw new LeadPointFailedException();
            }
            return flag2;
        }

        private static bool smethod_4(CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0, UnitPoint unitPoint_0, IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && !idrawObject_0.ShapeParam.IsGeneratedObject())
            {
                switch (tryLeadAt_0)
                {
                    case CommonEnums.TryLeadAt.PointAt315Angle:
                        {
                            UnitPoint unitPoint = CuttingOrderHelper.smethod_38(leadLocationStrategy_0, idrawObject_0);
                            if (unitPoint != UnitPoint.Empty && !ShapeHelper.smethod_68(idrawObject_0, unitPoint) && unitPoint_0.EqualsInPrecision4(unitPoint))
                            {
                                return false;
                            }
                            break;
                        }
                    case CommonEnums.TryLeadAt.MidPoint:
                        if (unitPoint_0.EqualsInPrecision4((idrawObject_0 as CurveTool).CurveParam.ArcCenter))
                        {
                            return false;
                        }
                        break;
                }
            }
            return true;
        }

        private static bool smethod_5(bool bool_0, double double_2, UnitPoint unitPoint_0, IDrawObject idrawObject_0)
        {
            bool result = false;
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
                        result = (!bool_0) ? unitPoint_0.IsConnected(curveParameter.EndPoint, double_2) : unitPoint_0.IsConnected(curveParameter.StartPoint, double_2);
                        break;
                    }
                case CommonEnums.eShape.Line:
                    {
                        LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
                        result = (!bool_0) ? unitPoint_0.IsConnected(lineParameter.EndPoint, double_2) : unitPoint_0.IsConnected(lineParameter.StartPoint, double_2);
                        break;
                    }
            }
            return result;
        }

        private static bool smethod_6(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject idrawObject_ = list_0.FirstOrDefault((IDrawObject drawObject9) => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            mExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag = false;
            bool flag2 = smethod_4(leadLocationStrategy_0, tryLeadAt_0, unitPoint_0, drawObject2);
            if (drawObject2.ObjectType != CommonEnums.eShape.Circle && flag2 && !smethod_5(bool_0: false, connectionTolerance, unitPoint_0, drawObject))
            {
                IDrawObject drawObject4 = drawObject2;
                drawObject2 = drawObject3;
                drawObject = drawObject4;
                if (!smethod_5(bool_0: true, connectionTolerance, unitPoint_0, drawObject2))
                {
                    unitPoint_0 = CuttingOrderHelper.smethod_37(leadLocationStrategy_0, drawObject2, tryLeadAt_0);
                }
                flag2 = smethod_4(leadLocationStrategy_0, tryLeadAt_0, unitPoint_0, drawObject2);
            }
            if (flag2)
            {
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    bool flag4 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject7 = smethod_40(drawObject2, list_0);
                                        if (drawObject7.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag4 = false;
                                            if (!(flag = smethod_10(drawObject7 as LineTool, drawObject as CurveTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject8 = smethod_39(drawObject, list_0);
                                        if (drawObject8.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag4 = false;
                                            if (!(flag = smethod_12(drawObject2 as CurveTool, drawObject8 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        flag = smethod_13(drawObject2 as CurveTool, drawObject as CurveTool, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt_0);
                                    }
                                    break;
                                }
                            case CommonEnums.eShape.Line:
                                {
                                    bool flag4 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject6 = smethod_40(drawObject2, list_0);
                                        if (drawObject6.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag4 = false;
                                            if (!(flag = smethod_8(drawObject6 as LineTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                        if (drawObject6.ObjectType == CommonEnums.eShape.Curve)
                                        {
                                            flag4 = false;
                                            if (!(flag = smethod_12(drawObject6 as CurveTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        flag = smethod_12(drawObject2 as CurveTool, drawObject as LineTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                        }
                        break;
                    case CommonEnums.eShape.Line:
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    bool flag3 = true;
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject5 = smethod_39(drawObject, list_0);
                                        if (drawObject5.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag3 = false;
                                            if (!(flag = smethod_8(drawObject2 as LineTool, drawObject5 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag3 = true;
                                            }
                                        }
                                        if (drawObject5.ObjectType == CommonEnums.eShape.Curve)
                                        {
                                            flag3 = false;
                                            if (!(flag = smethod_10(drawObject2 as LineTool, drawObject5 as CurveTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag3 = true;
                                            }
                                        }
                                    }
                                    if (flag3)
                                    {
                                        flag = smethod_10(drawObject2 as LineTool, drawObject as CurveTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                            case CommonEnums.eShape.Line:
                                flag = smethod_8(drawObject2 as LineTool, drawObject as LineTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                break;
                        }
                        break;
                    case CommonEnums.eShape.Circle:
                        flag = smethod_15(drawObject2 as CircleTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, leadLocationStrategy_0);
                        break;
                    case CommonEnums.eShape.Ellipse:
                        flag = smethod_17(drawObject2 as EllipseTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                }
            }
            else
            {
                bool_3 = true;
                if (flag = smethod_13(drawObject2 as CurveTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt_0))
                {
                    drawObject2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.First();
                }
                bool_3 = false;
            }
            if (configuration.UseManualLeadInLeadOutSettings)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                int num = drawingObjects.IndexOf(drawObject2);
                int previousIndex2 = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
                bool flag5 = false;
                bool flag6 = false;
                if (num != -1)
                {
                    flag5 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[num]);
                }
                if (previousIndex2 != -1)
                {
                    flag6 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[previousIndex2]);
                }
                if (flag5)
                {
                    IDrawObject idrawObject_2 = drawingObjects[num];
                    flag = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint_1, idrawObject_2, closeShapeTool_0, configuration, list_1, bool_0: true, bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt_0);
                }
                if (flag6)
                {
                    IDrawObject idrawObject_3 = drawingObjects[previousIndex2];
                    flag = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint_1, idrawObject_3, closeShapeTool_0, configuration, list_1, bool_0: false, bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt_0);
                }
            }
            if (flag && drawObject2.ObjectType != CommonEnums.eShape.Circle)
            {
                int num2 = -1;
                num2 = (!closeShapeTool_1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject3) : closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(num2).ToList();
                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num2));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
            }
            if (flag)
            {
                if (!smethod_69(leadPoint_1))
                {
                    return false;
                }
                smethod_74(leadPoint_1, configuration);
            }
            return flag;
        }

        private static bool smethod_7(UpdateLeadPointInput updateLeadPointInput_0, List<IDrawObject> list_0, int int_0, List<IDrawObject> list_1, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3, CommonEnums.LeadLocationStrategy leadLocationStrategy_0)
        {
            UnitPoint liloPointOnShape = updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape;
            BevelCuttingType bevelType = updateLeadPointInput_0.BevelType;
            CommonEnums.TryLeadAt tryLeadAt = updateLeadPointInput_0.TryLeadAt;
            List<CAMShapeTool> nestedShapes = updateLeadPointInput_0.NestedShapes;
            Configuration configuration = Configuration.GetConfiguration();
            bool flag = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Circle;
            IDrawObject idrawObject_ = list_0.FirstOrDefault((IDrawObject drawObject3) => !drawObject3.ShapeParam.IsGeneratedObject() && drawObject3.ShapeParam.Bevel != null);
            mExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelType);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_1.Count);
            ShapeHelper.GetNextIndex(int_0, list_1.Count);
            IDrawObject drawObject = list_1[previousIndex];
            IDrawObject drawObject2 = flag ? list_0[int_0] : list_1[int_0];
            bool flag2 = false;
            if (!bool_3)
            {
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                flag2 = smethod_14(drawObject2 as CurveTool, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, leadLocationStrategy_0);
                                break;
                            case CommonEnums.eShape.Line:
                                if (leadPoint_1.Type == BevelCuttingType.Side)
                                {
                                    flag2 = smethod_82(drawObject2 as CurveTool, drawObject as LineTool, liloPointOnShape, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                }
                                else if (drawObject2 is CurveTool && drawObject is LineTool)
                                {
                                    flag2 = smethod_52(drawObject2 as CurveTool, drawObject as LineTool, null, liloPointOnShape, closeShapeTool_0, closeShapeTool_1, nestedShapes, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                }
                                break;
                        }
                        break;
                    case CommonEnums.eShape.Line:
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                if (leadPoint_1.Type == BevelCuttingType.Side)
                                {
                                    flag2 = smethod_11(drawObject2 as LineTool, drawObject as CurveTool, liloPointOnShape, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                }
                                else if (drawObject2 is LineTool && drawObject is CurveTool)
                                {
                                    flag2 = smethod_50(drawObject2 as LineTool, drawObject as CurveTool, liloPointOnShape, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                }
                                break;
                            case CommonEnums.eShape.Line:
                                flag2 = (leadPoint_1.Type != BevelCuttingType.Side) ? smethod_46(drawObject2 as LineTool, drawObject as LineTool, null, liloPointOnShape, closeShapeTool_0, closeShapeTool_1, nestedShapes, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2) : smethod_9(drawObject2 as LineTool, drawObject as LineTool, liloPointOnShape, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                break;
                        }
                        break;
                    case CommonEnums.eShape.Circle:
                        flag2 = smethod_16(drawObject2 as CircleTool, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    case CommonEnums.eShape.Ellipse:
                        flag2 = smethod_17(drawObject2 as EllipseTool, closeShapeTool_0, closeShapeTool_1, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                }
            }
            if (bool_3)
            {
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        flag2 = (leadPoint_1.Type != BevelCuttingType.Side) ? smethod_54(drawObject2 as CurveTool, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2) : smethod_14(drawObject2 as CurveTool, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2, leadLocationStrategy_0);
                        break;
                    case CommonEnums.eShape.Line:
                        flag2 = (leadPoint_1.Type != BevelCuttingType.Side) ? smethod_48(drawObject2 as LineTool, drawObject as LineTool, liloPointOnShape, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2) : GetLeadOnLineBisect(drawObject2 as LineTool, liloPointOnShape, closeShapeTool_1, ref leadPoint_1, configuration);
                        break;
                    case CommonEnums.eShape.Circle:
                        flag2 = (leadPoint_1.Type != BevelCuttingType.Side) ? smethod_56(drawObject2 as CircleTool, closeShapeTool_0, closeShapeTool_1, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2) : smethod_16(drawObject2 as CircleTool, closeShapeTool_0, nestedShapes, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                }
            }
            if (configuration.UseManualLeadInLeadOutSettings)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                int num = drawingObjects.IndexOf(drawObject2);
                int previousIndex2 = ShapeHelper.GetPreviousIndex(num, drawingObjects.Count);
                bool flag3 = false;
                bool flag4 = false;
                if (num != -1)
                {
                    flag3 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[num]);
                }
                if (previousIndex2 != -1)
                {
                    flag4 = !LeadPoint.IsSideAndBevelTransitionApplicable(drawingObjects[previousIndex2]);
                }
                if (flag3)
                {
                    IDrawObject idrawObject_2 = drawingObjects[num];
                    flag2 = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint_1, idrawObject_2, closeShapeTool_0, configuration, nestedShapes, bool_0: true, bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt);
                }
                if (flag4)
                {
                    IDrawObject idrawObject_3 = drawingObjects[previousIndex2];
                    flag2 = ManualLeadStrategyHelper.UpdateOuterCloseShapeLeadInOrLeadOut(leadPoint_1, idrawObject_3, closeShapeTool_0, configuration, nestedShapes, bool_0: false, bool_0, ref bool_1, bool_2, leadLocationStrategy_0, tryLeadAt);
                }
            }
            if (flag2)
            {
                _ = drawObject2.ObjectType;
            }
            if (flag2)
            {
                if (!smethod_69(leadPoint_1))
                {
                    return false;
                }
                smethod_74(leadPoint_1, configuration);
            }
            return flag2;
        }

        public static bool GetBevelInnerCloseShapeLeadPointUsingFormulasV2(UpdateLeadPointInput updateLeadPointInput_0, List<IDrawObject> list_0, int int_0, UnitPoint unitPoint_0, List<IDrawObject> list_1, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_2, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0)
        {
            mOldLeadPoint = updateLeadPointInput_0.OldLeadPoint;
            Configuration configuration = Configuration.GetConfiguration();
            bool flag = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Circle;
            IDrawObject idrawObject_ = list_0.FirstOrDefault((IDrawObject drawObject3) => !drawObject3.ShapeParam.IsGeneratedObject() && drawObject3.ShapeParam.Bevel != null);
            mExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, updateLeadPointInput_0.BevelType);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_1.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_1.Count);
            IDrawObject drawObject = list_1[previousIndex];
            IDrawObject drawObject2 = flag ? list_0[int_0] : list_1[int_0];
            IDrawObject item = list_1[nextIndex];
            bool flag2 = false;
            if (!bool_3)
            {
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                flag2 = smethod_65(drawObject2 as CurveTool, drawObject as CurveTool, unitPoint_0, closeShapeTool_0, list_2, configuration, ref leadPoint_1, ref bool_0, ref bool_1);
                                break;
                            case CommonEnums.eShape.Line:
                                if (drawObject2 is CurveTool && drawObject is LineTool)
                                {
                                    flag2 = smethod_63(drawObject2 as CurveTool, drawObject as LineTool, unitPoint_0, closeShapeTool_0, list_2, configuration, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                                }
                                break;
                        }
                        break;
                    case CommonEnums.eShape.Line:
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                if (drawObject2 is LineTool && drawObject is CurveTool)
                                {
                                    flag2 = smethod_61(drawObject2 as LineTool, drawObject as CurveTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_2, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                                }
                                break;
                            case CommonEnums.eShape.Line:
                                flag2 = smethod_59(drawObject2 as LineTool, drawObject as LineTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_2, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                                break;
                        }
                        break;
                    case CommonEnums.eShape.Circle:
                        flag2 = smethod_67(drawObject2 as CircleTool, closeShapeTool_0, closeShapeTool_1, list_2, configuration, ref leadPoint_1, ref bool_0, ref bool_1);
                        break;
                    case CommonEnums.eShape.Ellipse:
                        flag2 = smethod_17(drawObject2 as EllipseTool, closeShapeTool_0, closeShapeTool_1, list_2, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                }
            }
            if (!flag2 && updateLeadPointInput_0.WarnIntersectionAction != null)
            {
                updateLeadPointInput_0.WarnIntersectionAction();
                if (Class206.bool_3)
                {
                    flag2 = true;
                }
            }
            if (flag2)
            {
                int num = -1;
                num = (!closeShapeTool_1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(item) : closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(num).ToList();
                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
                flag2 = (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == leadPoint_1.CuttingDirection) ? CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, updateLeadPointInput_0.BevelType, bool_2: false, bool_3: false, bool_4: false) : CAxisHelper.CalculateCAxisForLeadPointV2(leadPoint_1, updateLeadPointInput_0.BevelType, bool_2: false, bool_3: false, bool_4: false);
                if (!flag2)
                {
                    smethod_78(list_0);
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_0);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_0);
                    return flag2;
                }
            }
            if (flag2)
            {
                smethod_74(leadPoint_1, configuration);
            }
            return flag2;
        }

        public static bool GetLeadOnLineBisect(LineTool lineTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_1, Configuration configuration_0)
        {
            _ = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ObjectType;
            bool flag = true;
            bool flag2 = false;
            bool flag3 = false;
            double double_ = leadPoint_1.LeadInAngle;
            double double_2 = leadPoint_1.LeadOutAngle;
            double double_3 = leadPoint_1.LeadInLength;
            double double_4 = leadPoint_1.LeadOutLength;
            double double_5 = leadPoint_1.LeadInRadius;
            double double_6 = leadPoint_1.LeadOutRadius;
            double double_7 = leadPoint_1.LeadInLength;
            double double_8 = leadPoint_1.LeadOutLength;
            bool isLeadOutAsArcSelected = leadPoint_1.IsLeadOutAsArcSelected;
            bool flag4 = leadPoint_1.IsLeadInAsArcSelected;
            bool flag5 = leadPoint_1.IsLeadOutAsArcSelected;
            UnitPoint unitPoint_1 = lineTool_0.ShapeParam.Points[0];
            UnitPoint unitPoint_2 = lineTool_0.ShapeParam.Points[1];
            List<IDrawObject> drawObjects = leadPoint_1.DrawObjects;
            leadPoint_1.DrawObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop);
            double num = 0.0;
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawObjects);
            ShapeHelper.ConnectShapes(ref list_);
            double num2 = Class208.smethod_1(configuration_0, bool_0: true);
            if (leadPoint_1.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_1, list_, ref double_5, ref double_7, ref double_3, ref double_, ref double_6, ref double_8, ref double_4, ref double_2);
            }
            if (!leadPoint_1.IsModified && !configuration_0.UseManualLeadInLeadOutSettings)
            {
                flag4 = true;
                flag5 = true;
                leadPoint_1.IsLeadInAsArcSelected = true;
                leadPoint_1.IsLeadOutAsArcSelected = true;
                if (!configuration_0.UseManualLeadInLeadOutSettings && configuration_0 != null)
                {
                    if (lineTool_0.ObjectType == CommonEnums.eShape.Circle)
                    {
                        double_5 = 2.0 * num2;
                        double_7 = double_5 * 2.0 * 3.14 / 2.0;
                        double_6 = 2.0 * num2;
                        double_8 = double_6 * 2.0 * 3.14 / 4.0;
                    }
                    else
                    {
                        double_5 = 3.0 * num2;
                        double_7 = double_5 * 2.0 * 3.14 / 5.0;
                        double_6 = 3.0 * num2;
                        double_8 = 1.5 * num2;
                    }
                    leadPoint_1.LeadInRadius = double_5;
                    leadPoint_1.LeadOutRadius = double_6;
                    leadPoint_1.LeadInLength = double_7;
                    leadPoint_1.LeadOutLength = double_8;
                }
            }
            num = LineHelper.LineAngle(unitPoint_1, unitPoint_2);
            leadPoint_1.LiloPointOnShape = unitPoint_0;
            if (flag4)
            {
                if (double_7 != 0.0 && double_5 != 0.0)
                {
                    double num3 = double_7 / (Math.PI * 2.0 * double_5) * 360.0;
                    UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_5, bool_0: false);
                    double num4 = LineHelper.LineAngle(unitPoint, leadPoint_1.LiloPointOnShape);
                    double num5 = num4 - num3;
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        num5 = num4 + num3;
                    }
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_5, num5, bool_0: true);
                    leadPoint_1.LeadInArcCenterPoint = unitPoint;
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
            }
            if (flag5)
            {
                if (flag5 && (double_6 == 0.0 || double_8 == 0.0))
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else if (isLeadOutAsArcSelected && (double_6 == 0.0 || double_8 == 0.0))
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num6 = double_8 / (Math.PI * 2.0 * double_6) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num + 90.0), double_6, bool_0: false);
                    double num7 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                    double num8 = num7 + num6;
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        num8 = num7 - num6;
                    }
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_6, num8, bool_0: true);
                    leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                }
            }
            flag2 = !flag || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: false);
            if (flag2 && flag3)
            {
                List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint_1.DrawObjects, leadPoint_1.CuttingDirection, bool_2: true, bool_3: false);
                if (list == null)
                {
                    flag2 = false;
                }
                if (flag2)
                {
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(list);
                    flag2 = smethod_69(leadPoint_1);
                }
                if (!flag2)
                {
                    return false;
                }
            }
            return flag2;
        }

        private static bool smethod_8(LineTool lineTool_0, LineTool lineTool_1, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double num3 = 0.0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num3;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num4 = Class208.smethod_1(configuration_0, bool_0: true);
                    num = 2.0 * num4 + mExtraOffsetDistance;
                    num2 = num4 + mExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_73(ref num2, ref double_2, ref double_3);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num5;
                double num6;
                LineTool lineTool = lineTool_1.Clone() as LineTool;
                LineTool lineTool2 = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num7 = num5 + 180.0;
                double num8 = num6 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_2, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_9(LineTool lineTool_0, LineTool lineTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double num3 = 0.0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num3;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num4 = Class208.smethod_1(configuration_0, bool_0: true);
                    num = 2.0 * num4 + mExtraOffsetDistance;
                    num2 = num4 + mExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_73(ref num2, ref double_2, ref double_3);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num5;
                double num6;
                LineTool lineTool = lineTool_1.Clone() as LineTool;
                LineTool lineTool2 = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num7 = num5 + 180.0;
                double num8 = num6 + 180.0;
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    num7 = num5 + 180.0;
                }
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    num8 = num6 - 180.0;
                }
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_2, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_10(LineTool lineTool_0, CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double double_ = 0.0;
            double num2 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            if (bool_3)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                double_2 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_4 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num2;
            leadPoint_1.LeadOutRadius = double_3;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (!bool_3 && flag2)
                {
                    double num3 = Class208.smethod_1(configuration_0, bool_0: true);
                    num = 2.0 * num3 + mExtraOffsetDistance;
                    double_3 = curveTool_0.CurveParam.Radius;
                    double_4 = 1.5 * num3 + mExtraOffsetDistance;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        double_ = num3 + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_73(ref double_, ref double_3, ref double_4);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        double_3 = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                        double_4 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
                    }
                    else if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Line)
                    {
                        double_ = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                    }
                }
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                double num4;
                double num5;
                lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                num5 = num4 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                if (double_4 != 0.0 && double_3 != 0.0)
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        double num7 = num6 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num7, bool_0: true);
                        leadPoint_1.LeadOutLength = double_;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        double num8 = double_4 / (Math.PI * 2.0 * double_3) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num6), double_3, bool_0: false);
                        double leadOutAngle = num6 + num8 + 180.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_3, leadOutAngle, bool_0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint;
                        leadPoint_1.LeadOutLength = double_4;
                        leadPoint_1.LeadOutRadius = double_3;
                        leadPoint_1.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    double_3 = 0.0;
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, double_, num2, double_3, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
                    if (smethod_42(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_11(LineTool lineTool_0, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double leadInLength = 0.0;
            double double_ = 0.0;
            double num = 0.0;
            double double_2 = 0.0;
            double leadOutRadius = 0.0;
            double num2 = 0.0;
            if (bool_3)
            {
                leadInLength = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                double_2 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                double num3 = Class208.smethod_1(configuration_0, bool_0: true);
                if (!bool_3 && flag2 && !leadPoint_1.IsModified)
                {
                    leadInLength = 2.0 * num3 + mExtraOffsetDistance;
                    leadOutRadius = curveTool_0.CurveParam.Radius;
                    num2 = 1.5 * num3 + mExtraOffsetDistance;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        double_ = num3 + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_73(ref double_, ref leadOutRadius, ref num2);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Arc && leadPoint_1.IsLeadInAsArcSelected)
                    {
                        leadOutRadius = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                        num2 = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                    }
                    else
                    {
                        leadInLength = leadInLength = 2.0 * num3 + mExtraOffsetDistance;
                    }
                    if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Arc && leadPoint_1.IsLeadOutAsArcSelected)
                    {
                        num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
                        leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                    }
                    else
                    {
                        leadOutRadius = curveTool_0.CurveParam.Radius;
                        num2 = 1.5 * num3 + mExtraOffsetDistance;
                    }
                }
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                double num4;
                double num5;
                lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                num5 = num4 + 180.0;
                _ = leadPoint_1.LeadCuttingDirection.ManualCuttingDirection;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num5, bool_0: true);
                leadPoint_1.LeadInLength = leadInLength;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                if (num2 != 0.0 && leadOutRadius != 0.0)
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        double num7 = num6 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num7, bool_0: true);
                        leadPoint_1.LeadOutLength = double_;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        double num8 = num2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num6), leadOutRadius, bool_0: false);
                        double leadOutAngle = num6 + num8 + 180.0;
                        if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                        {
                            leadOutAngle = num6 - num8 + 180.0;
                        }
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, leadOutRadius, leadOutAngle, bool_0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint;
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutRadius = leadOutRadius;
                        leadPoint_1.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    leadOutRadius = 0.0;
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, double_, num, leadOutRadius, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_12(CurveTool curveTool_0, LineTool lineTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double leadInLength = 0.0;
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double double_ = 0.0;
            double double_2 = 0.0;
            if (bool_3)
            {
                leadInLength = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                num = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                num3 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_ = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_2 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num2;
            leadPoint_1.LeadOutRadius = double_;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                double num4 = Class208.smethod_1(configuration_0, bool_0: true);
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (!bool_3 && flag2)
                {
                    num3 = 2.0 * num4 + mExtraOffsetDistance;
                    num2 = curveTool_0.CurveParam.Radius;
                    num = 1.5 * num4 + mExtraOffsetDistance;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = 2.0 * num4 + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_73(ref num, ref double_, ref double_2);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        num3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                        num2 = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                    }
                    else
                    {
                        leadInLength = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    }
                    num = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num5;
                double num6;
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num3 != 0.0 && num2 != 0.0)
                {
                    double num7 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num7 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        double num8 = num7;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num8, bool_0: true);
                        leadPoint_1.LeadInLength = leadInLength;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        double num9 = num3 / (Math.PI * 2.0 * num2) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num7), num2, bool_0: false);
                        double leadInAngle = num7 - num9 + 180.0;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, leadInAngle, bool_0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num3;
                        leadPoint_1.LeadInRadius = num2;
                        leadPoint_1.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadInAsArcSelected = false;
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                num6 = num5 + 180.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool_0: true);
                leadPoint_1.LeadOutLength = num;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, num, num2, double_, ref leadPoint_1, num4);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
                    if (smethod_42(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_13(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, ref bool bool_1, ref bool bool_2, bool bool_3, CommonEnums.LeadLocationStrategy leadLocationStrategy_0, CommonEnums.TryLeadAt tryLeadAt_0)
        {
            double leadInLength = 0.0;
            double double_ = 0.0;
            double num = 0.0;
            double num2 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                leadInLength = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = num;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            double num3 = Class208.smethod_1(configuration_0, bool_0: true);
            switch (tryLeadAt_0)
            {
                case CommonEnums.TryLeadAt.PointAt315Angle:
                    {
                        UnitPoint unitPoint5 = CuttingOrderHelper.smethod_38(leadLocationStrategy_0, curveTool_0);
                        if (unitPoint5 == UnitPoint.Empty)
                        {
                            return false;
                        }
                        leadPoint_1.LiloPointOnShape = unitPoint5;
                        bool flag7 = false;
                        bool flag8 = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                        {
                            flag7 = true;
                        }
                        if (!bool_3)
                        {
                            num = 3.0 * num3;
                            num2 = num * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                            double_2 = 3.0 * num3;
                            double_3 = 1.5 * num3 + mExtraOffsetDistance;
                            if (flag7)
                            {
                                BevelCuttingType transitType5 = LeadPoint.GetTransitType(curveTool_0);
                                double extraOffsetDistance5 = GetExtraOffsetDistance(curveTool_0, transitType5);
                                leadInLength = 2.0 * num3 + extraOffsetDistance5;
                            }
                            if (flag8)
                            {
                                BevelCuttingType transitType6 = LeadPoint.GetTransitType(curveTool_0);
                                double extraOffsetDistance6 = GetExtraOffsetDistance(curveTool_0, transitType6);
                                double_ = num3 + extraOffsetDistance6;
                            }
                            if (configuration_0.IsLaserMachine)
                            {
                                smethod_73(ref double_2, ref double_3, ref double_);
                                smethod_70(leadPoint_1);
                            }
                        }
                        double num15 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num15 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        if (num2 != 0.0 && num != 0.0)
                        {
                            if (flag7)
                            {
                                leadPoint_1.IsLeadInAsArcSelected = false;
                                double num16 = num15;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num16, bool_0: true);
                                leadPoint_1.LeadInLength = leadInLength;
                                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                            }
                            else
                            {
                                double num17 = num2 / (Math.PI * 2.0 * num) * 360.0;
                                UnitPoint unitPoint6 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num15), num, bool_0: false);
                                double leadInAngle3 = num15 - num17 + 180.0;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint6, num, leadInAngle3, bool_0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint6;
                                leadPoint_1.LeadInLength = num2;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInAngle = leadInAngle3;
                            }
                        }
                        else if (flag7)
                        {
                            leadPoint_1.IsLeadInAsArcSelected = false;
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (double_3 != 0.0 && double_2 != 0.0)
                        {
                            if (flag8)
                            {
                                leadPoint_1.IsLeadOutAsArcSelected = false;
                                double num18 = num15 - 45.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num18, bool_0: true);
                                leadPoint_1.LeadOutLength = double_;
                                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                            }
                            else
                            {
                                double num19 = double_3 / (Math.PI * 2.0 * double_2) * 360.0;
                                UnitPoint unitPoint7 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num15), double_2, bool_0: false);
                                double leadOutAngle3 = num15 + num19 + 180.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint7, double_2, leadOutAngle3, bool_0: true);
                                leadPoint_1.LeadOutArcCenterPoint = unitPoint7;
                                leadPoint_1.LeadOutLength = double_3;
                                leadPoint_1.LeadOutRadius = double_2;
                                leadPoint_1.LeadOutAngle = leadOutAngle3;
                            }
                        }
                        else if (flag8)
                        {
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, double_, num, double_2, ref leadPoint_1);
                        if (!flag)
                        {
                            flag = false;
                            bool_2 = true;
                        }
                        if (bool_1 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_2 = true;
                            }
                        }
                        if (flag)
                        {
                            int int_2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                            if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_2, int_0, num15))
                            {
                                flag = true;
                            }
                        }
                        break;
                    }
                case CommonEnums.TryLeadAt.MidPoint:
                    {
                        leadPoint_1.LiloPointOnShape = curveTool_0.CurveParam.ArcCenter;
                        bool flag5 = false;
                        bool flag6 = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                        {
                            flag5 = true;
                        }
                        if (!bool_3)
                        {
                            num = 3.0 * num3;
                            num2 = num * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                            double_2 = 3.0 * num3;
                            double_3 = 1.5 * num3 + mExtraOffsetDistance;
                            if (flag5)
                            {
                                BevelCuttingType transitType3 = LeadPoint.GetTransitType(curveTool_0);
                                double extraOffsetDistance3 = GetExtraOffsetDistance(curveTool_0, transitType3);
                                leadInLength = 2.0 * num3 + extraOffsetDistance3;
                            }
                            if (flag6)
                            {
                                BevelCuttingType transitType4 = LeadPoint.GetTransitType(curveTool_0);
                                double extraOffsetDistance4 = GetExtraOffsetDistance(curveTool_0, transitType4);
                                double_ = num3 + extraOffsetDistance4;
                            }
                            if (configuration_0.IsLaserMachine)
                            {
                                smethod_73(ref double_2, ref double_3, ref double_);
                                smethod_70(leadPoint_1);
                            }
                        }
                        double num10 = curveTool_0.CurveParam.GetCurveBisectorAngle();
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num10 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        if (num2 != 0.0 && num != 0.0)
                        {
                            if (flag5)
                            {
                                leadPoint_1.IsLeadInAsArcSelected = false;
                                double num11 = num10;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num11, bool_0: true);
                                leadPoint_1.LeadInLength = leadInLength;
                                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                            }
                            else
                            {
                                double num12 = num2 / (Math.PI * 2.0 * num) * 360.0;
                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num10), num, bool_0: false);
                                double leadInAngle2 = num10 - num12 + 180.0;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, num, leadInAngle2, bool_0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint3;
                                leadPoint_1.LeadInLength = num2;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInAngle = leadInAngle2;
                            }
                        }
                        else if (flag5)
                        {
                            leadPoint_1.IsLeadInAsArcSelected = false;
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (double_3 != 0.0 && double_2 != 0.0)
                        {
                            if (flag6)
                            {
                                leadPoint_1.IsLeadOutAsArcSelected = false;
                                double num13 = num10 - 45.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num13, bool_0: true);
                                leadPoint_1.LeadOutLength = double_;
                                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                            }
                            else
                            {
                                double num14 = double_3 / (Math.PI * 2.0 * double_2) * 360.0;
                                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num10), double_2, bool_0: false);
                                double leadOutAngle2 = num10 + num14 + 180.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint4, double_2, leadOutAngle2, bool_0: true);
                                leadPoint_1.LeadOutArcCenterPoint = unitPoint4;
                                leadPoint_1.LeadOutLength = double_3;
                                leadPoint_1.LeadOutRadius = double_2;
                                leadPoint_1.LeadOutAngle = leadOutAngle2;
                            }
                        }
                        else if (flag6)
                        {
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, double_, num, double_2, ref leadPoint_1);
                        if (!flag)
                        {
                            flag = false;
                            bool_2 = true;
                        }
                        if (bool_1 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_2 = true;
                            }
                        }
                        if (flag)
                        {
                            int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                            if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, num10))
                            {
                                flag = true;
                            }
                        }
                        break;
                    }
                default:
                    {
                        if (!(unitPoint_0 != UnitPoint.Empty))
                        {
                            break;
                        }
                        leadPoint_1.LiloPointOnShape = unitPoint_0;
                        bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                        bool flag3 = false;
                        bool flag4 = false;
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                        {
                            flag3 = true;
                        }
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_1))
                        {
                            flag4 = true;
                        }
                        if (!bool_3 && flag2)
                        {
                            num = 3.0 * num3;
                            num2 = num * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                            double_2 = 3.0 * num3;
                            double_3 = 1.5 * num3 + mExtraOffsetDistance;
                            if (flag3)
                            {
                                BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                                double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                                leadInLength = 2.0 * num3 + extraOffsetDistance;
                            }
                            if (flag4)
                            {
                                BevelCuttingType transitType2 = LeadPoint.GetTransitType(curveTool_1);
                                double extraOffsetDistance2 = GetExtraOffsetDistance(curveTool_1, transitType2);
                                double_ = num3 + extraOffsetDistance2;
                            }
                        }
                        else
                        {
                            if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Arc)
                            {
                                num = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                                num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                            }
                            else if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Line)
                            {
                                leadInLength = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                            }
                            if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Arc)
                            {
                                double_2 = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                                double_3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
                            }
                            else if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Line)
                            {
                                double_ = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                            }
                        }
                        if (num2 != 0.0 && num != 0.0)
                        {
                            double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                            {
                                num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                            }
                            if (flag3)
                            {
                                leadPoint_1.IsLeadInAsArcSelected = false;
                                double num5 = num4;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num5, bool_0: true);
                                leadPoint_1.LeadInLength = leadInLength;
                                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                            }
                            else
                            {
                                double num6 = num2 / (Math.PI * 2.0 * num) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4), num, bool_0: false);
                                double leadInAngle = num4 - num6 + 180.0;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num, leadInAngle, bool_0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint;
                                leadPoint_1.LeadInLength = num2;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInAngle = leadInAngle;
                            }
                        }
                        else if (flag3)
                        {
                            leadPoint_1.IsLeadInAsArcSelected = false;
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_1))
                        {
                        }
                        if (double_3 != 0.0 && double_2 != 0.0)
                        {
                            double num7 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
                            {
                                num7 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
                            }
                            if (flag4)
                            {
                                leadPoint_1.IsLeadOutAsArcSelected = false;
                                double num8 = num7 - 45.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num8, bool_0: true);
                                leadPoint_1.LeadOutLength = double_;
                                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                            }
                            else
                            {
                                double num9 = double_3 / (Math.PI * 2.0 * double_2) * 360.0;
                                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num7), double_2, bool_0: false);
                                double leadOutAngle = num7 + num9 + 180.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, leadOutAngle, bool_0: true);
                                leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                                leadPoint_1.LeadOutLength = double_3;
                                leadPoint_1.LeadOutRadius = double_2;
                                leadPoint_1.LeadOutAngle = leadOutAngle;
                            }
                        }
                        else if (flag4)
                        {
                            leadPoint_1.IsLeadOutAsArcSelected = false;
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, double_, num, double_2, ref leadPoint_1);
                        if (!flag)
                        {
                            flag = false;
                            bool_2 = true;
                        }
                        if (bool_1 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                                break;
                            }
                            flag = false;
                            bool_2 = true;
                        }
                        break;
                    }
            }
            return flag;
        }

        private static bool smethod_14(CurveTool curveTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_1, ref bool bool_2, bool bool_3, CommonEnums.LeadLocationStrategy leadLocationStrategy_0)
        {
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            double double_8 = 0.0;
            if (bool_3)
            {
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                double_3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                double_4 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_5 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_6 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = double_3;
            leadPoint_1.LeadOutRadius = double_5;
            bool flag;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            double num = Class208.smethod_1(configuration_0, bool_0: true);
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (leadPoint_1.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_1, drawingObjects, ref double_3, ref double_4, ref double_, ref double_7, ref double_5, ref double_6, ref double_2, ref double_8);
            }
            UnitPoint unitPoint = CuttingOrderHelper.smethod_38(leadLocationStrategy_0, curveTool_0);
            if (unitPoint == UnitPoint.Empty)
            {
                return false;
            }
            if (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero)
            {
                leadPoint_1.LiloPointOnShape = unitPoint;
            }
            bool flag2 = false;
            bool flag3 = false;
            if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
            {
                flag2 = true;
            }
            if (!bool_3 && !leadPoint_1.IsModified)
            {
                double_3 = 3.0 * num;
                double_4 = double_3 * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                double_5 = 3.0 * num;
                double_6 = 1.5 * num + mExtraOffsetDistance;
                if (flag2)
                {
                    BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                    double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                    double_ = 2.0 * num + extraOffsetDistance;
                }
                if (flag3)
                {
                    BevelCuttingType transitType2 = LeadPoint.GetTransitType(curveTool_0);
                    double extraOffsetDistance2 = GetExtraOffsetDistance(curveTool_0, transitType2);
                    double_2 = num + extraOffsetDistance2;
                }
                if (configuration_0.IsLaserMachine)
                {
                    smethod_73(ref double_5, ref double_6, ref double_2);
                    smethod_70(leadPoint_1);
                }
            }
            double num2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
            {
                num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            if (double_4 != 0.0 && double_3 != 0.0)
            {
                if (flag2)
                {
                    leadPoint_1.IsLeadInAsArcSelected = false;
                    double num3 = num2;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num3, bool_0: true);
                    leadPoint_1.LeadInLength = double_;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                else
                {
                    double num4 = double_4 / (Math.PI * 2.0 * double_3) * 360.0;
                    UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num2), double_3, bool_0: false);
                    double leadInAngle = num2 - num4 + 180.0;
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        leadInAngle = num2 + num4 + 180.0;
                    }
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_3, leadInAngle, bool_0: true);
                    leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                    leadPoint_1.LeadInLength = double_4;
                    leadPoint_1.LeadInRadius = double_3;
                    leadPoint_1.LeadInAngle = leadInAngle;
                }
            }
            else if (flag2)
            {
                leadPoint_1.IsLeadInAsArcSelected = false;
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else
            {
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            if (double_6 != 0.0 && double_5 != 0.0)
            {
                if (flag3)
                {
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    double num5 = num2 - 45.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num5, bool_0: true);
                    leadPoint_1.LeadOutLength = double_2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                else
                {
                    double num6 = double_6 / (Math.PI * 2.0 * double_5) * 360.0;
                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num2), double_5, bool_0: false);
                    double leadOutAngle = num2 + num6 + 180.0;
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        leadOutAngle = num2 - num6 + 180.0;
                    }
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint3, double_5, leadOutAngle, bool_0: true);
                    leadPoint_1.LeadOutArcCenterPoint = unitPoint3;
                    leadPoint_1.LeadOutLength = double_6;
                    leadPoint_1.LeadOutRadius = double_5;
                    leadPoint_1.LeadOutAngle = leadOutAngle;
                }
            }
            else if (flag3)
            {
                leadPoint_1.IsLeadOutAsArcSelected = false;
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else
            {
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, double_, double_2, double_3, double_5, ref leadPoint_1);
            if (!flag)
            {
                flag = false;
                bool_2 = true;
            }
            if (bool_1 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool_2 = true;
                }
            }
            return flag;
        }

        private static bool smethod_15(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, CommonEnums.LeadLocationStrategy leadLocationStrategy_0)
        {
            double num = 0.0;
            double double_ = 0.0;
            double leadInRadius = 0.0;
            double num2;
            double leadOutRadius = 0.0;
            double num3 = 0.0;
            if (bool_2)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double num4 = Class208.smethod_1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                leadInRadius = 2.0 * num4;
                num2 = leadInRadius * 2.0 * 3.14 / 2.0 + mExtraOffsetDistance;
                leadOutRadius = 2.0 * num4;
                num3 = leadOutRadius * 2.0 * 3.14 / 4.0 + mExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_73(ref double_, ref leadOutRadius, ref num3);
                    smethod_70(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                num3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
            }
            int num5 = -45;
            int num6 = 45;
            int num7 = 8;
            switch (leadLocationStrategy_0)
            {
                case CommonEnums.LeadLocationStrategy.BottomRight:
                case CommonEnums.LeadLocationStrategy.RightBottom:
                    num5 = -45;
                    break;
                case CommonEnums.LeadLocationStrategy.BottomLeft:
                case CommonEnums.LeadLocationStrategy.LeftBottom:
                    num5 = 225;
                    break;
                case CommonEnums.LeadLocationStrategy.TopLeft:
                case CommonEnums.LeadLocationStrategy.LeftTop:
                    num5 = 135;
                    break;
                case CommonEnums.LeadLocationStrategy.TopRight:
                case CommonEnums.LeadLocationStrategy.RightTop:
                    num5 = 45;
                    break;
            }
            int num8 = 0;
            while (true)
            {
                if (num8 < num7)
                {
                    if (num5 == -45)
                    {
                        num5 = 315;
                    }
                    leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num5, bool_0: true);
                    if (num2 != 0.0 && leadInRadius != 0.0)
                    {
                        double num9 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        num9 = num5 + 180 - num9;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadInRadius, bool_0: false);
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num9, bool_0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num2;
                        leadPoint_1.LeadInRadius = leadInRadius;
                        leadPoint_1.LeadInAngle = num9;
                    }
                    else
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    if (num3 != 0.0 && leadOutRadius != 0.0)
                    {
                        double num10 = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        num10 = num5 - 180 + num10;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadOutRadius, bool_0: false);
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, num10, bool_0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                        leadPoint_1.LeadOutLength = num3;
                        leadPoint_1.LeadOutRadius = leadOutRadius;
                        leadPoint_1.LeadOutAngle = num10;
                    }
                    else
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, double_, leadInRadius, leadOutRadius, ref leadPoint_1);
                    if (!flag)
                    {
                        flag = false;
                        bool_1 = true;
                    }
                    if (bool_0 && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            bool_1 = true;
                        }
                    }
                    if (flag)
                    {
                        break;
                    }
                    if (num5 == 315)
                    {
                        num5 = -45;
                    }
                    num5 += num6;
                    num8++;
                    continue;
                }
                return flag;
            }
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            double num11 = (num5 + 180.0) % 360.0;
            CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num5, num11);
            curveParameter.Direction = CommonEnums.eArc3PDirection.kCW;
            CurveParameter shapeParam = curveParameter;
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
            CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num11, num5);
            curveParameter2.Direction = CommonEnums.eArc3PDirection.kCW;
            CurveParameter shapeParam2 = curveParameter2;
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            smethod_74(leadPoint_1, configuration_0);
            return true;
        }

        private static bool smethod_16(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            double num = 0.0;
            double double_ = 0.0;
            double leadInRadius = 0.0;
            double num2;
            double leadOutRadius = 0.0;
            double num3 = 0.0;
            if (bool_2)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double num4 = Class208.smethod_1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                leadInRadius = 2.0 * num4;
                num2 = leadInRadius * 2.0 * 3.14 / 2.0 + mExtraOffsetDistance;
                leadOutRadius = 2.0 * num4;
                num3 = leadOutRadius * 2.0 * 3.14 / 4.0 + mExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_73(ref double_, ref leadOutRadius, ref num3);
                    smethod_70(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                num3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
            }
            double num5;
            num5 = LineHelper.LineAngle(circleTool_0.CircleParam.CenterPoint, leadPoint_1.LiloPointOnShape);
            if (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero)
            {
                leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num5, bool_0: true);
            }
            if (num2 != 0.0 && leadInRadius != 0.0)
            {
                double num6 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                num6 = (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CCW) ? (num5 + 180.0 - num6) : (num5 - 180.0 + num6);
                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadInRadius, bool_0: false);
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num6, bool_0: true);
                leadPoint_1.LeadInArcCenterPoint = unitPoint;
                leadPoint_1.LeadInLength = num2;
                leadPoint_1.LeadInRadius = leadInRadius;
                leadPoint_1.LeadInAngle = num6;
            }
            else
            {
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            if (num3 != 0.0 && leadOutRadius != 0.0)
            {
                double num7 = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                num7 = (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != CommonEnums.eRotationDirection.CW) ? (num5 + 180.0 - num7) : (num5 - 180.0 + num7);
                UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadOutRadius, bool_0: false);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, num7, bool_0: true);
                leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                leadPoint_1.LeadOutLength = num3;
                leadPoint_1.LeadOutRadius = leadOutRadius;
                leadPoint_1.LeadOutAngle = num7;
            }
            else
            {
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, double_, leadInRadius, leadOutRadius, ref leadPoint_1);
            if (!flag)
            {
                flag = false;
                bool_1 = true;
            }
            if (bool_0 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool_1 = true;
                }
            }
            if (flag)
            {
                smethod_74(leadPoint_1, configuration_0);
                return true;
            }
            return flag;
        }

        private static bool smethod_17(EllipseTool ellipseTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            double num = 0.0;
            double double_ = 0.0;
            double leadInRadius = 0.0;
            double num2;
            double leadOutRadius = 0.0;
            double num3 = 0.0;
            if (bool_2)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                leadOutRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                num3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double num4 = Class208.smethod_1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                leadInRadius = 3.0 * num4;
                num2 = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                leadOutRadius = 3.0 * num4;
                num3 = 1.5 * num4 + mExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_73(ref double_, ref leadOutRadius, ref num3);
                    smethod_70(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                num3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
            }
            List<IDrawObject> list = new();
            list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool_0);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW);
            double num5 = (ellipseTool_0.EllipseParam.XRadius > ellipseTool_0.EllipseParam.YRadius) ? ellipseTool_0.EllipseParam.XRadius : ellipseTool_0.EllipseParam.YRadius;
            num5 += CommonConstants.MMScan;
            int num6 = -45;
            IDrawObject ellipsePolyLineAtAngle;
            while (true)
            {
                if (num6 < 360)
                {
                    if (num6 == -45)
                    {
                        num6 = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num5, ellipseTool_0.EllipseParam.CenterPoint, num6);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num7 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num7 != -1)
                        {
                            num7 = (num7 == 0) ? (list.Count - 1) : (num7 - 1);
                            drawObject = list[num7];
                        }
                        leadPoint_1.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                        UnitPoint unitPoint_ = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint_2 = drawObject.ShapeParam.Points[1];
                        double num8 = LineHelper.LineAngle(unitPoint_, unitPoint_2);
                        if (num2 != 0.0 && leadInRadius != 0.0)
                        {
                            double num9 = num2 / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num8 + 90.0), leadInRadius, bool_0: false);
                            double num10 = LineHelper.LineAngle(unitPoint, leadPoint_1.LiloPointOnShape);
                            double leadInAngle = num10 - num9;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool_0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint;
                            leadPoint_1.LeadInLength = num2;
                            leadPoint_1.LeadInRadius = leadInRadius;
                            leadPoint_1.LeadInAngle = leadInAngle;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (leadOutRadius != 0.0 && num3 != 0.0)
                        {
                            double num11 = num3 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num8 + 90.0), leadOutRadius, bool_0: false);
                            double num12 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                            double leadOutAngle = num12 + num11;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, leadOutAngle, bool_0: true);
                            leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                            leadPoint_1.LeadOutLength = num3;
                            leadPoint_1.LeadOutRadius = leadOutRadius;
                            leadPoint_1.LeadOutAngle = leadOutAngle;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, double_, leadInRadius, leadOutRadius, ref leadPoint_1);
                        if (!flag)
                        {
                            flag = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_1 = true;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                        if (num6 == 315)
                        {
                            num6 = -45;
                        }
                    }
                    num6 += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> list2 = new();
            int num13 = list.IndexOf(ellipsePolyLineAtAngle);
            list2.Add(ellipsePolyLineAtAngle);
            if (num13 != list.Count - 1)
            {
                list2.AddRange(list.Skip(num13 + 1));
            }
            if (num13 > 0)
            {
                list2.AddRange(list.Take(num13));
            }
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            smethod_74(leadPoint_1, configuration_0);
            return true;
        }

        public static bool GetInnerCloseShapeLeadPoint(BevelCuttingType bevelCuttingType_0, LeadPoint leadPoint_1, List<CAMShapeTool> list_0, Configuration configuration_0, Func<bool> func_27, bool bool_0, bool bool_1, bool bool_2 = false)
        {
            bool bool_3 = false;
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            if ((list_1.Count != 1 || list_1[0].ObjectType != CommonEnums.eShape.Circle) && ShapeHelper.GetShapeDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop }) == CommonEnums.eArc3PDirection.kCW)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(list_1);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
            CommonEnums.eShape eShape_ = ShapeHelper.smethod_97(list_1);
            CommonEnums.DrawingObjectCollectionType drawingObjectCollectionType = ShapeHelper.smethod_100(list_1, bool_0: true);
            UnitPoint unitPoint_ = ShapeHelper.smethod_98(eShape_, list_1);
            List<IDrawObject> list_2 = new();
            switch (drawingObjectCollectionType)
            {
                case CommonEnums.DrawingObjectCollectionType.OnlyLines:
                    list_2 = CuttingOrderHelper.ArrangeLineObjectsAccordingToWiderAngle(bool_0: false, list_1);
                    break;
                default:
                    list_2 = CuttingOrderHelper.GetBottomRightObjects(closeShapeTool, list_1);
                    break;
                case CommonEnums.DrawingObjectCollectionType.OnlyArcs:
                case CommonEnums.DrawingObjectCollectionType.LinesAndArcs:
                    if (ShapeHelper.smethod_102(closeShapeTool, list_1))
                    {
                        list_2 = CuttingOrderHelper.ArrangeDrawingObjectsAccordingToConvexArcOrCurve(closeShapeTool, list_1);
                    }
                    else if (drawingObjectCollectionType == CommonEnums.DrawingObjectCollectionType.LinesAndArcs)
                    {
                        list_2 = CuttingOrderHelper.ArrangeDrawingObjectsAccordingToLongestLine(list_1);
                    }
                    else
                    {
                        list_2 = CuttingOrderHelper.GetBottomRightObjects(closeShapeTool, list_1);
                    }
                    break;
            }
            list_2 = list_2.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Marking).ToList();
            if (list_2.IsNullOrEmpty())
            {
                list_2 = list_1;
            }
            int count = list_2.Count;
            int int_0 = 0;
            while (true)
            {
                if (int_0 < count)
                {
                    int int_1 = closeShapeTool2.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject idrawObject_0) => idrawObject_0.Id == list_2[int_0].Id);
                    bool flag = false;
                    switch (drawingObjectCollectionType)
                    {
                        case CommonEnums.DrawingObjectCollectionType.OnlyLines:
                            flag = smethod_23(bevelCuttingType_0, eShape_, unitPoint_, UnitPoint.Empty, list_1, int_1, closeShapeTool, closeShapeTool2, list_0, configuration_0, ref leadPoint_1, ref bool_3, ref bool_0);
                            break;
                        case CommonEnums.DrawingObjectCollectionType.None:
                        case CommonEnums.DrawingObjectCollectionType.OnlyArcs:
                        case CommonEnums.DrawingObjectCollectionType.LinesAndArcs:
                            flag = smethod_19(bevelCuttingType_0, list_1, int_1, closeShapeTool, closeShapeTool2, list_0, configuration_0, ref leadPoint_1, ref bool_0, ref bool_3, bool_1);
                            break;
                    }
                    if (bool_2 && flag)
                    {
                        List<IDrawObject> list = CAxisHelper.CalculateCAxisForTranistLeadPointObjects(leadPoint_1.DrawObjects, leadPoint_1.CuttingDirection, bool_2: false, bool_3: false);
                        if (list == null)
                        {
                            flag = false;
                        }
                        if (flag)
                        {
                            leadPoint_1.DrawObjects.Clear();
                            leadPoint_1.DrawObjects.AddRange(list);
                            flag = smethod_69(leadPoint_1);
                        }
                        if (!flag)
                        {
                            leadPoint_1.DrawObjects.Clear();
                            leadPoint_1.DrawObjects.AddRange(list_1);
                            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
                            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
                        }
                    }
                    if (flag)
                    {
                        break;
                    }
                    if (bool_3 && int_0 == count - 1 && func_27 != null)
                    {
                        func_27();
                        if (Class206.bool_3)
                        {
                            int_0 = -1;
                            bool_0 = false;
                        }
                    }
                    int_0++;
                    continue;
                }
                throw new LeadPointFailedException();
            }
            return true;
        }

        public static bool GetInnerCloseShapeLeadPointForObjects(UpdateLeadPointInput updateLeadPointInput_0, LeadPoint leadPoint_1, List<CAMShapeTool> list_0, Configuration configuration_0, bool bool_0, bool bool_1)
        {
            bool bool_2 = false;
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            Tuple<int, IDrawObject> tuple = ShapeHelper.smethod_91(list_1, updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape, 3.0);
            if (tuple == null)
            {
                return false;
            }
            int item = tuple.Item1;
            if (!updateLeadPointInput_0.OldLeadPoint.DrawObjects.First().Id.Equals(tuple.Item2.Id))
            {
                list_1.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(updateLeadPointInput_0.OldLeadPoint.DrawObjects.First().Id));
            }
            CommonEnums.eShape eShape_ = ShapeHelper.smethod_97(list_1);
            CommonEnums.DrawingObjectCollectionType drawingObjectCollectionType = ShapeHelper.smethod_100(list_1, bool_0: true);
            UnitPoint unitPoint_ = ShapeHelper.smethod_98(eShape_, list_1);
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(list_1);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
            bool flag = false;
            if (drawingObjectCollectionType == CommonEnums.DrawingObjectCollectionType.OnlyLines)
            {
                List<IDrawObject> list = updateLeadPointInput_0.OldLeadPoint.DrawObjects.CloneWithSameId();
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                {
                    closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list);
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(list);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list);
                }
                flag = smethod_24(updateLeadPointInput_0.BevelType, eShape_, unitPoint_, updateLeadPointInput_0.OldLeadPoint.LiloPointOnShape, (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection) ? list : list_1, (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == leadPoint_1.CuttingDirection) ? item : 0, closeShapeTool, closeShapeTool2, list_0, configuration_0, updateLeadPointInput_0.OldLeadPoint, ref leadPoint_1, ref bool_2, ref bool_0);
            }
            else
            {
                flag = smethod_20(updateLeadPointInput_0.OldLeadPoint, updateLeadPointInput_0.BevelType, list_1, item, closeShapeTool, closeShapeTool2, list_0, configuration_0, ref leadPoint_1, ref bool_0, ref bool_2, bool_1);
            }
            if (!flag)
            {
                flag = MoveLeadInLeadOutPointsWithOriginalShapesV2(leadPoint_1, updateLeadPointInput_0.TargetShape as CloseShapeTool, closeShapeTool2, ref leadPoint_1.LiloPointOnShape, bool_0: true, 3.0, null, updateLeadPointInput_0);
            }
            mOldLeadPoint = null;
            return flag;
        }

        public static bool GetInnerCloseShapeLeadPoint(BevelCuttingType bevelCuttingType_0, LeadPoint leadPoint_1, LeadPoint leadPoint_2, List<CAMShapeTool> list_0, int int_0, UnitPoint unitPoint_0, Configuration configuration_0, Func<bool> func_27, bool bool_0)
        {
            mOldLeadPoint = leadPoint_2;
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_1.DrawObjects);
            List<IDrawObject> drawingObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
            string id = closeShapeTool.Id;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            List<IDrawObject> list_1 = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_1);
            if (ShapeHelper.GetDirection(list_1, new List<CommonEnums.eOperationMode> { CommonEnums.eOperationMode.Loop }) == CommonEnums.eArc3PDirection.kCW)
            {
                ShapeHelper.ReverseShapes(ref list_1);
            }
            CloseShapeTool closeShapeTool2 = (CloseShapeTool)closeShapeTool.Clone();
            closeShapeTool2.Id = id;
            closeShapeTool2.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool2.CloseShapeParam.DrawingObjects.AddRange(list_1);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(list_1);
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list_1);
            bool bool_2 = false;
            CommonEnums.eShape eShape_ = ShapeHelper.smethod_97(list_1);
            UnitPoint unitPoint_1 = ShapeHelper.smethod_98(eShape_, list_1);
            List<IDrawObject> list = list_1;
            int count = list.Count;
            int num = 0;
            while (true)
            {
                if (num < count)
                {
                    if (smethod_23(bevelCuttingType_0, eShape_, unitPoint_1, unitPoint_0, list_1, int_0, closeShapeTool, closeShapeTool2, list_0, configuration_0, ref leadPoint_1, ref bool_2, ref bool_0))
                    {
                        break;
                    }
                    if (bool_2 && num == count - 1 && func_27 != null)
                    {
                        func_27();
                        if (Class206.bool_3)
                        {
                            num = -1;
                            bool_0 = false;
                        }
                    }
                    num++;
                    continue;
                }
                throw new LeadPointFailedException();
            }
            return true;
        }

        public static bool IsValidConfigurationForInnnerLeadOutZero(int int_0, int int_1, int int_2, int int_3)
        {
            MachineMasterDataProvider machineMasterDataProvider = MachineMasterDataProvider.GetMachineMasterDataProvider();
            Dictionary<int, string> machineMastersMachineNames = machineMasterDataProvider.GetMachineMastersMachineNames();
            string text = machineMastersMachineNames[int_0];
            string text2;
            if ((text2 = text.ToUpper()) != null && text2 == "PLASMA")
            {
                Dictionary<int, string> materialMasterByMachineId = MaterialMasterDataProvider.GetMaterialMasterDataProvider().GetMaterialMasterByMachineId(int_0);
                string value = string.Empty;
                if (materialMasterByMachineId.TryGetValue(int_1, out value) && (value.ToUpper().Equals("MILDSTEEL") || value.ToUpper().Equals("STAINLESSSTEEL") || value.ToUpper().Equals("ALUMINUM")))
                {
                    string value2 = string.Empty;
                    Dictionary<int, string> materialTypeNames = MaterialTypeDataProvider.GetMaterialTypeDataProvider().GetMaterialTypeNames(int_1);
                    if (materialTypeNames.TryGetValue(int_2, out value2) && (value2.ToUpper().Equals("30A") || value2.ToUpper().Equals("40A") || value2.ToUpper().Equals("80A") || value2.ToUpper().Equals("45A N2N2") || value2.ToUpper().Equals("45A F5N2") || value2.ToUpper().Equals("80A AIR AIR") || value2.ToUpper().Equals("80A F5N2")))
                    {
                        MaterialLeadSettingsDataProvider materialLeadSettingsDataProvider = MaterialLeadSettingsDataProvider.GetMaterialLeadSettingsDataProvider();
                        MaterialDataSet.MaterialLeadSettingsRow materialLeadSettingRow = materialLeadSettingsDataProvider.GetMaterialLeadSettingRow(int_3);
                        if (materialLeadSettingRow == null)
                        {
                            return false;
                        }
                        return true;
                    }
                }
            }
            return false;
        }

        private static bool smethod_19(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            IDrawObject drawObject = list_0[int_0];
            _ = LeadHelper.MaterialThickness;
            mExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType_0);
            double num = leadPoint_1.LeadInRadius;
            double double_ = leadPoint_1.LeadOutRadius;
            double num2 = leadPoint_1.LeadInLength;
            double double_2 = leadPoint_1.LeadOutLength;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            double num3 = Class208.smethod_1(configuration_0, bool_0: false);
            if (!bool_2)
            {
                num = 3.0 * num3;
                num2 = num * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                leadPoint_1.IsLeadOutAsArcSelected = false;
                double_2 = CommonConstants.MMScan;
                double_ = CommonConstants.MMScan;
                leadPoint_1.LeadInRadius = num;
                leadPoint_1.LeadOutRadius = double_;
                leadPoint_1.LeadInLength = num2;
                leadPoint_1.LeadOutLength = double_2;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_72(ref double_2, ref double_);
                    smethod_70(leadPoint_1);
                }
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (IsValidConfigurationForInnnerLeadOutZero(configuration.MachineId, configuration.MaterialId, configuration.MaterialTypeId, configuration.MaterialThicknessId))
            {
                double_2 = 0.0;
                double_ = 0.0;
                leadPoint_1.LeadOutRadius = double_;
                leadPoint_1.LeadOutLength = double_2;
            }
            switch (drawObject.ObjectType)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint_1.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        double num14 = num2 / (Math.PI * 2.0 * num) * 360.0;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), num, bool_0: false);
                        double num15 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                        if (num2 != 0.0 && num != 0.0)
                        {
                            double num16 = num15 - num14;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, num, num16, bool_0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (double_2 != 0.0 && double_ != 0.0)
                        {
                            double num17 = double_2 / (Math.PI * 2.0 * double_) * 360.0;
                            double num18 = shapeAngle + num17;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num18, bool_0: true);
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        bool flag2;
                        flag2 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                        if (!flag2)
                        {
                            flag2 = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag2)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                            {
                                flag2 = true;
                            }
                            else
                            {
                                flag2 = false;
                                bool_1 = true;
                            }
                        }
                        if (flag2 || int_0 == list_0.Count - 1)
                        {
                            if (flag2)
                            {
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                                LineParameter lineParameter2 = new(leadPoint_1.LiloPointOnShape, lineParameter.EndPoint);
                                lineParameter2.Bevel = lineParameter.Bevel;
                                LineParameter shapeParam3 = lineParameter2;
                                LineParameter lineParameter3 = new(lineParameter.StartPoint, leadPoint_1.LiloPointOnShape);
                                lineParameter3.Bevel = lineParameter.Bevel;
                                LineParameter shapeParam4 = lineParameter3;
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam3));
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam4));
                                List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(int_0 + 1).ToList();
                                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list);
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                smethod_74(leadPoint_1, configuration_0);
                            }
                            return flag2;
                        }
                        break;
                    }
                case CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = (CurveTool)drawObject;
                        double num19 = curveTool.CurveParam.GetCurveBisectorAngle();
                        UnitPoint arcCenter = curveTool.CurveParam.ArcCenter;
                        leadPoint_1.LiloPointOnShape = arcCenter;
                        bool flag3 = false;
                        if (!closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num19 += 180.0;
                            flag3 = true;
                        }
                        if (!bool_2)
                        {
                            double radius2 = curveTool.CurveParam.Radius;
                            double num20 = radius2 * 2.0;
                            if (configuration_0.IsLaserMachine)
                            {
                                if (num20 <= 3.0 * CommonConstants.MMScan)
                                {
                                    num = radius2 / 2.0;
                                    num2 = Math.PI * 2.0 * num / 2.0;
                                    leadPoint_1.LeadInRadius = num;
                                    leadPoint_1.LeadInLength = num2;
                                }
                            }
                            else if (num20.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                num = num20 / 4.0;
                                num2 = 0.79 * num20;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInLength = num2;
                            }
                        }
                        bool flag4 = true;
                        while (true)
                        {
                            if (num2 == 0.0 || num == 0.0)
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num21 = num2 / (Math.PI * 2.0 * num) * 360.0;
                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num19 + 180.0), num, bool_0: false);
                                double num22 = num19 - num21;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, num, num22, bool_0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint3;
                            }
                            if (closeShapeTool_1.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead) || !flag4)
                            {
                                break;
                            }
                            num19 += 180.0;
                            flag4 = false;
                        }
                        if (double_2 != 0.0 && double_ != 0.0)
                        {
                            double num23 = double_2 / (Math.PI * 2.0 * double_) * 360.0;
                            double num24 = num19 + 90.0 + num23;
                            if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                            {
                                num24 += 180.0;
                            }
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num24, bool_0: true);
                            if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                            {
                                num24 += 180.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num24, bool_0: true);
                            }
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        bool flag5;
                        flag5 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                        if (!flag5)
                        {
                            flag5 = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag5)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_1))
                            {
                                flag5 = true;
                            }
                            else
                            {
                                flag5 = false;
                                bool_1 = true;
                            }
                        }
                        if (!flag5 && int_0 != list_0.Count - 1)
                        {
                            break;
                        }
                        if (flag3)
                        {
                            num19 -= 180.0;
                        }
                        if (flag5)
                        {
                            num19 = curveTool.CurveParam.GetCurveBisectorAngle();
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                            CurveParameter curveParameter3 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num19, curveTool.CurveParam.EndAngle);
                            curveParameter3.Direction = curveTool.CurveParam.Direction;
                            curveParameter3.IsGenerated = curveTool.CurveParam.IsGenerated;
                            curveParameter3.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                            curveParameter3.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                            curveParameter3.IsLastCut = curveTool.CurveParam.IsLastCut;
                            curveParameter3.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                            CurveParameter curveParameter4 = curveParameter3;
                            double num25 = 0.0;
                            if (curveParameter4.Bevel != null)
                            {
                                num25 = curveParameter4.Bevel.CAxisEndAngle - curveParameter4.SweepAngle;
                                curveParameter4.Bevel.CAxisStartAngle = num25;
                            }
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4));
                            CurveParameter curveParameter5 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, num19);
                            curveParameter5.Direction = curveTool.CurveParam.Direction;
                            curveParameter5.IsGenerated = curveTool.CurveParam.IsGenerated;
                            curveParameter5.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                            curveParameter5.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                            curveParameter5.IsLastCut = curveTool.CurveParam.IsLastCut;
                            curveParameter5.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                            CurveParameter curveParameter6 = curveParameter5;
                            if (curveParameter6.Bevel != null)
                            {
                                curveParameter6.Bevel.CAxisEndAngle = num25;
                            }
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter6));
                            List<IDrawObject> list2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(int_0 + 1).ToList();
                            list2.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
                            leadPoint_1.DrawObjects.Clear();
                            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                            smethod_74(leadPoint_1, configuration_0);
                        }
                        return flag5;
                    }
                case CommonEnums.eShape.Ellipse:
                    {
                        EllipseTool ellipseTool = drawObject as EllipseTool;
                        List<IDrawObject> list3 = new();
                        list3 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                        list3 = ShapeHelper.ArrangeShapesInContinuousOrder(list3, CommonEnums.eArc3PDirection.kCCW);
                        double num26 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                        num26 += CommonConstants.MMScan;
                        for (int i = -45; i < 360; i += 45)
                        {
                            if (i == -45)
                            {
                                i = 315;
                            }
                            IDrawObject ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list3, num26, ellipseTool.EllipseParam.CenterPoint, i);
                            if (ellipsePolyLineAtAngle == null)
                            {
                                continue;
                            }
                            IDrawObject idrawObject_ = ellipsePolyLineAtAngle;
                            int num27 = list3.IndexOf(ellipsePolyLineAtAngle);
                            if (num27 != -1)
                            {
                                num27 = (num27 == 0) ? (list3.Count - 1) : (num27 - 1);
                                idrawObject_ = list3[num27];
                            }
                            leadPoint_1.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                            double num28 = num2 / (Math.PI * 2.0 * num) * 360.0;
                            UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), num, bool_0: false);
                            double num29 = LineHelper.LineAngle(unitPoint4, leadPoint_1.LiloPointOnShape);
                            if (num2 != 0.0 && num != 0.0)
                            {
                                double leadInAngle = num29 - num28;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, num, leadInAngle, bool_0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint4;
                                leadPoint_1.LeadInLength = num2;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInAngle = leadInAngle;
                            }
                            else
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            if (double_2 != 0.0 && double_ != 0.0)
                            {
                                double num30 = double_2 / (Math.PI * 2.0 * double_) * 360.0;
                                double leadOutAngle = i + 90 + num30;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, leadOutAngle, bool_0: true);
                                leadPoint_1.LeadOutLength = double_2;
                                leadPoint_1.LeadOutRadius = double_;
                                leadPoint_1.LeadOutAngle = leadOutAngle;
                            }
                            else
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            bool flag6;
                            flag6 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                            if (!flag6)
                            {
                                flag6 = false;
                                bool_1 = true;
                            }
                            if (bool_0 && flag6)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                                {
                                    flag6 = true;
                                }
                                else
                                {
                                    flag6 = false;
                                    bool_1 = true;
                                }
                            }
                            if (flag6)
                            {
                                List<IDrawObject> list4 = new();
                                int num31 = list3.IndexOf(ellipsePolyLineAtAngle);
                                list4.Add(ellipsePolyLineAtAngle);
                                if (num31 != list3.Count - 1)
                                {
                                    list4.AddRange(list3.Skip(num31 + 1));
                                }
                                if (num31 > 0)
                                {
                                    list4.AddRange(list3.Take(num31));
                                }
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list4);
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                smethod_74(leadPoint_1, configuration_0);
                                if (i == 315)
                                {
                                }
                                return flag6;
                            }
                        }
                        break;
                    }
                case CommonEnums.eShape.Circle:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        if (!bool_2)
                        {
                            double radius = circleParameter.Radius;
                            double num4 = radius * 2.0;
                            if (configuration_0.IsLaserMachine)
                            {
                                if (num4 <= 3.0 * CommonConstants.MMScan)
                                {
                                    num = radius / 2.0;
                                    num2 = Math.PI * 2.0 * num / 2.0;
                                    leadPoint_1.LeadInRadius = num;
                                    leadPoint_1.LeadInLength = num2;
                                }
                            }
                            else if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                num = num4 / 4.0;
                                num2 = 0.79 * num4;
                                leadPoint_1.LeadInRadius = num;
                                leadPoint_1.LeadInLength = num2;
                            }
                        }
                        int num5 = -45;
                        int num6 = 45;
                        int num7 = 8;
                        int num8 = 0;
                        while (num8 < num7)
                        {
                            if (num5 == -45)
                            {
                                num5 = 315;
                            }
                            leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num5, bool_0: true);
                            if (num2 != 0.0 && num != 0.0)
                            {
                                double num9 = num2 / (Math.PI * 2.0 * num) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5 + 180), num, bool_0: false);
                                double num10 = num5 - num9;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num, num10, bool_0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint;
                            }
                            else
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            if (double_2 != 0.0 && double_ != 0.0)
                            {
                                double num11 = double_2 / (Math.PI * 2.0 * double_) * 360.0;
                                double num12 = num5 + 90 + num11;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num12, bool_0: true);
                            }
                            else
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            bool flag;
                            flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                            if (!flag)
                            {
                                flag = false;
                                bool_1 = true;
                            }
                            if (bool_0 && flag)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                                {
                                    flag = true;
                                }
                                else
                                {
                                    flag = false;
                                    bool_1 = true;
                                }
                            }
                            if (!flag)
                            {
                                if (num5 != 315)
                                {
                                    num8++;
                                    continue;
                                }
                                num5 += num6;
                            }
                            if (flag)
                            {
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                double num13 = (num5 + 180.0) % 360.0;
                                CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, num5, num13);
                                curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
                                curveParameter.IsGenerated = circleParameter.IsGenerated;
                                curveParameter.IsConvertedToNormal = circleParameter.IsConvertedToNormal;
                                curveParameter.Bevel = circleParameter.Bevel;
                                curveParameter.IsLastCut = circleParameter.IsLastCut;
                                curveParameter.CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone();
                                CurveParameter shapeParam = curveParameter;
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
                                CurveParameter curveParameter2 = new(circleParameter.CenterPoint, circleParameter.Radius, num13, num5);
                                curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
                                curveParameter2.IsGenerated = circleParameter.IsGenerated;
                                curveParameter2.IsConvertedToNormal = circleParameter.IsConvertedToNormal;
                                curveParameter2.Bevel = circleParameter.Bevel;
                                curveParameter2.IsLastCut = circleParameter.IsLastCut;
                                curveParameter2.CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone();
                                CurveParameter shapeParam2 = curveParameter2;
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                smethod_74(leadPoint_1, configuration_0);
                            }
                            if (num5 == 315)
                            {
                                num5 = -45;
                            }
                            num5 += num6;
                            return flag;
                        }
                        break;
                    }
            }
            return false;
        }

        private static bool smethod_20(LeadPoint leadPoint_1, BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_2, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            IDrawObject drawObject = list_0[int_0];
            _ = LeadHelper.MaterialThickness;
            mExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType_0);
            double double_ = leadPoint_2.LeadInRadius;
            double double_2 = leadPoint_2.LeadOutRadius;
            double double_3 = leadPoint_2.LeadInLength;
            double double_4 = leadPoint_2.LeadOutLength;
            double double_5 = 0.0;
            double double_6 = 0.0;
            double double_7 = 0.0;
            leadPoint_2.IsLeadInAsArcSelected = true;
            leadPoint_2.IsLeadOutAsArcSelected = false;
            double num = Class208.smethod_1(configuration_0, bool_0: false);
            if (!bool_2 && !leadPoint_1.IsModified)
            {
                double_ = 3.0 * num;
                double_3 = double_ * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                leadPoint_2.IsLeadOutAsArcSelected = false;
                double_4 = CommonConstants.MMScan;
                double_2 = CommonConstants.MMScan;
                leadPoint_2.LeadInRadius = double_;
                leadPoint_2.LeadOutRadius = double_2;
                leadPoint_2.LeadInLength = double_3;
                leadPoint_2.LeadOutLength = double_4;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_72(ref double_4, ref double_2);
                    smethod_70(leadPoint_2);
                }
            }
            Configuration configuration = Configuration.GetConfiguration();
            if (IsValidConfigurationForInnnerLeadOutZero(configuration.MachineId, configuration.MaterialId, configuration.MaterialTypeId, configuration.MaterialThicknessId))
            {
                double_4 = 0.0;
                double_2 = 0.0;
                leadPoint_2.LeadOutRadius = double_2;
                leadPoint_2.LeadOutLength = double_4;
            }
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (leadPoint_1.IsModified)
            {
                GetLeadInOutObjectValuesFromOldLeadPoint(leadPoint_2, drawingObjects, ref double_, ref double_3, ref double_5, ref double_6, ref double_2, ref double_4, ref double_4, ref double_7);
            }
            CommonEnums.eShape objectType = drawObject.ObjectType;
            if (objectType != CommonEnums.eShape.Circle)
            {
                switch (objectType)
                {
                    default:
                        {
                            LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                            if (leadPoint_2.LiloPointOnShape.IsEmpty || leadPoint_2.LiloPointOnShape.IsNull || leadPoint_2.LiloPointOnShape.IsNaN)
                            {
                                leadPoint_2.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
                            }
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(drawObject);
                            double num8 = double_3 / (Math.PI * 2.0 * double_) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), double_, bool_0: false);
                            double num9 = LineHelper.LineAngle(unitPoint2, leadPoint_2.LiloPointOnShape);
                            if (double_3 != 0.0 && double_ != 0.0)
                            {
                                double num10 = num9 - num8;
                                if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                {
                                    num10 = num9 + num8;
                                }
                                leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, double_, num10, bool_0: true);
                                leadPoint_2.LeadInArcCenterPoint = unitPoint2;
                            }
                            else
                            {
                                leadPoint_2.LeadInPoint = leadPoint_2.LiloPointOnShape;
                                leadPoint_2.LeadInArcCenterPoint = leadPoint_2.LiloPointOnShape;
                            }
                            double num11;
                            if (double_4 != 0.0 && double_2 != 0.0)
                            {
                                double num12 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                if (leadPoint_2.IsModified && !configuration_0.UseManualLeadInLeadOutSettings)
                                {
                                    LineParameter lineParameter2 = leadPoint_2.LeadOutObject.ShapeParam as LineParameter;
                                    if (lineParameter2.Angle > 180.0 && lineParameter2.Angle < 360.0)
                                    {
                                        if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                        {
                                            double num13 = Math.Abs(lineParameter2.Angle - 270.0);
                                            num11 = lineParameter2.Angle + num13 * 2.0;
                                        }
                                        else
                                        {
                                            double num14 = Math.Abs(lineParameter2.Angle - 270.0);
                                            num11 = lineParameter2.Angle - num14 * 2.0;
                                        }
                                    }
                                    else if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                    {
                                        double num15 = Math.Abs(lineParameter2.Angle - 90.0);
                                        num11 = lineParameter2.Angle + num15 * 2.0;
                                    }
                                    else
                                    {
                                        double num16 = Math.Abs(lineParameter2.Angle - 90.0);
                                        num11 = lineParameter2.Angle - num16 * 2.0;
                                    }
                                }
                                else
                                {
                                    num11 = shapeAngle2 + num12;
                                    if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                    {
                                        num11 = shapeAngle2 - num12 + 180.0;
                                    }
                                }
                                leadPoint_2.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_2.LiloPointOnShape, double_4, num11, bool_0: true);
                            }
                            else
                            {
                                leadPoint_2.LeadOutPoint = leadPoint_2.LiloPointOnShape;
                                leadPoint_2.LeadOutArcCenterPoint = leadPoint_2.LiloPointOnShape;
                            }
                            bool flag2;
                            flag2 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_2, bool_0: true);
                            if (!flag2)
                            {
                                flag2 = false;
                                bool_1 = true;
                            }
                            if (bool_0 && flag2)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_2, list_1))
                                {
                                    flag2 = true;
                                }
                                else
                                {
                                    flag2 = false;
                                    bool_1 = true;
                                }
                            }
                            if (flag2 || int_0 == list_0.Count - 1)
                            {
                                if (flag2)
                                {
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                                    LineParameter lineParameter3 = new(leadPoint_2.LiloPointOnShape, lineParameter.EndPoint);
                                    lineParameter3.Bevel = lineParameter.Bevel;
                                    LineParameter shapeParam = lineParameter3;
                                    LineParameter lineParameter4 = new(lineParameter.StartPoint, leadPoint_2.LiloPointOnShape);
                                    lineParameter4.Bevel = lineParameter.Bevel;
                                    LineParameter shapeParam2 = lineParameter4;
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam));
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam2));
                                    List<IDrawObject> list3 = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(int_0 + 1).ToList();
                                    list3.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list3);
                                    leadPoint_2.DrawObjects.Clear();
                                    leadPoint_2.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                    smethod_74(leadPoint_2, configuration_0);
                                }
                                return flag2;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Curve:
                        {
                            CurveTool curveTool = (CurveTool)drawObject;
                            double num17 = curveTool.CurveParam.GetCurveBisectorAngle();
                            UnitPoint arcCenter = curveTool.CurveParam.ArcCenter;
                            if (leadPoint_2.LiloPointOnShape.IsEmpty || leadPoint_2.LiloPointOnShape.IsNull || leadPoint_2.LiloPointOnShape.IsNaN || leadPoint_2.LiloPointOnShape.IsZero)
                            {
                                leadPoint_2.LiloPointOnShape = arcCenter;
                            }
                            if (!closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                            {
                                num17 += 180.0;
                            }
                            if (!bool_2 && !leadPoint_2.IsModified)
                            {
                                double radius = curveTool.CurveParam.Radius;
                                double num18 = radius * 2.0;
                                if (configuration_0.IsLaserMachine)
                                {
                                    if (num18 <= 3.0 * CommonConstants.MMScan)
                                    {
                                        double_ = radius / 2.0;
                                        double_3 = Math.PI * 2.0 * double_ / 2.0;
                                        leadPoint_2.LeadInRadius = double_;
                                        leadPoint_2.LeadInLength = double_3;
                                    }
                                }
                                else if (num18.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                                {
                                    double_ = num18 / 4.0;
                                    double_3 = 0.79 * num18;
                                    leadPoint_2.LeadInRadius = double_;
                                    leadPoint_2.LeadInLength = double_3;
                                }
                            }
                            bool flag3 = true;
                            while (true)
                            {
                                if (double_3 == 0.0 || double_ == 0.0)
                                {
                                    leadPoint_2.LeadInPoint = leadPoint_2.LiloPointOnShape;
                                    leadPoint_2.LeadInArcCenterPoint = leadPoint_2.LiloPointOnShape;
                                }
                                else
                                {
                                    double num19 = double_3 / (Math.PI * 2.0 * double_) * 360.0;
                                    UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(num17 + 180.0), double_, bool_0: false);
                                    double num20 = num17 - num19;
                                    if (leadPoint_2.LiloPointOnShape.X.AbsoluteEqualsInPrecision(curveTool.CurveParam.StartPoint.X, 0.01) && leadPoint_2.LiloPointOnShape.Y.AbsoluteEqualsInPrecision(curveTool.CurveParam.StartPoint.Y, 0.01))
                                    {
                                        if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                        {
                                            num20 = num17 + num19;
                                        }
                                        leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, double_, num20, bool_0: true);
                                    }
                                    else if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                    {
                                        if (closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                                        {
                                            num17 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_2.LiloPointOnShape);
                                        }
                                        unitPoint3 = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(num17 + 180.0), double_, bool_0: false);
                                        num20 = num17 + num19;
                                        leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, double_, num20, bool_0: true);
                                    }
                                    else
                                    {
                                        if (closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                                        {
                                            num17 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, leadPoint_2.LiloPointOnShape);
                                        }
                                        unitPoint3 = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(num17 + 180.0), double_, bool_0: false);
                                        num20 = num17 - num19;
                                        leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, double_, num20, bool_0: true);
                                    }
                                    leadPoint_2.LeadInArcCenterPoint = unitPoint3;
                                }
                                if (closeShapeTool_1.IsLeadPointValid(leadPoint_2.LeadInPoint, leadPoint_2.IsOuterLead) || !flag3)
                                {
                                    break;
                                }
                                num17 += 180.0;
                                flag3 = false;
                            }
                            if (double_4 != 0.0 && double_2 != 0.0)
                            {
                                double num21 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                num21 = 1.0 / (Math.PI * 2.0 * double_2) * 360.0;
                                double num22 = num17 + 90.0 + num21;
                                if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                                {
                                    num22 += 180.0;
                                }
                                if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                                {
                                    num22 = num17 - 90.0 - num21;
                                }
                                leadPoint_2.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_2.LiloPointOnShape, double_4, num22, bool_0: true);
                                if (!closeShapeTool_0.IsLeadPointValid(leadPoint_2.LeadOutPoint, leadPoint_2.IsOuterLead))
                                {
                                    num22 += 180.0;
                                    leadPoint_2.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_2.LiloPointOnShape, double_4, num22, bool_0: true);
                                }
                            }
                            else
                            {
                                leadPoint_2.LeadOutPoint = leadPoint_2.LiloPointOnShape;
                                leadPoint_2.LeadOutArcCenterPoint = leadPoint_2.LiloPointOnShape;
                            }
                            bool flag4;
                            flag4 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_2, bool_0: true);
                            if (!flag4)
                            {
                                flag4 = false;
                                bool_1 = true;
                            }
                            if (bool_0 && flag4)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_2, list_1))
                                {
                                    flag4 = true;
                                }
                                else
                                {
                                    flag4 = false;
                                    bool_1 = true;
                                }
                            }
                            if (flag4)
                            {
                                num17 = curveTool.CurveParam.GetCurveBisectorAngle();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                                CurveParameter curveParameter = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num17, curveTool.CurveParam.EndAngle);
                                curveParameter.Direction = curveTool.CurveParam.Direction;
                                curveParameter.IsGenerated = curveTool.CurveParam.IsGenerated;
                                curveParameter.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                                curveParameter.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                                curveParameter.IsLastCut = curveTool.CurveParam.IsLastCut;
                                curveParameter.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                                CurveParameter curveParameter2 = curveParameter;
                                double num23 = 0.0;
                                if (curveParameter2.Bevel != null)
                                {
                                    num23 = curveParameter2.Bevel.CAxisEndAngle - curveParameter2.SweepAngle;
                                    curveParameter2.Bevel.CAxisStartAngle = num23;
                                }
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2));
                                CurveParameter curveParameter3 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, num17);
                                curveParameter3.Direction = curveTool.CurveParam.Direction;
                                curveParameter3.IsGenerated = curveTool.CurveParam.IsGenerated;
                                curveParameter3.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                                curveParameter3.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                                curveParameter3.IsLastCut = curveTool.CurveParam.IsLastCut;
                                curveParameter3.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                                CurveParameter curveParameter4 = curveParameter3;
                                if (curveParameter4.Bevel != null)
                                {
                                    curveParameter4.Bevel.CAxisEndAngle = num23;
                                }
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4));
                                List<IDrawObject> list4 = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(int_0 + 1).ToList();
                                list4.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list4);
                                leadPoint_2.DrawObjects.Clear();
                                leadPoint_2.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                smethod_74(leadPoint_2, configuration_0);
                            }
                            return flag4;
                        }
                    case CommonEnums.eShape.Ellipse:
                        {
                            EllipseTool ellipseTool = drawObject as EllipseTool;
                            List<IDrawObject> list = new();
                            list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCCW);
                            double num2 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                            num2 += CommonConstants.MMScan;
                            for (int i = -45; i < 360; i += 45)
                            {
                                if (i == -45)
                                {
                                    i = 315;
                                }
                                IDrawObject ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num2, ellipseTool.EllipseParam.CenterPoint, i);
                                if (ellipsePolyLineAtAngle == null)
                                {
                                    continue;
                                }
                                IDrawObject idrawObject_ = ellipsePolyLineAtAngle;
                                int num3 = list.IndexOf(ellipsePolyLineAtAngle);
                                if (num3 != -1)
                                {
                                    num3 = (num3 == 0) ? (list.Count - 1) : (num3 - 1);
                                    idrawObject_ = list[num3];
                                }
                                leadPoint_2.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                                double shapeAngle = ShapeHelper.GetShapeAngle(idrawObject_);
                                double num4 = double_3 / (Math.PI * 2.0 * double_) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), double_, bool_0: false);
                                double num5 = LineHelper.LineAngle(unitPoint, leadPoint_2.LiloPointOnShape);
                                if (double_3 != 0.0 && double_ != 0.0)
                                {
                                    double leadInAngle = num5 - num4;
                                    leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, double_, leadInAngle, bool_0: true);
                                    leadPoint_2.LeadInArcCenterPoint = unitPoint;
                                    leadPoint_2.LeadInLength = double_3;
                                    leadPoint_2.LeadInRadius = double_;
                                    leadPoint_2.LeadInAngle = leadInAngle;
                                }
                                else
                                {
                                    leadPoint_2.LeadInPoint = leadPoint_2.LiloPointOnShape;
                                    leadPoint_2.LeadInArcCenterPoint = leadPoint_2.LiloPointOnShape;
                                }
                                if (double_4 != 0.0 && double_2 != 0.0)
                                {
                                    double num6 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                                    double leadOutAngle = i + 90 + num6;
                                    leadPoint_2.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_2.LiloPointOnShape, double_4, leadOutAngle, bool_0: true);
                                    leadPoint_2.LeadOutLength = double_4;
                                    leadPoint_2.LeadOutRadius = double_2;
                                    leadPoint_2.LeadOutAngle = leadOutAngle;
                                }
                                else
                                {
                                    leadPoint_2.LeadOutPoint = leadPoint_2.LiloPointOnShape;
                                    leadPoint_2.LeadOutArcCenterPoint = leadPoint_2.LiloPointOnShape;
                                }
                                bool flag;
                                flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_2, bool_0: true);
                                if (!flag)
                                {
                                    flag = false;
                                    bool_1 = true;
                                }
                                if (bool_0 && flag)
                                {
                                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_2, list_1))
                                    {
                                        flag = true;
                                    }
                                    else
                                    {
                                        flag = false;
                                        bool_1 = true;
                                    }
                                }
                                if (flag)
                                {
                                    List<IDrawObject> list2 = new();
                                    int num7 = list.IndexOf(ellipsePolyLineAtAngle);
                                    list2.Add(ellipsePolyLineAtAngle);
                                    if (num7 != list.Count - 1)
                                    {
                                        list2.AddRange(list.Skip(num7 + 1));
                                    }
                                    if (num7 > 0)
                                    {
                                        list2.AddRange(list.Take(num7));
                                    }
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
                                    leadPoint_2.DrawObjects.Clear();
                                    leadPoint_2.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                    smethod_74(leadPoint_2, configuration_0);
                                    if (i == 315)
                                    {
                                    }
                                    return flag;
                                }
                            }
                            break;
                        }
                }
                return false;
            }
            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
            if (!bool_2)
            {
                double radius2 = circleParameter.Radius;
                double num24 = radius2 * 2.0;
                if (configuration_0.IsLaserMachine)
                {
                    if (num24 <= 3.0 * CommonConstants.MMScan)
                    {
                        double_ = radius2 / 2.0;
                        double_3 = Math.PI * 2.0 * double_ / 2.0;
                        leadPoint_2.LeadInRadius = double_;
                        leadPoint_2.LeadInLength = double_3;
                    }
                }
                else if (num24.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    double_ = num24 / 4.0;
                    double_3 = 0.79 * num24;
                    leadPoint_2.LeadInRadius = double_;
                    leadPoint_2.LeadInLength = double_3;
                }
            }
            double num25 = 315.0;
            if (double_3 != 0.0 && double_ != 0.0)
            {
                num25 = LineHelper.LineAngle(circleParameter.CenterPoint, leadPoint_2.LiloPointOnShape);
                double num26 = double_3 / (Math.PI * 2.0 * double_) * 360.0;
                if (leadPoint_2.LiloPointOnShape.IsEmpty || leadPoint_2.LiloPointOnShape.IsNull || leadPoint_2.LiloPointOnShape.IsNaN)
                {
                    leadPoint_2.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num25, bool_0: true);
                }
                UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_2.LiloPointOnShape, ConversionHelper.DegressToRadians(num25 + 180.0), double_, bool_0: false);
                double num27 = num25 - num26;
                if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                {
                    num27 = num25 + num26;
                }
                leadPoint_2.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, double_, num27, bool_0: true);
                leadPoint_2.LeadInArcCenterPoint = unitPoint4;
            }
            else
            {
                leadPoint_2.LeadInPoint = leadPoint_2.LiloPointOnShape;
                leadPoint_2.LeadInArcCenterPoint = leadPoint_2.LiloPointOnShape;
            }
            if (double_4 != 0.0 && double_2 != 0.0)
            {
                double num28 = double_4 / (Math.PI * 2.0 * double_2) * 360.0;
                double num29 = num25 + 90.0 + num28;
                if (leadPoint_2.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                {
                    num29 = num25 - 90.0 - num28;
                }
                leadPoint_2.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_2.LiloPointOnShape, double_4, num29, bool_0: true);
            }
            else
            {
                leadPoint_2.LeadOutPoint = leadPoint_2.LiloPointOnShape;
                leadPoint_2.LeadOutArcCenterPoint = leadPoint_2.LiloPointOnShape;
            }
            bool flag5;
            flag5 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_2, bool_0: true);
            if (!flag5)
            {
                flag5 = false;
                bool_1 = true;
            }
            if (bool_0 && flag5)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_2, list_1))
                {
                    flag5 = true;
                }
                else
                {
                    flag5 = false;
                    bool_1 = true;
                }
            }
            if (!flag5)
            {
                return flag5;
            }
            if (flag5)
            {
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                double num30 = (num25 + 180.0) % 360.0;
                CurveParameter curveParameter5 = new(circleParameter.CenterPoint, circleParameter.Radius, num25, num30);
                curveParameter5.Direction = CommonEnums.eArc3PDirection.kCCW;
                curveParameter5.IsGenerated = circleParameter.IsGenerated;
                curveParameter5.IsConvertedToNormal = circleParameter.IsConvertedToNormal;
                curveParameter5.Bevel = circleParameter.Bevel;
                curveParameter5.IsLastCut = circleParameter.IsLastCut;
                curveParameter5.CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone();
                CurveParameter shapeParam3 = curveParameter5;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam3));
                CurveParameter curveParameter6 = new(circleParameter.CenterPoint, circleParameter.Radius, num30, num25);
                curveParameter6.Direction = CommonEnums.eArc3PDirection.kCCW;
                curveParameter6.IsGenerated = circleParameter.IsGenerated;
                curveParameter6.IsConvertedToNormal = circleParameter.IsConvertedToNormal;
                curveParameter6.Bevel = circleParameter.Bevel;
                curveParameter6.IsLastCut = circleParameter.IsLastCut;
                curveParameter6.CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone();
                CurveParameter shapeParam4 = curveParameter6;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam4));
                leadPoint_2.DrawObjects.Clear();
                leadPoint_2.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                smethod_74(leadPoint_2, configuration_0);
            }
            if (num25 == 315.0)
            {
            }
            return flag5;
        }

        public static void GetInnerLeadInRadiusAndLengthForSmallCurvyObject(bool bool_0, IDrawObject idrawObject_0, ref double double_2, ref double double_3)
        {
            if (bool_0 && idrawObject_0 != null && (idrawObject_0.ObjectType == CommonEnums.eShape.Circle || idrawObject_0.ObjectType == CommonEnums.eShape.Arc || idrawObject_0.ObjectType == CommonEnums.eShape.Curve))
            {
                double num = 0.0;
                if (idrawObject_0.ObjectType == CommonEnums.eShape.Circle)
                {
                    num = (idrawObject_0 as CircleTool).CircleParam.Radius;
                }
                else if (idrawObject_0.ObjectType == CommonEnums.eShape.Arc)
                {
                    num = (idrawObject_0 as ArcTool).ArcParam.Radius;
                }
                else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve)
                {
                    num = (idrawObject_0 as CurveTool).CurveParam.Radius;
                }
                double num2 = num * 2.0;
                if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                {
                    double_2 = num2 / 4.0;
                    double_3 = 0.79 * num2;
                }
            }
        }

        internal static bool smethod_21(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            return smethod_30(bevelCuttingType_0, list_0, int_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
        }

        internal static bool smethod_22(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, bool bool_1)
        {
            if (configuration_0.UseManualLeadInLeadOutSettings)
            {
                return ManualLeadStrategyHelper.smethod_5(list_0, int_0, closeShapeTool_0, closeShapeTool_1, ref leadPoint_1);
            }
            IDrawObject drawObject = list_0[int_0];
            _ = LeadHelper.MaterialThickness;
            mExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType_0);
            double leadInRadius = leadPoint_1.LeadInRadius;
            double leadOutRadius = leadPoint_1.LeadOutRadius;
            double leadInLength = leadPoint_1.LeadInLength;
            double leadOutLength = leadPoint_1.LeadOutLength;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            double num = Class208.smethod_1(configuration_0, bool_0: false);
            leadInRadius = 3.0 * num;
            leadInLength = leadInRadius * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            leadOutLength = CommonConstants.MMScan;
            leadOutRadius = CommonConstants.MMScan;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            leadPoint_1.LeadInLength = leadInLength;
            leadPoint_1.LeadOutLength = leadOutLength;
            if (configuration_0.IsLaserMachine)
            {
                smethod_72(ref leadOutLength, ref leadOutRadius);
                smethod_70(leadPoint_1);
            }
            switch (drawObject.ObjectType)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint_1.LiloPointOnShape = lineParameter.StartPoint;
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        double num12 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle + 90.0), leadInRadius, bool_0: false);
                        double num13 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                        if (leadInLength != 0.0 && leadInRadius != 0.0)
                        {
                            double num14 = num13 - num12;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint2, leadInRadius, num14, bool_0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint2;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double num15 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double num16 = shapeAngle + num15;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadOutLength, num16, bool_0: true);
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        bool flag2 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                        if (bool_0 && flag2)
                        {
                            flag2 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1);
                        }
                        if (flag2 || int_0 == list_0.Count - 1)
                        {
                            if (flag2)
                            {
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                smethod_74(leadPoint_1, configuration_0);
                            }
                            return flag2;
                        }
                        break;
                    }
                case CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = (CurveTool)drawObject;
                        double num17 = curveTool.CurveParam.StartAngle;
                        UnitPoint startPoint = curveTool.CurveParam.StartPoint;
                        leadPoint_1.LiloPointOnShape = startPoint;
                        bool flag3 = false;
                        if (!closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num17 += 180.0;
                            flag3 = true;
                        }
                        if (!bool_1)
                        {
                            double radius2 = curveTool.CurveParam.Radius;
                            double num18 = radius2 * 2.0;
                            if (configuration_0.IsLaserMachine)
                            {
                                if (num18 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius2 / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint_1.LeadInRadius = leadInRadius;
                                    leadPoint_1.LeadInLength = leadInLength;
                                }
                            }
                            else if (num18.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num18 / 4.0;
                                leadInLength = 0.79 * num18;
                                leadPoint_1.LeadInRadius = leadInRadius;
                                leadPoint_1.LeadInLength = leadInLength;
                            }
                        }
                        bool flag4 = true;
                        while (true)
                        {
                            if (leadInLength == 0.0 || leadInRadius == 0.0)
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num19 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint3 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num17 + 180.0), leadInRadius, bool_0: false);
                                double num20 = num17 - num19;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint3, leadInRadius, num20, bool_0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint3;
                            }
                            if (closeShapeTool_1.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead) || !flag4)
                            {
                                break;
                            }
                            num17 += 180.0;
                            flag4 = false;
                        }
                        if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                        {
                            double num21 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            double num22 = num17 + 90.0 + num21;
                            if (curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                            {
                                num22 += 180.0;
                            }
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadOutLength, num22, bool_0: true);
                            if (!closeShapeTool_0.IsLeadPointValid(leadPoint_1.LeadOutPoint, leadPoint_1.IsOuterLead))
                            {
                                num22 += 180.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadOutLength, num22, bool_0: true);
                            }
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        bool flag5 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                        if (bool_0 && flag5)
                        {
                            flag5 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1);
                        }
                        if (flag5 || int_0 == list_0.Count - 1)
                        {
                            if (flag3)
                            {
                                num17 -= 180.0;
                            }
                            if (flag5)
                            {
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                smethod_74(leadPoint_1, configuration_0);
                            }
                            return flag5;
                        }
                        break;
                    }
                case CommonEnums.eShape.Ellipse:
                    {
                        EllipseTool ellipseTool = drawObject as EllipseTool;
                        List<IDrawObject> list = new();
                        list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                        list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCCW);
                        double num23 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                        num23 += CommonConstants.MMScan;
                        for (int i = -45; i < 360; i += 45)
                        {
                            if (i == -45)
                            {
                                i = 315;
                            }
                            IDrawObject ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num23, ellipseTool.EllipseParam.CenterPoint, i);
                            if (ellipsePolyLineAtAngle == null)
                            {
                                continue;
                            }
                            IDrawObject idrawObject_ = ellipsePolyLineAtAngle;
                            int num24 = list.IndexOf(ellipsePolyLineAtAngle);
                            if (num24 != -1)
                            {
                                num24 = (num24 == 0) ? (list.Count - 1) : (num24 - 1);
                                idrawObject_ = list[num24];
                            }
                            leadPoint_1.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                            double shapeAngle2 = ShapeHelper.GetShapeAngle(idrawObject_);
                            double num25 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint4 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(shapeAngle2 + 90.0), leadInRadius, bool_0: false);
                            double num26 = LineHelper.LineAngle(unitPoint4, leadPoint_1.LiloPointOnShape);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double leadInAngle = num26 - num25;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint4, leadInRadius, leadInAngle, bool_0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint4;
                                leadPoint_1.LeadInLength = leadInLength;
                                leadPoint_1.LeadInRadius = leadInRadius;
                                leadPoint_1.LeadInAngle = leadInAngle;
                            }
                            else
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double num27 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double leadOutAngle = i + 90 + num27;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadOutLength, leadOutAngle, bool_0: true);
                                leadPoint_1.LeadOutLength = leadOutLength;
                                leadPoint_1.LeadOutRadius = leadOutRadius;
                                leadPoint_1.LeadOutAngle = leadOutAngle;
                            }
                            else
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            bool flag6 = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                            if (bool_0 && flag6)
                            {
                                flag6 = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1);
                            }
                            if (flag6)
                            {
                                List<IDrawObject> list2 = new();
                                int num28 = list.IndexOf(ellipsePolyLineAtAngle);
                                list2.Add(ellipsePolyLineAtAngle);
                                if (num28 != list.Count - 1)
                                {
                                    list2.AddRange(list.Skip(num28 + 1));
                                }
                                if (num28 > 0)
                                {
                                    list2.AddRange(list.Take(num28));
                                }
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                smethod_74(leadPoint_1, configuration_0);
                                if (i == 315)
                                {
                                }
                                return flag6;
                            }
                        }
                        break;
                    }
                case CommonEnums.eShape.Circle:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        if (!bool_1)
                        {
                            double radius = circleParameter.Radius;
                            double num2 = radius * 2.0;
                            if (configuration_0.IsLaserMachine)
                            {
                                if (num2 <= 3.0 * CommonConstants.MMScan)
                                {
                                    leadInRadius = radius / 2.0;
                                    leadInLength = Math.PI * 2.0 * leadInRadius / 2.0;
                                    leadPoint_1.LeadInRadius = leadInRadius;
                                    leadPoint_1.LeadInLength = leadInLength;
                                }
                            }
                            else if (num2.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                leadInRadius = num2 / 4.0;
                                leadInLength = 0.79 * num2;
                                leadPoint_1.LeadInRadius = leadInRadius;
                                leadPoint_1.LeadInLength = leadInLength;
                            }
                        }
                        int num3 = -45;
                        int num4 = 45;
                        int num5 = 8;
                        int num6 = 0;
                        while (num6 < num5)
                        {
                            if (num3 == -45)
                            {
                                num3 = 315;
                            }
                            leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num3, bool_0: true);
                            if (leadInLength != 0.0 && leadInRadius != 0.0)
                            {
                                double num7 = leadInLength / (Math.PI * 2.0 * leadInRadius) * 360.0;
                                UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num3 + 180), leadInRadius, bool_0: false);
                                double num8 = num3 - num7;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num8, bool_0: true);
                                leadPoint_1.LeadInArcCenterPoint = unitPoint;
                            }
                            else
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            if (leadOutLength != 0.0 && leadOutRadius != 0.0)
                            {
                                double num9 = leadOutLength / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                                double num10 = num3 + 90 + num9;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadOutLength, num10, bool_0: true);
                            }
                            else
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            bool flag = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                            if (bool_0 && flag)
                            {
                                flag = !LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1);
                            }
                            if (!flag)
                            {
                                if (num3 != 315)
                                {
                                    num6++;
                                    continue;
                                }
                                num3 += num4;
                            }
                            if (flag)
                            {
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                double num11 = (num3 + 180.0) % 360.0;
                                CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, num3, num11);
                                curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
                                curveParameter.IsGenerated = circleParameter.IsGenerated;
                                curveParameter.IsConvertedToNormal = circleParameter.IsConvertedToNormal;
                                curveParameter.Bevel = circleParameter.Bevel;
                                curveParameter.IsLastCut = circleParameter.IsLastCut;
                                curveParameter.CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone();
                                CurveParameter shapeParam = curveParameter;
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
                                CurveParameter curveParameter2 = new(circleParameter.CenterPoint, circleParameter.Radius, num11, num3);
                                curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
                                curveParameter2.IsGenerated = circleParameter.IsGenerated;
                                curveParameter2.IsConvertedToNormal = circleParameter.IsConvertedToNormal;
                                curveParameter2.Bevel = circleParameter.Bevel;
                                curveParameter2.IsLastCut = circleParameter.IsLastCut;
                                curveParameter2.CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone();
                                CurveParameter shapeParam2 = curveParameter2;
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                                leadPoint_1.DrawObjects.Clear();
                                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                smethod_74(leadPoint_1, configuration_0);
                            }
                            if (num3 == 315)
                            {
                                num3 = -45;
                            }
                            num3 += num4;
                            return flag;
                        }
                        break;
                    }
            }
            return false;
        }

        private static bool smethod_23(BevelCuttingType bevelCuttingType_0, CommonEnums.eShape eShape_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            IDrawObject idrawObject_ = list_0.FirstOrDefault((IDrawObject drawObject10) => !drawObject10.ShapeParam.IsGeneratedObject() && drawObject10.ShapeParam.Bevel != null);
            mExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[nextIndex];
            double camCorrectCountourTolerance = CommonConstants.CamCorrectCountourTolerance;
            bool flag = false;
            bool flag2 = false;
            if (unitPoint_1.IsEmpty)
            {
                unitPoint_1 = ShapeHelper.GetStartPoint(drawObject2);
            }
            switch (drawObject.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    if (unitPoint_1.IsConnected((drawObject.ShapeParam as CurveParameter).EndPoint, camCorrectCountourTolerance))
                    {
                        flag = true;
                    }
                    break;
                case CommonEnums.eShape.Line:
                    if (unitPoint_1.IsConnected((drawObject.ShapeParam as LineParameter).EndPoint, camCorrectCountourTolerance))
                    {
                        flag = true;
                    }
                    break;
            }
            if (!flag)
            {
                IDrawObject drawObject4 = drawObject2;
                drawObject2 = drawObject3;
                drawObject = drawObject4;
                unitPoint_1 = ShapeHelper.GetStartPoint(drawObject2);
            }
            bool bool_2 = false;
            if (eShape_0 == CommonEnums.eShape.Square || eShape_0 == CommonEnums.eShape.EquilateralTriangle)
            {
                bool_2 = list_0.Exists((IDrawObject idrawObject_2) => ShapeHelper.smethod_86(idrawObject_2).LessOrEqualsInPrecision4(20.0 * CommonConstants.MMScan));
            }
            IDrawObject drawObject5 = null;
            IDrawObject drawObject6 = null;
            IDrawObject drawObject7 = null;
            if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject.ObjectType == CommonEnums.eShape.Line)
            {
                drawObject5 = drawObject2;
                drawObject6 = drawObject;
            }
            else if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject.ObjectType == CommonEnums.eShape.Curve)
            {
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    IDrawObject drawObject8 = smethod_39(drawObject, list_0);
                    if (drawObject8.ObjectType == CommonEnums.eShape.Line)
                    {
                        drawObject5 = drawObject2;
                        drawObject6 = drawObject8;
                        drawObject7 = drawObject;
                    }
                }
            }
            else if (drawObject2.ObjectType == CommonEnums.eShape.Curve && drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ShapeParam.IsGeneratedObject())
            {
                IDrawObject drawObject9 = smethod_40(drawObject2, list_0);
                if (drawObject9.ObjectType == CommonEnums.eShape.Line)
                {
                    drawObject5 = drawObject9;
                    drawObject6 = drawObject;
                    drawObject7 = drawObject2;
                }
            }
            if (drawObject5 != null && drawObject6 != null)
            {
                bool flag3 = false;
                if (eShape_0 == CommonEnums.eShape.IrregularShape)
                {
                    flag3 = (drawObject7 != null) ? LineHelper.GetAngleBetweenLines(bool_0: false, bool_1: true, drawObject5 as LineTool, drawObject6 as LineTool).GreaterThanInPrecision(180.0, 1) : LineHelper.GetAngleBetweenLines(bool_0: false, bool_1: true, unitPoint_1, drawObject5 as LineTool, drawObject6 as LineTool).GreaterThanInPrecision(180.0, 1);
                }
                flag2 = (!flag3) ? smethod_25(bool_2, unitPoint_0, drawObject5 as LineTool, drawObject6 as LineTool, (drawObject7 == null) ? null : (drawObject7 as CurveTool), unitPoint_1, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, drawObject7 != null, ref bool_0, ref bool_1) : smethod_27(drawObject5 as LineTool, drawObject6 as LineTool, (drawObject7 == null) ? null : (drawObject7 as CurveTool), unitPoint_1, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, drawObject7 != null, ref bool_1, ref bool_0);
                if (flag2 && drawObject2.ObjectType != CommonEnums.eShape.Circle)
                {
                    int num = -1;
                    num = (!closeShapeTool_1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject3) : closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                    List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(num).ToList();
                    list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num));
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(list);
                }
                if (flag2)
                {
                    if (!smethod_69(leadPoint_1))
                    {
                        return false;
                    }
                    smethod_74(leadPoint_1, configuration_0);
                }
                return flag2;
            }
            return false;
        }

        private static bool smethod_24(BevelCuttingType bevelCuttingType_0, CommonEnums.eShape eShape_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, LeadPoint leadPoint_1, ref LeadPoint leadPoint_2, ref bool bool_0, ref bool bool_1)
        {
            IDrawObject idrawObject_ = list_0.FirstOrDefault((IDrawObject drawObject8) => !drawObject8.ShapeParam.IsGeneratedObject() && drawObject8.ShapeParam.Bevel != null);
            mExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject item = list_0[nextIndex];
            bool flag = false;
            if (mOldLeadPoint == null && leadPoint_1.IsModified)
            {
                mOldLeadPoint = leadPoint_1;
            }
            if (unitPoint_1.IsEmpty)
            {
                unitPoint_1 = ShapeHelper.GetStartPoint(drawObject2);
            }
            bool bool_2 = false;
            if (eShape_0 == CommonEnums.eShape.Square || eShape_0 == CommonEnums.eShape.EquilateralTriangle)
            {
                bool_2 = list_0.Exists((IDrawObject idrawObject_2) => ShapeHelper.smethod_86(idrawObject_2).LessOrEqualsInPrecision4(20.0 * CommonConstants.MMScan));
            }
            IDrawObject drawObject3 = null;
            IDrawObject drawObject4 = null;
            IDrawObject drawObject5 = null;
            if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject.ObjectType == CommonEnums.eShape.Line)
            {
                drawObject3 = drawObject2;
                drawObject4 = drawObject;
            }
            else if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject.ObjectType == CommonEnums.eShape.Curve)
            {
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    IDrawObject drawObject6 = smethod_39(drawObject, list_0);
                    if (drawObject6.ObjectType == CommonEnums.eShape.Line)
                    {
                        drawObject3 = drawObject2;
                        drawObject4 = drawObject6;
                        drawObject5 = drawObject;
                    }
                }
            }
            else if (drawObject2.ObjectType == CommonEnums.eShape.Curve && drawObject.ObjectType == CommonEnums.eShape.Line && drawObject2.ShapeParam.IsGeneratedObject())
            {
                IDrawObject drawObject7 = smethod_40(drawObject2, list_0);
                if (drawObject7.ObjectType == CommonEnums.eShape.Line)
                {
                    drawObject3 = drawObject7;
                    drawObject4 = drawObject;
                    drawObject5 = drawObject2;
                }
            }
            if (drawObject3 != null && drawObject4 != null)
            {
                bool flag2 = false;
                if (eShape_0 == CommonEnums.eShape.IrregularShape)
                {
                    flag2 = (drawObject5 != null) ? LineHelper.GetAngleBetweenLines(bool_0: false, bool_1: true, drawObject3 as LineTool, drawObject4 as LineTool).GreaterThanInPrecision(180.0, 1) : LineHelper.GetAngleBetweenLines(bool_0: false, bool_1: true, unitPoint_1, drawObject3 as LineTool, drawObject4 as LineTool).GreaterThanInPrecision(180.0, 1);
                }
                flag = (!flag2) ? smethod_25(bool_2, unitPoint_0, drawObject3 as LineTool, drawObject4 as LineTool, (drawObject5 == null) ? null : (drawObject5 as CurveTool), unitPoint_1, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_2, drawObject5 != null, ref bool_0, ref bool_1) : smethod_28(drawObject3 as LineTool, drawObject4 as LineTool, (drawObject5 == null) ? null : (drawObject5 as CurveTool), unitPoint_1, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_2, drawObject5 != null, ref bool_1, ref bool_0);
                if (flag && drawObject2.ObjectType != CommonEnums.eShape.Circle)
                {
                    int num = -1;
                    num = (!closeShapeTool_1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(item) : closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                    List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(num).ToList();
                    list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num));
                    leadPoint_2.DrawObjects.Clear();
                    leadPoint_2.DrawObjects.AddRange(list);
                }
                if (flag)
                {
                    if (!smethod_69(leadPoint_2))
                    {
                        return false;
                    }
                    smethod_74(leadPoint_2, configuration_0);
                }
                return flag;
            }
            return false;
        }

        private static bool smethod_25(bool bool_0, UnitPoint unitPoint_0, LineTool lineTool_0, LineTool lineTool_1, CurveTool curveTool_0, UnitPoint unitPoint_1, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_1, ref bool bool_2, ref bool bool_3)
        {
            double num;
            double double_ = 0.0;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_1)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_1 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_1 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_1;
                if (smethod_38(leadPoint_1, mOldLeadPoint))
                {
                    num = (!bool_0) ? Class208.smethod_0(configuration_0) : PointHelper.Distance(leadPoint_1.LiloPointOnShape, unitPoint_0);
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_71(ref double_);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                }
                double num2;
                if (bool_0)
                {
                    num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, unitPoint_0);
                }
                else
                {
                    double angleBetweenLines = LineHelper.GetAngleBetweenLines(lineTool_1, lineTool_0, unitPoint_1);
                    num2 = lineTool_0.LineParam.Angle + angleBetweenLines / 2.0;
                }
                double num3 = num2 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num2, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num3, bool_0: true);
                leadPoint_1.LeadOutLength = double_;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_3 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_3 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_1)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_27(LineTool lineTool_0, LineTool lineTool_1, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double double_ = 0.0;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (smethod_38(leadPoint_1, mOldLeadPoint))
                {
                    num = Class208.smethod_0(configuration_0);
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_71(ref double_);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                }
                double num2;
                double num3;
                LineTool lineTool = lineTool_1.Clone() as LineTool;
                LineTool lineTool2 = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num4 = num2 + 180.0;
                double num5 = num3 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num4, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num5, bool_0: true);
                leadPoint_1.LeadOutLength = double_;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_28(LineTool lineTool_0, LineTool lineTool_1, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double double_ = 0.0;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (smethod_38(leadPoint_1, mOldLeadPoint))
                {
                    num = Class208.smethod_0(configuration_0);
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_71(ref double_);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                }
                double num2;
                double num3;
                LineTool lineTool = lineTool_1.Clone() as LineTool;
                LineTool lineTool2 = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num2 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num4 = num2 + 180.0;
                double num5 = num3 + 180.0;
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection != leadPoint_1.CuttingDirection)
                {
                    num4 = num3 + 180.0;
                    num5 = num2 + 180.0;
                }
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num4, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num5, bool_0: true);
                leadPoint_1.LeadOutLength = double_;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_30(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            IDrawObject idrawObject_ = list_0.FirstOrDefault((IDrawObject drawObject9) => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            mExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag = false;
            bool flag2 = false;
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
            if (drawObject2.ObjectType != CommonEnums.eShape.Circle)
            {
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
                            if (startPoint.IsConnected(curveParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
                            if (startPoint.IsConnected(lineParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                }
                if (!flag)
                {
                    IDrawObject drawObject4 = drawObject2;
                    drawObject2 = drawObject3;
                    drawObject = drawObject4;
                    startPoint = ShapeHelper.GetStartPoint(drawObject2);
                }
            }
            switch (drawObject2.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    switch (drawObject.ObjectType)
                    {
                        case CommonEnums.eShape.Curve:
                            {
                                bool flag4 = true;
                                if (drawObject2.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject7 = smethod_40(drawObject2, list_0);
                                    if (drawObject7.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = smethod_33(drawObject7 as LineTool, drawObject as CurveTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject8 = smethod_39(drawObject, list_0);
                                    if (drawObject8.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = smethod_34(drawObject2 as CurveTool, drawObject8 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = smethod_35(drawObject2 as CurveTool, drawObject as CurveTool, startPoint, closeShapeTool_0, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
                                }
                                break;
                            }
                        case CommonEnums.eShape.Line:
                            {
                                bool flag4 = true;
                                if (drawObject2.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject6 = smethod_40(drawObject2, list_0);
                                    if (drawObject6.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = smethod_32(drawObject6 as LineTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                    if (drawObject6.ObjectType == CommonEnums.eShape.Curve)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = smethod_34(drawObject6 as CurveTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = smethod_34(drawObject2 as CurveTool, drawObject as LineTool, null, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                                }
                                break;
                            }
                    }
                    break;
                case CommonEnums.eShape.Line:
                    switch (drawObject.ObjectType)
                    {
                        case CommonEnums.eShape.Curve:
                            {
                                bool flag3 = true;
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject5 = smethod_39(drawObject, list_0);
                                    if (drawObject5.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = smethod_32(drawObject2 as LineTool, drawObject5 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (drawObject5.ObjectType == CommonEnums.eShape.Curve)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = smethod_33(drawObject2 as LineTool, drawObject5 as CurveTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                }
                                if (flag3)
                                {
                                    flag2 = smethod_33(drawObject2 as LineTool, drawObject as CurveTool, null, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                                }
                                break;
                            }
                        case CommonEnums.eShape.Line:
                            flag2 = smethod_32(drawObject2 as LineTool, drawObject as LineTool, null, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                            break;
                    }
                    break;
                case CommonEnums.eShape.Circle:
                    flag2 = smethod_36(drawObject2 as CircleTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
                    break;
                case CommonEnums.eShape.Ellipse:
                    flag2 = smethod_37(drawObject2 as EllipseTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
                    break;
            }
            if (flag2 && drawObject2.ObjectType != CommonEnums.eShape.Circle)
            {
                int num = -1;
                num = (!closeShapeTool_1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject3) : closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(num).ToList();
                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
            }
            if (flag2)
            {
                if (!smethod_69(leadPoint_1))
                {
                    return false;
                }
                smethod_74(leadPoint_1, configuration_0);
            }
            return flag2;
        }

        private static bool smethod_32(LineTool lineTool_0, LineTool lineTool_1, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double num2 = 0.0;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (smethod_38(leadPoint_1, mOldLeadPoint))
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.LineLine, Class208.smethod_1(configuration_0, bool_0: false), mExtraOffsetDistance, lineTool_0, lineTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadOut.Length;
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_71(ref num2);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num3;
                double num4;
                LineTool lineTool = lineTool_1.Clone() as LineTool;
                LineTool lineTool2 = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num5 = num3 + 180.0;
                double num6 = num4 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_33(LineTool lineTool_0, CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double double_ = 0.0;
            double leadInRadius = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                double num2 = Class208.smethod_1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.LineArc, num2, mExtraOffsetDistance, lineTool_0, curveTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    double_2 = leadFormulaOutput.LeadOut.Radius;
                    double_3 = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        double_ = num2 + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_73(ref double_2, ref double_3, ref double_);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        double_2 = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                        double_3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
                    }
                    else if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Line)
                    {
                        double_ = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                    }
                }
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                double num3;
                double num4;
                lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                num4 = num3 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num4, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                if (double_3 != 0.0 && double_2 != 0.0)
                {
                    double num5 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        double num6 = num5 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num6, bool_0: true);
                        leadPoint_1.LeadOutLength = double_;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        double num7 = double_3 / (Math.PI * 2.0 * double_2) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5 + 180.0), double_2, bool_0: false);
                        double leadOutAngle = num5 + num7;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint, double_2, leadOutAngle, bool_0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint;
                        leadPoint_1.LeadOutLength = double_3;
                        leadPoint_1.LeadOutRadius = double_2;
                        leadPoint_1.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    double_2 = 0.0;
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
                    if (smethod_42(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_34(CurveTool curveTool_0, LineTool lineTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double leadInLength = 0.0;
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double double_ = 0.0;
            leadPoint_1.LeadInRadius = num2;
            leadPoint_1.LeadOutRadius = double_;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                double num4 = Class208.smethod_1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.ArcLine, num4, mExtraOffsetDistance, curveTool_0, lineTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num3 = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadIn.Radius;
                    num = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = 2.0 * num4 + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_72(ref num, ref double_);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        num3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                        num2 = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                    }
                    else
                    {
                        leadInLength = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    }
                    num = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num5;
                double num6;
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num3 != 0.0 && num2 != 0.0)
                {
                    double num7 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num7 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        double num8 = num7;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num8, bool_0: true);
                        leadPoint_1.LeadInLength = leadInLength;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        double num9 = num3 / (Math.PI * 2.0 * num2) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 180.0), num2, bool_0: false);
                        double leadInAngle = num7 - num9;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num2, leadInAngle, bool_0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num3;
                        leadPoint_1.LeadInRadius = num2;
                        leadPoint_1.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadInAsArcSelected = false;
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                num6 = num5 + 180.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool_0: true);
                leadPoint_1.LeadOutLength = num;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
                    if (smethod_42(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_35(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInLength = 0.0;
            double double_ = 0.0;
            double num = 0.0;
            double num2 = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            leadPoint_1.LeadInRadius = num;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                double num3 = Class208.smethod_1(configuration_0, bool_0: false);
                bool flag3 = false;
                bool flag4 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_1))
                {
                    flag4 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.ArcArc, num3, mExtraOffsetDistance, curveTool_0, curveTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Radius;
                    num2 = leadFormulaOutput.LeadIn.Length;
                    double_2 = leadFormulaOutput.LeadOut.Radius;
                    double_3 = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = 2.0 * num3 + extraOffsetDistance;
                    }
                    if (flag4)
                    {
                        BevelCuttingType transitType2 = LeadPoint.GetTransitType(curveTool_1);
                        double extraOffsetDistance2 = GetExtraOffsetDistance(curveTool_1, transitType2);
                        double_ = num3 + extraOffsetDistance2;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_73(ref double_2, ref double_3, ref double_);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        num = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                        num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                    }
                    else if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Line)
                    {
                        leadInLength = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    }
                    if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        double_2 = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                        double_3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
                    }
                    else if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Line)
                    {
                        double_ = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                    }
                }
                if (num2 != 0.0 && num != 0.0)
                {
                    double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        double num5 = num4;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num5, bool_0: true);
                        leadPoint_1.LeadInLength = leadInLength;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        double num6 = num2 / (Math.PI * 2.0 * num) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180.0), num, bool_0: false);
                        double leadInAngle = num4 - num6;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, num, leadInAngle, bool_0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num2;
                        leadPoint_1.LeadInRadius = num;
                        leadPoint_1.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadInAsArcSelected = false;
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_1))
                {
                }
                if (double_3 != 0.0 && double_2 != 0.0)
                {
                    double num7 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
                    {
                        num7 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
                    }
                    if (flag4)
                    {
                        leadPoint_1.IsLeadOutAsArcSelected = false;
                        double num8 = num7 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num8, bool_0: true);
                        leadPoint_1.LeadOutLength = double_;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        double num9 = double_3 / (Math.PI * 2.0 * double_2) * 360.0;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num7 + 180.0), double_2, bool_0: false);
                        double leadOutAngle = num7 + num9;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, double_2, leadOutAngle, bool_0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                        leadPoint_1.LeadOutLength = double_3;
                        leadPoint_1.LeadOutRadius = double_2;
                        leadPoint_1.LeadOutAngle = leadOutAngle;
                    }
                }
                else if (flag4)
                {
                    leadPoint_1.IsLeadOutAsArcSelected = false;
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_1 = true;
                }
                if (bool_0 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_1 = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_36(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double num2 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double double_ = Class208.smethod_1(configuration_0, bool_0: false);
            if (flag2)
            {
                LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.Circle, double_, mExtraOffsetDistance, circleTool_0, null, bool_2: false, configuration_0.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                num = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                num2 = leadFormulaOutput.LeadOut.Length;
                CircleParameter circleParameter = (CircleParameter)circleTool_0.ShapeParam;
                double num3 = circleParameter.Radius * 2.0;
                if (configuration_0.IsLaserMachine && num3 <= 3.0 * CommonConstants.MMScan)
                {
                    leadInRadius = circleParameter.Radius / 2.0;
                    num = Math.PI * 2.0 * leadInRadius / 2.0;
                }
                if (configuration_0.IsLaserMachine)
                {
                    smethod_72(ref num2, ref leadOutRadius);
                    smethod_70(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                num = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
            }
            int num4 = -45;
            int num5 = 45;
            int num6 = 8;
            int num7 = 0;
            while (true)
            {
                if (num7 < num6)
                {
                    if (num4 == -45)
                    {
                        num4 = 315;
                    }
                    leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, bool_0: true);
                    if (num != 0.0 && leadInRadius != 0.0)
                    {
                        double num8 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        num8 = num4 - num8;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180), leadInRadius, bool_0: false);
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, num8, bool_0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInRadius = leadInRadius;
                        leadPoint_1.LeadInAngle = num8;
                    }
                    else
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    if (num2 != 0.0 && leadOutRadius != 0.0)
                    {
                        double num9 = num2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                        num9 = num4 + num9;
                        UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num4 + 180), leadOutRadius, bool_0: false);
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, num9, bool_0: true);
                        leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutRadius = leadOutRadius;
                        leadPoint_1.LeadOutAngle = num9;
                    }
                    else
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                    if (!flag)
                    {
                        flag = false;
                        bool_1 = true;
                    }
                    if (bool_0 && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            bool_1 = true;
                        }
                    }
                    if (flag)
                    {
                        break;
                    }
                    if (num4 == 315)
                    {
                        num4 = -45;
                    }
                    num4 += num5;
                    num7++;
                    continue;
                }
                return flag;
            }
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            double num10 = (num4 + 180.0) % 360.0;
            CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num10);
            curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
            curveParameter.IsGenerated = circleTool_0.CircleParam.IsGenerated;
            curveParameter.IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal;
            curveParameter.Bevel = circleTool_0.CircleParam.Bevel;
            curveParameter.IsLastCut = circleTool_0.CircleParam.IsLastCut;
            curveParameter.CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone();
            CurveParameter shapeParam = curveParameter;
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
            CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num10, num4);
            curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
            curveParameter2.IsGenerated = circleTool_0.CircleParam.IsGenerated;
            curveParameter2.IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal;
            curveParameter2.Bevel = circleTool_0.CircleParam.Bevel;
            curveParameter2.IsLastCut = circleTool_0.CircleParam.IsLastCut;
            curveParameter2.CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone();
            CurveParameter shapeParam2 = curveParameter2;
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            smethod_74(leadPoint_1, configuration_0);
            return true;
        }

        private static bool smethod_37(EllipseTool ellipseTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double num2 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = true;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double double_ = Class208.smethod_1(configuration_0, bool_0: false);
            if (flag2)
            {
                LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.Ellipse, double_, mExtraOffsetDistance, ellipseTool_0, null, bool_2: false, configuration_0.IsLaserMachine));
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                num = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                num2 = leadFormulaOutput.LeadOut.Length;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_72(ref leadOutRadius, ref num2);
                    smethod_70(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                num = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
            }
            List<IDrawObject> list = new();
            list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool_0);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW);
            double num3 = (ellipseTool_0.EllipseParam.XRadius > ellipseTool_0.EllipseParam.YRadius) ? ellipseTool_0.EllipseParam.XRadius : ellipseTool_0.EllipseParam.YRadius;
            num3 += CommonConstants.MMScan;
            int num4 = -45;
            IDrawObject ellipsePolyLineAtAngle;
            while (true)
            {
                if (num4 < 360)
                {
                    if (num4 == -45)
                    {
                        num4 = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num3, ellipseTool_0.EllipseParam.CenterPoint, num4);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num5 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num5 != -1)
                        {
                            num5 = (num5 == 0) ? (list.Count - 1) : (num5 - 1);
                            drawObject = list[num5];
                        }
                        leadPoint_1.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                        UnitPoint unitPoint_ = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint_2 = drawObject.ShapeParam.Points[1];
                        double num6 = LineHelper.LineAngle(unitPoint_, unitPoint_2);
                        if (num != 0.0 && leadInRadius != 0.0)
                        {
                            double num7 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                            UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadInRadius, bool_0: false);
                            double num8 = LineHelper.LineAngle(unitPoint, leadPoint_1.LiloPointOnShape);
                            double leadInAngle = num8 - num7;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool_0: true);
                            leadPoint_1.LeadInArcCenterPoint = unitPoint;
                            leadPoint_1.LeadInLength = num;
                            leadPoint_1.LeadInRadius = leadInRadius;
                            leadPoint_1.LeadInAngle = leadInAngle;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (leadOutRadius != 0.0 && num2 != 0.0)
                        {
                            double num9 = num2 / (Math.PI * 2.0 * leadOutRadius) * 360.0;
                            UnitPoint unitPoint2 = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num6 + 90.0), leadOutRadius, bool_0: false);
                            double num10 = LineHelper.LineAngle(unitPoint2, leadPoint_1.LiloPointOnShape);
                            double leadOutAngle = num10 + num9;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(unitPoint2, leadOutRadius, leadOutAngle, bool_0: true);
                            leadPoint_1.LeadOutArcCenterPoint = unitPoint2;
                            leadPoint_1.LeadOutLength = num2;
                            leadPoint_1.LeadOutRadius = leadOutRadius;
                            leadPoint_1.LeadOutAngle = leadOutAngle;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                        if (!flag)
                        {
                            flag = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_1 = true;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                    }
                    num4 += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> list2 = new();
            int num11 = list.IndexOf(ellipsePolyLineAtAngle);
            list2.Add(ellipsePolyLineAtAngle);
            if (num11 != list.Count - 1)
            {
                list2.AddRange(list.Skip(num11 + 1));
            }
            if (num11 > 0)
            {
                list2.AddRange(list.Take(num11));
            }
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            smethod_74(leadPoint_1, configuration_0);
            return true;
        }

        internal static bool smethod_38(LeadPoint leadPoint_1, LeadPoint leadPoint_2)
        {
            if (leadPoint_2 == null)
            {
                return true;
            }
            if (!leadPoint_2.IsModified)
            {
                return true;
            }
            if (leadPoint_1.IsLeadInAsArcSelected == leadPoint_2.IsLeadInAsArcSelected && leadPoint_1.IsLeadOutAsArcSelected == leadPoint_2.IsLeadOutAsArcSelected)
            {
                leadPoint_1.IsModified = leadPoint_2.IsModified;
                return false;
            }
            return true;
        }

        private static IDrawObject smethod_39(IDrawObject idrawObject_0, List<IDrawObject> list_0)
        {
            int num = list_0.IndexOf(idrawObject_0);
            int index = (num == 0) ? (list_0.Count - 1) : (num - 1);
            return list_0[index];
        }

        private static IDrawObject smethod_40(IDrawObject idrawObject_0, List<IDrawObject> list_0)
        {
            int num = list_0.IndexOf(idrawObject_0);
            int index = (num != list_0.Count - 1) ? (num + 1) : 0;
            return list_0[index];
        }

        private static bool smethod_41(ref CloseShapeTool closeShapeTool_0, ref CurveTool curveTool_0, ref LeadPoint leadPoint_1, int int_0, int int_1, double double_2)
        {
            if (curveTool_0.CurveParam.IsGeneratedObject() && LeadValidationHelper.IsValidForSharpCornerLeadGeneration(closeShapeTool_0, int_0, int_1))
            {
                int num = (int_0 - 1) % int_1;
                int index = (int_0 + 1) % int_1;
                if (num < 0)
                {
                    num += int_1;
                }
                if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is LineTool && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is LineTool)
                {
                    LineTool lineTool = closeShapeTool_0.CloseShapeParam.DrawingObjects[num] as LineTool;
                    LineTool lineTool2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[index] as LineTool;
                    UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(lineTool, lineTool2, bool_0: true, bool_1: true);
                    UnitPoint unitPoint2 = UnitPoint.Empty;
                    if (!unitPoint.IsEqual(UnitPoint.Empty))
                    {
                        unitPoint2 = unitPoint - leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LiloPointOnShape = unitPoint;
                    }
                    smethod_75(lineTool, lineTool2);
                    if (PointHelper.Distance(lineTool.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                    if (int_0 != 0)
                    {
                        List<IDrawObject> collection = closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(num + 1).Select((IDrawObject idrawObject_0) =>
                        {
                            IDrawObject drawObject = idrawObject_0.Clone();
                            drawObject.Id = idrawObject_0.Id;
                            return drawObject;
                        }).ToList();
                        closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
                        closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
                        leadPoint_1.DrawObjects.Clear();
                        leadPoint_1.DrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                    }
                    bool isLeadInAsArcSelected = leadPoint_1.IsLeadInAsArcSelected;
                    bool isLeadOutAsArcSelected = leadPoint_1.IsLeadOutAsArcSelected;
                    if (!unitPoint2.IsEqual(UnitPoint.Empty))
                    {
                        if (isLeadInAsArcSelected)
                        {
                            leadPoint_1.LeadInPoint += unitPoint2;
                            leadPoint_1.LeadInArcCenterPoint += unitPoint2;
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint += unitPoint2;
                        }
                        if (isLeadOutAsArcSelected)
                        {
                            leadPoint_1.LeadOutPoint += unitPoint2;
                            leadPoint_1.LeadOutArcCenterPoint += unitPoint2;
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint += unitPoint2;
                        }
                    }
                    return true;
                }
                return false;
            }
            List<IDrawObject> list;
            if (smethod_43(curveTool_0, leadPoint_1.LiloPointOnShape))
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                if (!leadPoint_1.IsLiloPointOnShapeDifferent)
                {
                    double_2 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                }
                CurveParameter curveParameter = new(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, double_2, curveTool_0.CurveParam.EndAngle);
                curveParameter.Direction = curveTool_0.CurveParam.Direction;
                curveParameter.IsGenerated = curveTool_0.CurveParam.IsGenerated;
                curveParameter.IsConvertedToNormal = curveTool_0.CurveParam.IsConvertedToNormal;
                curveParameter.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool_0.CurveParam.Bevel);
                curveParameter.IsLastCut = curveTool_0.CurveParam.IsLastCut;
                curveParameter.CutEdgeNotCutEdgeInfo = curveTool_0.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                CurveParameter curveParameter2 = curveParameter;
                double num2 = 0.0;
                if (curveParameter2.Bevel != null)
                {
                    num2 = curveParameter2.Bevel.CAxisEndAngle - curveParameter2.SweepAngle;
                    curveParameter2.Bevel.CAxisStartAngle = num2;
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2));
                CurveParameter curveParameter3 = new(curveTool_0.CurveParam.CenterPoint, curveTool_0.CurveParam.Radius, curveTool_0.CurveParam.StartAngle, double_2);
                curveParameter3.Direction = curveTool_0.CurveParam.Direction;
                curveParameter3.IsGenerated = curveTool_0.CurveParam.IsGenerated;
                curveParameter3.IsConvertedToNormal = curveTool_0.CurveParam.IsConvertedToNormal;
                curveParameter3.Bevel = curveTool_0.CurveParam.Bevel;
                curveParameter3.IsLastCut = curveTool_0.CurveParam.IsLastCut;
                curveParameter3.CutEdgeNotCutEdgeInfo = curveTool_0.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                CurveParameter curveParameter4 = curveParameter3;
                if (curveParameter4.Bevel != null)
                {
                    curveParameter4.Bevel.CAxisEndAngle = num2;
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4));
                list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Skip(int_0 + 1).ToList();
                list.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
                return true;
            }
            list = closeShapeTool_0.CloseShapeParam.DrawingObjects.Skip(int_0).ToList();
            list.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(int_0));
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(list);
            return true;
        }

        private static bool smethod_42(ref CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_1, int int_0, int int_1)
        {
            int num = (int_0 - 1) % int_1;
            int index = (int_0 + 1) % int_1;
            if (num < 0)
            {
                num += int_1;
            }
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is LineTool && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is CurveTool)
            {
                LineTool lineTool = closeShapeTool_0.CloseShapeParam.DrawingObjects[num] as LineTool;
                CurveTool curveTool = closeShapeTool_0.CloseShapeParam.DrawingObjects[index] as CurveTool;
                smethod_76(lineTool, curveTool);
                if (PointHelper.Distance(lineTool.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    curveTool.CurveParam.StartPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    curveTool.CurveParam.EndPoint = leadPoint_1.LiloPointOnShape;
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                if (int_0 != 0)
                {
                    List<IDrawObject> collection = closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(num + 1).Select((IDrawObject idrawObject_0) =>
                    {
                        IDrawObject drawObject = idrawObject_0.Clone();
                        drawObject.Id = idrawObject_0.Id;
                        return drawObject;
                    }).ToList();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection);
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                }
                return true;
            }
            if (closeShapeTool_0.CloseShapeParam.DrawingObjects[num] is CurveTool && closeShapeTool_0.CloseShapeParam.DrawingObjects[index] is LineTool)
            {
                CurveTool curveTool2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[num] as CurveTool;
                LineTool lineTool2 = closeShapeTool_0.CloseShapeParam.DrawingObjects[index] as LineTool;
                smethod_77(curveTool2, lineTool2);
                if (PointHelper.Distance(lineTool2.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool2.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    curveTool2.CurveParam.StartPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    curveTool2.CurveParam.EndPoint = leadPoint_1.LiloPointOnShape;
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                if (int_0 != 0)
                {
                    List<IDrawObject> collection2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.Take(num + 1).Select((IDrawObject idrawObject_0) =>
                    {
                        IDrawObject drawObject = idrawObject_0.Clone();
                        drawObject.Id = idrawObject_0.Id;
                        return drawObject;
                    }).ToList();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveRange(0, num + 1);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(collection2);
                    leadPoint_1.DrawObjects.Clear();
                    leadPoint_1.DrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                }
                return true;
            }
            return false;
        }

        private static bool smethod_43(CurveTool curveTool_0, UnitPoint unitPoint_0)
        {
            if (PointHelper.Distance(curveTool_0.CurveParam.StartPoint, unitPoint_0).RoundToThreePrecision() != 0.0 && PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_0).RoundToThreePrecision() != 0.0)
            {
                return true;
            }
            return false;
        }

        public static double GetExtraOffsetDistance(IDrawObject idrawObject_0, BevelCuttingType bevelCuttingType_0)
        {
            double result = 0.0;
            if (idrawObject_0 != null && idrawObject_0.ShapeParam.Bevel != null)
            {
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Side:
                        {
                            BevelCuttingType transitType = LeadPoint.GetTransitType(idrawObject_0);
                            if (transitType != BevelCuttingType.Side)
                            {
                                result = GetExtraOffsetDistance(idrawObject_0, transitType);
                            }
                            break;
                        }
                    case BevelCuttingType.Top:
                        result = idrawObject_0.ShapeParam.Bevel.TopOffsetValue * (1.15 * CommonConstants.MMScan);
                        break;
                    case BevelCuttingType.Bottom:
                        result = idrawObject_0.ShapeParam.Bevel.BottomOffsetValue * (1.15 * CommonConstants.MMScan);
                        break;
                }
                return result;
            }
            return result;
        }

        private static bool smethod_44(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3)
        {
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject idrawObject_ = list_0.FirstOrDefault((IDrawObject drawObject9) => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            mExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int index = (int_0 == 0) ? (list_0.Count - 1) : (int_0 - 1);
            int index2 = (int_0 != list_0.Count - 1) ? (int_0 + 1) : 0;
            IDrawObject drawObject = list_0[index];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[index2];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag = false;
            bool flag2 = false;
            bool flag3 = true;
            if (drawObject2.ObjectType == CommonEnums.eShape.Curve && !drawObject2.ShapeParam.IsGeneratedObject() && unitPoint_0.EqualsInPrecision4((drawObject2 as CurveTool).CurveParam.ArcCenter))
            {
                flag3 = false;
            }
            if (bool_3)
            {
                flag3 = false;
            }
            if (drawObject2.ObjectType != CommonEnums.eShape.Circle && flag3)
            {
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
                            if (unitPoint_0.IsConnected(curveParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
                            if (unitPoint_0.IsConnected(lineParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                }
                if (!flag)
                {
                    IDrawObject drawObject4 = drawObject2;
                    drawObject2 = drawObject3;
                    drawObject = drawObject4;
                    unitPoint_0 = ShapeHelper.GetStartPoint(drawObject2);
                }
            }
            if (flag3)
            {
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    bool flag5 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject7 = smethod_40(drawObject2, list_0);
                                        if (drawObject7.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = smethod_49(drawObject7 as LineTool, drawObject as CurveTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject8 = smethod_39(drawObject, list_0);
                                        if (drawObject8.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = smethod_51(drawObject2 as CurveTool, drawObject8 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (flag5)
                                    {
                                        flag2 = smethod_53(drawObject2 as CurveTool, drawObject as CurveTool, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_3, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                            case CommonEnums.eShape.Line:
                                {
                                    bool flag5 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject6 = smethod_40(drawObject2, list_0);
                                        if (drawObject6.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = smethod_46(drawObject6 as LineTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                        if (drawObject6.ObjectType == CommonEnums.eShape.Curve)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = smethod_51(drawObject6 as CurveTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (flag5)
                                    {
                                        flag2 = smethod_51(drawObject2 as CurveTool, drawObject as LineTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                        }
                        break;
                    case CommonEnums.eShape.Line:
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    bool flag4 = true;
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject5 = smethod_39(drawObject, list_0);
                                        if (drawObject5.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag4 = false;
                                            if (!(flag2 = smethod_46(drawObject2 as LineTool, drawObject5 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                        if (drawObject5.ObjectType == CommonEnums.eShape.Curve)
                                        {
                                            flag4 = false;
                                            if (!(flag2 = smethod_49(drawObject2 as LineTool, drawObject5 as CurveTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        flag2 = smethod_49(drawObject2 as LineTool, drawObject as CurveTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                            case CommonEnums.eShape.Line:
                                flag2 = smethod_46(drawObject2 as LineTool, drawObject as LineTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                break;
                        }
                        break;
                    case CommonEnums.eShape.Circle:
                        flag2 = smethod_55(drawObject2 as CircleTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    case CommonEnums.eShape.Ellipse:
                        flag2 = smethod_57(drawObject2 as EllipseTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                }
            }
            else
            {
                bool_3 = true;
                flag2 = smethod_53(drawObject2 as CurveTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2);
                bool_3 = false;
            }
            if (flag2 && drawObject2.ObjectType != CommonEnums.eShape.Circle)
            {
                int count = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(count).ToList();
                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(count));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
            }
            if (flag2)
            {
                smethod_74(leadPoint_1, configuration);
            }
            return flag2;
        }

        private static bool smethod_45(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, bool bool_3)
        {
            Configuration configuration = Configuration.GetConfiguration();
            IDrawObject idrawObject_ = list_0.FirstOrDefault((IDrawObject drawObject9) => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            mExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int index = (int_0 == 0) ? (list_0.Count - 1) : (int_0 - 1);
            int index2 = (int_0 != list_0.Count - 1) ? (int_0 + 1) : 0;
            IDrawObject drawObject = list_0[index];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[index2];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag = false;
            bool flag2 = false;
            bool flag3 = true;
            if (drawObject2.ObjectType == CommonEnums.eShape.Curve && !drawObject2.ShapeParam.IsGeneratedObject() && unitPoint_0.EqualsInPrecision4((drawObject2 as CurveTool).CurveParam.ArcCenter))
            {
                flag3 = false;
            }
            if (bool_3)
            {
                flag3 = false;
            }
            if (drawObject2.ObjectType != CommonEnums.eShape.Circle && flag3)
            {
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
                            if (unitPoint_0.IsConnected(curveParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
                            if (unitPoint_0.IsConnected(lineParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                }
                if (!flag)
                {
                    IDrawObject drawObject4 = drawObject2;
                    drawObject2 = drawObject3;
                    drawObject = drawObject4;
                    unitPoint_0 = ShapeHelper.GetStartPoint(drawObject2);
                }
            }
            if (flag3)
            {
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    bool flag5 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject7 = smethod_40(drawObject2, list_0);
                                        if (drawObject7.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = smethod_49(drawObject7 as LineTool, drawObject as CurveTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject8 = smethod_39(drawObject, list_0);
                                        if (drawObject8.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = smethod_51(drawObject2 as CurveTool, drawObject8 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (flag5)
                                    {
                                        flag2 = smethod_53(drawObject2 as CurveTool, drawObject as CurveTool, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_3, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                            case CommonEnums.eShape.Line:
                                {
                                    bool flag5 = true;
                                    if (drawObject2.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject6 = smethod_40(drawObject2, list_0);
                                        if (drawObject6.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = smethod_47(drawObject6 as LineTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                        if (drawObject6.ObjectType == CommonEnums.eShape.Curve)
                                        {
                                            flag5 = false;
                                            if (!(flag2 = smethod_51(drawObject6 as CurveTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag5 = true;
                                            }
                                        }
                                    }
                                    if (flag5)
                                    {
                                        flag2 = smethod_51(drawObject2 as CurveTool, drawObject as LineTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                        }
                        break;
                    case CommonEnums.eShape.Line:
                        switch (drawObject.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    bool flag4 = true;
                                    if (drawObject.ShapeParam.IsGeneratedObject())
                                    {
                                        IDrawObject drawObject5 = smethod_39(drawObject, list_0);
                                        if (drawObject5.ObjectType == CommonEnums.eShape.Line)
                                        {
                                            flag4 = false;
                                            if (!(flag2 = smethod_47(drawObject2 as LineTool, drawObject5 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                        if (drawObject5.ObjectType == CommonEnums.eShape.Curve)
                                        {
                                            flag4 = false;
                                            if (!(flag2 = smethod_49(drawObject2 as LineTool, drawObject5 as CurveTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2)))
                                            {
                                                flag4 = true;
                                            }
                                        }
                                    }
                                    if (flag4)
                                    {
                                        flag2 = smethod_49(drawObject2 as LineTool, drawObject as CurveTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                    }
                                    break;
                                }
                            case CommonEnums.eShape.Line:
                                flag2 = smethod_47(drawObject2 as LineTool, drawObject as LineTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1, bool_2);
                                break;
                        }
                        break;
                    case CommonEnums.eShape.Circle:
                        flag2 = smethod_55(drawObject2 as CircleTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                    case CommonEnums.eShape.Ellipse:
                        flag2 = smethod_57(drawObject2 as EllipseTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration, ref leadPoint_1, ref bool_0, ref bool_1, bool_2);
                        break;
                }
            }
            else
            {
                bool_3 = true;
                flag2 = smethod_53(drawObject2 as CurveTool, null, unitPoint_0, closeShapeTool_0, closeShapeTool_1, list_1, configuration, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1, bool_2);
                bool_3 = false;
            }
            if (flag2 && drawObject2.ObjectType != CommonEnums.eShape.Circle)
            {
                int count = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(count).ToList();
                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(count));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
            }
            if (flag2)
            {
                smethod_74(leadPoint_1, configuration);
            }
            return flag2;
        }

        private static bool smethod_46(LineTool lineTool_0, LineTool lineTool_1, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2;
            double num3 = 0.0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_72(ref double_2, ref double_3);
                    smethod_70(leadPoint_1);
                }
            }
            leadPoint_1.LeadInRadius = num3;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num4 = Class208.smethod_1(configuration_0, bool_0: true);
                    num = 2.0 * num4 + mExtraOffsetDistance;
                    num2 = num4 + mExtraOffsetDistance;
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num5;
                double num6;
                LineTool lineTool = lineTool_1.Clone() as LineTool;
                LineTool lineTool2 = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num7 = num5 + 180.0;
                double num8 = num6 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_2, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_47(LineTool lineTool_0, LineTool lineTool_1, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2;
            double num3 = 0.0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_72(ref double_2, ref double_3);
                    smethod_70(leadPoint_1);
                }
            }
            leadPoint_1.LeadInRadius = num3;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num4 = Class208.smethod_1(configuration_0, bool_0: true);
                    num = 2.0 * num4 + mExtraOffsetDistance;
                    num2 = num4 + mExtraOffsetDistance;
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num5;
                double num6;
                LineTool lineTool = lineTool_1.Clone() as LineTool;
                LineTool lineTool2 = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num7 = num5 + 90.0;
                double num8 = num6 + 180.0 + 45.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_2, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_48(LineTool lineTool_0, LineTool lineTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2;
            double num3 = 0.0;
            double double_ = 0.0;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                num = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                num2 = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                num3 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_72(ref double_2, ref double_3);
                    smethod_70(leadPoint_1);
                }
            }
            leadPoint_1.LeadInRadius = num3;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num4 = Class208.smethod_1(configuration_0, bool_0: true);
                    num = 2.0 * num4 + mExtraOffsetDistance;
                    num2 = num4 + mExtraOffsetDistance;
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num5;
                double num6;
                LineTool lineTool = lineTool_1.Clone() as LineTool;
                LineTool lineTool2 = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num7 = num5 + 90.0;
                double num8 = num6 + 180.0 + 45.0;
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    num7 = num5 - 90.0;
                    num8 = num6 + 180.0 - 45.0;
                }
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, num3, double_2, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_49(LineTool lineTool_0, CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num3 = Class208.smethod_1(configuration_0, bool_0: true);
                    num = 2.0 * num3 + mExtraOffsetDistance;
                    num2 = num3 + mExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_71(ref num2);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                double num4;
                double num5;
                lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    num5 = num4 + 180.0;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                    leadPoint_1.LeadInLength = num;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                }
                if (num2 == 0.0)
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num7 = num6 - 45.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool_0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
                    if (smethod_42(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_50(LineTool lineTool_0, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                if (!bool_3 && flag2)
                {
                    double num3 = Class208.smethod_1(configuration_0, bool_0: true);
                    num = 2.0 * num3 + mExtraOffsetDistance;
                    num2 = num3 + mExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_71(ref num2);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                double num4;
                double num5;
                lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    num5 = num4 + 180.0;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                    leadPoint_1.LeadInLength = num;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                }
                if (num2 == 0.0)
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double num7 = num6;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool_0: true);
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double num8 = num6 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool_0: true);
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_51(CurveTool curveTool_0, LineTool lineTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                double num3 = Class208.smethod_1(configuration_0, bool_0: true);
                if (!bool_3 && flag2)
                {
                    num = 2.0 * num3 + mExtraOffsetDistance;
                    num2 = num3 + mExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_71(ref num2);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num4;
                double num5;
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    double num7 = num6;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool_0: true);
                    leadPoint_1.LeadInLength = num;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    num5 = num4 + 180.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num5, bool_0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1, num3);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
                    if (smethod_42(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_52(CurveTool curveTool_0, LineTool lineTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                double num3 = Class208.smethod_1(configuration_0, bool_0: true);
                if (!bool_3 && flag2)
                {
                    num = 2.0 * num3 + mExtraOffsetDistance;
                    num2 = num3 + mExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_71(ref num2);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num4;
                double num5;
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
                    {
                        double num7 = num6;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num7, bool_0: true);
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        num6 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double num8 = num6 - 45.0;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num8, bool_0: true);
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                    }
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    num5 = num4 + 180.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num5, bool_0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1, num3);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
                    if (smethod_42(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_53(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            double num3 = Class208.smethod_1(configuration_0, bool_0: true);
            if (!bool_0)
            {
                if (unitPoint_0 != UnitPoint.Empty)
                {
                    leadPoint_1.LiloPointOnShape = unitPoint_0;
                    bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                    if (!bool_3 && flag2)
                    {
                        num = 2.0 * num3 + mExtraOffsetDistance;
                        num2 = num3 + mExtraOffsetDistance;
                        if (configuration_0.IsLaserMachine)
                        {
                            smethod_73(ref num2, ref double_3, ref double_4);
                            smethod_70(leadPoint_1);
                        }
                    }
                    else
                    {
                        num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                        num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                    }
                    if (num == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num4 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                        {
                            num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                        }
                        double num5 = num4;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    if (num2 == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num6 = LineHelper.LineAngle(curveTool_1.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                        if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_1))
                        {
                            num6 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_1.CurveParam.CenterPoint);
                        }
                        double num7 = num6 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool_0: true);
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                    if (!flag)
                    {
                        flag = false;
                        bool_2 = true;
                    }
                    if (bool_1 && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            bool_2 = true;
                        }
                    }
                }
            }
            else
            {
                leadPoint_1.LiloPointOnShape = curveTool_0.CurveParam.ArcCenter;
                if (!bool_3)
                {
                    num = 2.0 * num3 + mExtraOffsetDistance;
                    num2 = num3 + mExtraOffsetDistance;
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_73(ref num2, ref double_3, ref double_4);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num8 = curveTool_0.CurveParam.GetCurveBisectorAngle();
                if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                {
                    num8 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                }
                if (num == 0.0)
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num9 = num8;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num9, bool_0: true);
                    leadPoint_1.LeadInLength = num;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                if (num2 == 0.0)
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    double num10 = num8 - 45.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num10, bool_0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, num8))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_54(CurveTool curveTool_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            double double_4 = 0.0;
            bool flag;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            double num3 = Class208.smethod_1(configuration_0, bool_0: true);
            if (leadPoint_1.LiloPointOnShape.IsEmpty || leadPoint_1.LiloPointOnShape.IsNull || leadPoint_1.LiloPointOnShape.IsNaN || leadPoint_1.LiloPointOnShape.IsZero)
            {
                leadPoint_1.LiloPointOnShape = curveTool_0.CurveParam.ArcCenter;
            }
            if (!bool_3)
            {
                num = 2.0 * num3 + mExtraOffsetDistance;
                num2 = num3 + mExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_73(ref num2, ref double_3, ref double_4);
                    smethod_70(leadPoint_1);
                }
            }
            else
            {
                num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
            }
            double num4 = curveTool_0.CurveParam.GetCurveBisectorAngle();
            if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
            {
                num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
            }
            if (num == 0.0)
            {
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                double num5 = num4;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
            }
            else
            {
                double num6 = num4 - 45.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool_0: true);
                leadPoint_1.LeadInLength = num2;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
            }
            if (num2 == 0.0)
            {
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                double num7 = num4 - 45.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
            }
            else
            {
                double num8 = num4;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num8, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LeadOutPoint, leadPoint_1.LiloPointOnShape);
            }
            flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
            if (!flag)
            {
                flag = false;
                bool_2 = true;
            }
            if (bool_1 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool_2 = true;
                }
            }
            return flag;
        }

        private static bool smethod_55(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double num3 = Class208.smethod_1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                num = 2.0 * num3 + mExtraOffsetDistance;
                num2 = num3 + mExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_71(ref num2);
                }
            }
            else
            {
                num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
            }
            int num4 = -45;
            int num5 = 45;
            int num6 = 8;
            int num7 = 0;
            while (true)
            {
                if (num7 < num6)
                {
                    if (num4 == -45)
                    {
                        num4 = 315;
                    }
                    leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, bool_0: true);
                    if (num == 0.0)
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        int num8 = num4;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num8, bool_0: true);
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    if (num2 == 0.0)
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    else
                    {
                        double num9 = num4 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num9, bool_0: true);
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                    if (!flag)
                    {
                        flag = false;
                        bool_1 = true;
                    }
                    if (bool_0 && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            bool_1 = true;
                        }
                    }
                    if (flag)
                    {
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                        double num10 = (num4 + 180.0) % 360.0;
                        CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num10);
                        curveParameter.Direction = CommonEnums.eArc3PDirection.kCW;
                        curveParameter.Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.ShapeParam.Bevel);
                        CurveParameter shapeParam = curveParameter;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
                        CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num10, num4);
                        curveParameter2.Direction = CommonEnums.eArc3PDirection.kCW;
                        curveParameter2.Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.ShapeParam.Bevel);
                        CurveParameter shapeParam2 = curveParameter2;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                        leadPoint_1.DrawObjects.Clear();
                        leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                        if (flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, leadPoint_1.Type, bool_2: true, bool_3: false, bool_4: false))
                        {
                            break;
                        }
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                        num4 += num5;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                    }
                    else
                    {
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                        num4 += num5;
                    }
                    num7++;
                    continue;
                }
                return flag;
            }
            smethod_74(leadPoint_1, configuration_0);
            return true;
        }

        private static bool smethod_56(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double num3 = Class208.smethod_1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                num = 2.0 * num3 + mExtraOffsetDistance;
                num2 = num3 + mExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_71(ref num2);
                }
            }
            else
            {
                num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
            }
            double num4;
            num4 = LineHelper.LineAngle(circleTool_0.CircleParam.CenterPoint, leadPoint_1.LiloPointOnShape);
            if (num == 0.0)
            {
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else
            {
                double num5 = num4;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
            }
            if (num2 == 0.0)
            {
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            else if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CW)
            {
                double num6 = num4 - 45.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
            }
            else
            {
                double num7 = num4;
                num7 = num4 + 90.0 - 45.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LeadOutPoint, leadPoint_1.LiloPointOnShape);
            }
            flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
            if (!flag)
            {
                flag = false;
                bool_1 = true;
            }
            if (bool_0 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool_1 = true;
                }
            }
            if (flag)
            {
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                double num8 = (num4 + 180.0) % 360.0;
                CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num8);
                curveParameter.Direction = CommonEnums.eArc3PDirection.kCW;
                curveParameter.Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.ShapeParam.Bevel);
                CurveParameter shapeParam = curveParameter;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
                CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num8, num4);
                curveParameter2.Direction = CommonEnums.eArc3PDirection.kCW;
                curveParameter2.Bevel = BevelShapeHelper.CloneBevelParameters(circleTool_0.ShapeParam.Bevel);
                CurveParameter shapeParam2 = curveParameter2;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                if (!(flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, leadPoint_1.Type, bool_2: true, bool_3: false, bool_4: false)))
                {
                    if (num4 == 315.0)
                    {
                    }
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                }
                smethod_74(leadPoint_1, configuration_0);
                return true;
            }
            return flag;
        }

        private static bool smethod_57(EllipseTool ellipseTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2)
        {
            double num;
            double num2 = 0.0;
            double double_ = 0.0;
            double double_3 = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double num3 = Class208.smethod_1(configuration_0, bool_0: true);
            if (!bool_2 && flag2)
            {
                num = 2.0 * num3 + mExtraOffsetDistance;
                num2 = num3 + mExtraOffsetDistance;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_71(ref num2);
                }
            }
            else
            {
                num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
            }
            List<IDrawObject> list = new();
            list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool_0);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW);
            double num4 = (ellipseTool_0.EllipseParam.XRadius > ellipseTool_0.EllipseParam.YRadius) ? ellipseTool_0.EllipseParam.XRadius : ellipseTool_0.EllipseParam.YRadius;
            num4 += CommonConstants.MMScan;
            int num5 = -45;
            IDrawObject ellipsePolyLineAtAngle;
            while (true)
            {
                if (num5 < 360)
                {
                    if (num5 == -45)
                    {
                        num5 = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num4, ellipseTool_0.EllipseParam.CenterPoint, num5);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num6 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num6 != -1)
                        {
                            num6 = (num6 == 0) ? (list.Count - 1) : (num6 - 1);
                            drawObject = list[num6];
                        }
                        leadPoint_1.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                        UnitPoint unitPoint_ = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint_2 = drawObject.ShapeParam.Points[1];
                        double num7 = LineHelper.LineAngle(unitPoint_, unitPoint_2);
                        if (num == 0.0)
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double num8 = num7 + 90.0;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num8, bool_0: true);
                            leadPoint_1.LeadInLength = num;
                            leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                        }
                        if (num2 == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double num9 = num7 + 90.0 - 45.0;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num9, bool_0: true);
                            leadPoint_1.LeadOutLength = num2;
                            leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                        }
                        flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, num, num2, double_, double_3, ref leadPoint_1);
                        if (!flag)
                        {
                            flag = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_1 = true;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                        if (num5 == 315)
                        {
                            num5 = -45;
                        }
                    }
                    num5 += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> list2 = new();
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
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            smethod_74(leadPoint_1, configuration_0);
            return true;
        }

        public static bool GetBevelInnerCloseShapeLeadPoint(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1, bool bool_2, UnitPoint unitPoint_0)
        {
            IDrawObject drawObject = list_0[int_0];
            double num = Class208.smethod_1(configuration_0, leadPoint_1.IsOuterLead);
            _ = LeadHelper.MaterialThickness;
            mExtraOffsetDistance = GetExtraOffsetDistance(drawObject, bevelCuttingType_0);
            double num2 = leadPoint_1.LeadInRadius;
            double double_ = leadPoint_1.LeadOutRadius;
            double num3 = leadPoint_1.LeadInLength;
            double double_2 = leadPoint_1.LeadOutLength;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (!bool_2)
            {
                num2 = 3.0 * num;
                num3 = num2 * 2.0 * 3.14 / 5.0 + mExtraOffsetDistance;
                double_2 = CommonConstants.MMScan;
                leadPoint_1.IsLeadOutAsArcSelected = false;
                leadPoint_1.LeadInLength = num3;
                leadPoint_1.LeadOutLength = double_2;
                if (configuration_0.IsLaserMachine)
                {
                    smethod_73(ref double_2, ref double_, ref double_2);
                    smethod_70(leadPoint_1);
                }
            }
            switch (drawObject.ObjectType)
            {
                default:
                    {
                        LineParameter lineParameter = (LineParameter)drawObject.ShapeParam;
                        leadPoint_1.LiloPointOnShape = LineHelper.LineMidpoint(lineParameter.StartPoint, lineParameter.EndPoint);
                        if (!unitPoint_0.IsEmpty)
                        {
                            leadPoint_1.LiloPointOnShape = unitPoint_0;
                        }
                        double shapeAngle = ShapeHelper.GetShapeAngle(drawObject);
                        if (num3 != 0.0 && num2 != 0.0)
                        {
                            double num16 = shapeAngle + 90.0;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num3, num16, bool_0: true);
                            leadPoint_1.LeadInLength = num3;
                            leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (double_2 == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double num17 = shapeAngle + 90.0 - 45.0;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num17, bool_0: true);
                            leadPoint_1.LeadOutLength = double_2;
                            leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                        }
                        bool flag5;
                        flag5 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                        if (!flag5)
                        {
                            flag5 = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag5)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                            {
                                flag5 = true;
                            }
                            else
                            {
                                flag5 = false;
                                bool_1 = true;
                            }
                        }
                        if (flag5)
                        {
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                            LineParameter lineParameter2 = new(leadPoint_1.LiloPointOnShape, lineParameter.EndPoint);
                            lineParameter2.Bevel = lineParameter.Bevel;
                            LineParameter shapeParam3 = lineParameter2;
                            LineParameter lineParameter3 = new(lineParameter.StartPoint, leadPoint_1.LiloPointOnShape);
                            lineParameter3.Bevel = lineParameter.Bevel;
                            LineParameter shapeParam4 = lineParameter3;
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam3));
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam4));
                            List<IDrawObject> list2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(int_0 + 1).ToList();
                            list2.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
                            leadPoint_1.DrawObjects.Clear();
                            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                            if (!(flag5 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, bevelCuttingType_0, bool_2: false, bool_3: false, bool_4: false)))
                            {
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_0);
                                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_0);
                                return flag5;
                            }
                            smethod_74(leadPoint_1, configuration_0);
                        }
                        return flag5;
                    }
                case CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = (CurveTool)drawObject;
                        double num11 = curveTool.CurveParam.GetCurveBisectorAngle();
                        UnitPoint liloPointOnShape = curveTool.CurveParam.ArcCenter;
                        if (!unitPoint_0.IsEmpty)
                        {
                            num11 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint_0);
                            liloPointOnShape = unitPoint_0;
                        }
                        leadPoint_1.LiloPointOnShape = liloPointOnShape;
                        bool flag2 = false;
                        if (!closeShapeTool_1.IsPointInside(curveTool.CurveParam.CenterPoint))
                        {
                            num11 += 180.0;
                            flag2 = true;
                        }
                        double num12 = curveTool.CurveParam.Radius * 2.0;
                        if (!bool_2 && num12.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                        {
                            num2 = num12 / 4.0;
                            num3 = 0.79 * num12;
                            leadPoint_1.LeadInLength = num3;
                        }
                        bool flag3 = true;
                        while (true)
                        {
                            if (num3 != 0.0)
                            {
                                double num13 = num11;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num3, num13, bool_0: true);
                                leadPoint_1.LeadInLength = num3;
                                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                            }
                            else
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            if (closeShapeTool_1.IsLeadPointValid(leadPoint_1.LeadInPoint, leadPoint_1.IsOuterLead) || !flag3)
                            {
                                break;
                            }
                            num11 += 180.0;
                            flag3 = false;
                        }
                        if (double_2 == 0.0)
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        else
                        {
                            double num14 = num11 - 45.0;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num14, bool_0: true);
                            leadPoint_1.LeadOutLength = double_2;
                            leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                        }
                        bool flag4;
                        flag4 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                        if (!flag4)
                        {
                            flag4 = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag4)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                            {
                                flag4 = true;
                            }
                            else
                            {
                                flag4 = false;
                                bool_1 = true;
                            }
                        }
                        if (!flag4 && int_0 != list_0.Count - 1)
                        {
                            break;
                        }
                        if (flag2)
                        {
                            num11 -= 180.0;
                        }
                        if (flag4)
                        {
                            num11 = curveTool.CurveParam.GetCurveBisectorAngle();
                            if (!unitPoint_0.IsEmpty)
                            {
                                num11 = LineHelper.LineAngle(curveTool.CurveParam.CenterPoint, unitPoint_0);
                            }
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.RemoveAt(int_0);
                            CurveParameter curveParameter3 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num11, curveTool.CurveParam.EndAngle);
                            curveParameter3.Direction = curveTool.CurveParam.Direction;
                            curveParameter3.IsGenerated = curveTool.CurveParam.IsGenerated;
                            curveParameter3.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                            curveParameter3.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                            curveParameter3.IsLastCut = curveTool.CurveParam.IsLastCut;
                            curveParameter3.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                            CurveParameter curveParameter4 = curveParameter3;
                            double num15 = 0.0;
                            if (curveParameter4.Bevel != null)
                            {
                                num15 = curveParameter4.Bevel.CAxisEndAngle - curveParameter4.SweepAngle;
                                curveParameter4.Bevel.CAxisStartAngle = num15;
                            }
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4));
                            CurveParameter curveParameter5 = new(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, num11);
                            curveParameter5.Direction = curveTool.CurveParam.Direction;
                            curveParameter5.IsGenerated = curveTool.CurveParam.IsGenerated;
                            curveParameter5.IsConvertedToNormal = curveTool.CurveParam.IsConvertedToNormal;
                            curveParameter5.Bevel = BevelShapeHelper.CloneBevelParameters(curveTool.CurveParam.Bevel);
                            curveParameter5.IsLastCut = curveTool.CurveParam.IsLastCut;
                            curveParameter5.CutEdgeNotCutEdgeInfo = curveTool.CurveParam.CutEdgeNotCutEdgeInfo.Clone();
                            CurveParameter curveParameter6 = curveParameter5;
                            if (curveParameter6.Bevel != null)
                            {
                                curveParameter6.Bevel.CAxisEndAngle = num15;
                            }
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Insert(int_0, ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter6));
                            List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(int_0 + 1).ToList();
                            list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(int_0 + 1));
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list);
                            leadPoint_1.DrawObjects.Clear();
                            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                            if (!(flag4 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, bevelCuttingType_0, bool_2: false, bool_3: false, bool_4: false)))
                            {
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_0);
                                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_0);
                                return flag4;
                            }
                            smethod_74(leadPoint_1, configuration_0);
                        }
                        return flag4;
                    }
                case CommonEnums.eShape.Ellipse:
                    {
                        EllipseTool ellipseTool = drawObject as EllipseTool;
                        List<IDrawObject> list3 = new();
                        list3 = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool);
                        list3 = ShapeHelper.ArrangeShapesInContinuousOrder(list3, CommonEnums.eArc3PDirection.kCCW);
                        double num18 = (ellipseTool.EllipseParam.XRadius > ellipseTool.EllipseParam.YRadius) ? ellipseTool.EllipseParam.XRadius : ellipseTool.EllipseParam.YRadius;
                        num18 += CommonConstants.MMScan;
                        for (int j = -45; j < 360; j += 45)
                        {
                            if (j == -45)
                            {
                                j = 315;
                            }
                            IDrawObject ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list3, num18, ellipseTool.EllipseParam.CenterPoint, j);
                            if (ellipsePolyLineAtAngle == null)
                            {
                                continue;
                            }
                            IDrawObject idrawObject_ = ellipsePolyLineAtAngle;
                            int num19 = list3.IndexOf(ellipsePolyLineAtAngle);
                            if (num19 != -1)
                            {
                                num19 = (num19 == 0) ? (list3.Count - 1) : (num19 - 1);
                                idrawObject_ = list3[num19];
                            }
                            leadPoint_1.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                            ShapeHelper.GetShapeAngle(idrawObject_);
                            if (num3 == 0.0)
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                int num20 = j;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num3, num20, bool_0: true);
                                leadPoint_1.LeadInLength = num3;
                                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                            }
                            if (double_2 == 0.0)
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num21 = j - 45.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num21, bool_0: true);
                                leadPoint_1.LeadOutLength = double_2;
                                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                            }
                            bool flag6;
                            flag6 = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                            if (!flag6)
                            {
                                flag6 = false;
                                bool_1 = true;
                            }
                            if (bool_0 && flag6)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                                {
                                    flag6 = true;
                                }
                                else
                                {
                                    flag6 = false;
                                    bool_1 = true;
                                }
                            }
                            if (!flag6)
                            {
                                continue;
                            }
                            List<IDrawObject> list4 = new();
                            int num22 = list3.IndexOf(ellipsePolyLineAtAngle);
                            list4.Add(ellipsePolyLineAtAngle);
                            if (num22 != list3.Count - 1)
                            {
                                list4.AddRange(list3.Skip(num22 + 1));
                            }
                            if (num22 > 0)
                            {
                                list4.AddRange(list3.Take(num22));
                            }
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list4);
                            leadPoint_1.DrawObjects.Clear();
                            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                            if (!(flag6 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, bevelCuttingType_0, bool_2: false, bool_3: false, bool_4: false)))
                            {
                                if (j == 315)
                                {
                                    j = -45;
                                }
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                                continue;
                            }
                            smethod_74(leadPoint_1, configuration_0);
                            if (j == 315)
                            {
                            }
                            return flag6;
                        }
                        break;
                    }
                case CommonEnums.eShape.Circle:
                    {
                        CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                        double num4 = circleParameter.Radius * 2.0;
                        if (!bool_2)
                        {
                            if (num4.LessOrEqualsInPrecision4(25.0 * CommonConstants.MMScan))
                            {
                                num2 = num4 / 4.0;
                                num3 = 0.79 * num4;
                                leadPoint_1.LeadInLength = num3;
                            }
                            if (configuration_0.IsLaserMachine && num4 <= 3.0 * CommonConstants.MMScan)
                            {
                                num2 = circleParameter.Radius / 2.0;
                                num3 = Math.PI * 2.0 * num2 / 2.0;
                            }
                        }
                        double num5 = -45.0;
                        int num6 = 45;
                        int num7 = 8;
                        if (!unitPoint_0.IsEmpty)
                        {
                            num7 = 1;
                            num5 = LineHelper.LineAngle(circleParameter.CenterPoint, unitPoint_0);
                        }
                        for (int i = 0; i < num7; i++)
                        {
                            if (num5 == -45.0)
                            {
                                num5 = 315.0;
                            }
                            leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleParameter.CenterPoint, circleParameter.Radius, num5, bool_0: true);
                            if (num3 == 0.0)
                            {
                                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num8 = num5 + 180.0;
                                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num3, num8, bool_0: true);
                                leadPoint_1.LeadInLength = num3;
                                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                            }
                            if (double_2 == 0.0)
                            {
                                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                            }
                            else
                            {
                                double num9 = num5 + 180.0 - 45.0;
                                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_2, num9, bool_0: true);
                                leadPoint_1.LeadOutLength = double_2;
                                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                            }
                            bool flag;
                            flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_1, ref leadPoint_1, bool_0: true);
                            if (!flag)
                            {
                                flag = false;
                                bool_1 = true;
                            }
                            if (bool_0 && flag)
                            {
                                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_1))
                                {
                                    flag = true;
                                }
                                else
                                {
                                    flag = false;
                                    bool_1 = true;
                                }
                            }
                            if (!flag && num5 != 315.0)
                            {
                                continue;
                            }
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                            double num10 = (num5 + 180.0) % 360.0;
                            CurveParameter curveParameter = new(circleParameter.CenterPoint, circleParameter.Radius, num5, num10);
                            curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
                            curveParameter.IsGenerated = circleParameter.IsGenerated;
                            curveParameter.IsConvertedToNormal = circleParameter.IsConvertedToNormal;
                            curveParameter.Bevel = circleParameter.Bevel;
                            curveParameter.IsLastCut = circleParameter.IsLastCut;
                            curveParameter.CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone();
                            CurveParameter shapeParam = curveParameter;
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
                            CurveParameter curveParameter2 = new(circleParameter.CenterPoint, circleParameter.Radius, num10, num5);
                            curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
                            curveParameter2.IsGenerated = circleParameter.IsGenerated;
                            curveParameter2.IsConvertedToNormal = circleParameter.IsConvertedToNormal;
                            curveParameter2.Bevel = circleParameter.Bevel;
                            curveParameter2.IsLastCut = circleParameter.IsLastCut;
                            curveParameter2.CutEdgeNotCutEdgeInfo = circleParameter.CutEdgeNotCutEdgeInfo.Clone();
                            CurveParameter shapeParam2 = curveParameter2;
                            closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                            leadPoint_1.DrawObjects.Clear();
                            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                            if (flag)
                            {
                                if (!(flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, bevelCuttingType_0, bool_2: false, bool_3: false, bool_4: false)))
                                {
                                    if (num5 == 315.0)
                                    {
                                        num5 = -45.0;
                                    }
                                    num5 += num6;
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                                    continue;
                                }
                                smethod_74(leadPoint_1, configuration_0);
                            }
                            if (num5 == 315.0)
                            {
                                num5 = -45.0;
                            }
                            num5 += num6;
                            return flag;
                        }
                        break;
                    }
            }
            return false;
        }

        public static bool GetBevelInnerCloseShapeLeadPointUsingFormulas(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, int int_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_1, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            IDrawObject idrawObject_ = list_0.FirstOrDefault((IDrawObject drawObject9) => !drawObject9.ShapeParam.IsGeneratedObject() && drawObject9.ShapeParam.Bevel != null);
            mExtraOffsetDistance = GetExtraOffsetDistance(idrawObject_, bevelCuttingType_0);
            int previousIndex = ShapeHelper.GetPreviousIndex(int_0, list_0.Count);
            int nextIndex = ShapeHelper.GetNextIndex(int_0, list_0.Count);
            IDrawObject drawObject = list_0[previousIndex];
            IDrawObject drawObject2 = list_0[int_0];
            IDrawObject drawObject3 = list_0[nextIndex];
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            bool flag = false;
            bool flag2 = false;
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
            if (drawObject2.ObjectType != CommonEnums.eShape.Circle)
            {
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = drawObject.ShapeParam as CurveParameter;
                            if (startPoint.IsConnected(curveParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter = drawObject.ShapeParam as LineParameter;
                            if (startPoint.IsConnected(lineParameter.EndPoint, connectionTolerance))
                            {
                                flag = true;
                            }
                            break;
                        }
                }
                if (!flag)
                {
                    IDrawObject drawObject4 = drawObject2;
                    drawObject2 = drawObject3;
                    drawObject = drawObject4;
                    startPoint = ShapeHelper.GetStartPoint(drawObject2);
                }
            }
            switch (drawObject2.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    switch (drawObject.ObjectType)
                    {
                        case CommonEnums.eShape.Curve:
                            {
                                bool flag4 = true;
                                if (drawObject2.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject7 = smethod_40(drawObject2, list_0);
                                    if (drawObject7.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = smethod_60(drawObject7 as LineTool, drawObject as CurveTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject8 = smethod_39(drawObject, list_0);
                                    if (drawObject8.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = smethod_62(drawObject2 as CurveTool, drawObject8 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = smethod_64(drawObject2 as CurveTool, drawObject as CurveTool, startPoint, closeShapeTool_0, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
                                }
                                break;
                            }
                        case CommonEnums.eShape.Line:
                            {
                                bool flag4 = true;
                                if (drawObject2.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject6 = smethod_40(drawObject2, list_0);
                                    if (drawObject6.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = smethod_58(drawObject6 as LineTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                    if (drawObject6.ObjectType == CommonEnums.eShape.Curve)
                                    {
                                        flag4 = false;
                                        if (!(flag2 = smethod_62(drawObject6 as CurveTool, drawObject as LineTool, drawObject2 as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag4 = true;
                                        }
                                    }
                                }
                                if (flag4)
                                {
                                    flag2 = smethod_62(drawObject2 as CurveTool, drawObject as LineTool, null, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                                }
                                break;
                            }
                    }
                    break;
                case CommonEnums.eShape.Line:
                    switch (drawObject.ObjectType)
                    {
                        case CommonEnums.eShape.Curve:
                            {
                                bool flag3 = true;
                                if (drawObject.ShapeParam.IsGeneratedObject())
                                {
                                    IDrawObject drawObject5 = smethod_39(drawObject, list_0);
                                    if (drawObject5.ObjectType == CommonEnums.eShape.Line)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = smethod_58(drawObject2 as LineTool, drawObject5 as LineTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                    if (drawObject5.ObjectType == CommonEnums.eShape.Curve)
                                    {
                                        flag3 = false;
                                        if (!(flag2 = smethod_60(drawObject2 as LineTool, drawObject5 as CurveTool, drawObject as CurveTool, UnitPoint.Empty, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: true, ref bool_0, ref bool_1)))
                                        {
                                            flag3 = true;
                                        }
                                    }
                                }
                                if (flag3)
                                {
                                    flag2 = smethod_60(drawObject2 as LineTool, drawObject as CurveTool, null, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                                }
                                break;
                            }
                        case CommonEnums.eShape.Line:
                            flag2 = smethod_58(drawObject2 as LineTool, drawObject as LineTool, null, startPoint, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, list_0.Count, ref leadPoint_1, bool_0: false, ref bool_0, ref bool_1);
                            break;
                    }
                    break;
                case CommonEnums.eShape.Circle:
                    flag2 = smethod_66(drawObject2 as CircleTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
                    break;
                case CommonEnums.eShape.Ellipse:
                    flag2 = smethod_68(drawObject2 as EllipseTool, closeShapeTool_0, closeShapeTool_1, list_1, configuration_0, ref leadPoint_1, ref bool_0, ref bool_1);
                    break;
            }
            if (flag2 && drawObject2.ObjectType != CommonEnums.eShape.Circle)
            {
                int num = -1;
                num = (!closeShapeTool_1.CloseShapeParam.DrawingObjects.Contains(drawObject2)) ? closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject3) : closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(drawObject2);
                List<IDrawObject> list = closeShapeTool_1.CloseShapeParam.DrawingObjects.Skip(num).ToList();
                list.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects.Take(num));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(list);
                if (!(flag2 = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, bevelCuttingType_0, bool_2: false, bool_3: false, bool_4: false)))
                {
                    smethod_78(list_0);
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list_0);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_0);
                    return flag2;
                }
            }
            if (flag2)
            {
                smethod_74(leadPoint_1, configuration_0);
            }
            return flag2;
        }

        private static bool smethod_58(LineTool lineTool_0, LineTool lineTool_1, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double num2;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (smethod_38(leadPoint_1, mOldLeadPoint))
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.LineLine, Class208.smethod_1(configuration_0, bool_0: false), mExtraOffsetDistance, lineTool_0, lineTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num3;
                double num4;
                LineTool lineTool = lineTool_1.Clone() as LineTool;
                LineTool lineTool2 = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num5 = num3 + 90.0;
                double num6 = num4 + 180.0 + 90.0 - 45.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_59(LineTool lineTool_0, LineTool lineTool_1, CurveTool curveTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double num2;
            leadPoint_1.LeadInRadius = 0.0;
            leadPoint_1.LeadOutRadius = 0.0;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                if (CommonCutGuideHelper.CheckLinesAreParallelBasedOnGapDifference(lineTool_1, lineTool_0))
                {
                    return false;
                }
                unitPoint_0 = LineHelper.FindApparentIntersectPoint(lineTool_1, lineTool_0, bool_0: true, bool_1: true);
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (smethod_38(leadPoint_1, mOldLeadPoint))
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.LineLine, Class208.smethod_1(configuration_0, bool_0: false), mExtraOffsetDistance, lineTool_0, lineTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num3;
                double num4;
                LineTool lineTool = lineTool_1.Clone() as LineTool;
                LineTool lineTool2 = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_1.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_1.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.EndPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                        lineTool2.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool2.LineParam.StartPoint);
                }
                double num5 = num3 + 90.0;
                double num6 = num4 + 180.0 + 90.0 - 45.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool_0: true);
                leadPoint_1.LeadOutLength = num2;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_0);
                    double curveBisectorAngle = curveTool_0.CurveParam.GetCurveBisectorAngle();
                    if (smethod_41(ref closeShapeTool_1, ref curveTool_0, ref leadPoint_1, int_1, int_0, curveBisectorAngle))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_60(LineTool lineTool_0, CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double leadInRadius = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = num2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                double double_ = Class208.smethod_1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.LineArc, double_, mExtraOffsetDistance, lineTool_0, curveTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadOut.Radius;
                    num3 = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        GetExtraOffsetDistance(curveTool_0, transitType);
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        num2 = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                        num3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
                    }
                    else if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Line)
                    {
                        _ = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                    }
                }
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                double num4;
                double num5;
                lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num4 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                num5 = num4 + 90.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                if (num3 != 0.0 && num2 != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
                    double num6 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                    double num7 = num6;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num3, num7, bool_0: true);
                    leadPoint_1.LeadOutLength = num3;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
                    if (smethod_42(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_61(LineTool lineTool_0, CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double num;
            double num2 = 0.0;
            double leadInRadius = 0.0;
            double leadOutRadius = 0.0;
            double num3;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: false) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                double num4 = Class208.smethod_1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.LineArc, num4, mExtraOffsetDistance, lineTool_0, curveTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Length;
                    leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                    num3 = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        num2 = num4 + extraOffsetDistance;
                    }
                }
                else
                {
                    num = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                        ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
                    }
                    else if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Line)
                    {
                        num2 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                    }
                    num3 = num2;
                }
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                double num5;
                double num6;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                num6 = num5 + 90.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadInPoint);
                if (num3 == 0.0)
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: false);
                    double num7 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                    double num8 = num7;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num3, num8, bool_0: true);
                    leadPoint_1.LeadOutLength = num3;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
                    if (smethod_42(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_62(CurveTool curveTool_0, LineTool lineTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, int int_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double leadInLength = 0.0;
            double num;
            double num2 = 0.0;
            double num3 = 0.0;
            double leadOutRadius = 0.0;
            leadPoint_1.LeadInRadius = num2;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                double num4 = Class208.smethod_1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.ArcLine, num4, mExtraOffsetDistance, curveTool_0, lineTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num3 = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadIn.Radius;
                    num = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = 2.0 * num4 + extraOffsetDistance;
                    }
                }
                else
                {
                    if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        num3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                        num2 = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                    }
                    else
                    {
                        leadInLength = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    }
                    num = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num5;
                double num6;
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num3 != 0.0 && num2 != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
                    double num7 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                    double num8 = num7;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num8, bool_0: true);
                    leadPoint_1.LeadInLength = leadInLength;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                num6 = num5 + 90.0 + 45.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool_0: true);
                leadPoint_1.LeadOutLength = num;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
                if (flag && bool_0)
                {
                    int int_1 = closeShapeTool_1.CloseShapeParam.DrawingObjects.IndexOf(curveTool_1);
                    if (smethod_42(ref closeShapeTool_1, ref leadPoint_1, int_1, int_0))
                    {
                        flag = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_63(CurveTool curveTool_0, LineTool lineTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2)
        {
            double leadInLength = 0.0;
            double num;
            double num2 = 0.0;
            double num3 = 0.0;
            double leadOutRadius = 0.0;
            leadPoint_1.LeadInRadius = num2;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                double num4 = Class208.smethod_1(configuration_0, bool_0: false);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (flag2)
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.ArcLine, num4, mExtraOffsetDistance, curveTool_0, lineTool_0, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num3 = leadFormulaOutput.LeadIn.Length;
                    num2 = leadFormulaOutput.LeadIn.Radius;
                    num = leadFormulaOutput.LeadOut.Length;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = 2.0 * num4 + extraOffsetDistance;
                    }
                }
                else
                {
                    if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        num3 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                        num2 = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                    }
                    else
                    {
                        leadInLength = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    }
                    num = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                }
                double num5;
                double num6;
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num3 != 0.0 && num2 != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
                    double num7 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                    double num8 = num7;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num8, bool_0: true);
                    leadPoint_1.LeadInLength = leadInLength;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                num6 = num5 + 90.0 + 45.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool_0: true);
                leadPoint_1.LeadOutLength = num;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_64(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double num4 = 0.0;
            leadPoint_1.LeadInRadius = num;
            leadPoint_1.LeadOutRadius = num3;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (smethod_38(leadPoint_1, mOldLeadPoint))
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.ArcArc, Class208.smethod_1(configuration_0, bool_0: false), mExtraOffsetDistance, curveTool_0, curveTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Radius;
                    num2 = leadFormulaOutput.LeadIn.Length;
                    num3 = leadFormulaOutput.LeadOut.Radius;
                    num4 = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        num = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                        num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                    }
                    else if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Line)
                    {
                        num2 = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    }
                    if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        num3 = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                        num4 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
                    }
                    else if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Line)
                    {
                        num4 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                    }
                }
                if (num2 != 0.0 && num != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_0, bool_0: true);
                    double num5 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0;
                    double num6 = num5;
                    leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool_0: true);
                    leadPoint_1.LeadInLength = num2;
                    leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                if (num4 != 0.0 && num3 != 0.0)
                {
                    LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: false);
                    double num7 = lineSegmentFragmentFromCurve2.LineParam.Angle + 90.0 - 45.0;
                    double num8 = num7;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num8, bool_0: true);
                    leadPoint_1.LeadOutLength = num4;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_1 = true;
                }
                if (bool_0 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_1 = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_65(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double num = 0.0;
            double num2 = 0.0;
            double num3 = 0.0;
            double num4 = 0.0;
            leadPoint_1.LeadInRadius = num;
            leadPoint_1.LeadOutRadius = num3;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (unitPoint_0 != UnitPoint.Empty)
            {
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                if (smethod_38(leadPoint_1, mOldLeadPoint))
                {
                    LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.ArcArc, Class208.smethod_1(configuration_0, bool_0: false), mExtraOffsetDistance, curveTool_0, curveTool_1, bool_2: false, configuration_0.IsLaserMachine));
                    if (leadFormulaOutput == null)
                    {
                        return false;
                    }
                    num = leadFormulaOutput.LeadIn.Radius;
                    num2 = leadFormulaOutput.LeadIn.Length;
                    num3 = leadFormulaOutput.LeadOut.Radius;
                    num4 = leadFormulaOutput.LeadOut.Length;
                }
                else
                {
                    if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        num = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                        num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                    }
                    else if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Line)
                    {
                        num2 = (mOldLeadPoint.LeadInObject as LineTool).LineParam.Length;
                    }
                    if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Arc)
                    {
                        num3 = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                        num4 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
                    }
                    else if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Line)
                    {
                        num4 = (mOldLeadPoint.LeadOutObject as LineTool).LineParam.Length;
                    }
                }
                if (num2 != 0.0 && num != 0.0)
                {
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        LineTool lineSegmentFragmentFromCurve = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: false);
                        double num5 = lineSegmentFragmentFromCurve.LineParam.Angle + 90.0 - 45.0;
                        double num6 = num5;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num6, bool_0: true);
                        leadPoint_1.LeadOutLength = num4;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        LineTool lineSegmentFragmentFromCurve2 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: true);
                        double num7 = lineSegmentFragmentFromCurve2.LineParam.Angle + 90.0;
                        double num8 = num7;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num8, bool_0: true);
                        leadPoint_1.LeadOutLength = num4;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LeadOutPoint, leadPoint_1.LiloPointOnShape);
                    }
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                if (num4 != 0.0 && num3 != 0.0)
                {
                    if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                    {
                        LineTool lineSegmentFragmentFromCurve3 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: false);
                        double num9 = lineSegmentFragmentFromCurve3.LineParam.Angle + 90.0 - 45.0;
                        double num10 = num9;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num10, bool_0: true);
                        leadPoint_1.LeadOutLength = num4;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        LineTool lineSegmentFragmentFromCurve4 = ShapeHelper.GetLineSegmentFragmentFromCurve(curveTool_1, bool_0: false);
                        double num11 = lineSegmentFragmentFromCurve4.LineParam.Angle + 45.0;
                        double num12 = num11;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num4, num12, bool_0: true);
                        leadPoint_1.LeadOutLength = num4;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LeadOutPoint, leadPoint_1.LiloPointOnShape);
                    }
                }
                else
                {
                    leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                if (!flag)
                {
                    flag = false;
                    bool_1 = true;
                }
                if (bool_0 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_1 = true;
                    }
                }
            }
            return flag;
        }

        private static bool smethod_66(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double num2 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double double_ = Class208.smethod_1(configuration_0, bool_0: false);
            if (flag2)
            {
                LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.Circle, double_, mExtraOffsetDistance, circleTool_0, null, bool_2: false, configuration_0.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                num = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                num2 = leadFormulaOutput.LeadOut.Length;
                CircleParameter circleParameter = (CircleParameter)circleTool_0.ShapeParam;
                double num3 = circleParameter.Radius * 2.0;
                if (configuration_0.IsLaserMachine && num3 <= 3.0 * CommonConstants.MMScan)
                {
                    leadInRadius = circleParameter.Radius / 2.0;
                    num = Math.PI * 2.0 * leadInRadius / 2.0;
                }
                if (configuration_0.IsLaserMachine)
                {
                    smethod_71(ref num2);
                    smethod_70(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                num = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
            }
            int num4 = -45;
            int num5 = 45;
            int num6 = 8;
            int num7 = 0;
            while (true)
            {
                if (num7 < num6)
                {
                    if (num4 == -45)
                    {
                        num4 = 315;
                    }
                    leadPoint_1.LiloPointOnShape = CircleHelper.PointOnCircle(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, bool_0: true);
                    if (num != 0.0 && leadInRadius != 0.0)
                    {
                        int num8 = num4 + 180;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num8, bool_0: true);
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    if (num2 != 0.0 && leadOutRadius != 0.0)
                    {
                        double num9 = num4 + 180 - 45.0;
                        leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num9, bool_0: true);
                        leadPoint_1.LeadOutLength = num2;
                        leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                    }
                    else
                    {
                        leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                        leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                    }
                    flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                    if (!flag)
                    {
                        flag = false;
                        bool_1 = true;
                    }
                    if (bool_0 && flag)
                    {
                        if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                        {
                            flag = true;
                        }
                        else
                        {
                            flag = false;
                            bool_1 = true;
                        }
                    }
                    if (flag)
                    {
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                        double num10 = (num4 + 180.0) % 360.0;
                        CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num10);
                        curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
                        curveParameter.IsGenerated = circleTool_0.CircleParam.IsGenerated;
                        curveParameter.IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal;
                        curveParameter.Bevel = circleTool_0.CircleParam.Bevel;
                        curveParameter.IsLastCut = circleTool_0.CircleParam.IsLastCut;
                        curveParameter.CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone();
                        CurveParameter shapeParam = curveParameter;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
                        CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num10, num4);
                        curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
                        curveParameter2.IsGenerated = circleTool_0.CircleParam.IsGenerated;
                        curveParameter2.IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal;
                        curveParameter2.Bevel = circleTool_0.CircleParam.Bevel;
                        curveParameter2.IsLastCut = circleTool_0.CircleParam.IsLastCut;
                        curveParameter2.CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone();
                        CurveParameter shapeParam2 = curveParameter2;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                        leadPoint_1.DrawObjects.Clear();
                        leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                        if (flag = CAxisHelper.CalculateCAxisForLeadPoint(leadPoint_1, leadPoint_1.Type, bool_2: false, bool_3: false, bool_4: false))
                        {
                            break;
                        }
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                        num4 += num5;
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                    }
                    else
                    {
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                        num4 += num5;
                    }
                    num7++;
                    continue;
                }
                return flag;
            }
            smethod_74(leadPoint_1, configuration_0);
            return true;
        }

        private static bool smethod_67(CircleTool circleTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double num2 = 0.0;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double double_ = Class208.smethod_1(configuration_0, bool_0: false);
            if (flag2)
            {
                LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.Circle, double_, mExtraOffsetDistance, circleTool_0, null, bool_2: false, configuration_0.IsLaserMachine));
                if (leadFormulaOutput == null)
                {
                    return false;
                }
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                num = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                num2 = leadFormulaOutput.LeadOut.Length;
                CircleParameter circleParameter = (CircleParameter)circleTool_0.ShapeParam;
                double num3 = circleParameter.Radius * 2.0;
                if (configuration_0.IsLaserMachine && num3 <= 3.0 * CommonConstants.MMScan)
                {
                    leadInRadius = circleParameter.Radius / 2.0;
                    num = Math.PI * 2.0 * leadInRadius / 2.0;
                }
                if (configuration_0.IsLaserMachine)
                {
                    smethod_71(ref num2);
                    smethod_70(leadPoint_1);
                }
            }
            else
            {
                leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                num = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
            }
            double num4;
            num4 = LineHelper.LineAngle(circleTool_0.CircleParam.CenterPoint, leadPoint_1.LiloPointOnShape);
            if (num != 0.0 && leadInRadius != 0.0)
            {
                double num5 = num4 + 180.0;
                leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num5, bool_0: true);
                leadPoint_1.LeadInLength = num;
                leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
            }
            else
            {
                leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            if (num2 != 0.0 && leadOutRadius != 0.0)
            {
                if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                {
                    double num6 = num4 + 180.0 - 45.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num6, bool_0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                }
                else
                {
                    double num7 = num4 - 180.0 + 45.0;
                    leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool_0: true);
                    leadPoint_1.LeadOutLength = num2;
                    leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LeadOutPoint, leadPoint_1.LiloPointOnShape);
                }
            }
            else
            {
                leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
            }
            flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
            if (!flag)
            {
                flag = false;
                bool_1 = true;
            }
            if (bool_0 && flag)
            {
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                {
                    flag = true;
                }
                else
                {
                    flag = false;
                    bool_1 = true;
                }
            }
            if (flag)
            {
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
                double num8 = (num4 + 180.0) % 360.0;
                CurveParameter curveParameter = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num4, num8);
                curveParameter.Direction = CommonEnums.eArc3PDirection.kCCW;
                curveParameter.IsGenerated = circleTool_0.CircleParam.IsGenerated;
                curveParameter.IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal;
                curveParameter.Bevel = circleTool_0.CircleParam.Bevel;
                curveParameter.IsLastCut = circleTool_0.CircleParam.IsLastCut;
                curveParameter.CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone();
                CurveParameter shapeParam = curveParameter;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam));
                CurveParameter curveParameter2 = new(circleTool_0.CircleParam.CenterPoint, circleTool_0.CircleParam.Radius, num8, num4);
                curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
                curveParameter2.IsGenerated = circleTool_0.CircleParam.IsGenerated;
                curveParameter2.IsConvertedToNormal = circleTool_0.CircleParam.IsConvertedToNormal;
                curveParameter2.Bevel = circleTool_0.CircleParam.Bevel;
                curveParameter2.IsLastCut = circleTool_0.CircleParam.IsLastCut;
                curveParameter2.CutEdgeNotCutEdgeInfo = circleTool_0.CircleParam.CutEdgeNotCutEdgeInfo.Clone();
                CurveParameter shapeParam2 = curveParameter2;
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Add(ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam2));
                leadPoint_1.DrawObjects.Clear();
                leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
                return flag;
            }
            return flag;
        }

        private static bool smethod_68(EllipseTool ellipseTool_0, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, ref bool bool_0, ref bool bool_1)
        {
            double leadInRadius = 0.0;
            double num;
            double leadOutRadius = 0.0;
            double num2;
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = leadOutRadius;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = false;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
            double double_ = Class208.smethod_1(configuration_0, bool_0: false);
            if (flag2)
            {
                LeadFormulaOutput leadFormulaOutput = Class208.smethod_5(new Class209(CommonEnums.LeadFormulaType.Ellipse, double_, mExtraOffsetDistance, ellipseTool_0, null, bool_2: false, configuration_0.IsLaserMachine));
                leadInRadius = leadFormulaOutput.LeadIn.Radius;
                num = leadFormulaOutput.LeadIn.Length;
                leadOutRadius = leadFormulaOutput.LeadOut.Radius;
                num2 = leadFormulaOutput.LeadOut.Length;
            }
            else
            {
                leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                num = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                leadOutRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                num2 = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
            }
            List<IDrawObject> list = new();
            list = EllipseHelper.ConvertEllipseToPolyLines(ellipseTool_0);
            list = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.eArc3PDirection.kCW);
            double num3 = (ellipseTool_0.EllipseParam.XRadius > ellipseTool_0.EllipseParam.YRadius) ? ellipseTool_0.EllipseParam.XRadius : ellipseTool_0.EllipseParam.YRadius;
            num3 += CommonConstants.MMScan;
            int num4 = -45;
            IDrawObject ellipsePolyLineAtAngle;
            while (true)
            {
                if (num4 < 360)
                {
                    if (num4 == -45)
                    {
                        num4 = 315;
                    }
                    ellipsePolyLineAtAngle = EllipseHelper.GetEllipsePolyLineAtAngle(list, num3, ellipseTool_0.EllipseParam.CenterPoint, num4);
                    if (ellipsePolyLineAtAngle != null)
                    {
                        IDrawObject drawObject = ellipsePolyLineAtAngle;
                        int num5 = list.IndexOf(ellipsePolyLineAtAngle);
                        if (num5 != -1)
                        {
                            num5 = (num5 == 0) ? (list.Count - 1) : (num5 - 1);
                            drawObject = list[num5];
                        }
                        leadPoint_1.LiloPointOnShape = (ellipsePolyLineAtAngle as LineTool).LineParam.StartPoint;
                        UnitPoint unitPoint_ = drawObject.ShapeParam.Points[0];
                        UnitPoint unitPoint_2 = drawObject.ShapeParam.Points[1];
                        LineHelper.LineAngle(unitPoint_, unitPoint_2);
                        if (num != 0.0 && leadInRadius != 0.0)
                        {
                            int num6 = num4 + 180;
                            leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num, num6, bool_0: true);
                            leadPoint_1.LeadInLength = num;
                            leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                        }
                        else
                        {
                            leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        if (leadOutRadius != 0.0 && num2 != 0.0)
                        {
                            double num7 = num4 + 180 - 45.0;
                            leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, num2, num7, bool_0: true);
                            leadPoint_1.LeadOutLength = num2;
                            leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                        }
                        else
                        {
                            leadPoint_1.LeadOutPoint = leadPoint_1.LiloPointOnShape;
                            leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LiloPointOnShape;
                        }
                        flag = !bool_0 || LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool_0, ref leadPoint_1, bool_0: true);
                        if (!flag)
                        {
                            flag = false;
                            bool_1 = true;
                        }
                        if (bool_0 && flag)
                        {
                            if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_1, list_0))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                                bool_1 = true;
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                        if (num4 == 315)
                        {
                            num4 = -45;
                        }
                    }
                    num4 += 45;
                    continue;
                }
                return flag;
            }
            List<IDrawObject> list2 = new();
            int num8 = list.IndexOf(ellipsePolyLineAtAngle);
            list2.Add(ellipsePolyLineAtAngle);
            if (num8 != list.Count - 1)
            {
                list2.AddRange(list.Skip(num8 + 1));
            }
            if (num8 > 0)
            {
                list2.AddRange(list.Take(num8));
            }
            closeShapeTool_1.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_1.CloseShapeParam.DrawingObjects.AddRange(list2);
            leadPoint_1.DrawObjects.Clear();
            leadPoint_1.DrawObjects.AddRange(closeShapeTool_1.CloseShapeParam.DrawingObjects);
            smethod_74(leadPoint_1, configuration_0);
            return true;
        }

        internal static bool smethod_69(LeadPoint leadPoint_1)
        {
            IDrawObject drawObject = leadPoint_1.DrawObjects.First();
            if (drawObject == null)
            {
                return false;
            }
            IDrawObject drawObject2 = leadPoint_1.DrawObjects.Last();
            if (drawObject2 == null)
            {
                return false;
            }
            IDrawObject drawObject3 = LeadHelper.smethod_97(leadPoint_1, bool_2: true);
            if (drawObject3 == null)
            {
                return false;
            }
            IDrawObject drawObject4 = LeadHelper.smethod_97(leadPoint_1, bool_2: false);
            if (drawObject4 == null)
            {
                return false;
            }
            drawObject3.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject.ShapeParam.Bevel);
            if (drawObject3.ShapeParam.Bevel != null)
            {
                leadPoint_1.LeadInCAxisStartAngle = drawObject.ShapeParam.Bevel.CAxisStartAngle;
                leadPoint_1.LeadInCAxisEndAngle = drawObject.ShapeParam.Bevel.CAxisStartAngle;
            }
            drawObject4.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(drawObject2.ShapeParam.Bevel);
            if (drawObject4.ShapeParam.Bevel != null)
            {
                leadPoint_1.LeadOutCAxisStartAngle = drawObject2.ShapeParam.Bevel.CAxisEndAngle;
                leadPoint_1.LeadOutCAxisEndAngle = drawObject2.ShapeParam.Bevel.CAxisEndAngle;
            }
            return true;
        }

        internal static void smethod_70(LeadPoint leadPoint_1, double double_2 = 0.0, double double_3 = 0.0)
        {
            if (leadPoint_1 != null)
            {
                leadPoint_1.LeadOutRadius = double_2;
                leadPoint_1.LeadOutLength = double_3;
                leadPoint_1.LeadOutPoint = leadPoint_1.IsLiloPointOnShapeDifferent ? leadPoint_1.LoPointOnShape : leadPoint_1.LiloPointOnShape;
                leadPoint_1.LeadOutArcCenterPoint = leadPoint_1.LeadOutPoint;
            }
        }

        internal static void smethod_71(ref double double_2, double double_3 = 0.0)
        {
            double_2 = double_3;
        }

        internal static void smethod_72(ref double double_2, ref double double_3, double double_4 = 0.0)
        {
            double_2 = double_4;
            double_3 = double_4;
        }

        internal static void smethod_73(ref double double_2, ref double double_3, ref double double_4, double double_5 = 0.0)
        {
            double_2 = double_5;
            double_3 = double_5;
            double_4 = double_5;
        }

        private static void smethod_74(LeadPoint leadPoint_1, Configuration configuration_0)
        {
            if (LeadHelper.smethod_108(leadPoint_1))
            {
                if (configuration_0 == null)
                {
                    configuration_0 = Configuration.GetConfiguration();
                }
                LeadHelper.smethod_110(leadPoint_1, Class208.smethod_1(configuration_0, leadPoint_1.IsOuterLead), configuration_0.IsLaserMachine);
            }
        }

        private static void smethod_75(LineTool lineTool_0, LineTool lineTool_1)
        {
            class282_0 = new Class282();
            class282_0.Class283_0 = new Class283
            {
                IDrawObject_0 = lineTool_0,
                StartPoint = lineTool_0.LineParam.StartPoint,
                UnitPoint_0 = lineTool_0.LineParam.EndPoint
            };
            class282_0.Class283_1 = new Class283
            {
                IDrawObject_0 = lineTool_1,
                StartPoint = lineTool_1.LineParam.StartPoint,
                UnitPoint_0 = lineTool_1.LineParam.EndPoint
            };
        }

        private static void smethod_76(LineTool lineTool_0, CurveTool curveTool_0)
        {
            class282_0 = new Class282();
            class282_0.Class283_0 = new Class283
            {
                IDrawObject_0 = lineTool_0,
                StartPoint = lineTool_0.LineParam.StartPoint,
                UnitPoint_0 = lineTool_0.LineParam.EndPoint
            };
            class282_0.Class283_1 = new Class283
            {
                IDrawObject_0 = curveTool_0,
                StartPoint = curveTool_0.CurveParam.StartPoint,
                UnitPoint_0 = curveTool_0.CurveParam.EndPoint
            };
        }

        private static void smethod_77(CurveTool curveTool_0, LineTool lineTool_0)
        {
            class282_0 = new Class282();
            class282_0.Class283_0 = new Class283
            {
                IDrawObject_0 = curveTool_0,
                StartPoint = curveTool_0.CurveParam.StartPoint,
                UnitPoint_0 = curveTool_0.CurveParam.EndPoint
            };
            class282_0.Class283_1 = new Class283
            {
                IDrawObject_0 = lineTool_0,
                StartPoint = lineTool_0.LineParam.StartPoint,
                UnitPoint_0 = lineTool_0.LineParam.EndPoint
            };
        }

        private static void smethod_78(List<IDrawObject> list_0)
        {
            if (class282_0 != null && !list_0.IsNullOrEmpty())
            {
                smethod_79(class282_0.Class283_0);
                smethod_79(class282_0.Class283_1);
                smethod_81();
            }
        }

        private static void smethod_79(Class283 class283_0)
        {
            if (class283_0 != null)
            {
                if (class283_0.IDrawObject_0.ObjectType == CommonEnums.eShape.Line)
                {
                    LineParameter lineParameter = class283_0.IDrawObject_0.ShapeParam as LineParameter;
                    lineParameter.StartPoint = class283_0.StartPoint;
                    lineParameter.EndPoint = class283_0.UnitPoint_0;
                }
                else if (class283_0.IDrawObject_0.ObjectType == CommonEnums.eShape.Curve)
                {
                    CurveParameter curveParameter = class283_0.IDrawObject_0.ShapeParam as CurveParameter;
                    curveParameter.StartPoint = class283_0.StartPoint;
                    curveParameter.EndPoint = class283_0.UnitPoint_0;
                }
            }
        }

        private static void smethod_81()
        {
            class282_0 = null;
        }

        private static bool smethod_82(CurveTool curveTool_0, LineTool lineTool_0, UnitPoint unitPoint_0, CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_0, Configuration configuration_0, ref LeadPoint leadPoint_1, bool bool_0, ref bool bool_1, ref bool bool_2, bool bool_3)
        {
            double leadInLength = 0.0;
            double double_ = 0.0;
            double leadInRadius = 0.0;
            double num;
            double double_2 = 0.0;
            double double_3 = 0.0;
            if (bool_3)
            {
                leadInLength = configuration_0.AlternativeLeadSettings.OuterLeadInLength;
                double_ = configuration_0.AlternativeLeadSettings.OuterLeadOutLength;
                leadInRadius = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadInArcRadius : 0.0001;
                num = configuration_0.AlternativeLeadSettings.OuterLeadInArcLength;
                double_2 = LeadValidationHelper.HasLeadInOutLength(configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius) ? configuration_0.AlternativeLeadSettings.OuterLeadOutArcRadius : 0.0001;
                double_3 = configuration_0.AlternativeLeadSettings.OuterLeadOutArcLength;
            }
            leadPoint_1.LeadInRadius = leadInRadius;
            leadPoint_1.LeadOutRadius = double_2;
            bool flag = false;
            leadPoint_1.IsLeadInAsArcSelected = true;
            leadPoint_1.IsLeadOutAsArcSelected = false;
            if (bool_0)
            {
                UnitPoint unitPoint_1 = UnitPoint.Empty;
                UnitPoint unitPoint_2 = UnitPoint.Empty;
                if (IntersectionHelper.CurveLineIntersection(curveTool_0, lineTool_0, ref unitPoint_1, ref unitPoint_2, bool_0: true) == 0)
                {
                    return false;
                }
                unitPoint_0 = unitPoint_1;
            }
            if (unitPoint_0 != UnitPoint.Empty)
            {
                double num2 = Class208.smethod_1(configuration_0, bool_0: true);
                leadPoint_1.LiloPointOnShape = unitPoint_0;
                bool flag2 = smethod_38(leadPoint_1, mOldLeadPoint);
                bool flag3 = false;
                if (LeadPoint.IsSideAndBevelTransitionApplicable(curveTool_0))
                {
                    flag3 = true;
                }
                if (!bool_3 && flag2 && !leadPoint_1.IsModified)
                {
                    num = 2.0 * num2 + mExtraOffsetDistance;
                    leadInRadius = curveTool_0.CurveParam.Radius;
                    double_ = 1.5 * num2 + mExtraOffsetDistance;
                    if (flag3)
                    {
                        BevelCuttingType transitType = LeadPoint.GetTransitType(curveTool_0);
                        double extraOffsetDistance = GetExtraOffsetDistance(curveTool_0, transitType);
                        leadInLength = 2.0 * num2 + extraOffsetDistance;
                    }
                    if (configuration_0.IsLaserMachine)
                    {
                        smethod_73(ref double_, ref double_2, ref double_3);
                        smethod_70(leadPoint_1);
                    }
                }
                else
                {
                    if (mOldLeadPoint.LeadInObject.ObjectType == CommonEnums.eShape.Arc && leadPoint_1.IsLeadInAsArcSelected)
                    {
                        num = ArcHelper.GetArcLenght((mOldLeadPoint.LeadInObject as ArcTool).ArcParam);
                        leadInRadius = (mOldLeadPoint.LeadInObject as ArcTool).ArcParam.Radius;
                    }
                    else
                    {
                        num = 2.0 * num2 + mExtraOffsetDistance;
                        leadInRadius = curveTool_0.CurveParam.Radius;
                    }
                    if (mOldLeadPoint.LeadOutObject.ObjectType == CommonEnums.eShape.Arc && leadPoint_1.IsLeadOutAsArcSelected)
                    {
                        num = ArcHelper.GetArcLenght((mOldLeadPoint.LeadOutObject as ArcTool).ArcParam);
                        leadInRadius = (mOldLeadPoint.LeadOutObject as ArcTool).ArcParam.Radius;
                    }
                    else
                    {
                        double_ = double_ = 1.5 * num2 + mExtraOffsetDistance;
                    }
                }
                double num3;
                double num4;
                LineTool lineTool = lineTool_0.Clone() as LineTool;
                if (PointHelper.Distance(lineTool_0.LineParam.EndPoint, leadPoint_1.LiloPointOnShape) < PointHelper.Distance(lineTool_0.LineParam.StartPoint, leadPoint_1.LiloPointOnShape))
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.EndPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.StartPoint);
                }
                else
                {
                    if (bool_0)
                    {
                        lineTool.LineParam.StartPoint = leadPoint_1.LiloPointOnShape;
                    }
                    num3 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, lineTool.LineParam.EndPoint);
                }
                if (num != 0.0 && leadInRadius != 0.0)
                {
                    double num5;
                    num5 = LineHelper.LineAngle(curveTool_0.CurveParam.CenterPoint, leadPoint_1.LiloPointOnShape);
                    if (!ArcHelper.IsCurveCenterPointInsideShape(closeShapeTool_0, curveTool_0))
                    {
                        num5 = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, curveTool_0.CurveParam.CenterPoint);
                    }
                    if (flag3)
                    {
                        leadPoint_1.IsLeadInAsArcSelected = false;
                        double num6 = num5;
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, leadInLength, num6, bool_0: true);
                        leadPoint_1.LeadInLength = leadInLength;
                        leadPoint_1.LeadInAngle = LineHelper.LineAngle(leadPoint_1.LeadInPoint, leadPoint_1.LiloPointOnShape);
                    }
                    else
                    {
                        double num7 = num / (Math.PI * 2.0 * leadInRadius) * 360.0;
                        UnitPoint unitPoint = HitUtil.LineEndpoint(leadPoint_1.LiloPointOnShape, ConversionHelper.DegressToRadians(num5), leadInRadius, bool_0: false);
                        double leadInAngle = num5 - num7 + 180.0;
                        if (leadPoint_1.LeadCuttingDirection.ManualCuttingDirection == CommonEnums.eRotationDirection.CCW)
                        {
                            leadInAngle = Math.Abs(num5 + num7) + 180.0;
                        }
                        leadPoint_1.LeadInPoint = CircleHelper.PointOnCircle(unitPoint, leadInRadius, leadInAngle, bool_0: true);
                        leadPoint_1.LeadInArcCenterPoint = unitPoint;
                        leadPoint_1.LeadInLength = num;
                        leadPoint_1.LeadInRadius = leadInRadius;
                        leadPoint_1.LeadInAngle = leadInAngle;
                    }
                }
                else if (flag3)
                {
                    leadPoint_1.IsLeadInAsArcSelected = false;
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                else
                {
                    leadPoint_1.LeadInPoint = leadPoint_1.LiloPointOnShape;
                    leadPoint_1.LeadInArcCenterPoint = leadPoint_1.LiloPointOnShape;
                }
                num4 = num3 + 180.0;
                leadPoint_1.LeadOutPoint = CircleHelper.PointOnCircle(leadPoint_1.LiloPointOnShape, double_, num4, bool_0: true);
                leadPoint_1.LeadOutLength = double_;
                leadPoint_1.LeadOutAngle = LineHelper.LineAngle(leadPoint_1.LiloPointOnShape, leadPoint_1.LeadOutPoint);
                flag = !bool_1 || LeadValidationHelper.IsValidLeadInOutPointsForOuterCloseShape(closeShapeTool_0, leadInLength, double_, leadInRadius, double_2, ref leadPoint_1, num2);
                if (!flag)
                {
                    flag = false;
                    bool_2 = true;
                }
                if (bool_1 && flag)
                {
                    if (!LeadValidationHelper.CheckLeadPointCamShapeIntersectionV2(leadPoint_1, list_0))
                    {
                        flag = true;
                    }
                    else
                    {
                        flag = false;
                        bool_2 = true;
                    }
                }
            }
            return flag;
        }

        public static void GetLeadInOutObjectValuesFromOldLeadPoint(LeadPoint leadPoint_1, List<IDrawObject> list_0, ref double double_2, ref double double_3, ref double double_4, ref double double_5, ref double double_6, ref double double_7, ref double double_8, ref double double_9)
        {
            if (leadPoint_1.LeadInObject != null)
            {
                switch (leadPoint_1.LeadInObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter = leadPoint_1.LeadInObject.ShapeParam as LineParameter;
                            double_4 = lineParameter.Length;
                            IDrawObject drawObject = null;
                            for (int i = 0; i < list_0.Count; i++)
                            {
                                bool flag = false;
                                IDrawObject drawObject2 = list_0[i];
                                UnitPoint[] polylinePoints = drawObject2.GetPolylinePoints(isAllPoints: true);
                                for (int j = 0; j < polylinePoints.Length - 1; j++)
                                {
                                    if (LineHelper.IsFloatingPointInLine(polylinePoints[j], polylinePoints[j + 1], leadPoint_1.LiloPointOnShape, 3.0))
                                    {
                                        drawObject = drawObject2;
                                        flag = true;
                                        break;
                                    }
                                }
                                if (flag)
                                {
                                    break;
                                }
                            }
                            if (drawObject != null && drawObject.ObjectType == CommonEnums.eShape.Line)
                            {
                                double angle = (drawObject.ShapeParam as LineParameter).Angle;
                                double num = angle - lineParameter.Angle;
                                double_5 = num;
                            }
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter arcParameter = leadPoint_1.LeadInObject.ShapeParam as ArcParameter;
                            double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                            double_2 = arcParameter.Radius;
                            double_3 = arcLenght;
                            break;
                        }
                }
            }
            if (leadPoint_1.LeadOutObject == null)
            {
                return;
            }
            switch (leadPoint_1.LeadOutObject.ObjectType)
            {
                case CommonEnums.eShape.Line:
                    {
                        LineParameter lineParameter2 = leadPoint_1.LeadOutObject.ShapeParam as LineParameter;
                        double_8 = lineParameter2.Length;
                        IDrawObject drawObject3 = null;
                        for (int k = 0; k < list_0.Count; k++)
                        {
                            bool flag2 = false;
                            IDrawObject drawObject4 = list_0[k];
                            UnitPoint[] polylinePoints2 = drawObject4.GetPolylinePoints(isAllPoints: true);
                            for (int l = 0; l < polylinePoints2.Length - 1; l++)
                            {
                                if (LineHelper.IsFloatingPointInLine(polylinePoints2[l], polylinePoints2[l + 1], leadPoint_1.LiloPointOnShape, 3.0))
                                {
                                    drawObject3 = drawObject4;
                                    flag2 = true;
                                    break;
                                }
                            }
                            if (flag2)
                            {
                                break;
                            }
                        }
                        if (drawObject3 != null && drawObject3.ObjectType == CommonEnums.eShape.Line)
                        {
                            double angle2 = (drawObject3.ShapeParam as LineParameter).Angle;
                            double num2 = 0.0 - angle2 + lineParameter2.Angle;
                            double_9 = num2;
                        }
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    {
                        ArcParameter arcParameter2 = leadPoint_1.LeadOutObject.ShapeParam as ArcParameter;
                        double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                        double_6 = arcParameter2.Radius;
                        double_7 = arcLenght2;
                        break;
                    }
                case CommonEnums.eShape.Circle:
                    break;
            }
        }

        public static void GetLeadInOutLengthAndRadiusOnlyFromOldLeadPoint(LeadPoint leadPoint_1, ref double double_2, ref double double_3, ref double double_4, ref double double_5, ref double double_6, ref double double_7)
        {
            if (leadPoint_1.LeadInObject != null)
            {
                switch (leadPoint_1.LeadInObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter = leadPoint_1.LeadInObject.ShapeParam as LineParameter;
                            double_4 = lineParameter.Length;
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter arcParameter = leadPoint_1.LeadInObject.ShapeParam as ArcParameter;
                            double arcLenght = ArcHelper.GetArcLenght(arcParameter);
                            double_2 = arcParameter.Radius;
                            double_3 = arcLenght;
                            break;
                        }
                }
            }
            if (leadPoint_1.LeadOutObject != null)
            {
                switch (leadPoint_1.LeadOutObject.ObjectType)
                {
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter2 = leadPoint_1.LeadOutObject.ShapeParam as LineParameter;
                            double_7 = lineParameter2.Length;
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter arcParameter2 = leadPoint_1.LeadOutObject.ShapeParam as ArcParameter;
                            double arcLenght2 = ArcHelper.GetArcLenght(arcParameter2);
                            double_5 = arcParameter2.Radius;
                            double_6 = arcLenght2;
                            break;
                        }
                    case CommonEnums.eShape.Circle:
                        break;
                }
            }
        }

    }
}
