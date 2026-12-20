using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.Command
{
    public class CommonCutLeadPatternSelectionHelper
    {
        public class LeadObjectDetail
        {
            [field: CompilerGenerated]
            public Guid LeadGroupId
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public IDrawObject LeadObject
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public GuideTool LeadDirectionGuideArrow
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        public class CommonCutLeadDetail
        {
            [field: CompilerGenerated]
            public int CommonCutGroupId
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<LeadObjectDetail> LeadObjects
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private class Class780
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [field: CompilerGenerated]
            public IDrawObject IDrawObject_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public CommonCutLeadGuideArrowDirections CommonCutLeadGuideArrowDirections_0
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
            public bool Boolean_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private class Class781
        {
            public bool bool_0 = true;

            [field: CompilerGenerated]
            public List<Class780> List_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        public static List<CommonCutLeadDetail> CommonCutLeadDetailList = [];

        private static readonly List<Class781> list_0 = [];

        private static Guid guid_0 = Guid.Empty;
        [CompilerGenerated]
        private static UnitPoint unitPoint_0;

        [field: CompilerGenerated]
        public static List<IDrawObject> HitList
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static CommonCanvas mCurrentCanvas
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        private static UnitPoint mMousePoint
        {
            [CompilerGenerated]
            get => unitPoint_0; [CompilerGenerated]
            set => unitPoint_0 = value;
        }

        [field: CompilerGenerated]
        private static List<CAMShapeTool> mCommonCutShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static List<CloseShapeTool> mCommonCutOuterCloseShapes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static IDrawObject mCurrentObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static List<IDrawObject> mAllDrawingObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static List<List<IDrawObject>> mAllLoopObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private static CommonCutLeadDetail mCommonCutLeadDetail
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public static bool Initialize(CommonCanvas wpfcommonCanvas_1, List<IDrawObject> list_6, UnitPoint unitPoint_1)
        {
            if (list_6 != null && list_6.Count != 0)
            {
                mCurrentCanvas = wpfcommonCanvas_1;
                mMousePoint = unitPoint_1;
                SetNewLeadGroupId();
                return smethod_3(list_6);
            }
            return false;
        }

        public static bool ProcessInitialObjectSelection(UnitPoint unitPoint_1)
        {
            if (mCommonCutShape == null)
            {
                return false;
            }
            if (mCommonCutOuterCloseShapes != null && mCommonCutOuterCloseShapes.Count != 0)
            {
                if (!smethod_5(unitPoint_1))
                {
                    return false;
                }
                mMousePoint = unitPoint_1;
                IDrawObject drawObject = null;
                List<IDrawObject> list = [.. mAllDrawingObjects];
                foreach (IDrawObject item in list)
                {
                    if (item.PointInObject(mCurrentCanvas, mMousePoint))
                    {
                        drawObject = item;
                        break;
                    }
                }
                if (drawObject == null)
                {
                    return false;
                }
                if (drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                {
                    return false;
                }
                return !smethod_13(drawObject) && smethod_15(drawObject);
            }
            return false;
        }

        public static void ProcessObject(UnitPoint unitPoint_1, CommonEnums.eShape eShape_0)
        {
            if (!smethod_5(unitPoint_1))
            {
                return;
            }
            GuideTool guideTool = smethod_18(unitPoint_1, eShape_0);
            if (guideTool != null)
            {
                Class781 @class = smethod_33(guideTool.GuideParam.SelectedObject, list_0);
                if (@class != null)
                {
                    mCurrentObject = @class.List_0.Last().IDrawObject_0;
                    smethod_31(@class);
                }
                else
                {
                    mCurrentObject = guideTool.GuideParam.SelectedObject;
                    smethod_32(guideTool.GuideParam.SelectedObject, guideTool.GuideParam.ArrowDirection);
                }
                smethod_16(mCurrentObject, guideTool.GuideParam.ArrowDirection);
            }
        }

        public static void ModifyMouseCursor(UnitPoint unitPoint_1, CommonEnums.eShape eShape_0)
        {
            CommonCutGuideHelper.SetArrowCursor(mCurrentCanvas);
            foreach (IDrawObject item in mCurrentCanvas.DataModel.InformerLayer.Objects.Where(idrawObject_0 => idrawObject_0.ObjectType == eShape_0).ToList())
            {
                if (CommonCutGuideHelper.IsMousePointInArrowRange(item as GuideTool, unitPoint_1))
                {
                    CommonCutGuideHelper.SetHandCursor(mCurrentCanvas);
                    break;
                }
            }
        }

        public static void Reset()
        {
            mMousePoint = UnitPoint.Empty;
            mCommonCutShape = null;
            mCommonCutOuterCloseShapes = null;
            mCurrentObject = null;
            mAllDrawingObjects = null;
            mAllLoopObjects = null;
            mCommonCutLeadDetail = null;
            SetNewLeadGroupId();
        }

        public static void SetNewLeadGroupId()
        {
            guid_0 = Guid.NewGuid();
        }

        public static void ClearCommonCutPattern()
        {
            CommonCutLeadDetailList.Clear();
        }

        public static void DeleteCommonCutPattern(CommonCanvas wpfcommonCanvas_1, List<CAMShapeTool> list_6)
        {
            if (CommonCutLeadDetailList == null || CommonCutLeadDetailList.Count == 0)
            {
                return;
            }
            List<int> list = [.. list_6.Select(camshapeTool_0 => camshapeTool_0.CommoncutGroupId).Distinct()];
            if (list == null)
            {
                return;
            }
            foreach (int int_0 in list)
            {
                if (int_0 == -1)
                {
                    continue;
                }
                CommonCutLeadDetail commonCutLeadDetail = CommonCutLeadDetailList.FirstOrDefault(commonCutLeadDetail_0 => commonCutLeadDetail_0.CommonCutGroupId == int_0);
                if (commonCutLeadDetail == null)
                {
                    continue;
                }
                foreach (LeadObjectDetail leadObject in commonCutLeadDetail.LeadObjects)
                {
                    GuideTool.RemoveGuideFromCanvas(wpfcommonCanvas_1, leadObject.LeadDirectionGuideArrow);
                }
                _ = CommonCutLeadDetailList.Remove(commonCutLeadDetail);
            }
        }

        public static bool IsPatternExist()
        {
            return false;
        }

        public static bool IsPatternExist(List<CAMShapeTool> list_6)
        {
            if (CommonCutLeadDetailList != null && CommonCutLeadDetailList.Count != 0)
            {
                List<int> list = [.. list_6.Select(camshapeTool_0 => camshapeTool_0.CommoncutGroupId).Distinct()];
                if (list == null)
                {
                    return false;
                }
                foreach (int int_0 in list)
                {
                    if (int_0 != -1 && CommonCutLeadDetailList.Any(commonCutLeadDetail_0 => commonCutLeadDetail_0.CommonCutGroupId == int_0))
                    {
                        return true;
                    }
                }
                return false;
            }
            return false;
        }

        private static bool smethod_3(List<IDrawObject> list_6)
        {
            mCommonCutShape = [];
            foreach (IDrawObject item in list_6)
            {
                CAMShapeTool cAMShapeTool = item as CAMShapeTool;
                if (cAMShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                {
                    mCommonCutShape.Add(cAMShapeTool);
                    continue;
                }
                mCommonCutShape.Clear();
                return false;
            }
            mCommonCutLeadDetail = smethod_4();
            return mCommonCutLeadDetail == null ? false : smethod_9();
        }

        private static CommonCutLeadDetail smethod_4()
        {
            if (mCommonCutShape != null && mCommonCutShape.Count != 0)
            {
                int int_0 = mCommonCutShape.FirstOrDefault().CommoncutGroupId;
                CommonCutLeadDetail commonCutLeadDetail = CommonCutLeadDetailList.FirstOrDefault(commonCutLeadDetail_0 => commonCutLeadDetail_0.CommonCutGroupId == int_0);
                if (commonCutLeadDetail == null)
                {
                    CommonCutLeadDetail commonCutLeadDetail2 = new()
                    {
                        CommonCutGroupId = int_0,
                        LeadObjects = []
                    };
                    commonCutLeadDetail = commonCutLeadDetail2;
                }
                return commonCutLeadDetail;
            }
            return null;
        }

        private static bool smethod_5(UnitPoint unitPoint_1)
        {
            if (smethod_6(unitPoint_1))
            {
                return true;
            }
            if (HitList != null && HitList.Count != 0)
            {
                CommonCutGuideHelper.SetArrowCursor(mCurrentCanvas);
                GuideTool.RemoveGuideFromCanvas(mCurrentCanvas, CommonEnums.eShape.CommonCutLeadGuide);
                if (HitList.Any(idrawObject_1 => (idrawObject_1 as CAMShapeTool).CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId))
                {
                    Reset();
                    (mCurrentCanvas.CurrentCommand as CommonCutLeadPatternSelectionCommand).ModifyCommandStatus(CommandEnums.CommandStatusExtended.Step1);
                    return false;
                }
                _ = Initialize(mCurrentCanvas, HitList, unitPoint_1);
                (mCurrentCanvas.CurrentCommand as CommonCutLeadPatternSelectionCommand).ModifyCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                return false;
            }
            return true;
        }

        private static bool smethod_6(UnitPoint unitPoint_1)
        {
            if (mCommonCutOuterCloseShapes != null && mCommonCutOuterCloseShapes.Count != 0)
            {
                foreach (CloseShapeTool mCommonCutOuterCloseShape in mCommonCutOuterCloseShapes)
                {
                    if (mCommonCutOuterCloseShape.IsPointInside(unitPoint_1))
                    {
                        return true;
                    }
                }
                return false;
            }
            return false;
        }

        private static bool smethod_7()
        {
            if (mCommonCutLeadDetail == null)
            {
                return false;
            }
            if (CommonCutLeadDetailList.Count == 0)
            {
                CommonCutLeadDetailList.Add(mCommonCutLeadDetail);
            }
            else
            {
                if (CommonCutLeadDetailList.Any(commonCutLeadDetail_1 => commonCutLeadDetail_1.CommonCutGroupId == mCommonCutLeadDetail.CommonCutGroupId))
                {
                    int index = CommonCutLeadDetailList.IndexOf(CommonCutLeadDetailList.FirstOrDefault(commonCutLeadDetail_1 => commonCutLeadDetail_1.CommonCutGroupId == mCommonCutLeadDetail.CommonCutGroupId));
                    _ = CommonCutLeadDetailList.Remove(CommonCutLeadDetailList.FirstOrDefault(commonCutLeadDetail_1 => commonCutLeadDetail_1.CommonCutGroupId == mCommonCutLeadDetail.CommonCutGroupId));
                    CommonCutLeadDetailList.Insert(index, mCommonCutLeadDetail);
                    return true;
                }
                CommonCutLeadDetailList.Add(mCommonCutLeadDetail);
            }
            return true;
        }

        private static bool smethod_9()
        {
            if (mCommonCutShape == null)
            {
                return false;
            }
            if (mCommonCutOuterCloseShapes == null)
            {
                mCommonCutOuterCloseShapes = [];
            }
            else
            {
                mCommonCutOuterCloseShapes.Clear();
            }
            foreach (CAMShapeTool item in mCommonCutShape)
            {
                mCommonCutOuterCloseShapes.Add(item.CAMShapeParam.ClosedShapeOuterLayer);
            }
            mAllDrawingObjects = smethod_10(CommonEnums.eOperationMode.CommoncutIgnore);
            mAllLoopObjects = smethod_11(mAllDrawingObjects);
            return true;
        }

        private static List<IDrawObject> smethod_10(CommonEnums.eOperationMode eOperationMode_0)
        {
            if (mCommonCutShape == null)
            {
                return null;
            }
            List<IDrawObject> list = [];
            foreach (CAMShapeTool item in mCommonCutShape)
            {
                list.AddRange(item.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
                _ = list.RemoveAll(idrawObject_0 => idrawObject_0.ObjectType == CommonEnums.eShape.Line && idrawObject_0.OperationMode.Mode == eOperationMode_0);
            }
            return list;
        }

        private static List<List<IDrawObject>> smethod_11(List<IDrawObject> list_6)
        {
            List<List<IDrawObject>> list = [];
            List<IDrawObject> list2 = [];
            foreach (IDrawObject item in list_6)
            {
                if (item.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                {
                    list2.Add(item);
                }
                else if (list2.Count > 0)
                {
                    list.Add([.. list2]);
                    list2.Clear();
                }
            }
            if (list2.Count > 0)
            {
                list.Add([.. list2]);
                list2.Clear();
            }
            return list;
        }

        private static void smethod_12(GuideTool guideTool_0)
        {
            if (guideTool_0 != null)
            {
                mCurrentCanvas.DataModel.InformerLayer.AddObject(guideTool_0);
                mCurrentCanvas.DoInvalidate();
            }
        }

        private static bool smethod_13(IDrawObject idrawObject_1)
        {
            if (idrawObject_1 == null)
            {
                return true;
            }
            return mCommonCutLeadDetail != null && mCommonCutLeadDetail.LeadObjects != null && mCommonCutLeadDetail.LeadObjects.Count != 0 && mCommonCutLeadDetail.LeadObjects.Any(leadObjectDetail_0 => leadObjectDetail_0.LeadObject.Id == idrawObject_1.Id);
        }

        private static bool smethod_15(IDrawObject idrawObject_1)
        {
            if (idrawObject_1 == null)
            {
                return false;
            }
            GuideTool.RemoveGuideFromCanvas(mCurrentCanvas, CommonEnums.eShape.CommonCutLeadGuide);
            GuideTool guide = GuideTool.GetGuide(new GuideParameter(idrawObject_1, CommonEnums.GuideType.CommonCutLeadGuide, CommonCutLeadGuideArrowDirections.MidPointToStartPoint));
            smethod_12(guide);
            guide = GuideTool.GetGuide(new GuideParameter(idrawObject_1, CommonEnums.GuideType.CommonCutLeadGuide, CommonCutLeadGuideArrowDirections.MidPointToEndPoint));
            smethod_12(guide);
            return true;
        }

        private static void smethod_16(IDrawObject idrawObject_1, CommonCutLeadGuideArrowDirections commonCutLeadGuideArrowDirections_0)
        {
            if (idrawObject_1 == null)
            {
                return;
            }
            mCurrentObject = idrawObject_1;
            UnitPoint unitPoint = smethod_19(idrawObject_1, commonCutLeadGuideArrowDirections_0);
            if (unitPoint == UnitPoint.Empty)
            {
                return;
            }
            List<Class780> list = smethod_20(unitPoint);
            if (list != null && list.Count != 0)
            {
                List<Class781> list2 = smethod_23(list);
                if (list2 != null && list2.Count != 0)
                {
                    list2 = smethod_24(list2);
                    Class781 @class = smethod_17(idrawObject_1, commonCutLeadGuideArrowDirections_0, list2);
                    if (@class != null)
                    {
                        list2.Clear();
                        list2.Add(@class);
                        list2 = smethod_24(list2);
                    }
                    list_0.Clear();
                    list_0.AddRange(list2);
                    if (list2 != null && list2.Count != 0)
                    {
                        if (list2 != null && list2.Count != 1)
                        {
                            GuideTool.RemoveGuideFromCanvas(mCurrentCanvas, CommonEnums.eShape.CommonCutLeadGuide);
                            {
                                foreach (Class781 item in list2)
                                {
                                    foreach (Class780 item2 in item.List_0)
                                    {
                                        if (!item2.IDrawObject_0.ShapeParam.IsGenerated && item2.IDrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
                                        {
                                            GuideTool guide = GuideTool.GetGuide(new GuideParameter(item2.IDrawObject_0, CommonEnums.GuideType.CommonCutLeadGuide, item2.CommonCutLeadGuideArrowDirections_0));
                                            if (guide != null)
                                            {
                                                smethod_12(guide);
                                            }
                                        }
                                    }
                                }
                                return;
                            }
                        }
                        smethod_31(list2.First());
                        smethod_16(list2.First().List_0.Last().IDrawObject_0, list2.First().List_0.Last().CommonCutLeadGuideArrowDirections_0);
                    }
                    else
                    {
                        smethod_34();
                    }
                }
                else
                {
                    smethod_34();
                }
            }
            else
            {
                smethod_34();
            }
        }

        private static Class781 smethod_17(IDrawObject idrawObject_1, CommonCutLeadGuideArrowDirections commonCutLeadGuideArrowDirections_0, List<Class781> list_6)
        {
            if (list_6.Count < 2)
            {
                return null;
            }
            if (list_6.Any(class781_0 => class781_0.List_0.Any(class2 => class2.IDrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop)))
            {
                foreach (Class781 item in list_6)
                {
                    foreach (Class780 item2 in item.List_0)
                    {
                        if (item2.IDrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
                        {
                            continue;
                        }
                        List<IDrawObject> list = smethod_28(item2.IDrawObject_0, item2.CommonCutLeadGuideArrowDirections_0);
                        if (list == null || list.Count == 0)
                        {
                            continue;
                        }
                        List<Class780> list2 = [];
                        Class780 @class = null;
                        UnitPoint unitPoint_ = smethod_19(idrawObject_1, commonCutLeadGuideArrowDirections_0);
                        foreach (IDrawObject item3 in list)
                        {
                            if (!(item3.Id == item2.IDrawObject_0.Id))
                            {
                                @class = smethod_22(unitPoint_, item3);
                                if (@class != null)
                                {
                                    list2.Add(@class);
                                    unitPoint_ = smethod_19(@class.IDrawObject_0, @class.CommonCutLeadGuideArrowDirections_0);
                                }
                            }
                        }
                        foreach (Class780 class780_0 in list2)
                        {
                            if (!smethod_30(class780_0, list_6) && !smethod_13(class780_0.IDrawObject_0) && !item.List_0.Any(class2 => class2.IDrawObject_0.Id == class780_0.IDrawObject_0.Id))
                            {
                                item.List_0.Add(class780_0);
                            }
                        }
                        return item;
                    }
                }
            }
            return null;
        }

        private static GuideTool smethod_18(UnitPoint unitPoint_1, CommonEnums.eShape eShape_0)
        {
            foreach (IDrawObject item in mCurrentCanvas.DataModel.InformerLayer.Objects.Where(idrawObject_0 => idrawObject_0.ObjectType == eShape_0).ToList())
            {
                GuideTool guideTool = item as GuideTool;
                if (CommonCutGuideHelper.IsMousePointInArrowRange(guideTool, unitPoint_1))
                {
                    return guideTool;
                }
            }
            return null;
        }

        private static UnitPoint smethod_19(IDrawObject idrawObject_1, CommonCutLeadGuideArrowDirections commonCutLeadGuideArrowDirections_0)
        {
            UnitPoint result = UnitPoint.Empty;
            switch (idrawObject_1.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = idrawObject_1 as CurveTool;
                        switch (commonCutLeadGuideArrowDirections_0)
                        {
                            case CommonCutLeadGuideArrowDirections.MidPointToEndPoint:
                            case CommonCutLeadGuideArrowDirections.StartPointToMidPoint:
                                result = curveTool.CurveParam.EndPoint;
                                break;
                            case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                            case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                                result = curveTool.CurveParam.StartPoint;
                                break;
                        }
                        break;
                    }
                case CommonEnums.eShape.Line:
                    {
                        LineTool lineTool = idrawObject_1 as LineTool;
                        switch (commonCutLeadGuideArrowDirections_0)
                        {
                            case CommonCutLeadGuideArrowDirections.MidPointToEndPoint:
                            case CommonCutLeadGuideArrowDirections.StartPointToMidPoint:
                                result = lineTool.LineParam.EndPoint;
                                break;
                            case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                            case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                                result = lineTool.LineParam.StartPoint;
                                break;
                        }
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    {
                        ArcTool arcTool = idrawObject_1 as ArcTool;
                        switch (commonCutLeadGuideArrowDirections_0)
                        {
                            case CommonCutLeadGuideArrowDirections.MidPointToEndPoint:
                            case CommonCutLeadGuideArrowDirections.StartPointToMidPoint:
                                result = arcTool.ArcParam.EndPoint;
                                break;
                            case CommonCutLeadGuideArrowDirections.MidPointToStartPoint:
                            case CommonCutLeadGuideArrowDirections.EndPointToMidPoint:
                                result = arcTool.ArcParam.StartPoint;
                                break;
                        }
                        break;
                    }
            }
            return result;
        }

        private static List<Class780> smethod_20(UnitPoint unitPoint_1, IDrawObject idrawObject_1 = null)
        {
            return smethod_21(mAllDrawingObjects, unitPoint_1, idrawObject_1);
        }

        private static List<Class780> smethod_21(List<IDrawObject> list_6, UnitPoint unitPoint_1, IDrawObject idrawObject_1 = null)
        {
            List<Class780> list = [];
            foreach (IDrawObject item in list_6)
            {
                if (idrawObject_1 == null || !(item.Id == idrawObject_1.Id))
                {
                    Class780 @class = smethod_22(unitPoint_1, item);
                    if (@class != null)
                    {
                        list.Add(@class);
                    }
                }
            }
            return list;
        }

        private static Class780 smethod_22(UnitPoint unitPoint_1, IDrawObject idrawObject_1)
        {
            Class780 result = null;
            double camCorrectCountourTolerance = CommonConstants.CamCorrectCountourTolerance;
            switch (idrawObject_1.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = idrawObject_1 as CurveTool;
                        if (unitPoint_1.IsConnected(curveTool.CurveParam.StartPoint, camCorrectCountourTolerance))
                        {
                            Class780 class5 = new()
                            {
                                IDrawObject_0 = curveTool,
                                UnitPoint_0 = curveTool.CurveParam.StartPoint,
                                CommonCutLeadGuideArrowDirections_0 = CommonCutLeadGuideArrowDirections.StartPointToMidPoint,
                                Boolean_0 = curveTool.CurveParam.IsGenerated
                            };
                            result = class5;
                        }
                        if (unitPoint_1.IsConnected(curveTool.CurveParam.EndPoint, camCorrectCountourTolerance))
                        {
                            Class780 class6 = new()
                            {
                                IDrawObject_0 = curveTool,
                                UnitPoint_0 = curveTool.CurveParam.EndPoint,
                                CommonCutLeadGuideArrowDirections_0 = CommonCutLeadGuideArrowDirections.EndPointToMidPoint,
                                Boolean_0 = curveTool.CurveParam.IsGenerated
                            };
                            result = class6;
                        }
                        break;
                    }
                case CommonEnums.eShape.Line:
                    {
                        LineTool lineTool = idrawObject_1 as LineTool;
                        if (unitPoint_1.IsConnected(lineTool.LineParam.StartPoint, camCorrectCountourTolerance))
                        {
                            Class780 class3 = new()
                            {
                                IDrawObject_0 = lineTool,
                                UnitPoint_0 = lineTool.LineParam.StartPoint,
                                CommonCutLeadGuideArrowDirections_0 = CommonCutLeadGuideArrowDirections.StartPointToMidPoint,
                                Boolean_0 = lineTool.LineParam.IsGenerated
                            };
                            result = class3;
                        }
                        if (unitPoint_1.IsConnected(lineTool.LineParam.EndPoint, camCorrectCountourTolerance))
                        {
                            Class780 class4 = new()
                            {
                                IDrawObject_0 = lineTool,
                                UnitPoint_0 = lineTool.LineParam.EndPoint,
                                CommonCutLeadGuideArrowDirections_0 = CommonCutLeadGuideArrowDirections.EndPointToMidPoint,
                                Boolean_0 = lineTool.LineParam.IsGenerated
                            };
                            result = class4;
                        }
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    {
                        ArcTool arcTool = idrawObject_1 as ArcTool;
                        if (unitPoint_1.IsConnected(arcTool.ArcParam.StartPoint, camCorrectCountourTolerance))
                        {
                            Class780 @class = new()
                            {
                                IDrawObject_0 = arcTool,
                                UnitPoint_0 = arcTool.ArcParam.StartPoint,
                                CommonCutLeadGuideArrowDirections_0 = CommonCutLeadGuideArrowDirections.StartPointToMidPoint,
                                Boolean_0 = arcTool.ArcParam.IsGenerated
                            };
                            result = @class;
                        }
                        if (unitPoint_1.IsConnected(arcTool.ArcParam.EndPoint, camCorrectCountourTolerance))
                        {
                            Class780 class2 = new()
                            {
                                IDrawObject_0 = arcTool,
                                UnitPoint_0 = arcTool.ArcParam.EndPoint,
                                CommonCutLeadGuideArrowDirections_0 = CommonCutLeadGuideArrowDirections.EndPointToMidPoint,
                                Boolean_0 = arcTool.ArcParam.IsGenerated
                            };
                            result = class2;
                        }
                        break;
                    }
            }
            return result;
        }

        private static List<Class781> smethod_23(List<Class780> list_6)
        {
            List<Class781> list = [];
            foreach (Class780 item in list_6)
            {
                Class781 @class = new()
                {
                    List_0 = [item]
                };
                list.Add(@class);
            }
            return list;
        }

        private static List<Class781> smethod_24(List<Class781> list_6)
        {
            do
            {
                for (int i = 0; i < list_6.ToList().Count; i++)
                {
                    if (list_6[i].bool_0)
                    {
                        Class781 class781_ = list_6[i];
                        smethod_25(class781_, list_6);
                    }
                }
                foreach (Class781 item in list_6.ToList())
                {
                    if (!item.bool_0 && (item.List_0.Count == 0 || !item.List_0.Any(class780_0 => !class780_0.IDrawObject_0.ShapeParam.IsGenerated)))
                    {
                        _ = list_6.Remove(item);
                    }
                }
            }
            while (list_6.Any(@class => @class.bool_0));
            return list_6;
        }

        private static void smethod_25(Class781 class781_0, List<Class781> list_6)
        {
            Class780 @class = class781_0.List_0.LastOrDefault();
            if (@class == null)
            {
                class781_0.bool_0 = false;
                return;
            }
            if (!@class.IDrawObject_0.ShapeParam.IsGenerated)
            {
                class781_0.bool_0 = false;
                return;
            }
            UnitPoint unitPoint = smethod_19(@class.IDrawObject_0, @class.CommonCutLeadGuideArrowDirections_0);
            if (unitPoint == UnitPoint.Empty)
            {
                class781_0.bool_0 = false;
                return;
            }
            List<Class780> list = smethod_20(unitPoint, @class.IDrawObject_0);
            if (list != null && list.Count != 0)
            {
                if (list.Any(class4 => class4.IDrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop) && smethod_27(class781_0, @class, list, list_6))
                {
                    smethod_25(class781_0, list_6);
                }
                bool flag = false;
                bool flag2 = false;
                foreach (Class780 class780_0 in list.ToList())
                {
                    if (!smethod_30(class780_0, list_6) && !smethod_13(class780_0.IDrawObject_0) && !class781_0.List_0.Any(class4 => class4.IDrawObject_0.Id == class780_0.IDrawObject_0.Id))
                    {
                        if (class780_0.IDrawObject_0.ShapeParam.IsGenerated)
                        {
                            if (list.Count != 1)
                            {
                                if (list.Count <= 1)
                                {
                                    continue;
                                }
                                Class781 class2 = new()
                                {
                                    List_0 = []
                                };
                                foreach (Class780 item in class781_0.List_0)
                                {
                                    if (item.Boolean_0)
                                    {
                                        class2.List_0.Add(item);
                                    }
                                }
                                class2.List_0.Add(class780_0);
                                list_6.Add(class2);
                                continue;
                            }
                            class781_0.List_0.Add(class780_0);
                            flag2 = true;
                            break;
                        }
                        if (!flag)
                        {
                            flag = true;
                            class781_0.List_0.Add(class780_0);
                            class781_0.bool_0 = false;
                            flag2 = true;
                            continue;
                        }
                        Class781 class3 = new()
                        {
                            List_0 = [.. class781_0.List_0, class780_0],
                            bool_0 = false
                        };
                        list_6.Add(class3);
                    }
                    else
                    {
                        _ = list.Remove(class780_0);
                    }
                }
                if (!flag2)
                {
                    class781_0.bool_0 = false;
                }
            }
            else
            {
                class781_0.bool_0 = false;
            }
        }

        private static bool smethod_27(Class781 class781_0, Class780 class780_0, List<Class780> list_6, List<Class781> list_7)
        {
            UnitPoint unitPoint_ = smethod_19(class780_0.IDrawObject_0, class780_0.CommonCutLeadGuideArrowDirections_0);
            foreach (Class780 item in list_6)
            {
                if (item.IDrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
                {
                    continue;
                }
                List<IDrawObject> list = smethod_28(item.IDrawObject_0, item.CommonCutLeadGuideArrowDirections_0);
                if (list == null || list.Count == 0)
                {
                    continue;
                }
                List<Class780> list2 = [];
                Class780 @class = null;
                foreach (IDrawObject item2 in list)
                {
                    if (!(item2.Id == class780_0.IDrawObject_0.Id))
                    {
                        @class = smethod_22(unitPoint_, item2);
                        if (@class != null)
                        {
                            list2.Add(@class);
                            unitPoint_ = smethod_19(@class.IDrawObject_0, @class.CommonCutLeadGuideArrowDirections_0);
                        }
                    }
                }
                foreach (Class780 class780_1 in list2)
                {
                    if (!smethod_30(class780_1, list_7) && !smethod_13(class780_1.IDrawObject_0) && !class781_0.List_0.Any(class2 => class2.IDrawObject_0.Id == class780_1.IDrawObject_0.Id))
                    {
                        class781_0.List_0.Add(class780_1);
                    }
                }
                return true;
            }
            return false;
        }

        private static List<IDrawObject> smethod_28(IDrawObject idrawObject_1, CommonCutLeadGuideArrowDirections commonCutLeadGuideArrowDirections_0)
        {
            foreach (List<IDrawObject> mAllLoopObject in mAllLoopObjects)
            {
                foreach (IDrawObject item in mAllLoopObject)
                {
                    if (item.Id == idrawObject_1.Id)
                    {
                        return mAllLoopObject;
                    }
                }
            }
            double camCorrectCountourTolerance = CommonConstants.CamCorrectCountourTolerance;
            UnitPoint unitPoint = smethod_19(idrawObject_1, commonCutLeadGuideArrowDirections_0);
            foreach (List<IDrawObject> mAllLoopObject2 in mAllLoopObjects)
            {
                foreach (IDrawObject item2 in mAllLoopObject2)
                {
                    switch (item2.ObjectType)
                    {
                        case CommonEnums.eShape.Curve:
                            {
                                CurveTool curveTool = item2 as CurveTool;
                                if (!unitPoint.IsConnected(curveTool.CurveParam.StartPoint, camCorrectCountourTolerance))
                                {
                                    if (unitPoint.IsConnected(curveTool.CurveParam.EndPoint, camCorrectCountourTolerance))
                                    {
                                        return mAllLoopObject2;
                                    }
                                    break;
                                }
                                return mAllLoopObject2;
                            }
                        case CommonEnums.eShape.Line:
                            {
                                LineTool lineTool = item2 as LineTool;
                                if (!unitPoint.IsConnected(lineTool.LineParam.StartPoint, camCorrectCountourTolerance))
                                {
                                    if (unitPoint.IsConnected(lineTool.LineParam.EndPoint, camCorrectCountourTolerance))
                                    {
                                        return mAllLoopObject2;
                                    }
                                    break;
                                }
                                return mAllLoopObject2;
                            }
                        case CommonEnums.eShape.Arc:
                            {
                                ArcTool arcTool = item2 as ArcTool;
                                if (!unitPoint.IsConnected(arcTool.ArcParam.StartPoint, camCorrectCountourTolerance))
                                {
                                    if (unitPoint.IsConnected(arcTool.ArcParam.EndPoint, camCorrectCountourTolerance))
                                    {
                                        return mAllLoopObject2;
                                    }
                                    break;
                                }
                                return mAllLoopObject2;
                            }
                    }
                }
            }
            return null;
        }

        private static bool smethod_30(Class780 class780_0, List<Class781> list_6)
        {
            if (class780_0.IDrawObject_0.ShapeParam.IsGenerated)
            {
                return false;
            }
            foreach (Class781 item in list_6)
            {
                foreach (Class780 item2 in item.List_0)
                {
                    if (item2.IDrawObject_0.Id == class780_0.IDrawObject_0.Id)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static void smethod_31(Class781 class781_0)
        {
            if (mCommonCutLeadDetail.LeadObjects == null)
            {
                return;
            }
            foreach (Class780 item2 in class781_0.List_0)
            {
                GuideTool guideTool = null;
                if (!item2.Boolean_0 && item2.IDrawObject_0.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
                {
                    guideTool = GuideTool.GetGuide(new GuideParameter(item2.IDrawObject_0, CommonEnums.GuideType.CommonCutLeadDirectionGuide, item2.CommonCutLeadGuideArrowDirections_0));
                    if (guideTool != null)
                    {
                        smethod_12(guideTool);
                    }
                }
                LeadObjectDetail leadObjectDetail = new()
                {
                    LeadGroupId = guid_0,
                    LeadObject = item2.IDrawObject_0,
                    LeadDirectionGuideArrow = guideTool
                };
                LeadObjectDetail item = leadObjectDetail;
                mCommonCutLeadDetail.LeadObjects.Add(item);
                _ = mAllDrawingObjects.Remove(item2.IDrawObject_0);
            }
            _ = smethod_7();
        }

        private static void smethod_32(IDrawObject idrawObject_1, CommonCutLeadGuideArrowDirections commonCutLeadGuideArrowDirections_0)
        {
            if (mCommonCutLeadDetail.LeadObjects == null || idrawObject_1 == null)
            {
                return;
            }
            GuideTool guideTool = null;
            if (!idrawObject_1.ShapeParam.IsGenerated && idrawObject_1.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
            {
                guideTool = GuideTool.GetGuide(new GuideParameter(idrawObject_1, CommonEnums.GuideType.CommonCutLeadDirectionGuide, commonCutLeadGuideArrowDirections_0));
                if (guideTool != null)
                {
                    smethod_12(guideTool);
                }
            }
            LeadObjectDetail leadObjectDetail = new()
            {
                LeadGroupId = guid_0,
                LeadObject = idrawObject_1,
                LeadDirectionGuideArrow = guideTool
            };
            LeadObjectDetail item = leadObjectDetail;
            mCommonCutLeadDetail.LeadObjects.Add(item);
            _ = mAllDrawingObjects.Remove(idrawObject_1);
            _ = smethod_7();
        }

        private static Class781 smethod_33(IDrawObject idrawObject_1, List<Class781> list_6)
        {
            foreach (Class781 item in list_6)
            {
                foreach (Class780 item2 in item.List_0)
                {
                    if (!(item2.IDrawObject_0.Id != idrawObject_1.Id))
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        private static void smethod_34()
        {
            SetNewLeadGroupId();
            (mCurrentCanvas.CurrentCommand as CommonCutLeadPatternSelectionCommand).ModifyCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            GuideTool.RemoveGuideFromCanvas(mCurrentCanvas, CommonEnums.eShape.CommonCutLeadGuide);
        }

    }
}
