using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.UndoRedo;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam
{
    public static class MirrorHelper
    {
        [CompilerGenerated]
        private sealed class Class2243
        {
            public CAMShapeTool camshapeTool_0;

            public bool method_0(CAMShapeTool camshapeTool_1)
            {
                return camshapeTool_1.UniqueID != camshapeTool_0.UniqueID;
            }

            public bool method_1(LeadPoint leadPoint_0)
            {
                return leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id;
            }
        }

        [CompilerGenerated]
        private sealed class Class2244
        {
            public Class2243 class2243_0;

            public CloseShapeTool closeShapeTool_0;

            public bool method_0(LeadPoint leadPoint_0)
            {
                return leadPoint_0.OriginalDrawObject == closeShapeTool_0;
            }

            public bool method_1(LeadPoint leadPoint_0)
            {
                return leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id;
            }
        }

        [CompilerGenerated]
        private sealed class Class2245
        {
            private sealed class Class2246
            {

                public Class2244 class2244_0;

                public Class2243 class2243_0;

                public IDrawObject idrawObject_0;

                public bool method_0(IDrawObject idrawObject_1)
                {
                    return idrawObject_1.Id == idrawObject_0.Id;
                }
            }

            public Class2244 class2244_0;

            public Class2243 class2243_0;

            public CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                Class2244 class2244_0 = this.class2244_0;
                Class2243 class2243_0 = this.class2243_0;
                return cutEdgeNotCutEdgeCloseShapeLeadPoint_0.CutEdgeNotCutEdgeLeadPoints[0].DrawObjects.Any(drawObject => drawObject.Id == idrawObject_0.Id);
            }
        }

        public static void MirrorWholeSheet(CommonEnums.eFlipType eFlipType0, RectangleF rectangleF0, List<UsedPortionTool> list0, List<CAMShapeTool> list1, CamCanvas wpfcamCanvas0)
        {
            double double_0 = GetAxisForFlip(eFlipType0, rectangleF0);
            string fileName = SheetHelper.GetFileName();
            _ = SheetHelper.SaveSheet(wpfcamCanvas0, fileName);
            wpfcamCanvas0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                wpfcamCanvas0.DataModel.UndoRedoBuffer.Clear();
                UnitPoint mirroredPoint = GetMirroredPoint(wpfcamCanvas0.OriginPoint, double_0, eFlipType0);
                wpfcamCanvas0.UpdateOriginPoint(mirroredPoint);
                for (int i = 0; i < list0.Count; i++)
                {
                    UsedPortionTool usedPortionTool = list0[i];
                    if (usedPortionTool != null)
                    {
                        MirrorCloseShape(double_0, usedPortionTool.CAMShapeParam.ClosedShapeOuterLayer, eFlipType0);
                        usedPortionTool.UpdateMeasurementsAndLocation();
                    }
                }
                wpfcamCanvas0.DataModel.InformerLayer.DeleteAll();
                wpfcamCanvas0.DataModel.InformerLayer.AddObject([.. list0.Cast<IDrawObject>()]);
                List<int> list = [];
                if (!list1.IsNullOrEmpty())
                {
                    LeadPoint leadPoint = wpfcamCanvas0.ToolPath.FirstOrDefault();
                    if (leadPoint is not null and OriginLeadPoint)
                    {
                        OriginLeadPoint originLeadPoint = leadPoint.Clone() as OriginLeadPoint;
                        originLeadPoint.ChangeOrigin(wpfcamCanvas0.OriginPoint);
                        LeadHelper.smethod_91(wpfcamCanvas0, wpfcamCanvas0.ToolPath, leadPoint, originLeadPoint, 0);
                    }
                    for (int j = 0; j < list1.Count; j++)
                    {
                        CAMShapeTool cAMShapeTool = list1[j];
                        if (cAMShapeTool != null)
                        {
                            MirrorCamShape(double_0, eFlipType0, cAMShapeTool);
                        }
                    }
                    for (int k = 0; k < list1.Count; k++)
                    {
                        CAMShapeTool cAMShapeTool2 = list1[k];
                        if (cAMShapeTool2 != null)
                        {
                            bool bool_;
                            if ((bool_ = !list.Contains(cAMShapeTool2.CommoncutGroupId)) && cAMShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !CutEdgeNotCutEdgeHelper.smethod_3(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer))
                            {
                                list.Add(cAMShapeTool2.CommoncutGroupId);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints = GetMirroredLeadPoints(eFlipType0, cAMShapeTool2, list1, wpfcamCanvas0, double_0, bool_);
                            if (mirroredLeadPoints.Item1 && !mirroredLeadPoints.Item2.IsNullOrEmpty())
                            {
                                LeadHelper.smethod_92(wpfcamCanvas0, wpfcamCanvas0.ToolPath, mirroredLeadPoints.Item2, bool_2: false);
                            }
                            else if (!list.Contains(cAMShapeTool2.CommoncutGroupId) || CutEdgeNotCutEdgeHelper.smethod_3(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer))
                            {
                                wpfcamCanvas0.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool2);
                            }
                        }
                    }
                    wpfcamCanvas0.DataModel.ActiveLayer.DeleteAll();
                    wpfcamCanvas0.DataModel.ActiveLayer.AddObject([.. list1.Cast<IDrawObject>()]);
                    wpfcamCanvas0.ToolPath.UpdateToolPathDrawing();
                }
                if (!wpfcamCanvas0.RemnantShapes.IsNullOrEmpty())
                {
                    List<RemnantTool> list2 = [.. wpfcamCanvas0.RemnantShapes];
                    for (int l = 0; l < list2.Count; l++)
                    {
                        RemnantTool remnantTool = list2[l];
                        if (remnantTool != null)
                        {
                            MirrorDrawingObject(double_0, eFlipType0, remnantTool);
                            Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints2 = GetMirroredLeadPoints(remnantTool, wpfcamCanvas0);
                            if (mirroredLeadPoints2.Item1 && !mirroredLeadPoints2.Item2.IsNullOrEmpty())
                            {
                                LeadHelper.smethod_92(wpfcamCanvas0, wpfcamCanvas0.ToolPath, mirroredLeadPoints2.Item2, bool_2: false);
                            }
                            else
                            {
                                wpfcamCanvas0.ToolPath.DeleteAllLeadsOfRemnantShape(remnantTool);
                            }
                        }
                    }
                }
                if (!wpfcamCanvas0.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    List<TextMarkTool> list_2 = [.. wpfcamCanvas0.RemanantMarkingTexts];
                    UnitPoint unitPoint_ = RectangleHelper.RectangleCenterPoint(rectangleF0);
                    MirrorRemnantMarkText(double_0, eFlipType0, list_2);
                }
            });
            wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoWholeSheet(fileName));
        }

        public static void MirrorCamShape(double double0, CommonEnums.eFlipType eFlipType0, CAMShapeTool camshapeTool0)
        {
            if (camshapeTool0 == null)
            {
                return;
            }
            camshapeTool0.UpdateMeasurementsAndLocation();
            MirrorCloseShape(double0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, eFlipType0);
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                MirrorCloseShape(double0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, eFlipType0);
            }
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                MirrorCloseShape(double0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, eFlipType0);
            }
            camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
            {
                MirrorCloseShape(double0, closeShapeTool_0, eFlipType0);
                if (closeShapeTool_0.TopBevelCloseShape != null)
                {
                    MirrorCloseShape(double0, closeShapeTool_0.TopBevelCloseShape, eFlipType0);
                }
                if (closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    MirrorCloseShape(double0, closeShapeTool_0.BottomBevelCloseShape, eFlipType0);
                }
            });
            camshapeTool0.CAMShapeParam.MarkingShapes.ForEach(closeShapeTool_0 =>
            {
                MirrorCloseShape(double0, closeShapeTool_0, eFlipType0);
            });
            camshapeTool0.CAMShapeParam.OpenShapes.ForEach(closeShapeTool_0 =>
            {
                MirrorCloseShape(double0, closeShapeTool_0, eFlipType0);
            });
            MirrorDrawingObjects(double0, camshapeTool0.CAMShapeParam.CommonCutObjects, eFlipType0);
            if (!camshapeTool0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camshapeTool0.CAMShapeParam.ConnectionDataContainer.Mirror(double0, eFlipType0);
            }
            camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.InvalidateContourRegion();
            camshapeTool0.UpdateMeasurementsAndLocation();
        }

        public static void MirrorRemnantMarkText(double double0, CommonEnums.eFlipType eFlipType0, List<TextMarkTool> list0)
        {
            if (list0.IsNullOrEmpty())
            {
                return;
            }
            foreach (TextMarkTool item in list0)
            {
                if (eFlipType0 == CommonEnums.eFlipType.YFlip)
                {
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(item.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
                    UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
                    List<CloseShapeTool> list_1 = [];
                    item.TextMarkToolParam.TextMarkCloseShapes.ForEach(closeShapeTool_0 =>
                    {
                        list_1.Add(closeShapeTool_0.Clone() as CloseShapeTool);
                    });
                    foreach (CloseShapeTool item2 in list_1)
                    {
                        MirrorCloseShape(double0, item2, eFlipType0);
                        item2.UpdateMeasurementsAndLocation();
                    }
                    RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list_1.Cast<IDrawObject>().ToList());
                    UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
                    UnitPoint offSet = unitPoint2 - unitPoint;
                    foreach (CloseShapeTool textMarkCloseShape in item.TextMarkToolParam.TextMarkCloseShapes)
                    {
                        MirrorCloseShapeForHorizontal(textMarkCloseShape, unitPoint);
                        textMarkCloseShape.Move(offSet);
                        textMarkCloseShape.UpdateMeasurementsAndLocation();
                    }
                    continue;
                }
                foreach (CloseShapeTool textMarkCloseShape2 in item.TextMarkToolParam.TextMarkCloseShapes)
                {
                    MirrorCloseShape(double0, textMarkCloseShape2, eFlipType0);
                    textMarkCloseShape2.UpdateMeasurementsAndLocation();
                }
            }
        }

        public static void MirrorCamShapeV2(double double0, CommonEnums.eFlipType eFlipType0, CAMShapeTool camshapeTool0)
        {
            if (camshapeTool0 == null)
            {
                return;
            }
            camshapeTool0.UpdateMeasurementsAndLocation();
            MirrorCloseShape(double0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, eFlipType0);
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                MirrorCloseShape(double0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, eFlipType0);
            }
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                MirrorCloseShape(double0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, eFlipType0);
            }
            camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
            {
                MirrorCloseShape(double0, closeShapeTool_0, eFlipType0);
                if (closeShapeTool_0.TopBevelCloseShape != null)
                {
                    MirrorCloseShape(double0, closeShapeTool_0.TopBevelCloseShape, eFlipType0);
                }
                if (closeShapeTool_0.BottomBevelCloseShape != null)
                {
                    MirrorCloseShape(double0, closeShapeTool_0.BottomBevelCloseShape, eFlipType0);
                }
            });
            List<CloseShapeTool> list = [.. camshapeTool0.CAMShapeParam.MarkingShapes.Where(closeShapeTool_0 => string.IsNullOrEmpty(closeShapeTool_0.MarkingGroupId))];
            list.ForEach(closeShapeTool_0 =>
            {
                MirrorCloseShape(double0, closeShapeTool_0, eFlipType0);
            });
            smethod_0(camshapeTool0, double0, eFlipType0);
            camshapeTool0.CAMShapeParam.OpenShapes.ForEach(closeShapeTool_0 =>
            {
                MirrorCloseShape(double0, closeShapeTool_0, eFlipType0);
            });
            MirrorDrawingObjects(double0, camshapeTool0.CAMShapeParam.CommonCutObjects, eFlipType0);
            if (!camshapeTool0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camshapeTool0.CAMShapeParam.ConnectionDataContainer.Mirror(double0, eFlipType0);
            }
            camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.InvalidateContourRegion();
            camshapeTool0.UpdateMeasurementsAndLocation();
        }

        private static void smethod_0(CAMShapeTool camshapeTool_0, double double_0, CommonEnums.eFlipType eFlipType_0)
        {
            try
            {
                IEnumerable<IGrouping<string, IDrawObject>> enumerable = from IDrawObject idrawObject_0 in camshapeTool_0.CAMShapeParam.MarkingShapes
                                                                         where !string.IsNullOrEmpty(idrawObject_0.MarkingGroupId)
                                                                         group idrawObject_0 by idrawObject_0.MarkingGroupId;
                if (enumerable.IsNullOrEmpty())
                {
                    return;
                }
                foreach (IGrouping<string, IDrawObject> item in enumerable)
                {
                    List<IDrawObject> list = [.. item];
                    if (list.IsNullOrEmpty())
                    {
                        continue;
                    }
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list);
                    UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
                    List<CloseShapeTool> list_0 = [];
                    list.ForEach(idrawObject_0 =>
                    {
                        list_0.Add(idrawObject_0.Clone() as CloseShapeTool);
                    });
                    foreach (CloseShapeTool item2 in list_0)
                    {
                        MirrorCloseShape(double_0, item2, eFlipType_0);
                        item2.UpdateMeasurementsAndLocation();
                    }
                    RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(list_0.Cast<IDrawObject>().ToList());
                    UnitPoint unitPoint2 = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
                    UnitPoint offSet = unitPoint2 - unitPoint;
                    foreach (CloseShapeTool item3 in list.Cast<CloseShapeTool>().ToList())
                    {
                        if (eFlipType_0 != CommonEnums.eFlipType.XFlip)
                        {
                            MirrorCloseShapeForHorizontal(item3, unitPoint);
                        }
                        item3.Move(offSet);
                        item3.UpdateMeasurementsAndLocation();
                    }
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        public static void MirrorCloseShape(double double0, CloseShapeTool closeShapeTool0, CommonEnums.eFlipType eFlipType0)
        {
            MirrorDrawingObjects(double0, closeShapeTool0.CloseShapeParam.DrawingObjects, eFlipType0);
            closeShapeTool0.ForceUpdate();
        }

        public static void MirrorCloseShapeForHorizontal(CloseShapeTool closeShapeTool0, UnitPoint unitPoint0)
        {
            MirrorDrawingObjectsForHorizontal(closeShapeTool0.CloseShapeParam.DrawingObjects, unitPoint0);
            closeShapeTool0.ForceUpdate();
        }

        public static void MirrorDrawingObjects(List<IDrawObject> list0, CommonEnums.eFlipType eFlipType0, RectangleF rectangleF0)
        {
            double axisForFlip = GetAxisForFlip(eFlipType0, rectangleF0);
            MirrorDrawingObjects(axisForFlip, list0, eFlipType0);
        }

        public static void MirrorDrawingObjects(double double0, List<IDrawObject> list0, CommonEnums.eFlipType eFlipType0)
        {
            foreach (IDrawObject item in list0)
            {
                MirrorDrawingObject(double0, eFlipType0, item);
            }
        }

        public static void MirrorDrawingObjectsForHorizontal(List<IDrawObject> list0, UnitPoint unitPoint0)
        {
            CanvasCommandHelper.HandleFlipForCADV2(list0, unitPoint0);
        }

        public static void MirrorDrawingObject(double double0, CommonEnums.eFlipType eFlipType0, IDrawObject idrawObject0)
        {
            if (idrawObject0 == null)
            {
                return;
            }
            if (idrawObject0 is JoinTool)
            {
                if (idrawObject0 is JoinTool { JointToolParameter: not null } joinTool && !joinTool.JointToolParameter.DrawingObjects.IsNullOrEmpty())
                {
                    for (int i = 0; i < joinTool.JointToolParameter.DrawingObjects.Count; i++)
                    {
                        MirrorDrawingObject(double0, eFlipType0, joinTool.JointToolParameter.DrawingObjects[i]);
                    }
                }
            }
            else if (idrawObject0 is InsertTool)
            {
                if (idrawObject0 is InsertTool { InsertParam: not null } insertTool && !insertTool.InsertParam.InsertObjects.IsNullOrEmpty())
                {
                    for (int j = 0; j < insertTool.InsertParam.InsertObjects.Count; j++)
                    {
                        MirrorDrawingObject(double0, eFlipType0, insertTool.InsertParam.InsertObjects[j]);
                    }
                }
            }
            else if (idrawObject0 is ArcTool)
            {
                UnitPoint[] array = idrawObject0.ShapeParam.Points;
                UnitPoint[] array2 = new UnitPoint[array.Length];
                ArcTool arcTool = idrawObject0 as ArcTool;
                if (arcTool.ArcParam.ClockWise)
                {
                    array = [.. array.Reverse()];
                }
                for (int k = 0; k < array.Length; k++)
                {
                    UnitPoint unitPoint = (eFlipType0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(array[k].XWhole, double0) : new UnitPoint(double0, array[k].YWhole);
                    ref UnitPoint reference = ref array2[array.Length - k - 1];
                    reference = PointHelper.GetRotatedPoint(array[k], unitPoint, 180.0);
                }
                idrawObject0.ShapeParam.Points = array2;
            }
            else
            {
                UnitPoint[] points = idrawObject0.ShapeParam.Points;
                UnitPoint[] array3 = new UnitPoint[points.Length];
                for (int l = 0; l < points.Length; l++)
                {
                    UnitPoint unitPoint2 = (eFlipType0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(points[l].XWhole, double0) : new UnitPoint(double0, points[l].YWhole);
                    ref UnitPoint reference2 = ref array3[l];
                    reference2 = PointHelper.GetRotatedPoint(points[l], unitPoint2, 180.0);
                }
                idrawObject0.ShapeParam.Points = array3;
            }
        }

        public static List<UnitPoint> MirrorPoints(List<UnitPoint> list0, CommonEnums.eFlipType eFlipType0, RectangleF rectangleF0)
        {
            double axisForFlip = GetAxisForFlip(eFlipType0, rectangleF0);
            UnitPoint[] array = new UnitPoint[list0.Count];
            for (int i = 0; i < list0.Count; i++)
            {
                UnitPoint unitPoint_ = (eFlipType0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(list0[i].XWhole, axisForFlip) : new UnitPoint(axisForFlip, list0[i].YWhole);
                ref UnitPoint reference = ref array[i];
                reference = PointHelper.GetRotatedPoint(list0[i], unitPoint_, 180.0);
            }
            return [.. array];
        }

        public static UnitPoint MirrorPoint(UnitPoint unitPoint0, CommonEnums.eFlipType eFlipType0, double double0)
        {
            return PointHelper.GetRotatedPoint(unitPoint1: (eFlipType0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(unitPoint0.XWhole, double0) : new UnitPoint(double0, unitPoint0.YWhole), unitPoint0: unitPoint0, double0: 180.0);
        }

        public static double GetAxisForFlip(CommonEnums.eFlipType eFlipType0, RectangleF rectangleF0)
        {
            PointF location = rectangleF0.Location;
            return eFlipType0 == CommonEnums.eFlipType.XFlip
                ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + rectangleF0.Width, location.Y)).X
                : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + rectangleF0.Height)).Y;
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetMirroredLeadPoints(CommonEnums.eFlipType eFlipType0, CAMShapeTool camshapeTool0, List<CAMShapeTool> list0, CamCanvas wpfcamCanvas0, double double0 = -1.0, bool bool0 = true)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ToolPath toolPath = wpfcamCanvas0.ToolPath;
            if (toolPath.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            Configuration configurationSettings = wpfcamCanvas0.ConfigurationSettings;
            list0 = [.. list0.Where(cAMShapeTool => cAMShapeTool.UniqueID != camshapeTool0.UniqueID)];
            bool bool_1 = true;
            int num = -1;
            List<LeadPoint> list = toolPath.FindAllLeadPoint(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer);
            foreach (LeadPoint item in list)
            {
                num = toolPath.IndexOf(item);
                LeadPoint leadPoint = null;
                if (num != -1)
                {
                    leadPoint = toolPath[num];
                }
                if (leadPoint is not null and LastCutCloseShapeLeadPoint)
                {
                    LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_ = leadPoint as LastCutCloseShapeLeadPoint;
                    LeadPoint leadPoint2 = LastCutCloseShapeLeadPoint.MirrorLastCutCloseShapeLeadPoints(camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, ShapeHelper.CloneCloseShapeWithSameId(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, bool0: true), configurationSettings, bool0: false, list0, lastCutCloseShapeLeadPoint_);
                    if (leadPoint2 == null)
                    {
                        return result;
                    }
                    leadPoint2.SetLeadObject();
                    dictionary.Add(num, leadPoint2);
                }
                else if (leadPoint is not null and MicroJointCloseShapeLeadPoint)
                {
                    LeadPoint leadPoint3 = MicroJointCloseShapeLeadPoint.MirrorMicrojointLeadPoints(camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, configurationSettings, bool0: false, list0);
                    if (leadPoint3 == null)
                    {
                        return result;
                    }
                    LeadHelper.smethod_126(leadPoint, leadPoint3);
                    leadPoint3.SetLeadObject();
                    _ = dictionary.TryAdd(num, leadPoint3);
                }
                else if (leadPoint is not null and CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_ = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                    LeadPoint leadPoint4 = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, ShapeHelper.CloneCloseShapeWithSameId(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, bool0: true), configurationSettings, bool0: false, list0, cutEdgeNotCutEdgeCloseShapeLeadPoint_);
                    if (leadPoint4 == null)
                    {
                        return result;
                    }
                    leadPoint4.SetLeadObject();
                    _ = dictionary.TryAdd(num, leadPoint4);
                }
                else if (leadPoint is not null and AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    if (bool0)
                    {
                        AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint;
                        UnitPoint liloPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[0].LiloPointOnShape;
                        if (autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
                        {
                            liloPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LiloPointOnShape;
                        }
                        liloPointOnShape = GetMirroredPoint(liloPointOnShape, double0, eFlipType0);
                        _ = LeadHelper.MirrorLeadPoint(camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool0, liloPointOnShape, wpfcamCanvas0, bool2: false, ref bool_1);
                    }
                }
                else
                {
                    if (leadPoint == null)
                    {
                        continue;
                    }
                    if (LeadPoint.smethod_4(leadPoint) && leadPoint is OuterCloseShapeLeadPoint)
                    {
                        LeadPoint leadPoint5 = OuterCloseShapeLeadPoint.MirrorOuterCloseShapeLeadPoint(camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, configurationSettings, list0);
                        if (leadPoint5 != null)
                        {
                            leadPoint5.SetLeadObject();
                            dictionary.Add(num, leadPoint5);
                            continue;
                        }
                        return result;
                    }
                    UnitPoint mirroredPoint = GetMirroredPoint(leadPoint.LiloPointOnShape, double0, eFlipType0);
                    LeadPointValidityInput leadPointValidityInput_ = new(bool_1);
                    double num2 = wpfcamCanvas0.CoOrdinateSys.GetHitWidth();
                    if (num2 > 3.0)
                    {
                        num2 = 3.0;
                    }
                    LeadPoint leadPoint6 = LeadHelper.smethod_6(leadPoint, camshapeTool0, mirroredPoint, toolPath, num2, bool_2: false, list0, leadPointValidityInput_);
                    if (leadPoint6 == null)
                    {
                        return result;
                    }
                    leadPoint6.SetLeadObject();
                    dictionary.Add(num, leadPoint6);
                }
            }
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                num = toolPath.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.Id);
                if (num != -1)
                {
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_ = toolPath[num] as BevelCloseShapeLeadPoint;
                    LeadPoint leadPoint7 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Top, camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, configurationSettings, bool0: false, list0, bevelCloseShapeLeadPoint_);
                    if (leadPoint7 == null)
                    {
                        return result;
                    }
                    leadPoint7.SetLeadObject();
                    _ = dictionary.TryAdd(num, leadPoint7);
                }
            }
            if (camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                num = toolPath.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.Id);
                if (num != -1)
                {
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_2 = toolPath[num] as BevelCloseShapeLeadPoint;
                    LeadPoint leadPoint8 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Bottom, camshapeTool0, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer, camshapeTool0.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, configurationSettings, bool0: false, list0, bevelCloseShapeLeadPoint_2);
                    if (leadPoint8 == null)
                    {
                        return result;
                    }
                    leadPoint8.SetLeadObject();
                    _ = dictionary.TryAdd(num, leadPoint8);
                }
            }
            foreach (CloseShapeTool closeShapeTool_0 in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                bool pipeZeroLeadInOut = configurationSettings.PipeZeroLeadInOut;
                list.Clear();
                list = toolPath.FindAllLeadPoint(closeShapeTool_0);
                foreach (LeadPoint item2 in list)
                {
                    LeadPoint leadPoint9 = null;
                    bool flag = false;
                    if (item2.FlyCutData != null)
                    {
                        configurationSettings.PipeZeroLeadInOut = true;
                        flag = true;
                        num = FindIndexForFlyCutCommand(toolPath, item2);
                    }
                    else
                    {
                        num = toolPath.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject == closeShapeTool_0);
                    }
                    if (num != -1)
                    {
                        leadPoint9 = toolPath[num];
                    }
                    if (leadPoint9 is not null and LastCutCloseShapeLeadPoint)
                    {
                        LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint_2 = leadPoint9 as LastCutCloseShapeLeadPoint;
                        LeadPoint leadPoint10 = LastCutCloseShapeLeadPoint.MirrorLastCutCloseShapeLeadPoints(camshapeTool0, closeShapeTool_0, ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true), configurationSettings, bool0: true, [], lastCutCloseShapeLeadPoint_2);
                        if (leadPoint10 == null)
                        {
                            return result;
                        }
                        leadPoint10.SetLeadObject();
                        _ = dictionary.TryAdd(num, leadPoint10);
                    }
                    else if (leadPoint9 is not null and MicroJointCloseShapeLeadPoint)
                    {
                        LeadPoint leadPoint11 = MicroJointCloseShapeLeadPoint.MirrorMicrojointLeadPoints(camshapeTool0, closeShapeTool_0, configurationSettings, bool0: true, []);
                        if (leadPoint11 == null)
                        {
                            return result;
                        }
                        LeadHelper.smethod_126(leadPoint9, leadPoint11);
                        leadPoint11.SetLeadObject();
                        _ = dictionary.TryAdd(num, leadPoint11);
                    }
                    else if (leadPoint9 is not null and CutEdgeNotCutEdgeCloseShapeLeadPoint)
                    {
                        CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint_2 = leadPoint9 as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                        LeadPoint leadPoint12 = null;
                        if (!flag)
                        {
                            leadPoint12 = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool0, closeShapeTool_0, ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0, bool0: true), configurationSettings, bool0: true, list0, cutEdgeNotCutEdgeCloseShapeLeadPoint_2);
                        }
                        else
                        {
                            foreach (IDrawObject drawingObject in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                            {
                                drawingObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                            }
                            List<IDrawObject> list2 = [.. closeShapeTool_0.CloseShapeParam.DrawingObjects.Where(idrawObject_0 => cutEdgeNotCutEdgeCloseShapeLeadPoint_2.CutEdgeNotCutEdgeLeadPoints[0].DrawObjects.Any(drawObject => drawObject.Id == idrawObject_0.Id))];
                            list2.ForEach(idrawObject_0 =>
                            {
                                idrawObject_0.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                            });
                            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(bool0: true, list2);
                            closeShapeTool.IsOuterShape = closeShapeTool_0.IsOuterShape;
                            leadPoint12 = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool0, closeShapeTool_0, closeShapeTool_0, configurationSettings, bool0: true, list0, cutEdgeNotCutEdgeCloseShapeLeadPoint_2);
                            foreach (IDrawObject drawingObject2 in closeShapeTool_0.CloseShapeParam.DrawingObjects)
                            {
                                drawingObject2.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(bool0: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                            }
                            configurationSettings.PipeZeroLeadInOut = pipeZeroLeadInOut;
                            if (leadPoint12 != null)
                            {
                                leadPoint12.FlyCutData = new FlyCutData
                                {
                                    HasLeadGeneratedByFlyCut = true
                                };
                                if (!(leadPoint12 as CutEdgeNotCutEdgeCloseShapeLeadPoint).CutEdgeNotCutEdgeLeadPoints.IsNullOrEmpty())
                                {
                                    (leadPoint12 as CutEdgeNotCutEdgeCloseShapeLeadPoint).CutEdgeNotCutEdgeLeadPoints.ForEach(cutEdgeNotCutEdgeLeadPoint_0 =>
                                    {
                                        cutEdgeNotCutEdgeLeadPoint_0.FlyCutData = new FlyCutData
                                        {
                                            HasLeadGeneratedByFlyCut = true
                                        };
                                    });
                                }
                            }
                        }
                        if (leadPoint12 == null)
                        {
                            return result;
                        }
                        leadPoint12.SetLeadObject();
                        _ = dictionary.TryAdd(num, leadPoint12);
                    }
                    else if (leadPoint9 != null)
                    {
                        UnitPoint mirroredPoint2 = GetMirroredPoint(leadPoint9.LiloPointOnShape, double0, eFlipType0);
                        LeadPointValidityInput leadPointValidityInput_2 = new(bool_1);
                        double num3 = wpfcamCanvas0.CoOrdinateSys.GetHitWidth();
                        if (num3 > 3.0)
                        {
                            num3 = 3.0;
                        }
                        LeadPoint leadPoint13 = LeadHelper.smethod_6(leadPoint9, camshapeTool0, mirroredPoint2, toolPath, num3, bool_2: true, [], leadPointValidityInput_2);
                        if (leadPoint13 == null)
                        {
                            return result;
                        }
                        leadPoint13.SetLeadObject();
                        _ = dictionary.TryAdd(num, leadPoint13);
                    }
                    if (closeShapeTool_0.TopBevelCloseShape != null)
                    {
                        num = toolPath.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.TopBevelCloseShape.Id);
                        if (num != -1)
                        {
                            BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_3 = toolPath[num] as BevelCloseShapeLeadPoint;
                            LeadPoint leadPoint14 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Top, camshapeTool0, closeShapeTool_0, closeShapeTool_0.TopBevelCloseShape, configurationSettings, bool0: true, [], bevelCloseShapeLeadPoint_3);
                            if (leadPoint14 == null)
                            {
                                return result;
                            }
                            leadPoint14.SetLeadObject();
                            _ = dictionary.TryAdd(num, leadPoint14);
                        }
                    }
                    if (closeShapeTool_0.BottomBevelCloseShape == null)
                    {
                        continue;
                    }
                    num = toolPath.FindIndex(leadPoint_0 => leadPoint_0.OriginalDrawObject != null && leadPoint_0.OriginalDrawObject.Id == closeShapeTool_0.BottomBevelCloseShape.Id);
                    if (num != -1)
                    {
                        BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_4 = toolPath[num] as BevelCloseShapeLeadPoint;
                        LeadPoint leadPoint15 = BevelCloseShapeLeadPoint.MirrorBevelLeadPoints(BevelCuttingType.Bottom, camshapeTool0, closeShapeTool_0, closeShapeTool_0.BottomBevelCloseShape, configurationSettings, bool0: true, [], bevelCloseShapeLeadPoint_4);
                        if (leadPoint15 == null)
                        {
                            return result;
                        }
                        leadPoint15.SetLeadObject();
                        _ = dictionary.TryAdd(num, leadPoint15);
                    }
                }
            }
            foreach (CloseShapeTool markingShape in camshapeTool0.CAMShapeParam.MarkingShapes)
            {
                LeadPoint leadPoint16 = toolPath.FindLeadPoint(markingShape);
                if (leadPoint16 != null)
                {
                    LeadPoint leadPoint17 = leadPoint16.Clone() as LeadPoint;
                    _ = leadPoint17.Mirror(double0, eFlipType0);
                    if (!dictionary.ContainsKey(toolPath.IndexOf(leadPoint16)))
                    {
                        dictionary.Add(toolPath.IndexOf(leadPoint16), leadPoint17);
                    }
                }
            }
            foreach (CloseShapeTool openShape in camshapeTool0.CAMShapeParam.OpenShapes)
            {
                LeadPoint leadPoint18 = toolPath.FindLeadPoint(openShape);
                if (leadPoint18 != null)
                {
                    LeadPoint leadPoint19 = leadPoint18.Clone() as LeadPoint;
                    _ = leadPoint19.Mirror(double0, eFlipType0);
                    dictionary.Add(toolPath.IndexOf(leadPoint18), leadPoint19);
                }
            }
            return Tuple.Create(item1: true, dictionary);
        }

        public static int FindIndexForFlyCutCommand(ToolPath toolPath0, LeadPoint leadPoint0)
        {
            for (int i = 0; i < toolPath0.Count; i++)
            {
                LeadPoint leadPoint = toolPath0[i];
                if (leadPoint0 != leadPoint || leadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    continue;
                }
                CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                CloseShapeTool closeShapeTool = cutEdgeNotCutEdgeCloseShapeLeadPoint.OriginalDrawObject as CloseShapeTool;
                foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeNotCutEdgeCloseShapeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
                {
                    IDrawObject drawObject = cutEdgeNotCutEdgeLeadPoint.DrawObjects[0];
                    foreach (IDrawObject drawingObject in closeShapeTool.CloseShapeParam.DrawingObjects)
                    {
                        if (drawingObject.Id == drawObject.Id)
                        {
                            return toolPath0.IndexOf(leadPoint);
                        }
                    }
                }
            }
            return -1;
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetMirroredLeadPoints(RemnantTool remnantTool0, CamCanvas wpfcamCanvas0)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ToolPath toolPath = wpfcamCanvas0.ToolPath;
            if (toolPath.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            LeadPoint leadPoint = toolPath.FindLeadPoint(remnantTool0);
            if (leadPoint == null)
            {
                return result;
            }
            NewLeadPointInput newLeadPointInput_ = new(remnantTool0, null, null, LeadPointValidityInput.DisableValidationConditions(), null, wpfcamCanvas0.ConfigurationSettings);
            LeadPoint leadPoint2 = LeadPointFactory.smethod_40(newLeadPointInput_);
            if (leadPoint2 == null)
            {
                return result;
            }
            dictionary.Add(toolPath.IndexOf(leadPoint), leadPoint2);
            return Tuple.Create(item1: true, dictionary);
        }

        public static UnitPoint GetMirroredPoint(UnitPoint unitPoint0, double double0, CommonEnums.eFlipType eFlipType0)
        {
            return PointHelper.GetRotatedPoint(unitPoint1: (eFlipType0 != CommonEnums.eFlipType.XFlip) ? new UnitPoint(unitPoint0.XWhole, double0) : new UnitPoint(double0, unitPoint0.YWhole), unitPoint0: unitPoint0, double0: 180.0);
        }

    }
}
