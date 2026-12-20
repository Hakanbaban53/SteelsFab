using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class ContourChainBuilder
    {
        private enum Enum11
        {

        }

        private enum Enum12
        {

        }

        private class Class1239
        {
            [CompilerGenerated]
            private bool bool_0;

            [CompilerGenerated]
            private Enum12 enum12_0;

            [CompilerGenerated]
            private int int_0;

            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private QuadrantDrawingObject quadrantDrawingObject_0;

            public bool Boolean_0
            {
                [CompilerGenerated]
                get
                {
                    return bool_0;
                }
                [CompilerGenerated]
                set
                {
                    bool_0 = value;
                }
            }

            public Enum12 Enum12_0
            {
                [CompilerGenerated]
                get
                {
                    return enum12_0;
                }
                [CompilerGenerated]
                set
                {
                    enum12_0 = value;
                }
            }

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

            public QuadrantDrawingObject QuadrantDrawingObject_0
            {
                [CompilerGenerated]
                get
                {
                    return quadrantDrawingObject_0;
                }
                [CompilerGenerated]
                set
                {
                    quadrantDrawingObject_0 = value;
                }
            }
        }

        private class Class1240
        {
            [CompilerGenerated]
            private int int_0;

            [CompilerGenerated]
            private double double_0;

            [CompilerGenerated]
            private Enum11 enum11_0;

            [CompilerGenerated]
            private List<QuadrantDrawingObject> list_0;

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

            public Enum11 Enum11_0
            {
                [CompilerGenerated]
                get
                {
                    return enum11_0;
                }
                [CompilerGenerated]
                set
                {
                    enum11_0 = value;
                }
            }

            public List<QuadrantDrawingObject> List_0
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

            public Class1240()
            {
                Enum11_0 = 0;
            }
        }

        private Dictionary<string, IDrawObject> dictionary_0;

        private List<List<QuadrantDrawingObject>> list_0;

        public CloseShapeTestResult IsCloseShape(double double_1, QuadrantMatrix quadrantMatrix_0)
        {
            if (quadrantMatrix_0.Quadrants.IsNullOrEmpty())
            {
                return new CloseShapeTestResult();
            }
            return method_1(double_1, quadrantMatrix_0);
        }

        public List<List<IDrawObject>> GetContours(bool bool_0, double double_1, QuadrantMatrix quadrantMatrix_0, CancellationToken cancellationToken_0)
        {
            dictionary_0 = new Dictionary<string, IDrawObject>();
            list_0 = new List<List<QuadrantDrawingObject>>();
            List<List<QuadrantDrawingObject>> list_ = new();
            foreach (KeyValuePair<string, Quadrant> quadrant in quadrantMatrix_0.Quadrants)
            {
                quadrant.Value.IsProcessed = true;
                if (!quadrant.Value.QuadrantDrawingObjects.IsNullOrEmpty())
                {
                    if (smethod_0(cancellationToken_0))
                    {
                        return null;
                    }
                    method_3(double_1, quadrant.Value, list_, cancellationToken_0);
                }
            }

            if (!method_5(bool_0, double_1, list_, cancellationToken_0))
            {
                dictionary_0 = null;
                list_0 = null;
                return null;
            }
            List<List<IDrawObject>> list = method_27(list_0);
            if (list.IsNullOrEmpty())
            {
                dictionary_0 = null;
                list_0 = null;
                return null;
            }
            foreach (IDrawObject value in dictionary_0.Values)
            {
                list.Add(new List<IDrawObject> { value });
            }
            dictionary_0 = null;
            list_0 = null;
            return list;
        }

        public List<CloseShapeTool> GetCloseShapes(List<IDrawObject> list_1)
        {
            return GetCloseShapes(Configuration.GetConfiguration().ToleranceValue, list_1);
        }

        public List<CloseShapeTool> GetCloseShapes(double double_1, List<IDrawObject> list_1)
        {
            return GetCloseShapes(double_1, bool_0: false, bool_1: false, list_1);
        }

        public List<CloseShapeTool> GetCloseShapes(double double_1, bool bool_0, bool bool_1, List<IDrawObject> list_1)
        {
            List<IDrawObject> ienumerable_ = list_1.ExcludeDrawingObjects(CommonEnums.eShape.Dimension, CommonEnums.eShape.Insert, CommonEnums.eShape.MText);
            if (!bool_0)
            {
                ienumerable_ = bool_1 ? list_1.ExcludeDrawingObjects(CommonEnums.eOperationMode.Marking) : list_1.ExcludeDrawingObjects(CommonEnums.eOperationMode.Marking, CommonEnums.eOperationMode.OpenShape);
            }
            else if (!bool_1)
            {
                ienumerable_ = list_1.ExcludeDrawingObjects(CommonEnums.eOperationMode.OpenShape);
            }
            if (ienumerable_.IsNullOrEmpty())
            {
                return null;
            }
            List<QuadrantDrawingObject> ienumerable_2 = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.CreateCloseShape, ienumerable_);
            if (ienumerable_2.IsNullOrEmpty())
            {
                return null;
            }
            QuadrantMatrix quadrantMatrix = QuadrantMatrixHelper.DistributeDrawingObjects(ienumerable_2);
            if (quadrantMatrix == null)
            {
                return null;
            }
            return method_0(double_1, quadrantMatrix);
        }

        private List<CloseShapeTool> method_0(double double_1, QuadrantMatrix quadrantMatrix_0)
        {
            CloseShapeTestResult closeShapeTestResult = method_1(double_1, quadrantMatrix_0);
            if (closeShapeTestResult.IsPassed)
            {
                return closeShapeTestResult.CloseShapes;
            }
            return null;
        }

        private CloseShapeTestResult method_1(double double_1, QuadrantMatrix quadrantMatrix_0)
        {
            CloseShapeTestResult closeShapeTestResult = new();
            dictionary_0 = new Dictionary<string, IDrawObject>();
            list_0 = new List<List<QuadrantDrawingObject>>();
            List<List<QuadrantDrawingObject>> list = new();
            foreach (KeyValuePair<string, Quadrant> quadrant in quadrantMatrix_0.Quadrants)
            {
                quadrant.Value.IsProcessed = true;
                if (!quadrant.Value.QuadrantDrawingObjects.IsNullOrEmpty())
                {
                    method_2(double_1, quadrant.Value, list);
                }
            }

            bool flag = method_4(double_1, list);
            closeShapeTestResult.IsPassed = flag && list.IsNullOrEmpty();
            if (closeShapeTestResult.IsPassed)
            {
                closeShapeTestResult.SelftIntersectingObjects = method_25(double_1, list_0);
                closeShapeTestResult.IsPassed = closeShapeTestResult.SelftIntersectingObjects.IsNullOrEmpty();
            }
            if (closeShapeTestResult.IsPassed)
            {
                closeShapeTestResult.CloseShapes = method_29(list_0);
                closeShapeTestResult.CloseShapes.AddRange(method_31(dictionary_0.Values.ToList()));
            }
            dictionary_0 = null;
            list_0 = null;
            return closeShapeTestResult;
        }

        private void method_2(double double_1, Quadrant quadrant_0, List<List<QuadrantDrawingObject>> list_1)
        {
            method_3(double_1, quadrant_0, list_1, CancellationToken.None);
        }

        private void method_3(double double_1, Quadrant quadrant_0, List<List<QuadrantDrawingObject>> list_1, CancellationToken cancellationToken_0)
        {
            Dictionary<string, object> dictionary = new();
            List<QuadrantDrawingObject> list = quadrant_0.QuadrantDrawingObjects.Values.ToList();
            foreach (QuadrantDrawingObject item in list)
            {
                dictionary.Add(item.Id, null);
            }
            List<QuadrantDrawingObject> list2 = new();
            QuadrantDrawingObject quadrantDrawingObject = null;
            while (true)
            {
                if (list.Count > 0)
                {
                    if (smethod_0(cancellationToken_0))
                    {
                        break;
                    }
                    if (quadrantDrawingObject == null)
                    {
                        quadrantDrawingObject = list[0];
                        list.RemoveAt(0);
                        if (quadrantDrawingObject.CloseShapeData.IsAlreadyCloseShape)
                        {
                            method_22(quadrantDrawingObject);
                            quadrantDrawingObject = null;
                            continue;
                        }
                        if (quadrantDrawingObject.CloseShapeData.IsLeftOverObject)
                        {
                            quadrantDrawingObject = null;
                            continue;
                        }
                        quadrantDrawingObject.CloseShapeData.IsLeftOverObject = true;
                        list2.Add(quadrantDrawingObject);
                    }
                    List<QuadrantDrawingObject> sharedQuadrantDrawingObjects = QuadrantMatrixHelper.GetSharedQuadrantDrawingObjects(quadrant_0, quadrantDrawingObject, dictionary);
                    Class1239 @class = method_7(double_1, quadrantDrawingObject, list, sharedQuadrantDrawingObjects);
                    if (@class.Boolean_0)
                    {
                        @class.QuadrantDrawingObject_0.CloseShapeData.IsLeftOverObject = true;
                        list2.Add(@class.QuadrantDrawingObject_0);
                        switch (@class.Enum12_0)
                        {
                            case 0:
                                list.RemoveAt(@class.Index);
                                quadrantDrawingObject = @class.QuadrantDrawingObject_0;
                                break;
                            case (Enum12)2:
                                method_23(list2, list_1);
                                quadrantDrawingObject = null;
                                list2.Clear();
                                break;
                        }
                    }
                    else
                    {
                        method_23(list2, list_1);
                        quadrantDrawingObject = null;
                        list2.Clear();
                    }
                    continue;
                }
                method_23(list2, list_1);
                break;
            }
        }

        private bool method_4(double double_1, List<List<QuadrantDrawingObject>> list_1)
        {
            List<QuadrantDrawingObject> list = null;
            while (list_1.Count > 0)
            {
                if (list == null)
                {
                    list = list_1.First();
                    list_1.RemoveAt(0);
                }
                Class1240 @class = method_6(double_1, list, list_1);
                switch (@class.Enum11_0)
                {
                    case 0:
                        if (method_13(double_1, list))
                        {
                            method_24(list);
                            list = null;
                            continue;
                        }
                        return false;
                    case (Enum11)1:
                        {
                            for (int i = 0; i < @class.List_0.Count; i++)
                            {
                                list.Insert(0, @class.List_0[i]);
                            }
                            break;
                        }
                    case (Enum11)2:
                        list.InsertRange(0, @class.List_0);
                        break;
                    case (Enum11)3:
                        list.AddRange(@class.List_0);
                        break;
                    case (Enum11)4:
                        {
                            for (int num = @class.List_0.Count - 1; num >= 0; num--)
                            {
                                list.Add(@class.List_0[num]);
                            }
                            break;
                        }
                }
                list_1.RemoveAt(@class.Index);
            }
            if (!list.IsNullOrEmpty())
            {
                if (method_13(double_1, list))
                {
                    method_24(list);
                }
                else
                {
                    list_1.Add(list.ToList());
                }
                list.Clear();
            }
            return true;
        }

        private bool method_5(bool bool_0, double double_1, List<List<QuadrantDrawingObject>> list_1, CancellationToken cancellationToken_0)
        {
            List<QuadrantDrawingObject> list = null;
            while (true)
            {
                if (list_1.Count > 0)
                {
                    if (!smethod_0(cancellationToken_0))
                    {
                        if (list == null)
                        {
                            list = list_1.First();
                            list_1.RemoveAt(0);
                        }
                        Class1240 @class = method_6(double_1, list, list_1);
                        if (smethod_0(cancellationToken_0))
                        {
                            break;
                        }
                        switch (@class.Enum11_0)
                        {
                            case 0:
                                if (bool_0 || method_13(double_1, list))
                                {
                                    method_24(list);
                                    list = null;
                                    continue;
                                }
                                return false;
                            case (Enum11)1:
                                {
                                    for (int i = 0; i < @class.List_0.Count; i++)
                                    {
                                        list.Insert(0, @class.List_0[i]);
                                    }
                                    break;
                                }
                            case (Enum11)2:
                                list.InsertRange(0, @class.List_0);
                                break;
                            case (Enum11)3:
                                list.AddRange(@class.List_0);
                                break;
                            case (Enum11)4:
                                {
                                    for (int num = @class.List_0.Count - 1; num >= 0; num--)
                                    {
                                        list.Add(@class.List_0[num]);
                                    }
                                    break;
                                }
                        }
                        list_1.RemoveAt(@class.Index);
                        continue;
                    }
                    return false;
                }
                if (!list.IsNullOrEmpty())
                {
                    if (!bool_0 && !method_13(double_1, list))
                    {
                        list_1.Add(list.ToList());
                    }
                    else
                    {
                        method_24(list);
                    }
                    list.Clear();
                }
                return true;
            }
            return false;
        }

        private Class1240 method_6(double double_1, List<QuadrantDrawingObject> list_1, List<List<QuadrantDrawingObject>> list_2)
        {
            Class1240 class1240_0 = new();
            QuadrantDrawingObject quadrantDrawingObject_0 = list_1.First();
            QuadrantDrawingObject quadrantDrawingObject_1 = list_1.Last();
            Class1240[] class1240_1 = new Class1240[list_2.Count];
            Parallel.For(0, list_2.Count, (int int_0, ParallelLoopState parallelLoopState_0) =>
            {
                List<QuadrantDrawingObject> list = list_2[int_0];
                QuadrantDrawingObject quadrantDrawingObject = list.First();
                QuadrantDrawingObject quadrantDrawingObject2 = list.Last();
                bool flag;
                Enum11 @enum = (flag = ReferenceEquals(quadrantDrawingObject, quadrantDrawingObject2)) ? method_17(quadrantDrawingObject_0, quadrantDrawingObject_1, quadrantDrawingObject) : method_18(quadrantDrawingObject_0, quadrantDrawingObject_1, quadrantDrawingObject, quadrantDrawingObject2);
                if (@enum != 0)
                {
                    class1240_0.Index = int_0;
                    class1240_0.Enum11_0 = @enum;
                    class1240_0.List_0 = list;
                    parallelLoopState_0.Stop();
                }
                class1240_1[int_0] = flag ? method_19(int_0, double_1, quadrantDrawingObject_0, quadrantDrawingObject_1, quadrantDrawingObject, list) : method_20(int_0, double_1, quadrantDrawingObject_0, quadrantDrawingObject_1, quadrantDrawingObject, quadrantDrawingObject2, list);
            });
            if (class1240_0.Enum11_0 == 0)
            {
                Class1240 @class = method_11(class1240_1);
                if (@class != null)
                {
                    class1240_0 = @class;
                }
            }
            return class1240_0;
        }

        private Class1239 method_7(double double_1, QuadrantDrawingObject quadrantDrawingObject_0, List<QuadrantDrawingObject> list_1, List<QuadrantDrawingObject> list_2)
        {
            Class1239 result = new();
            if (list_1.IsNullOrEmpty() && list_2.IsNullOrEmpty())
            {
                return result;
            }
            Class1239[] class1239_ = new Class1239[list_1.Count];
            Class1239[] class1239_2 = new Class1239[list_2.Count];
            result = method_8(0, quadrantDrawingObject_0, list_1);
            if (!result.Boolean_0)
            {
                result = method_8((Enum12)2, quadrantDrawingObject_0, list_2);
                if (!result.Boolean_0)
                {
                    method_9(double_1, quadrantDrawingObject_0, list_1, class1239_);
                    method_9(double_1, quadrantDrawingObject_0, list_2, class1239_2);
                    Class1239 @class = method_10(0, class1239_);
                    Class1239 class2 = method_10((Enum12)2, class1239_2);
                    if (@class == null)
                    {
                        if (class2 == null)
                        {
                            return result;
                        }
                        result = class2;
                    }
                    else
                    {
                        result = @class;
                        if (class2 != null && result.Double_0 > class2.Double_0)
                        {
                            result = class2;
                        }
                    }
                    result.Boolean_0 = true;
                }
            }
            return result;
        }

        private Class1239 method_8(Enum12 enum12_0, QuadrantDrawingObject quadrantDrawingObject_0, List<QuadrantDrawingObject> list_1)
        {
            Class1239 class1239_0 = new();
            Parallel.For(0, list_1.Count, (int int_0, ParallelLoopState parallelLoopState_0) =>
            {
                QuadrantDrawingObject quadrantDrawingObject = list_1[int_0];
                if (method_12(quadrantDrawingObject) && method_15(quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject.CloseShapeData.StartPointEndPointPair))
                {
                    class1239_0.Index = int_0;
                    class1239_0.Boolean_0 = true;
                    class1239_0.Enum12_0 = enum12_0;
                    class1239_0.QuadrantDrawingObject_0 = quadrantDrawingObject;
                    parallelLoopState_0.Stop();
                }
            });
            return class1239_0;
        }

        private void method_9(double double_1, QuadrantDrawingObject quadrantDrawingObject_0, List<QuadrantDrawingObject> list_1, Class1239[] class1239_0)
        {
            Parallel.For(0, list_1.Count, (int int_0, ParallelLoopState parallelLoopState_0) =>
            {
                QuadrantDrawingObject quadrantDrawingObject_1 = list_1[int_0];
                if (method_12(quadrantDrawingObject_1))
                {
                    class1239_0[int_0] = method_16(int_0, double_1, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_1);
                }
            });
        }

        private Class1239 method_10(Enum12 enum12_0, Class1239[] class1239_0)
        {
            Class1239 @class = null;
            foreach (Class1239 class2 in class1239_0)
            {
                if (class2 != null)
                {
                    if (@class == null)
                    {
                        @class = class2;
                    }
                    else if (@class.Double_0 > class2.Double_0)
                    {
                        @class = class2;
                    }
                }
            }
            if (@class != null)
            {
                @class.Enum12_0 = enum12_0;
            }
            return @class;
        }

        private Class1240 method_11(Class1240[] class1240_0)
        {
            Class1240 @class = null;
            foreach (Class1240 class2 in class1240_0)
            {
                if (class2 != null && class2.Enum11_0 != 0)
                {
                    if (@class == null)
                    {
                        @class = class2;
                    }
                    else if (@class.Double_0 > class2.Double_0)
                    {
                        @class = class2;
                    }
                }
            }
            return @class;
        }

        private bool method_12(QuadrantDrawingObject quadrantDrawingObject_0)
        {
            if (quadrantDrawingObject_0.CloseShapeData.IsLeftOverObject)
            {
                return false;
            }
            if (quadrantDrawingObject_0.CloseShapeData.IsAlreadyCloseShape)
            {
                return false;
            }
            return true;
        }

        private bool method_13(double double_1, List<QuadrantDrawingObject> list_1)
        {
            if (list_1.IsNullOrEmpty())
            {
                return false;
            }
            if (list_1.Count < 2)
            {
                if (list_1.Count != 1)
                {
                    return false;
                }
                if (!ShapeHelper.CanArcOrCurveMakeCircle(double_1, list_1.First().DrawingObject))
                {
                    return false;
                }
            }
            QuadrantDrawingObject quadrantDrawingObject = list_1.First();
            StartPointEndPointPair startPointEndPointPair = quadrantDrawingObject.CloseShapeData.StartPointEndPointPair;
            QuadrantDrawingObject quadrantDrawingObject2 = list_1.Last();
            StartPointEndPointPair startPointEndPointPair2 = quadrantDrawingObject2.CloseShapeData.StartPointEndPointPair;
            UnitPoint startPoint = startPointEndPointPair.StartPoint;
            UnitPoint endPoint = startPointEndPointPair.EndPoint;
            UnitPoint startPoint2 = startPointEndPointPair2.StartPoint;
            UnitPoint endPoint2 = startPointEndPointPair2.EndPoint;
            if (list_1.Count == 2)
            {
                int num = 0;
                if (startPoint.IsConnected(endPoint2) || startPoint.IsConnected(startPoint2))
                {
                    num++;
                    if (endPoint.IsConnected(startPoint2) || endPoint.IsConnected(endPoint2))
                    {
                        num++;
                    }
                    if (num >= 2)
                    {
                        return true;
                    }
                }
                num = 0;
                if (startPoint.IsConnected(endPoint2, double_1) || startPoint.IsConnected(startPoint2, double_1))
                {
                    num++;
                    if (endPoint.IsConnected(startPoint2, double_1) || endPoint.IsConnected(endPoint2, double_1))
                    {
                        num++;
                    }
                    if (num >= 2)
                    {
                        return true;
                    }
                }
                return false;
            }
            if (startPoint.IsConnected(endPoint2) || startPoint.IsConnected(startPoint2))
            {
                return true;
            }
            if (endPoint.IsConnected(startPoint2) || endPoint.IsConnected(endPoint2))
            {
                return true;
            }
            QuadrantDrawingObject quadrantDrawingObject3 = list_1[1];
            QuadrantDrawingObject quadrantDrawingObject4 = list_1[list_1.Count - 2];
            bool flag = method_14(double_1, quadrantDrawingObject.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject3.CloseShapeData.StartPointEndPointPair);
            bool flag2 = method_14(double_1, quadrantDrawingObject2.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject4.CloseShapeData.StartPointEndPointPair);
            UnitPoint unitPoint = flag ? endPoint : startPoint;
            UnitPoint unitPoint_ = flag2 ? endPoint2 : startPoint2;
            return unitPoint.IsConnected(unitPoint_, double_1);
        }

        private bool method_14(double double_1, StartPointEndPointPair startPointEndPointPair_0, StartPointEndPointPair startPointEndPointPair_1)
        {
            UnitPoint startPoint = startPointEndPointPair_0.StartPoint;
            _ = startPointEndPointPair_0.EndPoint;
            UnitPoint startPoint2 = startPointEndPointPair_1.StartPoint;
            UnitPoint endPoint = startPointEndPointPair_1.EndPoint;
            if (startPoint.IsConnected(endPoint) || startPoint.IsConnected(startPoint2))
            {
                return true;
            }
            if (startPoint.IsConnected(endPoint, double_1) || startPoint.IsConnected(startPoint2, double_1))
            {
                return true;
            }
            return false;
        }

        private bool method_15(StartPointEndPointPair startPointEndPointPair_0, StartPointEndPointPair startPointEndPointPair_1)
        {
            UnitPoint startPoint = startPointEndPointPair_0.StartPoint;
            UnitPoint endPoint = startPointEndPointPair_0.EndPoint;
            UnitPoint startPoint2 = startPointEndPointPair_1.StartPoint;
            UnitPoint endPoint2 = startPointEndPointPair_1.EndPoint;
            if (endPoint.IsConnected(startPoint2))
            {
                return true;
            }
            if (endPoint.IsConnected(endPoint2))
            {
                return true;
            }
            if (startPoint.IsConnected(endPoint2))
            {
                return true;
            }
            return startPoint.IsConnected(startPoint2);
        }

        private Class1239 method_16(int int_0, double double_1, StartPointEndPointPair startPointEndPointPair_0, QuadrantDrawingObject quadrantDrawingObject_0)
        {
            StartPointEndPointPair startPointEndPointPair = quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair;
            UnitPoint startPoint = startPointEndPointPair_0.StartPoint;
            UnitPoint endPoint = startPointEndPointPair_0.EndPoint;
            UnitPoint startPoint2 = startPointEndPointPair.StartPoint;
            UnitPoint endPoint2 = startPointEndPointPair.EndPoint;
            double double_2 = double.NaN;
            bool flag = endPoint.IsConnected(startPoint2, double_1, ref double_2);
            double double_3 = double.NaN;
            bool flag2 = endPoint.IsConnected(endPoint2, double_1, ref double_3);
            double double_4 = double.NaN;
            bool flag3 = startPoint.IsConnected(endPoint2, double_1, ref double_4);
            double double_5 = double.NaN;
            bool flag4 = startPoint.IsConnected(startPoint2, double_1, ref double_5);
            double num = double.MaxValue;
            if (flag)
            {
                num = double_2;
            }
            if (flag2 && num > double_3)
            {
                num = double_3;
            }
            if (flag3 && num > double_4)
            {
                num = double_4;
            }
            if (flag4 && num > double_5)
            {
                num = double_5;
            }
            if (num == double.MaxValue)
            {
                return null;
            }
            Class1239 @class = new();
            @class.Index = int_0;
            @class.Double_0 = num;
            @class.QuadrantDrawingObject_0 = quadrantDrawingObject_0;
            return @class;
        }

        private Enum11 method_17(QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, QuadrantDrawingObject quadrantDrawingObject_2)
        {
            if (method_15(quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2.CloseShapeData.StartPointEndPointPair))
            {
                return (Enum11)1;
            }
            if (method_15(quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2.CloseShapeData.StartPointEndPointPair))
            {
                return (Enum11)3;
            }
            return 0;
        }

        private Enum11 method_18(QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, QuadrantDrawingObject quadrantDrawingObject_2, QuadrantDrawingObject quadrantDrawingObject_3)
        {
            if (method_15(quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2.CloseShapeData.StartPointEndPointPair))
            {
                return (Enum11)1;
            }
            if (method_15(quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_3.CloseShapeData.StartPointEndPointPair))
            {
                return (Enum11)2;
            }
            if (method_15(quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2.CloseShapeData.StartPointEndPointPair))
            {
                return (Enum11)3;
            }
            if (method_15(quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_3.CloseShapeData.StartPointEndPointPair))
            {
                return (Enum11)4;
            }
            return 0;
        }

        private Class1240 method_19(int int_0, double double_1, QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, QuadrantDrawingObject quadrantDrawingObject_2, List<QuadrantDrawingObject> list_1)
        {
            Class1240 @class = new();
            @class.Index = int_0;
            @class.List_0 = list_1;
            Class1240 class2 = @class;
            Class1239 class3 = method_16(int_0, double_1, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2);
            Class1239 class4 = method_16(int_0, double_1, quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2);
            if (class3 != null)
            {
                if (class4 != null)
                {
                    if (class3.Double_0 < class4.Double_0)
                    {
                        class2.Double_0 = class3.Double_0;
                        class2.Enum11_0 = (Enum11)1;
                    }
                    else
                    {
                        class2.Double_0 = class4.Double_0;
                        class2.Enum11_0 = (Enum11)3;
                    }
                }
                else
                {
                    class2.Double_0 = class3.Double_0;
                    class2.Enum11_0 = (Enum11)1;
                }
            }
            else if (class4 != null)
            {
                class2.Double_0 = class4.Double_0;
                class2.Enum11_0 = (Enum11)3;
            }
            return class2;
        }

        private Class1240 method_20(int int_0, double double_1, QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, QuadrantDrawingObject quadrantDrawingObject_2, QuadrantDrawingObject quadrantDrawingObject_3, List<QuadrantDrawingObject> list_1)
        {
            Class1240 @class = new();
            @class.Index = int_0;
            @class.List_0 = list_1;
            Class1240 class2 = @class;
            Class1239 class3 = method_16(int_0, double_1, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2);
            Class1239 class4 = method_16(int_0, double_1, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_3);
            Class1239 class5 = method_16(int_0, double_1, quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2);
            Class1239 class6 = method_16(int_0, double_1, quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_3);
            double num = double.NaN;
            Enum11 enum11_ = 0;
            if (class3 != null && class4 != null)
            {
                if (class3.Double_0 < class4.Double_0)
                {
                    num = class3.Double_0;
                    enum11_ = (Enum11)1;
                }
                else
                {
                    num = class4.Double_0;
                    enum11_ = (Enum11)2;
                }
            }
            else if (class3 != null)
            {
                num = class3.Double_0;
                enum11_ = (Enum11)1;
            }
            else if (class4 != null)
            {
                num = class4.Double_0;
                enum11_ = (Enum11)2;
            }
            double num2 = double.NaN;
            Enum11 enum11_2 = 0;
            if (class5 != null && class6 != null)
            {
                if (class5.Double_0 < class6.Double_0)
                {
                    num2 = class5.Double_0;
                    enum11_2 = (Enum11)3;
                }
                else
                {
                    num2 = class6.Double_0;
                    enum11_2 = (Enum11)4;
                }
            }
            else if (class5 != null)
            {
                num2 = class5.Double_0;
                enum11_2 = (Enum11)3;
            }
            else if (class6 != null)
            {
                num2 = class6.Double_0;
                enum11_2 = (Enum11)4;
            }
            if (double.IsNaN(num))
            {
                if (!double.IsNaN(num2))
                {
                    class2.Double_0 = num2;
                    class2.Enum11_0 = enum11_2;
                }
            }
            else if (double.IsNaN(num2))
            {
                class2.Double_0 = num;
                class2.Enum11_0 = enum11_;
            }
            else if (num < num2)
            {
                class2.Double_0 = num;
                class2.Enum11_0 = enum11_;
            }
            else
            {
                class2.Double_0 = num2;
                class2.Enum11_0 = enum11_2;
            }
            return class2;
        }

        private void method_22(QuadrantDrawingObject quadrantDrawingObject_0)
        {
            if (dictionary_0.IsNullOrEmpty() || !dictionary_0.ContainsKey(quadrantDrawingObject_0.Id))
            {
                dictionary_0.Add(quadrantDrawingObject_0.Id, quadrantDrawingObject_0.DrawingObject);
            }
        }

        private void method_23(List<QuadrantDrawingObject> list_1, List<List<QuadrantDrawingObject>> list_2)
        {
            if (!list_1.IsNullOrEmpty())
            {
                list_2.Add(list_1.ToList());
            }
        }

        private void method_24(List<QuadrantDrawingObject> list_1)
        {
            if (!list_1.IsNullOrEmpty())
            {
                list_0.Add(list_1.ToList());
            }
        }

        private List<List<IShapeParameter>> method_25(double double_1, List<List<QuadrantDrawingObject>> list_1)
        {
            List<List<IShapeParameter>> list = new();
            foreach (List<QuadrantDrawingObject> item in list_1)
            {
                List<IShapeParameter> list2 = method_26(double_1, item);
                if (!list2.IsNullOrEmpty())
                {
                    list.Add(list2);
                }
            }
            return list;
        }

        private List<IShapeParameter> method_26(double double_1, List<QuadrantDrawingObject> list_1)
        {
            Dictionary<IShapeParameter, object> dictionary = new();
            List<IShapeParameter> lightWeightDrawingObjectParameters = new();
            list_1.ForEach((QuadrantDrawingObject quadrantDrawingObject_0) =>
            {
                lightWeightDrawingObjectParameters.AddRange(quadrantDrawingObject_0.CloseShapeData.LightWeightShapeParameters);
            });
            int num;
            for (num = 0; num < lightWeightDrawingObjectParameters.Count; num++)
            {
                IShapeParameter shapeParameter = lightWeightDrawingObjectParameters[num];
                lightWeightDrawingObjectParameters.RemoveAt(num);
                List<IShapeParameter> list = CheckSelfIntersection(double_1, shapeParameter, lightWeightDrawingObjectParameters);
                if (!list.IsNullOrEmpty())
                {
                    if (!dictionary.ContainsKey(shapeParameter))
                    {
                        dictionary.Add(shapeParameter, null);
                    }
                    foreach (IShapeParameter item in list)
                    {
                        if (!dictionary.ContainsKey(item))
                        {
                            dictionary.Add(item, null);
                        }
                    }
                }
                num--;
            }
            return dictionary.Keys.ToList();
        }

        private List<IShapeParameter> CheckSelfIntersection(double tolerance, IShapeParameter targetLightWeightParameter, List<IShapeParameter> lightWeightDrawingObjectParameters)
        {
            IShapeParameter[] selfIntersectionDrawingObjects = new IShapeParameter[lightWeightDrawingObjectParameters.Count];
            Parallel.For(0, lightWeightDrawingObjectParameters.Count, (int int_0) =>
            {
                IShapeParameter shapeParameter = lightWeightDrawingObjectParameters[int_0];
                if (targetLightWeightParameter is LightLineParameter)
                {
                    if (shapeParameter is LightLineParameter)
                    {
                        if (!ShapeIntersectionHelperExtended.IsValidLineLineIntersectionExtended(targetLightWeightParameter as LightLineParameter, shapeParameter as LightLineParameter, tolerance))
                        {
                            selfIntersectionDrawingObjects[int_0] = shapeParameter;
                        }
                    }
                    else if (shapeParameter is LightCurveParameter && !ShapeIntersectionHelperExtended.IsValidLineCurveIntersetionExtended(targetLightWeightParameter as LightLineParameter, shapeParameter as LightCurveParameter, tolerance))
                    {
                        selfIntersectionDrawingObjects[int_0] = shapeParameter;
                    }
                }
                else if (targetLightWeightParameter is LightCurveParameter)
                {
                    if (shapeParameter is LightLineParameter)
                    {
                        if (!ShapeIntersectionHelperExtended.IsValidLineCurveIntersetionExtended(shapeParameter as LightLineParameter, targetLightWeightParameter as LightCurveParameter, tolerance))
                        {
                            selfIntersectionDrawingObjects[int_0] = shapeParameter;
                        }
                    }
                    else if (shapeParameter is LightCurveParameter && !ShapeIntersectionHelperExtended.IsValidCurveCurveIntersectionExtended(targetLightWeightParameter as LightCurveParameter, shapeParameter as LightCurveParameter, tolerance))
                    {
                        selfIntersectionDrawingObjects[int_0] = shapeParameter;
                    }
                }
            });
            return selfIntersectionDrawingObjects.ToList();
        }

        private List<List<IDrawObject>> method_27(List<List<QuadrantDrawingObject>> list_1)
        {
            if (list_1.IsNullOrEmpty())
            {
                return new List<List<IDrawObject>>();
            }
            List<IDrawObject>[] list_2 = new List<IDrawObject>[list_1.Count];
            Parallel.For(0, list_1.Count, (int int_0) =>
            {
                list_2[int_0] = method_28(list_1[int_0]);
            });
            return list_2.ToList();
        }

        private List<IDrawObject> method_28(List<QuadrantDrawingObject> list_1)
        {
            return list_1.Select((QuadrantDrawingObject quadrantDrawingObject_0) => quadrantDrawingObject_0.DrawingObject).ToList();
        }

        private List<CloseShapeTool> method_29(List<List<QuadrantDrawingObject>> list_1)
        {
            if (list_1.IsNullOrEmpty())
            {
                return new List<CloseShapeTool>();
            }
            CloseShapeTool[] closeShapeTool_0 = new CloseShapeTool[list_1.Count];
            Parallel.For(0, list_1.Count, (int int_0) =>
            {
                closeShapeTool_0[int_0] = method_30(list_1[int_0]);
            });
            return closeShapeTool_0.ToList();
        }

        private CloseShapeTool method_30(List<QuadrantDrawingObject> list_1)
        {
            return CloseShapeTool.CreateCloseShapeFromShapes(bool_0: false, list_1.Select((QuadrantDrawingObject quadrantDrawingObject_0) => quadrantDrawingObject_0.DrawingObject).ToList());
        }

        private List<CloseShapeTool> method_31(List<IDrawObject> list_1)
        {
            CloseShapeTool[] closeShapeTool_0 = new CloseShapeTool[list_1.Count];
            Parallel.For(0, list_1.Count, (int int_0) =>
            {
                closeShapeTool_0[int_0] = CloseShapeTool.CreateCloseShapeFromDrawObject(list_1[int_0]);
            });
            return closeShapeTool_0.ToList();
        }

        private static bool smethod_0(CancellationToken cancellationToken_0)
        {
            if (CancellationToken.None != cancellationToken_0)
            {
                return cancellationToken_0.IsCancelled();
            }
            return false;
        }

    }
}
