using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public static class CommonCutGuideHelper
    {
        private class Class777
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [field: CompilerGenerated]
            public string String_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
            }

            [field: CompilerGenerated]
            public double Double_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        [field: CompilerGenerated]
        private static CommonCutCombination? MCommonCutCombination
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static GuideTool? MGuideArrow
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static CommonCutCombination CommonCutCombination => Smethod13();

        public static void Reset()
        {
            MCommonCutCombination = null;
            MGuideArrow = null;
        }

        public static void Initialize(CommonCanvas wpfcommonCanvas0, List<CAMShapeTool> list0, UnitPoint unitPoint0)
        {
            if (list0 != null && list0.Count != 0)
            {
                Reset();
                CAMShapeTool cAMShapeTool = Smethod1(list0, unitPoint0);
                if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint0))
                {
                    CommonCutCombination commonCutCombination = new()
                    {
                        SelectedCamShape = cAMShapeTool
                    };
                    MCommonCutCombination = commonCutCombination;
                }
                else
                {
                    GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas0, CommonEnums.eShape.CommonCutGuide);
                }
            }
        }

        public static CommonCutCombination GetCommonCutGuide(CommonCanvas wpfcommonCanvas0, UnitPoint unitPoint0)
        {
            if (MCommonCutCombination != null && MCommonCutCombination.SelectedCamShape != null)
            {
                CAMShapeTool selectedCamShape = MCommonCutCombination.SelectedCamShape;
                SetArrowCursor(wpfcommonCanvas0);
                if ((selectedCamShape == null || !selectedCamShape.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint0)) && !IsMousePointInArrowRange(MGuideArrow, unitPoint0))
                {
                    GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas0, CommonEnums.eShape.CommonCutGuide);
                    return CommonCutCombination;
                }
                if (IsMousePointInArrowRange(MGuideArrow, unitPoint0) && GuideTool.IsExistOnCanvas(wpfcommonCanvas0, CommonEnums.eShape.CommonCutGuide))
                {
                    SetHandCursor(wpfcommonCanvas0);
                }
                Smethod2(wpfcommonCanvas0, selectedCamShape, unitPoint0);
                return CommonCutCombination;
            }
            return CommonCutCombination;
        }

        public static bool IsMousePointInArrowRange(GuideTool guideTool1, UnitPoint unitPoint0)
        {
            return guideTool1 != null && guideTool1.GuideParam.GuideObjects != null && guideTool1.GetRectangle().ContainsIn4Precision(unitPoint0.X, unitPoint0.Y);
        }

        public static void SetArrowCursor(CommonCanvas wpfcommonCanvas0)
        {
            wpfcommonCanvas0.DirectXCanvas?.SetCursor(CommonEnums.CursorType.DefaultArrow);
            wpfcommonCanvas0.DoInvalidate();
        }

        public static void SetHandCursor(CommonCanvas wpfcommonCanvas0)
        {
            wpfcommonCanvas0.DirectXCanvas?.SetCursor(CommonEnums.CursorType.Hand);
            wpfcommonCanvas0.DoInvalidate();
        }

        public static bool CheckLinesAreParallelBasedOnGapDifference(LineTool lineTool0, LineTool lineTool1)
        {
            ArgumentNullException.ThrowIfNull(lineTool0);
            ArgumentNullException.ThrowIfNull(lineTool1);
            if (!(lineTool0.LineParam.Angle.Round(1) % 180.0).EqualsInPrecision(lineTool1.LineParam.Angle.Round(1) % 180.0, 0.1))
            {
                return false;
            }
            if (lineTool0.LineParam.Angle % 180.0 == lineTool1.LineParam.Angle % 180.0)
            {
                return true;
            }
            LineTool lineTool = (LineTool)lineTool0.Clone();
            LineTool lineTool2 = (LineTool)lineTool1.Clone();
            if (lineTool.LineParam.Length > lineTool2.LineParam.Length)
            {
                (lineTool2, lineTool) = (lineTool, lineTool2);
            }
            int num = Smethod11(lineTool);
            int num2 = Smethod11(lineTool2);
            if (num != num2)
            {
                lineTool2.RotateShape(180.0, lineTool2.LineParam.StartPoint);
            }
            UnitPoint offSet = lineTool2.LineParam.StartPoint - lineTool.LineParam.StartPoint;
            lineTool.Move(offSet);
            UnitPoint unitPoint_ = lineTool2.LineParam.EndPoint;
            if (lineTool.LineParam.Length != lineTool2.LineParam.Length)
            {
                unitPoint_ = HitUtil.LineEndpointFloating(lineTool2.LineParam.StartPoint, ConversionHelper.DegressToRadians(lineTool2.LineParam.Angle), lineTool.LineParam.Length, bool0: false);
            }
            return PointHelper.Distance(unitPoint_, lineTool.LineParam.EndPoint) <= 0.001;
        }

        private static CAMShapeTool Smethod1(List<CAMShapeTool> list_0, UnitPoint unitPoint_0)
        {
            CAMShapeTool? result = null;
            foreach (CAMShapeTool item in list_0)
            {
                if (item.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_0))
                {
                    result = item;
                    break;
                }
            }
            return result;
        }

        private static void Smethod2(CommonCanvas wpfcommonCanvas_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0)
        {
            CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
            if (closedShapeOuterLayer == null)
            {
                return;
            }
            int num = ShapeFinder.smethod_8(closedShapeOuterLayer, unitPoint_0, wpfcommonCanvas_0.MCoOrdinateSystem.GetHitWidth());
            if (num == -1)
            {
                if (!IsMousePointInArrowRange(MGuideArrow, unitPoint_0))
                {
                    GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas_0, CommonEnums.eShape.CommonCutGuide);
                }
                return;
            }
            IDrawObject drawObject = closedShapeOuterLayer.CloseShapeParam.DrawingObjects[num];
            if (drawObject != null && !LeadHelper.HasMicroJoint(drawObject) && drawObject.ObjectType == CommonEnums.eShape.Line)
            {
                LineTool? lineTool = drawObject as LineTool;
                if (!Smethod3(camshapeTool_0, lineTool))
                {
                    Smethod5(wpfcommonCanvas_0, MGuideArrow);
                    wpfcommonCanvas_0.DoInvalidate();
                }
                else if (MCommonCutCombination != null)
                {
                    MCommonCutCombination.SelectedLine = lineTool;
                    Smethod4(wpfcommonCanvas_0, camshapeTool_0, closedShapeOuterLayer, lineTool);
                }
            }
        }

        private static bool Smethod3(CAMShapeTool camshapeTool_0, LineTool lineTool_0)
        {
            return MGuideArrow == null || MCommonCutCombination == null || camshapeTool_0.UniqueID != MCommonCutCombination.SelectedCamShape.UniqueID || lineTool_0.Id != MCommonCutCombination.SelectedLine.Id || !MGuideArrow.GuideParam.ArrowReferencePoint.EqualsInPrecision(LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint), 0.001);
        }

        private static void Smethod4(CommonCanvas wpfcommonCanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, LineTool lineTool_0)
        {
            GuideTool guide = GuideTool.GetGuide(new GuideParameter(lineTool_0, closeShapeTool_0, CommonEnums.GuideType.CommonCutGuide));
            GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas_0, CommonEnums.eShape.CommonCutGuide);
            if (Smethod6(wpfcommonCanvas_0, camshapeTool_0, lineTool_0, guide))
            {
                MGuideArrow = guide;
                Smethod5(wpfcommonCanvas_0, guide);
            }
            wpfcommonCanvas_0.DoInvalidate();
        }

        private static void Smethod5(CommonCanvas wpfcommonCanvas_0, GuideTool? guideTool_1)
        {
            if (guideTool_1 != null)
            {
                GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas_0, CommonEnums.eShape.CommonCutGuide);
                wpfcommonCanvas_0.DataModel.TemporaryLayer.AddGuideObject(guideTool_1);
            }
        }

        private static bool Smethod6(CommonCanvas wpfcommonCanvas_0, CAMShapeTool camshapeTool_0, LineTool lineTool_0, GuideTool guideTool_1)
        {
            bool result = false;
            List<CAMShapeTool> list = [];
            _ = new List<CAMShapeTool>();
            double arrowAngle = guideTool_1.GuideParam.ArrowAngle;
            double double_ = (wpfcommonCanvas_0.Width > wpfcommonCanvas_0.Height) ? wpfcommonCanvas_0.Width : wpfcommonCanvas_0.Height;
            UnitPoint p = HitUtil.LineEndpointFloating(lineTool_0.LineParam.StartPoint, ConversionHelper.DegressToRadians(arrowAngle), double_, bool0: false);
            LineTool line = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.StartPoint, p));
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(arrowAngle + 180.0), CommonConstants.MMScan, bool0: false);
            p = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(arrowAngle), double_, bool0: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(p2, p));
            p = HitUtil.LineEndpointFloating(lineTool_0.LineParam.EndPoint, ConversionHelper.DegressToRadians(arrowAngle), double_, bool0: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.EndPoint, p));
            LineTool line4 = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint));
            LineTool line5 = LineTool.GetLine(new LineParameter(line.LineParam.EndPoint, line3.LineParam.EndPoint));
            List<IDrawObject> list2 = [line, line4, line3, line5];
            CloseShapeTool? closeShapeTool_ = CloseShapeTool.GetClosedShape(list2, 0.0, bool0: false, bool1: false).FirstOrDefault();
            List<IDrawObject> list3 = [.. wpfcommonCanvas_0.DataModel.ActiveLayer.Objects.Where(idrawObject_0 => idrawObject_0 != camshapeTool_0)];
            foreach (IDrawObject item in list3)
            {
                CAMShapeTool? camshapeTool_1 = item as CAMShapeTool;
                ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(closeShapeTool_, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer);
                if ((manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection || manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside) && !list.Exists(cAMShapeTool2 => cAMShapeTool2 == camshapeTool_1))
                {
                    list.Add(camshapeTool_1);
                }
            }
            List<Class777> list4 = Smethod12(list, line2);
            if (list4 != null && list4.Count != 0)
            {
                Class777? class777_0 = list4.OrderBy(@class => @class.Double_0).FirstOrDefault();
                if (class777_0 != null)
                {
                    CAMShapeTool? cAMShapeTool = wpfcommonCanvas_0.DataModel.ActiveLayer.Objects.First(idrawObject_0 => (idrawObject_0 as CAMShapeTool).UniqueID == class777_0.String_0) as CAMShapeTool;
                    if (class777_0.IDrawObject_0.ObjectType == CommonEnums.eShape.Line)
                    {
                        LineTool? lineTool = class777_0.IDrawObject_0 as LineTool;
                        if (CheckLinesAreParallelBasedOnGapDifference(lineTool_0, lineTool))
                        {
                            if (camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && camshapeTool_0.CommoncutGroupId == cAMShapeTool.CommoncutGroupId)
                            {
                                if (lineTool_0.OperationMode.Mode != CommonEnums.eOperationMode.Cutting && lineTool.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
                                {
                                    return result;
                                }
                                if (lineTool.LineParam.Length < lineTool_0.LineParam.Length)
                                {
                                    if (LineHelper.IsPointInLine(lineTool_0.LineParam, lineTool.LineParam.StartPoint, 0.0))
                                    {
                                        return result;
                                    }
                                    if (LineHelper.IsPointInLine(lineTool_0.LineParam, lineTool.LineParam.EndPoint, 0.0))
                                    {
                                        return result;
                                    }
                                }
                                else
                                {
                                    if (LineHelper.IsPointInLine(lineTool.LineParam, lineTool_0.LineParam.StartPoint, 0.0))
                                    {
                                        return result;
                                    }
                                    if (LineHelper.IsPointInLine(lineTool.LineParam, lineTool_0.LineParam.EndPoint, 0.0))
                                    {
                                        return result;
                                    }
                                }
                            }
                            if (!Smethod7(camshapeTool_0, lineTool_0, cAMShapeTool, lineTool))
                            {
                                return result;
                            }
                            result = true;
                            MCommonCutCombination.DestinationCamShape = cAMShapeTool;
                            MCommonCutCombination.DestinationLine = lineTool;
                        }
                    }
                }
                return result;
            }
            return result;
        }

        private static bool Smethod7(CAMShapeTool camshapeTool_0, LineTool lineTool_0, CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            double num = Smethod8(camshapeTool_0, lineTool_0);
            if (num == -1.0)
            {
                return false;
            }
            double num2 = Smethod8(camshapeTool_1, lineTool_1);
            return num2 != -1.0 && Math.Abs(num - num2).Round() == 180.0;
        }

        private static double Smethod8(CAMShapeTool camshapeTool_0, LineTool lineTool_0)
        {
            double result = -1.0;
            double double_ = 1.0 * CommonConstants.MMScan;
            UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle + 90.0), double_, bool0: false);
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_))
            {
                return LineHelper.LineAngle(unitPoint_, unitPoint);
            }
            unitPoint_ = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle - 90.0), double_, bool0: false);
            return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_)
                ? LineHelper.LineAngle(unitPoint_, unitPoint)
                : result;
        }

        private static int Smethod11(LineTool lineTool_0)
        {
            double num = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            return num is > 0.0 and <= 90.0
                ? 1
                : num is > 90.0 and <= 180.0 ? 2 : num is > 180.0 and <= 270.0 ? 3 : num is (> 270.0 and <= 360.0) or 0.0 ? 4 : -1;
        }

        private static List<Class777> Smethod12(List<CAMShapeTool> list_0, LineTool lineTool_1)
        {
            List<Class777> list = [];
            UnitPoint empty = UnitPoint.Empty;
            foreach (CAMShapeTool item8 in list_0.ToList())
            {
                foreach (IDrawObject drawingObject in item8.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
                {
                    int num = -1;
                    empty = UnitPoint.Empty;
                    switch (drawingObject)
                    {
                        case CurveTool curve when curve.ObjectType == CommonEnums.eShape.Curve:
                            {
                                UnitPoint iP = UnitPoint.Empty;
                                CurveTool curveTool = curve;
                                switch (IntersectionHelper.CurveLineIntersection(curveTool.CurveParam, lineTool_1.LineParam, CommonConstants.IntersectionTestTolerance, ref empty, ref iP))
                                {
                                    case 1:
                                        {
                                            Class777 class10 = new()
                                            {
                                                String_0 = item8.UniqueID,
                                                IDrawObject_0 = drawingObject,
                                                UnitPoint_0 = empty,
                                                Double_0 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, empty)
                                            };
                                            Class777 item7 = class10;
                                            list.Add(item7);
                                            break;
                                        }
                                    case 2:
                                        {
                                            Class777 class8 = new()
                                            {
                                                String_0 = item8.UniqueID,
                                                IDrawObject_0 = drawingObject,
                                                UnitPoint_0 = empty,
                                                Double_0 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, empty)
                                            };
                                            Class777 item6 = class8;
                                            list.Add(item6);
                                            Class777 class9 = new()
                                            {
                                                String_0 = item8.UniqueID,
                                                IDrawObject_0 = drawingObject,
                                                UnitPoint_0 = iP,
                                                Double_0 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, iP)
                                            };
                                            item6 = class9;
                                            list.Add(item6);
                                            break;
                                        }
                                    default:
                                        break;
                                }
                                break;
                            }
                        case { ObjectType: CommonEnums.eShape.Line }:
                            {
                                LineTool? lineTool = drawingObject as LineTool;
                                num = IntersectionHelper.LineLineIntersection(lineTool_1.LineParam, lineTool.LineParam, CommonConstants.IntersectionTestTolerance, ref empty);
                                if (num == 1)
                                {
                                    Class777 class7 = new()
                                    {
                                        String_0 = item8.UniqueID,
                                        IDrawObject_0 = drawingObject,
                                        UnitPoint_0 = empty,
                                        Double_0 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, empty)
                                    };
                                    Class777 item5 = class7;
                                    list.Add(item5);
                                }
                                break;
                            }
                        case CircleTool circle when circle.ObjectType == CommonEnums.eShape.Circle:
                            {
                                UnitPoint iP = UnitPoint.Empty;
                                UnitPoint ciP = UnitPoint.Empty;
                                UnitPoint ciP2 = UnitPoint.Empty;
                                CircleTool circleTool = circle;
                                switch (IntersectionHelper.CircleLineIntersection(circleTool.CircleParam, lineTool_1.LineParam, ref empty, ref iP, ref ciP, ref ciP2))
                                {
                                    case 1:
                                        {
                                            Class777 class6 = new()
                                            {
                                                String_0 = item8.UniqueID,
                                                IDrawObject_0 = drawingObject,
                                                UnitPoint_0 = empty,
                                                Double_0 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, empty)
                                            };
                                            Class777 item4 = class6;
                                            list.Add(item4);
                                            break;
                                        }
                                    case 2:
                                        {
                                            Class777 class4 = new()
                                            {
                                                String_0 = item8.UniqueID,
                                                IDrawObject_0 = drawingObject,
                                                UnitPoint_0 = empty,
                                                Double_0 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, empty)
                                            };
                                            Class777 item3 = class4;
                                            list.Add(item3);
                                            Class777 class5 = new()
                                            {
                                                String_0 = item8.UniqueID,
                                                IDrawObject_0 = drawingObject,
                                                UnitPoint_0 = iP,
                                                Double_0 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, iP)
                                            };
                                            item3 = class5;
                                            list.Add(item3);
                                            break;
                                        }
                                    default:
                                        break;
                                }
                                break;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.eShape.Arc:
                            {
                                UnitPoint iP = UnitPoint.Empty;
                                CurveTool curveTool = ArcHelper.ConvertArcToCurve(arc);
                                switch (IntersectionHelper.CurveLineIntersection(curveTool.CurveParam, lineTool_1.LineParam, CommonConstants.IntersectionTestTolerance, ref empty, ref iP))
                                {
                                    case 1:
                                        {
                                            Class777 class3 = new()
                                            {
                                                String_0 = item8.UniqueID,
                                                IDrawObject_0 = drawingObject,
                                                UnitPoint_0 = empty,
                                                Double_0 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, empty)
                                            };
                                            Class777 item2 = class3;
                                            list.Add(item2);
                                            break;
                                        }
                                    case 2:
                                        {
                                            Class777 @class = new()
                                            {
                                                String_0 = item8.UniqueID,
                                                IDrawObject_0 = drawingObject,
                                                UnitPoint_0 = empty,
                                                Double_0 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, empty)
                                            };
                                            Class777 item = @class;
                                            list.Add(item);
                                            Class777 class2 = new()
                                            {
                                                String_0 = item8.UniqueID,
                                                IDrawObject_0 = drawingObject,
                                                UnitPoint_0 = iP,
                                                Double_0 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, iP)
                                            };
                                            item = class2;
                                            list.Add(item);
                                            break;
                                        }
                                    default:
                                        break;
                                }
                                break;
                            }
                    }
                }
            }
            return list;
        }

        private static CommonCutCombination Smethod13()
        {
            return MCommonCutCombination;
        }

    }
}
