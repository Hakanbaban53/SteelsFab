using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class CommonCutGuideHelper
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
        private static CommonCutCombination mCommonCutCombination
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static GuideTool mGuideArrow
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static CommonCutCombination CommonCutCombination => smethod_13();

        public static void Reset()
        {
            mCommonCutCombination = null;
            mGuideArrow = null;
        }

        public static void Initialize(CommonCanvas wpfcommonCanvas_0, List<CAMShapeTool> list_0, UnitPoint unitPoint_0)
        {
            if (list_0 != null && list_0.Count != 0)
            {
                Reset();
                CAMShapeTool cAMShapeTool = smethod_1(list_0, unitPoint_0);
                if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_0))
                {
                    CommonCutCombination commonCutCombination = new()
                    {
                        SelectedCamShape = cAMShapeTool
                    };
                    mCommonCutCombination = commonCutCombination;
                }
                else
                {
                    GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas_0, CommonEnums.eShape.CommonCutGuide);
                }
            }
        }

        public static CommonCutCombination GetCommonCutGuide(CommonCanvas wpfcommonCanvas_0, UnitPoint unitPoint_0)
        {
            if (mCommonCutCombination != null && mCommonCutCombination.SelectedCamShape != null)
            {
                CAMShapeTool selectedCamShape = mCommonCutCombination.SelectedCamShape;
                SetArrowCursor(wpfcommonCanvas_0);
                if ((selectedCamShape == null || !selectedCamShape.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_0)) && !IsMousePointInArrowRange(mGuideArrow, unitPoint_0))
                {
                    GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas_0, CommonEnums.eShape.CommonCutGuide);
                    return CommonCutCombination;
                }
                if (IsMousePointInArrowRange(mGuideArrow, unitPoint_0) && GuideTool.IsExistOnCanvas(wpfcommonCanvas_0, CommonEnums.eShape.CommonCutGuide))
                {
                    SetHandCursor(wpfcommonCanvas_0);
                }
                smethod_2(wpfcommonCanvas_0, selectedCamShape, unitPoint_0);
                return CommonCutCombination;
            }
            return CommonCutCombination;
        }

        public static bool IsMousePointInArrowRange(GuideTool guideTool_1, UnitPoint unitPoint_0)
        {
            return guideTool_1 != null && guideTool_1.GuideParam.GuideObjects != null && guideTool_1.GetRectangle().ContainsIn4Precision(unitPoint_0.X, unitPoint_0.Y);
        }

        public static void SetArrowCursor(CommonCanvas wpfcommonCanvas_0)
        {
            wpfcommonCanvas_0.DirectXCanvas?.SetCursor(CommonEnums.CursorType.DefaultArrow);
            wpfcommonCanvas_0.DoInvalidate();
        }

        public static void SetHandCursor(CommonCanvas wpfcommonCanvas_0)
        {
            wpfcommonCanvas_0.DirectXCanvas?.SetCursor(CommonEnums.CursorType.Hand);
            wpfcommonCanvas_0.DoInvalidate();
        }

        public static bool CheckLinesAreParallelBasedOnGapDifference(LineTool lineTool_0, LineTool lineTool_1)
        {
            if (!(lineTool_0.LineParam.Angle.Round(1) % 180.0).EqualsInPrecision(lineTool_1.LineParam.Angle.Round(1) % 180.0, 0.1))
            {
                return false;
            }
            if (lineTool_0.LineParam.Angle % 180.0 == lineTool_1.LineParam.Angle % 180.0)
            {
                return true;
            }
            LineTool lineTool = lineTool_0.Clone() as LineTool;
            LineTool lineTool2 = lineTool_1.Clone() as LineTool;
            if (lineTool.LineParam.Length > lineTool2.LineParam.Length)
            {
                (lineTool2, lineTool) = (lineTool, lineTool2);
            }
            int num = smethod_11(lineTool);
            int num2 = smethod_11(lineTool2);
            if (num != num2)
            {
                lineTool2.RotateShape(180.0, lineTool2.LineParam.StartPoint);
            }
            UnitPoint offSet = lineTool2.LineParam.StartPoint - lineTool.LineParam.StartPoint;
            lineTool.Move(offSet);
            UnitPoint unitPoint_ = lineTool2.LineParam.EndPoint;
            if (lineTool.LineParam.Length != lineTool2.LineParam.Length)
            {
                unitPoint_ = HitUtil.LineEndpointFloating(lineTool2.LineParam.StartPoint, ConversionHelper.DegressToRadians(lineTool2.LineParam.Angle), lineTool.LineParam.Length, bool_0: false);
            }
            return PointHelper.Distance(unitPoint_, lineTool.LineParam.EndPoint) <= 0.001;
        }

        private static CAMShapeTool smethod_1(List<CAMShapeTool> list_0, UnitPoint unitPoint_0)
        {
            CAMShapeTool result = null;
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

        private static void smethod_2(CommonCanvas wpfcommonCanvas_0, CAMShapeTool camshapeTool_0, UnitPoint unitPoint_0)
        {
            CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer;
            if (closedShapeOuterLayer == null)
            {
                return;
            }
            int num = ShapeFinder.smethod_8(closedShapeOuterLayer, unitPoint_0, wpfcommonCanvas_0.MCoOrdinateSystem.GetHitWidth());
            if (num == -1)
            {
                if (!IsMousePointInArrowRange(mGuideArrow, unitPoint_0))
                {
                    GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas_0, CommonEnums.eShape.CommonCutGuide);
                }
                return;
            }
            IDrawObject drawObject = closedShapeOuterLayer.CloseShapeParam.DrawingObjects[num];
            if (drawObject != null && !LeadHelper.HasMicroJoint(drawObject) && drawObject.ObjectType == CommonEnums.eShape.Line)
            {
                LineTool lineTool = drawObject as LineTool;
                if (!smethod_3(camshapeTool_0, lineTool))
                {
                    smethod_5(wpfcommonCanvas_0, mGuideArrow);
                    wpfcommonCanvas_0.DoInvalidate();
                }
                else if (mCommonCutCombination != null)
                {
                    mCommonCutCombination.SelectedLine = lineTool;
                    smethod_4(wpfcommonCanvas_0, camshapeTool_0, closedShapeOuterLayer, lineTool);
                }
            }
        }

        private static bool smethod_3(CAMShapeTool camshapeTool_0, LineTool lineTool_0)
        {
            if (mGuideArrow == null)
            {
                return true;
            }
            if (mCommonCutCombination == null)
            {
                return true;
            }
            if (camshapeTool_0.UniqueID != mCommonCutCombination.SelectedCamShape.UniqueID)
            {
                return true;
            }
            if (lineTool_0.Id != mCommonCutCombination.SelectedLine.Id)
            {
                return true;
            }
            return !mGuideArrow.GuideParam.ArrowReferencePoint.EqualsInPrecision(LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint), 0.001);
        }

        private static void smethod_4(CommonCanvas wpfcommonCanvas_0, CAMShapeTool camshapeTool_0, CloseShapeTool closeShapeTool_0, LineTool lineTool_0)
        {
            GuideTool guide = GuideTool.GetGuide(new GuideParameter(lineTool_0, closeShapeTool_0, CommonEnums.GuideType.CommonCutGuide));
            GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas_0, CommonEnums.eShape.CommonCutGuide);
            if (smethod_6(wpfcommonCanvas_0, camshapeTool_0, lineTool_0, guide))
            {
                mGuideArrow = guide;
                smethod_5(wpfcommonCanvas_0, guide);
            }
            wpfcommonCanvas_0.DoInvalidate();
        }

        private static void smethod_5(CommonCanvas wpfcommonCanvas_0, GuideTool guideTool_1)
        {
            if (guideTool_1 != null)
            {
                GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas_0, CommonEnums.eShape.CommonCutGuide);
                wpfcommonCanvas_0.DataModel.TemporaryLayer.AddGuideObject(guideTool_1);
            }
        }

        private static bool smethod_6(CommonCanvas wpfcommonCanvas_0, CAMShapeTool camshapeTool_0, LineTool lineTool_0, GuideTool guideTool_1)
        {
            bool result = false;
            List<CAMShapeTool> list = [];
            _ = new List<CAMShapeTool>();
            double arrowAngle = guideTool_1.GuideParam.ArrowAngle;
            double double_ = (wpfcommonCanvas_0.Width > wpfcommonCanvas_0.Height) ? wpfcommonCanvas_0.Width : wpfcommonCanvas_0.Height;
            UnitPoint p = HitUtil.LineEndpointFloating(lineTool_0.LineParam.StartPoint, ConversionHelper.DegressToRadians(arrowAngle), double_, bool_0: false);
            LineTool line = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.StartPoint, p));
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(arrowAngle + 180.0), CommonConstants.MMScan, bool_0: false);
            p = HitUtil.LineEndpointFloating(unitPoint_, ConversionHelper.DegressToRadians(arrowAngle), double_, bool_0: false);
            LineTool line2 = LineTool.GetLine(new LineParameter(p2, p));
            p = HitUtil.LineEndpointFloating(lineTool_0.LineParam.EndPoint, ConversionHelper.DegressToRadians(arrowAngle), double_, bool_0: false);
            LineTool line3 = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.EndPoint, p));
            LineTool line4 = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint));
            LineTool line5 = LineTool.GetLine(new LineParameter(line.LineParam.EndPoint, line3.LineParam.EndPoint));
            List<IDrawObject> list2 = [line, line4, line3, line5];
            CloseShapeTool closeShapeTool_ = CloseShapeTool.GetClosedShape(list2, 0.0, bool_0: false, bool_1: false).FirstOrDefault();
            List<IDrawObject> list3 = [.. wpfcommonCanvas_0.DataModel.ActiveLayer.Objects.Where(idrawObject_0 => idrawObject_0 != camshapeTool_0)];
            foreach (IDrawObject item in list3)
            {
                CAMShapeTool camshapeTool_1 = item as CAMShapeTool;
                ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(closeShapeTool_, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer);
                if ((manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection || manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside) && !list.Exists(cAMShapeTool2 => cAMShapeTool2 == camshapeTool_1))
                {
                    list.Add(camshapeTool_1);
                }
            }
            List<Class777> list4 = smethod_12(list, line2);
            if (list4 != null && list4.Count != 0)
            {
                Class777 class777_0 = list4.OrderBy(@class => @class.Double_0).FirstOrDefault();
                if (class777_0 != null)
                {
                    CAMShapeTool cAMShapeTool = wpfcommonCanvas_0.DataModel.ActiveLayer.Objects.First(idrawObject_0 => (idrawObject_0 as CAMShapeTool).UniqueID == class777_0.String_0) as CAMShapeTool;
                    if (class777_0.IDrawObject_0.ObjectType == CommonEnums.eShape.Line)
                    {
                        LineTool lineTool = class777_0.IDrawObject_0 as LineTool;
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
                            if (!smethod_7(camshapeTool_0, lineTool_0, cAMShapeTool, lineTool))
                            {
                                return result;
                            }
                            result = true;
                            mCommonCutCombination.DestinationCamShape = cAMShapeTool;
                            mCommonCutCombination.DestinationLine = lineTool;
                        }
                    }
                }
                return result;
            }
            return result;
        }

        private static bool smethod_7(CAMShapeTool camshapeTool_0, LineTool lineTool_0, CAMShapeTool camshapeTool_1, LineTool lineTool_1)
        {
            double num = smethod_8(camshapeTool_0, lineTool_0);
            if (num == -1.0)
            {
                return false;
            }
            double num2 = smethod_8(camshapeTool_1, lineTool_1);
            return num2 == -1.0 ? false : Math.Abs(num - num2).Round() == 180.0;
        }

        private static double smethod_8(CAMShapeTool camshapeTool_0, LineTool lineTool_0)
        {
            double result = -1.0;
            double double_ = 1.0 * CommonConstants.MMScan;
            UnitPoint unitPoint = LineHelper.LineMidpoint(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle + 90.0), double_, bool_0: false);
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_))
            {
                return LineHelper.LineAngle(unitPoint_, unitPoint);
            }
            unitPoint_ = HitUtil.LineEndpointFloating(unitPoint, ConversionHelper.DegressToRadians(lineTool_0.LineParam.Angle - 90.0), double_, bool_0: false);
            return camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_)
                ? LineHelper.LineAngle(unitPoint_, unitPoint)
                : result;
        }

        private static int smethod_11(LineTool lineTool_0)
        {
            double num = LineHelper.LineAngle(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint);
            if (num is > 0.0 and <= 90.0)
            {
                return 1;
            }
            if (num is > 90.0 and <= 180.0)
            {
                return 2;
            }
            if (num is > 180.0 and <= 270.0)
            {
                return 3;
            }
            return num is > 270.0 and <= 360.0 or 0.0 ? 4 : -1;
        }

        private static List<Class777> smethod_12(List<CAMShapeTool> list_0, LineTool lineTool_1)
        {
            List<Class777> list = [];
            UnitPoint empty = UnitPoint.Empty;
            foreach (CAMShapeTool item8 in list_0.ToList())
            {
                foreach (IDrawObject drawingObject in item8.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects)
                {
                    int num = -1;
                    empty = UnitPoint.Empty;
                    switch (drawingObject.ObjectType)
                    {
                        case CommonEnums.eShape.Curve:
                            {
                                UnitPoint iP = UnitPoint.Empty;
                                CurveTool curveTool = drawingObject as CurveTool;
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
                                }
                                break;
                            }
                        case CommonEnums.eShape.Line:
                            {
                                LineTool lineTool = drawingObject as LineTool;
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
                        case CommonEnums.eShape.Circle:
                            {
                                UnitPoint iP = UnitPoint.Empty;
                                UnitPoint ciP = UnitPoint.Empty;
                                UnitPoint ciP2 = UnitPoint.Empty;
                                CircleTool circleTool = drawingObject as CircleTool;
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
                                }
                                break;
                            }
                        case CommonEnums.eShape.Arc:
                            {
                                UnitPoint iP = UnitPoint.Empty;
                                CurveTool curveTool = ArcHelper.ConvertArcToCurve(drawingObject as ArcTool);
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
                                }
                                break;
                            }
                    }
                }
            }
            return list;
        }

        private static CommonCutCombination smethod_13()
        {
            return mCommonCutCombination;
        }

    }
}
