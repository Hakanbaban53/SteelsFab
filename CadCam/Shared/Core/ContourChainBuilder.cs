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
            [field: CompilerGenerated]
            public bool Boolean_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public Enum12 Enum12_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public int Index
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Double_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public QuadrantDrawingObject QuadrantDrawingObject_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private class Class1240
        {
            [field: CompilerGenerated]
            public int Index
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public double Double_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public Enum11 Enum11_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [field: CompilerGenerated]
            public List<QuadrantDrawingObject> List_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            public Class1240()
            {
                Enum11_0 = 0;
            }
        }

        private Dictionary<string, IDrawObject>? dictionary_0;

        private List<List<QuadrantDrawingObject>>? list_0;

        public CloseShapeTestResult IsCloseShape(double double1, QuadrantMatrix quadrantMatrix0)
        {
            return quadrantMatrix0.Quadrants.IsNullOrEmpty() ? new CloseShapeTestResult() : method_1(double1, quadrantMatrix0);
        }

        public List<List<IDrawObject>> GetContours(bool bool0, double double1, QuadrantMatrix quadrantMatrix0, CancellationToken cancellationToken0)
        {
            dictionary_0 = [];
            list_0 = [];
            List<List<QuadrantDrawingObject>> list_ = [];
            System.ArgumentNullException.ThrowIfNull(quadrantMatrix0);
            foreach (KeyValuePair<string, Quadrant> quadrant in quadrantMatrix0.Quadrants)
            {
                quadrant.Value.IsProcessed = true;
                if (!quadrant.Value.QuadrantDrawingObjects.IsNullOrEmpty())
                {
                    if (Smethod0(cancellationToken0))
                    {
                        return null;
                    }
                    Method3(double1, quadrant.Value, list_, cancellationToken0);
                }
            }

            if (!Method5(bool0, double1, list_, cancellationToken0))
            {
                dictionary_0 = null;
                list_0 = null;
                return null;
            }
            List<List<IDrawObject>> list = Method27(list_0);
            if (list.IsNullOrEmpty())
            {
                dictionary_0 = null;
                list_0 = null;
                return null;
            }
            foreach (IDrawObject value in dictionary_0.Values)
            {
                list.Add([value]);
            }
            dictionary_0 = null;
            list_0 = null;
            return list;
        }

        public List<CloseShapeTool> GetCloseShapes(List<IDrawObject> list1)
        {
            return GetCloseShapes(Configuration.GetConfiguration().ToleranceValue, list1);
        }

        public List<CloseShapeTool> GetCloseShapes(double double1, List<IDrawObject> list1)
        {
            return GetCloseShapes(double1, bool0: false, bool1: false, list1);
        }

        public List<CloseShapeTool> GetCloseShapes(double double1, bool bool0, bool bool1, List<IDrawObject> list1)
        {
            List<IDrawObject> ienumerable_ = list1.ExcludeDrawingObjects(CommonEnums.eShape.Dimension, CommonEnums.eShape.Insert, CommonEnums.eShape.MText);
            if (!bool0)
            {
                ienumerable_ = bool1 ? list1.ExcludeDrawingObjects(CommonEnums.eOperationMode.Marking) : list1.ExcludeDrawingObjects(CommonEnums.eOperationMode.Marking, CommonEnums.eOperationMode.OpenShape);
            }
            else if (!bool1)
            {
                ienumerable_ = list1.ExcludeDrawingObjects(CommonEnums.eOperationMode.OpenShape);
            }
            if (ienumerable_.IsNullOrEmpty())
            {
                return null;
            }
            List<QuadrantDrawingObject>? ienumerable_2 = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.CreateCloseShape, ienumerable_);
            if (ienumerable_2.IsNullOrEmpty())
            {
                return null;
            }
            QuadrantMatrix? quadrantMatrix = QuadrantMatrixHelper.DistributeDrawingObjects(ienumerable_2);
            return quadrantMatrix == null ? null : method_0(double1, quadrantMatrix);
        }

        private List<CloseShapeTool>? method_0(double double_1, QuadrantMatrix quadrantMatrix_0)
        {
            CloseShapeTestResult closeShapeTestResult = method_1(double_1, quadrantMatrix_0);
            return closeShapeTestResult.IsPassed ? closeShapeTestResult.CloseShapes : null;
        }

        private CloseShapeTestResult method_1(double double_1, QuadrantMatrix quadrantMatrix_0)
        {
            CloseShapeTestResult closeShapeTestResult = new();
            dictionary_0 = [];
            list_0 = [];
            List<List<QuadrantDrawingObject>> list = [];
            foreach (KeyValuePair<string, Quadrant> quadrant in quadrantMatrix_0.Quadrants)
            {
                quadrant.Value.IsProcessed = true;
                if (!quadrant.Value.QuadrantDrawingObjects.IsNullOrEmpty())
                {
                    Method2(double_1, quadrant.Value, list);
                }
            }

            bool flag = Method4(double_1, list);
            closeShapeTestResult.IsPassed = flag && list.IsNullOrEmpty();
            if (closeShapeTestResult.IsPassed)
            {
                closeShapeTestResult.SelftIntersectingObjects = Method25(double_1, list_0);
                closeShapeTestResult.IsPassed = closeShapeTestResult.SelftIntersectingObjects.IsNullOrEmpty();
            }
            if (closeShapeTestResult.IsPassed)
            {
                closeShapeTestResult.CloseShapes = Method29(list_0);
                closeShapeTestResult.CloseShapes.AddRange(Method31([.. dictionary_0.Values]));
            }
            dictionary_0 = null;
            list_0 = null;
            return closeShapeTestResult;
        }

        private void Method2(double double_1, Quadrant quadrant_0, List<List<QuadrantDrawingObject>> list_1)
        {
            Method3(double_1, quadrant_0, list_1, CancellationToken.None);
        }

        private void Method3(double double_1, Quadrant quadrant_0, List<List<QuadrantDrawingObject>> list_1, CancellationToken cancellationToken_0)
        {
            Dictionary<string, object> dictionary = [];
            List<QuadrantDrawingObject> list = [.. quadrant_0.QuadrantDrawingObjects.Values];
            foreach (QuadrantDrawingObject item in list)
            {
                dictionary.Add(item.Id, null);
            }
            List<QuadrantDrawingObject> list2 = [];
            QuadrantDrawingObject? quadrantDrawingObject = null;
            while (true)
            {
                if (list.Count > 0)
                {
                    if (Smethod0(cancellationToken_0))
                    {
                        break;
                    }
                    if (quadrantDrawingObject == null)
                    {
                        quadrantDrawingObject = list[0];
                        list.RemoveAt(0);
                        if (quadrantDrawingObject.CloseShapeData.IsAlreadyCloseShape)
                        {
                            Method22(quadrantDrawingObject);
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
                    Class1239 @class = Method7(double_1, quadrantDrawingObject, list, sharedQuadrantDrawingObjects);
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
                                Method23(list2, list_1);
                                quadrantDrawingObject = null;
                                list2.Clear();
                                break;
                            default:
                                break;
                        }
                    }
                    else
                    {
                        Method23(list2, list_1);
                        quadrantDrawingObject = null;
                        list2.Clear();
                    }
                    continue;
                }
                Method23(list2, list_1);
                break;
            }
        }

        private bool Method4(double double_1, List<List<QuadrantDrawingObject>> list_1)
        {
            List<QuadrantDrawingObject>? list = null;
            while (list_1.Count > 0)
            {
                if (list == null)
                {
                    list = list_1.First();
                    list_1.RemoveAt(0);
                }
                Class1240 @class = Method6(double_1, list, list_1);
                switch (@class.Enum11_0)
                {
                    case 0:
                        if (Method13(double_1, list))
                        {
                            Method24(list);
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
                    default:
                        break;
                }
                list_1.RemoveAt(@class.Index);
            }
            if (!list.IsNullOrEmpty())
            {
                if (Method13(double_1, list))
                {
                    Method24(list);
                }
                else
                {
                    list_1.Add([.. list]);
                }
                list.Clear();
            }
            return true;
        }

        private bool Method5(bool bool_0, double double_1, List<List<QuadrantDrawingObject>> list_1, CancellationToken cancellationToken_0)
        {
            List<QuadrantDrawingObject>? list = null;
            while (true)
            {
                if (list_1.Count > 0)
                {
                    if (!Smethod0(cancellationToken_0))
                    {
                        if (list == null)
                        {
                            list = list_1.First();
                            list_1.RemoveAt(0);
                        }
                        Class1240 @class = Method6(double_1, list, list_1);
                        if (Smethod0(cancellationToken_0))
                        {
                            break;
                        }
                        switch (@class.Enum11_0)
                        {
                            case 0:
                                if (bool_0 || Method13(double_1, list))
                                {
                                    Method24(list);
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
                            default:
                                break;
                        }
                        list_1.RemoveAt(@class.Index);
                        continue;
                    }
                    return false;
                }
                if (!list.IsNullOrEmpty())
                {
                    if (!bool_0 && !Method13(double_1, list))
                    {
                        list_1.Add([.. list]);
                    }
                    else
                    {
                        Method24(list);
                    }
                    list.Clear();
                }
                return true;
            }
            return false;
        }

        private static Class1240 Method6(double double_1, List<QuadrantDrawingObject> list_1, List<List<QuadrantDrawingObject>> list_2)
        {
            Class1240 class1240_0 = new();
            QuadrantDrawingObject quadrantDrawingObject_0 = list_1.First();
            QuadrantDrawingObject quadrantDrawingObject_1 = list_1.Last();
            Class1240[] class1240_1 = new Class1240[list_2.Count];
            _ = Parallel.For(0, list_2.Count, (int_0, parallelLoopState_0) =>
            {
                List<QuadrantDrawingObject> list = list_2[int_0];
                QuadrantDrawingObject quadrantDrawingObject = list.First();
                QuadrantDrawingObject quadrantDrawingObject2 = list.Last();
                bool flag;
                Enum11 @enum = (flag = ReferenceEquals(quadrantDrawingObject, quadrantDrawingObject2)) ? Method17(quadrantDrawingObject_0, quadrantDrawingObject_1, quadrantDrawingObject) : Method18(quadrantDrawingObject_0, quadrantDrawingObject_1, quadrantDrawingObject, quadrantDrawingObject2);
                if (@enum != 0)
                {
                    class1240_0.Index = int_0;
                    class1240_0.Enum11_0 = @enum;
                    class1240_0.List_0 = list;
                    parallelLoopState_0.Stop();
                }
                class1240_1[int_0] = flag ? Method19(int_0, double_1, quadrantDrawingObject_0, quadrantDrawingObject_1, quadrantDrawingObject, list) : Method20(int_0, double_1, quadrantDrawingObject_0, quadrantDrawingObject_1, quadrantDrawingObject, quadrantDrawingObject2, list);
            });
            if (class1240_0.Enum11_0 == 0)
            {
                Class1240 @class = Method11(class1240_1);
                if (@class != null)
                {
                    class1240_0 = @class;
                }
            }
            return class1240_0;
        }

        private static Class1239 Method7(double double_1, QuadrantDrawingObject quadrantDrawingObject_0, List<QuadrantDrawingObject> list_1, List<QuadrantDrawingObject> list_2)
        {
            Class1239 result = new();
            if (list_1.IsNullOrEmpty() && list_2.IsNullOrEmpty())
            {
                return result;
            }
            Class1239[] class1239_ = new Class1239[list_1.Count];
            Class1239[] class1239_2 = new Class1239[list_2.Count];
            result = Method8(0, quadrantDrawingObject_0, list_1);
            if (!result.Boolean_0)
            {
                result = Method8((Enum12)2, quadrantDrawingObject_0, list_2);
                if (!result.Boolean_0)
                {
                    Method9(double_1, quadrantDrawingObject_0, list_1, class1239_);
                    Method9(double_1, quadrantDrawingObject_0, list_2, class1239_2);
                    Class1239 @class = Method10(0, class1239_);
                    Class1239 class2 = Method10((Enum12)2, class1239_2);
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

        private static Class1239 Method8(Enum12 enum12_0, QuadrantDrawingObject quadrantDrawingObject_0, List<QuadrantDrawingObject> list_1)
        {
            Class1239 class1239_0 = new();
            _ = Parallel.For(0, list_1.Count, (int_0, parallelLoopState_0) =>
            {
                QuadrantDrawingObject quadrantDrawingObject = list_1[int_0];
                if (method_12(quadrantDrawingObject) && Method15(quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject.CloseShapeData.StartPointEndPointPair))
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

        private static void Method9(double double_1, QuadrantDrawingObject quadrantDrawingObject_0, List<QuadrantDrawingObject> list_1, Class1239[] class1239_0)
        {
            _ = Parallel.For(0, list_1.Count, (int_0, parallelLoopState_0) =>
            {
                QuadrantDrawingObject quadrantDrawingObject_1 = list_1[int_0];
                if (method_12(quadrantDrawingObject_1))
                {
                    class1239_0[int_0] = Method16(int_0, double_1, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_1);
                }
            });
        }

        private static Class1239 Method10(Enum12 enum12_0, Class1239[] class1239_0)
        {
            Class1239? @class = null;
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

        private static Class1240 Method11(Class1240[] class1240_0)
        {
            Class1240? @class = null;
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

        private static bool method_12(QuadrantDrawingObject quadrantDrawingObject_0)
        {
            return !quadrantDrawingObject_0.CloseShapeData.IsLeftOverObject && !quadrantDrawingObject_0.CloseShapeData.IsAlreadyCloseShape;
        }

        private static bool Method13(double double_1, List<QuadrantDrawingObject> list_1)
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
            StartPointEndPointPair? startPointEndPointPair = quadrantDrawingObject.CloseShapeData.StartPointEndPointPair;
            QuadrantDrawingObject quadrantDrawingObject2 = list_1.Last();
            StartPointEndPointPair? startPointEndPointPair2 = quadrantDrawingObject2.CloseShapeData.StartPointEndPointPair;
            if (startPointEndPointPair == null || startPointEndPointPair2 == null)
            {
                return false;
            }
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
            QuadrantDrawingObject quadrantDrawingObject4 = list_1[^2];
            if (quadrantDrawingObject3.CloseShapeData.StartPointEndPointPair is not { } secondEndpoints ||
                quadrantDrawingObject4.CloseShapeData.StartPointEndPointPair is not { } penultimateEndpoints)
            {
                return false;
            }
            bool flag = Method14(double_1, startPointEndPointPair, secondEndpoints);
            bool flag2 = Method14(double_1, startPointEndPointPair2, penultimateEndpoints);
            UnitPoint unitPoint = flag ? endPoint : startPoint;
            UnitPoint unitPoint_ = flag2 ? endPoint2 : startPoint2;
            return unitPoint.IsConnected(unitPoint_, double_1);
        }

        private static bool Method14(double double_1, StartPointEndPointPair startPointEndPointPair_0, StartPointEndPointPair startPointEndPointPair_1)
        {
            UnitPoint startPoint = startPointEndPointPair_0.StartPoint;
            UnitPoint startPoint2 = startPointEndPointPair_1.StartPoint;
            UnitPoint endPoint = startPointEndPointPair_1.EndPoint;
            return startPoint.IsConnected(endPoint) || startPoint.IsConnected(startPoint2) || startPoint.IsConnected(endPoint, double_1) || startPoint.IsConnected(startPoint2, double_1);
        }

        private static bool Method15(StartPointEndPointPair? startPointEndPointPair_0, StartPointEndPointPair? startPointEndPointPair_1)
        {
            if (startPointEndPointPair_0 == null || startPointEndPointPair_1 == null)
            {
                return false;
            }
            UnitPoint startPoint = startPointEndPointPair_0.StartPoint;
            UnitPoint endPoint = startPointEndPointPair_0.EndPoint;
            UnitPoint startPoint2 = startPointEndPointPair_1.StartPoint;
            UnitPoint endPoint2 = startPointEndPointPair_1.EndPoint;
            return endPoint.IsConnected(startPoint2) || endPoint.IsConnected(endPoint2) || startPoint.IsConnected(endPoint2) || startPoint.IsConnected(startPoint2);
        }

        private static Class1239? Method16(int int_0, double double_1, StartPointEndPointPair? startPointEndPointPair_0, QuadrantDrawingObject quadrantDrawingObject_0)
        {
            StartPointEndPointPair? startPointEndPointPair = quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair;
            if (startPointEndPointPair_0 == null || startPointEndPointPair == null)
            {
                return null;
            }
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
            Class1239 @class = new()
            {
                Index = int_0,
                Double_0 = num,
                QuadrantDrawingObject_0 = quadrantDrawingObject_0
            };
            return @class;
        }

        private static Enum11 Method17(QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, QuadrantDrawingObject quadrantDrawingObject_2)
        {
            return Method15(quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2.CloseShapeData.StartPointEndPointPair)
                ? (Enum11)1
                : Method15(quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2.CloseShapeData.StartPointEndPointPair)
                ? (Enum11)3
                : 0;
        }

        private static Enum11 Method18(QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, QuadrantDrawingObject quadrantDrawingObject_2, QuadrantDrawingObject quadrantDrawingObject_3)
        {
            return Method15(quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2.CloseShapeData.StartPointEndPointPair)
                ? (Enum11)1
                : Method15(quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_3.CloseShapeData.StartPointEndPointPair)
                ? (Enum11)2
                : Method15(quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2.CloseShapeData.StartPointEndPointPair)
                ? (Enum11)3
                : Method15(quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_3.CloseShapeData.StartPointEndPointPair)
                ? (Enum11)4
                : 0;
        }

        private static Class1240 Method19(int int_0, double double_1, QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, QuadrantDrawingObject quadrantDrawingObject_2, List<QuadrantDrawingObject> list_1)
        {
            Class1240 @class = new()
            {
                Index = int_0,
                List_0 = list_1
            };
            Class1240 class2 = @class;
            Class1239? class3 = Method16(int_0, double_1, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2);
            Class1239? class4 = Method16(int_0, double_1, quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2);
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

        private static Class1240 Method20(int int_0, double double_1, QuadrantDrawingObject quadrantDrawingObject_0, QuadrantDrawingObject quadrantDrawingObject_1, QuadrantDrawingObject quadrantDrawingObject_2, QuadrantDrawingObject quadrantDrawingObject_3, List<QuadrantDrawingObject> list_1)
        {
            Class1240 @class = new()
            {
                Index = int_0,
                List_0 = list_1
            };
            Class1240 class2 = @class;
            Class1239? class3 = Method16(int_0, double_1, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2);
            Class1239? class4 = Method16(int_0, double_1, quadrantDrawingObject_0.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_3);
            Class1239? class5 = Method16(int_0, double_1, quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_2);
            Class1239? class6 = Method16(int_0, double_1, quadrantDrawingObject_1.CloseShapeData.StartPointEndPointPair, quadrantDrawingObject_3);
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

        private void Method22(QuadrantDrawingObject quadrantDrawingObject_0)
        {
            if (dictionary_0.IsNullOrEmpty() || !dictionary_0.ContainsKey(quadrantDrawingObject_0.Id))
            {
                dictionary_0.Add(quadrantDrawingObject_0.Id, quadrantDrawingObject_0.DrawingObject);
            }
        }

        private static void Method23(List<QuadrantDrawingObject> list_1, List<List<QuadrantDrawingObject>> list_2)
        {
            if (!list_1.IsNullOrEmpty())
            {
                list_2.Add([.. list_1]);
            }
        }

        private void Method24(List<QuadrantDrawingObject> list_1)
        {
            if (!list_1.IsNullOrEmpty())
            {
                list_0.Add([.. list_1]);
            }
        }

        private static List<List<IShapeParameter>> Method25(double double_1, List<List<QuadrantDrawingObject>> list_1)
        {
            List<List<IShapeParameter>> list = [];
            foreach (List<QuadrantDrawingObject> item in list_1)
            {
                List<IShapeParameter> list2 = Method26(double_1, item);
                if (!list2.IsNullOrEmpty())
                {
                    list.Add(list2);
                }
            }
            return list;
        }

        private static List<IShapeParameter> Method26(double double_1, List<QuadrantDrawingObject> list_1)
        {
            Dictionary<IShapeParameter, object> dictionary = [];
            List<IShapeParameter> lightWeightDrawingObjectParameters = [];
            list_1.ForEach(quadrantDrawingObject_0 =>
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
            return [.. dictionary.Keys];
        }

        private static List<IShapeParameter> CheckSelfIntersection(double tolerance, IShapeParameter targetLightWeightParameter, List<IShapeParameter> lightWeightDrawingObjectParameters)
        {
            IShapeParameter?[] intersections = new IShapeParameter?[lightWeightDrawingObjectParameters.Count];
            _ = Parallel.For(0, lightWeightDrawingObjectParameters.Count, index =>
            {
                IShapeParameter candidate = lightWeightDrawingObjectParameters[index];
                bool hasIntersection = (targetLightWeightParameter, candidate) switch
                {
                    (LightLineParameter first, LightLineParameter second) => !ShapeIntersectionHelperExtended.IsValidLineLineIntersectionExtended(first, second, tolerance),
                    (LightLineParameter line, LightCurveParameter curve) => !ShapeIntersectionHelperExtended.IsValidLineCurveIntersetionExtended(line, curve, tolerance),
                    (LightCurveParameter curve, LightLineParameter line) => !ShapeIntersectionHelperExtended.IsValidLineCurveIntersetionExtended(line, curve, tolerance),
                    (LightCurveParameter first, LightCurveParameter second) => !ShapeIntersectionHelperExtended.IsValidCurveCurveIntersectionExtended(first, second, tolerance),
                    _ => false
                };
                if (hasIntersection)
                {
                    intersections[index] = candidate;
                }
            });
            return [.. intersections.OfType<IShapeParameter>()];
        }

        private static List<List<IDrawObject>> Method27(List<List<QuadrantDrawingObject>> list_1)
        {
            if (list_1.IsNullOrEmpty())
            {
                return [];
            }
            List<IDrawObject>[] list_2 = new List<IDrawObject>[list_1.Count];
            _ = Parallel.For(0, list_1.Count, int_0 =>
            {
                list_2[int_0] = Method28(list_1[int_0]);
            });
            return [.. list_2];
        }

        private static List<IDrawObject> Method28(List<QuadrantDrawingObject> list_1)
        {
            return [.. list_1.Select(quadrantDrawingObject_0 => quadrantDrawingObject_0.DrawingObject)];
        }

        private static List<CloseShapeTool> Method29(List<List<QuadrantDrawingObject>> list_1)
        {
            if (list_1.IsNullOrEmpty())
            {
                return [];
            }
            CloseShapeTool?[] closeShapeTool_0 = new CloseShapeTool?[list_1.Count];
            _ = Parallel.For(0, list_1.Count, int_0 =>
            {
                closeShapeTool_0[int_0] = Method30(list_1[int_0]);
            });
            return [.. closeShapeTool_0.OfType<CloseShapeTool>()];
        }

        private static CloseShapeTool Method30(List<QuadrantDrawingObject> list_1)
        {
            return CloseShapeTool.CreateCloseShapeFromShapes(bool0: false, [.. list_1.Select(quadrantDrawingObject_0 => quadrantDrawingObject_0.DrawingObject)]);
        }

        private static List<CloseShapeTool> Method31(List<IDrawObject> list_1)
        {
            CloseShapeTool[] closeShapeTool_0 = new CloseShapeTool[list_1.Count];
            _ = Parallel.For(0, list_1.Count, int_0 =>
            {
                closeShapeTool_0[int_0] = CloseShapeTool.CreateCloseShapeFromDrawObject(list_1[int_0]);
            });
            return [.. closeShapeTool_0];
        }

        private static bool Smethod0(CancellationToken cancellationToken_0)
        {
            return CancellationToken.None != cancellationToken_0 && cancellationToken_0.IsCancelled();
        }

    }
}
