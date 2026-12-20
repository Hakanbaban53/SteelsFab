using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.DrawingHelperForms.InputParamClasses;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command.CommandHelper
{
    public class MarkingCommandOptionHelper
    {
        [CompilerGenerated]
        private sealed class Class830
        {
            private sealed class Class831
            {
                public Class830 class830_0;

                public MappedData mappedData_0;

                public bool method_0(CloseShapeTool closeShapeTool_0)
                {
                    return closeShapeTool_0.Id.Equals(mappedData_0.MarkedCloseShape.Id);
                }
            }

            private sealed class Class832
            {
                public Class830 class830_0;

                public MappedData mappedData_0;

                public void method_0(CloseShapeTool closeShapeTool_0)
                {
                    if (closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.RemoveAll((CloseShapeTool obj) => mappedData_0.MarkedCloseShape.Equals(obj)) > 0)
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
                return camshapeTool_1.UniqueID.Equals(string_0);
            }

            public void method_1(MappedData mappedData_0)
            {
                camshapeTool_0.CAMShapeParam.MarkingShapes.RemoveAll((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id.Equals(mappedData_0.MarkedCloseShape.Id));
            }
        }

        [CompilerGenerated]
        private sealed class Class833
        {
            private sealed class Class834
            {
                public Class833 class833_0;

                public MappedData mappedData_0;

                public bool method_0(CloseShapeTool closeShapeTool_0)
                {
                    return closeShapeTool_0.Id.Equals(mappedData_0.MarkedCloseShape.Id);
                }
            }

            private sealed class Class835
            {
                public Class833 class833_0;

                public MappedData mappedData_0;

                public void method_0(CloseShapeTool closeShapeTool_0)
                {
                    if (closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.RemoveAll((CloseShapeTool obj) => mappedData_0.MarkedCloseShape.Equals(obj)) > 0)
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
                return camshapeTool_1.UniqueID.Equals(string_0);
            }

            public void method_1(MappedData mappedData_0)
            {
                camshapeTool_0.CAMShapeParam.OpenShapes.RemoveAll((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Id.Equals(mappedData_0.MarkedCloseShape.Id));
            }
        }

        [CompilerGenerated]
        private sealed class Class839
        {
            public string string_0;

            public List<MappedData> list_0;

            public bool method_0(CAMShapeTool camshapeTool_0)
            {
                return camshapeTool_0.UniqueID.Equals(string_0);
            }

            public void method_1(MappedData mappedData_0)
            {
                list_0.Add(new MappedData
                {
                    ParentCloseShapeId = mappedData_0.ParentCloseShapeId,
                    CrossMarkedCloseShape = new List<CloseShapeTool>(mappedData_0.CrossMarkedCloseShape)
                });
            }
        }

        [CompilerGenerated]
        private sealed class Class840
        {
            private sealed class Class841
            {
                public Class840 class840_0;

                public Class839 class839_0;

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(CloseShapeTool closeShapeTool_1)
                {
                    return closeShapeTool_1.Id.Equals(closeShapeTool_0.Id);
                }
            }

            private sealed class Class842
            {
                public Class840 class840_0;

                public Class839 class839_0;

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(CloseShapeTool closeShapeTool_1)
                {
                    return closeShapeTool_1.Id.Equals(closeShapeTool_0.Id);
                }
            }

            public Class839 class839_0;

            public MappedData mappedData_0;

            public bool method_0(CloseShapeTool closeShapeTool_0)
            {
                Class839 class839_0 = this.class839_0;
                return mappedData_0.CrossMarkedCloseShape.Any((CloseShapeTool closeShapeTool) => closeShapeTool.Id.Equals(closeShapeTool_0.Id));
            }

            public void method_1(CloseShapeTool closeShapeTool_0)
            {
                if (closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.RemoveAll((CloseShapeTool closeShapeTool) =>
                {
                    Class839 class839_0 = this.class839_0;
                    return mappedData_0.CrossMarkedCloseShape.Any((CloseShapeTool closeShapeTool2) => closeShapeTool2.Id.Equals(closeShapeTool.Id));
                }) > 0)
                {
                    CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool_0);
                }
            }
        }

        [CompilerGenerated]
        private sealed class Class848
        {
            private sealed class Class849
            {

                public List<string> list_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return list_0.Contains(idrawObject_0.Id);
                }
            }

            public List<IDrawObject> list_0;

            public List<IDrawObject> method_0(List<string> list_1)
            {
                return list_0.FindAll((IDrawObject idrawObject_0) => list_1.Contains(idrawObject_0.Id));
            }
        }

        [CompilerGenerated]
        private sealed class Class852
        {
            private sealed class Class853
            {
                public Class852 class852_0;

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return idrawObject_0.Id.Equals(closeShapeTool_0.Id);
                }
            }

            private sealed class Class854
            {
                public Class852 class852_0;

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return idrawObject_0.Id.Equals(closeShapeTool_0.Id);
                }
            }

            public string string_0;

            public List<IDrawObject> list_0;

            public bool method_0(CAMShapeTool camshapeTool_0)
            {
                return camshapeTool_0.UniqueID.Equals(string_0);
            }

            public bool method_1(CloseShapeTool closeShapeTool_0)
            {
                return list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(closeShapeTool_0.Id));
            }
        }

        [CompilerGenerated]
        private sealed class Class857
        {
            public MarkingOptions markingOptions_0;

            public bool method_0(UndoRedoAddMarkingOption undoRedoAddMarkingOption_0)
            {
                return undoRedoAddMarkingOption_0.MarkingOptionType == markingOptions_0;
            }
        }

        [CompilerGenerated]
        private sealed class Class858
        {
            public Class857 class857_0;

            public List<Tuple<string, List<IDrawObject>>> list_0;

            public void method_0(Tuple<string, List<CloseShapeTool>> tuple_0)
            {
                list_0.Add(new Tuple<string, List<IDrawObject>>(tuple_0.Item1, tuple_0.Item2.ConvertAll((Converter<CloseShapeTool, IDrawObject>)((CloseShapeTool closeShapeTool_0) => closeShapeTool_0))));
            }
        }

        [CompilerGenerated]
        private sealed class Class859
        {
            private sealed class Class860
            {
                public Class859 class859_0;

                public Class858 class858_0;

                public Class857 class857_0;

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return idrawObject_0.Id.Equals(closeShapeTool_0.Id);
                }
            }

            private sealed class Class861
            {
                public Class859 class859_0;

                public Class858 class858_0;

                public Class857 class857_0;

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return idrawObject_0.Id.Equals(closeShapeTool_0.Id);
                }
            }

            public Class858 class858_0;

            public Class857 class857_0;

            public string string_0;

            public List<IDrawObject> list_0;

            public bool method_0(CAMShapeTool camshapeTool_0)
            {
                return camshapeTool_0.UniqueID.Equals(string_0);
            }

            public bool method_1(CloseShapeTool closeShapeTool_0)
            {
                Class858 class858_0 = this.class858_0;
                Class857 class857_0 = this.class857_0;
                return list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(closeShapeTool_0.Id));
            }
        }

        [CompilerGenerated]
        private sealed class Class863
        {
            private sealed class Class864
            {
                public Class863 class863_0;

                public string string_0;

                public bool method_0(IDrawObject idrawObject_0)
                {
                    return idrawObject_0.Id.Equals(string_0);
                }
            }

            private sealed class Class865
            {
                public Class863 class863_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.Equals(idrawObject_0);
                }
            }

            public Tuple<string, List<IDrawObject>> tuple_0;

            public void method_0(IDrawObject idrawObject_0)
            {
                tuple_0.Item2.Remove(idrawObject_0);
            }

            public void method_1(string string_0)
            {
                tuple_0.Item2.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(string_0));
            }
        }

        public static void PerformRevertCam(ICanvas icanvas_0, MarkingOptions markingOptions_0, Dictionary<string, List<MappedData>> dictionary_0, bool bool_0)
        {
            if (bool_0)
            {
                return;
            }
            Dictionary<string, List<MappedData>> dictionary = new();
            try
            {
                switch (markingOptions_0)
                {
                    case MarkingOptions.MarkDrillingPoint:
                        {
                            CamCanvas wPFCamCanvas3 = icanvas_0 as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item in dictionary_0)
                            {
                                string string_2 = item.Key;
                                CAMShapeTool camshapeTool_1 = wPFCamCanvas3.GetCamShapes().FirstOrDefault((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.UniqueID.Equals(string_2));
                                if (camshapeTool_1 == null)
                                {
                                    continue;
                                }
                                List<MappedData> value2 = item.Value;
                                if (value2 == null)
                                {
                                    continue;
                                }
                                value2.ForEach((MappedData mappedData) =>
                                {
                                    camshapeTool_1.CAMShapeParam.MarkingShapes.RemoveAll((CloseShapeTool closeShapeTool) => closeShapeTool.Id.Equals(mappedData.MarkedCloseShape.Id));
                                });
                                value2.ForEach((MappedData mappedData) =>
                                {
                                    camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool) => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach((CloseShapeTool closeShapeTool) =>
                                    {
                                        if (closeShapeTool.CloseShapeParam.MarkingMappingShapes.RemoveAll((CloseShapeTool obj) => mappedData.MarkedCloseShape.Equals(obj)) > 0)
                                        {
                                            CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                        }
                                    });
                                });
                                dictionary.Add(string_2, value2);
                                camshapeTool_1.SetDirtyFlagOn();
                            }
                            if (dictionary.Any())
                            {
                                icanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.MarkDrillingPoint, dictionary));
                            }
                            break;
                        }
                    case MarkingOptions.PierceDrillingPoint:
                        {
                            CamCanvas wPFCamCanvas2 = icanvas_0 as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item2 in dictionary_0)
                            {
                                string string_1 = item2.Key;
                                CAMShapeTool camshapeTool_0 = wPFCamCanvas2.GetCamShapes().FirstOrDefault((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.UniqueID.Equals(string_1));
                                if (camshapeTool_0 == null)
                                {
                                    continue;
                                }
                                List<MappedData> value = item2.Value;
                                if (value == null)
                                {
                                    continue;
                                }
                                value.ForEach((MappedData mappedData) =>
                                {
                                    camshapeTool_0.CAMShapeParam.OpenShapes.RemoveAll((CloseShapeTool closeShapeTool) => closeShapeTool.Id.Equals(mappedData.MarkedCloseShape.Id));
                                });
                                value.ForEach((MappedData mappedData) =>
                                {
                                    camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool) => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach((CloseShapeTool closeShapeTool) =>
                                    {
                                        if (closeShapeTool.CloseShapeParam.MarkingMappingShapes.RemoveAll((CloseShapeTool obj) => mappedData.MarkedCloseShape.Equals(obj)) > 0)
                                        {
                                            CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                        }
                                    });
                                });
                                dictionary.Add(string_1, value);
                                camshapeTool_0.SetDirtyFlagOn();
                            }
                            if (dictionary.Any())
                            {
                                icanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.PierceDrillingPoint, dictionary));
                            }
                            break;
                        }
                    case MarkingOptions.MarkCirclePoint:
                        {
                            CamCanvas wPFCamCanvas4 = icanvas_0 as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item3 in dictionary_0)
                            {
                                string string_3 = item3.Key;
                                List<MappedData> value3 = item3.Value;
                                CAMShapeTool cAMShapeTool2 = wPFCamCanvas4.GetCamShapes().FirstOrDefault((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.UniqueID.Equals(string_3));
                                if (cAMShapeTool2 == null)
                                {
                                    continue;
                                }
                                using (List<MappedData>.Enumerator enumerator6 = value3.GetEnumerator())
                                {
                                    while (enumerator6.MoveNext())
                                    {
                                        Func<CloseShapeTool, bool> func = null;
                                        MappedData mappedData_1 = enumerator6.Current;
                                        List<CloseShapeTool> markingShapes2 = cAMShapeTool2.CAMShapeParam.MarkingShapes;
                                        func = (CloseShapeTool closeShapeTool) => closeShapeTool.Id.Equals(mappedData_1.ParentCloseShapeId);
                                        CloseShapeTool closeShapeTool_0 = markingShapes2.FirstOrDefault(func);
                                        if (closeShapeTool_0 != null)
                                        {
                                            closeShapeTool_0.SetOperationMode(CommonEnums.eOperationMode.Cutting);
                                            closeShapeTool_0.IsMarkingCommandApplied = false;
                                            closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
                                            {
                                                idrawObject_0.SetOperationMode(CommonEnums.eOperationMode.Cutting);
                                                idrawObject_0.IsMarkingCommandApplied = closeShapeTool_0.IsMarkingCommandApplied;
                                            });
                                            cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Add(closeShapeTool_0);
                                            cAMShapeTool2.CAMShapeParam.MarkingShapes.Remove(closeShapeTool_0);
                                        }
                                    }
                                }
                                dictionary.Add(string_3, value3);
                                cAMShapeTool2.SetDirtyFlagOn();
                            }
                            if (dictionary.Any())
                            {
                                icanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.MarkCirclePoint, dictionary));
                            }
                            break;
                        }
                    case MarkingOptions.MarkCenterCross:
                        {
                            CamCanvas wPFCamCanvas = icanvas_0 as CamCanvas;
                            foreach (KeyValuePair<string, List<MappedData>> item4 in dictionary_0)
                            {
                                string string_0 = item4.Key;
                                List<MappedData> list = item4.Value.ToList();
                                CAMShapeTool cAMShapeTool = wPFCamCanvas.GetCamShapes().FirstOrDefault((CAMShapeTool cAMShapeTool3) => cAMShapeTool3.UniqueID.Equals(string_0));
                                if (cAMShapeTool == null)
                                {
                                    continue;
                                }
                                List<MappedData> list_0 = new();
                                item4.Value.ToList().ForEach((MappedData mappedData) =>
                                {
                                    list_0.Add(new MappedData
                                    {
                                        ParentCloseShapeId = mappedData.ParentCloseShapeId,
                                        CrossMarkedCloseShape = new List<CloseShapeTool>(mappedData.CrossMarkedCloseShape)
                                    });
                                });
                                using (List<MappedData>.Enumerator enumerator2 = list.GetEnumerator())
                                {
                                    while (enumerator2.MoveNext())
                                    {
                                        Predicate<CloseShapeTool> predicate = null;
                                        MappedData mappedData_0 = enumerator2.Current;
                                        List<CloseShapeTool> markingShapes = cAMShapeTool.CAMShapeParam.MarkingShapes;
                                        predicate = (CloseShapeTool closeShapeTool) => mappedData_0.CrossMarkedCloseShape.Any((CloseShapeTool closeShapeTool2) => closeShapeTool2.Id.Equals(closeShapeTool.Id));
                                        markingShapes.RemoveAll(predicate);
                                        cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool) => closeShapeTool.CloseShapeParam.MarkingMappingShapes != null).ToList().ForEach((CloseShapeTool closeShapeTool) =>
                                        {
                                            if (closeShapeTool.CloseShapeParam.MarkingMappingShapes.RemoveAll((CloseShapeTool closeShapeTool2) => mappedData_0.CrossMarkedCloseShape.Any((CloseShapeTool closeShapeTool3) => closeShapeTool3.Id.Equals(closeShapeTool2.Id))) > 0)
                                            {
                                                CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdge(CutEdgeNotCutEdgeHelper.RemoveCutEdgeNotCutEdgeMode.NotCutEdge, closeShapeTool);
                                            }
                                        });
                                    }
                                }
                                dictionary.Add(string_0, list_0);
                                cAMShapeTool.SetDirtyFlagOn();
                            }
                            if (dictionary.Any())
                            {
                                icanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.MarkCenterCross, dictionary));
                            }
                            break;
                        }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static void PerformRevertCad(ICanvas icanvas_0, UndoRedoAddMarkingOption undoRedoAddMarkingOption_0, List<IDrawObject> list_0, bool bool_0)
        {
            if (!bool_0)
            {
                return;
            }
            try
            {
                Dictionary<string, List<IDrawObject>> dictionary = new();
                switch (undoRedoAddMarkingOption_0.MarkingOptionType)
                {
                    case MarkingOptions.MarkDrillingPoint:
                    case MarkingOptions.PierceDrillingPoint:
                        {
                            foreach (IDrawObject item in list_0)
                            {
                                dictionary = new Dictionary<string, List<IDrawObject>>();
                                string string_2 = item.Id;
                                KeyValuePair<string, List<IDrawObject>> keyValuePair3 = undoRedoAddMarkingOption_0.DrawObjectsWithParentShapes.FirstOrDefault((KeyValuePair<string, List<IDrawObject>> keyValuePair_0) => keyValuePair_0.Key.Equals(string_2));
                                if (keyValuePair3.Value == null)
                                {
                                    continue;
                                }
                                using (List<IDrawObject>.Enumerator enumerator6 = keyValuePair3.Value.GetEnumerator())
                                {
                                    while (enumerator6.MoveNext())
                                    {
                                        Predicate<IDrawObject> predicate2 = null;
                                        IDrawObject idrawObject_1 = enumerator6.Current;
                                        List<IDrawObject> activeDrawingObjects2 = icanvas_0.DataModel.ActiveDrawingObjects;
                                        predicate2 = (IDrawObject drawObject) => drawObject.Id.Equals(idrawObject_1.Id);
                                        int index2 = activeDrawingObjects2.FindIndex(predicate2);
                                        if (!index2.Equals(-1))
                                        {
                                            icanvas_0.DataModel.RemoveAtSilently(index2);
                                        }
                                    }
                                }
                                dictionary.Add(keyValuePair3.Key, keyValuePair3.Value);
                                if (dictionary.Any())
                                {
                                    icanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(undoRedoAddMarkingOption_0.MarkingOptionType, dictionary));
                                }
                            }
                            break;
                        }
                    case MarkingOptions.MarkCirclePoint:
                        {
                            foreach (IDrawObject item2 in list_0)
                            {
                                dictionary = new Dictionary<string, List<IDrawObject>>();
                                string string_1 = item2.Id;
                                KeyValuePair<string, List<IDrawObject>> keyValuePair2 = undoRedoAddMarkingOption_0.DrawObjectsWithParentShapes.FirstOrDefault((KeyValuePair<string, List<IDrawObject>> keyValuePair_0) => keyValuePair_0.Key.Equals(string_1));
                                if (keyValuePair2.Value == null)
                                {
                                    continue;
                                }
                                foreach (IDrawObject item3 in keyValuePair2.Value)
                                {
                                    item3.SetOperationMode(CommonEnums.eOperationMode.Cutting);
                                }
                                dictionary.Add(keyValuePair2.Key, keyValuePair2.Value);
                                if (dictionary.Any())
                                {
                                    icanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.MarkCirclePoint, dictionary));
                                }
                            }
                            break;
                        }
                    case MarkingOptions.MarkCenterCross:
                        {
                            foreach (IDrawObject item4 in list_0)
                            {
                                dictionary = new Dictionary<string, List<IDrawObject>>();
                                string string_0 = item4.Id;
                                KeyValuePair<string, List<IDrawObject>> keyValuePair = undoRedoAddMarkingOption_0.DrawObjectsWithParentShapes.FirstOrDefault((KeyValuePair<string, List<IDrawObject>> keyValuePair_0) => keyValuePair_0.Key.Equals(string_0));
                                if (keyValuePair.Value == null)
                                {
                                    continue;
                                }
                                using (List<IDrawObject>.Enumerator enumerator2 = keyValuePair.Value.GetEnumerator())
                                {
                                    while (enumerator2.MoveNext())
                                    {
                                        Predicate<IDrawObject> predicate = null;
                                        IDrawObject idrawObject_0 = enumerator2.Current;
                                        List<IDrawObject> activeDrawingObjects = icanvas_0.DataModel.ActiveDrawingObjects;
                                        predicate = (IDrawObject drawObject) => drawObject.Id.Equals(idrawObject_0.Id);
                                        int index = activeDrawingObjects.FindIndex(predicate);
                                        if (!index.Equals(-1))
                                        {
                                            icanvas_0.DataModel.RemoveAtSilently(index);
                                        }
                                    }
                                }
                                dictionary.Add(keyValuePair.Key, keyValuePair.Value);
                                if (dictionary.Any())
                                {
                                    icanvas_0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoRemoveMarkingOption(MarkingOptions.MarkCenterCross, dictionary));
                                }
                            }
                            break;
                        }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static List<IDrawObject> CreateCadCrossLineIDrawObjects(UnitPoint unitPoint_0, double double_0)
        {
            UnitPoint p = new(unitPoint_0.X - double_0, unitPoint_0.Y);
            UnitPoint p2 = new(unitPoint_0.X + double_0, unitPoint_0.Y);
            UnitPoint p3 = new(unitPoint_0.X, unitPoint_0.Y + double_0);
            UnitPoint p4 = new(unitPoint_0.X, unitPoint_0.Y - double_0);
            LineParameter shapeParam = new(p, p2);
            IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam);
            drawObject.SetOperationMode(CommonEnums.eOperationMode.Marking);
            drawObject.IsMarkingCommandApplied = true;
            LineParameter shapeParam2 = new(p3, p4);
            IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, shapeParam2);
            drawObject2.SetOperationMode(CommonEnums.eOperationMode.Marking);
            drawObject2.IsMarkingCommandApplied = true;
            List<IDrawObject> list = new();
            list.Add(drawObject);
            list.Add(drawObject2);
            return list;
        }

        public static List<CloseShapeTool> CreateCrossLineCloseShape(UnitPoint unitPoint_0, double double_0)
        {
            List<IDrawObject> list = CreateCadCrossLineIDrawObjects(unitPoint_0, double_0);
            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromDrawObject(list[0]);
            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromDrawObject(list[1]);
            closeShapeTool.IsMarkingCommandApplied = true;
            closeShapeTool2.IsMarkingCommandApplied = true;
            List<CloseShapeTool> list2 = new();
            list2.Add(closeShapeTool);
            list2.Add(closeShapeTool2);
            return list2;
        }

        public static List<Tuple<string, List<CloseShapeTool>>> FindElligibleMarkingCloseShapes(List<CAMShapeTool> list_0, double double_0, bool bool_0)
        {
            List<Tuple<string, List<CloseShapeTool>>> list = new();
            try
            {
                if (list_0.Count > 0)
                {
                    List<CAMShapeTool> list2 = list_0.ToList();
                    foreach (CAMShapeTool item in list2)
                    {
                        List<CloseShapeTool> list3 = new();
                        if (item.CAMShapeParam.ClosedShapeInnerObjects == null)
                        {
                            continue;
                        }
                        List<CloseShapeTool> list4 = item.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsCircle).ToList();
                        foreach (CloseShapeTool item2 in list4)
                        {
                            if (!item2.IsCircle)
                            {
                                continue;
                            }
                            foreach (IDrawObject drawingObject in item2.CloseShapeParam.DrawingObjects)
                            {
                                if (IsCircleDiameterSmallerThan(drawingObject.ShapeParam, double_0))
                                {
                                    list3.Add(item2);
                                }
                            }
                        }
                        if (bool_0)
                        {
                            List<CloseShapeTool> list5 = item.CAMShapeParam.MarkingShapes.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsCircle).ToList();
                            foreach (CloseShapeTool item3 in list5)
                            {
                                foreach (IDrawObject drawingObject2 in item3.CloseShapeParam.DrawingObjects)
                                {
                                    if (drawingObject2.ObjectTypePresentingFor != CommonEnums.eShape.Point)
                                    {
                                        if (IsCircleDiameterSmallerThan(drawingObject2.ShapeParam, double_0))
                                        {
                                            list3.Add(item3);
                                        }
                                        continue;
                                    }
                                    break;
                                }
                            }
                            List<CloseShapeTool> list6 = item.CAMShapeParam.OpenShapes.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.IsCircle).ToList();
                            foreach (CloseShapeTool item4 in list6)
                            {
                                foreach (IDrawObject drawingObject3 in item4.CloseShapeParam.DrawingObjects)
                                {
                                    if (drawingObject3.ObjectTypePresentingFor != CommonEnums.eShape.Point)
                                    {
                                        if (IsCircleDiameterSmallerThan(drawingObject3.ShapeParam, double_0))
                                        {
                                            list3.Add(item4);
                                        }
                                        continue;
                                    }
                                    break;
                                }
                            }
                        }
                        if (list3.Any())
                        {
                            list.Add(new Tuple<string, List<CloseShapeTool>>(item.UniqueID, list3));
                        }
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return list;
        }

        public static List<IDrawObject> FindElligibleMarkingCadObjects(List<IDrawObject> list_0, double double_0)
        {
            if (list_0.Count <= 0)
            {
                return null;
            }
            List<IDrawObject> list = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Circle).ToList();
            List<IDrawObject> list2 = new();
            foreach (IDrawObject item in list)
            {
                if (item.ObjectTypePresentingFor != CommonEnums.eShape.Point && (item.IsMarkingCommandApplied || item.OperationMode.Mode != CommonEnums.eOperationMode.Marking) && IsCircleDiameterSmallerThan(item.ShapeParam, double_0))
                {
                    list2.Add(item);
                }
            }
            return list2;
        }

        public static IDrawObject CreateShapeWithOperationType(IDrawObject idrawObject_0, CommonEnums.eOperationMode eOperationMode_0, bool bool_0)
        {
            CircleParameter circleParameter = idrawObject_0.ShapeParam as CircleParameter;
            IDrawObject drawObject = ShapeFactory.smethod_0(CommonEnums.eShape.Point, circleParameter.CenterPoint);
            if (drawObject == null)
            {
                return null;
            }
            drawObject.SetOperationMode(eOperationMode_0);
            if (!bool_0)
            {
                drawObject = (drawObject as PointTool).GetIDrawForCAM();
            }
            return drawObject;
        }

        private static bool IsCircleDiameterSmallerThan(IShapeParameter shapeParameter, double valueToCheck)
        {
            if (shapeParameter == null)
            {
                return false;
            }
            double double_ = smethod_0((shapeParameter as CircleParameter).Radius);
            return double_.LessThanInPrecision(valueToCheck, 4);
        }

        private static double smethod_0(double double_0)
        {
            if (ParameterHelper.IsValidValue(double_0) && !double_0.IsNull())
            {
                return (double_0 * 2.0).Round(4);
            }
            return double_0;
        }

        public static void FindAndRevertPeformMarkingForCad(ICanvas icanvas_0, bool bool_0, List<IDrawObject> list_0, List<IDrawObject> list_1)
        {
            IList<IUndoRedoBase> allMarkingCommandsFromUndoRedoBunch = icanvas_0.DataModel.UndoRedoBuffer.GetAllMarkingCommandsFromUndoRedoBunch();
            Dictionary<UndoRedoAddMarkingOption, List<string>> dictionary = new();
            List<string> list = new();
            foreach (IDrawObject idrawObject_0 in list_0)
            {
                List<IUndoRedoBase> list2 = allMarkingCommandsFromUndoRedoBunch.Reverse().ToList();
                foreach (IUndoRedoBase item in list2)
                {
                    if (list.Contains(idrawObject_0.Id))
                    {
                        continue;
                    }
                    if (item is UndoRedoAddMarkingOption)
                    {
                        UndoRedoAddMarkingOption undoRedoAddMarkingOption = item as UndoRedoAddMarkingOption;
                        if (undoRedoAddMarkingOption.DrawObjectsWithParentShapes != null)
                        {
                            List<string> list3 = (from keyValuePair2 in undoRedoAddMarkingOption.DrawObjectsWithParentShapes
                                                  where keyValuePair2.Key.Equals(idrawObject_0.Id)
                                                  select keyValuePair2.Key).ToList();
                            if (list3.Any())
                            {
                                if (dictionary.ContainsKey(undoRedoAddMarkingOption))
                                {
                                    List<string> list4 = dictionary[undoRedoAddMarkingOption];
                                    list4.AddRange(list3);
                                    dictionary[undoRedoAddMarkingOption] = list4;
                                }
                                else
                                {
                                    dictionary.Add(undoRedoAddMarkingOption, list3);
                                }
                            }
                        }
                    }
                    if (!(item is UndoRedoRemoveMarkingOption))
                    {
                        continue;
                    }
                    UndoRedoRemoveMarkingOption undoRedoRemoveMarkingOption = item as UndoRedoRemoveMarkingOption;
                    if (undoRedoRemoveMarkingOption.DrawObjectsWithParentShapes != null)
                    {
                        List<string> list5 = (from keyValuePair2 in undoRedoRemoveMarkingOption.DrawObjectsWithParentShapes
                                              where keyValuePair2.Key.Equals(idrawObject_0.Id)
                                              select keyValuePair2.Key).ToList();
                        if (list5.Any())
                        {
                            list.AddRange(list5);
                        }
                    }
                }
            }
            if (!dictionary.Any())
            {
                return;
            }
            if (bool_0)
            {
                using (Dictionary<UndoRedoAddMarkingOption, List<string>>.Enumerator enumerator3 = dictionary.GetEnumerator())
                {
                    while (enumerator3.MoveNext())
                    {
                        Predicate<IDrawObject> predicate = null;
                        KeyValuePair<UndoRedoAddMarkingOption, List<string>> keyValuePair_0 = enumerator3.Current;
                        List<IDrawObject> list6 = list_1;
                        predicate = (IDrawObject drawObject) =>
                        {
                            KeyValuePair<UndoRedoAddMarkingOption, List<string>> keyValuePair2 = keyValuePair_0;
                            return keyValuePair2.Value.Contains(drawObject.Id);
                        };
                        List<IDrawObject> list7 = list6.FindAll(predicate);
                        if (list7.Any())
                        {
                            KeyValuePair<UndoRedoAddMarkingOption, List<string>> keyValuePair = keyValuePair_0;
                            PerformRevertCad(icanvas_0, keyValuePair.Key, list7, bool_0: true);
                        }
                    }
                    return;
                }
            }
            foreach (IDrawObject item2 in (from keyValuePair2 in dictionary
                                           select keyValuePair2.Value into list8
                                           select list_1.FindAll((IDrawObject drawObject) => list8.Contains(drawObject.Id))).SelectMany((List<IDrawObject> result) => result))
            {
                list_0.Remove(item2);
            }
        }

        public static void FindAndPeformRevertMarkingForCam(ICanvas icanvas_0, bool bool_0, List<Tuple<string, List<IDrawObject>>> list_0)
        {
            if (!HasAnyHoleFound(list_0))
            {
                return;
            }
            try
            {
                foreach (Tuple<string, List<IDrawObject>> item2 in list_0)
                {
                    string string_0 = item2.Item1;
                    List<IDrawObject> list_2 = item2.Item2.ToList();
                    Dictionary<string, List<Tuple<string, MarkingOptions, List<CloseShapeTool>>>> dictionary = new();
                    IEnumerable<CAMShapeTool> camShapes = (icanvas_0 as CamCanvas).GetCamShapes();
                    CAMShapeTool cAMShapeTool = camShapes.FirstOrDefault((CAMShapeTool camshapeTool_0) => camshapeTool_0.UniqueID.Equals(string_0));
                    if (cAMShapeTool != null)
                    {
                        List<CloseShapeTool> first = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool2) => list_2.Any((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(closeShapeTool2.Id))).ToList();
                        List<CloseShapeTool> second = cAMShapeTool.CAMShapeParam.MarkingShapes.Where((CloseShapeTool closeShapeTool2) => list_2.Any((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(closeShapeTool2.Id))).ToList();
                        IEnumerable<CloseShapeTool> enumerable = first.Union(second);
                        foreach (CloseShapeTool closeShapeTool_0 in enumerable)
                        {
                            MarkingOptions item = MarkingOptions.MarkCenterCross;
                            if (closeShapeTool_0.CloseShapeParam.MarkingMappingShapes != null && closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.Any())
                            {
                                if (closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.Count == 1)
                                {
                                    CloseShapeTool closeShapeTool = closeShapeTool_0.CloseShapeParam.MarkingMappingShapes.First();
                                    if (closeShapeTool.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)
                                    {
                                        item = MarkingOptions.PierceDrillingPoint;
                                    }
                                    else if (closeShapeTool.OperationMode.Mode == CommonEnums.eOperationMode.Marking && !closeShapeTool_0.Id.Equals(closeShapeTool.Id))
                                    {
                                        item = MarkingOptions.MarkDrillingPoint;
                                    }
                                }
                                else
                                {
                                    item = MarkingOptions.MarkCenterCross;
                                }
                                if (!bool_0)
                                {
                                    item2.Item2.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(closeShapeTool_0.Id));
                                    continue;
                                }
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>>> list = new();
                                list.Add(new Tuple<string, MarkingOptions, List<CloseShapeTool>>(closeShapeTool_0.Id, item, closeShapeTool_0.CloseShapeParam.MarkingMappingShapes));
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>>> list2 = list;
                                if (!dictionary.ContainsKey(string_0))
                                {
                                    dictionary.Add(string_0, list2);
                                }
                                else if (list2.Any())
                                {
                                    List<Tuple<string, MarkingOptions, List<CloseShapeTool>>> list3 = dictionary[string_0];
                                    list3.AddRange(list2);
                                }
                            }
                            else
                            {
                                if (!closeShapeTool_0.IsMarkingCommandApplied)
                                {
                                    continue;
                                }
                                item = MarkingOptions.MarkCirclePoint;
                                if (!bool_0)
                                {
                                    item2.Item2.RemoveAll((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(closeShapeTool_0.Id));
                                    continue;
                                }
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>>> list4 = new();
                                list4.Add(new Tuple<string, MarkingOptions, List<CloseShapeTool>>(closeShapeTool_0.Id, item, closeShapeTool_0.CloseShapeParam.MarkingMappingShapes));
                                List<Tuple<string, MarkingOptions, List<CloseShapeTool>>> list5 = list4;
                                if (!dictionary.ContainsKey(string_0))
                                {
                                    if (list5.Any())
                                    {
                                        dictionary.Add(string_0, list5);
                                    }
                                }
                                else if (list5.Any())
                                {
                                    List<Tuple<string, MarkingOptions, List<CloseShapeTool>>> list6 = dictionary[string_0];
                                    list6.AddRange(list5);
                                }
                            }
                        }
                    }
                    if (!dictionary.Any() || !bool_0)
                    {
                        continue;
                    }
                    foreach (KeyValuePair<string, List<Tuple<string, MarkingOptions, List<CloseShapeTool>>>> item3 in dictionary)
                    {
                        smethod_1(icanvas_0, MarkingOptions.MarkCirclePoint, item3);
                        smethod_1(icanvas_0, MarkingOptions.MarkDrillingPoint, item3);
                        smethod_1(icanvas_0, MarkingOptions.PierceDrillingPoint, item3);
                        smethod_1(icanvas_0, MarkingOptions.MarkCenterCross, item3);
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private static void smethod_1(ICanvas icanvas_0, MarkingOptions markingOptions_0, KeyValuePair<string, List<Tuple<string, MarkingOptions, List<CloseShapeTool>>>> keyValuePair_0)
        {
            List<Tuple<string, MarkingOptions, List<CloseShapeTool>>> list = keyValuePair_0.Value.Where((Tuple<string, MarkingOptions, List<CloseShapeTool>> tuple_0) => tuple_0.Item2 == markingOptions_0).ToList();
            if (!list.Any())
            {
                return;
            }
            string key = keyValuePair_0.Key;
            Dictionary<string, List<MappedData>> dictionary = new();
            List<MappedData> list2 = new();
            foreach (Tuple<string, MarkingOptions, List<CloseShapeTool>> item in list)
            {
                MappedData mappedData = new();
                mappedData.ParentCloseShapeId = item.Item1;
                MappedData mappedData2 = mappedData;
                if (markingOptions_0 == MarkingOptions.MarkCenterCross)
                {
                    mappedData2.CrossMarkedCloseShape = item.Item3;
                }
                else if (markingOptions_0 == MarkingOptions.MarkDrillingPoint || markingOptions_0 == MarkingOptions.PierceDrillingPoint)
                {
                    mappedData2.MarkedCloseShape = item.Item3.First();
                }
                list2.Add(mappedData2);
            }
            dictionary.Add(key, list2);
            PerformRevertCam(icanvas_0, markingOptions_0, dictionary, bool_0: false);
        }

        public static bool PerformRevertOperation(ICanvas icanvas_0, MarkingOptions markingOptions_0, List<IDrawObject> list_0, double double_0, bool bool_0, bool bool_1, out bool bool_2)
        {
            bool_2 = false;
            try
            {
                if (!bool_0)
                {
                    List<CAMShapeTool> list_1 = list_0.OfType<CAMShapeTool>().ToList();
                    List<Tuple<string, List<CloseShapeTool>>> list = FindElligibleMarkingCloseShapes(list_1, double_0, markingOptions_0 == MarkingOptions.MarkCirclePoint && bool_1);
                    if (list.IsNullOrEmpty())
                    {
                        return false;
                    }
                    List<Tuple<string, List<IDrawObject>>> list_2 = new();
                    list.ForEach((Tuple<string, List<CloseShapeTool>> tuple_0) =>
                    {
                        list_2.Add(new Tuple<string, List<IDrawObject>>(tuple_0.Item1, tuple_0.Item2.ConvertAll((Converter<CloseShapeTool, IDrawObject>)((CloseShapeTool closeShapeTool_0) => closeShapeTool_0))));
                    });
                    IgnoreAlreadyPredefineMarkingShapes(list_2);
                    FilterLeadGeneratedShapesForRevert(icanvas_0, list_2, out bool_2);
                    if (!HasAnyHoleFound(list_2))
                    {
                        return false;
                    }
                    Dictionary<string, List<MappedData>> dictionary = new();
                    foreach (Tuple<string, List<IDrawObject>> item4 in list_2)
                    {
                        string string_0 = item4.Item1;
                        List<IDrawObject> list_3 = item4.Item2.ToList();
                        IEnumerable<CAMShapeTool> camShapes = (icanvas_0 as CamCanvas).GetCamShapes();
                        CAMShapeTool cAMShapeTool = camShapes.FirstOrDefault((CAMShapeTool camshapeTool_0) => camshapeTool_0.UniqueID.Equals(string_0));
                        if (cAMShapeTool == null)
                        {
                            continue;
                        }
                        List<CloseShapeTool> first = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Where((CloseShapeTool closeShapeTool_0) => list_3.Any((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(closeShapeTool_0.Id))).ToList();
                        List<CloseShapeTool> second = cAMShapeTool.CAMShapeParam.MarkingShapes.Where((CloseShapeTool closeShapeTool_0) => list_3.Any((IDrawObject idrawObject_0) => idrawObject_0.Id.Equals(closeShapeTool_0.Id))).ToList();
                        IEnumerable<CloseShapeTool> enumerable = first.Union(second);
                        foreach (CloseShapeTool item5 in enumerable)
                        {
                            List<MappedData> list2 = new();
                            if (!item5.CloseShapeParam.MarkingMappingShapes.IsNullOrEmpty())
                            {
                                MarkingOptions markingOptions = MarkingOptions.MarkCenterCross;
                                if (item5.CloseShapeParam.MarkingMappingShapes.Count == 1)
                                {
                                    CloseShapeTool closeShapeTool = item5.CloseShapeParam.MarkingMappingShapes.First();
                                    if (closeShapeTool.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape)
                                    {
                                        markingOptions = MarkingOptions.PierceDrillingPoint;
                                    }
                                    else if (closeShapeTool.OperationMode.Mode == CommonEnums.eOperationMode.Marking && !item5.Id.Equals(closeShapeTool.Id))
                                    {
                                        markingOptions = MarkingOptions.MarkDrillingPoint;
                                    }
                                    if (markingOptions_0 != markingOptions)
                                    {
                                        continue;
                                    }
                                    MappedData mappedData = new();
                                    mappedData.ParentCloseShapeId = item5.Id;
                                    mappedData.MarkedCloseShape = closeShapeTool;
                                    MappedData item = mappedData;
                                    list2.Add(item);
                                    if (!dictionary.ContainsKey(string_0))
                                    {
                                        if (list2.Any())
                                        {
                                            dictionary.Add(string_0, list2);
                                        }
                                    }
                                    else
                                    {
                                        List<MappedData> list3 = dictionary[string_0];
                                        list3.AddRange(list2);
                                    }
                                    continue;
                                }
                                markingOptions = MarkingOptions.MarkCenterCross;
                                if (markingOptions_0 != MarkingOptions.MarkCenterCross)
                                {
                                    continue;
                                }
                                MappedData mappedData2 = new();
                                mappedData2.ParentCloseShapeId = item5.Id;
                                mappedData2.CrossMarkedCloseShape = item5.CloseShapeParam.MarkingMappingShapes;
                                MappedData item2 = mappedData2;
                                list2.Add(item2);
                                if (!dictionary.ContainsKey(string_0))
                                {
                                    if (list2.Any())
                                    {
                                        dictionary.Add(string_0, list2);
                                    }
                                }
                                else
                                {
                                    List<MappedData> list4 = dictionary[string_0];
                                    list4.AddRange(list2);
                                }
                            }
                            else
                            {
                                if (!item5.IsMarkingCommandApplied || markingOptions_0 != MarkingOptions.MarkCirclePoint)
                                {
                                    continue;
                                }
                                MappedData mappedData3 = new();
                                mappedData3.ParentCloseShapeId = item5.Id;
                                mappedData3.CrossMarkedCloseShape = item5.CloseShapeParam.MarkingMappingShapes;
                                MappedData item3 = mappedData3;
                                list2.Add(item3);
                                if (!dictionary.ContainsKey(string_0))
                                {
                                    if (list2.Any())
                                    {
                                        dictionary.Add(string_0, list2);
                                    }
                                }
                                else
                                {
                                    List<MappedData> list5 = dictionary[string_0];
                                    list5.AddRange(list2);
                                }
                            }
                        }
                    }
                    if (!dictionary.Any())
                    {
                        return false;
                    }
                    PerformRevertCam(icanvas_0, markingOptions_0, dictionary, bool_0);
                }
                else
                {
                    List<IDrawObject> list6 = list_0.ToList();
                    List<IDrawObject> list7 = FindElligibleMarkingCadObjects(list6, double_0);
                    if (!HasAnyHoleFoundFromCad(list7))
                    {
                        return false;
                    }
                    if (!list7.IsNullOrEmpty())
                    {
                        IList<IUndoRedoBase> allMarkingCommandsFromUndoRedoBunch = icanvas_0.DataModel.UndoRedoBuffer.GetAllMarkingCommandsFromUndoRedoBunch();
                        if (allMarkingCommandsFromUndoRedoBunch == null)
                        {
                            return false;
                        }
                        List<UndoRedoAddMarkingOption> list8 = (from undoRedoAddMarkingOption_0 in allMarkingCommandsFromUndoRedoBunch.OfType<UndoRedoAddMarkingOption>()
                                                                where undoRedoAddMarkingOption_0.MarkingOptionType == markingOptions_0
                                                                select undoRedoAddMarkingOption_0).Reverse().ToList();
                        if (!list8.Any())
                        {
                            return false;
                        }
                        List<string> list9 = new();
                        foreach (UndoRedoAddMarkingOption item6 in list8)
                        {
                            List<string> list_4 = list7.Select((IDrawObject idrawObject_0) => idrawObject_0.Id).ToList();
                            List<string> first2 = (from keyValuePair_0 in item6.DrawObjectsWithParentShapes.Where((KeyValuePair<string, List<IDrawObject>> keyValuePair_0) => list_4.Contains(keyValuePair_0.Key)).ToList()
                                                   select keyValuePair_0.Key).ToList();
                            List<string> list_5 = first2.Except(list9).ToList();
                            list9.AddRange(list_5);
                            List<IDrawObject> list10 = list6.Where((IDrawObject idrawObject_0) => list_5.Contains(idrawObject_0.Id)).ToList();
                            if (list10.Any())
                            {
                                PerformRevertCad(icanvas_0, item6, list10, bool_0: true);
                            }
                        }
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return true;
        }

        public static void IgnoreAlreadyPredefineMarkingShapes(List<Tuple<string, List<IDrawObject>>> list_0)
        {
            foreach (Tuple<string, List<IDrawObject>> item in list_0)
            {
                for (int i = 0; i < item.Item2.Count; i++)
                {
                    IDrawObject drawObject = item.Item2[i];
                    if (drawObject != null && drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Marking && !drawObject.IsMarkingCommandApplied)
                    {
                        item.Item2.Remove(drawObject);
                        i--;
                    }
                }
            }
        }

        public static bool FilterLeadGeneratedShapes(ICanvas icanvas_0, List<Tuple<string, List<IDrawObject>>> list_0, out bool bool_0)
        {
            bool_0 = false;
            bool flag = false;
            bool flag2 = false;
            CamCanvas wPFCamCanvas = icanvas_0 as CamCanvas;
            if (wPFCamCanvas.ToolPath.Count <= 1)
            {
                return true;
            }
            foreach (Tuple<string, List<IDrawObject>> item in list_0)
            {
                string string_0 = item.Item1;
                if (flag && !flag2)
                {
                    MessageBoxResult dialogResult = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD"), string.Empty, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (dialogResult == MessageBoxResult.No)
                    {
                        flag2 = false;
                        return false;
                    }
                    flag2 = true;
                    flag = false;
                }
                CAMShapeTool cAMShapeTool = wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>().FirstOrDefault((CAMShapeTool camshapeTool_0) => camshapeTool_0.UniqueID.Equals(string_0));
                if (cAMShapeTool == null)
                {
                    continue;
                }
                LeadPoint leadPoint = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Id);
                if (leadPoint != null)
                {
                    bool_0 = true;
                    flag = !flag2;
                    item.Item2.Clear();
                    continue;
                }
                for (int num = 0; num < item.Item2.Count; num++)
                {
                    IDrawObject drawObject = item.Item2[num];
                    if (flag && !flag2)
                    {
                        MessageBoxResult dialogResult2 = Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD"), string.Empty, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (dialogResult2 == MessageBoxResult.No)
                        {
                            flag2 = false;
                            return false;
                        }
                        flag2 = true;
                        flag = false;
                    }
                    LeadPoint leadPoint2 = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(drawObject.Id);
                    if (leadPoint2 != null)
                    {
                        bool_0 = true;
                        flag = !flag2;
                        item.Item2.Remove(drawObject);
                        num--;
                    }
                }
            }
            if (flag)
            {
                return flag2;
            }
            return true;
        }

        public static bool FilterLeadGeneratedShapesForRevert(ICanvas icanvas_0, List<Tuple<string, List<IDrawObject>>> list_0, out bool bool_0)
        {
            bool_0 = false;
            bool flag = false;
            bool flag2 = false;
            CamCanvas wPFCamCanvas = icanvas_0 as CamCanvas;
            if (wPFCamCanvas.ToolPath.Count <= 1)
            {
                return true;
            }
            foreach (Tuple<string, List<IDrawObject>> item in list_0)
            {
                Func<CAMShapeTool, bool> func = null;
                string string_0 = item.Item1;
                IEnumerable<CAMShapeTool> source = wPFCamCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>();
                func = (CAMShapeTool camshapeTool_0) => camshapeTool_0.UniqueID.Equals(string_0);
                CAMShapeTool cAMShapeTool = source.FirstOrDefault(func);
                if (cAMShapeTool == null)
                {
                    continue;
                }
                LeadPoint leadPoint = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Id);
                if (leadPoint != null)
                {
                    bool_0 = true;
                    flag = !flag2;
                    item.Item2.Clear();
                    if (flag && !flag2)
                    {
                        Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD_INFO"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                        flag2 = true;
                        flag = false;
                    }
                    continue;
                }
                for (int num = 0; num < item.Item2.Count; num++)
                {
                    IDrawObject drawObject = item.Item2[num];
                    if (flag && !flag2)
                    {
                        Common.ShowMessage(CommonFunction.GetUIMessage("INVALID_MARKING_ONLEAD_INFO"), string.Empty, MessageBoxButtons.Ok, MessageBoxIcon.Information);
                        flag2 = true;
                        flag = false;
                    }
                    LeadPoint leadPoint2 = wPFCamCanvas.ToolPath.FindLeadPointByCloseShapeID(drawObject.Id);
                    if (leadPoint2 != null)
                    {
                        bool_0 = true;
                        flag = !flag2;
                        item.Item2.Remove(drawObject);
                        num--;
                    }
                }
            }
            if (flag)
            {
                return flag2;
            }
            return true;
        }

        public static bool HasAnyHoleFound(List<Tuple<string, List<IDrawObject>>> list_0)
        {
            return list_0.Any((Tuple<string, List<IDrawObject>> tuple_0) => tuple_0.Item2.Any());
        }

        public static bool HasAnyHoleFoundFromCad(List<IDrawObject> list_0)
        {
            return list_0.Any();
        }

    }
}
