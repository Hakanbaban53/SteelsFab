using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class DeleteLegacyPartConnectionCommand : BaseCommand
    {
        public DeleteLegacyPartConnectionCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus();
            if (commandSenderType == CommandEnums.CommandSenderType.MouseDown && CurrentCanvas is CamCanvas canvas)
            {
                DeleteLegacyConnectionAt(canvas, mousePoint);
                canvas.DoInvalidate();
            }
        }

        public override void ShowCommandStatus()
        {
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "CLICK_ON_CONNECTION_TO_DELETE"));
        }

        private static void DeleteLegacyConnectionAt(CamCanvas canvas, UnitPoint mousePoint)
        {
            CAMShapeTool? cAMShapeTool = FindPartAt(canvas, mousePoint);
            if (cAMShapeTool == null)
            {
                return;
            }
            IPartInfo? partInfo = canvas.PartsCollection.FirstOrDefault(info => Equals(info.Data, cAMShapeTool.Data));
            if (partInfo is not ConnectedPartInfo connectedPartInfo)
            {
                return;
            }
            double rotationAngle = cAMShapeTool.RotationAngle;
            _ = cAMShapeTool.BoundingBox;
            List<CAMShapeTool> camShapes = [];
            connectedPartInfo.RealCamShapes.ForEach(camshapeTool_0 =>
            {
                camShapes.Add((CAMShapeTool)camshapeTool_0.Clone());
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(camShapes);
            UnitPoint referencePoint = default;
            ref UnitPoint reference = ref referencePoint;
            reference = new UnitPoint(boundingRectangle.Left + (boundingRectangle.Width / 2.0), boundingRectangle.Top + (boundingRectangle.Height / 2.0));
            camShapes.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.RotateShape(rotationAngle, referencePoint);
            });
            camShapes.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.UpdateMeasurementsAndLocation();
            });
            boundingRectangle = RectangleHelper.GetBoundingRectangle(camShapes);
            UnitPoint unitPoint = default;
            ref UnitPoint reference2 = ref unitPoint;
            reference2 = new UnitPoint(cAMShapeTool.BoundingBox.Left - boundingRectangle.Left, cAMShapeTool.BoundingBox.Top - boundingRectangle.Top);
            camShapes.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.MoveShape(unitPoint);
            });
            camShapes.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.UpdateMeasurementsAndLocation();
            });
            List<LineTool> lines = connectedPartInfo.Lines;
            List<LineTool> otherLines = [];
            lines.ForEach(lineTool_0 =>
            {
                otherLines.Add((LineTool)lineTool_0.Clone());
            });
            otherLines.ForEach(lineTool_0 =>
            {
                lineTool_0.RotateShape(rotationAngle, referencePoint);
            });
            otherLines.ForEach(lineTool_0 =>
            {
                lineTool_0.Move(unitPoint);
            });
            LineTool? lineTool = otherLines.FirstOrDefault(lineTool_0 => lineTool_0.PointInObject(canvas, mousePoint));
            if (lineTool == null)
            {
                return;
            }
            int num = otherLines.IndexOf(lineTool);
            if (num % 2 != 0)
            {
                num--;
            }
            if (num + 1 >= otherLines.Count)
            {
                return;
            }
            otherLines.RemoveRange(num, 2);
            List<CAMShapeTool> list = ConnectPartCommandHelper.DeletePartConnection(cAMShapeTool, connectedPartInfo);
            if (list.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> otherCamShapes = RejoinRemainingConnections(canvas, list, otherLines);
            if (otherCamShapes.Count > 0)
            {
                for (int index = 0; index < otherCamShapes.Count; index++)
                {
                    CutEdgeNotCutEdgeHelper.RemoveAll(otherCamShapes[index]);
                }
            }
            ToolPath toolPath = canvas.ToolPath;
            int leadPointIndex = toolPath.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (leadPointIndex != -1)
            {
                toolPath.RemoveAt(leadPointIndex);
            }
            canvas.DataModel.DeleteObject(cAMShapeTool);
            canvas.DataModel.AddObjects(canvas.DataModel.ActiveLayer, [.. otherCamShapes]);
            otherCamShapes.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.IsSelected = false;
            });
            canvas.DataModel.RemoveSelectedObjects();
            canvas.DoInvalidate();
            canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private static CAMShapeTool? FindPartAt(CamCanvas wPFCamCanvas, UnitPoint unitPoint)
        {
            for (int i = 0; i < wPFCamCanvas.DataModel.DrawingObjects.Count; i++)
            {
                if (wPFCamCanvas.DataModel.DrawingObjects[i] is not CAMShapeTool cAMShapeTool)
                {
                    continue;
                }
                CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                for (int j = 0; j < closedShapeOuterLayer.CloseShapeParam.DrawingObjects.Count; j++)
                {
                    IDrawObject drawObject = closedShapeOuterLayer.CloseShapeParam.DrawingObjects[j];
                    if (drawObject.PointInObject(wPFCamCanvas, unitPoint))
                    {
                        return cAMShapeTool;
                    }
                }
            }
            return null;
        }

        private static IDrawObject? FindBoundaryAt(CamCanvas canvas, CAMShapeTool part, UnitPoint position)
        {
            return part.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects
                .FirstOrDefault(edge => edge.PointInObject(canvas, position));
        }

        private static List<CAMShapeTool> RejoinRemainingConnections(CamCanvas camCanvas, List<CAMShapeTool> camShapes, List<LineTool> lines)
        {
            List<CAMShapeTool> list = [];
            while (camShapes.Count > 0)
            {
                CAMShapeTool camShape = camShapes[0];
                camShapes.RemoveAt(0);
                List<CAMShapeTool> otherCamShapes = [(CAMShapeTool)camShape.Clone()];
                List<LineTool> otherLines = [];
                for (int i = 0; i + 1 < lines.Count; i += 2)
                {
                    LineTool lineTool = lines[i];
                    LineTool line = lines[i + 1];
                    if (lineTool == null || line == null)
                    {
                        break;
                    }
                    bool flag = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(lineTool.LineParam.StartPoint);
                    UnitPoint unitPoint_ = lineTool.LineParam.StartPoint;
                    if (!flag)
                    {
                        flag = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(lineTool.LineParam.EndPoint);
                        unitPoint_ = lineTool.LineParam.EndPoint;
                    }
                    if (!flag)
                    {
                        continue;
                    }
                    int num = -1;
                    for (num = 0; num < camShapes.Count; num++)
                    {
                        CAMShapeTool cAMShapeTool = camShapes[num];
                        bool isPointOnOrInside = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(line.LineParam.StartPoint);
                        UnitPoint unitPoint = line.LineParam.StartPoint;
                        if (!isPointOnOrInside)
                        {
                            isPointOnOrInside = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(line.LineParam.EndPoint);
                            unitPoint = line.LineParam.EndPoint;
                        }
                        if (isPointOnOrInside)
                        {
                            if (!camShape.PointInObject(camCanvas, lineTool.LineParam.StartPoint))
                            {
                                (line, lineTool) = (lineTool, line);
                            }
                            CAMShapeTool? cAMShapeTool2 = RejoinParts(camCanvas, camShape, cAMShapeTool, lineTool, line, unitPoint_, unitPoint);
                            if (cAMShapeTool2 != null)
                            {
                                otherCamShapes.Add((CAMShapeTool)cAMShapeTool.Clone());
                                otherLines.Add(lineTool);
                                otherLines.Add(line);
                                camShape = cAMShapeTool2;
                                camShapes.RemoveAt(num);
                                num--;
                                lines.RemoveAt(i);
                                lines.RemoveAt(i);
                                i = -2;
                                break;
                            }
                        }
                    }
                }
                list.Add(camShape);
                if (!camCanvas.PartsCollection.Any(partInfo => Equals(partInfo.Data, camShape.Data)))
                {
                    ConnectedPartInfo connectedPart = PartPanelHelper.CreateConnectedPart((CAMShapeTool)camShape.Clone(), otherCamShapes, otherLines, camCanvas);
                    connectedPart.NestedParts = 1;
                    CommonCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        camCanvas.PartsCollection.Add(connectedPart);
                    });
                }
            }
            return list;
        }

        private static CAMShapeTool? RejoinParts(CamCanvas canvas, CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, LineTool firstLine, LineTool secondLine, UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            IDrawObject? drawObject = FindBoundaryAt(canvas, firstCamShape, firstUnitPoint);
            IDrawObject? boundaryAt = FindBoundaryAt(canvas, secondCamShape, secondUnitPoint);
            if (drawObject != null && boundaryAt != null)
            {
                List<IDrawObject> drawObjects = ConnectPartCommandHelper.UpdateShape(firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer(), drawObject, firstLine, secondLine);
                firstCamShape.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
                {
                    drawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                });
                List<IDrawObject> otherDrawObjects = ConnectPartCommandHelper.UpdateShape(secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer(), boundaryAt, secondLine, firstLine);
                secondCamShape.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
                {
                    otherDrawObjects.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                });
                drawObjects.AddRange(otherDrawObjects);
                drawObjects.Add(firstLine);
                drawObjects.Add(secondLine);
                List<CloseShapeTool> markingShapes = [.. firstCamShape.CAMShapeParam.MarkingShapes, .. secondCamShape.CAMShapeParam.MarkingShapes];
                List<CloseShapeTool> openShapes = [.. firstCamShape.CAMShapeParam.OpenShapes, .. secondCamShape.CAMShapeParam.OpenShapes];
                List<IDrawObject> commonCutObjects = [.. firstCamShape.CAMShapeParam.CommonCutObjects, .. secondCamShape.CAMShapeParam.CommonCutObjects];
                List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(drawObjects);
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, markingShapes, openShapes, commonCutObjects);
                if (cAMShapeTool == null)
                {
                    return null;
                }
                cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
                cAMShapeTool.DrawingFillColor = firstCamShape.DrawingFillColor;
                string fileName = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
                _ = new CCAImportExport().Save([cAMShapeTool], fileName);
                return cAMShapeTool;
            }
            return null;
        }

    }
}
