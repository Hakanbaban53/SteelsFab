using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Canvases;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoRemoveMarkingOption : IUndoRedoBase
    {
        [CompilerGenerated]
        private sealed class Class1448
        {
            private sealed class Class1449
            {
                public Class1448 class1448_0;

                public MappedData mappedData_0;

                public void method_0(CloseShapeTool closeShapeTool_0)
                {
                    if (closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.RemoveAll(mappedData_0.MarkedCloseShape.Equals) > 0)
                    {
                        CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool_0);
                    }
                }

                public bool method_1(CloseShapeTool closeShapeTool_0)
                {
                    return mappedData_0.MarkedCloseShape.Equals(closeShapeTool_0);
                }
            }

            public string string_0;

            public CAMShapeTool camshapeTool_0;

            public bool method_0(CAMShapeTool camshapeTool_1)
            {
                return camshapeTool_1.UniqueID.Equals(string_0, StringComparison.Ordinal);
            }

            public void method_1(MappedData mappedData_0)
            {
                _ = camshapeTool_0.CAMShapeParam.MarkingShapes.Remove(mappedData_0.MarkedCloseShape);
            }

        }

        [CompilerGenerated]
        private sealed class Class1451
        {
            private sealed class Class1452
            {
                public Class1451 class1451_0;

                public MappedData mappedData_0;

                public void method_0(CloseShapeTool closeShapeTool_0)
                {
                    if (closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.RemoveAll(mappedData_0.MarkedCloseShape.Equals) > 0)
                    {
                        CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool_0);
                    }
                }

                public bool method_1(CloseShapeTool closeShapeTool_0)
                {
                    return mappedData_0.MarkedCloseShape.Equals(closeShapeTool_0);
                }
            }

            public string string_0;

            public CAMShapeTool camshapeTool_0;

            public bool method_0(CAMShapeTool camshapeTool_1)
            {
                return camshapeTool_1.UniqueID.Equals(string_0, StringComparison.Ordinal);
            }

            public void method_1(MappedData mappedData_0)
            {
                _ = camshapeTool_0.CAMShapeParam.OpenShapes.Remove(mappedData_0.MarkedCloseShape);
            }

        }

        [CompilerGenerated]
        private sealed class Class1457
        {
            public string string_0;

            public bool method_0(CAMShapeTool camshapeTool_0)
            {
                return camshapeTool_0.UniqueID.Equals(string_0, StringComparison.Ordinal);
            }
        }

        [CompilerGenerated]
        private sealed class Class1458
        {
            private sealed class Class1459
            {
                public Class1458 class1458_0;

                public Class1457 class1457_0;

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(CloseShapeTool closeShapeTool_1)
                {
                    return closeShapeTool_1.Id.Equals(closeShapeTool_0.Id, StringComparison.Ordinal);
                }
            }

            private sealed class Class1460
            {
                public Class1458 class1458_0;

                public Class1457 class1457_0;

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(CloseShapeTool closeShapeTool_1)
                {
                    return closeShapeTool_1.Id.Equals(closeShapeTool_0.Id, StringComparison.Ordinal);
                }
            }

            public Class1457 class1457_0;

            public MappedData mappedData_0;

            public bool method_0(CloseShapeTool closeShapeTool_0)
            {
                Class1457 class1457_0 = this.class1457_0;
                return mappedData_0.CrossMarkedCloseShape.Any(closeShapeTool => closeShapeTool.Id.Equals(closeShapeTool_0.Id, StringComparison.Ordinal));
            }

            public void method_1(CloseShapeTool closeShapeTool_0)
            {
                if (closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.RemoveAll(closeShapeTool =>
                {
                    Class1457 class1457_0 = this.class1457_0;
                    return mappedData_0.CrossMarkedCloseShape.Any(closeShapeTool2 => closeShapeTool2.Id.Equals(closeShapeTool.Id, StringComparison.Ordinal));
                }) > 0)
                {
                    CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool_0);
                }
            }
        }

        [ProtoMember(4)]
        public Dictionary<string, List<MappedData>> CamShapeAndMarkedShapesMapping;

        [ProtoMember(1)]
        public MarkingOptions MarkingOptionType { get; set; }

        [ProtoMember(2)]
        public Dictionary<string, List<CloseShapeTool>> CamShapeAndMakedShapes { get; set; }

        [ProtoMember(3)]
        public Dictionary<string, List<IDrawObject>> DrawObjectsWithParentShapes { get; set; }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions0, Dictionary<string, List<CloseShapeTool>> dictionary0)
        {
            MarkingOptionType = markingOptions0;
            CamShapeAndMakedShapes = dictionary0;
        }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions0, Dictionary<string, List<IDrawObject>> dictionary0)
        {
            MarkingOptionType = markingOptions0;
            DrawObjectsWithParentShapes = dictionary0;
        }

        public UndoRedoRemoveMarkingOption(MarkingOptions markingOptions0, Dictionary<string, List<MappedData>> dictionary0)
        {
            MarkingOptionType = markingOptions0;
            CamShapeAndMarkedShapesMapping = dictionary0;
        }

        public bool DoUndo(ICanvas canvas)
        {
            try
            {
                switch (MarkingOptionType)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.eApplicationMode.CAM and not CommonEnums.eApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape in DrawObjectsWithParentShapes)
                                {
                                    if (drawObjectsWithParentShape.Value != null)
                                    {
                                        canvas.DataModel.AddObjects(drawObjectsWithParentShape.Value);
                                    }
                                }
                                break;
                            }
                            CamCanvas wPFCamCanvas3 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item in CamShapeAndMarkedShapesMapping)
                            {
                                string string_2 = item.Key;
                                CAMShapeTool cAMShapeTool3 = wPFCamCanvas3.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault(camshapeTool_0 => camshapeTool_0.UniqueID.Equals(string_2, StringComparison.Ordinal));
                                if (cAMShapeTool3 == null)
                                {
                                    continue;
                                }
                                List<MappedData> value3 = item.Value;
                                List<CloseShapeTool> collection2 = [.. value3.Select(mappedData => mappedData.MarkedCloseShape)];
                                cAMShapeTool3.CAMShapeParam.MarkingShapes.AddRange(collection2);
                                foreach (MappedData item2 in item.Value)
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject in cAMShapeTool3.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (closedShapeInnerObject.Id.Equals(item2.ParentCloseShapeId, StringComparison.Ordinal))
                                        {
                                            closedShapeInnerObject.CloseShapeParam.MarkingMappingShapes.Add(item2.MarkedCloseShape);
                                            _ = CutEdgeNotCutEdgeHelper.smethod_10(closedShapeInnerObject);
                                            break;
                                        }
                                    }
                                }
                                cAMShapeTool3.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.PierceDrillingPoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.eApplicationMode.CAM and not CommonEnums.eApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape2 in DrawObjectsWithParentShapes)
                                {
                                    if (drawObjectsWithParentShape2.Value != null)
                                    {
                                        canvas.DataModel.AddObjects(drawObjectsWithParentShape2.Value);
                                    }
                                }
                                break;
                            }
                            CamCanvas wPFCamCanvas2 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item3 in CamShapeAndMarkedShapesMapping)
                            {
                                string string_1 = item3.Key;
                                CAMShapeTool cAMShapeTool2 = wPFCamCanvas2.GetCamShapes().FirstOrDefault(camshapeTool_0 => camshapeTool_0.UniqueID.Equals(string_1, StringComparison.Ordinal));
                                if (cAMShapeTool2 == null)
                                {
                                    continue;
                                }
                                List<MappedData> value2 = item3.Value;
                                List<CloseShapeTool> collection = [.. value2.Select(mappedData => mappedData.MarkedCloseShape)];
                                cAMShapeTool2.CAMShapeParam.OpenShapes.AddRange(collection);
                                foreach (MappedData item4 in item3.Value)
                                {
                                    foreach (CloseShapeTool closedShapeInnerObject2 in cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (closedShapeInnerObject2.Id.Equals(item4.ParentCloseShapeId, StringComparison.Ordinal))
                                        {
                                            closedShapeInnerObject2.CloseShapeParam.MarkingMappingShapes.Add(item4.MarkedCloseShape);
                                            _ = CutEdgeNotCutEdgeHelper.smethod_10(closedShapeInnerObject2);
                                            break;
                                        }
                                    }
                                }
                                cAMShapeTool2.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCirclePoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.eApplicationMode.CAM and not CommonEnums.eApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape3 in DrawObjectsWithParentShapes)
                                {
                                    if (drawObjectsWithParentShape3.Value == null)
                                    {
                                        continue;
                                    }
                                    foreach (IDrawObject item5 in drawObjectsWithParentShape3.Value)
                                    {
                                        item5.SetOperationMode(CommonEnums.eOperationMode.Marking);
                                    }
                                }
                                break;
                            }
                            CamCanvas wPFCamCanvas4 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item6 in CamShapeAndMarkedShapesMapping)
                            {
                                string string_3 = item6.Key;
                                CAMShapeTool cAMShapeTool4 = wPFCamCanvas4.GetCamShapes().FirstOrDefault(camshapeTool_0 => camshapeTool_0.UniqueID.Equals(string_3, StringComparison.Ordinal));
                                if (cAMShapeTool4 == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator enumerator16 = item6.Value.GetEnumerator())
                                {
                                    while (enumerator16.MoveNext())
                                    {
                                        Func<CloseShapeTool, bool> func = null;
                                        MappedData mappedData_0 = enumerator16.Current;
                                        List<CloseShapeTool> closedShapeInnerObjects = cAMShapeTool4.CAMShapeParam.ClosedShapeInnerObjects;
                                        func = closeShapeTool => closeShapeTool.Id.Equals(mappedData_0.ParentCloseShapeId, StringComparison.Ordinal);
                                        CloseShapeTool closeShapeTool_0 = closedShapeInnerObjects.FirstOrDefault(func);
                                        if (closeShapeTool_0 != null)
                                        {
                                            closeShapeTool_0.SetOperationMode(CommonEnums.eOperationMode.Marking);
                                            closeShapeTool_0.IsMarkingCommandApplied = true;
                                            closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
                                            {
                                                idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.Marking);
                                                idrawObject_0.IsMarkingCommandApplied = closeShapeTool_0.IsMarkingCommandApplied;
                                            });
                                            _ = cAMShapeTool4.CAMShapeParam.ClosedShapeInnerObjects.Remove(closeShapeTool_0);
                                            cAMShapeTool4.CAMShapeParam.MarkingShapes.Add(closeShapeTool_0);
                                        }
                                    }
                                }
                                cAMShapeTool4.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCenterCross:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.eApplicationMode.CAM and not CommonEnums.eApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape4 in DrawObjectsWithParentShapes)
                                {
                                    if (drawObjectsWithParentShape4.Value != null)
                                    {
                                        canvas.DataModel.AddObjects(drawObjectsWithParentShape4.Value);
                                    }
                                }
                                break;
                            }
                            CamCanvas wPFCamCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item7 in CamShapeAndMarkedShapesMapping)
                            {
                                string string_0 = item7.Key;
                                List<MappedData> value = item7.Value;
                                CAMShapeTool cAMShapeTool = wPFCamCanvas.GetCamShapes().FirstOrDefault(camshapeTool_0 => camshapeTool_0.UniqueID.Equals(string_0, StringComparison.Ordinal));
                                if (cAMShapeTool == null)
                                {
                                    continue;
                                }
                                foreach (MappedData item8 in value)
                                {
                                    cAMShapeTool.CAMShapeParam.MarkingShapes.AddRange(item8.CrossMarkedCloseShape);
                                    foreach (CloseShapeTool closedShapeInnerObject3 in cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
                                    {
                                        if (closedShapeInnerObject3.Id.Equals(item8.ParentCloseShapeId, StringComparison.Ordinal))
                                        {
                                            closedShapeInnerObject3.CloseShapeParam.MarkingMappingShapes.AddRange(item8.CrossMarkedCloseShape);
                                            _ = CutEdgeNotCutEdgeHelper.smethod_10(closedShapeInnerObject3);
                                            break;
                                        }
                                    }
                                }
                                cAMShapeTool.SetDirtyFlagOn();
                            }
                            break;
                        }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

        public bool DoRedo(ICanvas canvas)
        {
            try
            {
                switch (MarkingOptionType)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.eApplicationMode.CAM and not CommonEnums.eApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape in DrawObjectsWithParentShapes)
                                {
                                    if (drawObjectsWithParentShape.Value == null)
                                    {
                                        continue;
                                    }
                                    using List<IDrawObject>.Enumerator enumerator9 = drawObjectsWithParentShape.Value.GetEnumerator();
                                    while (enumerator9.MoveNext())
                                    {
                                        Predicate<IDrawObject> predicate4 = null;
                                        IDrawObject idrawObject_2 = enumerator9.Current;
                                        List<IDrawObject> activeDrawingObjects3 = canvas.DataModel.ActiveDrawingObjects;
                                        predicate4 = drawObject => drawObject.Id.Equals(idrawObject_2.Id, StringComparison.Ordinal);
                                        int index3 = activeDrawingObjects3.FindIndex(predicate4);
                                        if (!index3.Equals(-1))
                                        {
                                            canvas.DataModel.RemoveAtSilently(index3);
                                        }
                                    }
                                }
                                break;
                            }
                            CamCanvas wPFCamCanvas3 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item in CamShapeAndMarkedShapesMapping)
                            {
                                string string_2 = item.Key;
                                CAMShapeTool camshapeTool_1 = wPFCamCanvas3.GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_2, StringComparison.Ordinal));
                                if (camshapeTool_1 == null)
                                {
                                    continue;
                                }
                                List<MappedData> value3 = item.Value;
                                if (value3 == null)
                                {
                                    continue;
                                }
                                value3.ForEach(mappedData =>
                                {
                                    _ = camshapeTool_1.CAMShapeParam.MarkingShapes.Remove(mappedData.MarkedCloseShape);
                                });
                                value3.ForEach(mappedData =>
                                {
                                    camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                    {
                                        if (closeShapeTool.CloseShapeParam.MarkingMappingShapes.RemoveAll(obj => mappedData.MarkedCloseShape.Equals(obj)) > 0)
                                        {
                                            CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                        }
                                    });
                                });
                                camshapeTool_1.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.PierceDrillingPoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.eApplicationMode.CAM and not CommonEnums.eApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape2 in DrawObjectsWithParentShapes)
                                {
                                    if (drawObjectsWithParentShape2.Value == null)
                                    {
                                        continue;
                                    }
                                    using List<IDrawObject>.Enumerator enumerator6 = drawObjectsWithParentShape2.Value.GetEnumerator();
                                    while (enumerator6.MoveNext())
                                    {
                                        Predicate<IDrawObject> predicate3 = null;
                                        IDrawObject idrawObject_1 = enumerator6.Current;
                                        List<IDrawObject> activeDrawingObjects2 = canvas.DataModel.ActiveDrawingObjects;
                                        predicate3 = drawObject => drawObject.Id.Equals(idrawObject_1.Id, StringComparison.Ordinal);
                                        int index2 = activeDrawingObjects2.FindIndex(predicate3);
                                        if (!index2.Equals(-1))
                                        {
                                            canvas.DataModel.RemoveAtSilently(index2);
                                        }
                                    }
                                }
                                break;
                            }
                            CamCanvas wPFCamCanvas2 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item2 in CamShapeAndMarkedShapesMapping)
                            {
                                string string_1 = item2.Key;
                                CAMShapeTool camshapeTool_0 = wPFCamCanvas2.GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_1, StringComparison.Ordinal));
                                if (camshapeTool_0 == null)
                                {
                                    continue;
                                }
                                List<MappedData> value2 = item2.Value;
                                if (value2 == null)
                                {
                                    continue;
                                }
                                value2.ForEach(mappedData =>
                                {
                                    _ = camshapeTool_0.CAMShapeParam.OpenShapes.Remove(mappedData.MarkedCloseShape);
                                });
                                value2.ForEach(mappedData =>
                                {
                                    camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                    {
                                        if (closeShapeTool.CloseShapeParam.MarkingMappingShapes.RemoveAll(obj => mappedData.MarkedCloseShape.Equals(obj)) > 0)
                                        {
                                            CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                        }
                                    });
                                });
                                camshapeTool_0.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCirclePoint:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.eApplicationMode.CAM and not CommonEnums.eApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape3 in DrawObjectsWithParentShapes)
                                {
                                    if (drawObjectsWithParentShape3.Value == null)
                                    {
                                        continue;
                                    }
                                    foreach (IDrawObject item3 in drawObjectsWithParentShape3.Value)
                                    {
                                        item3.SetOperationMode(CommonEnums.eOperationMode.Cutting);
                                    }
                                }
                                break;
                            }
                            CamCanvas wPFCamCanvas4 = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item4 in CamShapeAndMarkedShapesMapping)
                            {
                                string string_3 = item4.Key;
                                CAMShapeTool cAMShapeTool2 = wPFCamCanvas4.GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_3, StringComparison.Ordinal));
                                if (cAMShapeTool2 == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator enumerator14 = item4.Value.GetEnumerator())
                                {
                                    while (enumerator14.MoveNext())
                                    {
                                        Func<CloseShapeTool, bool> func = null;
                                        MappedData mappedData_1 = enumerator14.Current;
                                        List<CloseShapeTool> markingShapes2 = cAMShapeTool2.CAMShapeParam.MarkingShapes;
                                        func = closeShapeTool => closeShapeTool.Id.Equals(mappedData_1.ParentCloseShapeId, StringComparison.Ordinal);
                                        CloseShapeTool closeShapeTool_0 = markingShapes2.FirstOrDefault(func);
                                        if (closeShapeTool_0 != null)
                                        {
                                            closeShapeTool_0.SetOperationMode(CommonEnums.eOperationMode.Cutting);
                                            closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
                                            {
                                                drawObject.SetOperationMode(CommonEnums.eOperationMode.Cutting);
                                            });
                                            closeShapeTool_0.IsMarkingCommandApplied = false;
                                            closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(drawObject =>
                                            {
                                                drawObject.SetOperationMode(CommonEnums.eOperationMode.Cutting);
                                                drawObject.IsMarkingCommandApplied = closeShapeTool_0.IsMarkingCommandApplied;
                                            });
                                            cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool_0);
                                            _ = cAMShapeTool2.CAMShapeParam.MarkingShapes.Remove(closeShapeTool_0);
                                        }
                                    }
                                }
                                cAMShapeTool2.SetDirtyFlagOn();
                            }
                            break;
                        }
                    case MarkingOptions.MarkCenterCross:
                        {
                            if (((CommonCanvas)canvas).CurrentApplicationMode is not CommonEnums.eApplicationMode.CAM and not CommonEnums.eApplicationMode.PipeCam)
                            {
                                foreach (KeyValuePair<string, List<IDrawObject>> drawObjectsWithParentShape4 in DrawObjectsWithParentShapes)
                                {
                                    if (drawObjectsWithParentShape4.Value == null)
                                    {
                                        continue;
                                    }
                                    using List<IDrawObject>.Enumerator enumerator2 = drawObjectsWithParentShape4.Value.GetEnumerator();
                                    while (enumerator2.MoveNext())
                                    {
                                        Predicate<IDrawObject> predicate = null;
                                        IDrawObject idrawObject_0 = enumerator2.Current;
                                        List<IDrawObject> activeDrawingObjects = canvas.DataModel.ActiveDrawingObjects;
                                        predicate = drawObject => drawObject.Id.Equals(idrawObject_0.Id, StringComparison.Ordinal);
                                        int index = activeDrawingObjects.FindIndex(predicate);
                                        canvas.DataModel.RemoveAtSilently(index);
                                    }
                                }
                                break;
                            }
                            CamCanvas wPFCamCanvas = canvas as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item5 in CamShapeAndMarkedShapesMapping)
                            {
                                string string_0 = item5.Key;
                                List<MappedData> value = item5.Value;
                                CAMShapeTool cAMShapeTool = wPFCamCanvas.GetCamShapes().FirstOrDefault(cAMShapeTool3 => cAMShapeTool3.UniqueID.Equals(string_0, StringComparison.Ordinal));
                                if (cAMShapeTool == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator enumerator4 = value.GetEnumerator())
                                {
                                    while (enumerator4.MoveNext())
                                    {
                                        Predicate<CloseShapeTool> predicate2 = null;
                                        MappedData mappedData_0 = enumerator4.Current;
                                        List<CloseShapeTool> markingShapes = cAMShapeTool.CAMShapeParam.MarkingShapes;
                                        predicate2 = closeShapeTool => mappedData_0.CrossMarkedCloseShape.Any(closeShapeTool2 => closeShapeTool2.Id.Equals(closeShapeTool.Id, StringComparison.Ordinal));
                                        _ = markingShapes.RemoveAll(predicate2);
                                        cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where(closeShapeTool => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach(closeShapeTool =>
                                        {
                                            if (closeShapeTool.CloseShapeParam.MarkingMappingShapes.RemoveAll(closeShapeTool2 => mappedData_0.CrossMarkedCloseShape.Any(closeShapeTool3 => closeShapeTool3.Id.Equals(closeShapeTool2.Id, StringComparison.Ordinal))) > 0)
                                            {
                                                CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                            }
                                        });
                                    }
                                }
                                cAMShapeTool.SetDirtyFlagOn();
                            }
                            break;
                        }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
                return false;
            }
            return true;
        }

    }
}
