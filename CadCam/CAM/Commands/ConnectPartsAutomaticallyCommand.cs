using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command
{
    public class ConnectPartsAutomaticallyCommand : BaseCommand
    {
        [CompilerGenerated]
        private sealed class Class908
        {
            private sealed class Class909
            {

                public IDrawObject idrawObject_0;

                public bool method_0(LineTool lineTool_0)
                {
                    return lineTool_0.FamilyId == idrawObject_0.FamilyId;
                }
            }

            public List<IDrawObject> list_0;

            public List<IDrawObject> list_1;

            public List<LineTool> list_2;

            public bool method_0(IDrawObject idrawObject_0)
            {
                return list_2.Any((LineTool lineTool_0) => lineTool_0.FamilyId == idrawObject_0.FamilyId);
            }

            public int method_1(IDrawObject idrawObject_0)
            {
                return list_0.IndexOf(idrawObject_0);
            }
        }

        [CompilerGenerated]
        private sealed class Class910
        {
            public List<CAMShapeTool> list_0;

        }

        [CompilerGenerated]
        private sealed class Class911
        {
            public Class910 class910_0;

            public CAMShapeTool camshapeTool_0;

            public bool method_0(Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
            {
                return dictionary_0.Values.Any((UndoRedoPartConnectionData undoRedoPartConnectionData_0) => undoRedoPartConnectionData_0.CommonCutGroupId == camshapeTool_0.CommoncutGroupId);
            }

            public bool method_1(UndoRedoPartConnectionData undoRedoPartConnectionData_0)
            {
                return undoRedoPartConnectionData_0.CommonCutGroupId == camshapeTool_0.CommoncutGroupId;
            }
        }

        [CompilerGenerated]
        private sealed class Class912
        {
            private sealed class Class913
            {

                public Class911 class911_0;

                public Class910 class910_0;

                public CAMShapeTool camshapeTool_0;

                public bool method_0(int int_0)
                {
                    return int_0 == camshapeTool_0.CommoncutGroupId;
                }
            }

            public Class911 class911_0;

            public Class910 class910_0;

            public IEnumerable<int> ienumerable_0;

            public bool method_0(CAMShapeTool camshapeTool_0)
            {
                Class911 class911_0 = this.class911_0;
                Class910 class910_0 = this.class910_0;
                return ienumerable_0.Any((int int_0) => int_0 == camshapeTool_0.CommoncutGroupId);
            }
        }

        private readonly PartConnectionEventArgs partConnectionEventArgs_0;

        private List<List<CAMShapeTool>> list_0 = new();

        [CompilerGenerated]
        private NestingTaskContext nestingTaskContext_0;

        [CompilerGenerated]
        private double double_0;

        [CompilerGenerated]
        private List<CAMShapeTool> list_1;

        public NestingTaskContext ConnectPartTaskContext
        {
            [CompilerGenerated]
            get
            {
                return nestingTaskContext_0;
            }
            [CompilerGenerated]
            set
            {
                nestingTaskContext_0 = value;
            }
        }

        public double LineOffset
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

        public List<CAMShapeTool> SelectedShapes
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

        public ConnectPartsAutomaticallyCommand()
        {
            partConnectionEventArgs_0 = new PartConnectionEventArgs
            {
                IsNewPart = true
            };
        }

        public override async void Execute()
        {
            if (!CanExecute())
            {
                return;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            LineOffset = await ConnectPartCommandHelper.GetLineOffset(CurrentCanvas);
            if (LineOffset == -1.0)
            {
                ConnectPartTaskContext.StartNestingTask(() =>
                {
                    ConnectPartTaskContext.CancelTask();
                });
                return;
            }
            ConnectPartTaskContext.ShowProgressbar();
            SelectedShapes = SelectedShapes.Where((CAMShapeTool camshapeTool_0) => !BevelShapeHelper.HasAnyBevelCloseShape(camshapeTool_0)).ToList();
            SelectedShapes = CuttingOrderHelper.SetShapesInOrder(SelectedShapes, Configuration.GetConfiguration());
            ConnectPartTaskContext.ReportProgress(0.0, CommonFunction.GetUIMessage("PART_CONNECTION_IN_PROGRESS"), CommonFunction.GetUIMessage("PLEASE_WAIT"));
            ConnectPartTaskContext.StartNestingTask(() =>
            {
                method_1();
            });
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("INPUT_THE_CONNECTION_WIDTH");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        public override bool CanExecute()
        {
            if (CurrentCanvas != null)
            {
                return SelectedShapes.Count > 0;
            }
            return false;
        }

        private void method_1()
        {
            method_2(SelectedShapes);
            foreach (List<CAMShapeTool> item in list_0)
            {
                method_9(item);
            }
        }

        private void method_2(List<CAMShapeTool> list_2)
        {
            for (int i = 0; i < list_2.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_2[i];
                for (int j = 0; j < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; j++)
                {
                    CloseShapeTool closeShapeTool_ = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[j];
                    List<CAMShapeTool> list = method_3(closeShapeTool_, list_2);
                    if (list.Count > 0)
                    {
                        list_0.Add(list);
                        list.ForEach((CAMShapeTool camshapeTool_0) =>
                        {
                            list_2.Remove(camshapeTool_0);
                        });
                    }
                }
            }
            if (list_2.Count > 0)
            {
                list_0.Add(list_2);
            }
        }

        private List<CAMShapeTool> method_3(CloseShapeTool closeShapeTool_0, List<CAMShapeTool> list_2)
        {
            List<CAMShapeTool> list = new();
            list.AddRange(list_2.Where((CAMShapeTool camshapeTool_0) => closeShapeTool_0.IsPointInside(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.PolylinePoints.First())));
            for (int num = 0; num < list.Count; num++)
            {
                UnitPoint unitPoint_0 = list[num].CAMShapeParam.ClosedShapeOuterLayer.PolylinePoints.First();
                if (list.Skip(num + 1).Any((CAMShapeTool camshapeTool_0) => camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(unitPoint_0)))
                {
                    list.RemoveAt(num);
                    num--;
                }
            }
            return list;
        }

        private void method_4(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<IDrawObject> list_2, UnitPoint unitPoint_1, out List<IDrawObject> list_3, out List<IDrawObject> list_4)
        {
            if (unitPoint_1.IsEmpty)
            {
                _ = closeShapeTool_0.CenterOfGravityPoint;
            }
            _ = closeShapeTool_1.CenterOfGravityPoint;
            list_3 = new List<IDrawObject>();
            list_4 = new List<IDrawObject>();
            if (list_2 != null && list_2.Count != 0)
            {
                RectangleF rectangleF = RectangleF.Union(RectangleHelper.GetBoundingRectangle(list_2), closeShapeTool_1.GetBoundingRect());
                foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                {
                    RectangleF boundingRect = drawingObject.GetBoundingRect();
                    if (boundingRect.Width == 0.0)
                    {
                        boundingRect.Width = 0.1;
                    }
                    if (boundingRect.Height == 0.0)
                    {
                        boundingRect.Height = 0.1;
                    }
                    if ((rectangleF.IntersectsWith(boundingRect) || rectangleF.Contains(boundingRect)) && !list_2.Contains(drawingObject))
                    {
                        list_2.Add(drawingObject);
                    }
                }
            }
            else
            {
                list_2 = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
            }
            list_3 = list_2.ToList();
            list_4 = closeShapeTool_1.CloseShapeParam.DrawingObjects.ToList();
        }

        private List<CAMShapeTool> method_5(List<CAMShapeTool> list_2)
        {
            List<CAMShapeTool> list = new();
            list.Add(list_2[0]);
            list_2.RemoveAt(0);
            double lineOffset = LineOffset;
            while (list_2.Count > 0)
            {
                CAMShapeTool cAMShapeTool = list.Last();
                UnitPoint centerOfGravityPoint = cAMShapeTool.CenterOfGravityPoint;
                CAMShapeTool cAMShapeTool2 = null;
                for (int i = 0; i < list_2.Count; i++)
                {
                    CAMShapeTool cAMShapeTool3 = list_2[i];
                    UnitPoint centerOfGravityPoint2 = cAMShapeTool3.CenterOfGravityPoint;
                    IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(centerOfGravityPoint, centerOfGravityPoint2));
                    RectangleF boundingRect = drawObject.GetBoundingRect();
                    if (boundingRect.Width == 0.0)
                    {
                        boundingRect.Width = 0.1;
                    }
                    if (boundingRect.Height == 0.0)
                    {
                        boundingRect.Height = 0.1;
                    }
                    bool flag = false;
                    List<LineTool> connectingLinesFromPoints = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(centerOfGravityPoint, centerOfGravityPoint2, lineOffset);
                    double distanceBetweenShapes = CurrentCanvas.ConfigurationSettings.DistanceBetweenShapes;
                    List<LineTool> connectingLinesFromPoints2 = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(centerOfGravityPoint, centerOfGravityPoint2, lineOffset + distanceBetweenShapes * 2.0);
                    for (int j = 0; j < list_2.Count; j++)
                    {
                        CAMShapeTool cAMShapeTool4 = list_2[j];
                        if (cAMShapeTool3 == cAMShapeTool4 || cAMShapeTool == cAMShapeTool4)
                        {
                            continue;
                        }
                        List<IDrawObject> drawingObjects = cAMShapeTool4.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                        for (int k = 0; k < drawingObjects.Count; k++)
                        {
                            IDrawObject drawObject2 = drawingObjects[k];
                            RectangleF boundingRect2 = drawObject2.GetBoundingRect();
                            if (boundingRect2.Width == 0.0)
                            {
                                boundingRect2.Width = 0.1;
                            }
                            if (boundingRect2.Height == 0.0)
                            {
                                boundingRect2.Height = 0.1;
                            }
                            if (IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints[0]).Intersection != CollisionStatus.IntersectionStatus.Intersection && IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints[1]).Intersection != CollisionStatus.IntersectionStatus.Intersection)
                            {
                                if (IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints2[0]).Intersection == CollisionStatus.IntersectionStatus.Intersection || IntersectionHelper.CheckIntersection(drawObject2, connectingLinesFromPoints2[1]).Intersection == CollisionStatus.IntersectionStatus.Intersection)
                                {
                                    flag = true;
                                    break;
                                }
                                continue;
                            }
                            flag = true;
                            break;
                        }
                        if (flag)
                        {
                            break;
                        }
                    }
                    if (!flag)
                    {
                        cAMShapeTool2 = cAMShapeTool3;
                        break;
                    }
                }
                if (cAMShapeTool2 == null)
                {
                    list.Add(list_2[0]);
                    list_2.RemoveAt(0);
                }
                else
                {
                    list.Add(cAMShapeTool2);
                    list_2.Remove(cAMShapeTool2);
                }
            }
            return list;
        }

        private bool method_7(CAMShapeTool camshapeTool_0, List<CloseShapeTool> list_2, List<CloseShapeTool> list_3, List<CloseShapeTool> list_4, List<CloseShapeTool> list_5, bool bool_3)
        {
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
            if (closeShapes != null && closeShapes.Count != 0)
            {
                camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Clear();
                camshapeTool_0.CAMShapeParam.OpenShapes.Clear();
                camshapeTool_0.CAMShapeParam.MarkingShapes.Clear();
                camshapeTool_0.CAMShapeParam.CommonCutObjects.Clear();
                camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer = closeShapes[0];
                camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.AddRange(list_2.ToList());
                camshapeTool_0.CAMShapeParam.OpenShapes.AddRange(list_3);
                camshapeTool_0.CAMShapeParam.MarkingShapes.AddRange(list_4);
                camshapeTool_0.CAMShapeParam.CommonCutObjects.AddRange(list_5);
                if (bool_3)
                {
                    list_2.Clear();
                    list_3.Clear();
                    list_4.Clear();
                    list_5.Clear();
                }
                camshapeTool_0.InvalidateOverlayGeometry();
                return true;
            }
            return false;
        }

        private List<IDrawObject> method_8(CAMShapeTool camshapeTool_0, List<LineTool> list_2, UnitPoint unitPoint_1)
        {
            List<IDrawObject> list_3 = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
            List<IDrawObject> list = list_3.Where((IDrawObject idrawObject_0) => list_2.Any((LineTool lineTool_0) => lineTool_0.FamilyId == idrawObject_0.FamilyId)).ToList();
            List<int> source = (from idrawObject_0 in list
                                select list_3.IndexOf(idrawObject_0) into int_0
                                orderby int_0
                                select int_0).ToList();
            List<IDrawObject> collection = list_3.Take(source.First()).ToList();
            List<IDrawObject> list2 = list_3.Skip(source.Last() + 1).ToList();
            list2.AddRange(collection);
            List<IDrawObject> list_4 = list_3.ToList();
            list2.ForEach((IDrawObject idrawObject_0) =>
            {
                list_4.Remove(idrawObject_0);
            });
            list.ForEach((IDrawObject idrawObject_0) =>
            {
                list_4.Remove(idrawObject_0);
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list2);
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            if (unitPoint.IsConnected(unitPoint_1))
            {
                return list2;
            }
            return list_4;
        }

        private void method_9(List<CAMShapeTool> list_2)
        {
            if (list_2.Count < 2)
            {
                return;
            }
            CamCanvas wPFCamCanvas = CurrentCanvas as CamCanvas;
            CAMShapeTool cAMShapeTool = null;
            List<CAMShapeTool> list_3 = new();
            List<List<CAMShapeTool>> list = new();
            List<List<LineTool>> list2 = new();
            bool flag = false;
            List<CAMShapeTool> list3 = new();
            List<LineTool> list4 = new();
            int count = list_2.Count;
            UnitPoint unitPoint_ = UnitPoint.Empty;
            List<IDrawObject> list_4 = null;
            list_2 = method_5(list_2);
            List<CloseShapeTool> list5 = new();
            List<CloseShapeTool> list6 = new();
            List<CloseShapeTool> list7 = new();
            List<CloseShapeTool> list8 = new();
            List<Dictionary<string, UndoRedoPartConnectionData>> list9 = new();
            Dictionary<string, UndoRedoPartConnectionData> dictionary = null;
            HashSet<int> hashSet = new();
            for (int i = 0; i < list_2.Count - 1; i++)
            {
                method_13();
                CAMShapeTool cAMShapeTool2 = list_2[i];
                CAMShapeTool cAMShapeTool3 = list_2[i + 1];
                if (!hashSet.Contains(cAMShapeTool3.CommoncutGroupId) && !ConnectPartCommandHelper.IsSameCommonCutGroupId(cAMShapeTool2, cAMShapeTool3))
                {
                    if (list3.Count == 0)
                    {
                        list3.Add(list_2[i]);
                        list5.Clear();
                        list6.Clear();
                        list7.Clear();
                        list8.Clear();
                        unitPoint_ = UnitPoint.Empty;
                        list_4 = null;
                        list5.AddRange(cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
                        list6.AddRange(cAMShapeTool2.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
                        list7.AddRange(cAMShapeTool2.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
                        list8.AddRange(cAMShapeTool2.CAMShapeParam.CommonCutObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone() as CloseShapeTool));
                    }
                    CloseShapeTool closedShapeOuterLayer = cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer;
                    CloseShapeTool closedShapeOuterLayer2 = cAMShapeTool3.CAMShapeParam.ClosedShapeOuterLayer;
                    List<CAMShapeTool> list10 = new();
                    List<List<LineTool>> list11 = new();
                    method_4(closedShapeOuterLayer, closedShapeOuterLayer2, list_4, unitPoint_, out List<IDrawObject> list_5, out List<IDrawObject> list_6);
                    list_5 = method_10(list_5, list_6);
                    for (int num = 0; num < list_5.Count; num++)
                    {
                        IDrawObject drawObject = list_5[num];
                        if (drawObject.OperationMode.Mode != CommonEnums.eOperationMode.Cutting)
                        {
                            continue;
                        }
                        list_6 = method_11(drawObject, list_6);
                        for (int num2 = 0; num2 < list_6.Count; num2++)
                        {
                            IDrawObject drawObject2 = list_6[num2];
                            if (drawObject2.OperationMode.Mode == CommonEnums.eOperationMode.Cutting)
                            {
                                method_17(drawObject, drawObject2, out UnitPoint unitPoint_2, out UnitPoint unitPoint_3);
                                CAMShapeTool camshapeTool_ = null;
                                LineTool lineTool_ = null;
                                LineTool lineTool_2 = null;
                                if (flag = method_14(cAMShapeTool2, cAMShapeTool3, drawObject, drawObject2, unitPoint_2, unitPoint_3, list3, out camshapeTool_, out lineTool_, out lineTool_2))
                                {
                                    camshapeTool_.DrawingFillColor = cAMShapeTool2.DrawingFillColor;
                                    list10.Add(camshapeTool_);
                                    list11.Add(new List<LineTool> { lineTool_, lineTool_2 });
                                    break;
                                }
                            }
                        }
                        if (flag)
                        {
                            break;
                        }
                    }
                    if (list10.Count > 0)
                    {
                        CAMShapeTool cAMShapeTool4 = null;
                        List<LineTool> list12 = null;
                        if (list10.Count > 0)
                        {
                            List<List<LineTool>> source = list11.OrderBy((List<LineTool> source2) => source2.Sum((LineTool lineTool) => lineTool.LineParam.Length)).ToList();
                            while (list10.Count > 0)
                            {
                                list12 = source.First();
                                int index = list11.IndexOf(list12);
                                cAMShapeTool4 = list10[index];
                                cAMShapeTool4 = IConnectionStrategy.CreateValidShape(cAMShapeTool2, cAMShapeTool3, cAMShapeTool4);
                                if (cAMShapeTool4 == null)
                                {
                                    list10.RemoveAt(index);
                                    list11.RemoveAt(0);
                                    continue;
                                }
                                list5.AddRange(cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
                                list6.AddRange(cAMShapeTool3.CAMShapeParam.OpenShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
                                list7.AddRange(cAMShapeTool3.CAMShapeParam.MarkingShapes.Select((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Clone() as CloseShapeTool));
                                list8.AddRange(cAMShapeTool3.CAMShapeParam.CommonCutObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone() as CloseShapeTool));
                                break;
                            }
                        }
                        if (list10.Count == 0)
                        {
                            if (cAMShapeTool != null)
                            {
                                list_3.Add(cAMShapeTool);
                                list2.Add(list4.ToList());
                            }
                            list.Add(list3.ToList());
                            list3.Clear();
                            list4.Clear();
                            cAMShapeTool = null;
                            unitPoint_ = UnitPoint.Empty;
                            list_4 = null;
                            list_2.RemoveAt(0);
                            i--;
                            if (dictionary.IsNullOrEmpty())
                            {
                                list9.Add(null);
                                continue;
                            }
                            list9.Add(dictionary);
                            dictionary = null;
                            continue;
                        }
                        CAMShapeTool camshapeTool_2 = cAMShapeTool4;
                        cAMShapeTool = camshapeTool_2;
                        ConnectPartCommandHelper.SetOuterCloseShapeDirection(ref camshapeTool_2);
                        list4.AddRange(list12);
                        if (cAMShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            hashSet.Add(cAMShapeTool2.CommoncutGroupId);
                        }
                        if (cAMShapeTool3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            hashSet.Add(cAMShapeTool3.CommoncutGroupId);
                        }
                        if (cAMShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            if (dictionary == null)
                            {
                                dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
                            }
                            method_12(wPFCamCanvas, cAMShapeTool2, dictionary);
                        }
                        if (cAMShapeTool3.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId)
                        {
                            if (dictionary == null)
                            {
                                dictionary = new Dictionary<string, UndoRedoPartConnectionData>();
                            }
                            method_12(wPFCamCanvas, cAMShapeTool3, dictionary);
                        }
                        camshapeTool_2.CommoncutGroupId = (cAMShapeTool2.CommoncutGroupId > CommonConstants.DefaultCommonCutGroupId) ? cAMShapeTool2.CommoncutGroupId : cAMShapeTool3.CommoncutGroupId;
                        if (camshapeTool_2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && hashSet.Contains(camshapeTool_2.CommoncutGroupId))
                        {
                            Dictionary<string, UndoRedoPartConnectionData> dictionary2 = list9.FirstOrDefault((Dictionary<string, UndoRedoPartConnectionData> dictionary_0) => dictionary_0.Values.Any((UndoRedoPartConnectionData undoRedoPartConnectionData_0) => undoRedoPartConnectionData_0.CommonCutGroupId == camshapeTool_2.CommoncutGroupId));
                            if (!dictionary2.IsNullOrEmpty())
                            {
                                IEnumerable<int> ienumerable_0 = from keyValuePair_0 in dictionary2
                                                                 select keyValuePair_0.Value into undoRedoPartConnectionData_0
                                                                 select undoRedoPartConnectionData_0.CommonCutGroupId into num4
                                                                 where num4 != CommonConstants.DefaultCommonCutGroupId
                                                                 select num4;
                                if (!ienumerable_0.IsNullOrEmpty())
                                {
                                    ienumerable_0 = ienumerable_0.Distinct();
                                    CAMShapeTool cAMShapeTool5 = list_3.FirstOrDefault((CAMShapeTool cAMShapeTool6) => ienumerable_0.Any((int num4) => num4 == cAMShapeTool6.CommoncutGroupId));
                                    if (cAMShapeTool5 != null)
                                    {
                                        camshapeTool_2.CommoncutGroupId = cAMShapeTool5.CommoncutGroupId;
                                    }
                                }
                            }
                        }
                        list_2.RemoveRange(i, 2);
                        if (list_2.Count > i)
                        {
                            list_2.Insert(i, camshapeTool_2);
                        }
                        else
                        {
                            list_2.Add(camshapeTool_2);
                        }
                        i--;
                        list3.Add(cAMShapeTool3);
                        unitPoint_ = cAMShapeTool3.CenterOfGravityPoint;
                        list_4 = method_8(camshapeTool_2, list12, cAMShapeTool3.BoundingBoxCenter);
                    }
                    else if (!flag)
                    {
                        if (cAMShapeTool != null)
                        {
                            method_7(cAMShapeTool2, list5, list6, list7, list8, bool_3: true);
                            list_3.Add(cAMShapeTool);
                            list.Add(list3.ToList());
                            list2.Add(list4.ToList());
                            if (dictionary.IsNullOrEmpty())
                            {
                                list9.Add(null);
                            }
                            else
                            {
                                list9.Add(dictionary);
                                dictionary = null;
                            }
                        }
                        list3.Clear();
                        list4.Clear();
                        cAMShapeTool = null;
                        unitPoint_ = UnitPoint.Empty;
                        list_4 = null;
                    }
                    ConnectPartTaskContext.ReportProgress((count - list_2.Count) / (double)count * 100.0, string.Empty, string.Empty);
                }
                else if (cAMShapeTool != null)
                {
                    list_3.Add(cAMShapeTool);
                    list.Add(list3.ToList());
                    list2.Add(list4.ToList());
                    if (dictionary.IsNullOrEmpty())
                    {
                        list9.Add(null);
                    }
                    else
                    {
                        list9.Add(dictionary);
                        dictionary = null;
                    }
                    list3.Clear();
                    list4.Clear();
                    cAMShapeTool = null;
                }
            }
            if (list3.Count > 0 && cAMShapeTool != null)
            {
                list_3.Add(cAMShapeTool);
                list.Add(list3);
                list2.Add(list4);
                if (dictionary.IsNullOrEmpty())
                {
                    list9.Add(null);
                }
                else
                {
                    list9.Add(dictionary);
                    dictionary = null;
                }
            }
            foreach (List<CAMShapeTool> item in list)
            {
                foreach (CAMShapeTool item2 in item)
                {
                    ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, item2);
                    wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(item2);
                }
            }
            int int_0;
            for (int_0 = 0; int_0 < list_3.Count; int_0++)
            {
                ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, list_3[int_0]);
                IEnumerable<int> enumerable = (from cAMShapeTool6 in list[int_0]
                                               select cAMShapeTool6.CommoncutGroupId into num4
                                               where num4 != CommonConstants.DefaultCommonCutGroupId
                                               select num4).Distinct();
                if (enumerable != null && enumerable.Count() > 0)
                {
                    Dictionary<string, UndoRedoPartConnectionData> dictionary3 = list9[int_0];
                    if (dictionary3 == null)
                    {
                        continue;
                    }
                    foreach (int item3 in (from undoRedoPartConnectionData_0 in dictionary3.Values
                                           where undoRedoPartConnectionData_0.CommonCutGroupId != CommonConstants.DefaultCommonCutGroupId
                                           select undoRedoPartConnectionData_0.CommonCutGroupId).Distinct())
                    {
                        for (int num3 = 0; num3 <= int_0; num3++)
                        {
                            Dictionary<string, UndoRedoPartConnectionData> dictionary4 = list9[num3];
                            if (dictionary4 == null)
                            {
                                continue;
                            }
                            IEnumerable<int> enumerable2 = (from undoRedoPartConnectionData_0 in dictionary4.Values
                                                            where undoRedoPartConnectionData_0.CommonCutGroupId != CommonConstants.DefaultCommonCutGroupId
                                                            select undoRedoPartConnectionData_0.CommonCutGroupId).Distinct();
                            foreach (int int_1 in enumerable2)
                            {
                                if (int_1 == item3)
                                {
                                    List<CAMShapeTool> list13 = wPFCamCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0 is CAMShapeTool && (idrawObject_0 as CAMShapeTool).CommoncutGroupId == int_1).Cast<CAMShapeTool>().ToList();
                                    list13.ForEach((CAMShapeTool cAMShapeTool6) =>
                                    {
                                        cAMShapeTool6.CommoncutGroupId = list_3[int_0].CommoncutGroupId;
                                    });
                                }
                            }
                        }
                    }
                }
                List<LineTool> list_7 = list2[int_0];
                partConnectionEventArgs_0.IsNewPart = true;
                method_16(dictionary_0: (list9.Count <= int_0) ? null : list9[int_0], camshapeTool_0: list_3[int_0], list_2: list[int_0], list_3: list_7);
            }
            CurrentCanvas.DataModel.RemoveSelectedObjects();
            CurrentCanvas.Dispatcher.EnsureUIThread(() =>
            {
                CurrentCanvas.DoInvalidate();
            });
        }

        private List<IDrawObject> method_10(List<IDrawObject> list_2, List<IDrawObject> list_3)
        {
            UnitPoint unitPoint_0 = UnitPoint.Empty;
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            return list_2.OrderBy((IDrawObject idrawObject_0) =>
            {
                List<IDrawObject> list = method_11(idrawObject_0, list_3);
                method_17(idrawObject_0, list[0], out unitPoint_0, out unitPoint_1);
                return PointHelper.Distance(unitPoint_0, unitPoint_1);
            }).ToList();
        }

        private List<IDrawObject> method_11(IDrawObject idrawObject_0, List<IDrawObject> list_2)
        {
            UnitPoint unitPoint_0 = UnitPoint.Empty;
            UnitPoint unitPoint_1 = UnitPoint.Empty;
            return list_2.OrderBy((IDrawObject idrawObject_1) =>
            {
                method_17(idrawObject_0, idrawObject_1, out unitPoint_0, out unitPoint_1);
                return PointHelper.Distance(unitPoint_0, unitPoint_1);
            }).ToList();
        }

        private void method_12(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
        {
            IEnumerable<CAMShapeTool> enumerable = from cAMShapeTool in wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                   where cAMShapeTool.CommoncutGroupId == camshapeTool_0.CommoncutGroupId
                                                   select cAMShapeTool;
            foreach (CAMShapeTool item in enumerable)
            {
                if (!dictionary_0.ContainsKey(item.UniqueID))
                {
                    dictionary_0[item.UniqueID] = new UndoRedoPartConnectionData
                    {
                        Camshape = item,
                        CommonCutGroupId = item.CommoncutGroupId
                    };
                }
            }
        }

        private void method_13()
        {
            if (ConnectPartTaskContext.CancellationToken.IsCancellationRequested)
            {
                ConnectPartTaskContext.CancellationToken.ThrowIfCancellationRequested();
            }
        }

        private bool method_14(CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1, UnitPoint unitPoint_1, UnitPoint unitPoint_2, List<CAMShapeTool> list_2, out CAMShapeTool camshapeTool_2, out LineTool lineTool_1, out LineTool lineTool_2)
        {
            camshapeTool_2 = null;
            lineTool_1 = null;
            lineTool_2 = null;
            LineParameter lineParameter = new(unitPoint_1, unitPoint_2);
            List<IDrawObject> list = camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
            if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
            {
                IDrawObject item = ShapeHelper.smethod_64(idrawObject_0, list);
                IDrawObject item2 = ShapeHelper.smethod_65(idrawObject_0, list);
                list.Remove(item);
                list.Remove(item2);
            }
            list.Remove(idrawObject_0);
            if (IsLineSelfIntersecting(list, lineParameter))
            {
                return false;
            }
            list = camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.ToList();
            if (idrawObject_0 is LineTool && idrawObject_1 is LineTool)
            {
                IDrawObject item3 = ShapeHelper.smethod_64(idrawObject_1, list);
                IDrawObject item4 = ShapeHelper.smethod_65(idrawObject_1, list);
                list.Remove(item3);
                list.Remove(item4);
            }
            list.Remove(idrawObject_1);
            if (IsLineSelfIntersecting(list, lineParameter))
            {
                return false;
            }
            List<CAMShapeTool> list_3 = CurrentCanvas.DataModel.ActiveDrawingObjects.Cast<CAMShapeTool>().ToList();
            method_15(list_3, camshapeTool_0);
            method_15(list_3, camshapeTool_1);
            list_2.ForEach((CAMShapeTool camshapeTool_3) =>
            {
                method_15(list_3, camshapeTool_3);
            });
            List<LineTool> connectingLinesFromPoints = ConnectPartsManuallyCommand.GetConnectingLinesFromPoints(unitPoint_1, unitPoint_2, LineOffset);
            LineParameter lineParam = connectingLinesFromPoints[0].LineParam;
            LineParameter lineParam2 = connectingLinesFromPoints[1].LineParam;
            foreach (CAMShapeTool item5 in list_3)
            {
                List<IDrawObject> drawingObjects = item5.CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects;
                if (IsLineSelfIntersecting(drawingObjects, lineParam) || IsLineSelfIntersecting(drawingObjects, lineParam2))
                {
                    return false;
                }
            }
            camshapeTool_2 = IConnectionStrategy.PerformConnection(CurrentCanvas as CamCanvas, camshapeTool_0, camshapeTool_1, unitPoint_1, unitPoint_2, LineOffset, list_2);
            if (camshapeTool_2 != null)
            {
                lineTool_1 = camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Last().ConnectionLine1;
                lineTool_2 = camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Last().ConnectionLine2;
                return true;
            }
            lineTool_1 = null;
            lineTool_2 = null;
            return false;
        }

        private void method_15(List<CAMShapeTool> list_2, CAMShapeTool camshapeTool_0)
        {
            if (list_2.Contains(camshapeTool_0))
            {
                list_2.Remove(camshapeTool_0);
            }
            else if (!camshapeTool_0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camshapeTool_0.CAMShapeParam.ConnectionDataContainer.ParticipantCamShapes.ForEach((CAMShapeTool item) =>
                {
                    list_2.Remove(item);
                });
            }
        }

        private void method_16(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_2, List<LineTool> list_3, Dictionary<string, UndoRedoPartConnectionData> dictionary_0 = null)
        {
            if (camshapeTool_0 == null)
            {
                return;
            }
            string fileName = (string)(camshapeTool_0.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
            new CCAImportExport().Save(new List<IDrawObject> { camshapeTool_0 }, fileName);
            List<LineTool> collection = new();
            List<CAMShapeTool> list = new();
            foreach (CAMShapeTool item in list_2)
            {
                list.AddRange(ConnectPartCommandHelper.GetRealParts(CurrentCanvas, item, ref collection));
            }
            List<LineTool> list2 = new();
            list2.AddRange(collection);
            list2.AddRange(list_3);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnectionAutomatically(list_2, camshapeTool_0, dictionary_0));
            camshapeTool_0.IsSelected = false;
            CAMShapeTool camshapeTool_1 = camshapeTool_0.Clone() as CAMShapeTool;
            CamCanvas camCanvas = CurrentCanvas as CamCanvas;
            ConnectedPartInfo connectedPartInfo_0 = PartPanelHelper.CreateConnectedPart(camshapeTool_1, list, list2, camCanvas);
            connectedPartInfo_0.NestedParts = 1;
            CurrentCanvas.Dispatcher.EnsureUIThread(() =>
            {
                camCanvas.PartsCollection.Add(connectedPartInfo_0);
            });
        }

        private static bool IsLineSelfIntersecting(IEnumerable<IDrawObject> drawingObjects, LineParameter lineParameter)
        {
            CollisionStatus collisionStatus = new();
            foreach (IDrawObject drawingObject in drawingObjects)
            {
                switch (drawingObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        collisionStatus = ShapeIntersectionHelperExtended.LineCurveIntersection(lineParameter, drawingObject.ShapeParam as CurveParameter, CommonConstants.IntersectionTestTolerance);
                        break;
                    case CommonEnums.eShape.Line:
                        collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersection(drawingObject.ShapeParam as LineParameter, lineParameter, CommonConstants.LineIntersectionTestTolerance);
                        break;
                    case CommonEnums.eShape.Circle:
                        collisionStatus = ShapeIntersectionHelperExtended.LineCircleIntersection(lineParameter, drawingObject.ShapeParam as CircleParameter, CommonConstants.IntersectionTestTolerance);
                        break;
                    case CommonEnums.eShape.Arc:
                        {
                            CurveParameter curveParameter = (drawingObject.ShapeParam as ArcParameter).GetCurveParameter();
                            collisionStatus = ShapeIntersectionHelperExtended.LineCurveIntersection(lineParameter, curveParameter, CommonConstants.IntersectionTestTolerance);
                            break;
                        }
                    default:
                        {
                            UnitPoint[] polylinePoints2 = drawingObject.GetPolylinePoints(isAllPoints: true);
                            for (int j = 0; j < polylinePoints2.Length - 1; j++)
                            {
                                LineParameter fixedLine2 = new(polylinePoints2[j], polylinePoints2[j + 1]);
                                collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersection(fixedLine2, lineParameter, CommonConstants.LineIntersectionTestTolerance);
                                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                                {
                                    break;
                                }
                            }
                            break;
                        }
                    case CommonEnums.eShape.PolyLine:
                        {
                            PolyLineTool polyLineTool = drawingObject as PolyLineTool;
                            List<UnitPoint> polylinePoints = polyLineTool.PolyLineParam.PolylinePoints;
                            for (int i = 0; i < polylinePoints.Count - 1; i++)
                            {
                                LineParameter fixedLine = new(polylinePoints[i], polylinePoints[i + 1]);
                                collisionStatus = ShapeIntersectionHelperExtended.LineLineIntersection(fixedLine, lineParameter, CommonConstants.LineIntersectionTestTolerance);
                                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                                {
                                    break;
                                }
                            }
                            break;
                        }
                }
                if (collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection)
                {
                    break;
                }
            }
            return collisionStatus.Intersection == CollisionStatus.IntersectionStatus.Intersection;
        }

        private void method_17(IDrawObject idrawObject_0, IDrawObject idrawObject_1, out UnitPoint unitPoint_1, out UnitPoint unitPoint_2)
        {
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        CurveParameter curveParam5 = idrawObject_0.ShapeParam as CurveParameter;
                        switch (idrawObject_1.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    CurveParameter curveParameter2 = idrawObject_1.ShapeParam as CurveParameter;
                                    unitPoint_1 = GetCurvePointToConnect(curveParam5, curveParameter2.CenterPoint);
                                    unitPoint_2 = GetCurvePointToConnect(curveParameter2, unitPoint_1);
                                    break;
                                }
                            case CommonEnums.eShape.Circle:
                                {
                                    CircleParameter circleParameter5 = idrawObject_1.ShapeParam as CircleParameter;
                                    unitPoint_1 = GetCurvePointToConnect(curveParam5, circleParameter5.CenterPoint);
                                    unitPoint_2 = GetCirclePointToConnect(circleParameter5, unitPoint_1);
                                    break;
                                }
                            case CommonEnums.eShape.Arc:
                                {
                                    ArcParameter arcParameter2 = idrawObject_1.ShapeParam as ArcParameter;
                                    unitPoint_1 = GetCurvePointToConnect(curveParam5, arcParameter2.CenterPoint);
                                    unitPoint_2 = GetArcPointToConnect(arcParameter2, unitPoint_1);
                                    break;
                                }
                            default:
                                unitPoint_2 = smethod_0(idrawObject_1);
                                unitPoint_1 = GetCurvePointToConnect(curveParam5, unitPoint_2);
                                break;
                            case CommonEnums.eShape.Ellipse:
                                {
                                    EllipseParameter ellipseParameter3 = idrawObject_1.ShapeParam as EllipseParameter;
                                    unitPoint_1 = GetCurvePointToConnect(curveParam5, ellipseParameter3.CenterPoint);
                                    unitPoint_2 = GetEllipsePointToConnect(ellipseParameter3, unitPoint_1);
                                    break;
                                }
                            case CommonEnums.eShape.PolyLine:
                                {
                                    PolyLineParameter polylinePram7 = idrawObject_1.ShapeParam as PolyLineParameter;
                                    unitPoint_2 = GetPolyLinePointToConnect(polylinePram7, idrawObject_0);
                                    unitPoint_1 = GetCurvePointToConnect(curveParam5, unitPoint_2);
                                    break;
                                }
                        }
                        break;
                    }
                case CommonEnums.eShape.Line:
                    unitPoint_1 = smethod_0(idrawObject_0);
                    switch (idrawObject_1.ObjectType)
                    {
                        case CommonEnums.eShape.Curve:
                            {
                                CurveParameter curveParam4 = idrawObject_1.ShapeParam as CurveParameter;
                                unitPoint_2 = GetCurvePointToConnect(curveParam4, unitPoint_1);
                                break;
                            }
                        case CommonEnums.eShape.Circle:
                            {
                                CircleParameter circleParam2 = idrawObject_1.ShapeParam as CircleParameter;
                                unitPoint_2 = GetCirclePointToConnect(circleParam2, unitPoint_1);
                                break;
                            }
                        case CommonEnums.eShape.Arc:
                            {
                                ArcParameter arcParam5 = idrawObject_1.ShapeParam as ArcParameter;
                                unitPoint_2 = GetArcPointToConnect(arcParam5, unitPoint_1);
                                break;
                            }
                        default:
                            {
                                LineTool lineTool_ = (LineTool)idrawObject_0;
                                LineTool lineTool_2 = (LineTool)idrawObject_1;
                                if (method_18(lineTool_, lineTool_2, out UnitPoint unitPoint_3, out UnitPoint unitPoint_4))
                                {
                                    unitPoint_1 = unitPoint_3;
                                    unitPoint_2 = unitPoint_4;
                                    break;
                                }
                                LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
                                double lineAngleR = LineHelper.LineAngleR(lineParameter.StartPoint, lineParameter.EndPoint, 0.0) + Math.PI / 2.0;
                                unitPoint_2 = GetLinePointToConnect(idrawObject_1.ShapeParam as LineParameter, unitPoint_1, lineAngleR);
                                double double_ = LineHelper.LineAngle(unitPoint_1, unitPoint_2) % 180.0;
                                double double_2 = ConversionHelper.RadiansToDegrees(lineAngleR) % 180.0;
                                if (!double_.EqualsInPrecision4(double_2))
                                {
                                    UnitPoint unitPoint = smethod_0(idrawObject_1);
                                    LineParameter lineParameter2 = idrawObject_1.ShapeParam as LineParameter;
                                    double lineAngleR2 = LineHelper.LineAngleR(lineParameter2.StartPoint, lineParameter2.EndPoint, 0.0) + Math.PI / 2.0;
                                    UnitPoint linePointToConnect = GetLinePointToConnect(lineParameter, unitPoint, lineAngleR2);
                                    double double_3 = LineHelper.LineAngle(linePointToConnect, unitPoint) % 180.0;
                                    double double_4 = ConversionHelper.RadiansToDegrees(lineAngleR2) % 180.0;
                                    if (double_3.EqualsInPrecision4(double_4))
                                    {
                                        unitPoint_1 = linePointToConnect;
                                        unitPoint_2 = unitPoint;
                                    }
                                }
                                break;
                            }
                        case CommonEnums.eShape.Ellipse:
                            {
                                EllipseParameter ellipseParam4 = idrawObject_1.ShapeParam as EllipseParameter;
                                unitPoint_2 = GetEllipsePointToConnect(ellipseParam4, unitPoint_1);
                                break;
                            }
                        case CommonEnums.eShape.PolyLine:
                            {
                                PolyLineParameter polylinePram6 = idrawObject_1.ShapeParam as PolyLineParameter;
                                unitPoint_2 = GetPolyLinePointToConnect(polylinePram6, unitPoint_1);
                                break;
                            }
                    }
                    break;
                case CommonEnums.eShape.Circle:
                    {
                        CircleParameter circleParameter3 = idrawObject_0.ShapeParam as CircleParameter;
                        switch (idrawObject_1.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    CurveParameter curveParam3 = idrawObject_1.ShapeParam as CurveParameter;
                                    unitPoint_2 = GetCurvePointToConnect(curveParam3, circleParameter3.CenterPoint);
                                    unitPoint_1 = GetCirclePointToConnect(circleParameter3, unitPoint_2);
                                    break;
                                }
                            case CommonEnums.eShape.Circle:
                                {
                                    CircleParameter circleParameter4 = idrawObject_1.ShapeParam as CircleParameter;
                                    unitPoint_1 = GetCirclePointToConnect(circleParameter3, circleParameter4.CenterPoint);
                                    unitPoint_2 = GetCirclePointToConnect(circleParameter4, circleParameter3.CenterPoint);
                                    break;
                                }
                            case CommonEnums.eShape.Arc:
                                {
                                    ArcParameter arcParam4 = idrawObject_1.ShapeParam as ArcParameter;
                                    unitPoint_2 = GetArcPointToConnect(arcParam4, circleParameter3.CenterPoint);
                                    unitPoint_1 = GetCirclePointToConnect(circleParameter3, unitPoint_2);
                                    break;
                                }
                            default:
                                unitPoint_2 = smethod_0(idrawObject_1);
                                unitPoint_1 = GetCirclePointToConnect(circleParameter3, unitPoint_2);
                                break;
                            case CommonEnums.eShape.Ellipse:
                                {
                                    EllipseParameter ellipseParam3 = idrawObject_1.ShapeParam as EllipseParameter;
                                    unitPoint_2 = GetEllipsePointToConnect(ellipseParam3, circleParameter3.CenterPoint);
                                    unitPoint_1 = GetCirclePointToConnect(circleParameter3, unitPoint_2);
                                    break;
                                }
                            case CommonEnums.eShape.PolyLine:
                                {
                                    PolyLineParameter polylinePram5 = idrawObject_1.ShapeParam as PolyLineParameter;
                                    unitPoint_2 = GetPolyLinePointToConnect(polylinePram5, idrawObject_0);
                                    unitPoint_1 = GetCirclePointToConnect(circleParameter3, unitPoint_2);
                                    break;
                                }
                        }
                        break;
                    }
                case CommonEnums.eShape.Arc:
                    {
                        ArcParameter arcParam3 = idrawObject_0.ShapeParam as ArcParameter;
                        switch (idrawObject_1.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    CurveParameter curveParameter = idrawObject_1.ShapeParam as CurveParameter;
                                    unitPoint_1 = GetArcPointToConnect(arcParam3, curveParameter.CenterPoint);
                                    unitPoint_2 = GetCurvePointToConnect(curveParameter, unitPoint_1);
                                    break;
                                }
                            case CommonEnums.eShape.Circle:
                                {
                                    CircleParameter circleParameter2 = idrawObject_1.ShapeParam as CircleParameter;
                                    unitPoint_1 = GetArcPointToConnect(arcParam3, circleParameter2.CenterPoint);
                                    unitPoint_2 = GetCirclePointToConnect(circleParameter2, unitPoint_1);
                                    break;
                                }
                            case CommonEnums.eShape.Arc:
                                {
                                    ArcParameter arcParameter = idrawObject_1.ShapeParam as ArcParameter;
                                    unitPoint_1 = GetArcPointToConnect(arcParam3, arcParameter.CenterPoint);
                                    unitPoint_2 = GetArcPointToConnect(arcParameter, unitPoint_1);
                                    break;
                                }
                            default:
                                unitPoint_2 = smethod_0(idrawObject_1);
                                unitPoint_1 = GetArcPointToConnect(arcParam3, unitPoint_2);
                                break;
                            case CommonEnums.eShape.Ellipse:
                                {
                                    EllipseParameter ellipseParameter2 = idrawObject_1.ShapeParam as EllipseParameter;
                                    unitPoint_1 = GetArcPointToConnect(arcParam3, ellipseParameter2.CenterPoint);
                                    unitPoint_2 = GetEllipsePointToConnect(ellipseParameter2, unitPoint_1);
                                    break;
                                }
                            case CommonEnums.eShape.PolyLine:
                                {
                                    PolyLineParameter polylinePram4 = idrawObject_1.ShapeParam as PolyLineParameter;
                                    unitPoint_2 = GetPolyLinePointToConnect(polylinePram4, idrawObject_0);
                                    unitPoint_1 = GetArcPointToConnect(arcParam3, unitPoint_2);
                                    break;
                                }
                        }
                        break;
                    }
                default:
                    unitPoint_1 = UnitPoint.Null;
                    unitPoint_2 = UnitPoint.Null;
                    break;
                case CommonEnums.eShape.Ellipse:
                    {
                        EllipseParameter ellipseParameter = idrawObject_0.ShapeParam as EllipseParameter;
                        switch (idrawObject_1.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    CurveParameter curveParam2 = idrawObject_1.ShapeParam as CurveParameter;
                                    unitPoint_2 = GetCurvePointToConnect(curveParam2, ellipseParameter.CenterPoint);
                                    unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, unitPoint_2);
                                    break;
                                }
                            case CommonEnums.eShape.Circle:
                                {
                                    CircleParameter circleParameter = idrawObject_1.ShapeParam as CircleParameter;
                                    unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, circleParameter.CenterPoint);
                                    unitPoint_2 = GetCirclePointToConnect(circleParameter, ellipseParameter.CenterPoint);
                                    break;
                                }
                            case CommonEnums.eShape.Arc:
                                {
                                    ArcParameter arcParam2 = idrawObject_1.ShapeParam as ArcParameter;
                                    unitPoint_2 = GetArcPointToConnect(arcParam2, ellipseParameter.CenterPoint);
                                    unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, unitPoint_2);
                                    break;
                                }
                            default:
                                unitPoint_2 = smethod_0(idrawObject_1);
                                unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, unitPoint_2);
                                break;
                            case CommonEnums.eShape.Ellipse:
                                {
                                    EllipseParameter ellipseParam2 = idrawObject_1.ShapeParam as EllipseParameter;
                                    unitPoint_2 = GetEllipsePointToConnect(ellipseParam2, ellipseParameter.CenterPoint);
                                    unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, unitPoint_2);
                                    break;
                                }
                            case CommonEnums.eShape.PolyLine:
                                {
                                    PolyLineParameter polylinePram3 = idrawObject_1.ShapeParam as PolyLineParameter;
                                    unitPoint_2 = GetPolyLinePointToConnect(polylinePram3, idrawObject_0);
                                    unitPoint_1 = GetEllipsePointToConnect(ellipseParameter, unitPoint_2);
                                    break;
                                }
                        }
                        break;
                    }
                case CommonEnums.eShape.PolyLine:
                    {
                        PolyLineParameter polylinePram = idrawObject_0.ShapeParam as PolyLineParameter;
                        unitPoint_1 = GetPolyLinePointToConnect(polylinePram, idrawObject_1);
                        switch (idrawObject_1.ObjectType)
                        {
                            case CommonEnums.eShape.Curve:
                                {
                                    CurveParameter curveParam = idrawObject_1.ShapeParam as CurveParameter;
                                    unitPoint_2 = GetCurvePointToConnect(curveParam, unitPoint_1);
                                    break;
                                }
                            case CommonEnums.eShape.Circle:
                                {
                                    CircleParameter circleParam = idrawObject_1.ShapeParam as CircleParameter;
                                    unitPoint_2 = GetCirclePointToConnect(circleParam, unitPoint_1);
                                    break;
                                }
                            case CommonEnums.eShape.Arc:
                                {
                                    ArcParameter arcParam = idrawObject_1.ShapeParam as ArcParameter;
                                    unitPoint_2 = GetArcPointToConnect(arcParam, unitPoint_1);
                                    break;
                                }
                            default:
                                unitPoint_2 = smethod_0(idrawObject_1);
                                unitPoint_1 = GetPolyLinePointToConnect(polylinePram, unitPoint_2);
                                break;
                            case CommonEnums.eShape.Ellipse:
                                {
                                    EllipseParameter ellipseParam = idrawObject_1.ShapeParam as EllipseParameter;
                                    unitPoint_2 = GetEllipsePointToConnect(ellipseParam, unitPoint_1);
                                    break;
                                }
                            case CommonEnums.eShape.PolyLine:
                                {
                                    PolyLineParameter polylinePram2 = idrawObject_1.ShapeParam as PolyLineParameter;
                                    unitPoint_2 = GetPolyLinePointToConnect(polylinePram2, unitPoint_1);
                                    break;
                                }
                        }
                        break;
                    }
            }
        }

        private bool method_18(LineTool lineTool_1, LineTool lineTool_2, out UnitPoint unitPoint_1, out UnitPoint unitPoint_2)
        {
            UnitPoint unitPoint = method_20(lineTool_1, lineTool_2, bool_3: true);
            if (!unitPoint.IsNullOrEmpty())
            {
                unitPoint_1 = lineTool_1.LineParam.StartPoint;
                unitPoint_2 = unitPoint;
                return true;
            }
            unitPoint = method_20(lineTool_1, lineTool_2, bool_3: false);
            if (!unitPoint.IsNullOrEmpty())
            {
                unitPoint_1 = lineTool_1.LineParam.EndPoint;
                unitPoint_2 = unitPoint;
                return true;
            }
            unitPoint = method_20(lineTool_2, lineTool_1, bool_3: true);
            if (!unitPoint.IsNullOrEmpty())
            {
                unitPoint_1 = unitPoint;
                unitPoint_2 = lineTool_2.LineParam.StartPoint;
                return true;
            }
            unitPoint = method_20(lineTool_2, lineTool_1, bool_3: false);
            if (!unitPoint.IsNullOrEmpty())
            {
                unitPoint_1 = unitPoint;
                unitPoint_2 = lineTool_2.LineParam.EndPoint;
                return true;
            }
            double double_ = LineHelper.LineAngle(lineTool_1.LineParam.StartPoint, lineTool_2.LineParam.StartPoint);
            if (method_19(lineTool_1.LineParam.Angle, lineTool_2.LineParam.Angle) && method_19(lineTool_1.LineParam.Angle, double_))
            {
                unitPoint_1 = lineTool_1.LineParam.StartPoint;
                unitPoint_2 = lineTool_2.LineParam.StartPoint;
                double num = PointHelper.Distance(unitPoint_1, unitPoint_2);
                double num2 = PointHelper.Distance(lineTool_1.LineParam.StartPoint, lineTool_2.LineParam.EndPoint);
                if (num2 < num)
                {
                    unitPoint_1 = lineTool_1.LineParam.StartPoint;
                    unitPoint_2 = lineTool_2.LineParam.EndPoint;
                    num = num2;
                }
                num2 = PointHelper.Distance(lineTool_1.LineParam.EndPoint, lineTool_2.LineParam.StartPoint);
                if (num2 < num)
                {
                    unitPoint_1 = lineTool_1.LineParam.EndPoint;
                    unitPoint_2 = lineTool_2.LineParam.StartPoint;
                    num = num2;
                }
                num2 = PointHelper.Distance(lineTool_1.LineParam.EndPoint, lineTool_2.LineParam.EndPoint);
                if (num2 < num)
                {
                    unitPoint_1 = lineTool_1.LineParam.EndPoint;
                    unitPoint_2 = lineTool_2.LineParam.EndPoint;
                }
                return true;
            }
            unitPoint_1 = UnitPoint.Empty;
            unitPoint_2 = UnitPoint.Empty;
            return false;
        }

        private bool method_19(double double_1, double double_2)
        {
            return (double_1 % 180.0).EqualsInPrecision(double_2 % 180.0, 0.1);
        }

        private UnitPoint method_20(LineTool lineTool_1, LineTool lineTool_2, bool bool_3)
        {
            double num = ConversionHelper.DegressToRadians(lineTool_1.LineParam.Angle + 90.0);
            double double_ = 1.0;
            UnitPoint p = bool_3 ? lineTool_1.LineParam.StartPoint : lineTool_1.LineParam.EndPoint;
            UnitPoint p2 = HitUtil.LineEndpointFloating(p, num, double_, bool_0: false);
            LineTool line = LineTool.GetLine(new LineParameter(p, p2));
            return LineHelper.FindApparentIntersectPoint(line, lineTool_2, bool_0: true, bool_1: false);
        }

        private static UnitPoint smethod_0(IDrawObject idrawObject_0)
        {
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Line:
                    {
                        LineParameter lineParameter = idrawObject_0.ShapeParam as LineParameter;
                        return new UnitPoint(LineHelper.LineMidpointWhole(lineParameter.StartPoint, lineParameter.EndPoint));
                    }
                default:
                    return UnitPoint.Null;
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Curve:
                    {
                        if (idrawObject_0 is CurveTool)
                        {
                            CurveParameter curveParameter = idrawObject_0.ShapeParam as CurveParameter;
                            return curveParameter.ArcCenter;
                        }
                        ArcParameter arcParameter = idrawObject_0.ShapeParam as ArcParameter;
                        return arcParameter.ArcCenter;
                    }
            }
        }

        private static UnitPoint GetCirclePointToConnect(CircleParameter circleParam, UnitPoint referancePoint)
        {
            double double_ = LineHelper.LineAngleR(circleParam.CenterPoint, referancePoint, 0.0);
            return CircleHelper.PointOnCircle(circleParam.CenterPoint, circleParam.Radius, double_);
        }

        private static UnitPoint GetEllipsePointToConnect(EllipseParameter ellipseParam, UnitPoint referancePoint)
        {
            double angleR = LineHelper.LineAngleR(ellipseParam.CenterPoint, referancePoint, 0.0);
            return EllipseHelper.GetPointOnEllipseUsingLinearEqn(ellipseParam, angleR);
        }

        private static UnitPoint GetArcPointToConnect(ArcParameter arcParam, UnitPoint referancePoint)
        {
            double angle = LineHelper.LineAngle(arcParam.CenterPoint, referancePoint);
            if (arcParam.IsAngleOnArc(angle, 0.1))
            {
                double double_ = ConversionHelper.DegressToRadians(angle);
                return CircleHelper.PointOnCircle(arcParam.CenterPoint, arcParam.Radius, double_);
            }
            return arcParam.ArcCenter;
        }

        private static UnitPoint GetCurvePointToConnect(CurveParameter curveParam, UnitPoint referancePoint)
        {
            double angle = LineHelper.LineAngle(curveParam.CenterPoint, referancePoint);
            if (curveParam.IsAngleOnCurve(angle, 0.1))
            {
                double double_ = ConversionHelper.DegressToRadians(angle);
                return CircleHelper.PointOnCircle(curveParam.CenterPoint, curveParam.Radius, double_);
            }
            return curveParam.ArcCenter;
        }

        private UnitPoint GetLinePointToConnect(LineParameter lineParam, UnitPoint referancePoint, double lineAngleR)
        {
            double sheetWidth = CurrentCanvas.ConfigurationSettings.SheetWidth;
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(referancePoint, lineAngleR, sheetWidth, bool_0: false);
            UnitPoint unitPoint_ = HitUtil.LineEndpointFloating(referancePoint, lineAngleR, 0.0 - sheetWidth, bool_0: false);
            UnitPoint result = LineHelper.LinesIntersectPoint(unitPoint, unitPoint_, lineParam.StartPoint, lineParam.EndPoint);
            if (result.IsEmpty)
            {
                return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
            }
            return result;
        }

        private UnitPoint GetPolyLinePointToConnect(PolyLineParameter polylinePram, UnitPoint referancePoint)
        {
            return polylinePram.PolylinePoints.OrderBy((UnitPoint unitPoint_1) => PointHelper.Distance(unitPoint_1, referancePoint)).First();
        }

        private UnitPoint GetPolyLinePointToConnect(PolyLineParameter polylinePram, IDrawObject object2)
        {
            List<UnitPoint> list = object2.GetPolylinePoints(isAllPoints: false).ToList();
            List<UnitPoint> polylinePoints = polylinePram.PolylinePoints;
            UnitPoint result = polylinePoints[0];
            double num = PointHelper.Distance(result, list[0]);
            for (int i = 0; i < polylinePoints.Count; i++)
            {
                UnitPoint unitPoint = polylinePoints[i];
                for (int j = 0; j < list.Count; j++)
                {
                    double num2 = PointHelper.Distance(unitPoint, list[j]);
                    if (num2 < num)
                    {
                        num = num2;
                        result = unitPoint;
                    }
                }
            }
            return result;
        }
    }
}
