using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Point = Avalonia.Point;
using System.Numerics;
using SteelsCAM.CadCam.Scene3D;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.ShapeHelpers
{
    public class Preview3DBevelHelper
    {
        private class Class1308
        {
            [CompilerGenerated]
            private Class1309 class1309_0;

            [CompilerGenerated]
            private List<Class1309> list_0;

            public Class1309 Class1309_0
            {
                [CompilerGenerated]
                get
                {
                    return class1309_0;
                }
                [CompilerGenerated]
                set
                {
                    class1309_0 = value;
                }
            }

            public List<Class1309> List_0
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public Class1308()
            {
                Class1309_0 = new Class1309();
                List_0 = new List<Class1309>();
            }
        }

        private class Class1309
        {
            [CompilerGenerated]
            private List<Class1310> list_0;

            [CompilerGenerated]
            private List<Class1310> list_1;

            [CompilerGenerated]
            private List<Class1310> list_2;

            public List<Class1310> List_0
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public List<Class1310> List_1
            {
                [CompilerGenerated]
                get
                {
                    return list_1;
                }
                [CompilerGenerated]
                set
                {
                    list_1 = value;
                }
            }

            public List<Class1310> List_2
            {
                [CompilerGenerated]
                get
                {
                    return list_2;
                }
                [CompilerGenerated]
                set
                {
                    list_2 = value;
                }
            }

            public Class1309()
            {
                List_1 = new List<Class1310>();
                List_0 = new List<Class1310>();
                List_2 = new List<Class1310>();
            }
        }

        private class Class1310
        {
            [CompilerGenerated]
            private string string_0;

            [CompilerGenerated]
            private IDrawObject idrawObject_0;

            [CompilerGenerated]
            private CommonEnums.eShape eShape_0;

            [CompilerGenerated]
            private IBevel ibevel_0;

            [CompilerGenerated]
            private List<UnitPoint> list_0;

            public string String_0
            {
                [CompilerGenerated]
                get
                {
                    return string_0;
                }
                [CompilerGenerated]
                set
                {
                    string_0 = value;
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

            public CommonEnums.eShape EShape_0
            {
                [CompilerGenerated]
                get
                {
                    return eShape_0;
                }
                [CompilerGenerated]
                set
                {
                    eShape_0 = value;
                }
            }

            public IBevel Bevel
            {
                [CompilerGenerated]
                get
                {
                    return ibevel_0;
                }
                [CompilerGenerated]
                set
                {
                    ibevel_0 = value;
                }
            }

            public List<UnitPoint> Points
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public Class1310()
            {
                Points = new List<UnitPoint>();
                EShape_0 = CommonEnums.eShape.Point;
            }
        }

        private class Class1311
        {
            [CompilerGenerated]
            private CloseShapeTool closeShapeTool_0;

            [CompilerGenerated]
            private List<CloseShapeTool> list_0;

            public CloseShapeTool CloseShapeTool_0
            {
                [CompilerGenerated]
                get
                {
                    return closeShapeTool_0;
                }
                [CompilerGenerated]
                set
                {
                    closeShapeTool_0 = value;
                }
            }

            public List<CloseShapeTool> List_0
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public Class1311()
            {
                List_0 = new List<CloseShapeTool>();
            }
        }

        private class Class1312
        {
            [CompilerGenerated]
            private List<Class1313> list_0;

            [CompilerGenerated]
            private List<List<Class1313>> list_1;

            public List<Class1313> List_0
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public List<List<Class1313>> List_1
            {
                [CompilerGenerated]
                get
                {
                    return list_1;
                }
                [CompilerGenerated]
                set
                {
                    list_1 = value;
                }
            }

            public Class1312()
            {
                List_0 = new List<Class1313>();
                List_1 = new List<List<Class1313>>();
            }
        }

        private class Class1313
        {
            [CompilerGenerated]
            private Point point_0;

            [CompilerGenerated]
            private Point point_1;

            [CompilerGenerated]
            private Point point_2;

            [CompilerGenerated]
            private Class1314 class1314_0;

            public Point Point_0
            {
                [CompilerGenerated]
                get
                {
                    return point_0;
                }
                [CompilerGenerated]
                set
                {
                    point_0 = value;
                }
            }

            public Point Point_1
            {
                [CompilerGenerated]
                get
                {
                    return point_1;
                }
                [CompilerGenerated]
                set
                {
                    point_1 = value;
                }
            }

            public Point Point_2
            {
                [CompilerGenerated]
                get
                {
                    return point_2;
                }
                [CompilerGenerated]
                set
                {
                    point_2 = value;
                }
            }

            public Class1314 Class1314_0
            {
                [CompilerGenerated]
                get
                {
                    return class1314_0;
                }
                [CompilerGenerated]
                set
                {
                    class1314_0 = value;
                }
            }
        }

        private class Class1314
        {
            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private double double_1;

            [CompilerGenerated]
            private double double_2;

            [CompilerGenerated]
            private double double_3;

            [CompilerGenerated]
            private double double_4;

            public double Double_0
            {
                [CompilerGenerated]
                get
                {
                    return double_0;
                }
                [CompilerGenerated]
                set
                {
                    double_0 = value;
                }
            }

            public double Double_1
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

            public double Double_2
            {
                [CompilerGenerated]
                get
                {
                    return double_2;
                }
                [CompilerGenerated]
                set
                {
                    double_2 = value;
                }
            }

            public double Double_3
            {
                [CompilerGenerated]
                get
                {
                    return double_3;
                }
                [CompilerGenerated]
                set
                {
                    double_3 = value;
                }
            }

            public double Double_4
            {
                [CompilerGenerated]
                get
                {
                    return double_4;
                }
                [CompilerGenerated]
                set
                {
                    double_4 = value;
                }
            }
        }

        public class PointsData
        {
            [CompilerGenerated]
            private CommonEnums.eShape eShape_0;

            [CompilerGenerated]
            private List<UnitPoint> list_0;

            public CommonEnums.eShape ObjectType
            {
                [CompilerGenerated]
                get
                {
                    return eShape_0;
                }
                [CompilerGenerated]
                set
                {
                    eShape_0 = value;
                }
            }

            public List<UnitPoint> Points
            {
                [CompilerGenerated]
                get
                {
                    return list_0;
                }
                [CompilerGenerated]
                set
                {
                    list_0 = value;
                }
            }

            public PointsData()
            {
                Points = new List<UnitPoint>();
                ObjectType = CommonEnums.eShape.Point;
            }
        }

        private static double double_0;

        private static CAMShapeTool camshapeTool_0;

        private static Class1308 class1308_0;

        private static string string_0;

        private static string string_1;

        private static List<string> list_0;

        private static double double_1;

        private static bool bool_0 = false;

        private static bool bool_1 = false;

        public static bool ValidAdjacentEdges = true;

        [CompilerGenerated]
        private static Class1311 class1311_0;

        [CompilerGenerated]
        private static Class1311 class1311_1;

        [CompilerGenerated]
        private static Class1311 class1311_2;

        [CompilerGenerated]
        private static CommonCanvas wpfcommonCanvas_0;

        [CompilerGenerated]
        private static bool bool_2;

        [CompilerGenerated]
        private static bool bool_3;

        private static Class1311 mSideBevelCamShape
        {
            [CompilerGenerated]
            get
            {
                return class1311_0;
            }
            [CompilerGenerated]
            set
            {
                class1311_0 = value;
            }
        }

        private static Class1311 mTopBevelCamShape
        {
            [CompilerGenerated]
            get
            {
                return class1311_1;
            }
            [CompilerGenerated]
            set
            {
                class1311_1 = value;
            }
        }

        private static Class1311 mBottomBevelCamShape
        {
            [CompilerGenerated]
            get
            {
                return class1311_2;
            }
            [CompilerGenerated]
            set
            {
                class1311_2 = value;
            }
        }

        private static CommonCanvas mCurrentCanvas
        {
            [CompilerGenerated]
            get
            {
                return wpfcommonCanvas_0;
            }
            [CompilerGenerated]
            set
            {
                wpfcommonCanvas_0 = value;
            }
        }

        public static bool IsTopBevelProper
        {
            [CompilerGenerated]
            get
            {
                return bool_2;
            }
            [CompilerGenerated]
            set
            {
                bool_2 = value;
            }
        }

        public static bool IsBottomBevelProper
        {
            [CompilerGenerated]
            get
            {
                return bool_3;
            }
            [CompilerGenerated]
            set
            {
                bool_3 = value;
            }
        }

        public static void Initialize3DPreview(CommonCanvas wpfcommonCanvas_1, CAMShapeTool camshapeTool_1, int int_0, double double_2, List<string> list_1, double double_3)
        {
            list_0 = list_1;
            smethod_0(wpfcommonCanvas_1, camshapeTool_1, int_0, double_2, double_3);
        }

        public static void GeneratePreviewDataOnDemand(IBevel ibevel_0)
        {
            smethod_2(ibevel_0);
        }

        public static void Dispose()
        {
            camshapeTool_0 = null;
            mCurrentCanvas = null;
            class1308_0 = null;
        }

        public static List<CAMShapeTool> GetCamShapes(CAMShapeTool camshapeTool_1, ref List<List<PointsData>> list_1, ref List<List<List<PointsData>>> list_2)
        {
            CAMShapeTool cAMShapeTool = ShapeHelper.CloneCamShapeWithSameId(camshapeTool_1);
            if (LoopHelper.HasLoops(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))
            {
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                if (list != null)
                {
                    cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(list.ToList());
                }
                LoopHelper.DeleteLoopsAutomaticIncludingBevel(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer);
                list = ShapeHelper.ArrangeShapesInContinuousOrder(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                if (list != null)
                {
                    cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(list.ToList());
                }
                ShapeHelper.ConvertCurveToArc(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, bool_0: true);
            }
            mSideBevelCamShape = new Class1311();
            mTopBevelCamShape = new Class1311();
            mBottomBevelCamShape = new Class1311();
            int int_ = 0;
            if (!BevelShapeHelper.IsBevelAppliedOnEdges(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))
            {
                int_ = 2;
            }
            smethod_5(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, int_);
            for (int i = 0; i < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[i];
                if (closeShapeTool != null)
                {
                    int_ = 0;
                    if (!BevelShapeHelper.IsBevelAppliedOnEdges(closeShapeTool))
                    {
                        int_ = 2;
                    }
                    smethod_5(closeShapeTool, int_);
                }
            }
            List<CloseShapeTool> list2 = new();
            list2.Add(mSideBevelCamShape.CloseShapeTool_0.Clone() as CloseShapeTool);
            list2.AddRange(mSideBevelCamShape.List_0.Select((CloseShapeTool closeShapeTool2) => closeShapeTool2.Clone() as CloseShapeTool));
            CAMShapeTool item = new(list2, null, null, null, bool_0: true);
            List<CloseShapeTool> list3 = new();
            list3.Add(mTopBevelCamShape.CloseShapeTool_0.Clone() as CloseShapeTool);
            list3.AddRange(mTopBevelCamShape.List_0.Select((CloseShapeTool closeShapeTool2) => closeShapeTool2.Clone() as CloseShapeTool));
            CAMShapeTool cAMShapeTool2 = new(list3, null, null, null, bool_0: true);
            if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
            {
                cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer = list3[0];
                cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects = list3.Skip(1).ToList();
            }
            List<CloseShapeTool> list4 = new();
            list4.Add(mBottomBevelCamShape.CloseShapeTool_0.Clone() as CloseShapeTool);
            list4.AddRange(mBottomBevelCamShape.List_0.Select((CloseShapeTool closeShapeTool2) => closeShapeTool2.Clone() as CloseShapeTool));
            CAMShapeTool item2 = new(list4, null, null, null, bool_0: true);
            class1308_0 = new Class1308();
            bool flag;
            if (flag = smethod_7(mSideBevelCamShape.CloseShapeTool_0, mTopBevelCamShape.CloseShapeTool_0, mBottomBevelCamShape.CloseShapeTool_0))
            {
                for (int num = 0; num < mSideBevelCamShape.List_0.Count; num++)
                {
                    CloseShapeTool closeShapeTool_ = mSideBevelCamShape.List_0[num];
                    CloseShapeTool closeShapeTool_2 = mTopBevelCamShape.List_0[num];
                    CloseShapeTool closeShapeTool_3 = mBottomBevelCamShape.List_0[num];
                    if (!(flag = smethod_7(closeShapeTool_, closeShapeTool_2, closeShapeTool_3)))
                    {
                        break;
                    }
                }
            }
            if (flag && class1308_0 != null)
            {
                List<List<PointsData>> list5 = new();
                List<List<List<PointsData>>> list6 = new();
                List<PointsData> item3 = smethod_10(class1308_0.Class1309_0.List_1);
                List<PointsData> item4 = smethod_10(class1308_0.Class1309_0.List_0);
                List<PointsData> item5 = smethod_10(class1308_0.Class1309_0.List_2);
                list5.Add(item3);
                list5.Add(item4);
                list5.Add(item5);
                for (int num2 = 0; num2 < class1308_0.List_0.Count; num2++)
                {
                    Class1309 @class = class1308_0.List_0[num2];
                    item3 = smethod_10(@class.List_1);
                    item4 = smethod_10(@class.List_0);
                    item5 = smethod_10(@class.List_2);
                    List<List<PointsData>> list7 = new();
                    list7.Add(item3);
                    list7.Add(item4);
                    list7.Add(item5);
                    list6.Add(list7);
                }
                list_1 = list5;
                list_2 = list6;
            }
            mSideBevelCamShape = null;
            mTopBevelCamShape = null;
            mBottomBevelCamShape = null;
            List<CAMShapeTool> list8 = new();
            list8.Add(item);
            list8.Add(cAMShapeTool2);
            list8.Add(item2);
            return list8;
        }

        internal static ViewportCamera GetDefaultPerspectiveCamera() =>
            new(new(2521.148f, -1432.062f, 615.151f), new(-2093.643f, 1575.211f, -752.092f),
                new(-0.2f, 0.2f, 1), FieldOfView: 60);

        private static void smethod_0(CommonCanvas wpfcommonCanvas_1, CAMShapeTool camshapeTool_1, int int_0, double double_2, double double_3)
        {
            mCurrentCanvas = wpfcommonCanvas_1;
            double_1 = double_2;
            double_0 = double_3;
            camshapeTool_0 = ShapeHelper.CloneCamShapeWithSameId(camshapeTool_1);
            camshapeTool_0.Move(new UnitPoint(0.0 - camshapeTool_0.BoundingBoxCenter.X, 0.0 - camshapeTool_0.BoundingBoxCenter.Y));
            camshapeTool_0.UpdateMeasurementsAndLocation();
            smethod_23(camshapeTool_1);
            if (LoopHelper.HasLoops(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer))
            {
                List<IDrawObject> list = ShapeHelper.ArrangeShapesInContinuousOrder(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                if (list != null)
                {
                    camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(list.ToList());
                }
                LoopHelper.DeleteLoopsAutomaticIncludingBevel(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
                list = ShapeHelper.ArrangeShapesInContinuousOrder(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, CommonEnums.eArc3PDirection.kCW, bool_0: true);
                if (list != null)
                {
                    camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Clear();
                    camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.AddRange(list.ToList());
                }
                ShapeHelper.ConvertCurveToArc(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects, bool_0: true);
            }
            smethod_61(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
            for (int i = 0; i < camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                smethod_61(camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects[i]);
            }
            smethod_1(int_0);
        }

        private static void smethod_1(int int_0)
        {
            try
            {
                CAMShapeTool camshapeTool_ = ShapeHelper.CloneCamShapeWithSameId(camshapeTool_0);
                smethod_4(camshapeTool_, null, int_0);
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void smethod_2(IBevel ibevel_0)
        {
            try
            {
                if (camshapeTool_0 != null)
                {
                    int int_ = 0;
                    CAMShapeTool camshapeTool_ = ShapeHelper.CloneCamShapeWithSameId(camshapeTool_0);
                    if (ibevel_0 != null)
                    {
                        int_ = ibevel_0.AppliedOn;
                        smethod_3(ref camshapeTool_, ibevel_0);
                    }
                    smethod_4(camshapeTool_, ibevel_0, int_);
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void smethod_3(ref CAMShapeTool camshapeTool_1, IBevel ibevel_0)
        {
            if (camshapeTool_1 == null || ibevel_0 == null)
            {
                return;
            }
            ibevel_0.OffsetTopBevel = true;
            ibevel_0.OffsetBottomBevel = true;
            CloseShapeTool closeShapeTool = null;
            switch (ibevel_0.AppliedOn)
            {
                case 0:
                    if (!string.IsNullOrEmpty(string_0))
                    {
                        closeShapeTool = smethod_26(camshapeTool_1);
                        if (closeShapeTool == null)
                        {
                            break;
                        }
                        int num = 0;
                        IDrawObject drawObject3;
                        while (true)
                        {
                            if (num < closeShapeTool.CloseShapeParam.DrawingObjects.Count)
                            {
                                drawObject3 = closeShapeTool.CloseShapeParam.DrawingObjects[num];
                                if (drawObject3 != null && !(drawObject3.Id != string_1))
                                {
                                    break;
                                }
                                num++;
                                continue;
                            }
                            return;
                        }
                        drawObject3.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ibevel_0);
                    }
                    else
                    {
                        if (list_0 == null)
                        {
                            break;
                        }
                        using List<string>.Enumerator enumerator = list_0.GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            Func<IDrawObject, bool> func = null;
                            string string_0 = enumerator.Current;
                            List<IDrawObject> drawingObjects = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                            func = (IDrawObject x) => x.Id == string_0;
                            IDrawObject drawObject4 = drawingObjects.Where(func).FirstOrDefault();
                            if (drawObject4 == null)
                            {
                                for (int num2 = 0; num2 < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; num2++)
                                {
                                    CloseShapeTool closeShapeTool3 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[num2];
                                    if (closeShapeTool3 != null)
                                    {
                                        drawObject4 = closeShapeTool3.CloseShapeParam.DrawingObjects.Where((IDrawObject x) => x.Id == string_0).FirstOrDefault();
                                        if (drawObject4 != null)
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                            if (drawObject4 != null)
                            {
                                drawObject4.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ibevel_0);
                            }
                        }
                        break;
                    }
                    break;
                case 1:
                    {
                        closeShapeTool = smethod_26(camshapeTool_1);
                        if (closeShapeTool == null)
                        {
                            break;
                        }
                        for (int num3 = 0; num3 < closeShapeTool.CloseShapeParam.DrawingObjects.Count; num3++)
                        {
                            IDrawObject drawObject5 = closeShapeTool.CloseShapeParam.DrawingObjects[num3];
                            if (drawObject5 != null)
                            {
                                drawObject5.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ibevel_0);
                            }
                        }
                        break;
                    }
                case 2:
                    {
                        for (int i = 0; i < camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count; i++)
                        {
                            IDrawObject drawObject = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects[i];
                            if (drawObject != null)
                            {
                                drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ibevel_0);
                            }
                        }
                        for (int j = 0; j < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
                        {
                            CloseShapeTool closeShapeTool2 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[j];
                            if (closeShapeTool2 == null)
                            {
                                continue;
                            }
                            for (int k = 0; k < closeShapeTool2.CloseShapeParam.DrawingObjects.Count; k++)
                            {
                                IDrawObject drawObject2 = closeShapeTool2.CloseShapeParam.DrawingObjects[k];
                                if (drawObject2 != null)
                                {
                                    drawObject2.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(ibevel_0);
                                }
                            }
                        }
                        break;
                    }
            }
        }

        private static void smethod_4(CAMShapeTool camshapeTool_1, IBevel ibevel_0, int int_0)
        {
            mSideBevelCamShape = new Class1311();
            mTopBevelCamShape = new Class1311();
            mBottomBevelCamShape = new Class1311();
            smethod_5(camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer, int_0);
            for (int i = 0; i < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i];
                if (closeShapeTool != null)
                {
                    smethod_5(closeShapeTool, int_0);
                }
            }
            if (smethod_32(ibevel_0))
            {
                class1308_0 = new Class1308();
                if (smethod_7(mSideBevelCamShape.CloseShapeTool_0, mTopBevelCamShape.CloseShapeTool_0, mBottomBevelCamShape.CloseShapeTool_0))
                {
                    for (int j = 0; j < mSideBevelCamShape.List_0.Count; j++)
                    {
                        CloseShapeTool closeShapeTool_ = mSideBevelCamShape.List_0[j];
                        CloseShapeTool closeShapeTool_2 = mTopBevelCamShape.List_0[j];
                        CloseShapeTool closeShapeTool_3 = mBottomBevelCamShape.List_0[j];
                        if (!smethod_7(closeShapeTool_, closeShapeTool_2, closeShapeTool_3))
                        {
                            break;
                        }
                    }
                }
            }
            mSideBevelCamShape = null;
            mTopBevelCamShape = null;
            mBottomBevelCamShape = null;
        }

        private static void smethod_5(CloseShapeTool closeShapeTool_0, int int_0)
        {
            bool isInsideOffset = closeShapeTool_0.IsOuterShape ? true : false;
            CloseShapeTool closeShapeTool = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
            CloseShapeTool closeShapeTool2 = null;
            closeShapeTool2 = (!bool_1) ? closeShapeTool : (closeShapeTool.ReverseOffset(double_0, isInsideOffset, closeShapeTool) as CloseShapeTool);
            CloseShapeTool closeShapeTool3 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool2);
            List<IDrawObject> drawingObjects = closeShapeTool3.CloseShapeParam.DrawingObjects;
            drawingObjects = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            while (drawingObjects.First().ShapeParam.IsGenerated)
            {
                int num = drawingObjects.IndexOf(drawingObjects.First());
                num++;
                List<IDrawObject> list = new();
                list.AddRange(drawingObjects.Skip(num));
                list.AddRange(drawingObjects.Take(num));
                drawingObjects = list;
            }
            CommonEnums.eArc3PDirection eArc3PDirection_ = (!closeShapeTool_0.IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
            drawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, eArc3PDirection_);
            closeShapeTool3.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool3.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
            smethod_30(closeShapeTool3, BevelCuttingType.Side);
            CloseShapeTool closeShapeTool4 = closeShapeTool3.Clone() as CloseShapeTool;
            List<IDrawObject> collection = drawingObjects.CloneWithSameId();
            closeShapeTool4.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool4.CloseShapeParam.DrawingObjects.AddRange(collection);
            CloseShapeTool closeShapeTool5 = closeShapeTool3.Clone() as CloseShapeTool;
            List<IDrawObject> collection2 = drawingObjects.CloneWithSameId();
            closeShapeTool5.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool5.CloseShapeParam.DrawingObjects.AddRange(collection2);
            switch (int_0)
            {
                case 0:
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool3);
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(closeShapeTool4, smethod_6);
                    GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurvesWithFunc(closeShapeTool5, smethod_6);
                    smethod_12(closeShapeTool4, closeShapeTool3, BevelCuttingType.Top, eArc3PDirection_);
                    smethod_12(closeShapeTool5, closeShapeTool3, BevelCuttingType.Bottom, eArc3PDirection_);
                    break;
                case 1:
                case 2:
                    smethod_11(closeShapeTool4, BevelCuttingType.Top, eArc3PDirection_);
                    smethod_11(closeShapeTool5, BevelCuttingType.Bottom, eArc3PDirection_);
                    break;
            }
            smethod_61(closeShapeTool4);
            smethod_61(closeShapeTool5);
        }

        private static bool smethod_6(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ShapeParam.Bevel == null)
            {
                return true;
            }
            return idrawObject_0.ShapeParam.Bevel.AppliedOn != 0;
        }

        private static bool smethod_7(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, CloseShapeTool closeShapeTool_2)
        {
            bool bool_ = false;
            bool bool_2 = false;
            Class1309 @class = new();
            List<IDrawObject> list = new();
            List<IDrawObject> list2 = new();
            smethod_31(ref closeShapeTool_0, ref closeShapeTool_1, ref closeShapeTool_2);
            for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
                if (drawObject != null)
                {
                    Class1310 class2 = new();
                    class2.String_0 = drawObject.Id;
                    class2.IDrawObject_0 = drawObject;
                    class2.Points.AddRange(smethod_27(drawObject));
                    class2.Bevel = drawObject.ShapeParam.Bevel;
                    class2.EShape_0 = drawObject.ObjectType;
                    @class.List_1.Add(class2);
                    class2 = smethod_8(closeShapeTool_1, drawObject, @class.List_1, @class.List_0, list, ref bool_);
                    if (class2 != null && class2.Points.Count > 0)
                    {
                        @class.List_0.Add(class2);
                    }
                    class2 = smethod_8(closeShapeTool_2, drawObject, @class.List_1, @class.List_2, list2, ref bool_2);
                    if (class2 != null && class2.Points.Count > 0)
                    {
                        @class.List_2.Add(class2);
                    }
                }
            }
            list.ForEach((IDrawObject idrawObject_0) =>
            {
                closeShapeTool_1.CloseShapeParam.DrawingObjects.Remove(idrawObject_0);
            });
            smethod_9(list, @class.List_0, closeShapeTool_1, closeShapeTool_0, @class.List_1, @class.List_2);
            list2.ForEach((IDrawObject idrawObject_0) =>
            {
                closeShapeTool_2.CloseShapeParam.DrawingObjects.Remove(idrawObject_0);
            });
            smethod_9(list2, @class.List_2, closeShapeTool_2, closeShapeTool_0, @class.List_1, @class.List_0);
            if (closeShapeTool_0.IsOuterShape)
            {
                class1308_0.Class1309_0 = @class;
            }
            else
            {
                class1308_0.List_0.Add(@class);
            }
            if (bool_ && bool_2)
            {
                return true;
            }
            if (!bool_)
            {
                IsTopBevelProper = false;
                return false;
            }
            if (!bool_2)
            {
                IsBottomBevelProper = false;
                return false;
            }
            return false;
        }

        private static Class1310 smethod_8(CloseShapeTool closeShapeTool_0, IDrawObject idrawObject_0, List<Class1310> list_1, List<Class1310> list_2, List<IDrawObject> list_3, ref bool bool_4)
        {
            Class1310 @class = new();
            IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id).FirstOrDefault();
            if (!bool_4)
            {
                bool_4 = smethod_39(idrawObject_0, drawObject);
            }
            if (drawObject != null)
            {
                @class.String_0 = drawObject.Id;
                @class.IDrawObject_0 = drawObject;
                @class.EShape_0 = drawObject.ObjectType;
                ShapeHelper.OrderShape(idrawObject_0, drawObject);
                list_3.Add(drawObject);
                if (idrawObject_0.ObjectType == drawObject.ObjectType)
                {
                    List<UnitPoint> list = smethod_27(drawObject);
                    if (list_1.Last().Points.Count != list.Count)
                    {
                        @class = smethod_24(idrawObject_0, drawObject);
                    }
                    else
                    {
                        @class.Points.AddRange(list);
                    }
                }
                else
                {
                    @class = smethod_24(idrawObject_0, drawObject);
                }
            }
            else
            {
                @class.String_0 = idrawObject_0.Id;
                @class.IDrawObject_0 = idrawObject_0;
                Class1310 class2 = list_2.LastOrDefault();
                if (class2 != null && class2.Points != null && class2.Points.Count > 0)
                {
                    UnitPoint item = class2.Points.Last();
                    int count = list_1.Last().Points.Count;
                    for (int num = 0; num < count; num++)
                    {
                        @class.Points.Add(item);
                    }
                }
            }
            return @class;
        }

        private static void smethod_9(List<IDrawObject> list_1, List<Class1310> list_2, CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<Class1310> list_3, List<Class1310> list_4)
        {
            for (int i = 0; i < list_1.Count; i++)
            {
                IDrawObject idrawObject_0 = list_1[i];
                int index = (i + 1) % list_1.Count;
                IDrawObject idrawObject_1 = list_1[index];
                if (ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1, bool_0: false, bool_1: true))
                {
                    continue;
                }
                IDrawObject drawObject = ShapeHelper.smethod_52(idrawObject_0, bool_0: false, bool_1: true, closeShapeTool_0.CloseShapeParam.DrawingObjects);
                if (drawObject == null || !ShapeHelper.IsObjectsConnected(drawObject, idrawObject_1, bool_0: false, bool_1: true))
                {
                    continue;
                }
                int num = list_2.ToList().IndexOf(list_2.Where((Class1310 class1310_0) => class1310_0.String_0 == idrawObject_1.Id).FirstOrDefault());
                if (num == -1)
                {
                    continue;
                }
                int int_ = list_3.ToList().IndexOf(list_3.Where((Class1310 class1310_0) => class1310_0.String_0 == idrawObject_1.Id).FirstOrDefault());
                int_ = ShapeHelper.GetPreviousIndex(int_, list_3.Count);
                if (int_ == -1)
                {
                    continue;
                }
                int int_2 = list_4.ToList().IndexOf(list_4.Where((Class1310 class1310_0) => class1310_0.String_0 == idrawObject_1.Id).FirstOrDefault());
                int_2 = ShapeHelper.GetPreviousIndex(int_2, list_4.Count);
                if (int_2 != -1)
                {
                    List<UnitPoint> list = smethod_27(drawObject);
                    Class1310 @class = new();
                    @class.String_0 = drawObject.Id;
                    @class.IDrawObject_0 = drawObject;
                    @class.Points = list;
                    @class.EShape_0 = drawObject.ObjectType;
                    Class1310 item = @class;
                    list_2.Insert(num, item);
                    UnitPoint item2 = list_3[int_].Points.Last();
                    UnitPoint item3 = list_4[int_2].Points.Last();
                    Class1310 class2 = new();
                    Class1310 class3 = new();
                    for (int num2 = 0; num2 < list.Count; num2++)
                    {
                        class2.Points.Add(item2);
                        class3.Points.Add(item3);
                    }
                    IDrawObject drawObject2 = closeShapeTool_1.CloseShapeParam.DrawingObjects.Where((IDrawObject drawObject3) => drawObject3.Id == idrawObject_0.Id).FirstOrDefault();
                    if (drawObject2 != null)
                    {
                        class2.Bevel = drawObject2.ShapeParam.Bevel;
                    }
                    int nextIndex = ShapeHelper.GetNextIndex(int_, list_3.Count);
                    list_3.Insert(nextIndex, class2);
                    int nextIndex2 = ShapeHelper.GetNextIndex(int_2, list_4.Count);
                    list_4.Insert(nextIndex2, class3);
                }
            }
        }

        private static List<PointsData> smethod_10(List<Class1310> list_1)
        {
            List<PointsData> list = new();
            for (int i = 0; i < list_1.Count; i++)
            {
                Class1310 @class = list_1[i];
                if (@class != null)
                {
                    PointsData pointsData = new();
                    pointsData.Points.AddRange(@class.Points);
                    pointsData.ObjectType = @class.EShape_0;
                    list.Add(pointsData);
                }
            }
            return list;
        }

        private static void smethod_11(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            double offsetBy = 0.0;
            IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects.First();
            if (drawObject != null && drawObject.ShapeParam.Bevel != null)
            {
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Top:
                        offsetBy = smethod_25(drawObject.ShapeParam.Bevel.TopAngle, drawObject.ShapeParam.Bevel.TopHeight);
                        break;
                    case BevelCuttingType.Bottom:
                        offsetBy = smethod_25(drawObject.ShapeParam.Bevel.BottomAngle, drawObject.ShapeParam.Bevel.BottomHeight);
                        break;
                }
                bool offsetInside = closeShapeTool_0.IsOuterShape ? true : false;
                OffsetShape offsetShape = new();
                offsetShape.OffsetBy = offsetBy;
                offsetShape.OffsetInside = offsetInside;
                OffsetShape offsetShape_ = offsetShape;
                CloseShapeTool closeShapeTool_1 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
                ShapeHelper.ReverseOffsetCloseShape(ref closeShapeTool_1, offsetShape_);
                if (closeShapeTool_1 != null)
                {
                    List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                    drawingObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawingObjects, eArc3PDirection_0, bool_0: true);
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                    closeShapeTool_0.UpdateMeasurementsAndLocation();
                }
                smethod_30(closeShapeTool_0, bevelCuttingType_0);
            }
            else
            {
                smethod_30(closeShapeTool_0, bevelCuttingType_0);
            }
        }

        private static void smethod_12(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, BevelCuttingType bevelCuttingType_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            double offsetBy = 0.0;
            bool flag = closeShapeTool_0.IsOuterShape ? true : false;
            List<IDrawObject> list = new();
            List<IDrawObject> list2 = new();
            for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
                if (drawObject == null)
                {
                    continue;
                }
                if (drawObject.ShapeParam.Bevel == null)
                {
                    list.Add(drawObject);
                    continue;
                }
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Top:
                        if (drawObject.ShapeParam.Bevel.TopAngle != 0.0 && drawObject.ShapeParam.Bevel.TopHeight != 0.0)
                        {
                            offsetBy = smethod_25(drawObject.ShapeParam.Bevel.TopAngle, drawObject.ShapeParam.Bevel.TopHeight);
                            goto default;
                        }
                        list.Add(drawObject);
                        continue;
                    case BevelCuttingType.Bottom:
                        if (drawObject.ShapeParam.Bevel.BottomAngle == 0.0 || drawObject.ShapeParam.Bevel.BottomHeight == 0.0)
                        {
                            break;
                        }
                        offsetBy = smethod_25(drawObject.ShapeParam.Bevel.BottomAngle, drawObject.ShapeParam.Bevel.BottomHeight);
                        goto default;
                    default:
                        {
                            if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
                            {
                                list.Add(drawObject);
                                list2.Add(drawObject);
                                continue;
                            }
                            IDrawObject drawObject2 = drawObject.Offset(offsetBy, flag, closeShapeTool_0);
                            if (drawObject2 == null && drawObject.ObjectType == CommonEnums.eShape.Curve)
                            {
                                drawObject2 = LineTool.GetLine(new LineParameter((drawObject as CurveTool).CurveParam.StartPoint, (drawObject as CurveTool).CurveParam.EndPoint));
                            }
                            if (drawObject2 != null)
                            {
                                ShapeHelper.OrderShape(drawObject, drawObject2);
                                ShapeHelper.AssignExistingObjectId(drawObject, drawObject2);
                                drawObject2 = OneBlastingHelper.smethod_15(drawObject2, closeShapeTool_1.CloseShapeParam.DrawingObjects);
                                if (drawObject2 != null)
                                {
                                    list.Add(drawObject2);
                                    list2.Add(drawObject2);
                                }
                            }
                            continue;
                        }
                }
                list.Add(drawObject);
            }
            if (list2 != null && list2.Count > 0)
            {
                OneBlastingHelper.smethod_14(list2, closeShapeTool_1.CloseShapeParam.DrawingObjects);
            }
            List<IDrawObject> list_ = flag ? smethod_19(list, closeShapeTool_0.CloseShapeParam.DrawingObjects, flag, eArc3PDirection_0) : smethod_14(list, closeShapeTool_0.CloseShapeParam.DrawingObjects, flag, eArc3PDirection_0);
            if (list_ != null)
            {
                smethod_20(ref list_);
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_);
            }
            closeShapeTool_0.UpdateMeasurementsAndLocation();
            smethod_30(closeShapeTool_0, bevelCuttingType_0);
        }

        private static List<IDrawObject> smethod_14(List<IDrawObject> list_1, List<IDrawObject> list_2, bool bool_4, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            IDrawObject drawObject = null;
            List<IDrawObject> list = null;
            List<IDrawObject> list2 = new();
            double double_ = 0.0;
            int num = 0;
            while (true)
            {
                if (num < list_1.Count)
                {
                    int num2 = (num + 1) % list_1.Count;
                    IDrawObject drawObject2 = list_1[num];
                    IDrawObject drawObject3 = list_1[num2];
                    if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject3.ObjectType == CommonEnums.eShape.Line)
                    {
                        LineTool lineTool = drawObject2.Clone() as LineTool;
                        ShapeHelper.AssignExistingObjectId(drawObject2, lineTool);
                        LineTool lineTool2 = drawObject3.Clone() as LineTool;
                        ShapeHelper.AssignExistingObjectId(drawObject3, lineTool2);
                        if (list_2[num].ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter lineParameter = (LineParameter)list_2[num].ShapeParam;
                            list = MeetLines(lineTool, lineTool2, double_, bool_4, lineParameter.EndPoint, eArc3PDirection_0);
                        }
                        else if (list_2[num].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveParameter curveParameter = (CurveParameter)list_2[num].ShapeParam;
                            list = MeetLines(lineTool, lineTool2, double_, bool_4, curveParameter.EndPoint, eArc3PDirection_0);
                        }
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject3.ObjectType == CommonEnums.eShape.Curve)
                    {
                        LineTool lineTool3 = drawObject2.Clone() as LineTool;
                        ShapeHelper.AssignExistingObjectId(drawObject2, lineTool3);
                        CurveTool curveTool = drawObject3.Clone() as CurveTool;
                        ShapeHelper.AssignExistingObjectId(drawObject3, curveTool);
                        if (list_2[num].ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter lineParameter2 = (LineParameter)list_2[num].ShapeParam;
                            list = MeetLineCurve(lineTool3, curveTool, double_, bool_4, lineParameter2.EndPoint, eArc3PDirection_0);
                        }
                        else if (list_2[num].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveParameter curveParameter2 = (CurveParameter)list_2[num].ShapeParam;
                            list = MeetLineCurve(lineTool3, curveTool, double_, bool_4, curveParameter2.EndPoint, eArc3PDirection_0);
                        }
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Curve && drawObject3.ObjectType == CommonEnums.eShape.Line)
                    {
                        CurveTool curveTool2 = drawObject2.Clone() as CurveTool;
                        ShapeHelper.AssignExistingObjectId(drawObject2, curveTool2);
                        LineTool lineTool4 = drawObject3.Clone() as LineTool;
                        ShapeHelper.AssignExistingObjectId(drawObject3, lineTool4);
                        if (list_2[num].ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter lineParameter3 = (LineParameter)list_2[num].ShapeParam;
                            list = (drawObject == null) ? MeetCurveLine(curveTool2, lineTool4, double_, bool_4, lineParameter3.EndPoint, eArc3PDirection_0) : MeetCurveLine(drawObject as CurveTool, lineTool4, double_, bool_4, lineParameter3.EndPoint, eArc3PDirection_0);
                        }
                        else if (list_2[num].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveParameter curveParameter3 = (CurveParameter)list_2[num].ShapeParam;
                            list = (drawObject == null) ? MeetCurveLine(curveTool2, lineTool4, double_, bool_4, curveParameter3.EndPoint, eArc3PDirection_0) : MeetCurveLine(drawObject as CurveTool, lineTool4, double_, bool_4, curveParameter3.EndPoint, eArc3PDirection_0);
                        }
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Curve && drawObject3.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveTool curveTool3 = drawObject2.Clone() as CurveTool;
                        ShapeHelper.AssignExistingObjectId(drawObject2, curveTool3);
                        CurveTool curveTool4 = drawObject3.Clone() as CurveTool;
                        ShapeHelper.AssignExistingObjectId(drawObject3, curveTool4);
                        if (list_2[num].ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter lineParameter4 = (LineParameter)list_2[num].ShapeParam;
                            list = MeetCurveCurve(curveTool3, curveTool4, double_, bool_4, lineParameter4.EndPoint, eArc3PDirection_0);
                        }
                        else if (list_2[num].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveParameter curveParameter4 = (CurveParameter)list_2[num].ShapeParam;
                            list = MeetCurveCurve(curveTool3, curveTool4, double_, bool_4, curveParameter4.EndPoint, eArc3PDirection_0);
                        }
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Circle && drawObject3.ObjectType == CommonEnums.eShape.Circle)
                    {
                        if (list == null)
                        {
                            list = new List<IDrawObject>();
                        }
                        list.Add(drawObject2);
                        list.Add(drawObject3);
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Ellipse && drawObject3.ObjectType == CommonEnums.eShape.Ellipse)
                    {
                        if (list == null)
                        {
                            list = new List<IDrawObject>();
                        }
                        list.Add(drawObject2);
                        list.Add(drawObject3);
                    }
                    if (list == null || list.Count <= 0)
                    {
                        break;
                    }
                    if (num > 0)
                    {
                        UnitPoint[] array = list[0].ShapeParam.Points;
                        if (drawObject2.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject2.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            array = new UnitPoint[3]
                            {
                                drawObject.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            };
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = drawObject.ShapeParam.Points[0];
                        }
                        list[0].ShapeParam.Points = array;
                    }
                    if (list.Count == 2)
                    {
                        list2.Add(list[0]);
                    }
                    else if (list.Count > 2)
                    {
                        for (int i = 0; i < list.Count - 1; i++)
                        {
                            list2.Add(list[i]);
                        }
                    }
                    drawObject = list.Last();
                    if (num2 == 0)
                    {
                        IDrawObject drawObject4 = list2.First();
                        UnitPoint[] array2 = drawObject4.ShapeParam.Points;
                        if (drawObject4.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject4.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            array2 = new UnitPoint[3]
                            {
                                drawObject.ShapeParam.Points[2],
                                array2[1],
                                array2[0]
                            };
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref array2[0];
                            reference2 = drawObject.ShapeParam.Points[0];
                        }
                        drawObject4.ShapeParam.Points = array2;
                    }
                    num++;
                    continue;
                }
                return list2;
            }
            return null;
        }

        public static List<IDrawObject> MeetLines(LineTool lineTool_0, LineTool lineTool_1, double double_2, bool bool_4, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = new();
            if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool_0.LineParam.EndPoint = lineTool_1.LineParam.StartPoint;
                list.Add(lineTool_0);
                list.Add(lineTool_1);
                return list;
            }
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, ref unitPoint_1, bool_0: true, bool_1: true))
            {
                bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = LineHelper.IsPointInLine(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    lineTool_0.LineParam.EndPoint = unitPoint_1;
                    lineTool_1.LineParam.StartPoint = unitPoint_1;
                    if (lineTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool_0.LineParam.Bevel = null;
                        lineTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (lineTool_1.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool_1.LineParam.Bevel = null;
                        lineTool_1.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(lineTool_0);
                    list.Add(lineTool_1);
                }
                else if (flag)
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    bool flag3 = IntersectionHelper.smethod_10(lineTool_0, drawObject.ShapeParam.Points.First());
                    bool flag4 = IntersectionHelper.smethod_10(lineTool_0, drawObject.ShapeParam.Points.Last());
                    if (flag3 && flag4)
                    {
                        lineTool_0.LineParam.EndPoint = lineTool_1.LineParam.StartPoint;
                        list.Add(lineTool_0);
                        list.Add(lineTool_1);
                    }
                    else
                    {
                        list.Add(lineTool_0);
                        list.Add(drawObject);
                        list.Add(lineTool_1);
                    }
                }
                else if (flag2)
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    bool flag5 = IntersectionHelper.smethod_10(lineTool_1, drawObject2.ShapeParam.Points.First());
                    bool flag6 = IntersectionHelper.smethod_10(lineTool_1, drawObject2.ShapeParam.Points.Last());
                    if (flag5 && flag6)
                    {
                        lineTool_1.LineParam.StartPoint = lineTool_0.LineParam.EndPoint;
                        list.Add(lineTool_0);
                        list.Add(lineTool_1);
                    }
                    else
                    {
                        list.Add(lineTool_0);
                        list.Add(drawObject2);
                        list.Add(lineTool_1);
                    }
                }
                else
                {
                    if (double_2 == 0.0)
                    {
                        double num = PointHelper.Distance(unitPoint_0, lineTool_0.LineParam.EndPoint);
                        double num2 = PointHelper.Distance(unitPoint_0, lineTool_1.LineParam.StartPoint);
                        if (num.RoundToSmallPrecision().EqualsInPrecision4(num2.RoundToSmallPrecision()))
                        {
                            double_2 = num.RoundToSmallPrecision();
                        }
                    }
                    if (double_2 > 0.0)
                    {
                        LineTool line = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                        List<IDrawObject> list2 = new();
                        list2.Add(lineTool_0);
                        list2.Add(line);
                        list2.Add(lineTool_1);
                        IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(list2);
                        IEnumerable<UnitPoint> ienumerable_ = shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints;
                        CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_);
                        CurveParameter curveParameter = new(unitPoint_0, double_2, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, direction);
                        curveParameter.IsGenerated = true;
                        CurveParameter curveParameter2 = curveParameter;
                        CommonEnums.PointDirection direction2 = PointHelper.GetDirection(lineTool_0.LineParam.EndPoint, unitPoint_0, lineTool_1.LineParam.StartPoint);
                        if (direction2 == CommonEnums.PointDirection.Collinear)
                        {
                            curveParameter2.CenterPoint = UnitPoint.Empty;
                        }
                        if (!curveParameter2.CenterPoint.IsNaN)
                        {
                            IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                            drawObject3.ShapeParam.Bevel = null;
                            drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                            list.Add(lineTool_0);
                            list.Add(drawObject3);
                            list.Add(lineTool_1);
                        }
                        else
                        {
                            IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                            drawObject4.ShapeParam.Bevel = null;
                            drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                            list.Add(lineTool_0);
                            list.Add(drawObject4);
                            list.Add(lineTool_1);
                        }
                    }
                    else
                    {
                        IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                        drawObject5.ShapeParam.Bevel = null;
                        drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(lineTool_0);
                        list.Add(drawObject5);
                        list.Add(lineTool_1);
                    }
                }
            }
            else
            {
                UnitPoint unitPoint = smethod_16(lineTool_0, lineTool_1, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter3 = new(lineTool_0.LineParam.EndPoint, unitPoint, lineTool_1.LineParam.StartPoint);
                curveParameter3.IsGenerated = true;
                CurveParameter curveParameter4 = curveParameter3;
                CommonEnums.PointDirection direction3 = PointHelper.GetDirection(lineTool_0.LineParam.EndPoint, unitPoint, lineTool_1.LineParam.StartPoint);
                if (direction3 == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter4.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter4.CenterPoint.IsNaN)
                {
                    IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
                    drawObject6.ShapeParam.Bevel = null;
                    drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject6);
                    list.Add(lineTool_1);
                }
                else
                {
                    IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                    drawObject7.ShapeParam.Bevel = null;
                    drawObject7.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject7);
                    list.Add(lineTool_1);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetLineCurve(LineTool lineTool_0, CurveTool curveTool_0, double double_2, bool bool_4, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = new();
            if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool_0.LineParam.EndPoint = curveTool_0.CurveParam.StartPoint;
                list.Add(lineTool_0);
                list.Add(curveTool_0);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.X, lineTool_0.LineParam.StartPoint.Y, lineTool_0.LineParam.EndPoint.X, lineTool_0.LineParam.EndPoint.Y, ref double_3, ref double_4, ref double_5, ref double_6);
            if (num == 0)
            {
                LineTool lineTool_1 = smethod_15(curveTool_0, bool_4: true);
                UnitPoint unitPoint = smethod_16(lineTool_0, lineTool_1, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter = new(lineTool_0.LineParam.EndPoint, unitPoint, curveTool_0.CurveParam.StartPoint);
                curveParameter.IsGenerated = true;
                CurveParameter curveParameter2 = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(lineTool_0.LineParam.EndPoint, unitPoint_0, curveTool_0.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject);
                    list.Add(curveTool_0);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject2);
                    list.Add(curveTool_0);
                }
            }
            else
            {
                UnitPoint unitPoint2 = new(double_3, double_4);
                UnitPoint unitPoint_1 = new(double_5, double_6);
                if (num == 2)
                {
                    unitPoint2 = smethod_18(lineTool_0, curveTool_0, unitPoint2, unitPoint_1, bool_4: true);
                }
                bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool_0.LineParam.EndPoint = unitPoint2;
                    curveTool_0.CurveParam.StartPoint = unitPoint2;
                    if (lineTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool_0.ShapeParam.Bevel = null;
                        lineTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curveTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curveTool_0.ShapeParam.Bevel = null;
                        curveTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(lineTool_0);
                    list.Add(curveTool_0);
                }
                else if (flag2)
                {
                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
                    drawObject3.ShapeParam.Bevel = null;
                    drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject3);
                    list.Add(curveTool_0);
                }
                else if (flag)
                {
                    IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
                    drawObject4.ShapeParam.Bevel = null;
                    drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject4);
                    list.Add(curveTool_0);
                }
                else
                {
                    LineTool lineTool_2 = smethod_15(curveTool_0, bool_4: true);
                    UnitPoint unitPoint3 = smethod_16(lineTool_0, lineTool_2, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                    CurveParameter curveParameter3 = new(lineTool_0.LineParam.EndPoint, unitPoint3, curveTool_0.CurveParam.StartPoint);
                    curveParameter3.IsGenerated = true;
                    CurveParameter curveParameter4 = curveParameter3;
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(lineTool_0.LineParam.EndPoint, unitPoint3, curveTool_0.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        curveParameter4.CenterPoint = UnitPoint.Empty;
                    }
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint3, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
                        drawObject5.ShapeParam.Bevel = null;
                        drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(lineTool_0);
                        list.Add(drawObject5);
                        list.Add(curveTool_0);
                    }
                    else
                    {
                        IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
                        drawObject6.ShapeParam.Bevel = null;
                        drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(lineTool_0);
                        list.Add(drawObject6);
                        list.Add(curveTool_0);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveLine(CurveTool curveTool_0, LineTool lineTool_0, double double_2, bool bool_4, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = new();
            if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool_0.CurveParam.EndPoint = lineTool_0.LineParam.StartPoint;
                list.Add(curveTool_0);
                list.Add(lineTool_0);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.X, lineTool_0.LineParam.StartPoint.Y, lineTool_0.LineParam.EndPoint.X, lineTool_0.LineParam.EndPoint.Y, ref double_3, ref double_4, ref double_5, ref double_6);
            if (num == 0)
            {
                LineTool lineTool_1 = smethod_15(curveTool_0, bool_4: false);
                UnitPoint unitPoint = smethod_16(lineTool_1, lineTool_0, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter = new(curveTool_0.CurveParam.EndPoint, unitPoint, lineTool_0.LineParam.StartPoint);
                curveParameter.IsGenerated = true;
                CurveParameter curveParameter2 = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(curveTool_0.CurveParam.EndPoint, unitPoint, lineTool_0.LineParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject);
                    list.Add(lineTool_0);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject2);
                    list.Add(lineTool_0);
                }
            }
            else
            {
                UnitPoint unitPoint2 = new(double_3, double_4);
                UnitPoint unitPoint_1 = new(double_5, double_6);
                if (num == 2)
                {
                    unitPoint2 = smethod_18(lineTool_0, curveTool_0, unitPoint2, unitPoint_1, bool_4: false);
                }
                bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool_0.LineParam.StartPoint = unitPoint2;
                    curveTool_0.CurveParam.EndPoint = unitPoint2;
                    if (lineTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool_0.ShapeParam.Bevel = null;
                        lineTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curveTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curveTool_0.ShapeParam.Bevel = null;
                        curveTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(curveTool_0);
                    list.Add(lineTool_0);
                }
                else if (flag2)
                {
                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
                    drawObject3.ShapeParam.Bevel = null;
                    drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject3);
                    list.Add(lineTool_0);
                }
                else if (flag)
                {
                    IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
                    drawObject4.ShapeParam.Bevel = null;
                    drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject4);
                    list.Add(lineTool_0);
                }
                else
                {
                    LineTool lineTool_2 = smethod_15(curveTool_0, bool_4: false);
                    UnitPoint unitPoint3 = smethod_16(lineTool_2, lineTool_0, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                    CurveParameter curveParameter3 = new(curveTool_0.CurveParam.EndPoint, unitPoint3, lineTool_0.LineParam.StartPoint);
                    curveParameter3.IsGenerated = true;
                    CurveParameter curveParameter4 = curveParameter3;
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(curveTool_0.CurveParam.EndPoint, unitPoint3, lineTool_0.LineParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        curveParameter4.CenterPoint = UnitPoint.Empty;
                    }
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint3, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
                        drawObject5.ShapeParam.Bevel = null;
                        drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool_0);
                        list.Add(drawObject5);
                        list.Add(lineTool_0);
                    }
                    else
                    {
                        IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
                        drawObject6.ShapeParam.Bevel = null;
                        drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool_0);
                        list.Add(drawObject6);
                        list.Add(lineTool_0);
                    }
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveCurve(CurveTool curveTool_0, CurveTool curveTool_1, double double_2, bool bool_4, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = new();
            if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool_0.CurveParam.EndPoint = curveTool_1.CurveParam.StartPoint;
                list.Add(curveTool_0);
                list.Add(curveTool_1);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, curveTool_1.CurveParam.CenterPoint.X, curveTool_1.CurveParam.CenterPoint.Y, curveTool_1.CurveParam.Radius, ref double_3, ref double_4, ref double_5, ref double_6) == 0)
            {
                LineTool lineTool = smethod_15(curveTool_0, bool_4: false);
                LineTool lineTool2 = smethod_15(curveTool_1, bool_4: true);
                UnitPoint unitPoint = smethod_16(lineTool, lineTool2, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter = new(curveTool_0.CurveParam.EndPoint, unitPoint, curveTool_1.CurveParam.StartPoint);
                curveParameter.IsGenerated = true;
                CurveParameter curveParameter2 = curveParameter;
                if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW && curveTool_1.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                {
                    curveParameter2.Direction = CommonEnums.eArc3PDirection.kCW;
                }
                else if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW && curveTool_1.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
                {
                    curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
                }
                if (Math.Round(Math.Abs(curveParameter2.StartAngle - curveParameter2.EndAngle), 1) < 0.1)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(curveTool_0.CurveParam.EndPoint, curveTool_1.CurveParam.StartPoint));
                    line.ShapeParam.Bevel = null;
                    line.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(line);
                    list.Add(curveTool_1);
                    return list;
                }
                CommonEnums.PointDirection direction = PointHelper.GetDirection(curveTool_0.CurveParam.EndPoint, unitPoint, curveTool_1.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject);
                    list.Add(curveTool_1);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject2);
                    list.Add(curveTool_1);
                }
            }
            else
            {
                UnitPoint unitPoint_1 = new(double_3, double_4);
                UnitPoint unitPoint_2 = new(double_5, double_6);
                unitPoint_1 = smethod_17(curveTool_0, curveTool_1, unitPoint_1, unitPoint_2);
                if (curveTool_0.CurveParam.EndPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool_0.CurveParam.EndPoint = unitPoint_1;
                }
                if (curveTool_1.CurveParam.StartPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool_1.CurveParam.StartPoint = unitPoint_1;
                }
                bool flag = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    ArcHelper.ConnectCurvesToIntersectPoint(curveTool_0.CurveParam, curveTool_1.CurveParam, unitPoint_1);
                    list.Add(curveTool_0);
                    list.Add(curveTool_1);
                }
                else if (!flag && !flag2)
                {
                    LineTool lineTool3 = smethod_15(curveTool_0, bool_4: false);
                    LineTool lineTool4 = smethod_15(curveTool_1, bool_4: true);
                    UnitPoint unitPoint2 = smethod_16(lineTool3, lineTool4, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                    CurveParameter curveParameter3 = new(curveTool_0.CurveParam.EndPoint, unitPoint2, curveTool_1.CurveParam.StartPoint);
                    curveParameter3.IsGenerated = true;
                    CurveParameter curveParameter4 = curveParameter3;
                    if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW && curveTool_1.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                    {
                        curveParameter4.Direction = CommonEnums.eArc3PDirection.kCW;
                    }
                    else if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW && curveTool_1.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
                    {
                        curveParameter4.Direction = CommonEnums.eArc3PDirection.kCCW;
                    }
                    if (Math.Round(Math.Abs(curveParameter4.StartAngle - curveParameter4.EndAngle), 1) < 0.1)
                    {
                        LineTool line2 = LineTool.GetLine(new LineParameter(curveTool_0.CurveParam.EndPoint, curveTool_1.CurveParam.StartPoint));
                        line2.ShapeParam.Bevel = null;
                        line2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool_0);
                        list.Add(line2);
                        list.Add(curveTool_1);
                        return list;
                    }
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(curveTool_0.CurveParam.EndPoint, unitPoint2, curveTool_1.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        curveParameter4.CenterPoint = UnitPoint.Empty;
                    }
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
                        drawObject3.ShapeParam.Bevel = null;
                        drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool_0);
                        list.Add(drawObject3);
                        list.Add(curveTool_1);
                    }
                    else
                    {
                        IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool3.LineParam.EndPoint, lineTool4.LineParam.StartPoint));
                        drawObject4.ShapeParam.Bevel = null;
                        drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool_0);
                        list.Add(drawObject4);
                        list.Add(curveTool_1);
                    }
                }
                else
                {
                    IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, curveTool_1.CurveParam.StartPoint));
                    drawObject5.ShapeParam.Bevel = null;
                    drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject5);
                    list.Add(curveTool_1);
                }
            }
            return list;
        }

        private static LineTool smethod_15(CurveTool curveTool_0, bool bool_4)
        {
            UnitPoint[] polylinePoints = curveTool_0.GetPolylinePoints(isAllPoints: true);
            List<UnitPoint> list = bool_4 ? polylinePoints.Take(2).ToList() : polylinePoints.Skip(polylinePoints.Count() - 3).ToList();
            return (LineTool)ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(list[0], list.Last()));
        }

        private static UnitPoint smethod_16(LineTool lineTool_0, LineTool lineTool_1, double double_2, bool bool_4, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            bool flag = false;
            double num;
            double num2;
            if (eArc3PDirection_0 == CommonEnums.eArc3PDirection.kCW && !bool_4)
            {
                num = LineHelper.LineAngle(lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
                num2 = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
                flag = true;
            }
            else
            {
                num = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint);
                num2 = LineHelper.LineAngle(lineTool_0.LineParam.EndPoint, lineTool_0.LineParam.StartPoint);
            }
            if (num2 < num)
            {
                num2 += 360.0;
            }
            double num3 = (num2 - num) / 2.0 + num;
            if (num == num2)
            {
                num3 = num + 90.0;
            }
            if (flag)
            {
                num3 += 180.0;
            }
            if (num3 > 360.0)
            {
                num3 -= 360.0;
            }
            return HitUtil.LineEndpointFloating(unitPoint_0, ConversionHelper.DegressToRadians(num3), double_2, bool_0: false);
        }

        private static UnitPoint smethod_17(CurveTool curveTool_0, CurveTool curveTool_1, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            bool flag = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.PointTolerance);
            bool flag2 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_0, CommonConstants.PointTolerance);
            bool flag3 = flag && flag2;
            bool flag4 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
            bool flag5 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
            bool flag6 = flag4 && flag5;
            if (flag3 && flag6)
            {
                return (PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_0) < PointHelper.Distance(curveTool_0.CurveParam.EndPoint, unitPoint_1)) ? unitPoint_0 : unitPoint_1;
            }
            if (flag3)
            {
                return unitPoint_0;
            }
            if (flag6)
            {
                return unitPoint_1;
            }
            if (!flag && !flag2)
            {
                if (!flag4 && !flag5)
                {
                    return unitPoint_0;
                }
                return unitPoint_1;
            }
            return unitPoint_0;
        }

        private static UnitPoint smethod_18(LineTool lineTool_0, CurveTool curveTool_0, UnitPoint unitPoint_0, UnitPoint unitPoint_1, bool bool_4)
        {
            bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, 0.0);
            bool flag3;
            bool flag2 = (flag3 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_0, CommonConstants.LineIntersectionTolerance)) && flag;
            bool flag4 = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_1, 0.0);
            bool flag6;
            bool flag5 = (flag6 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.LineIntersectionTolerance)) && flag4;
            if (flag2 && flag5)
            {
                UnitPoint result = (!bool_4) ? ((PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0) : ((PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0);
                return result;
            }
            if (!flag3 && !flag6)
            {
                if (!flag && !flag4)
                {
                    if (bool_4)
                    {
                        return (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
                    }
                    return (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
                }
                UnitPoint result2;
                if (bool_4)
                {
                    result2 = (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
                }
                else
                {
                    result2 = (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
                }
                return result2;
            }
            UnitPoint result3;
            if (bool_4)
            {
                result3 = (PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.EndPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
            }
            else
            {
                result3 = (PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_0) > PointHelper.Distance(lineTool_0.LineParam.StartPoint, unitPoint_1)) ? unitPoint_1 : unitPoint_0;
            }
            return result3;
        }

        private static List<IDrawObject> smethod_19(List<IDrawObject> list_1, List<IDrawObject> list_2, bool bool_4, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            IDrawObject drawObject = null;
            List<IDrawObject> list = null;
            List<IDrawObject> list2 = new();
            double double_ = 0.0;
            int num = 0;
            while (true)
            {
                if (num < list_1.Count)
                {
                    int num2 = (num + 1) % list_1.Count;
                    IDrawObject drawObject2 = list_1[num];
                    IDrawObject drawObject3 = list_1[num2];
                    if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject3.ObjectType == CommonEnums.eShape.Line)
                    {
                        LineTool lineTool = drawObject2.Clone() as LineTool;
                        ShapeHelper.AssignExistingObjectId(drawObject2, lineTool);
                        LineTool lineTool2 = drawObject3.Clone() as LineTool;
                        ShapeHelper.AssignExistingObjectId(drawObject3, lineTool2);
                        if (list_2[num].ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter lineParameter = (LineParameter)list_2[num].ShapeParam;
                            list = MeetLinesInternal(lineTool, lineTool2, double_, bool_4, lineParameter.EndPoint, eArc3PDirection_0);
                        }
                        else if (list_2[num].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveParameter curveParameter = (CurveParameter)list_2[num].ShapeParam;
                            list = MeetLinesInternal(lineTool, lineTool2, double_, bool_4, curveParameter.EndPoint, eArc3PDirection_0);
                        }
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Line && drawObject3.ObjectType == CommonEnums.eShape.Curve)
                    {
                        LineTool lineTool3 = drawObject2.Clone() as LineTool;
                        ShapeHelper.AssignExistingObjectId(drawObject2, lineTool3);
                        CurveTool curveTool = drawObject3.Clone() as CurveTool;
                        ShapeHelper.AssignExistingObjectId(drawObject3, curveTool);
                        if (list_2[num].ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter lineParameter2 = (LineParameter)list_2[num].ShapeParam;
                            list = MeetLineCurveInternal(lineTool3, curveTool, double_, bool_4, lineParameter2.EndPoint, eArc3PDirection_0);
                        }
                        else if (list_2[num].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveParameter curveParameter2 = (CurveParameter)list_2[num].ShapeParam;
                            list = MeetLineCurveInternal(lineTool3, curveTool, double_, bool_4, curveParameter2.EndPoint, eArc3PDirection_0);
                        }
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Curve && drawObject3.ObjectType == CommonEnums.eShape.Line)
                    {
                        CurveTool curveTool2 = drawObject2.Clone() as CurveTool;
                        ShapeHelper.AssignExistingObjectId(drawObject2, curveTool2);
                        LineTool lineTool4 = drawObject3.Clone() as LineTool;
                        ShapeHelper.AssignExistingObjectId(drawObject3, lineTool4);
                        if (list_2[num].ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter lineParameter3 = (LineParameter)list_2[num].ShapeParam;
                            list = (drawObject == null) ? MeetCurveLineInternal(curveTool2, lineTool4, double_, bool_4, lineParameter3.EndPoint, eArc3PDirection_0) : MeetCurveLineInternal(drawObject as CurveTool, lineTool4, double_, bool_4, lineParameter3.EndPoint, eArc3PDirection_0);
                        }
                        else if (list_2[num].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveParameter curveParameter3 = (CurveParameter)list_2[num].ShapeParam;
                            list = (drawObject == null) ? MeetCurveLineInternal(curveTool2, lineTool4, double_, bool_4, curveParameter3.EndPoint, eArc3PDirection_0) : MeetCurveLineInternal(drawObject as CurveTool, lineTool4, double_, bool_4, curveParameter3.EndPoint, eArc3PDirection_0);
                        }
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Curve && drawObject3.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveTool curveTool3 = drawObject2.Clone() as CurveTool;
                        ShapeHelper.AssignExistingObjectId(drawObject2, curveTool3);
                        CurveTool curveTool4 = drawObject3.Clone() as CurveTool;
                        ShapeHelper.AssignExistingObjectId(drawObject3, curveTool4);
                        if (list_2[num].ObjectType == CommonEnums.eShape.Line)
                        {
                            LineParameter lineParameter4 = (LineParameter)list_2[num].ShapeParam;
                            list = MeetCurveCurveInternal(curveTool3, curveTool4, double_, bool_4, lineParameter4.EndPoint, eArc3PDirection_0);
                        }
                        else if (list_2[num].ObjectType == CommonEnums.eShape.Curve)
                        {
                            CurveParameter curveParameter4 = (CurveParameter)list_2[num].ShapeParam;
                            list = MeetCurveCurveInternal(curveTool3, curveTool4, double_, bool_4, curveParameter4.EndPoint, eArc3PDirection_0);
                        }
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Circle && drawObject3.ObjectType == CommonEnums.eShape.Circle)
                    {
                        if (list == null)
                        {
                            list = new List<IDrawObject>();
                        }
                        list.Add(drawObject2);
                        list.Add(drawObject3);
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Ellipse && drawObject3.ObjectType == CommonEnums.eShape.Ellipse)
                    {
                        if (list == null)
                        {
                            list = new List<IDrawObject>();
                        }
                        list.Add(drawObject2);
                        list.Add(drawObject3);
                    }
                    if (list == null || list.Count <= 0)
                    {
                        break;
                    }
                    if (num > 0)
                    {
                        UnitPoint[] array = list[0].ShapeParam.Points;
                        if (drawObject2.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject2.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            array = new UnitPoint[3]
                            {
                                drawObject.ShapeParam.Points[2],
                                array[1],
                                array[0]
                            };
                        }
                        else
                        {
                            ref UnitPoint reference = ref array[0];
                            reference = drawObject.ShapeParam.Points[0];
                        }
                        list[0].ShapeParam.Points = array;
                    }
                    if (list.Count == 2)
                    {
                        list2.Add(list[0]);
                    }
                    else if (list.Count > 2)
                    {
                        for (int i = 0; i < list.Count - 1; i++)
                        {
                            list2.Add(list[i]);
                        }
                    }
                    drawObject = list.Last();
                    if (num2 == 0)
                    {
                        IDrawObject drawObject4 = list2.First();
                        UnitPoint[] array2 = drawObject4.ShapeParam.Points;
                        if (drawObject4.ObjectType == CommonEnums.eShape.Curve && ((CurveParameter)drawObject4.ShapeParam).Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            array2 = new UnitPoint[3]
                            {
                                drawObject.ShapeParam.Points[2],
                                array2[1],
                                array2[0]
                            };
                        }
                        else
                        {
                            ref UnitPoint reference2 = ref array2[0];
                            reference2 = drawObject.ShapeParam.Points[0];
                        }
                        drawObject4.ShapeParam.Points = array2;
                    }
                    num++;
                    continue;
                }
                return list2;
            }
            return null;
        }

        public static List<IDrawObject> MeetLinesInternal(LineTool lineTool_0, LineTool lineTool_1, double double_2, bool bool_4, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = new();
            if (lineTool_0.LineParam.EndPoint.IsConnected(lineTool_1.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool_0.LineParam.EndPoint = lineTool_1.LineParam.StartPoint;
                list.Add(lineTool_0);
                list.Add(lineTool_1);
                return list;
            }
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            if (LineHelper.LinesIntersect(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, ref unitPoint_1, bool_0: true, bool_1: true))
            {
                bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = LineHelper.IsPointInLine(lineTool_1.LineParam.StartPoint, lineTool_1.LineParam.EndPoint, unitPoint_1, CommonConstants.PointTolerance);
                if (!flag && !flag2)
                {
                    if (flag)
                    {
                        IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                        drawObject.ShapeParam.Bevel = null;
                        drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        bool flag3 = IntersectionHelper.smethod_10(lineTool_0, drawObject.ShapeParam.Points.First());
                        bool flag4 = IntersectionHelper.smethod_10(lineTool_0, drawObject.ShapeParam.Points.Last());
                        if (flag3 && flag4)
                        {
                            lineTool_0.LineParam.EndPoint = lineTool_1.LineParam.StartPoint;
                            list.Add(lineTool_0);
                            list.Add(lineTool_1);
                        }
                        else
                        {
                            list.Add(lineTool_0);
                            list.Add(drawObject);
                            list.Add(lineTool_1);
                        }
                    }
                    else if (flag2)
                    {
                        IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                        drawObject2.ShapeParam.Bevel = null;
                        drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        bool flag5 = IntersectionHelper.smethod_10(lineTool_1, drawObject2.ShapeParam.Points.First());
                        bool flag6 = IntersectionHelper.smethod_10(lineTool_1, drawObject2.ShapeParam.Points.Last());
                        if (flag5 && flag6)
                        {
                            lineTool_1.LineParam.StartPoint = lineTool_0.LineParam.EndPoint;
                            list.Add(lineTool_0);
                            list.Add(lineTool_1);
                        }
                        else
                        {
                            list.Add(lineTool_0);
                            list.Add(drawObject2);
                            list.Add(lineTool_1);
                        }
                    }
                    else
                    {
                        if (double_2 == 0.0)
                        {
                            double num = PointHelper.Distance(unitPoint_0, lineTool_0.LineParam.EndPoint);
                            double num2 = PointHelper.Distance(unitPoint_0, lineTool_1.LineParam.StartPoint);
                            if (num.RoundToSmallPrecision().EqualsInPrecision4(num2.RoundToSmallPrecision()))
                            {
                                double_2 = num.RoundToSmallPrecision();
                            }
                        }
                        if (double_2 > 0.0)
                        {
                            LineTool line = LineTool.GetLine(new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                            List<IDrawObject> list2 = new();
                            list2.Add(lineTool_0);
                            list2.Add(line);
                            list2.Add(lineTool_1);
                            IEnumerable<UnitPoint> shapePoints = ShapeHelper.GetShapePoints(list2);
                            IEnumerable<UnitPoint> ienumerable_ = shapePoints.First().IsEqual(shapePoints.Last()) ? shapePoints.Take(shapePoints.Count() - 1) : shapePoints;
                            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_);
                            CurveParameter curveParameter = new(unitPoint_0, double_2, lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint, direction);
                            curveParameter.IsGenerated = true;
                            CurveParameter curveParameter2 = curveParameter;
                            CommonEnums.PointDirection direction2 = PointHelper.GetDirection(lineTool_0.LineParam.EndPoint, unitPoint_0, lineTool_1.LineParam.StartPoint);
                            if (direction2 == CommonEnums.PointDirection.Collinear)
                            {
                                curveParameter2.CenterPoint = UnitPoint.Empty;
                            }
                            if (!curveParameter2.CenterPoint.IsNaN)
                            {
                                IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                                drawObject3.ShapeParam.Bevel = null;
                                drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                                list.Add(lineTool_0);
                                list.Add(drawObject3);
                                list.Add(lineTool_1);
                            }
                            else
                            {
                                IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                                drawObject4.ShapeParam.Bevel = null;
                                drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                                list.Add(lineTool_0);
                                list.Add(drawObject4);
                                list.Add(lineTool_1);
                            }
                        }
                        else
                        {
                            IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                            drawObject5.ShapeParam.Bevel = null;
                            drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                            list.Add(lineTool_0);
                            list.Add(drawObject5);
                            list.Add(lineTool_1);
                        }
                    }
                }
                else
                {
                    lineTool_0.LineParam.EndPoint = unitPoint_1;
                    lineTool_1.LineParam.StartPoint = unitPoint_1;
                    if (lineTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool_0.LineParam.Bevel = null;
                        lineTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (lineTool_1.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool_1.LineParam.Bevel = null;
                        lineTool_1.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(lineTool_0);
                    list.Add(lineTool_1);
                }
            }
            else
            {
                UnitPoint unitPoint = smethod_16(lineTool_0, lineTool_1, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter3 = new(lineTool_0.LineParam.EndPoint, unitPoint, lineTool_1.LineParam.StartPoint);
                curveParameter3.IsGenerated = true;
                CurveParameter curveParameter4 = curveParameter3;
                CommonEnums.PointDirection direction3 = PointHelper.GetDirection(lineTool_0.LineParam.EndPoint, unitPoint, lineTool_1.LineParam.StartPoint);
                if (direction3 == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter4.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter4.CenterPoint.IsNaN)
                {
                    IDrawObject drawObject6 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
                    drawObject6.ShapeParam.Bevel = null;
                    drawObject6.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject6);
                    list.Add(lineTool_1);
                }
                else
                {
                    IDrawObject drawObject7 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, lineTool_1.LineParam.StartPoint));
                    drawObject7.ShapeParam.Bevel = null;
                    drawObject7.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject7);
                    list.Add(lineTool_1);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetLineCurveInternal(LineTool lineTool_0, CurveTool curveTool_0, double double_2, bool bool_4, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = new();
            if (lineTool_0.LineParam.EndPoint.IsConnected(curveTool_0.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                lineTool_0.LineParam.EndPoint = curveTool_0.CurveParam.StartPoint;
                list.Add(lineTool_0);
                list.Add(curveTool_0);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.X, lineTool_0.LineParam.StartPoint.Y, lineTool_0.LineParam.EndPoint.X, lineTool_0.LineParam.EndPoint.Y, ref double_3, ref double_4, ref double_5, ref double_6);
            if (num == 0)
            {
                LineTool lineTool_1 = smethod_15(curveTool_0, bool_4: true);
                UnitPoint unitPoint = smethod_16(lineTool_0, lineTool_1, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter = new(lineTool_0.LineParam.EndPoint, unitPoint, curveTool_0.CurveParam.StartPoint);
                curveParameter.IsGenerated = true;
                CurveParameter curveParameter2 = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(lineTool_0.LineParam.EndPoint, unitPoint_0, curveTool_0.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject);
                    list.Add(curveTool_0);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject2);
                    list.Add(curveTool_0);
                }
            }
            else
            {
                UnitPoint unitPoint2 = new(double_3, double_4);
                UnitPoint unitPoint_1 = new(double_5, double_6);
                if (num == 2)
                {
                    unitPoint2 = smethod_18(lineTool_0, curveTool_0, unitPoint2, unitPoint_1, bool_4: true);
                }
                bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool_0.LineParam.EndPoint = unitPoint2;
                    curveTool_0.CurveParam.StartPoint = unitPoint2;
                    if (lineTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool_0.ShapeParam.Bevel = null;
                        lineTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curveTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curveTool_0.ShapeParam.Bevel = null;
                        curveTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(lineTool_0);
                    list.Add(curveTool_0);
                }
                else if (flag2)
                {
                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
                    drawObject3.ShapeParam.Bevel = null;
                    drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject3);
                    list.Add(curveTool_0);
                }
                else if (flag)
                {
                    IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
                    drawObject4.ShapeParam.Bevel = null;
                    drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject4);
                    list.Add(curveTool_0);
                }
                else
                {
                    LineTool lineTool_2 = smethod_15(curveTool_0, bool_4: true);
                    UnitPoint unitPoint3 = smethod_16(lineTool_0, lineTool_2, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                    CurveParameter curveParameter3 = new(lineTool_0.LineParam.EndPoint, unitPoint3, curveTool_0.CurveParam.StartPoint);
                    curveParameter3.IsGenerated = true;
                    CurveParameter curveParameter4 = curveParameter3;
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(lineTool_0.LineParam.EndPoint, unitPoint3, curveTool_0.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        curveParameter4.CenterPoint = UnitPoint.Empty;
                    }
                    IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool_0.LineParam.EndPoint, curveTool_0.CurveParam.StartPoint));
                    drawObject5.ShapeParam.Bevel = null;
                    drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(lineTool_0);
                    list.Add(drawObject5);
                    list.Add(curveTool_0);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveLineInternal(CurveTool curveTool_0, LineTool lineTool_0, double double_2, bool bool_4, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = new();
            if (curveTool_0.CurveParam.EndPoint.IsConnected(lineTool_0.LineParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool_0.CurveParam.EndPoint = lineTool_0.LineParam.StartPoint;
                list.Add(curveTool_0);
                list.Add(lineTool_0);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            int num = CircleHelper.FindLineCircleIntersections(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, lineTool_0.LineParam.StartPoint.X, lineTool_0.LineParam.StartPoint.Y, lineTool_0.LineParam.EndPoint.X, lineTool_0.LineParam.EndPoint.Y, ref double_3, ref double_4, ref double_5, ref double_6);
            if (num == 0)
            {
                LineTool lineTool_1 = smethod_15(curveTool_0, bool_4: false);
                UnitPoint unitPoint = smethod_16(lineTool_1, lineTool_0, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter = new(curveTool_0.CurveParam.EndPoint, unitPoint, lineTool_0.LineParam.StartPoint);
                curveParameter.IsGenerated = true;
                CurveParameter curveParameter2 = curveParameter;
                CommonEnums.PointDirection direction = PointHelper.GetDirection(curveTool_0.CurveParam.EndPoint, unitPoint, lineTool_0.LineParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject);
                    list.Add(lineTool_0);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject2);
                    list.Add(lineTool_0);
                }
            }
            else
            {
                UnitPoint unitPoint2 = new(double_3, double_4);
                UnitPoint unitPoint_1 = new(double_5, double_6);
                if (num == 2)
                {
                    unitPoint2 = smethod_18(lineTool_0, curveTool_0, unitPoint2, unitPoint_1, bool_4: false);
                }
                bool flag = LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint2, CommonConstants.PointTolerance);
                bool flag2;
                if ((flag2 = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint2, CommonConstants.LineIntersectionTolerance)) && flag)
                {
                    lineTool_0.LineParam.StartPoint = unitPoint2;
                    curveTool_0.CurveParam.EndPoint = unitPoint2;
                    if (lineTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        lineTool_0.ShapeParam.Bevel = null;
                        lineTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    if (curveTool_0.BevelOperationMode == CommonEnums.BevelOperationMode.Normal)
                    {
                        curveTool_0.ShapeParam.Bevel = null;
                        curveTool_0.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    }
                    list.Add(curveTool_0);
                    list.Add(lineTool_0);
                }
                else if (flag2)
                {
                    IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
                    drawObject3.ShapeParam.Bevel = null;
                    drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject3);
                    list.Add(lineTool_0);
                }
                else if (flag)
                {
                    IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
                    drawObject4.ShapeParam.Bevel = null;
                    drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject4);
                    list.Add(lineTool_0);
                }
                else
                {
                    LineTool lineTool_2 = smethod_15(curveTool_0, bool_4: false);
                    UnitPoint p = smethod_16(lineTool_2, lineTool_0, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                    CurveParameter curveParameter3 = new(curveTool_0.CurveParam.EndPoint, p, lineTool_0.LineParam.StartPoint);
                    curveParameter3.IsGenerated = true;
                    IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, lineTool_0.LineParam.StartPoint));
                    drawObject5.ShapeParam.Bevel = null;
                    drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject5);
                    list.Add(lineTool_0);
                }
            }
            return list;
        }

        public static List<IDrawObject> MeetCurveCurveInternal(CurveTool curveTool_0, CurveTool curveTool_1, double double_2, bool bool_4, UnitPoint unitPoint_0, CommonEnums.eArc3PDirection eArc3PDirection_0)
        {
            List<IDrawObject> list = new();
            if (curveTool_0.CurveParam.EndPoint.IsConnected(curveTool_1.CurveParam.StartPoint, CommonConstants.MeetTolerance))
            {
                curveTool_0.CurveParam.EndPoint = curveTool_1.CurveParam.StartPoint;
                list.Add(curveTool_0);
                list.Add(curveTool_1);
                return list;
            }
            double double_3 = 0.0;
            double double_4 = 0.0;
            double double_5 = 0.0;
            double double_6 = 0.0;
            if (CircleHelper.CircleCirlceIntersection(curveTool_0.CurveParam.CenterPoint.X, curveTool_0.CurveParam.CenterPoint.Y, curveTool_0.CurveParam.Radius, curveTool_1.CurveParam.CenterPoint.X, curveTool_1.CurveParam.CenterPoint.Y, curveTool_1.CurveParam.Radius, ref double_3, ref double_4, ref double_5, ref double_6) == 0)
            {
                LineTool lineTool = smethod_15(curveTool_0, bool_4: false);
                LineTool lineTool2 = smethod_15(curveTool_1, bool_4: true);
                UnitPoint unitPoint = smethod_16(lineTool, lineTool2, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                CurveParameter curveParameter = new(curveTool_0.CurveParam.EndPoint, unitPoint, curveTool_1.CurveParam.StartPoint);
                curveParameter.IsGenerated = true;
                CurveParameter curveParameter2 = curveParameter;
                if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW && curveTool_1.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                {
                    curveParameter2.Direction = CommonEnums.eArc3PDirection.kCW;
                }
                else if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW && curveTool_1.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
                {
                    curveParameter2.Direction = CommonEnums.eArc3PDirection.kCCW;
                }
                if (Math.Round(Math.Abs(curveParameter2.StartAngle - curveParameter2.EndAngle), 1) < 0.1)
                {
                    LineTool line = LineTool.GetLine(new LineParameter(curveTool_0.CurveParam.EndPoint, curveTool_1.CurveParam.StartPoint));
                    line.ShapeParam.Bevel = null;
                    line.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(line);
                    list.Add(curveTool_1);
                    return list;
                }
                CommonEnums.PointDirection direction = PointHelper.GetDirection(curveTool_0.CurveParam.EndPoint, unitPoint, curveTool_1.CurveParam.StartPoint);
                if (direction == CommonEnums.PointDirection.Collinear)
                {
                    curveParameter2.CenterPoint = UnitPoint.Empty;
                }
                if (!curveParameter2.CenterPoint.IsNaN && curveParameter2.ArcCenter.EqualsInPrecision(unitPoint, CommonConstants.ArrangeTolerance))
                {
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter2);
                    drawObject.ShapeParam.Bevel = null;
                    drawObject.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject);
                    list.Add(curveTool_1);
                }
                else
                {
                    IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool.LineParam.EndPoint, lineTool2.LineParam.StartPoint));
                    drawObject2.ShapeParam.Bevel = null;
                    drawObject2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject2);
                    list.Add(curveTool_1);
                }
            }
            else
            {
                UnitPoint unitPoint_1 = new(double_3, double_4);
                UnitPoint unitPoint_2 = new(double_5, double_6);
                unitPoint_1 = smethod_17(curveTool_0, curveTool_1, unitPoint_1, unitPoint_2);
                if (curveTool_0.CurveParam.EndPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool_0.CurveParam.EndPoint = unitPoint_1;
                }
                if (curveTool_1.CurveParam.StartPoint.IsConnected(unitPoint_1, CommonConstants.MeetTolerance))
                {
                    curveTool_1.CurveParam.StartPoint = unitPoint_1;
                }
                bool flag = ArcHelper.IsPointOnCurve(curveTool_0.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                bool flag2 = ArcHelper.IsPointOnCurve(curveTool_1.CurveParam, unitPoint_1, CommonConstants.PointTolerance);
                if (flag && flag2)
                {
                    ArcHelper.ConnectCurvesToIntersectPoint(curveTool_0.CurveParam, curveTool_1.CurveParam, unitPoint_1);
                    list.Add(curveTool_0);
                    list.Add(curveTool_1);
                }
                else if (!flag && !flag2)
                {
                    LineTool lineTool3 = smethod_15(curveTool_0, bool_4: false);
                    LineTool lineTool4 = smethod_15(curveTool_1, bool_4: true);
                    UnitPoint unitPoint2 = smethod_16(lineTool3, lineTool4, double_2, bool_4, unitPoint_0, eArc3PDirection_0);
                    CurveParameter curveParameter3 = new(curveTool_0.CurveParam.EndPoint, unitPoint2, curveTool_1.CurveParam.StartPoint);
                    curveParameter3.IsGenerated = true;
                    CurveParameter curveParameter4 = curveParameter3;
                    if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW && curveTool_1.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW)
                    {
                        curveParameter4.Direction = CommonEnums.eArc3PDirection.kCW;
                    }
                    else if (curveTool_0.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW && curveTool_1.CurveParam.Direction == CommonEnums.eArc3PDirection.kCCW)
                    {
                        curveParameter4.Direction = CommonEnums.eArc3PDirection.kCCW;
                    }
                    if (Math.Round(Math.Abs(curveParameter4.StartAngle - curveParameter4.EndAngle), 1) < 0.1)
                    {
                        LineTool line2 = LineTool.GetLine(new LineParameter(curveTool_0.CurveParam.EndPoint, curveTool_1.CurveParam.StartPoint));
                        line2.ShapeParam.Bevel = null;
                        line2.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool_0);
                        list.Add(line2);
                        list.Add(curveTool_1);
                        return list;
                    }
                    CommonEnums.PointDirection direction2 = PointHelper.GetDirection(curveTool_0.CurveParam.EndPoint, unitPoint2, curveTool_1.CurveParam.StartPoint);
                    if (direction2 == CommonEnums.PointDirection.Collinear)
                    {
                        curveParameter4.CenterPoint = UnitPoint.Empty;
                    }
                    if (!curveParameter4.CenterPoint.IsNaN && curveParameter4.ArcCenter.EqualsInPrecision(unitPoint2, CommonConstants.ArrangeTolerance))
                    {
                        IDrawObject drawObject3 = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, curveParameter4);
                        drawObject3.ShapeParam.Bevel = null;
                        drawObject3.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool_0);
                        list.Add(drawObject3);
                        list.Add(curveTool_1);
                    }
                    else
                    {
                        IDrawObject drawObject4 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineTool3.LineParam.EndPoint, lineTool4.LineParam.StartPoint));
                        drawObject4.ShapeParam.Bevel = null;
                        drawObject4.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                        list.Add(curveTool_0);
                        list.Add(drawObject4);
                        list.Add(curveTool_1);
                    }
                }
                else
                {
                    IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(curveTool_0.CurveParam.EndPoint, curveTool_1.CurveParam.StartPoint));
                    drawObject5.ShapeParam.Bevel = null;
                    drawObject5.BevelOperationMode = CommonEnums.BevelOperationMode.NormalExtended;
                    list.Add(curveTool_0);
                    list.Add(drawObject5);
                    list.Add(curveTool_1);
                }
            }
            return list;
        }

        private static void smethod_20(ref List<IDrawObject> list_1)
        {
            List<UnitPoint> list = new();
            UnitPoint unitPoint_ = UnitPoint.Empty;
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            LineTool lineTool = null;
            CurveTool curveTool = null;
            LineTool lineTool2 = null;
            CurveTool curveTool2 = null;
            _ = list_1.Count;
            CommonEnums.eShape eShape = CommonEnums.eShape.Line;
            HitUtil.ResolveIntersectionStatus resolveIntersectionStatus = HitUtil.ResolveIntersectionStatus.NonIntersecting;
            bool flag = false;
            for (int i = 0; i < list_1.Count - 1; i++)
            {
                int num = (i + 1) % list_1.Count;
                IDrawObject drawObject = list_1[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        curveTool = (CurveTool)drawObject;
                        eShape = CommonEnums.eShape.Curve;
                        break;
                    case CommonEnums.eShape.Line:
                        lineTool = (LineTool)drawObject;
                        eShape = CommonEnums.eShape.Line;
                        break;
                }
                for (int j = num; j < list_1.Count; j++)
                {
                    flag = false;
                    IDrawObject drawObject2 = list_1[j];
                    switch (eShape)
                    {
                        case CommonEnums.eShape.Line:
                            resolveIntersectionStatus = HitUtil.IsIntersectsWithLine(lineTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
                            break;
                        case CommonEnums.eShape.Curve:
                            resolveIntersectionStatus = HitUtil.IsIntersectsWithCurve(curveTool, drawObject2, ref unitPoint_, ref unitPoint_2, CommonConstants.ResolveTolerance);
                            break;
                    }
                    if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                    {
                        lineTool2 = (LineTool)drawObject2;
                    }
                    else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                    {
                        curveTool2 = (CurveTool)drawObject2;
                    }
                    switch (resolveIntersectionStatus)
                    {
                        case HitUtil.ResolveIntersectionStatus.ShapeClosed:
                            return;
                        default:
                            continue;
                        case HitUtil.ResolveIntersectionStatus.Shape1InsideShape2:
                            list_1.RemoveAt(i);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.Parallel:
                        case HitUtil.ResolveIntersectionStatus.Shape2InsideShape1:
                            list_1.RemoveAt(j);
                            flag = true;
                            break;
                        case HitUtil.ResolveIntersectionStatus.IsIntersecting:
                        case HitUtil.ResolveIntersectionStatus.Overlaps:
                            if (smethod_21(list_1, i, j))
                            {
                                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool.LineParam.EndPoint = unitPoint_;
                                }
                                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool.CurveParam.EndPoint = unitPoint_;
                                }
                                if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool2.LineParam.StartPoint = unitPoint_;
                                }
                                else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool2.CurveParam.StartPoint = unitPoint_;
                                }
                                for (int k = i + 1; k < j; k++)
                                {
                                    list_1.RemoveAt(i + 1);
                                }
                            }
                            else
                            {
                                if (drawObject.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool.LineParam.StartPoint = unitPoint_;
                                }
                                else if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool.CurveParam.StartPoint = unitPoint_;
                                }
                                if (drawObject2.ObjectType == CommonEnums.eShape.Line)
                                {
                                    lineTool2.LineParam.EndPoint = unitPoint_;
                                }
                                else if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                                {
                                    curveTool2.CurveParam.EndPoint = unitPoint_;
                                }
                                if (i == 0 && j == list_1.Count - 1)
                                {
                                    break;
                                }
                                smethod_22(list_1, i, j);
                            }
                            list.Add(unitPoint_);
                            flag = true;
                            break;
                    }
                    break;
                }
                if (flag)
                {
                    i = -1;
                }
            }
        }

        private static bool smethod_21(List<IDrawObject> list_1, int int_0, int int_1)
        {
            if (int_0 + 1 == int_1)
            {
                return true;
            }
            double num = 0.0;
            double num2 = 0.0;
            for (int i = int_0 + 1; i < int_1; i++)
            {
                IDrawObject drawObject = list_1[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveTool curveTool = (CurveTool)drawObject;
                            num += Math.Abs(Math.PI * 2.0 * curveTool.CurveParam.Radius * curveTool.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            num += PointHelper.Distance(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
                            break;
                        }
                }
            }
            for (int j = int_1 + 1; j < list_1.Count; j++)
            {
                IDrawObject drawObject = list_1[j];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveTool curveTool2 = (CurveTool)drawObject;
                            num2 += Math.Abs(Math.PI * 2.0 * curveTool2.CurveParam.Radius * curveTool2.CurveParam.SweepAngle / 360.0);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineTool lineTool2 = (LineTool)drawObject;
                            num2 += PointHelper.Distance(lineTool2.LineParam.StartPoint, lineTool2.LineParam.EndPoint);
                            break;
                        }
                }
            }
            if (int_0 > 0)
            {
                for (int k = 0; k < int_0; k++)
                {
                    IDrawObject drawObject = list_1[k];
                    switch (drawObject.ObjectType)
                    {
                        case CommonEnums.eShape.Curve:
                            {
                                CurveTool curveTool3 = (CurveTool)drawObject;
                                num2 += Math.Abs(Math.PI * 2.0 * curveTool3.CurveParam.Radius * curveTool3.CurveParam.SweepAngle / 360.0);
                                break;
                            }
                        case CommonEnums.eShape.Line:
                            {
                                LineTool lineTool3 = (LineTool)drawObject;
                                num2 += PointHelper.Distance(lineTool3.LineParam.StartPoint, lineTool3.LineParam.EndPoint);
                                break;
                            }
                    }
                }
            }
            return num < num2;
        }

        private static void smethod_22(List<IDrawObject> list_1, int int_0, int int_1)
        {
            int count = list_1.Count;
            for (int i = int_1 + 1; i < count; i++)
            {
                list_1.RemoveAt(int_1 + 1);
            }
            for (int j = 0; j < int_0; j++)
            {
                list_1.RemoveAt(0);
            }
        }

        private static void smethod_23(CAMShapeTool camshapeTool_1)
        {
            if (camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects != null && camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count > 0)
            {
                for (int i = 0; i < camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count; i++)
                {
                    IDrawObject idrawObject_0 = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects[i];
                    if (idrawObject_0 != null)
                    {
                        IDrawObject drawObject = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Where((IDrawObject x) => x.Id == idrawObject_0.Id).FirstOrDefault();
                        if (drawObject != null)
                        {
                            drawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(idrawObject_0.ShapeParam.Bevel);
                        }
                    }
                }
            }
            if (camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects == null)
            {
                return;
            }
            for (int num = 0; num < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; num++)
            {
                CloseShapeTool closeShapeTool_0 = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[num];
                if (closeShapeTool_0 == null)
                {
                    continue;
                }
                CloseShapeTool closeShapeTool = camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => closeShapeTool2.Id == closeShapeTool_0.Id).FirstOrDefault();
                if (closeShapeTool == null)
                {
                    continue;
                }
                for (int num2 = 0; num2 < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; num2++)
                {
                    IDrawObject idrawObject_1 = closeShapeTool_0.CloseShapeParam.DrawingObjects[num2];
                    if (idrawObject_1 != null)
                    {
                        IDrawObject drawObject2 = closeShapeTool.CloseShapeParam.DrawingObjects.Where((IDrawObject x) => x.Id == idrawObject_1.Id).FirstOrDefault();
                        if (drawObject2 != null)
                        {
                            drawObject2.ShapeParam.Bevel = idrawObject_1.ShapeParam.Bevel;
                        }
                    }
                }
            }
        }

        private static Class1310 smethod_24(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            Class1310 @class = new();
            if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Line)
            {
                List<UnitPoint> list = smethod_27(idrawObject_0);
                UnitPoint[] polylinePoints = LineHelper.GetPolylinePoints(idrawObject_1 as LineTool, list.Count);
                @class.Points.AddRange(polylinePoints);
            }
            else if (idrawObject_0.ObjectType == CommonEnums.eShape.Curve && idrawObject_1.ObjectType == CommonEnums.eShape.Curve)
            {
                List<UnitPoint> list2 = smethod_27(idrawObject_0);
                List<UnitPoint> list3 = smethod_27(idrawObject_1);
                int num = list2.Count - list3.Count;
                if (num > 0)
                {
                    @class.Points.AddRange(list3);
                    for (int i = 0; i < num; i++)
                    {
                        @class.Points.Add(list3.Last());
                    }
                }
                else if (num < 0)
                {
                    for (int j = 0; j < Math.Abs(num); j++)
                    {
                        list3.Remove(list3.Last());
                    }
                    @class.Points.AddRange(list3);
                }
                else if (num == 0)
                {
                    @class.Points.AddRange(list3);
                }
            }
            return @class;
        }

        private static double smethod_25(double double_2, double double_3)
        {
            return double_3 * Math.Tan(ConversionHelper.DegressToRadians(double_2));
        }

        private static CloseShapeTool smethod_26(CAMShapeTool camshapeTool_1)
        {
            bool flag = false;
            CloseShapeTool result = null;
            if (camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.Id == string_0)
            {
                result = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
                flag = true;
            }
            if (!flag)
            {
                for (int i = 0; i < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    CloseShapeTool closeShapeTool = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[i];
                    if (closeShapeTool != null && closeShapeTool.Id == string_0)
                    {
                        result = closeShapeTool;
                        break;
                    }
                }
            }
            return result;
        }

        private static List<UnitPoint> smethod_27(IDrawObject idrawObject_0)
        {
            int int_ = bool_0 ? 360 : 180;
            int int_2 = bool_0 ? 360 : 180;
            return idrawObject_0.ObjectType switch
            {
                CommonEnums.eShape.Curve => ArcHelper.GetPolylinePoints(idrawObject_0 as CurveTool, int_).ToList(),
                CommonEnums.eShape.Circle => CircleHelper.GetPolylinePoints(idrawObject_0 as CircleTool, int_2).ToList(),
                _ => idrawObject_0.GetPolylinePoints(isAllPoints: true).ToList(),
            };
        }

        private static List<Point> smethod_28(List<UnitPoint> list_1)
        {
            List<Point> pointCollection = new(list_1.Count);
            for (int i = 0; i < list_1.Count; i++)
            {
                UnitPoint unitPoint = list_1[i];
                pointCollection.Add(new Point(unitPoint.X, unitPoint.Y));
            }
            return pointCollection;
        }

        private static Class1314 smethod_29(IBevel ibevel_0, Class1314 class1314_0)
        {
            if (ibevel_0 == null)
            {
                if (class1314_0 == null)
                {
                    Class1314 @class = new();
                    @class.Double_1 = double_1;
                    return @class;
                }
                Class1314 class2 = new();
                class2.Double_4 = class1314_0.Double_4;
                class2.Double_2 = class1314_0.Double_2;
                class2.Double_1 = class1314_0.Double_1;
                class2.Double_3 = class1314_0.Double_3;
                class2.Double_0 = class1314_0.Double_0;
                return class2;
            }
            Class1314 class3 = new();
            class3.Double_4 = ibevel_0.BottomAngle;
            class3.Double_2 = ibevel_0.BottomHeight;
            class3.Double_1 = ibevel_0.SideHeight;
            class3.Double_3 = ibevel_0.TopAngle;
            class3.Double_0 = ibevel_0.TopHeight;
            return class3;
        }

        private static void smethod_30(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Side:
                    if (closeShapeTool_0.IsOuterShape)
                    {
                        mSideBevelCamShape.CloseShapeTool_0 = closeShapeTool_0;
                    }
                    else
                    {
                        mSideBevelCamShape.List_0.Add(closeShapeTool_0);
                    }
                    break;
                case BevelCuttingType.Top:
                    if (closeShapeTool_0.IsOuterShape)
                    {
                        mTopBevelCamShape.CloseShapeTool_0 = closeShapeTool_0;
                    }
                    else
                    {
                        mTopBevelCamShape.List_0.Add(closeShapeTool_0);
                    }
                    break;
                case BevelCuttingType.Bottom:
                    if (closeShapeTool_0.IsOuterShape)
                    {
                        mBottomBevelCamShape.CloseShapeTool_0 = closeShapeTool_0;
                    }
                    else
                    {
                        mBottomBevelCamShape.List_0.Add(closeShapeTool_0);
                    }
                    break;
            }
        }

        private static void smethod_31(ref CloseShapeTool closeShapeTool_0, ref CloseShapeTool closeShapeTool_1, ref CloseShapeTool closeShapeTool_2)
        {
            int num = -1;
            int num2 = 0;
            int num3;
            int num4;
            while (true)
            {
                if (num2 >= closeShapeTool_0.CloseShapeParam.DrawingObjects.Count)
                {
                    return;
                }
                IDrawObject idrawObject_0 = closeShapeTool_0.CloseShapeParam.DrawingObjects[num2];
                if (idrawObject_0 != null)
                {
                    num++;
                    num3 = closeShapeTool_1.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id);
                    if (num3 != -1)
                    {
                        num4 = closeShapeTool_2.CloseShapeParam.DrawingObjects.FindIndex((IDrawObject drawObject) => drawObject.Id == idrawObject_0.Id);
                        if (num4 != -1)
                        {
                            break;
                        }
                    }
                }
                num2++;
            }
            closeShapeTool_0.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(num, closeShapeTool_0.CloseShapeParam.DrawingObjects);
            closeShapeTool_1.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(num3, closeShapeTool_1.CloseShapeParam.DrawingObjects);
            closeShapeTool_2.CloseShapeParam.DrawingObjects = ShapeHelper.ReOrderShapes(num4, closeShapeTool_2.CloseShapeParam.DrawingObjects);
        }

        private static bool smethod_32(IBevel ibevel_0)
        {
            IsTopBevelProper = false;
            IsBottomBevelProper = false;
            CAMShapeTool camshapeTool_ = ShapeHelper.CloneCamShapeWithSameId(camshapeTool_0);
            smethod_3(ref camshapeTool_, ibevel_0);
            IsTopBevelProper = smethod_33(camshapeTool_, mTopBevelCamShape, ibevel_0, BevelCuttingType.Top);
            IsBottomBevelProper = smethod_33(camshapeTool_, mBottomBevelCamShape, ibevel_0, BevelCuttingType.Bottom);
            ValidAdjacentEdges = true;
            bool flag = true;
            bool flag2 = true;
            if (ibevel_0 != null && ibevel_0.AppliedOn == 0)
            {
                flag = smethod_44(camshapeTool_, BevelCuttingType.Top);
                flag2 = smethod_44(camshapeTool_, BevelCuttingType.Bottom);
            }
            if (!flag || !flag2)
            {
                ValidAdjacentEdges = false;
            }
            if (IsTopBevelProper)
            {
                return IsBottomBevelProper;
            }
            return false;
        }

        private static bool smethod_33(CAMShapeTool camshapeTool_1, Class1311 class1311_3, IBevel ibevel_0, BevelCuttingType bevelCuttingType_0)
        {
            if (class1311_3 == null)
            {
                return false;
            }
            if (!BevelOffset.ValidateBevelOffset(mCurrentCanvas, camshapeTool_1, bevelCuttingType_0, bool_3: false))
            {
                return false;
            }
            if (!smethod_34(class1311_3))
            {
                return false;
            }
            if (!smethod_40(mSideBevelCamShape, class1311_3, bevelCuttingType_0, ibevel_0))
            {
                return false;
            }
            return true;
        }

        private static bool smethod_34(Class1311 class1311_3)
        {
            bool flag = false;
            bool flag2 = false;
            if (class1311_3.List_0.Count > 0)
            {
                for (int i = 0; i < class1311_3.List_0.Count; i++)
                {
                    CloseShapeTool closeShapeTool = class1311_3.List_0[i];
                    if (closeShapeTool != null && ((flag = smethod_35(class1311_3.CloseShapeTool_0, closeShapeTool)) || (flag2 = smethod_36(class1311_3.CloseShapeTool_0, closeShapeTool))))
                    {
                        break;
                    }
                }
                if (class1311_3.List_0.Count > 1 && !flag && !flag2)
                {
                    bool flag3 = false;
                    for (int j = 0; j < class1311_3.List_0.Count; j++)
                    {
                        CloseShapeTool closeShapeTool_ = class1311_3.List_0[j];
                        for (int k = j + 1; k < class1311_3.List_0.Count; k++)
                        {
                            CloseShapeTool closeShapeTool_2 = class1311_3.List_0[k];
                            if (flag = smethod_35(closeShapeTool_, closeShapeTool_2))
                            {
                                flag3 = true;
                                break;
                            }
                        }
                        if (flag3)
                        {
                            break;
                        }
                    }
                }
            }
            if (!flag)
            {
                return !flag2;
            }
            return false;
        }

        private static bool smethod_35(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_0, closeShapeTool_1);
            if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.Intersection)
            {
                return true;
            }
            return false;
        }

        private static bool smethod_36(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = smethod_37(closeShapeTool_0, closeShapeTool_1);
            if (manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside)
            {
                return false;
            }
            return true;
        }

        private static ManualNestingCollisionResult smethod_37(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            RectangleF currentLocation = closeShapeTool_0.CurrentLocation;
            RectangleF currentLocation2 = closeShapeTool_1.CurrentLocation;
            if (!currentLocation.IntersectsWith(currentLocation2))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            if (closeShapeTool_0.IsCircle)
            {
                CircleParameter circleParameter = closeShapeTool_0.LineCurvesLight.FirstOrDefault() as CircleParameter;
                if (closeShapeTool_1.IsCircle)
                {
                    CircleParameter circleParameter2 = closeShapeTool_1.LineCurvesLight.FirstOrDefault() as CircleParameter;
                    IntersectionDetectionHelper.IntersectionResult intersectionResult_ = IntersectionDetectionHelper.CheckIntersection(circleParameter.CenterPoint, circleParameter.Radius, circleParameter2.CenterPoint, circleParameter2.Radius);
                    return new ManualNestingCollisionResult(intersectionResult_);
                }
                List<IShapeParameter> lineCurvesLight = closeShapeTool_1.LineCurvesLight;
                RectangleF rectangleF_ = RectangleF.Intersect(currentLocation, currentLocation2);
                rectangleF_.Inflate(1.0, 1.0);
                List<IShapeParameter> list = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_, lineCurvesLight);
                foreach (IShapeParameter item in list)
                {
                    if (item is LightLineParameter)
                    {
                        LightLineParameter movingLine = item as LightLineParameter;
                        CollisionStatus collisionStatus = ShapeIntersectionHelperExtended.CircleLineIntersectionOnly(circleParameter, movingLine);
                        if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return smethod_38(collisionStatus);
                        }
                    }
                    else if (item is LightCurveParameter)
                    {
                        LightCurveParameter movingCurve = item as LightCurveParameter;
                        CollisionStatus collisionStatus2 = ShapeIntersectionHelperExtended.CircleCurveIntersectionOnly(circleParameter, movingCurve);
                        if (collisionStatus2.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return smethod_38(collisionStatus2);
                        }
                    }
                }
                if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint))
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            if (closeShapeTool_1.IsCircle)
            {
                CircleParameter movingCircle = closeShapeTool_1.LineCurvesLight.FirstOrDefault() as CircleParameter;
                List<IShapeParameter> lineCurvesLight2 = closeShapeTool_0.LineCurvesLight;
                RectangleF rectangleF_2 = RectangleF.Intersect(currentLocation, currentLocation2);
                rectangleF_2.Inflate(1.0, 1.0);
                List<IShapeParameter> list2 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_2, lineCurvesLight2);
                foreach (IShapeParameter item2 in list2)
                {
                    if (item2 is LightLineParameter)
                    {
                        LightLineParameter fixedLine = item2 as LightLineParameter;
                        CollisionStatus collisionStatus3 = ShapeIntersectionHelperExtended.LineCircleIntersectionOnly(fixedLine, movingCircle);
                        if (collisionStatus3.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return smethod_38(collisionStatus3);
                        }
                    }
                    else if (item2 is LightCurveParameter)
                    {
                        LightCurveParameter fixedCurve = item2 as LightCurveParameter;
                        CollisionStatus collisionStatus4 = ShapeIntersectionHelperExtended.CurveCircleIntersectionOnly(fixedCurve, movingCircle);
                        if (collisionStatus4.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return smethod_38(collisionStatus4);
                        }
                    }
                }
                if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint))
                {
                    return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
                }
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
            }
            List<IShapeParameter> lineCurvesLight3 = closeShapeTool_0.LineCurvesLight;
            List<IShapeParameter> lineCurvesLight4 = closeShapeTool_1.LineCurvesLight;
            RectangleF rectangleF_3 = RectangleF.Intersect(currentLocation, currentLocation2);
            rectangleF_3.Inflate(1.0, 1.0);
            List<IShapeParameter> list3 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight3);
            List<IShapeParameter> list4 = ShapeIntersectionHelperExtended.RectangleLineCurveIntersectionExtended(ref rectangleF_3, lineCurvesLight4);
            foreach (IShapeParameter item3 in list3)
            {
                if (item3 is LightLineParameter)
                {
                    LightLineParameter fixedLine2 = item3 as LightLineParameter;
                    foreach (IShapeParameter item4 in list4)
                    {
                        if (item4 is LightLineParameter)
                        {
                            LightLineParameter movingLine2 = item4 as LightLineParameter;
                            CollisionStatus collisionStatus5 = ShapeIntersectionHelperExtended.LineLineIntersectionOnly(fixedLine2, movingLine2);
                            if (collisionStatus5.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                            {
                                return smethod_38(collisionStatus5);
                            }
                        }
                        else
                        {
                            LightCurveParameter movingCurve2 = item4 as LightCurveParameter;
                            CollisionStatus collisionStatus6 = ShapeIntersectionHelperExtended.LineCurveIntersectionOnly(fixedLine2, movingCurve2);
                            if (collisionStatus6.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                            {
                                return smethod_38(collisionStatus6);
                            }
                        }
                    }
                    continue;
                }
                LightCurveParameter fixedCurve2 = item3 as LightCurveParameter;
                foreach (IShapeParameter item5 in list4)
                {
                    if (item5 is LightLineParameter)
                    {
                        LightLineParameter movingLine3 = item5 as LightLineParameter;
                        CollisionStatus collisionStatus7 = ShapeIntersectionHelperExtended.CurveLineIntersectionOnly(fixedCurve2, movingLine3);
                        if (collisionStatus7.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return smethod_38(collisionStatus7);
                        }
                    }
                    else
                    {
                        LightCurveParameter movingCurve3 = item5 as LightCurveParameter;
                        CollisionStatus collisionStatus8 = ShapeIntersectionHelperExtended.CurveCurveIntersectionOnly(fixedCurve2, movingCurve3);
                        if (collisionStatus8.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                        {
                            return smethod_38(collisionStatus8);
                        }
                    }
                }
            }
            if (closeShapeTool_0.IsPointInside(closeShapeTool_1.FirstShapePoint))
            {
                return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside);
            }
            return new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection);
        }

        private static ManualNestingCollisionResult smethod_38(CollisionStatus collisionStatus_0)
        {
            return collisionStatus_0.Intersection switch
            {
                CollisionStatus.IntersectionStatus.NoIntersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.NoIntersection),
                CollisionStatus.IntersectionStatus.Intersection => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.Intersection),
                CollisionStatus.IntersectionStatus.IsInside => new ManualNestingCollisionResult(IntersectionDetectionHelper.IntersectionResult.IsInside),
                _ => throw new ArgumentOutOfRangeException(),
            };
        }

        private static bool smethod_39(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_0 != null && idrawObject_1 != null)
            {
                return idrawObject_0.ObjectType == idrawObject_1.ObjectType;
            }
            return false;
        }

        private static bool smethod_40(Class1311 class1311_3, Class1311 class1311_4, BevelCuttingType bevelCuttingType_0, IBevel ibevel_0)
        {
            try
            {
                if (ibevel_0 != null && (ibevel_0.TopHeight != 0.0 || ibevel_0.BottomHeight != 0.0))
                {
                    bool flag = true;
                    if (ibevel_0.AppliedOn == 0)
                    {
                        return true;
                    }
                    if (ibevel_0.AppliedOn == 1)
                    {
                        CloseShapeTool closeShapeTool = (class1311_3.CloseShapeTool_0.Id == string_0) ? class1311_3.CloseShapeTool_0 : class1311_3.List_0.FirstOrDefault((CloseShapeTool closeShapeTool3) => closeShapeTool3.Id == string_0);
                        if (closeShapeTool == null)
                        {
                            return false;
                        }
                        int num = class1311_3.List_0.IndexOf(closeShapeTool);
                        CloseShapeTool closeShapeTool_ = class1311_4.CloseShapeTool_0;
                        if (num > -1)
                        {
                            closeShapeTool_ = class1311_4.List_0[num];
                        }
                        flag = smethod_41(closeShapeTool, closeShapeTool_, bevelCuttingType_0, ibevel_0);
                    }
                    else
                    {
                        if (!(flag = smethod_41(class1311_3.CloseShapeTool_0, class1311_4.CloseShapeTool_0, bevelCuttingType_0, ibevel_0)))
                        {
                            return flag;
                        }
                        for (int num2 = 0; num2 < class1311_3.List_0.Count; num2++)
                        {
                            CloseShapeTool closeShapeTool2 = class1311_3.List_0[num2];
                            CloseShapeTool closeShapeTool_2 = class1311_4.List_0[num2];
                            if (flag = smethod_41(closeShapeTool2, closeShapeTool_2, bevelCuttingType_0, ibevel_0))
                            {
                                flag = smethod_42(class1311_4.CloseShapeTool_0, closeShapeTool2) && smethod_42(class1311_4.CloseShapeTool_0, closeShapeTool_2);
                            }
                            if (!flag)
                            {
                                break;
                            }
                        }
                    }
                    return flag;
                }
                return true;
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                IsTopBevelProper = false;
                return false;
            }
        }

        private static bool smethod_41(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, BevelCuttingType bevelCuttingType_0, IBevel ibevel_0)
        {
            bool flag = false;
            switch (bevelCuttingType_0)
            {
                case BevelCuttingType.Top:
                    flag = ibevel_0.TopHeight > 0.0 && ibevel_0.TopAngle > 0.0;
                    break;
                case BevelCuttingType.Bottom:
                    flag = ibevel_0.BottomHeight > 0.0 && ibevel_0.BottomAngle > 0.0;
                    break;
            }
            bool flag2 = true;
            if (closeShapeTool_0.IsOuterShape)
            {
                if (flag)
                {
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            flag2 = smethod_42(closeShapeTool_0, closeShapeTool_1);
                            break;
                        case BevelCuttingType.Bottom:
                            flag2 = smethod_42(closeShapeTool_1, closeShapeTool_0);
                            break;
                    }
                }
                if (!flag2)
                {
                    return flag2;
                }
            }
            else
            {
                if (flag)
                {
                    switch (bevelCuttingType_0)
                    {
                        case BevelCuttingType.Top:
                            flag2 = smethod_42(closeShapeTool_1, closeShapeTool_0);
                            break;
                        case BevelCuttingType.Bottom:
                            flag2 = smethod_42(closeShapeTool_0, closeShapeTool_1);
                            break;
                    }
                }
                if (!flag2)
                {
                    return flag2;
                }
            }
            return flag2;
        }

        private static bool smethod_42(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            ManualNestingCollisionResult manualNestingCollisionResult = ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_0, closeShapeTool_1);
            return manualNestingCollisionResult.IntersectionResult == IntersectionDetectionHelper.IntersectionResult.IsInside;
        }

        private static bool smethod_44(CAMShapeTool camshapeTool_1, BevelCuttingType bevelCuttingType_0)
        {
            CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer;
            CloseShapeTool closeShapeTool_ = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape;
            if (bevelCuttingType_0 == BevelCuttingType.Bottom)
            {
                closeShapeTool_ = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape;
            }
            if (!smethod_45(closedShapeOuterLayer, closeShapeTool_))
            {
                return false;
            }
            int num = 0;
            while (true)
            {
                if (num < camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Count)
                {
                    CloseShapeTool closeShapeTool = camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects[num];
                    if (closeShapeTool != null)
                    {
                        closeShapeTool_ = closeShapeTool.TopBevelCloseShape;
                        if (bevelCuttingType_0 == BevelCuttingType.Bottom)
                        {
                            closeShapeTool_ = closeShapeTool.BottomBevelCloseShape;
                        }
                        if (!smethod_45(closeShapeTool, closeShapeTool_))
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return true;
            }
            return false;
        }

        private static bool smethod_45(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            if (closeShapeTool_0 != null && closeShapeTool_1 != null)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                List<IDrawObject> drawingObjects2 = closeShapeTool_0.CloseShapeParam.DrawingObjects;
                if (drawingObjects.Count == 1)
                {
                    return true;
                }
                int num = 0;
                while (true)
                {
                    if (num < drawingObjects.Count)
                    {
                        IDrawObject idrawObject_0 = drawingObjects[num];
                        int nextIndex = ShapeHelper.GetNextIndex(num, drawingObjects.Count);
                        IDrawObject idrawObject_1 = drawingObjects[nextIndex];
                        if (idrawObject_1 != null)
                        {
                            bool flag = ShapeHelper.IsObjectsConnected(idrawObject_0, idrawObject_1);
                            CollisionStatus collisionStatus = IntersectionHelper.CheckIntersection(idrawObject_0, idrawObject_1);
                            if (flag || collisionStatus.Intersection != CollisionStatus.IntersectionStatus.NoIntersection)
                            {
                                IDrawObject drawObject = drawingObjects2.FirstOrDefault((IDrawObject drawObject3) => drawObject3.Id == idrawObject_0.Id || drawObject3.FamilyId == idrawObject_0.FamilyId);
                                IDrawObject drawObject2 = drawingObjects2.FirstOrDefault((IDrawObject drawObject3) => drawObject3.Id == idrawObject_1.Id || drawObject3.FamilyId == idrawObject_1.FamilyId);
                                if (drawObject != null && drawObject2 != null && !ShapeHelper.smethod_63(drawObject, drawObject2, drawingObjects2))
                                {
                                    break;
                                }
                            }
                        }
                        num++;
                        continue;
                    }
                    return true;
                }
                return false;
            }
            return true;
        }

        internal static List<SceneMesh> Get3DMeshGeometries()
        {
            List<SceneMesh> meshes = smethod_56(smethod_53(), out bool topValid, out bool bottomValid);
            IsTopBevelProper &= topValid;
            IsBottomBevelProper &= bottomValid;
            return meshes;
        }

        internal static Func<List<SceneMesh>> Prepare3DMeshGeneration()
        {
            if (!IsTopBevelProper || !IsBottomBevelProper)
            {
                return null;
            }

            Class1312 contours = smethod_53();
            return () => smethod_56(contours, out _, out _);
        }

        private static Class1312 smethod_53()
        {
            Class1312 @class = new();
            if (class1308_0 == null)
            {
                return @class;
            }
            Class1308 class2 = class1308_0;
            @class.List_0 = smethod_54(class2.Class1309_0);
            for (int i = 0; i < class2.List_0.Count; i++)
            {
                Class1309 class1309_ = class2.List_0[i];
                List<Class1313> item = smethod_54(class1309_);
                @class.List_1.Add(item);
            }
            class1308_0 = null;
            return @class;
        }

        private static List<Class1313> smethod_54(Class1309 class1309_0)
        {
            List<Class1313> list = new();
            int num = smethod_55(class1309_0.List_1);
            int num2 = 0;
            Class1314 class1314_ = null;
            while (num2 < class1309_0.List_1.Count)
            {
                Class1310 @class = class1309_0.List_1[num];
                List<Point> pointCollection = smethod_28(@class.Points);
                List<Point> pointCollection2 = smethod_28(@class.Points);
                List<Point> pointCollection3 = smethod_28(@class.Points);
                if (num < class1309_0.List_0.Count)
                {
                    Class1310 class2 = class1309_0.List_0[num];
                    pointCollection2 = smethod_28(class2.Points);
                }
                if (num < class1309_0.List_2.Count)
                {
                    Class1310 class3 = class1309_0.List_2[num];
                    pointCollection3 = smethod_28(class3.Points);
                }
                Class1314 class4 = smethod_29(@class.Bevel, class1314_);
                Class1314 class5 = new();
                class5.Double_4 = class4.Double_4;
                class5.Double_2 = class4.Double_2;
                class5.Double_1 = class4.Double_1;
                class5.Double_3 = class4.Double_3;
                class5.Double_0 = class4.Double_0;
                class1314_ = class5;
                if (pointCollection.Count == pointCollection2.Count && pointCollection.Count == pointCollection3.Count)
                {
                    for (int i = 0; i < pointCollection.Count; i++)
                    {
                        list.Add(new Class1313
                        {
                            Point_0 = pointCollection[i],
                            Point_2 = pointCollection3[i],
                            Point_1 = pointCollection2[i],
                            Class1314_0 = class4
                        });
                    }
                }
                else
                {
                    bool flag = pointCollection.Count != pointCollection2.Count;
                    bool flag2 = pointCollection.Count != pointCollection3.Count;
                    if (flag && flag2)
                    {
                        for (int j = 0; j < pointCollection.Count; j++)
                        {
                            list.Add(new Class1313
                            {
                                Point_0 = pointCollection[j],
                                Point_2 = pointCollection[j],
                                Point_1 = pointCollection[j],
                                Class1314_0 = class4
                            });
                        }
                    }
                    else if (flag)
                    {
                        for (int k = 0; k < pointCollection.Count; k++)
                        {
                            list.Add(new Class1313
                            {
                                Point_0 = pointCollection[k],
                                Point_2 = pointCollection3[k],
                                Point_1 = pointCollection[k],
                                Class1314_0 = class4
                            });
                        }
                    }
                    else if (flag2)
                    {
                        for (int l = 0; l < pointCollection.Count; l++)
                        {
                            list.Add(new Class1313
                            {
                                Point_0 = pointCollection[l],
                                Point_2 = pointCollection[l],
                                Point_1 = pointCollection2[l],
                                Class1314_0 = class4
                            });
                        }
                    }
                }
                num2++;
                num++;
                if (num == class1309_0.List_1.Count)
                {
                    num = 0;
                }
            }
            return list;
        }

        private static int smethod_55(List<Class1310> list_1)
        {
            int num = list_1.IndexOf(list_1.FirstOrDefault((Class1310 class1310_0) => class1310_0.Bevel != null));
            if (num < 0)
            {
                return 0;
            }
            return num;
        }

        private static List<SceneMesh> smethod_56(Class1312 contours, out bool topValid, out bool bottomValid)
        {
            topValid = true;
            bottomValid = true;
            List<SceneMesh> meshes = [];
            int last = contours.List_0.Count - 1;
            if (last > 0)
            {
                SceneMesh top = smethod_58(contours.List_0, contours.List_1, bool_4: true);
                if (top == null)
                {
                    topValid = false;
                    return null;
                }

                SceneMesh bottom = smethod_58(contours.List_0, contours.List_1, bool_4: false);
                if (bottom == null)
                {
                    bottomValid = false;
                    return null;
                }

                meshes.Add(top);
                meshes.Add(bottom);
                meshes.Add(smethod_57(contours.List_0));
            }

            foreach (List<Class1313> inner in contours.List_1)
            {
                if (inner.Count > 1)
                {
                    meshes.Add(smethod_57(inner));
                }
            }
            return meshes;
        }

        private static SceneMesh smethod_57(List<Class1313> contour)
        {
            List<Vector3> positions = new(contour.Count * 12);
            List<int> indices = new(contour.Count * 18);
            for (int i = 1; i < contour.Count; i++)
            {
                smethod_59(contour[i - 1], contour[i], positions, indices);
            }

            smethod_59(contour[^1], contour[0], positions, indices);
            return new SceneMesh(positions.ToArray(), [], indices.ToArray());
        }

        private static SceneMesh smethod_58(List<Class1313> list_1, List<List<Class1313>> list_2, bool bool_4)
        {
            Class1313 @class = list_1.FirstOrDefault();
            if (@class == null)
            {
                return null;
            }

            List<Point> list = new();
            double num;
            if (bool_4)
            {
                num = @class.Class1314_0.Double_1 + @class.Class1314_0.Double_0 + @class.Class1314_0.Double_2;
                foreach (Class1313 item in list_1)
                {
                    list.Add(item.Point_1);
                }
            }
            else
            {
                num = 0.0;
                foreach (Class1313 item2 in list_1)
                {
                    list.Add(item2.Point_2);
                }
            }
            List<List<Point>> list2 = new();
            if (bool_4)
            {
                foreach (List<Class1313> item3 in list_2)
                {
                    List<Point> list3 = new();
                    foreach (Class1313 item4 in item3)
                    {
                        list3.Add(item4.Point_1);
                    }
                    list2.Add(list3);
                }
            }
            else
            {
                foreach (List<Class1313> item5 in list_2)
                {
                    List<Point> list4 = new();
                    foreach (Class1313 item6 in item5)
                    {
                        list4.Add(item6.Point_2);
                    }
                    list2.Add(list4);
                }
            }
            Surface3DHelper surface3DHelper = new();
            Surface3DHelper.Surface3DHelperData surface3DHelperData_ = new(list, list2, num);
            return surface3DHelper.CreateSurface(surface3DHelperData_);
        }

        private static void smethod_59(Class1313 class1313_0, Class1313 class1313_1, List<Vector3> positions, List<int> indices)
        {
            Vector3 point3D_ = ToVertex(class1313_0.Point_2.X, class1313_0.Point_2.Y, 0.0);
            Vector3 point3D_2 = ToVertex(class1313_1.Point_2.X, class1313_1.Point_2.Y, 0.0);
            Vector3 point3D_3 = ToVertex(class1313_1.Point_0.X, class1313_1.Point_0.Y, class1313_1.Class1314_0.Double_2);
            Vector3 point3D_4 = ToVertex(class1313_0.Point_0.X, class1313_0.Point_0.Y, class1313_0.Class1314_0.Double_2);
            Vector3 point3D_5 = ToVertex(class1313_0.Point_0.X, class1313_0.Point_0.Y, class1313_0.Class1314_0.Double_2);
            Vector3 point3D_6 = ToVertex(class1313_1.Point_0.X, class1313_1.Point_0.Y, class1313_1.Class1314_0.Double_2);
            Vector3 point3D_7 = ToVertex(class1313_1.Point_0.X, class1313_1.Point_0.Y, class1313_1.Class1314_0.Double_1 + class1313_1.Class1314_0.Double_2);
            Vector3 point3D_8 = ToVertex(class1313_0.Point_0.X, class1313_0.Point_0.Y, class1313_0.Class1314_0.Double_1 + class1313_0.Class1314_0.Double_2);
            Vector3 point3D_9 = ToVertex(class1313_0.Point_0.X, class1313_0.Point_0.Y, class1313_0.Class1314_0.Double_2 + class1313_0.Class1314_0.Double_1);
            Vector3 point3D_10 = ToVertex(class1313_1.Point_0.X, class1313_1.Point_0.Y, class1313_1.Class1314_0.Double_2 + class1313_1.Class1314_0.Double_1);
            Vector3 point3D_11 = ToVertex(class1313_1.Point_1.X, class1313_1.Point_1.Y, class1313_1.Class1314_0.Double_1 + class1313_1.Class1314_0.Double_2 + class1313_1.Class1314_0.Double_0);
            Vector3 point3D_12 = ToVertex(class1313_0.Point_1.X, class1313_0.Point_1.Y, class1313_0.Class1314_0.Double_1 + class1313_0.Class1314_0.Double_2 + class1313_0.Class1314_0.Double_0);
            smethod_60(point3D_, point3D_2, point3D_3, point3D_4, positions, indices);
            smethod_60(point3D_5, point3D_6, point3D_7, point3D_8, positions, indices);
            smethod_60(point3D_9, point3D_10, point3D_11, point3D_12, positions, indices);
        }

        private static void smethod_60(Vector3 point3D_0, Vector3 point3D_1, Vector3 point3D_2, Vector3 point3D_3, List<Vector3> positions, List<int> indices)
        {
            int index = positions.Count;
            positions.Add(point3D_0);
            positions.Add(point3D_1);
            positions.Add(point3D_2);
            positions.Add(point3D_3);
            indices.Add(index);
            indices.Add(index + 1);
            indices.Add(index + 2);
            indices.Add(index + 2);
            indices.Add(index + 3);
            indices.Add(index);
        }

        private static Vector3 ToVertex(double x, double y, double z) => new((float)x, (float)y, (float)z);

        private static void smethod_61(CloseShapeTool closeShapeTool_0)
        {
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(closeShapeTool_0);
        }

    }
}
