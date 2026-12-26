using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class MirrorHelper
    {

        public static void MirrorWholeSheet(CommonEnums.EFlipType eFlipType0, RectangleF rectangle, IReadOnlyList<UsedPortionTool> usedPortions, List<CAMShapeTool> camShapes, CamCanvas wpfcamCanvas0)
        {
            double axisForFlip = GetAxisForFlip(eFlipType0, rectangle);
            string fileName = SheetHelper.GetFileName();
            _ = SheetHelper.SaveSheet(wpfcamCanvas0, fileName);
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            wpfcamCanvas0.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                wpfcamCanvas0.DataModel.UndoRedoBuffer.Clear();
                UnitPoint mirroredPoint = GetMirroredPoint(wpfcamCanvas0.OriginPoint, axisForFlip, eFlipType0);
                wpfcamCanvas0.UpdateOriginPoint(mirroredPoint);
                for (int i = 0; i < usedPortions.Count; i++)
                {
                    UsedPortionTool usedPortionTool = usedPortions[i];
                    if (usedPortionTool != null)
                    {
                        MirrorCloseShape(axisForFlip, usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer(), eFlipType0);
                        usedPortionTool.UpdateMeasurementsAndLocation();
                    }
                }
                wpfcamCanvas0.DataModel.InformerLayer.DeleteAll();
                wpfcamCanvas0.DataModel.InformerLayer.AddObject([.. usedPortions.Cast<IDrawObject>()]);
                List<int> list = [];
                if (!camShapes.IsNullOrEmpty())
                {
                    LeadPoint? leadPoint = wpfcamCanvas0.ToolPath.FirstOrDefault();
                    if (leadPoint is not null and OriginLeadPoint)
                    {
                        if (leadPoint.Clone() is OriginLeadPoint originLeadPoint)
                        {
                            originLeadPoint.ChangeOrigin(wpfcamCanvas0.OriginPoint);
                            LeadHelper.ReplaceLeadPointWithUndo(wpfcamCanvas0, wpfcamCanvas0.ToolPath, leadPoint, originLeadPoint, 0);
                        }
                    }
                    for (int j = 0; j < camShapes.Count; j++)
                    {
                        CAMShapeTool cAMShapeTool = camShapes[j];
                        if (cAMShapeTool != null)
                        {
                            MirrorCamShape(axisForFlip, eFlipType0, cAMShapeTool);
                        }
                    }
                    for (int k = 0; k < camShapes.Count; k++)
                    {
                        CAMShapeTool cAMShapeTool2 = camShapes[k];
                        if (cAMShapeTool2 != null)
                        {
                            bool isFirstOfGroup;
                            if ((isFirstOfGroup = !list.Contains(cAMShapeTool2.CommoncutGroupId)) && cAMShapeTool2.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !CutEdgeNotCutEdgeHelper.HasCutEdge(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer()))
                            {
                                list.Add(cAMShapeTool2.CommoncutGroupId);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints = GetMirroredLeadPoints(eFlipType0, cAMShapeTool2, camShapes, wpfcamCanvas0, axisForFlip, isFirstOfGroup);
                            if (mirroredLeadPoints.Item1 && !mirroredLeadPoints.Item2.IsNullOrEmpty())
                            {
                                LeadHelper.ReplaceLeadPointsWithUndo(wpfcamCanvas0, wpfcamCanvas0.ToolPath, mirroredLeadPoints.Item2, recordUndo: false);
                            }
                            else if (!list.Contains(cAMShapeTool2.CommoncutGroupId) || CutEdgeNotCutEdgeHelper.HasCutEdge(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer()))
                            {
                                wpfcamCanvas0.ToolPath.DeleteAllLeadsOfCamShape(cAMShapeTool2);
                            }
                        }
                    }
                    wpfcamCanvas0.DataModel.ActiveLayer.DeleteAll();
                    wpfcamCanvas0.DataModel.ActiveLayer.AddObject([.. camShapes.Cast<IDrawObject>()]);
                    wpfcamCanvas0.ToolPath.UpdateToolPathDrawing();
                }
                if (!wpfcamCanvas0.RemnantShapes.IsNullOrEmpty())
                {
                    List<RemnantTool> remnants = [.. wpfcamCanvas0.RemnantShapes];
                    for (int l = 0; l < remnants.Count; l++)
                    {
                        RemnantTool remnantTool = remnants[l];
                        if (remnantTool != null)
                        {
                            MirrorDrawingObject(axisForFlip, eFlipType0, remnantTool);
                            Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints2 = GetMirroredLeadPoints(remnantTool, wpfcamCanvas0);
                            if (mirroredLeadPoints2.Item1 && !mirroredLeadPoints2.Item2.IsNullOrEmpty())
                            {
                                LeadHelper.ReplaceLeadPointsWithUndo(wpfcamCanvas0, wpfcamCanvas0.ToolPath, mirroredLeadPoints2.Item2, recordUndo: false);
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
                    List<TextMarkTool> textMarks = [.. wpfcamCanvas0.RemanantMarkingTexts];
                    UnitPoint center = RectangleHelper.RectangleCenterPoint(rectangle);
                    MirrorRemnantMarkText(axisForFlip, eFlipType0, textMarks);
                }
            });
            wpfcamCanvas0.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoWholeSheet(fileName));
        }

        public static void MirrorCamShape(double axisForFlip, CommonEnums.EFlipType eFlipType0, CAMShapeTool? camshapeTool0)
        {
            if (camshapeTool0 == null)
            {
                return;
            }
            camshapeTool0.UpdateMeasurementsAndLocation();
            MirrorCloseShape(axisForFlip, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), eFlipType0);
            CloseShapeTool outerShape = camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer();
            if (outerShape.TopBevelCloseShape is { } topBevelCloseShape)
            {
                MirrorCloseShape(axisForFlip, topBevelCloseShape, eFlipType0);
            }
            if (outerShape.BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                MirrorCloseShape(axisForFlip, bottomBevelCloseShape, eFlipType0);
            }
            camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.ForEach(contour =>
            {
                MirrorCloseShape(axisForFlip, contour, eFlipType0);
                if (contour.TopBevelCloseShape != null)
                {
                    MirrorCloseShape(axisForFlip, contour.TopBevelCloseShape, eFlipType0);
                }
                if (contour.BottomBevelCloseShape != null)
                {
                    MirrorCloseShape(axisForFlip, contour.BottomBevelCloseShape, eFlipType0);
                }
            });
            camshapeTool0.CAMShapeParam.MarkingShapes.ForEach(contour2 =>
            {
                MirrorCloseShape(axisForFlip, contour2, eFlipType0);
            });
            camshapeTool0.CAMShapeParam.OpenShapes.ForEach(contour3 =>
            {
                MirrorCloseShape(axisForFlip, contour3, eFlipType0);
            });
            MirrorDrawingObjects(axisForFlip, camshapeTool0.CAMShapeParam.CommonCutObjects, eFlipType0);
            if (!camshapeTool0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camshapeTool0.CAMShapeParam.ConnectionDataContainer.Mirror(axisForFlip, eFlipType0);
            }
            camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().InvalidateContourRegion();
            camshapeTool0.UpdateMeasurementsAndLocation();
        }

        public static void MirrorRemnantMarkText(double axisForFlip, CommonEnums.EFlipType eFlipType0, IReadOnlyList<TextMarkTool> textMarks)
        {
            if (textMarks.IsNullOrEmpty())
            {
                return;
            }
            foreach (TextMarkTool item in textMarks)
            {
                if (eFlipType0 == CommonEnums.EFlipType.YFlip)
                {
                    RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(item.TextMarkToolParam.TextMarkCloseShapes.Cast<IDrawObject>().ToList());
                    UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
                    List<CloseShapeTool> closeShapes = [];
                    item.TextMarkToolParam.TextMarkCloseShapes.ForEach(closeShape =>
                    {
                        closeShapes.Add((CloseShapeTool)closeShape.Clone());
                    });
                    foreach (CloseShapeTool otherCloseShape in closeShapes)
                    {
                        MirrorCloseShape(axisForFlip, otherCloseShape, eFlipType0);
                        otherCloseShape.UpdateMeasurementsAndLocation();
                    }
                    RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(closeShapes.Cast<IDrawObject>().ToList());
                    UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
                    UnitPoint offSet = otherUnitPoint - unitPoint;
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
                    MirrorCloseShape(axisForFlip, textMarkCloseShape2, eFlipType0);
                    textMarkCloseShape2.UpdateMeasurementsAndLocation();
                }
            }
        }

        public static void MirrorCamShapeV2(double axisForFlip, CommonEnums.EFlipType eFlipType0, CAMShapeTool? camshapeTool0)
        {
            if (camshapeTool0 == null)
            {
                return;
            }
            camshapeTool0.UpdateMeasurementsAndLocation();
            MirrorCloseShape(axisForFlip, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), eFlipType0);
            CloseShapeTool outerShape = camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer();
            if (outerShape.TopBevelCloseShape is { } topBevelCloseShape)
            {
                MirrorCloseShape(axisForFlip, topBevelCloseShape, eFlipType0);
            }
            if (outerShape.BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                MirrorCloseShape(axisForFlip, bottomBevelCloseShape, eFlipType0);
            }
            camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.ForEach(contour =>
            {
                MirrorCloseShape(axisForFlip, contour, eFlipType0);
                if (contour.TopBevelCloseShape != null)
                {
                    MirrorCloseShape(axisForFlip, contour.TopBevelCloseShape, eFlipType0);
                }
                if (contour.BottomBevelCloseShape != null)
                {
                    MirrorCloseShape(axisForFlip, contour.BottomBevelCloseShape, eFlipType0);
                }
            });
            List<CloseShapeTool> list = [.. camshapeTool0.CAMShapeParam.MarkingShapes.Where(contour2 => string.IsNullOrEmpty(contour2.MarkingGroupId))];
            list.ForEach(contour3 =>
            {
                MirrorCloseShape(axisForFlip, contour3, eFlipType0);
            });
            MirrorMarkingGroups(camshapeTool0, axisForFlip, eFlipType0);
            camshapeTool0.CAMShapeParam.OpenShapes.ForEach(contour4 =>
            {
                MirrorCloseShape(axisForFlip, contour4, eFlipType0);
            });
            MirrorDrawingObjects(axisForFlip, camshapeTool0.CAMShapeParam.CommonCutObjects, eFlipType0);
            if (!camshapeTool0.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camshapeTool0.CAMShapeParam.ConnectionDataContainer.Mirror(axisForFlip, eFlipType0);
            }
            camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().InvalidateContourRegion();
            camshapeTool0.UpdateMeasurementsAndLocation();
        }

        private static void MirrorMarkingGroups(CAMShapeTool camShape, double axisForFlip, CommonEnums.EFlipType eFlipType)
        {
            try
            {
                IEnumerable<IGrouping<string, IDrawObject>> enumerable = from IDrawObject drawObject2 in camShape.CAMShapeParam.MarkingShapes
                                                                         where !string.IsNullOrEmpty(drawObject2.MarkingGroupId)
                                                                         group drawObject2 by drawObject2.MarkingGroupId;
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
                    List<CloseShapeTool> closeShapes = [];
                    list.ForEach(drawObject =>
                    {
                        if (drawObject.Clone() is CloseShapeTool closeShapeClone)
                        {
                            closeShapes.Add(closeShapeClone);
                        }
                    });
                    foreach (CloseShapeTool closeShape in closeShapes)
                    {
                        MirrorCloseShape(axisForFlip, closeShape, eFlipType);
                        closeShape.UpdateMeasurementsAndLocation();
                    }
                    RectangleF boundingRectangle2 = RectangleHelper.GetBoundingRectangle(closeShapes.Cast<IDrawObject>().ToList());
                    UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle2);
                    UnitPoint offSet = otherUnitPoint - unitPoint;
                    foreach (CloseShapeTool otherCloseShape in list.Cast<CloseShapeTool>().ToList())
                    {
                        if (eFlipType != CommonEnums.EFlipType.XFlip)
                        {
                            MirrorCloseShapeForHorizontal(otherCloseShape, unitPoint);
                        }
                        otherCloseShape.Move(offSet);
                        otherCloseShape.UpdateMeasurementsAndLocation();
                    }
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        public static void MirrorCloseShape(double axisForFlip, CloseShapeTool closeShape, CommonEnums.EFlipType eFlipType0)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            MirrorDrawingObjects(axisForFlip, closeShape.CloseShapeParam.DrawingObjects, eFlipType0);
            closeShape.ForceUpdate();
        }

        public static void MirrorCloseShapeForHorizontal(CloseShapeTool closeShape, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            MirrorDrawingObjectsForHorizontal(closeShape.CloseShapeParam.DrawingObjects, unitPoint);
            closeShape.ForceUpdate();
        }

        public static void MirrorDrawingObjects(IReadOnlyList<IDrawObject> drawObjects, CommonEnums.EFlipType eFlipType0, RectangleF rectangleF)
        {
            double axisForFlip = GetAxisForFlip(eFlipType0, rectangleF);
            MirrorDrawingObjects(axisForFlip, drawObjects, eFlipType0);
        }

        public static void MirrorDrawingObjects(double axisForFlip, IReadOnlyList<IDrawObject> drawObjects, CommonEnums.EFlipType eFlipType0)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
            {
                MirrorDrawingObject(axisForFlip, eFlipType0, item);
            }
        }

        public static void MirrorDrawingObjectsForHorizontal(IReadOnlyList<IDrawObject> drawObjects, UnitPoint unitPoint)
        {
            CanvasCommandHelper.HandleFlipForCADV2(drawObjects, unitPoint);
        }

        public static void MirrorDrawingObject(double axisForFlip, CommonEnums.EFlipType eFlipType0, IDrawObject? drawObject)
        {
            if (drawObject == null)
            {
                return;
            }
            if (drawObject is JoinTool)
            {
                if (drawObject is JoinTool { JointToolParameter: not null } joinTool && !joinTool.JointToolParameter.DrawingObjects.IsNullOrEmpty())
                {
                    for (int i = 0; i < joinTool.JointToolParameter.DrawingObjects.Count; i++)
                    {
                        MirrorDrawingObject(axisForFlip, eFlipType0, joinTool.JointToolParameter.DrawingObjects[i]);
                    }
                }
            }
            else if (drawObject is InsertTool)
            {
                if (drawObject is InsertTool { InsertParam: not null } insertTool && !insertTool.InsertParam.InsertObjects.IsNullOrEmpty())
                {
                    for (int j = 0; j < insertTool.InsertParam.InsertObjects.Count; j++)
                    {
                        MirrorDrawingObject(axisForFlip, eFlipType0, insertTool.InsertParam.InsertObjects[j]);
                    }
                }
            }
            else if (drawObject is ArcTool arcTool2)
            {
                UnitPoint[] array = drawObject.ShapeParam.Points;
                UnitPoint[] unitPoints = new UnitPoint[array.Length];
                ArcTool? arcTool = arcTool2;
                if (arcTool.ArcParam.ClockWise)
                {
                    array = [.. array.Reverse()];
                }
                for (int k = 0; k < array.Length; k++)
                {
                    UnitPoint unitPoint = (eFlipType0 != CommonEnums.EFlipType.XFlip) ? new UnitPoint(array[k].XWhole, axisForFlip) : new UnitPoint(axisForFlip, array[k].YWhole);
                    ref UnitPoint reference = ref unitPoints[array.Length - k - 1];
                    reference = PointHelper.GetRotatedPoint(array[k], unitPoint, 180.0);
                }
                drawObject.ShapeParam.Points = unitPoints;
            }
            else
            {
                UnitPoint[] points = drawObject.ShapeParam.Points;
                UnitPoint[] otherPoints = new UnitPoint[points.Length];
                for (int l = 0; l < points.Length; l++)
                {
                    UnitPoint secondUnitPoint = (eFlipType0 != CommonEnums.EFlipType.XFlip) ? new UnitPoint(points[l].XWhole, axisForFlip) : new UnitPoint(axisForFlip, points[l].YWhole);
                    ref UnitPoint reference2 = ref otherPoints[l];
                    reference2 = PointHelper.GetRotatedPoint(points[l], secondUnitPoint, 180.0);
                }
                drawObject.ShapeParam.Points = otherPoints;
            }
        }

        public static List<UnitPoint> MirrorPoints(IReadOnlyList<UnitPoint> unitPoints, CommonEnums.EFlipType eFlipType0, RectangleF rectangleF)
        {
            double axisForFlip = GetAxisForFlip(eFlipType0, rectangleF);
            ArgumentNullException.ThrowIfNull(unitPoints);
            UnitPoint[] array = new UnitPoint[unitPoints.Count];
            for (int i = 0; i < unitPoints.Count; i++)
            {
                UnitPoint secondUnitPoint = (eFlipType0 != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoints[i].XWhole, axisForFlip) : new UnitPoint(axisForFlip, unitPoints[i].YWhole);
                ref UnitPoint reference = ref array[i];
                reference = PointHelper.GetRotatedPoint(unitPoints[i], secondUnitPoint, 180.0);
            }
            return [.. array];
        }

        public static UnitPoint MirrorPoint(UnitPoint unitPoint, CommonEnums.EFlipType eFlipType0, double axisForFlip)
        {
            return PointHelper.GetRotatedPoint(secondUnitPoint: (eFlipType0 != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoint.XWhole, axisForFlip) : new UnitPoint(axisForFlip, unitPoint.YWhole), firstUnitPoint: unitPoint, degree: 180.0);
        }

        public static double GetAxisForFlip(CommonEnums.EFlipType eFlipType0, RectangleF rectangleF)
        {
            PointF location = rectangleF.Location;
            return eFlipType0 == CommonEnums.EFlipType.XFlip
                ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + rectangleF.Width, location.Y)).X
                : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + rectangleF.Height)).Y;
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetMirroredLeadPoints(CommonEnums.EFlipType eFlipType0, CAMShapeTool camshapeTool0, List<CAMShapeTool> camShapes, CamCanvas wpfcamCanvas0, double axisForFlip = -1.0, bool isFirstOfGroup = true)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ToolPath toolPath = wpfcamCanvas0.ToolPath;
            if (toolPath.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            Configuration configurationSettings = wpfcamCanvas0.ConfigurationSettings;
            camShapes = [.. camShapes.Where(cAMShapeTool => cAMShapeTool.UniqueID != camshapeTool0.UniqueID)];
            bool allowValidation = true;
            int num = -1;
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            List<LeadPoint> list = [.. toolPath.FindAllLeadPoint(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer())];
            foreach (LeadPoint item in list)
            {
                num = toolPath.IndexOf(item);
                LeadPoint? leadPoint = null;
                if (num != -1)
                {
                    leadPoint = toolPath[num];
                }
                if (leadPoint is not null and LastCutCloseShapeLeadPoint)
                {
                    LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint2 = leadPoint as LastCutCloseShapeLeadPoint;
                    LeadPoint? transformedLastCutLead = LastCutCloseShapeLeadPoint.CreateTransformedLastCutLead(camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), ShapeHelper.CloneCloseShapeWithSameId(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), includeBevels: true), configurationSettings, allowIntersection: false, camShapes, lastCutCloseShapeLeadPoint2);
                    if (transformedLastCutLead == null)
                    {
                        return result;
                    }
                    transformedLastCutLead.SetLeadObject();
                    dictionary.Add(num, transformedLastCutLead);
                }
                else if (leadPoint is not null and MicroJointCloseShapeLeadPoint)
                {
                    LeadPoint? transformedMicroJointLead = MicroJointCloseShapeLeadPoint.CreateTransformedMicroJointLead(camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), configurationSettings, isCopy: false, camShapes);
                    if (transformedMicroJointLead == null)
                    {
                        return result;
                    }
                    LeadHelper.KeepEditedMicroJointsOnly(leadPoint, transformedMicroJointLead);
                    transformedMicroJointLead.SetLeadObject();
                    _ = dictionary.TryAdd(num, transformedMicroJointLead);
                }
                else if (leadPoint is not null and CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    CutEdgeNotCutEdgeCloseShapeLeadPoint? cutEdgeNotCutEdgeCloseShapeLeadPoint = leadPoint as CutEdgeNotCutEdgeCloseShapeLeadPoint;
                    LeadPoint? otherLeadPoint = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), ShapeHelper.CloneCloseShapeWithSameId(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), includeBevels: true), configurationSettings, ignoreIntersection: false, camShapes, cutEdgeNotCutEdgeCloseShapeLeadPoint);
                    if (otherLeadPoint == null)
                    {
                        return result;
                    }
                    otherLeadPoint.SetLeadObject();
                    _ = dictionary.TryAdd(num, otherLeadPoint);
                }
                else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                {
                    if (isFirstOfGroup)
                    {
                        UnitPoint liloPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints[0].LiloPointOnShape;
                        if (autoOrderedCommonCutCloseShapeLeadPoint.IsSliceCut)
                        {
                            liloPointOnShape = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints.Last().LiloPointOnShape;
                        }
                        liloPointOnShape = GetMirroredPoint(liloPointOnShape, axisForFlip, eFlipType0);
                        _ = LeadHelper.MirrorLeadPoint(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), camshapeTool0, liloPointOnShape, wpfcamCanvas0, isInnerContour: false, ref allowValidation);
                    }
                }
                else
                {
                    if (leadPoint == null)
                    {
                        continue;
                    }
                    if (LeadPoint.IsOuterLeadWithSideBevelTransition(leadPoint) && leadPoint is OuterCloseShapeLeadPoint)
                    {
                        LeadPoint? transformedOuterLead = OuterCloseShapeLeadPoint.CreateTransformedOuterLead(camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), configurationSettings, camShapes);
                        if (transformedOuterLead != null)
                        {
                            transformedOuterLead.SetLeadObject();
                            dictionary.Add(num, transformedOuterLead);
                            continue;
                        }
                        return result;
                    }
                    UnitPoint mirroredPoint = GetMirroredPoint(leadPoint.LiloPointOnShape, axisForFlip, eFlipType0);
                    LeadPointValidityInput leadPointValidityInput2 = new(allowValidation);
                    double hitWidth = wpfcamCanvas0.CoOrdinateSys.GetHitWidth();
                    if (hitWidth > 3.0)
                    {
                        hitWidth = 3.0;
                    }
                    LeadPoint? movedLeadPoint = LeadHelper.CreateMovedLeadPoint(leadPoint, camshapeTool0, mirroredPoint, toolPath, hitWidth, isInnerContour: false, camShapes, leadPointValidityInput2);
                    if (movedLeadPoint == null)
                    {
                        return result;
                    }
                    movedLeadPoint.SetLeadObject();
                    dictionary.Add(num, movedLeadPoint);
                }
            }
            if (camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape is { } topBevelCloseShape)
            {
                num = toolPath.FindIndex(leadPoint4 => leadPoint4.OriginalDrawObject != null && leadPoint4.RequireOriginalDrawObject().Id == topBevelCloseShape.Id);
                if (num != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint2 = toolPath[num] as BevelCloseShapeLeadPoint;
                    LeadPoint? transformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Top, camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), topBevelCloseShape, configurationSettings, isInner: false, camShapes, bevelCloseShapeLeadPoint2);
                    if (transformedBevelLead == null)
                    {
                        return result;
                    }
                    transformedBevelLead.SetLeadObject();
                    _ = dictionary.TryAdd(num, transformedBevelLead);
                }
            }
            if (camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                num = toolPath.FindIndex(leadPoint5 => leadPoint5.OriginalDrawObject != null && leadPoint5.RequireOriginalDrawObject().Id == bottomBevelCloseShape.Id);
                if (num != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = toolPath[num] as BevelCloseShapeLeadPoint;
                    LeadPoint? otherTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Bottom, camshapeTool0, camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer(), bottomBevelCloseShape, configurationSettings, isInner: false, camShapes, bevelCloseShapeLeadPoint);
                    if (otherTransformedBevelLead == null)
                    {
                        return result;
                    }
                    otherTransformedBevelLead.SetLeadObject();
                    _ = dictionary.TryAdd(num, otherTransformedBevelLead);
                }
            }
            foreach (CloseShapeTool closeShape in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                bool pipeZeroLeadInOut = configurationSettings.PipeZeroLeadInOut;
                list.Clear();
                list = [.. toolPath.FindAllLeadPoint(closeShape)];
                foreach (LeadPoint thirdLeadPoint in list)
                {
                    LeadPoint? firstLeadPoint = null;
                    bool flag = false;
                    if (thirdLeadPoint.FlyCutData != null)
                    {
                        configurationSettings.PipeZeroLeadInOut = true;
                        flag = true;
                        num = FindIndexForFlyCutCommand(toolPath, thirdLeadPoint);
                    }
                    else
                    {
                        num = toolPath.FindIndex(leadPoint6 => leadPoint6.OriginalDrawObject == closeShape);
                    }
                    if (num != -1)
                    {
                        firstLeadPoint = toolPath[num];
                    }
                    if (firstLeadPoint is not null and LastCutCloseShapeLeadPoint)
                    {
                        LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint = firstLeadPoint as LastCutCloseShapeLeadPoint;
                        LeadPoint? otherTransformedLastCutLead = LastCutCloseShapeLeadPoint.CreateTransformedLastCutLead(camshapeTool0, closeShape, ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true), configurationSettings, allowIntersection: true, [], lastCutCloseShapeLeadPoint);
                        if (otherTransformedLastCutLead == null)
                        {
                            return result;
                        }
                        otherTransformedLastCutLead.SetLeadObject();
                        _ = dictionary.TryAdd(num, otherTransformedLastCutLead);
                    }
                    else if (firstLeadPoint is not null and MicroJointCloseShapeLeadPoint)
                    {
                        LeadPoint? otherTransformedMicroJointLead = MicroJointCloseShapeLeadPoint.CreateTransformedMicroJointLead(camshapeTool0, closeShape, configurationSettings, isCopy: true, []);
                        if (otherTransformedMicroJointLead == null)
                        {
                            return result;
                        }
                        LeadHelper.KeepEditedMicroJointsOnly(firstLeadPoint, otherTransformedMicroJointLead);
                        otherTransformedMicroJointLead.SetLeadObject();
                        _ = dictionary.TryAdd(num, otherTransformedMicroJointLead);
                    }
                    else if (firstLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeLeadPoint)
                    {
                        LeadPoint? fourthLeadPoint = null;
                        if (!flag)
                        {
                            fourthLeadPoint = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool0, closeShape, ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true), configurationSettings, ignoreIntersection: true, camShapes, cutEdgeLeadPoint);
                        }
                        else
                        {
                            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
                            {
                                drawingObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                            }
                            List<IDrawObject> drawObjects = [.. closeShape.CloseShapeParam.DrawingObjects.Where(drawObject2 => cutEdgeLeadPoint.CutEdgeNotCutEdgeLeadPoints[0].DrawObjects.Any(drawObject => drawObject.Id == drawObject2.Id))];
                            drawObjects.ForEach(drawObject3 =>
                            {
                                drawObject3.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                            });
                            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(isSilent: true, drawObjects)
                                ?? throw new LeadPointFailedException();
                            closeShapeTool.IsOuterShape = closeShape.IsOuterShape;
                            fourthLeadPoint = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camshapeTool0, closeShape, closeShape, configurationSettings, ignoreIntersection: true, camShapes, cutEdgeLeadPoint);
                            foreach (IDrawObject drawingObject2 in closeShape.CloseShapeParam.DrawingObjects)
                            {
                                drawingObject2.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                            }
                            configurationSettings.PipeZeroLeadInOut = pipeZeroLeadInOut;
                            if (fourthLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint mirroredCutEdgeLeadPoint)
                            {
                                mirroredCutEdgeLeadPoint.FlyCutData = new FlyCutData
                                {
                                    HasLeadGeneratedByFlyCut = true
                                };
                                if (!mirroredCutEdgeLeadPoint.CutEdgeNotCutEdgeLeadPoints.IsNullOrEmpty())
                                {
                                    mirroredCutEdgeLeadPoint.CutEdgeNotCutEdgeLeadPoints.ForEach(cutEdgeNotCutEdgeLeadPoint =>
                                    {
                                        cutEdgeNotCutEdgeLeadPoint.FlyCutData = new FlyCutData
                                        {
                                            HasLeadGeneratedByFlyCut = true
                                        };
                                    });
                                }
                            }
                        }
                        if (fourthLeadPoint == null)
                        {
                            return result;
                        }
                        fourthLeadPoint.SetLeadObject();
                        _ = dictionary.TryAdd(num, fourthLeadPoint);
                    }
                    else if (firstLeadPoint != null)
                    {
                        UnitPoint mirroredPoint2 = GetMirroredPoint(firstLeadPoint.LiloPointOnShape, axisForFlip, eFlipType0);
                        LeadPointValidityInput leadPointValidityInput = new(allowValidation);
                        double cappedHitWidth = wpfcamCanvas0.CoOrdinateSys.GetHitWidth();
                        if (cappedHitWidth > 3.0)
                        {
                            cappedHitWidth = 3.0;
                        }
                        LeadPoint? otherMovedLeadPoint = LeadHelper.CreateMovedLeadPoint(firstLeadPoint, camshapeTool0, mirroredPoint2, toolPath, cappedHitWidth, isInnerContour: true, [], leadPointValidityInput);
                        if (otherMovedLeadPoint == null)
                        {
                            return result;
                        }
                        otherMovedLeadPoint.SetLeadObject();
                        _ = dictionary.TryAdd(num, otherMovedLeadPoint);
                    }
                    if (closeShape.TopBevelCloseShape != null)
                    {
                        num = toolPath.FindIndex(leadPoint7 => leadPoint7.OriginalDrawObject != null && leadPoint7.RequireOriginalDrawObject().Id == closeShape.TopBevelCloseShape.Id);
                        if (num != -1)
                        {
                            BevelCloseShapeLeadPoint? otherBevelCloseShapeLeadPoint = toolPath[num] as BevelCloseShapeLeadPoint;
                            LeadPoint? thirdTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Top, camshapeTool0, closeShape, closeShape.TopBevelCloseShape, configurationSettings, isInner: true, [], otherBevelCloseShapeLeadPoint);
                            if (thirdTransformedBevelLead == null)
                            {
                                return result;
                            }
                            thirdTransformedBevelLead.SetLeadObject();
                            _ = dictionary.TryAdd(num, thirdTransformedBevelLead);
                        }
                    }
                    if (closeShape.BottomBevelCloseShape == null)
                    {
                        continue;
                    }
                    num = toolPath.FindIndex(leadPoint8 => leadPoint8.OriginalDrawObject != null && leadPoint8.RequireOriginalDrawObject().Id == closeShape.BottomBevelCloseShape.Id);
                    if (num != -1)
                    {
                        BevelCloseShapeLeadPoint? thirdBevelCloseShapeLeadPoint = toolPath[num] as BevelCloseShapeLeadPoint;
                        LeadPoint? fourthTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Bottom, camshapeTool0, closeShape, closeShape.BottomBevelCloseShape, configurationSettings, isInner: true, [], thirdBevelCloseShapeLeadPoint);
                        if (fourthTransformedBevelLead == null)
                        {
                            return result;
                        }
                        fourthTransformedBevelLead.SetLeadObject();
                        _ = dictionary.TryAdd(num, fourthTransformedBevelLead);
                    }
                }
            }
            foreach (CloseShapeTool markingShape in camshapeTool0.CAMShapeParam.MarkingShapes)
            {
                LeadPoint? leadPoint16 = toolPath.FindLeadPoint(markingShape);
                if (leadPoint16 != null)
                {
                    if (leadPoint16.Clone() is LeadPoint leadPoint17)
                    {
                        _ = leadPoint17.Mirror(axisForFlip, eFlipType0);
                        if (!dictionary.ContainsKey(toolPath.IndexOf(leadPoint16)))
                        {
                            dictionary.Add(toolPath.IndexOf(leadPoint16), leadPoint17);
                        }
                    }
                }
            }
            foreach (CloseShapeTool openShape in camshapeTool0.CAMShapeParam.OpenShapes)
            {
                LeadPoint? leadPoint18 = toolPath.FindLeadPoint(openShape);
                if (leadPoint18 != null)
                {
                    if (leadPoint18.Clone() is LeadPoint leadPoint19)
                    {
                        _ = leadPoint19.Mirror(axisForFlip, eFlipType0);
                        dictionary.Add(toolPath.IndexOf(leadPoint18), leadPoint19);
                    }
                }
            }
            return Tuple.Create(item1: true, dictionary);
        }

        public static int FindIndexForFlyCutCommand(ToolPath toolPath0, LeadPoint thirdLeadPoint)
        {
            ArgumentNullException.ThrowIfNull(toolPath0);
            for (int i = 0; i < toolPath0.Count; i++)
            {
                LeadPoint leadPoint = toolPath0[i];
                if (thirdLeadPoint != leadPoint || leadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    continue;
                }
                if (leadPoint is not CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeLeadPoint
                    || leadPoint.OriginalDrawObject is not CloseShapeTool closeShapeTool)
                {
                    continue;
                }
                foreach (CutEdgeNotCutEdgeLeadPoint cutEdgeNotCutEdgeLeadPoint in cutEdgeLeadPoint.CutEdgeNotCutEdgeLeadPoints)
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
            ArgumentNullException.ThrowIfNull(wpfcamCanvas0);
            ToolPath toolPath = wpfcamCanvas0.ToolPath;
            if (toolPath.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            LeadPoint? leadPoint = toolPath.FindLeadPoint(remnantTool0);
            if (leadPoint == null)
            {
                return result;
            }
            NewLeadPointInput newLeadPointInput = new(remnantTool0, null, null, LeadPointValidityInput.DisableValidationConditions(), null, wpfcamCanvas0.ConfigurationSettings);
            LeadPoint? remnantLead = LeadPointFactory.CreateRemnantLead(newLeadPointInput);
            if (remnantLead == null)
            {
                return result;
            }
            dictionary.Add(toolPath.IndexOf(leadPoint), remnantLead);
            return Tuple.Create(item1: true, dictionary);
        }

        public static UnitPoint GetMirroredPoint(UnitPoint unitPoint, double axisForFlip, CommonEnums.EFlipType eFlipType0)
        {
            return PointHelper.GetRotatedPoint(secondUnitPoint: (eFlipType0 != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoint.XWhole, axisForFlip) : new UnitPoint(axisForFlip, unitPoint.YWhole), firstUnitPoint: unitPoint, degree: 180.0);
        }

    }
}
