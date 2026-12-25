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
            string string_ = string.Empty;
            string empty = string.Empty;
            CommandEnums.CommandStatusExtended currentCommandStatusExtended = CurrentCommandStatusExtended;
            if (currentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                string_ = CurrentCanvas.GetStatusBarMessage("CLICK_ON_CONNECTION_TO_DELETE");
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private static void DeleteLegacyConnectionAt(CamCanvas canvas, UnitPoint unitPoint_1)
        {
            CAMShapeTool? cAMShapeTool = FindPartAt(canvas, unitPoint_1);
            if (cAMShapeTool == null)
            {
                return;
            }
            IPartInfo? partInfo = canvas.PartsCollection.FirstOrDefault(info => Equals(info.Data, cAMShapeTool.Data));
            if (partInfo is not ConnectedPartInfo connectedPartInfo)
            {
                return;
            }
            double double_0 = cAMShapeTool.RotationAngle;
            _ = cAMShapeTool.BoundingBox;
            List<CAMShapeTool> list_0 = [];
            connectedPartInfo.RealCamShapes.ForEach(camshapeTool_0 =>
            {
                list_0.Add((CAMShapeTool)camshapeTool_0.Clone());
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
            UnitPoint unitPoint_2 = default;
            ref UnitPoint reference = ref unitPoint_2;
            reference = new UnitPoint(boundingRectangle.Left + (boundingRectangle.Width / 2.0), boundingRectangle.Top + (boundingRectangle.Height / 2.0));
            list_0.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.RotateShape(double_0, unitPoint_2);
            });
            list_0.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.UpdateMeasurementsAndLocation();
            });
            boundingRectangle = RectangleHelper.GetBoundingRectangle(list_0);
            UnitPoint unitPoint_3 = default;
            ref UnitPoint reference2 = ref unitPoint_3;
            reference2 = new UnitPoint(cAMShapeTool.BoundingBox.Left - boundingRectangle.Left, cAMShapeTool.BoundingBox.Top - boundingRectangle.Top);
            list_0.ForEach(camshapeTool_0 =>
            {
                camshapeTool_0.MoveShape(unitPoint_3);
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
                lineTool_0.RotateShape(double_0, unitPoint_2);
            });
            list_1.ForEach(lineTool_0 =>
            {
                lineTool_0.Move(unitPoint_3);
            });
            LineTool? lineTool = list_1.FirstOrDefault(lineTool_0 => lineTool_0.PointInObject(canvas, unitPoint_1));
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
                for (int num2 = 0; num2 < list2.Count; num2++)
                {
                    CutEdgeNotCutEdgeHelper.RemoveAll(list2[num2]);
                }
            }
            ToolPath toolPath = canvas.ToolPath;
            int num3 = toolPath.FindLeadPointIndex(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer());
            canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (num3 != -1)
            {
                toolPath.RemoveAt(num3);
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

        private static CAMShapeTool? FindPartAt(CamCanvas wPFCamCanvas, UnitPoint unitPoint_1)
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
                    if (drawObject.PointInObject(wPFCamCanvas, unitPoint_1))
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
                CAMShapeTool camshapeTool_0 = list_0[0];
                list_0.RemoveAt(0);
                List<CAMShapeTool> list2 = [(CAMShapeTool)camshapeTool_0.Clone()];
                List<LineTool> list3 = [];
                for (int i = 0; i + 1 < list_1.Count; i += 2)
                {
                    LineTool lineTool = list_1[i];
                    LineTool lineTool2 = list_1[i + 1];
                    if (lineTool == null || lineTool2 == null)
                    {
                        break;
                    }
                    bool flag = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(lineTool.LineParam.StartPoint);
                    UnitPoint unitPoint_ = lineTool.LineParam.StartPoint;
                    if (!flag)
                    {
                        flag = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(lineTool.LineParam.EndPoint);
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
                        bool flag2 = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(lineTool2.LineParam.StartPoint);
                        UnitPoint unitPoint_2 = lineTool2.LineParam.StartPoint;
                        if (!flag2)
                        {
                            flag2 = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().IsPointOnOrInside(lineTool2.LineParam.EndPoint);
                            unitPoint_2 = lineTool2.LineParam.EndPoint;
                        }
                        if (flag2)
                        {
                            if (!camshapeTool_0.PointInObject(camCanvas, lineTool.LineParam.StartPoint))
                            {
                                (lineTool2, lineTool) = (lineTool, lineTool2);
                            }
                            CAMShapeTool? cAMShapeTool2 = RejoinParts(camCanvas, camshapeTool_0, cAMShapeTool, lineTool, lineTool2, unitPoint_, unitPoint_2);
                            if (cAMShapeTool2 != null)
                            {
                                list2.Add((CAMShapeTool)cAMShapeTool.Clone());
                                list3.Add(lineTool);
                                list3.Add(lineTool2);
                                camshapeTool_0 = cAMShapeTool2;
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
                list.Add(camshapeTool_0);
                if (!camCanvas.PartsCollection.Any(ipartInfo_0 => Equals(ipartInfo_0.Data, camshapeTool_0.Data)))
                {
                    ConnectedPartInfo connectedPartInfo_0 = PartPanelHelper.CreateConnectedPart((CAMShapeTool)camshapeTool_0.Clone(), list2, list3, camCanvas);
                    connectedPartInfo_0.NestedParts = 1;
                    CommonCanvas.Dispatcher.EnsureUIThread(() =>
                    {
                        camCanvas.PartsCollection.Add(connectedPartInfo_0);
                    });
                }
            }
            return list;
        }

        private static CAMShapeTool? RejoinParts(CamCanvas canvas, CAMShapeTool camshapeTool_0, CAMShapeTool camshapeTool_1, LineTool lineTool_1, LineTool lineTool_2, UnitPoint unitPoint_1, UnitPoint unitPoint_2)
        {
            IDrawObject? drawObject = FindBoundaryAt(canvas, camshapeTool_0, unitPoint_1);
            IDrawObject? drawObject2 = FindBoundaryAt(canvas, camshapeTool_1, unitPoint_2);
            if (drawObject != null && drawObject2 != null)
            {
                List<IDrawObject> list_0 = ConnectPartCommandHelper.UpdateShape(camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer(), drawObject, lineTool_1, lineTool_2);
                camshapeTool_0.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
                {
                    list_0.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                });
                List<IDrawObject> list_1 = ConnectPartCommandHelper.UpdateShape(camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer(), drawObject2, lineTool_2, lineTool_1);
                camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
                {
                    list_1.AddRange(closeShapeTool_0.CloseShapeParam.DrawingObjects);
                });
                list_0.AddRange(list_1);
                list_0.Add(lineTool_1);
                list_0.Add(lineTool_2);
                List<CloseShapeTool> markingShapes = [.. camshapeTool_0.CAMShapeParam.MarkingShapes, .. camshapeTool_1.CAMShapeParam.MarkingShapes];
                List<CloseShapeTool> openShapes = [.. camshapeTool_0.CAMShapeParam.OpenShapes, .. camshapeTool_1.CAMShapeParam.OpenShapes];
                List<IDrawObject> commonCutObjects = [.. camshapeTool_0.CAMShapeParam.CommonCutObjects, .. camshapeTool_1.CAMShapeParam.CommonCutObjects];
                List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list_0);
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, markingShapes, openShapes, commonCutObjects);
                if (cAMShapeTool == null)
                {
                    return null;
                }
                cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
                cAMShapeTool.DrawingFillColor = camshapeTool_0.DrawingFillColor;
                string fileName = (string)(cAMShapeTool.Data = ApplicationExtensions.GetUniqueGroupPartFileName());
                _ = new CCAImportExport().Save([cAMShapeTool], fileName);
                return cAMShapeTool;
            }
            return null;
        }

    }
}
