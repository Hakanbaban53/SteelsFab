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
            List<CAMShapeTool> list_0 = [];
            connectedPartInfo.RealCamShapes.ForEach(camshapeTool_0 =>
            {
                list_0.Add((CAMShapeTool)camshapeTool_0.Clone());
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
            UnitPoint referencePoint = default;
            ref UnitPoint reference = ref referencePoint;
            reference = new UnitPoint(boundingRectangle.Left + (boundingRectangle.Width / 2.0), boundingRectangle.Top + (boundingRectangle.Height / 2.0));
            list_0.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.RotateShape(rotationAngle, referencePoint);
            });
            list_0.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.UpdateMeasurementsAndLocation();
            });
            boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
            UnitPoint unitPoint = default;
            ref UnitPoint reference2 = ref unitPoint;
            reference2 = new UnitPoint(cAMShapeTool.BoundingBox.Left - boundingRectangle.Left, cAMShapeTool.BoundingBox.Top - boundingRectangle.Top);
            list_0.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.MoveShape(unitPoint);
            });
            list_0.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.UpdateMeasurementsAndLocation();
            });
            List<LineTool> lines = connectedPartInfo.Lines;
            List<LineTool> list_1 = [];
            lines.ForEach(lineTool_0 =>
            {
                list_1.Add((LineTool)lineTool_0.Clone());
            });
            list_1.ForEach(lineTool_0 =>
            {
                lineTool_0.RotateShape(rotationAngle, referencePoint);
            });
            list_1.ForEach(lineTool_0 =>
            {
                lineTool_0.Move(unitPoint);
            });
            LineTool? lineTool = list_1.FirstOrDefault(lineTool_0 => lineTool_0.PointInObject(canvas, mousePoint));
            if (lineTool == null)
            {
                return;
            }
            int num = list_1.IndexOf(lineTool);
            if (num % 2 != 0)
            {
                num--;
            }
            if (num + 1 >= list_1.Count)
            {
                return;
            }
            list_1.RemoveRange(num, 2);
            List<CAMShapeTool> list = ConnectPartCommandHelper.DeletePartConnection(cAMShapeTool, connectedPartInfo);
            if (list.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> list2 = RejoinRemainingConnections(canvas, list, list_1);
            if (list2.Count > 0)
            {
                for (int index = 0; index < list2.Count; index++)
                {
                    CutEdgeNotCutEdgeHelper.RemoveAll(list2[index]);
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
            canvas.DataModel.AddObjects(canvas.DataModel.ActiveLayer, [.. list2]);
            list2.ForEach(camshapeTool_0 =>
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

        private static List<CAMShapeTool> RejoinRemainingConnections(CamCanvas camCanvas, List<CAMShapeTool> list_0, List<LineTool> list_1)
        {
            List<CAMShapeTool> list = [];
            while (list_0.Count > 0)
            {
                CAMShapeTool camShape = list_0[0];
                list_0.RemoveAt(0);
                List<CAMShapeTool> list2 = [(CAMShapeTool)camShape.Clone()];
                List<LineTool> list3 = [];
                for (int i = 0; i + 1 < list_1.Count; i += 2)
                {
                    LineTool lineTool = list_1[i];
                    LineTool line = list_1[i + 1];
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
                    for (num = 0; num < list_0.Count; num++)
                    {
                        CAMShapeTool cAMShapeTool = list_0[num];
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
                                list2.Add((CAMShapeTool)cAMShapeTool.Clone());
                                list3.Add(lineTool);
                                list3.Add(line);
                                camShape = cAMShapeTool2;
                                list_0.RemoveAt(num);
                                num--;
                                list_1.RemoveAt(i);
                                list_1.RemoveAt(i);
                                i = -2;
                                break;
                            }
                        }
                    }
                }
                list.Add(camShape);
                if (!camCanvas.PartsCollection.Any(partInfo => Equals(partInfo.Data, camShape.Data)))
                {
                    ConnectedPartInfo connectedPart = PartPanelHelper.CreateConnectedPart((CAMShapeTool)camShape.Clone(), list2, list3, camCanvas);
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
                List<IDrawObject> list_0 = ConnectPartCommandHelper.UpdateShape(firstCamShape.CAMShapeParam.RequireClosedShapeOuterLayer(), drawObject, firstLine, secondLine);
                firstCamShape.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
                {
                    list_0.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                });
                List<IDrawObject> list_1 = ConnectPartCommandHelper.UpdateShape(secondCamShape.CAMShapeParam.RequireClosedShapeOuterLayer(), boundaryAt, secondLine, firstLine);
                secondCamShape.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
                {
                    list_1.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                });
                list_0.AddRange(list_1);
                list_0.Add(firstLine);
                list_0.Add(secondLine);
                List<CloseShapeTool> markingShapes = [.. firstCamShape.CAMShapeParam.MarkingShapes, .. secondCamShape.CAMShapeParam.MarkingShapes];
                List<CloseShapeTool> openShapes = [.. firstCamShape.CAMShapeParam.OpenShapes, .. secondCamShape.CAMShapeParam.OpenShapes];
                List<IDrawObject> commonCutObjects = [.. firstCamShape.CAMShapeParam.CommonCutObjects, .. secondCamShape.CAMShapeParam.CommonCutObjects];
                List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list_0);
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
