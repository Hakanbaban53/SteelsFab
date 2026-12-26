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

        public static void MirrorWholeSheet(CommonEnums.EFlipType flipType, RectangleF rectangle, IReadOnlyList<UsedPortionTool> usedPortions, List<CAMShapeTool> camShapes, CamCanvas camCanvas)
        {
            double axisForFlip = GetAxisForFlip(flipType, rectangle);
            string fileName = SheetHelper.GetFileName();
            _ = SheetHelper.SaveSheet(camCanvas, fileName);
            ArgumentNullException.ThrowIfNull(camCanvas);
            camCanvas.DataModel.UndoRedoBuffer.ExecuteUnnotifiable(() =>
            {
                camCanvas.DataModel.UndoRedoBuffer.Clear();
                UnitPoint mirroredPoint = GetMirroredPoint(camCanvas.OriginPoint, axisForFlip, flipType);
                camCanvas.UpdateOriginPoint(mirroredPoint);
                for (int i = 0; i < usedPortions.Count; i++)
                {
                    UsedPortionTool usedPortionTool = usedPortions[i];
                    if (usedPortionTool != null)
                    {
                        MirrorCloseShape(axisForFlip, usedPortionTool.CAMShapeParam.RequireClosedShapeOuterLayer(), flipType);
                        usedPortionTool.UpdateMeasurementsAndLocation();
                    }
                }
                camCanvas.DataModel.InformerLayer.DeleteAll();
                camCanvas.DataModel.InformerLayer.AddObject([.. usedPortions.Cast<IDrawObject>()]);
                List<int> list = [];
                if (!camShapes.IsNullOrEmpty())
                {
                    LeadPoint? leadPoint = camCanvas.ToolPath.FirstOrDefault();
                    if (leadPoint is not null and OriginLeadPoint)
                    {
                        if (leadPoint.Clone() is OriginLeadPoint originLeadPoint)
                        {
                            originLeadPoint.ChangeOrigin(camCanvas.OriginPoint);
                            LeadHelper.ReplaceLeadPointWithUndo(camCanvas, camCanvas.ToolPath, leadPoint, originLeadPoint, 0);
                        }
                    }
                    for (int j = 0; j < camShapes.Count; j++)
                    {
                        CAMShapeTool cAMShapeTool = camShapes[j];
                        if (cAMShapeTool != null)
                        {
                            MirrorCamShape(axisForFlip, flipType, cAMShapeTool);
                        }
                    }
                    for (int k = 0; k < camShapes.Count; k++)
                    {
                        CAMShapeTool camShapeTool = camShapes[k];
                        if (camShapeTool != null)
                        {
                            bool isFirstOfGroup;
                            if ((isFirstOfGroup = !list.Contains(camShapeTool.CommoncutGroupId)) && camShapeTool.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !CutEdgeNotCutEdgeHelper.HasCutEdge(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()))
                            {
                                list.Add(camShapeTool.CommoncutGroupId);
                            }
                            Tuple<bool, Dictionary<int, LeadPoint>> mirroredLeadPoints = GetMirroredLeadPoints(flipType, camShapeTool, camShapes, camCanvas, axisForFlip, isFirstOfGroup);
                            if (mirroredLeadPoints.Item1 && !mirroredLeadPoints.Item2.IsNullOrEmpty())
                            {
                                LeadHelper.ReplaceLeadPointsWithUndo(camCanvas, camCanvas.ToolPath, mirroredLeadPoints.Item2, recordUndo: false);
                            }
                            else if (!list.Contains(camShapeTool.CommoncutGroupId) || CutEdgeNotCutEdgeHelper.HasCutEdge(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()))
                            {
                                camCanvas.ToolPath.DeleteAllLeadsOfCamShape(camShapeTool);
                            }
                        }
                    }
                    camCanvas.DataModel.ActiveLayer.DeleteAll();
                    camCanvas.DataModel.ActiveLayer.AddObject([.. camShapes.Cast<IDrawObject>()]);
                    camCanvas.ToolPath.UpdateToolPathDrawing();
                }
                if (!camCanvas.RemnantShapes.IsNullOrEmpty())
                {
                    List<RemnantTool> remnants = [.. camCanvas.RemnantShapes];
                    for (int l = 0; l < remnants.Count; l++)
                    {
                        RemnantTool remnantTool = remnants[l];
                        if (remnantTool != null)
                        {
                            MirrorDrawingObject(axisForFlip, flipType, remnantTool);
                            Tuple<bool, Dictionary<int, LeadPoint>> otherMirroredLeadPoints = GetMirroredLeadPoints(remnantTool, camCanvas);
                            if (otherMirroredLeadPoints.Item1 && !otherMirroredLeadPoints.Item2.IsNullOrEmpty())
                            {
                                LeadHelper.ReplaceLeadPointsWithUndo(camCanvas, camCanvas.ToolPath, otherMirroredLeadPoints.Item2, recordUndo: false);
                            }
                            else
                            {
                                camCanvas.ToolPath.DeleteAllLeadsOfRemnantShape(remnantTool);
                            }
                        }
                    }
                }
                if (!camCanvas.RemanantMarkingTexts.IsNullOrEmpty())
                {
                    List<TextMarkTool> textMarks = [.. camCanvas.RemanantMarkingTexts];
                    UnitPoint center = RectangleHelper.RectangleCenterPoint(rectangle);
                    MirrorRemnantMarkText(axisForFlip, flipType, textMarks);
                }
            });
            camCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoWholeSheet(fileName));
        }

        public static void MirrorCamShape(double axisForFlip, CommonEnums.EFlipType flipType, CAMShapeTool? camShapeTool)
        {
            if (camShapeTool == null)
            {
                return;
            }
            camShapeTool.UpdateMeasurementsAndLocation();
            MirrorCloseShape(axisForFlip, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), flipType);
            CloseShapeTool outerShape = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
            if (outerShape.TopBevelCloseShape is { } topBevelCloseShape)
            {
                MirrorCloseShape(axisForFlip, topBevelCloseShape, flipType);
            }
            if (outerShape.BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                MirrorCloseShape(axisForFlip, bottomBevelCloseShape, flipType);
            }
            camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.ForEach(contour =>
            {
                MirrorCloseShape(axisForFlip, contour, flipType);
                if (contour.TopBevelCloseShape != null)
                {
                    MirrorCloseShape(axisForFlip, contour.TopBevelCloseShape, flipType);
                }
                if (contour.BottomBevelCloseShape != null)
                {
                    MirrorCloseShape(axisForFlip, contour.BottomBevelCloseShape, flipType);
                }
            });
            camShapeTool.CAMShapeParam.MarkingShapes.ForEach(otherContour =>
            {
                MirrorCloseShape(axisForFlip, otherContour, flipType);
            });
            camShapeTool.CAMShapeParam.OpenShapes.ForEach(secondContour =>
            {
                MirrorCloseShape(axisForFlip, secondContour, flipType);
            });
            MirrorDrawingObjects(axisForFlip, camShapeTool.CAMShapeParam.CommonCutObjects, flipType);
            if (!camShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camShapeTool.CAMShapeParam.ConnectionDataContainer.Mirror(axisForFlip, flipType);
            }
            camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().InvalidateContourRegion();
            camShapeTool.UpdateMeasurementsAndLocation();
        }

        public static void MirrorRemnantMarkText(double axisForFlip, CommonEnums.EFlipType flipType, IReadOnlyList<TextMarkTool> textMarks)
        {
            if (textMarks.IsNullOrEmpty())
            {
                return;
            }
            foreach (TextMarkTool item in textMarks)
            {
                if (flipType == CommonEnums.EFlipType.YFlip)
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
                        MirrorCloseShape(axisForFlip, otherCloseShape, flipType);
                        otherCloseShape.UpdateMeasurementsAndLocation();
                    }
                    RectangleF otherBoundingRectangle = RectangleHelper.GetBoundingRectangle(closeShapes.Cast<IDrawObject>().ToList());
                    UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(otherBoundingRectangle);
                    UnitPoint offSet = otherUnitPoint - unitPoint;
                    foreach (CloseShapeTool textMarkCloseShape in item.TextMarkToolParam.TextMarkCloseShapes)
                    {
                        MirrorCloseShapeForHorizontal(textMarkCloseShape, unitPoint);
                        textMarkCloseShape.Move(offSet);
                        textMarkCloseShape.UpdateMeasurementsAndLocation();
                    }
                    continue;
                }
                foreach (CloseShapeTool otherTextMarkCloseShape in item.TextMarkToolParam.TextMarkCloseShapes)
                {
                    MirrorCloseShape(axisForFlip, otherTextMarkCloseShape, flipType);
                    otherTextMarkCloseShape.UpdateMeasurementsAndLocation();
                }
            }
        }

        public static void MirrorCamShapeV2(double axisForFlip, CommonEnums.EFlipType flipType, CAMShapeTool? camShapeTool)
        {
            if (camShapeTool == null)
            {
                return;
            }
            camShapeTool.UpdateMeasurementsAndLocation();
            MirrorCloseShape(axisForFlip, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), flipType);
            CloseShapeTool outerShape = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
            if (outerShape.TopBevelCloseShape is { } topBevelCloseShape)
            {
                MirrorCloseShape(axisForFlip, topBevelCloseShape, flipType);
            }
            if (outerShape.BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                MirrorCloseShape(axisForFlip, bottomBevelCloseShape, flipType);
            }
            camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.ForEach(contour =>
            {
                MirrorCloseShape(axisForFlip, contour, flipType);
                if (contour.TopBevelCloseShape != null)
                {
                    MirrorCloseShape(axisForFlip, contour.TopBevelCloseShape, flipType);
                }
                if (contour.BottomBevelCloseShape != null)
                {
                    MirrorCloseShape(axisForFlip, contour.BottomBevelCloseShape, flipType);
                }
            });
            List<CloseShapeTool> list = [.. camShapeTool.CAMShapeParam.MarkingShapes.Where(otherContour => string.IsNullOrEmpty(otherContour.MarkingGroupId))];
            list.ForEach(secondContour =>
            {
                MirrorCloseShape(axisForFlip, secondContour, flipType);
            });
            MirrorMarkingGroups(camShapeTool, axisForFlip, flipType);
            camShapeTool.CAMShapeParam.OpenShapes.ForEach(thirdContour =>
            {
                MirrorCloseShape(axisForFlip, thirdContour, flipType);
            });
            MirrorDrawingObjects(axisForFlip, camShapeTool.CAMShapeParam.CommonCutObjects, flipType);
            if (!camShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                camShapeTool.CAMShapeParam.ConnectionDataContainer.Mirror(axisForFlip, flipType);
            }
            camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().InvalidateContourRegion();
            camShapeTool.UpdateMeasurementsAndLocation();
        }

        private static void MirrorMarkingGroups(CAMShapeTool camShape, double axisForFlip, CommonEnums.EFlipType eFlipType)
        {
            try
            {
                IEnumerable<IGrouping<string, IDrawObject>> enumerable = from IDrawObject otherDrawObject in camShape.CAMShapeParam.MarkingShapes
                                                                         where !string.IsNullOrEmpty(otherDrawObject.MarkingGroupId)
                                                                         group otherDrawObject by otherDrawObject.MarkingGroupId;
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
                    RectangleF otherBoundingRectangle = RectangleHelper.GetBoundingRectangle(closeShapes.Cast<IDrawObject>().ToList());
                    UnitPoint otherUnitPoint = RectangleHelper.RectangleCenterPoint(otherBoundingRectangle);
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

        public static void MirrorCloseShape(double axisForFlip, CloseShapeTool closeShape, CommonEnums.EFlipType flipType)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            MirrorDrawingObjects(axisForFlip, closeShape.CloseShapeParam.DrawingObjects, flipType);
            closeShape.ForceUpdate();
        }

        public static void MirrorCloseShapeForHorizontal(CloseShapeTool closeShape, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            MirrorDrawingObjectsForHorizontal(closeShape.CloseShapeParam.DrawingObjects, unitPoint);
            closeShape.ForceUpdate();
        }

        public static void MirrorDrawingObjects(IReadOnlyList<IDrawObject> drawObjects, CommonEnums.EFlipType flipType, RectangleF rectangleF)
        {
            double axisForFlip = GetAxisForFlip(flipType, rectangleF);
            MirrorDrawingObjects(axisForFlip, drawObjects, flipType);
        }

        public static void MirrorDrawingObjects(double axisForFlip, IReadOnlyList<IDrawObject> drawObjects, CommonEnums.EFlipType flipType)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
            {
                MirrorDrawingObject(axisForFlip, flipType, item);
            }
        }

        public static void MirrorDrawingObjectsForHorizontal(IReadOnlyList<IDrawObject> drawObjects, UnitPoint unitPoint)
        {
            CanvasCommandHelper.HandleFlipForCADV2(drawObjects, unitPoint);
        }

        public static void MirrorDrawingObject(double axisForFlip, CommonEnums.EFlipType flipType, IDrawObject? drawObject)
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
                        MirrorDrawingObject(axisForFlip, flipType, joinTool.JointToolParameter.DrawingObjects[i]);
                    }
                }
            }
            else if (drawObject is InsertTool)
            {
                if (drawObject is InsertTool { InsertParam: not null } insertTool && !insertTool.InsertParam.InsertObjects.IsNullOrEmpty())
                {
                    for (int j = 0; j < insertTool.InsertParam.InsertObjects.Count; j++)
                    {
                        MirrorDrawingObject(axisForFlip, flipType, insertTool.InsertParam.InsertObjects[j]);
                    }
                }
            }
            else if (drawObject is ArcTool otherArcTool)
            {
                UnitPoint[] array = drawObject.ShapeParam.Points;
                UnitPoint[] unitPoints = new UnitPoint[array.Length];
                ArcTool? arcTool = otherArcTool;
                if (arcTool.ArcParam.ClockWise)
                {
                    array = [.. array.Reverse()];
                }
                for (int k = 0; k < array.Length; k++)
                {
                    UnitPoint unitPoint = (flipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(array[k].XWhole, axisForFlip) : new UnitPoint(axisForFlip, array[k].YWhole);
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
                    UnitPoint secondUnitPoint = (flipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(points[l].XWhole, axisForFlip) : new UnitPoint(axisForFlip, points[l].YWhole);
                    ref UnitPoint otherReference = ref otherPoints[l];
                    otherReference = PointHelper.GetRotatedPoint(points[l], secondUnitPoint, 180.0);
                }
                drawObject.ShapeParam.Points = otherPoints;
            }
        }

        public static List<UnitPoint> MirrorPoints(IReadOnlyList<UnitPoint> unitPoints, CommonEnums.EFlipType flipType, RectangleF rectangleF)
        {
            double axisForFlip = GetAxisForFlip(flipType, rectangleF);
            ArgumentNullException.ThrowIfNull(unitPoints);
            UnitPoint[] array = new UnitPoint[unitPoints.Count];
            for (int i = 0; i < unitPoints.Count; i++)
            {
                UnitPoint secondUnitPoint = (flipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoints[i].XWhole, axisForFlip) : new UnitPoint(axisForFlip, unitPoints[i].YWhole);
                ref UnitPoint reference = ref array[i];
                reference = PointHelper.GetRotatedPoint(unitPoints[i], secondUnitPoint, 180.0);
            }
            return [.. array];
        }

        public static UnitPoint MirrorPoint(UnitPoint unitPoint, CommonEnums.EFlipType flipType, double axisForFlip)
        {
            return PointHelper.GetRotatedPoint(secondUnitPoint: (flipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoint.XWhole, axisForFlip) : new UnitPoint(axisForFlip, unitPoint.YWhole), firstUnitPoint: unitPoint, degree: 180.0);
        }

        public static double GetAxisForFlip(CommonEnums.EFlipType flipType, RectangleF rectangleF)
        {
            PointF location = rectangleF.Location;
            return flipType == CommonEnums.EFlipType.XFlip
                ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + rectangleF.Width, location.Y)).X
                : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + rectangleF.Height)).Y;
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetMirroredLeadPoints(CommonEnums.EFlipType flipType, CAMShapeTool camShapeTool, List<CAMShapeTool> camShapes, CamCanvas camCanvas, double axisForFlip = -1.0, bool isFirstOfGroup = true)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(camCanvas);
            ToolPath toolPath = camCanvas.ToolPath;
            if (toolPath.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            camShapes = [.. camShapes.Where(cAMShapeTool => cAMShapeTool.UniqueID != camShapeTool.UniqueID)];
            bool allowValidation = true;
            int num = -1;
            ArgumentNullException.ThrowIfNull(camShapeTool);
            List<LeadPoint> list = [.. toolPath.FindAllLeadPoint(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer())];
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
                    LastCutCloseShapeLeadPoint? otherLastCutCloseShapeLeadPoint = leadPoint as LastCutCloseShapeLeadPoint;
                    LeadPoint? transformedLastCutLead = LastCutCloseShapeLeadPoint.CreateTransformedLastCutLead(camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), ShapeHelper.CloneCloseShapeWithSameId(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), includeBevels: true), configurationSettings, allowIntersection: false, camShapes, otherLastCutCloseShapeLeadPoint);
                    if (transformedLastCutLead == null)
                    {
                        return result;
                    }
                    transformedLastCutLead.SetLeadObject();
                    dictionary.Add(num, transformedLastCutLead);
                }
                else if (leadPoint is not null and MicroJointCloseShapeLeadPoint)
                {
                    LeadPoint? transformedMicroJointLead = MicroJointCloseShapeLeadPoint.CreateTransformedMicroJointLead(camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), configurationSettings, isCopy: false, camShapes);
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
                    LeadPoint? otherLeadPoint = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), ShapeHelper.CloneCloseShapeWithSameId(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), includeBevels: true), configurationSettings, ignoreIntersection: false, camShapes, cutEdgeNotCutEdgeCloseShapeLeadPoint);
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
                        liloPointOnShape = GetMirroredPoint(liloPointOnShape, axisForFlip, flipType);
                        _ = LeadHelper.MirrorLeadPoint(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), camShapeTool, liloPointOnShape, camCanvas, isInnerContour: false, ref allowValidation);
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
                        LeadPoint? transformedOuterLead = OuterCloseShapeLeadPoint.CreateTransformedOuterLead(camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), configurationSettings, camShapes);
                        if (transformedOuterLead != null)
                        {
                            transformedOuterLead.SetLeadObject();
                            dictionary.Add(num, transformedOuterLead);
                            continue;
                        }
                        return result;
                    }
                    UnitPoint mirroredPoint = GetMirroredPoint(leadPoint.LiloPointOnShape, axisForFlip, flipType);
                    LeadPointValidityInput otherLeadPointValidityInput = new(allowValidation);
                    double hitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
                    if (hitWidth > 3.0)
                    {
                        hitWidth = 3.0;
                    }
                    LeadPoint? movedLeadPoint = LeadHelper.CreateMovedLeadPoint(leadPoint, camShapeTool, mirroredPoint, toolPath, hitWidth, isInnerContour: false, camShapes, otherLeadPointValidityInput);
                    if (movedLeadPoint == null)
                    {
                        return result;
                    }
                    movedLeadPoint.SetLeadObject();
                    dictionary.Add(num, movedLeadPoint);
                }
            }
            if (camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape is { } topBevelCloseShape)
            {
                num = toolPath.FindIndex(secondLeadPoint => secondLeadPoint.OriginalDrawObject != null && secondLeadPoint.RequireOriginalDrawObject().Id == topBevelCloseShape.Id);
                if (num != -1)
                {
                    BevelCloseShapeLeadPoint? secondBevelCloseShapeLeadPoint = toolPath[num] as BevelCloseShapeLeadPoint;
                    LeadPoint? transformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Top, camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), topBevelCloseShape, configurationSettings, isInner: false, camShapes, secondBevelCloseShapeLeadPoint);
                    if (transformedBevelLead == null)
                    {
                        return result;
                    }
                    transformedBevelLead.SetLeadObject();
                    _ = dictionary.TryAdd(num, transformedBevelLead);
                }
            }
            if (camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                num = toolPath.FindIndex(fifthLeadPoint => fifthLeadPoint.OriginalDrawObject != null && fifthLeadPoint.RequireOriginalDrawObject().Id == bottomBevelCloseShape.Id);
                if (num != -1)
                {
                    BevelCloseShapeLeadPoint? bevelCloseShapeLeadPoint = toolPath[num] as BevelCloseShapeLeadPoint;
                    LeadPoint? otherTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Bottom, camShapeTool, camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), bottomBevelCloseShape, configurationSettings, isInner: false, camShapes, bevelCloseShapeLeadPoint);
                    if (otherTransformedBevelLead == null)
                    {
                        return result;
                    }
                    otherTransformedBevelLead.SetLeadObject();
                    _ = dictionary.TryAdd(num, otherTransformedBevelLead);
                }
            }
            foreach (CloseShapeTool closeShape in camShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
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
                        num = toolPath.FindIndex(sixthLeadPoint => sixthLeadPoint.OriginalDrawObject == closeShape);
                    }
                    if (num != -1)
                    {
                        firstLeadPoint = toolPath[num];
                    }
                    if (firstLeadPoint is not null and LastCutCloseShapeLeadPoint)
                    {
                        LastCutCloseShapeLeadPoint? lastCutCloseShapeLeadPoint = firstLeadPoint as LastCutCloseShapeLeadPoint;
                        LeadPoint? otherTransformedLastCutLead = LastCutCloseShapeLeadPoint.CreateTransformedLastCutLead(camShapeTool, closeShape, ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true), configurationSettings, allowIntersection: true, [], lastCutCloseShapeLeadPoint);
                        if (otherTransformedLastCutLead == null)
                        {
                            return result;
                        }
                        otherTransformedLastCutLead.SetLeadObject();
                        _ = dictionary.TryAdd(num, otherTransformedLastCutLead);
                    }
                    else if (firstLeadPoint is not null and MicroJointCloseShapeLeadPoint)
                    {
                        LeadPoint? otherTransformedMicroJointLead = MicroJointCloseShapeLeadPoint.CreateTransformedMicroJointLead(camShapeTool, closeShape, configurationSettings, isCopy: true, []);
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
                            fourthLeadPoint = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camShapeTool, closeShape, ShapeHelper.CloneCloseShapeWithSameId(closeShape, includeBevels: true), configurationSettings, ignoreIntersection: true, camShapes, cutEdgeLeadPoint);
                        }
                        else
                        {
                            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
                            {
                                drawingObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.NotCutEdge);
                            }
                            List<IDrawObject> drawObjects = [.. closeShape.CloseShapeParam.DrawingObjects.Where(otherDrawObject => cutEdgeLeadPoint.CutEdgeNotCutEdgeLeadPoints[0].DrawObjects.Any(drawObject => drawObject.Id == otherDrawObject.Id))];
                            drawObjects.ForEach(secondDrawObject =>
                            {
                                secondDrawObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
                            });
                            CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(isSilent: true, drawObjects)
                                ?? throw new LeadPointFailedException();
                            closeShapeTool.IsOuterShape = closeShape.IsOuterShape;
                            fourthLeadPoint = CutEdgeNotCutEdgeCloseShapeLeadPoint.MirrorCutEdgeNotCutEdgeCloseShapeLeadPoints(camShapeTool, closeShape, closeShape, configurationSettings, ignoreIntersection: true, camShapes, cutEdgeLeadPoint);
                            foreach (IDrawObject otherDrawingObject in closeShape.CloseShapeParam.DrawingObjects)
                            {
                                otherDrawingObject.ShapeParam.CutEdgeNotCutEdgeInfo.SetInfo(isAppliedAutomatically: true, CommonEnums.CutEdgeNotCutEdgeMode.CutEdge);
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
                        UnitPoint otherMirroredPoint = GetMirroredPoint(firstLeadPoint.LiloPointOnShape, axisForFlip, flipType);
                        LeadPointValidityInput leadPointValidityInput = new(allowValidation);
                        double cappedHitWidth = camCanvas.CoOrdinateSys.GetHitWidth();
                        if (cappedHitWidth > 3.0)
                        {
                            cappedHitWidth = 3.0;
                        }
                        LeadPoint? otherMovedLeadPoint = LeadHelper.CreateMovedLeadPoint(firstLeadPoint, camShapeTool, otherMirroredPoint, toolPath, cappedHitWidth, isInnerContour: true, [], leadPointValidityInput);
                        if (otherMovedLeadPoint == null)
                        {
                            return result;
                        }
                        otherMovedLeadPoint.SetLeadObject();
                        _ = dictionary.TryAdd(num, otherMovedLeadPoint);
                    }
                    if (closeShape.TopBevelCloseShape != null)
                    {
                        num = toolPath.FindIndex(seventhLeadPoint => seventhLeadPoint.OriginalDrawObject != null && seventhLeadPoint.RequireOriginalDrawObject().Id == closeShape.TopBevelCloseShape.Id);
                        if (num != -1)
                        {
                            BevelCloseShapeLeadPoint? otherBevelCloseShapeLeadPoint = toolPath[num] as BevelCloseShapeLeadPoint;
                            LeadPoint? thirdTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Top, camShapeTool, closeShape, closeShape.TopBevelCloseShape, configurationSettings, isInner: true, [], otherBevelCloseShapeLeadPoint);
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
                    num = toolPath.FindIndex(eighthLeadPoint => eighthLeadPoint.OriginalDrawObject != null && eighthLeadPoint.RequireOriginalDrawObject().Id == closeShape.BottomBevelCloseShape.Id);
                    if (num != -1)
                    {
                        BevelCloseShapeLeadPoint? thirdBevelCloseShapeLeadPoint = toolPath[num] as BevelCloseShapeLeadPoint;
                        LeadPoint? fourthTransformedBevelLead = BevelCloseShapeLeadPoint.CreateTransformedBevelLead(BevelCuttingType.Bottom, camShapeTool, closeShape, closeShape.BottomBevelCloseShape, configurationSettings, isInner: true, [], thirdBevelCloseShapeLeadPoint);
                        if (fourthTransformedBevelLead == null)
                        {
                            return result;
                        }
                        fourthTransformedBevelLead.SetLeadObject();
                        _ = dictionary.TryAdd(num, fourthTransformedBevelLead);
                    }
                }
            }
            foreach (CloseShapeTool markingShape in camShapeTool.CAMShapeParam.MarkingShapes)
            {
                LeadPoint? ninthLeadPoint = toolPath.FindLeadPoint(markingShape);
                if (ninthLeadPoint != null)
                {
                    if (ninthLeadPoint.Clone() is LeadPoint tenthLeadPoint)
                    {
                        _ = tenthLeadPoint.Mirror(axisForFlip, flipType);
                        if (!dictionary.ContainsKey(toolPath.IndexOf(ninthLeadPoint)))
                        {
                            dictionary.Add(toolPath.IndexOf(ninthLeadPoint), tenthLeadPoint);
                        }
                    }
                }
            }
            foreach (CloseShapeTool openShape in camShapeTool.CAMShapeParam.OpenShapes)
            {
                LeadPoint? eleventhLeadPoint = toolPath.FindLeadPoint(openShape);
                if (eleventhLeadPoint != null)
                {
                    if (eleventhLeadPoint.Clone() is LeadPoint twelfthLeadPoint)
                    {
                        _ = twelfthLeadPoint.Mirror(axisForFlip, flipType);
                        dictionary.Add(toolPath.IndexOf(eleventhLeadPoint), twelfthLeadPoint);
                    }
                }
            }
            return Tuple.Create(item1: true, dictionary);
        }

        public static int FindIndexForFlyCutCommand(ToolPath toolPath, LeadPoint thirdLeadPoint)
        {
            ArgumentNullException.ThrowIfNull(toolPath);
            for (int i = 0; i < toolPath.Count; i++)
            {
                LeadPoint leadPoint = toolPath[i];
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
                            return toolPath.IndexOf(leadPoint);
                        }
                    }
                }
            }
            return -1;
        }

        public static Tuple<bool, Dictionary<int, LeadPoint>> GetMirroredLeadPoints(RemnantTool remnantTool, CamCanvas camCanvas)
        {
            Dictionary<int, LeadPoint> dictionary = [];
            Tuple<bool, Dictionary<int, LeadPoint>> result = Tuple.Create(item1: false, new Dictionary<int, LeadPoint>());
            ArgumentNullException.ThrowIfNull(camCanvas);
            ToolPath toolPath = camCanvas.ToolPath;
            if (toolPath.Count < 2)
            {
                return Tuple.Create(item1: true, dictionary);
            }
            LeadPoint? leadPoint = toolPath.FindLeadPoint(remnantTool);
            if (leadPoint == null)
            {
                return result;
            }
            NewLeadPointInput newLeadPointInput = new(remnantTool, null, null, LeadPointValidityInput.DisableValidationConditions(), null, camCanvas.ConfigurationSettings);
            LeadPoint? remnantLead = LeadPointFactory.CreateRemnantLead(newLeadPointInput);
            if (remnantLead == null)
            {
                return result;
            }
            dictionary.Add(toolPath.IndexOf(leadPoint), remnantLead);
            return Tuple.Create(item1: true, dictionary);
        }

        public static UnitPoint GetMirroredPoint(UnitPoint unitPoint, double axisForFlip, CommonEnums.EFlipType flipType)
        {
            return PointHelper.GetRotatedPoint(secondUnitPoint: (flipType != CommonEnums.EFlipType.XFlip) ? new UnitPoint(unitPoint.XWhole, axisForFlip) : new UnitPoint(axisForFlip, unitPoint.YWhole), firstUnitPoint: unitPoint, degree: 180.0);
        }

    }
}
