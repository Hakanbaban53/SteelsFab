using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Connections;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CommonResources;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ConnectPartsManuallyCommand : BaseCommand
    {
        private bool processingPoint;

        private sealed record ConnectionContact(IDrawObject Edge, UnitPoint Point);

        private readonly PartConnectionEventArgs partConnectionEventArgs_0;

        private static int int_0;
        private string string_0 = string.Empty;

        private LineTool[] projectionLines = [];
        private UnitPoint unitPoint_1;
        private IDrawObject? PreviousObject { get; set; }
        private IDrawObject? NextObject { get; set; }
        private UnitPoint CornerConnectingPoint { get; set; }
        public bool IsCurrentConnectionOnCorner { get; set; }
        public double LineOffset { get; set; }
        private CAMShapeTool? FirstShape { get; set; }
        private ConnectingResult? FirstSelection { get; set; }

        public ConnectPartsManuallyCommand()
        {
            partConnectionEventArgs_0 = new PartConnectionEventArgs
            {
                IsNewPart = true
            };
            LineOffset = -1.0;
            CaptureSnapPoint = true;
        }

        private async Task ReadConnectionWidth()
        {
            if (LineOffset == -1.0)
            {
                LineOffset = await ConnectPartCommandHelper.GetLineOffset(CurrentCanvas).ConfigureAwait(true);
            }
        }

        public override void Execute()
        {
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
        }

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            await ExecuteAsync(mousePoint, commandSenderType).ConfigureAwait(true);
        }

        internal async Task ExecuteAsync(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (!CanExecute() || processingPoint)
            {
                return;
            }
            if (commandSenderType == CommandEnums.CommandSenderType.MouseMove)
            {
                if (CaptureSnapPoint)
                {
                    CurrentCanvas.DoInvalidate();
                }
                if (CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step3)
                {
                    if (IsCurrentConnectionOnCorner)
                    {
                        Method13(mousePoint);
                    }
                    else
                    {
                        Method10(mousePoint);
                    }
                }
            }
            else
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
                {
                    processingPoint = true;
                    try
                    {
                        bool continueCommand = await Method21(mousePoint).ConfigureAwait(true);
                        if (CurrentCanvas.CurrentCommand != this)
                        {
                            return;
                        }

                        if (!continueCommand)
                        {
                            CurrentCanvas.SetCommand(new NoneCommand());
                        }
                    }
                    finally
                    {
                        processingPoint = false;
                    }
                }
                ShowCommandStatus(CurrentCommandStatusExtended);
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Cancel()
        {
            Method25();
        }

        private async Task<bool> ConfirmConnection(CamCanvas canvas, LineTool first, LineTool second, CAMShapeTool from, CAMShapeTool to)
        {
            if (ConnectPartCommandHelper.IsValidConnection(first, second, from, to, canvas))
            {
                return true;
            }

            MessageBoxButtons buttons = canvas.PresentCommandDialog == null ? MessageBoxButtons.YesNo : MessageBoxButtons.YesNoCancel;
            MessageBoxResult answer = await canvas.ShowCommandDialog(CustomResourceManager.GetUIMessage("INVALID_PART_CONNECTION_MESSAGE") ?? string.Empty,
                CustomResourceManager.GetUIMessage("INVALID_PART_CONNECTION") ?? string.Empty, buttons, MessageBoxIcon.Warning).ConfigureAwait(true);
            return answer == MessageBoxResult.Yes && canvas.CurrentCommand == this;
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_CONNECTION_START_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("INPUT_THE_CONNECTION_WIDTH");
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_CONNECTION_END_POINT");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private async Task ConnectEdges(CAMShapeTool camshapeTool_2, CAMShapeTool camshapeTool_3, ConnectionData connectionData_0, ConnectingResult connectingResult_2, ConnectingResult connectingResult_3)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            if (connectionData_0 == null || connectionData_0.ConnectionLine1 == null || connectionData_0.ConnectionLine2 == null)
            {
                return;
            }
            LineTool connectionLine = connectionData_0.ConnectionLine1;
            LineTool connectionLine2 = connectionData_0.ConnectionLine2;
            if (!await ConfirmConnection(wPFCamCanvas, connectionLine, connectionLine2, camshapeTool_2, camshapeTool_3).ConfigureAwait(true))
            {
                return;
            }

            UnitPoint unitPoint = UnitPoint.Null;
            UnitPoint unitPoint2 = UnitPoint.Null;
            if (FindConnectionContacts(unitPoint_1, MousePoint, connectingResult_2.OuterCloseShapeDrawObjects, connectingResult_3.OuterCloseShapeDrawObjects) is (var firstContact, var secondContact))
            {
                unitPoint = firstContact.Point;
                unitPoint2 = secondContact.Point;
            }
            List<IDrawObject> list2 = ConnectPartCommandHelper.UpdateCloseShape(connectingResult_2.OuterCloseShapeDrawObjects, connectionData_0.ShapeData1.RequireEffectiveObject1(), connectionData_0.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint, bool0: true, ref connectionData_0);
            List<IDrawObject> collection = ConnectPartCommandHelper.UpdateCloseShape(connectingResult_3.OuterCloseShapeDrawObjects, connectionData_0.ShapeData2.RequireEffectiveObject1(), connectionData_0.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint2, bool0: false, ref connectionData_0);
            if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(wPFCamCanvas, camshapeTool_2, camshapeTool_3, connectionLine, connectionLine2))
            {
                return;
            }
            list2.AddRange(collection);
            list2.Add(connectionLine);
            list2.Add(connectionLine2);
            List<CloseShapeTool> list3 = [.. camshapeTool_2.CAMShapeParam.ClosedShapeInnerObjects];
            list3.AddRange([.. camshapeTool_3.CAMShapeParam.ClosedShapeInnerObjects]);
            List<CloseShapeTool> list4 = [.. camshapeTool_2.CAMShapeParam.MarkingShapes];
            list4.AddRange([.. camshapeTool_3.CAMShapeParam.MarkingShapes]);
            List<CloseShapeTool> list5 = [.. camshapeTool_2.CAMShapeParam.OpenShapes];
            list5.AddRange([.. camshapeTool_3.CAMShapeParam.OpenShapes]);
            List<IDrawObject> list6 = [.. camshapeTool_2.CAMShapeParam.CommonCutObjects];
            list6.AddRange([.. camshapeTool_3.CAMShapeParam.CommonCutObjects]);
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list2);
            if (closeShapes.IsNullOrEmpty())
            {
                Method25();
                return;
            }
            closeShapes.AddRange(list3);
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, list4, list5, list6);
            if (cAMShapeTool == null)
            {
                Method25();
                return;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = camshapeTool_2.DrawingFillColor;
            int_0++;
            if (!camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
            }
            if (!camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
                else
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
            }
            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                connectionData_0.ConnectionIndex = int_0;
                connectionData_0.ParticipantCamShapes.Add(camshapeTool_2);
                connectionData_0.ParticipantCamShapes.Add(camshapeTool_3);
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([connectionData_0]);
            }
            else
            {
                connectionData_0.ConnectionIndex = int_0;
                ConnectionData connectionData = connectionData_0;
                if (camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connectionData_0.ParticipantCamShapes.Add(camshapeTool_2);
                }
                else
                {
                    ConnectionData? connectionData2 = camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData2 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
                    }
                }
                if (camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connectionData_0.ParticipantCamShapes.Add(camshapeTool_3);
                }
                else
                {
                    ConnectionData? connectionData3 = camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData3 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                    }
                }
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_0);
            }
            Dictionary<string, UndoRedoPartConnectionData>? dictionary = CaptureCommonCutGroups(wPFCamCanvas, camshapeTool_2, camshapeTool_3);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_2);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_3);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_2);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_3);
            ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, camshapeTool_2, camshapeTool_3);
            if (string.IsNullOrEmpty(string_0))
            {
                string_0 = ApplicationExtensions.GetUniqueGroupPartFileName();
            }
            cAMShapeTool.Data = string_0;
            _ = new CCAImportExport().Save([cAMShapeTool], string_0);
            ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
            wPFCamCanvas.DataModel.DeselectedAllShapes();
            partConnectionEventArgs_0.IsNewPart = partConnectionEventArgs_0.PartData.Count == 0;
            if (camshapeTool_2.Data is { } firstPartData)
            {
                partConnectionEventArgs_0.PartData.Add(firstPartData);
            }
            if (camshapeTool_3.Data is { } secondPartData)
            {
                partConnectionEventArgs_0.PartData.Add(secondPartData);
            }
            _ = partConnectionEventArgs_0.PartData.Remove(string_0);
            partConnectionEventArgs_0.ConnectedShape = cAMShapeTool;
            partConnectionEventArgs_0.ConnectingLines.Clear();
            partConnectionEventArgs_0.ConnectingLines.Add(connectionLine);
            partConnectionEventArgs_0.ConnectingLines.Add(connectionLine2);
            List<LineTool> collection2 = [];
            List<CAMShapeTool> list7 =
            [
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_2, ref collection2),
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_3, ref collection2),
            ];
            partConnectionEventArgs_0.RealShapesToConnect = list7;
            partConnectionEventArgs_0.ConnectingLines.InsertRange(0, collection2);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(camshapeTool_2, camshapeTool_3, cAMShapeTool, dictionary));
            ConnectPartCommandHelper.ConnectPartManuallyOnPartConnected(wPFCamCanvas, partConnectionEventArgs_0);
        }

        private ConnectionData? BuildEdgeConnection(UnitPoint from, UnitPoint to, CAMShapeTool firstShape, CAMShapeTool secondShape,
            IReadOnlyList<IDrawObject> firstContour, IReadOnlyList<IDrawObject> secondContour)
        {
            IReadOnlyList<LineTool> guides = GetConnectingLinesFromPoints(from, to, LineOffset);
            LineParameter firstGuide = guides[0].LineParam;
            LineParameter secondGuide = guides[1].LineParam;
            if (FindConnectionContacts(firstGuide.StartPoint, firstGuide.EndPoint, firstContour, secondContour) is not (var firstStart, var firstEnd) ||
                FindConnectionContacts(secondGuide.EndPoint, secondGuide.StartPoint, firstContour, secondContour) is not (var secondEnd, var secondStart))
            {
                return null;
            }

            IDrawObject firstEdge = firstStart.Edge.CloneDrawingObjectWithSameId();
            IDrawObject secondEdge = firstEnd.Edge.CloneDrawingObjectWithSameId();
            LineTool firstLine = LineTool.GetLine(new LineParameter(firstStart.Point, firstEnd.Point));
            LineTool secondLine = LineTool.GetLine(new LineParameter(secondStart.Point, secondEnd.Point));
            ConnectionData connection = new()
            {
                ConnectionLine1 = firstLine,
                ConnectionLine2 = secondLine,
                ShapeData1 = { CamShapeId = firstShape.UniqueID, EffectiveObject1 = firstEdge },
                ShapeData2 = { CamShapeId = secondShape.UniqueID, EffectiveObject1 = secondEdge }
            };
            if (firstEdge.Id.Equals(secondEnd.Edge.Id, StringComparison.Ordinal))
            {
                connection.ShapeData1.RevertConnectionType = new Merge
                {
                    ConnectionPoint1 = firstStart.Point,
                    ConnectionPoint2 = secondEnd.Point
                };
            }
            else
            {
                connection.ShapeData1.EffectiveObject2 = secondEnd.Edge.CloneDrawingObjectWithSameId();
            }
            if (secondEdge.Id.Equals(secondStart.Edge.Id, StringComparison.Ordinal))
            {
                connection.ShapeData2.RevertConnectionType = new Merge
                {
                    ConnectionPoint1 = secondStart.Point,
                    ConnectionPoint2 = firstEnd.Point
                };
            }
            else
            {
                connection.ShapeData2.EffectiveObject2 = secondStart.Edge.CloneDrawingObjectWithSameId();
            }
            return connection;
        }

        public static IReadOnlyList<LineTool> GetConnectingLinesFromPoints(UnitPoint unitPoint5, UnitPoint unitPoint6, double double1)
        {
            double num = LineHelper.LineAngle(unitPoint5, unitPoint6);
            double1 /= 2.0;
            double num2 = ConversionHelper.DegressToRadians(num + 90.0);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint5, num2, double1, bool0: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint6, num2, double1, bool0: false);
            double num3 = ConversionHelper.DegressToRadians(num - 90.0);
            UnitPoint p3 = HitUtil.LineEndpointFloating(unitPoint6, num3, double1, bool0: false);
            UnitPoint p4 = HitUtil.LineEndpointFloating(unitPoint5, num3, double1, bool0: false);
            LineTool item = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p, p2));
            LineTool item2 = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p3, p4));
            return [item, item2];
        }

        public IReadOnlyList<LineTool>? GetConnectingLinesFromPointsV3(UnitPoint unitPoint5, UnitPoint unitPoint6, double double1,
            UnitPoint unitPoint7, UnitPoint unitPoint8, UnitPoint unitPoint9, UnitPoint unitPoint10, double double2, double double3,
            IList<IDrawObject> list1, IList<IDrawObject> list2, IReadOnlyList<IDrawObject> list3, IReadOnlyList<IDrawObject> list4,
            out bool bool4)
        {
            ArgumentNullException.ThrowIfNull(list1);
            ArgumentNullException.ThrowIfNull(list2);
            ArgumentNullException.ThrowIfNull(list3);
            ArgumentNullException.ThrowIfNull(list4);
            bool4 = true;
            if (list1.Count < 2 || list2.Count < 2 ||
                CreateCornerGuides(unitPoint5, unitPoint6, double1, unitPoint7, unitPoint8, unitPoint9, unitPoint10, double2, double3)
                    is not { } guides)
            {
                return null;
            }

            if (FindConnectionContacts(guides.Second.LineParam.EndPoint, guides.Second.LineParam.StartPoint, list3, list4)
                is not (var firstContact, var secondContact))
            {
                return null;
            }

            LineTool? second = TrimConnectingLine(guides.Second, secondContact.Edge, firstContact.Edge, unitPoint6, unitPoint5);
            if (second == null || !AreDistinctConnectionLines(guides.First, second))
            {
                return null;
            }

            bool4 = !guides.Reversed;
            list1[guides.Reversed ? 0 : 1] = firstContact.Edge;
            list2[guides.Reversed ? 1 : 0] = secondContact.Edge;
            return [guides.First, second];
        }

        private (LineTool First, LineTool Second, bool Reversed, bool EqualAngles)? CreateCornerGuides(UnitPoint from, UnitPoint to,
            double width, UnitPoint nextStart, UnitPoint nextEnd, UnitPoint previousStart, UnitPoint previousEnd,
            double nextAngle, double previousAngle)
        {
            double angle = LineHelper.LineAngle(from, to);
            LineParameter centerLine = new(from, to) { Angle = angle };
            double angleToNext = LineHelper.AngleBetweenTwoLines(nextStart, nextEnd, centerLine.StartPoint, centerLine.EndPoint);
            double angleToPrevious = LineHelper.AngleBetweenTwoLines(previousStart, previousEnd, centerLine.StartPoint, centerLine.EndPoint);
            bool reversed = angleToNext > angleToPrevious;
            bool equalAngles = angleToNext.Equals(angleToPrevious);
            if (double.IsNaN(angleToNext) || double.IsNaN(angleToPrevious))
            {
                return null;
            }

            double along = ConversionHelper.DegressToRadians(reversed ? previousAngle : nextAngle);
            double across = ConversionHelper.DegressToRadians(reversed ? 90.0 : -90.0);
            UnitPoint far = HitUtil.LineEndpointFloating(CornerConnectingPoint, 0.0, PointHelper.Distance(from, to), bool0: false);
            UnitPoint start = HitUtil.LineEndpointFloating(CornerConnectingPoint, along, 0.0, bool0: false);
            UnitPoint end = HitUtil.LineEndpointFloating(far, along, 0.0, bool0: false);
            UnitPoint offsetEnd = HitUtil.LineEndpointFloating(far, across, width, bool0: false);
            UnitPoint offsetStart = HitUtil.LineEndpointFloating(CornerConnectingPoint, across, width, bool0: false);
            LineTool first = LineTool.GetLine(new LineParameter(start, end));
            LineTool second = LineTool.GetLine(new LineParameter(offsetEnd, offsetStart));
            first.RotateShape(angle, CornerConnectingPoint);
            second.RotateShape(angle, CornerConnectingPoint);
            return (first, second, reversed, equalAngles);
        }

        private static bool AreDistinctConnectionLines(LineTool first, LineTool second)
        {
            return !first.LineParam.StartPoint.EqualsInPrecision4(second.LineParam.EndPoint) &&
                !first.LineParam.EndPoint.EqualsInPrecision4(second.LineParam.StartPoint);
        }

        private static LineTool? TrimConnectingLine(LineTool guide, IDrawObject target, IDrawObject source, UnitPoint to, UnitPoint from)
        {
            LineParameter line = ConnectPartCommandHelper.GetLineToConnect(target, source, guide.LineParam, to, from);
            return line.StartPoint.IsEmpty || line.EndPoint.IsEmpty ? null : LineTool.GetLine(line);
        }

        private void Method6()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            FirstShape = null;
            FirstSelection = null;
        }

        private void Method8(UnitPoint unitPoint_5, double double_1)
        {
            double double_2 = double_1 / 2.0;
            unitPoint_1 = unitPoint_5;
            CornerConnectingPoint = unitPoint_5;
            double num = ConversionHelper.DegressToRadians(-90.0);
            double num2 = ConversionHelper.DegressToRadians(90.0);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_1, num, double_2, bool0: false);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_1, num2, double_2, bool0: false);
            CreateProjectionLines(unitPoint, unitPoint2);
        }

        private void CreateProjectionLines(UnitPoint start, UnitPoint end)
        {
            LineParameter first = new(start, start) { Angle = 0.0 };
            LineParameter second = new(start, end) { Angle = 90.0 };
            LineParameter third = new(end, end) { Angle = 180.0 };
            LineParameter fourth = new(end, start) { Angle = 270.0 };
            projectionLines = [LineTool.GetLine(first), LineTool.GetLine(second), LineTool.GetLine(third), LineTool.GetLine(fourth)];
        }

        private void SetProjectionPoints(UnitPoint first, UnitPoint second, UnitPoint third, UnitPoint fourth)
        {
            projectionLines[0].LineParam.StartPoint = first;
            projectionLines[0].LineParam.EndPoint = second;
            projectionLines[1].LineParam.StartPoint = second;
            projectionLines[1].LineParam.EndPoint = third;
            projectionLines[2].LineParam.StartPoint = third;
            projectionLines[2].LineParam.EndPoint = fourth;
            projectionLines[3].LineParam.StartPoint = fourth;
            projectionLines[3].LineParam.EndPoint = first;
        }

        private void Method9(UnitPoint unitPoint_5, UnitPoint unitPoint_6, double double_1)
        {
            double double_2 = double_1 / 2.0;
            double num = ConversionHelper.DegressToRadians(-90.0);
            double num2 = ConversionHelper.DegressToRadians(90.0);
            double double_3 = PointHelper.Distance(unitPoint_5, unitPoint_6);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(unitPoint_5, 0.0, double_3, bool0: false);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(unitPoint_5, num, double_2, bool0: false);
            UnitPoint unitPoint3 = HitUtil.LineEndpointFloating(unitPoint_5, num2, double_2, bool0: false);
            UnitPoint unitPoint4 = HitUtil.LineEndpointFloating(unitPoint, num, double_2, bool0: false);
            UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(unitPoint, num2, double_2, bool0: false);
            SetProjectionPoints(unitPoint2, unitPoint4, unitPoint5, unitPoint3);
        }

        private void Method10(UnitPoint unitPoint_5)
        {
            if (projectionLines.Length == 0)
            {
                return;
            }

            Method9(unitPoint_1, unitPoint_5, LineOffset);
            double degree = LineHelper.LineAngle(unitPoint_1, unitPoint_5);
            foreach (LineTool line in projectionLines)
            {
                line.RotateShape(degree, unitPoint_1);
            }
        }

        private void Method11(UnitPoint unitPoint_5, double double_1)
        {
            if (PreviousObject is { } previous && NextObject is { } next &&
                GetCornerGuideEdges(previous, next) is { } edges)
            {
                LineParameter first = edges.Previous;
                LineParameter second = edges.Next;
                UpdateCornerProjection(unitPoint_5, double_1, second.EndPoint, second.StartPoint,
                    first.EndPoint, first.StartPoint, second.Angle, first.Angle);
            }
        }

        private void UpdateCornerProjection(UnitPoint unitPoint_5, double double_1, UnitPoint unitPoint_6, UnitPoint unitPoint_7, UnitPoint unitPoint_8, UnitPoint unitPoint_9, double double_2, double double_3)
        {
            double angle = LineHelper.LineAngle(CornerConnectingPoint, unitPoint_5);
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(CornerConnectingPoint, unitPoint_5));
            lineTool.LineParam.Angle = angle;
            double num = LineHelper.AngleBetweenTwoLines(unitPoint_6, unitPoint_7, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            double num2 = LineHelper.AngleBetweenTwoLines(unitPoint_8, unitPoint_9, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            _ = ConversionHelper.DegressToRadians(-90.0);
            _ = ConversionHelper.DegressToRadians(90.0);
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint unitPoint2 = UnitPoint.Empty;
            UnitPoint unitPoint3 = UnitPoint.Empty;
            UnitPoint unitPoint4 = UnitPoint.Empty;
            double double_4 = PointHelper.Distance(CornerConnectingPoint, unitPoint_5);
            UnitPoint unitPoint5 = HitUtil.LineEndpointFloating(CornerConnectingPoint, ConversionHelper.DegressToRadians(0.0), double_4, bool0: false);
            double num3;
            double num4;
            if (num > num2)
            {
                num3 = ConversionHelper.DegressToRadians(double_3);
                num4 = ConversionHelper.DegressToRadians(90.0);
                unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, num3, 0.0, bool0: false);
                unitPoint2 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, double_1, bool0: false);
                unitPoint3 = HitUtil.LineEndpointFloating(unitPoint5, num4, double_1, bool0: false);
                unitPoint4 = HitUtil.LineEndpointFloating(unitPoint5, num3, 0.0, bool0: false);
            }
            else if (num < num2)
            {
                num3 = ConversionHelper.DegressToRadians(double_2);
                num4 = ConversionHelper.DegressToRadians(-90.0);
                unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, num3, 0.0, bool0: false);
                unitPoint2 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, double_1, bool0: false);
                unitPoint3 = HitUtil.LineEndpointFloating(unitPoint5, num4, double_1, bool0: false);
                unitPoint4 = HitUtil.LineEndpointFloating(unitPoint5, num3, 0.0, bool0: false);
            }
            else if (num.EqualsInPrecision4(num2))
            {
                num3 = ConversionHelper.DegressToRadians(double_2);
                num4 = ConversionHelper.DegressToRadians(-90.0);
                unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, num3, 0.0, bool0: false);
                unitPoint2 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num4, double_1, bool0: false);
                unitPoint3 = HitUtil.LineEndpointFloating(unitPoint5, num4, double_1, bool0: false);
                unitPoint4 = HitUtil.LineEndpointFloating(unitPoint5, num3, 0.0, bool0: false);
            }
            SetProjectionPoints(unitPoint, unitPoint2, unitPoint3, unitPoint4);
        }

        private void Method13(UnitPoint unitPoint_5)
        {
            if (projectionLines.Length == 0)
            {
                return;
            }

            Method11(unitPoint_5, LineOffset);
            double degree = LineHelper.LineAngle(CornerConnectingPoint, unitPoint_5);
            foreach (LineTool line in projectionLines)
            {
                line.RotateShape(degree, CornerConnectingPoint);
            }
        }

        public void InitializeProjectionLinesV2(UnitPoint unitPoint5, double double1, double double2, ConnectingResult connectingResult2)
        {
            ArgumentNullException.ThrowIfNull(connectingResult2);
            projectionLines = [];
            PreviousObject = null;
            NextObject = null;
            if (FindCornerNeighbors(connectingResult2, unitPoint5, double1) is not [var previous, var next])
            {
                return;
            }
            PreviousObject = previous;
            NextObject = next;
            if (previous is LineTool && next is LineTool)
            {
                Method17(double2);
            }
            else if ((previous is CurveTool && next is LineTool) || (previous is LineTool && next is CurveTool))
            {
                Method18(double2);
            }
        }

        private static UnitPoint MeetAtCorner(IDrawObject first, IDrawObject second, bool adjustEndpoints = true)
        {
            return (first, second) switch
            {
                (LineTool previous, LineTool next) => MeetLines(previous, next, adjustEndpoints),
                (CurveTool previous, LineTool next) => MeetLineAndCurve(next, previous, curveFirst: true, adjustEndpoints),
                (LineTool previous, CurveTool next) => MeetLineAndCurve(previous, next, curveFirst: false, adjustEndpoints),
                _ => UnitPoint.Null
            };
        }

        private static UnitPoint MeetLines(LineTool previous, LineTool next, bool adjustEndpoints)
        {
            UnitPoint point = LineHelper.FindApparentIntersectPoint(next, previous, bool0: true, bool1: true);
            if (point.IsNaN)
            {
                return UnitPoint.Null;
            }
            if (adjustEndpoints)
            {
                previous.LineParam.EndPoint = point;
                next.LineParam.StartPoint = point;
            }
            return point;
        }

        private static UnitPoint MeetLineAndCurve(LineTool line, CurveTool curve, bool curveFirst, bool adjustEndpoints)
        {
            UnitPoint point = UnitPoint.Empty;
            UnitPoint other = UnitPoint.Empty;
            if (IntersectionHelper.CurveLineIntersection(curve, line, ref point, ref other, bool0: false) == 0)
            {
                return UnitPoint.Null;
            }
            if (adjustEndpoints)
            {
                if (curveFirst)
                {
                    curve.CurveParam.EndPoint = point;
                    line.LineParam.StartPoint = point;
                }
                else
                {
                    line.LineParam.EndPoint = point;
                    curve.CurveParam.StartPoint = point;
                }
            }
            return point;
        }

        private (LineParameter Previous, LineParameter Next)? GetCornerGuideEdges(IDrawObject first, IDrawObject second)
        {
            return (first, second) switch
            {
                (LineTool previous, LineTool next) => (previous.LineParam, next.LineParam),
                (CurveTool previous, LineTool next) => (new LineParameter(previous.CurveParam.ArcCenter, CornerConnectingPoint), next.LineParam),
                (LineTool previous, CurveTool next) => (previous.LineParam, new LineParameter(next.CurveParam.ArcCenter, CornerConnectingPoint)),
                _ => null
            };
        }

        private void Method17(double double_1)
        {
            if (PreviousObject is not LineTool previous || NextObject is not LineTool next)
            {
                return;
            }

            UnitPoint point = MeetLines(previous, next, adjustEndpoints: true);
            if (point == UnitPoint.Null)
            {
                return;
            }
            unitPoint_1 = point;
            CornerConnectingPoint = point;
            if (!point.IsConnected(next.LineParam.EndPoint))
            {
                next.ShapeParam.ChangeParameterOrder();
            }
            Method19(double_1);
        }

        private void Method18(double double_1)
        {
            if (PreviousObject is not { } previous || NextObject is not { } next)
            {
                return;
            }

            UnitPoint point = MeetAtCorner(previous, next);
            if (point == UnitPoint.Null)
            {
                return;
            }
            if (!point.IsConnected(ShapeHelper.GetEndPoint(next)))
            {
                next.ShapeParam.ChangeParameterOrder();
            }
            if (!point.IsNullOrEmpty() && !point.IsNaN && !point.IsEmpty)
            {
                CornerConnectingPoint = point;
                Method19(double_1);
            }
        }

        private void Method19(double double_1)
        {
            double num = ConversionHelper.DegressToRadians(-90.0);
            double num2 = ConversionHelper.DegressToRadians(90.0);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, num, 0.0, bool0: false);
            UnitPoint unitPoint2 = HitUtil.LineEndpointFloating(CornerConnectingPoint, num2, double_1, bool0: false);
            CreateProjectionLines(unitPoint, unitPoint2);
        }

        private static int ResolveGeneratedCornerIndex(CloseShapeTool closeShapeTool_0, int int_1, UnitPoint unitPoint_5, double double_1)
        {
            List<IDrawObject> drawingObjects = closeShapeTool_0.CloseShapeParam.DrawingObjects;
            if (int_1 < 0 || int_1 >= drawingObjects.Count)
            {
                return -1;
            }
            IDrawObject idrawObject_ = drawingObjects[int_1];
            if (Smethod1(idrawObject_))
            {
                return int_1;
            }
            int num = (int_1 == 0) ? (drawingObjects.Count - 1) : (int_1 - 1);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_);
            double num2 = PointHelper.Distance(startPoint, unitPoint_5);
            double num3 = PointHelper.Distance(endPoint, unitPoint_5);
            bool flag = false;
            if (startPoint.IsConnected(unitPoint_5, double_1))
            {
                flag = true;
            }
            else if (!flag && endPoint.IsConnected(unitPoint_5, double_1))
            {
                flag = true;
            }
            if (!flag)
            {
                return int_1;
            }
            if (num2 < num3)
            {
                return Smethod1(drawingObjects[num]) ? num : int_1;
            }
            int nextIndex = ShapeHelper.GetNextIndex(int_1, drawingObjects.Count);
            IDrawObject idrawObject_3 = drawingObjects[nextIndex];
            return Smethod1(idrawObject_3) ? nextIndex : int_1;
        }

        private ConnectingResult Method20(CamCanvas wPFCamCanvas, UnitPoint unitPoint_5, CAMShapeTool camshapeTool_2)
        {
            ConnectingResult connectingResult = new()
            {
                IsClickedOnSPorEP = false,
                ObjectIndex = -1,
                OuterCloseShapeDrawObjects = camshapeTool_2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects
            };
            ConnectingResult connectingResult2 = connectingResult;
            List<IDrawObject> list = [.. camshapeTool_2.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            if (list is [EllipseTool ellipse])
            {
                list = [.. EllipseHelper.ConvertEllipseToLines(ellipse)];
                if (list.Count != 0)
                {
                    List<IDrawObject> outerCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW, bool0: true);
                    connectingResult2.OuterCloseShapeDrawObjects = outerCloseShapeDrawObjects;
                }
            }
            try
            {
                CloseShapeTool closedShapeOuterLayer = camshapeTool_2.CAMShapeParam.RequireClosedShapeOuterLayer();
                if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint_5))
                {
                    return connectingResult2;
                }
                ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, MousePoint);
                if (@class == null || @class.Boolean_0)
                {
                    connectingResult2.OuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(connectingResult2.OuterCloseShapeDrawObjects, CommonEnums.EArc3PDirection.kCW, bool0: true);
                    return connectingResult2;
                }
                double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
                if (num > 3.0)
                {
                    num = 3.0;
                }
                ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, MousePoint, wPFCamCanvas, null, num);
                if (class2 == null || class2.Boolean_0)
                {
                    return connectingResult2;
                }
                CloseShapeTool closeShapeTool = class2.CloseShapeTool_0.CloneWithSameId();
                List<IDrawObject> list2 = closeShapeTool.CloseShapeParam.DrawingObjects;
                int int_ = class2.Int32_0;
                if (list2 is [EllipseTool selectedEllipse])
                {
                    list2 = [.. EllipseHelper.ConvertEllipseToLines(selectedEllipse)];
                    if (list2.Count != 0)
                    {
                        list2 = connectingResult2.OuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(list2, CommonEnums.EArc3PDirection.kCW, bool0: true);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list2);
                        int num2 = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint_5, num);
                        int_ = num2;
                    }
                }
                else
                {
                    List<IDrawObject> list4 = ShapeHelper.ArrangeShapesInContinuousOrder(list2, CommonEnums.EArc3PDirection.kCW, bool0: true);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(list4);
                    int num3 = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint_5, num);
                    int_ = num3;
                    connectingResult2.OuterCloseShapeDrawObjects = list4;
                }
                int_ = ResolveGeneratedCornerIndex(closeShapeTool, int_, unitPoint_5, num);
                if (int_ < 0 || int_ >= list2.Count)
                {
                    return connectingResult2;
                }
                IDrawObject drawObject = list2[int_];
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    ConnectingResult connectingResult3 = new()
                    {
                        IsClickedOnSPorEP = true,
                        ObjectIndex = int_,
                        OuterCloseShapeDrawObjects = list2
                    };
                    connectingResult2 = connectingResult3;
                }
                else
                {
                    UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                    UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                    bool isClickedOnSPorEP = false;
                    if (startPoint.IsConnected(unitPoint_5, num))
                    {
                        int previousIndex = ShapeHelper.GetPreviousIndex(int_, list2.Count);
                        IDrawObject drawObject2 = list2[previousIndex];
                        if (ShapeHelper.GetEndPoint(drawObject2).IsConnected(startPoint, num))
                        {
                            IDrawObject drawObject3 = list2[previousIndex].CloneDrawingObjectWithSameId();
                            IDrawObject drawObject4 = drawObject.CloneDrawingObjectWithSameId();
                            if (drawObject3 is LineTool line2 && drawObject4 is LineTool line3 && LineHelper.FindApparentIntersectPoint(line3, line2, bool0: true, bool1: true).IsNaN)
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                            if ((drawObject3 is CurveTool && drawObject4 is LineTool) || (drawObject4 is CurveTool && drawObject3 is LineTool))
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    else if (endPoint.IsConnected(unitPoint_5, num))
                    {
                        int nextIndex = ShapeHelper.GetNextIndex(int_, list2.Count);
                        IDrawObject drawObject5 = list2[nextIndex];
                        if (ShapeHelper.GetStartPoint(drawObject5).IsConnected(endPoint, num))
                        {
                            IDrawObject drawObject6 = list2[nextIndex].CloneDrawingObjectWithSameId();
                            IDrawObject drawObject7 = drawObject.CloneDrawingObjectWithSameId();
                            if (drawObject7 is LineTool line4 && drawObject6 is LineTool line5 && LineHelper.FindApparentIntersectPoint(line5, line4, bool0: true, bool1: true).IsNaN)
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                            if ((drawObject7 is CurveTool && drawObject6 is LineTool) || (drawObject6 is CurveTool && drawObject7 is LineTool))
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                            if (drawObject7 is CurveTool previousCurve && drawObject6 is CurveTool nextCurve &&
                                !IntersectionHelper.CurveCurveIntersectionOrConnected(previousCurve.CurveParam, nextCurve.CurveParam))
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                connectingResult2.ObjectIndex = int_;
                                return connectingResult2;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    ConnectingResult connectingResult4 = new()
                    {
                        IsClickedOnSPorEP = isClickedOnSPorEP,
                        ObjectIndex = int_,
                        OuterCloseShapeDrawObjects = list2
                    };
                    connectingResult2 = connectingResult4;
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return connectingResult2;
        }

        private static bool Smethod1(IDrawObject idrawObject_4)
        {
            return idrawObject_4.ShapeParam.IsGeneratedObject() && (idrawObject_4 is CurveTool || idrawObject_4 is ArcTool);
        }

        private async Task<bool> Method21(UnitPoint unitPoint_5)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return false;
            }
            double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            for (int i = 0; i < wPFCamCanvas.DataModel.ActiveDrawingObjects.Count; i++)
            {
                if (wPFCamCanvas.DataModel.DrawingObjects[i] is not CAMShapeTool cAMShapeTool)
                {
                    continue;
                }
                CloseShapeTool closedShapeOuterLayer = cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
                if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint_5) || cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any(closeShapeTool_0 => closeShapeTool_0.IsPointOnOrInside(unitPoint_5)))
                {
                    continue;
                }
                switch (CurrentCommandStatusExtended)
                {
                    case CommandEnums.CommandStatusExtended.Step1:
                        {
                            FirstShape = cAMShapeTool;
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
                            await ReadConnectionWidth().ConfigureAwait(true);
                            if (CurrentCanvas.CurrentCommand != this)
                            {
                                return false;
                            }

                            if (LineOffset == -1.0)
                            {
                                Method6();
                                break;
                            }
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer is { } connectionDataContainer &&
                                ConnectPartCommandHelper.IsConnectionOnAnotherConnectionOnCorner(wPFCamCanvas, unitPoint_5, connectionDataContainer))
                            {
                                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                                return true;
                            }
                            ConnectingResult connectingResult2 = Method20(wPFCamCanvas, unitPoint_5, cAMShapeTool);
                            IsCurrentConnectionOnCorner = connectingResult2.IsClickedOnSPorEP;
                            FirstSelection = connectingResult2;
                            if (!connectingResult2.IsClickedOnSPorEP)
                            {
                                Method8(unitPoint_5, LineOffset);
                            }
                            else
                            {
                                InitializeProjectionLinesV2(unitPoint_5, num, LineOffset, connectingResult2);
                                if (projectionLines.Length == 0)
                                {
                                    return false;
                                }
                            }
                            foreach (LineTool line in projectionLines)
                            {
                                wPFCamCanvas.DataModel.BackgroundLayer.AddObject(line);
                            }
                            return true;
                        }
                    case CommandEnums.CommandStatusExtended.Step3:
                        {
                            if (FirstShape is not { } firstShape || FirstSelection is not { } firstSelection ||
                                string.Equals(cAMShapeTool.UniqueID, firstShape.UniqueID, StringComparison.Ordinal))
                            {
                                break;
                            }
                            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer is { } connectionDataContainer &&
                                ConnectPartCommandHelper.IsConnectionOnAnotherConnectionOnCorner(wPFCamCanvas, unitPoint_5, connectionDataContainer))
                            {
                                break;
                            }
                            ConnectingResult secondSelection = Method20(wPFCamCanvas, unitPoint_5, cAMShapeTool);
                            if (!secondSelection.IsClickedOnSPorEP)
                            {
                                if (!firstSelection.IsClickedOnSPorEP)
                                {
                                    ConnectionData? connection = BuildEdgeConnection(unitPoint_1, unitPoint_5, firstShape, cAMShapeTool,
                                        firstSelection.OuterCloseShapeDrawObjects, secondSelection.OuterCloseShapeDrawObjects);
                                    if (connection != null)
                                    {
                                        await ConnectEdges(firstShape, cAMShapeTool, connection, firstSelection, secondSelection).ConfigureAwait(true);
                                    }
                                }
                                else
                                {
                                    ConnectShapesForCornerToNonCorner(firstShape, cAMShapeTool, firstSelection, secondSelection, num, CornerConnectingPoint, unitPoint_5);
                                }
                            }
                            else
                            {
                                try
                                {
                                    await ConnectCorners(firstShape, cAMShapeTool, firstSelection, secondSelection, num).ConfigureAwait(true);
                                }
                                catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
                                {
                                    ExceptionHelper.LogError(exception_);
                                }
                            }
                            if (CurrentCanvas.CurrentCommand != this)
                            {
                                return false;
                            }

                            CurrentCanvas.DoInvalidate();
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                            Method25();
                            return true;
                        }
                    case CommandEnums.CommandStatusExtended.None:
                    case CommandEnums.CommandStatusExtended.Select:
                    case CommandEnums.CommandStatusExtended.OperationFailed:
                    case CommandEnums.CommandStatusExtended.EditProperty:
                    case CommandEnums.CommandStatusExtended.Step2:
                    case CommandEnums.CommandStatusExtended.Step4:
                    default:
                        break;
                }
            }
            return true;
        }

        public void ConnectShapesForCornerToNonCorner(CAMShapeTool camshapeTool2, CAMShapeTool camshapeTool3, ConnectingResult connectingResult2, ConnectingResult connectingResult3, double double1, UnitPoint unitPoint5, UnitPoint unitPoint6)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(camshapeTool2);
            ArgumentNullException.ThrowIfNull(camshapeTool3);
            ArgumentNullException.ThrowIfNull(connectingResult2);
            ArgumentNullException.ThrowIfNull(connectingResult3);
            List<IDrawObject>? list_2 = FindCornerNeighbors(connectingResult2, CornerConnectingPoint, double1);
            if (list_2 is not [var previous, var next] ||
                MeetAtCorner(previous, next) == UnitPoint.Null ||
                GetCornerGuideEdges(previous, next) is not { } edges)
            {
                return;
            }

            (UnitPoint nextStart, UnitPoint nextEnd) = next is CurveTool
                ? (edges.Next.EndPoint, edges.Next.StartPoint)
                : (edges.Next.StartPoint, edges.Next.EndPoint);
            IReadOnlyList<LineTool>? lines = BuildCornerToEdgeLines(unitPoint5, unitPoint6, LineOffset,
                nextStart, nextEnd, edges.Previous.EndPoint, edges.Previous.StartPoint,
                edges.Next.Angle, edges.Previous.Angle, list_2, out List<IDrawObject> list_,
                connectingResult2.OuterCloseShapeDrawObjects, connectingResult3.OuterCloseShapeDrawObjects, out bool bool_);
            if (lines is not [var lineTool, var lineTool2])
            {
                return;
            }

            ConnectionData connectionData_0 = new()
            {
                ConnectionLine1 = lineTool,
                ConnectionLine2 = lineTool2,
                ShapeData1 =
                {
                    CamShapeId = camshapeTool2.Id
                },
                ShapeData2 =
                {
                    CamShapeId = camshapeTool3.Id
                }
            };
            IDrawObject idrawObject_0 = list_2[0];
            IDrawObject idrawObject_1 = list_2[1];
            if (!IsPossibleValidCornerConnectionBetween(list_2))
            {
                return;
            }
            connectionData_0.ShapeData1.EffectiveObject1 = idrawObject_0.CloneDrawingObjectWithSameId();
            connectionData_0.ShapeData1.EffectiveObject2 = idrawObject_1.CloneDrawingObjectWithSameId();
            connectionData_0.ShapeData2.EffectiveObject1 = list_.First().CloneDrawingObjectWithSameId();
            if (!connectionData_0.ShapeData2.EffectiveObject1.Id.Equals(list_.Last().Id, StringComparison.Ordinal))
            {
                connectionData_0.ShapeData2.EffectiveObject2 = list_.Last().CloneDrawingObjectWithSameId();
            }
            if (connectionData_0.ShapeData1.EffectiveObject2 == null)
            {
                Merge merge = new()
                {
                    ConnectionPoint1 = lineTool.LineParam.StartPoint,
                    ConnectionPoint2 = lineTool2.LineParam.EndPoint
                };
                Merge revertConnectionType = merge;
                connectionData_0.ShapeData1.RevertConnectionType = revertConnectionType;
            }
            if (connectionData_0.ShapeData2.EffectiveObject2 == null)
            {
                Merge merge2 = new()
                {
                    ConnectionPoint1 = lineTool2.LineParam.StartPoint,
                    ConnectionPoint2 = lineTool.LineParam.EndPoint
                };
                Merge revertConnectionType2 = merge2;
                connectionData_0.ShapeData2.RevertConnectionType = revertConnectionType2;
            }
            List<IDrawObject> list_3 = [.. connectingResult2.OuterCloseShapeDrawObjects];
            IDrawObject? idrawObject_2 = null;
            int index = list_3.FindIndex(drawObject3 => drawObject3.Id.Equals(idrawObject_1.Id, StringComparison.Ordinal));
            int index2 = list_3.FindIndex(drawObject3 => drawObject3.Id.Equals(idrawObject_0.Id, StringComparison.Ordinal));
            if (index < 0 || index2 < 0)
            {
                return;
            }
            List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_3, index2, index);
            List<IDrawObject>? objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_3, index, index2);
            if (connectingResult2.IsGeneratedObject)
            {
                idrawObject_2 = list_3[connectingResult2.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_2 != null)
            {
                if (objectsBetweenIndexes.Any(drawObject3 => drawObject3.Id.Equals(idrawObject_2.Id, StringComparison.Ordinal)))
                {
                    connectionData_0.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any(drawObject3 => drawObject3.Id.Equals(idrawObject_2.Id, StringComparison.Ordinal)))
                {
                    connectionData_0.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            IDrawObject drawObject = list_3[index];
            list_3[index] = idrawObject_1;
            IDrawObject drawObject2 = list_3[index2];
            list_3[index2] = idrawObject_0;
            LineTool connectionLine = lineTool;
            LineTool connectionLine2 = lineTool2;
            UnitPoint unitPoint_7 = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            UnitPoint unitPoint_8 = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
            UnitPoint unitPoint2 = UnitPoint.Null;
            UnitPoint unitPoint3 = UnitPoint.Null;
            if (FindConnectionContacts(unitPoint_7, unitPoint_8, list_3, connectingResult3.OuterCloseShapeDrawObjects) is (var firstContact, var secondContact))
            {
                unitPoint2 = firstContact.Point;
                unitPoint3 = secondContact.Point;
            }
            list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3,
                bool_ ? connectionData_0.ShapeData1.EffectiveObject2 ?? idrawObject_1 : connectionData_0.ShapeData1.EffectiveObject1,
                bool_ ? connectionData_0.ShapeData1.EffectiveObject1 : connectionData_0.ShapeData1.EffectiveObject2,
                connectionLine, connectionLine2, 0.01, bool_, bool1: true, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint2, ref connectionData_0);
            RecordCornerMeetingPoints(connectionData_0.ShapeData1, drawObject2, drawObject);
            _ = list_3.RemoveAll(drawObject3 => list_3.FirstOrDefault(drawObject4 => drawObject4 is LineTool line && line.LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject3.Id, StringComparison.Ordinal) ?? false);
            _ = list_3.RemoveAll(drawObject3 => list_3.FirstOrDefault(drawObject4 => drawObject4 is CurveTool curve && Method30(curve.CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject3.Id, StringComparison.Ordinal) ?? false);
            List<IDrawObject> list4 = ConnectPartCommandHelper.UpdateCloseShape(connectingResult3.OuterCloseShapeDrawObjects, connectionData_0.ShapeData2.RequireEffectiveObject1(), connectionData_0.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint3, bool0: false, ref connectionData_0);
            if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(wPFCamCanvas, camshapeTool2, camshapeTool3, connectionLine, connectionLine2))
            {
                return;
            }
            list_3.AddRange(list4);
            list_3.Add(connectionLine);
            list_3.Add(connectionLine2);
            List<CloseShapeTool> list6 = [.. camshapeTool2.CAMShapeParam.ClosedShapeInnerObjects];
            list6.AddRange([.. camshapeTool3.CAMShapeParam.ClosedShapeInnerObjects]);
            List<CloseShapeTool> list7 = [.. camshapeTool2.CAMShapeParam.MarkingShapes];
            list7.AddRange([.. camshapeTool3.CAMShapeParam.MarkingShapes]);
            List<CloseShapeTool> list8 = [.. camshapeTool2.CAMShapeParam.OpenShapes];
            list8.AddRange([.. camshapeTool3.CAMShapeParam.OpenShapes]);
            List<IDrawObject> list9 = [.. camshapeTool2.CAMShapeParam.CommonCutObjects];
            list9.AddRange([.. camshapeTool3.CAMShapeParam.CommonCutObjects]);
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list_3);
            if (closeShapes.IsNullOrEmpty())
            {
                Method25();
                return;
            }
            closeShapes.AddRange(list6);
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, list7, list8, list9);
            if (cAMShapeTool == null)
            {
                Method25();
                return;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = camshapeTool2.DrawingFillColor;
            int_0++;
            if (!camshapeTool2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. camshapeTool2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
            }
            if (!camshapeTool3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. camshapeTool3.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
                else
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. camshapeTool3.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
            }
            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                connectionData_0.ConnectionIndex = int_0;
                connectionData_0.ParticipantCamShapes.Add(camshapeTool2);
                connectionData_0.ParticipantCamShapes.Add(camshapeTool3);
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer
                {
                    ConnectionsList = [connectionData_0]
                };
            }
            else
            {
                connectionData_0.ConnectionIndex = int_0;
                ConnectionData connectionData = connectionData_0;
                if (camshapeTool2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connectionData_0.ParticipantCamShapes.Add(camshapeTool2);
                }
                else
                {
                    ConnectionData? connectionData2 = camshapeTool2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData2 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
                    }
                }
                if (camshapeTool3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connectionData_0.ParticipantCamShapes.Add(camshapeTool3);
                }
                else
                {
                    ConnectionData? connectionData3 = camshapeTool3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData3 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                    }
                }
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_0);
            }
            Dictionary<string, UndoRedoPartConnectionData>? dictionary = CaptureCommonCutGroups(wPFCamCanvas, camshapeTool2, camshapeTool3);
            ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, camshapeTool2, camshapeTool3);
            if (string.IsNullOrEmpty(string_0))
            {
                string_0 = ApplicationExtensions.GetUniqueGroupPartFileName();
            }
            cAMShapeTool.Data = string_0;
            _ = new CCAImportExport().Save([cAMShapeTool], string_0);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool2);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool3);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool2);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool3);
            ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
            wPFCamCanvas.DataModel.DeselectedAllShapes();
            partConnectionEventArgs_0.IsNewPart = partConnectionEventArgs_0.PartData.Count == 0;
            if (camshapeTool2.Data is { } firstPartData)
            {
                partConnectionEventArgs_0.PartData.Add(firstPartData);
            }
            if (camshapeTool3.Data is { } secondPartData)
            {
                partConnectionEventArgs_0.PartData.Add(secondPartData);
            }
            _ = partConnectionEventArgs_0.PartData.Remove(string_0);
            partConnectionEventArgs_0.ConnectedShape = cAMShapeTool;
            partConnectionEventArgs_0.ConnectingLines.Clear();
            partConnectionEventArgs_0.ConnectingLines.Add(lineTool);
            partConnectionEventArgs_0.ConnectingLines.Add(lineTool2);
            List<LineTool> collection = [];
            List<CAMShapeTool> list10 =
            [
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool2, ref collection),
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool3, ref collection),
            ];
            partConnectionEventArgs_0.RealShapesToConnect = list10;
            partConnectionEventArgs_0.ConnectingLines.InsertRange(0, collection);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(camshapeTool2, camshapeTool3, cAMShapeTool, dictionary));
            ConnectPartCommandHelper.ConnectPartManuallyOnPartConnected(wPFCamCanvas, partConnectionEventArgs_0);
        }

        private IReadOnlyList<LineTool>? BuildCornerToEdgeLines(UnitPoint from, UnitPoint to, double width,
            UnitPoint nextStart, UnitPoint nextEnd, UnitPoint previousStart, UnitPoint previousEnd, double nextAngle, double previousAngle,
            List<IDrawObject> firstCorner, out List<IDrawObject> secondEdge, List<IDrawObject> firstContour, List<IDrawObject> secondContour,
            out bool keepFirstEdge)
        {
            secondEdge = [];
            keepFirstEdge = true;
            if (firstCorner.Count < 2 ||
                CreateCornerGuides(from, to, width, nextStart, nextEnd, previousStart, previousEnd, nextAngle, previousAngle)
                    is not { } guides ||
                FindContactOnEdge(guides.First, secondContour, from) is not { } initialContact ||
                FindConnectionContacts(guides.Second.LineParam.EndPoint, guides.Second.LineParam.StartPoint, firstContour, secondContour)
                    is not (var firstContact, var secondContact))
            {
                return null;
            }

            IDrawObject target = guides.EqualAngles ? initialContact.Edge : secondContact.Edge;
            LineTool? second = TrimConnectingLine(guides.Second, target, firstContact.Edge, to, from);
            LineTool first = LineTool.GetLine(new LineParameter(from, initialContact.Point));
            if (second == null || !AreDistinctConnectionLines(first, second))
            {
                return null;
            }

            secondEdge = [initialContact.Edge, secondContact.Edge];
            keepFirstEdge = !guides.Reversed;
            firstCorner[guides.Reversed ? 0 : 1] = firstContact.Edge;
            return [first, second];
        }

        private async Task ConnectCorners(CAMShapeTool camshapeTool_2, CAMShapeTool camshapeTool_3, ConnectingResult connectingResult_2, ConnectingResult connectingResult_3, double double_1)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            List<IDrawObject>? list_ = FindCornerNeighbors(connectingResult_3, MousePoint, double_1);
            if (list_ is not [var secondPrevious, var secondNext])
            {
                return;
            }
            UnitPoint unitPoint2 = MeetAtCorner(secondPrevious, secondNext);
            if (unitPoint2 == UnitPoint.Null)
            {
                return;
            }

            List<IDrawObject>? list_2 = FindCornerNeighbors(connectingResult_2, CornerConnectingPoint, double_1);
            if (list_2 is not [var previous, var next])
            {
                return;
            }
            UnitPoint unitPoint = MeetAtCorner(previous, next);
            if (unitPoint == UnitPoint.Null || GetCornerGuideEdges(previous, next) is not { } edges)
            {
                return;
            }

            (UnitPoint nextStart, UnitPoint nextEnd) = next is CurveTool
                ? (edges.Next.EndPoint, edges.Next.StartPoint)
                : (edges.Next.StartPoint, edges.Next.EndPoint);
            IReadOnlyList<LineTool>? lines = GetConnectingLinesFromPointsV3(unitPoint, unitPoint2, LineOffset,
                nextStart, nextEnd, edges.Previous.EndPoint, edges.Previous.StartPoint,
                edges.Next.Angle, edges.Previous.Angle, list_2, list_, connectingResult_2.OuterCloseShapeDrawObjects,
                connectingResult_3.OuterCloseShapeDrawObjects, out bool bool_);
            if (lines is not [var lineTool, var lineTool2])
            {
                return;
            }
            if (!await ConfirmConnection(wPFCamCanvas, lineTool, lineTool2, camshapeTool_2, camshapeTool_3).ConfigureAwait(true))
            {
                return;
            }

            IDrawObject idrawObject_2 = list_2[0];
            IDrawObject idrawObject_3 = list_2[1];
            if (!IsPossibleValidCornerConnectionBetween(list_2))
            {
                return;
            }
            IDrawObject idrawObject_0 = list_[0];
            IDrawObject idrawObject_1 = list_[1];
            if (!IsPossibleValidCornerConnectionBetween(list_))
            {
                return;
            }
            ConnectionData connectionData_0 = new()
            {
                ConnectionLine1 = lineTool,
                ConnectionLine2 = lineTool2
            };
            connectionData_0.ShapeData1.CamShapeId = camshapeTool_2.UniqueID;
            connectionData_0.ShapeData1.EffectiveObject1 = idrawObject_2.CloneDrawingObjectWithSameId();
            connectionData_0.ShapeData1.EffectiveObject2 = idrawObject_3.CloneDrawingObjectWithSameId();
            connectionData_0.ShapeData2.CamShapeId = camshapeTool_3.UniqueID;
            connectionData_0.ShapeData2.EffectiveObject1 = idrawObject_0.CloneDrawingObjectWithSameId();
            connectionData_0.ShapeData2.EffectiveObject2 = idrawObject_1.CloneDrawingObjectWithSameId();
            List<IDrawObject> list_3 = [.. connectingResult_2.OuterCloseShapeDrawObjects];
            List<IDrawObject> list_4 = [.. connectingResult_3.OuterCloseShapeDrawObjects];
            IDrawObject? idrawObject_4 = null;
            int index = list_3.FindIndex(drawObject5 => drawObject5.Id.Equals(idrawObject_3.Id, StringComparison.Ordinal));
            int index2 = list_3.FindIndex(drawObject5 => drawObject5.Id.Equals(idrawObject_2.Id, StringComparison.Ordinal));
            if (index < 0 || index2 < 0)
            {
                return;
            }
            List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_3, index2, index);
            List<IDrawObject>? objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_3, index, index2);
            if (connectingResult_2.IsGeneratedObject)
            {
                idrawObject_4 = list_3[connectingResult_2.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_4 != null)
            {
                if (objectsBetweenIndexes.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_4.Id, StringComparison.Ordinal)))
                {
                    connectionData_0.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_4.Id, StringComparison.Ordinal)))
                {
                    connectionData_0.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            IDrawObject drawObject = list_3[index];
            list_3[index] = idrawObject_3;
            IDrawObject drawObject2 = list_3[index2];
            list_3[index2] = idrawObject_2;
            LineTool connectionLine = connectionData_0.ConnectionLine1;
            LineTool connectionLine2 = connectionData_0.ConnectionLine2;
            UnitPoint unitPoint_ = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            UnitPoint unitPoint_2 = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
            UnitPoint unitPoint3 = UnitPoint.Null;
            UnitPoint unitPoint4 = UnitPoint.Null;
            if (FindConnectionContacts(unitPoint_, unitPoint_2, list_3, list_4) is (var firstContact, var secondContact))
            {
                unitPoint3 = firstContact.Point;
                unitPoint4 = secondContact.Point;
            }
            list_3 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_3,
                bool_ ? connectionData_0.ShapeData1.EffectiveObject2 : connectionData_0.ShapeData1.EffectiveObject1,
                bool_ ? connectionData_0.ShapeData1.EffectiveObject1 : connectionData_0.ShapeData1.EffectiveObject2,
                connectionLine, connectionLine2, 0.01, bool_, bool1: true, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint3, ref connectionData_0);
            RecordCornerMeetingPoints(connectionData_0.ShapeData1, drawObject2, drawObject);
            _ = list_3.RemoveAll(drawObject5 => list_3.FirstOrDefault(drawObject6 => drawObject6 is LineTool line && line.LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id, StringComparison.Ordinal) ?? false);
            _ = list_3.RemoveAll(drawObject5 => list_3.FirstOrDefault(drawObject6 => drawObject6 is CurveTool curve && Method30(curve.CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id, StringComparison.Ordinal) ?? false);
            IDrawObject? idrawObject_5 = null;
            int index3 = list_4.FindIndex(drawObject5 => drawObject5.Id.Equals(idrawObject_1.Id, StringComparison.Ordinal));
            int index4 = list_4.FindIndex(drawObject5 => drawObject5.Id.Equals(idrawObject_0.Id, StringComparison.Ordinal));
            if (index3 < 0 || index4 < 0)
            {
                return;
            }
            objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(list_4, index4, index3);
            objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(list_4, index3, index4);
            if (connectingResult_3.IsGeneratedObject)
            {
                idrawObject_5 = list_4[connectingResult_3.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && idrawObject_5 != null)
            {
                if (objectsBetweenIndexes.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_5.Id, StringComparison.Ordinal)))
                {
                    connectionData_0.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any(drawObject5 => drawObject5.Id.Equals(idrawObject_5.Id, StringComparison.Ordinal)))
                {
                    connectionData_0.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            IDrawObject drawObject3 = list_4[index3];
            list_4[index3] = idrawObject_1;
            IDrawObject drawObject4 = list_4[index4];
            list_4[index4] = idrawObject_0;
            list_4 = ConnectPartCommandHelper.UpdateCloseShapeForCorner(list_4,
                bool_ ? connectionData_0.ShapeData2.RequireEffectiveObject1() : connectionData_0.ShapeData2.RequireEffectiveObject2(),
                bool_ ? connectionData_0.ShapeData2.EffectiveObject2 : connectionData_0.ShapeData2.EffectiveObject1,
                connectionLine, connectionLine2, 0.01, !bool_, bool1: false, objectsBetweenIndexes, objectsBetweenIndexes2, unitPoint4, ref connectionData_0);
            RecordCornerMeetingPoints(connectionData_0.ShapeData2, drawObject4, drawObject3);
            _ = list_4.RemoveAll(drawObject5 => list_4.FirstOrDefault(drawObject6 => drawObject6 is LineTool line && line.LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id, StringComparison.Ordinal) ?? false);
            _ = list_4.RemoveAll(drawObject5 => list_4.FirstOrDefault(drawObject6 => drawObject6 is CurveTool curve && Method30(curve.CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id, StringComparison.Ordinal) ?? false);
            list_3.AddRange(list_4);
            list_3.Add(lineTool);
            list_3.Add(lineTool2);
            List<CloseShapeTool> list2 = [.. camshapeTool_2.CAMShapeParam.ClosedShapeInnerObjects];
            list2.AddRange([.. camshapeTool_3.CAMShapeParam.ClosedShapeInnerObjects]);
            List<CloseShapeTool> list3 = [.. camshapeTool_2.CAMShapeParam.MarkingShapes];
            list3.AddRange([.. camshapeTool_3.CAMShapeParam.MarkingShapes]);
            List<CloseShapeTool> list4 = [.. camshapeTool_2.CAMShapeParam.OpenShapes];
            list4.AddRange([.. camshapeTool_3.CAMShapeParam.OpenShapes]);
            List<IDrawObject> list5 = [.. camshapeTool_2.CAMShapeParam.CommonCutObjects];
            list5.AddRange([.. camshapeTool_3.CAMShapeParam.CommonCutObjects]);
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(list_3);
            if (closeShapes.IsNullOrEmpty())
            {
                Method25();
                return;
            }
            closeShapes.AddRange(list2);
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, list3, list4, list5);
            if (cAMShapeTool == null)
            {
                Method25();
                return;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = camshapeTool_2.DrawingFillColor;
            int_0++;
            if (!camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
            }
            if (!camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
                else
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
            }
            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                connectionData_0.ConnectionIndex = int_0;
                connectionData_0.ParticipantCamShapes.Add(camshapeTool_2);
                connectionData_0.ParticipantCamShapes.Add(camshapeTool_3);
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer
                {
                    ConnectionsList = [connectionData_0]
                };
            }
            else
            {
                connectionData_0.ConnectionIndex = int_0;
                ConnectionData connectionData = connectionData_0;
                if (camshapeTool_2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connectionData_0.ParticipantCamShapes.Add(camshapeTool_2);
                }
                else
                {
                    ConnectionData? connectionData2 = camshapeTool_2.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData2 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
                    }
                }
                if (camshapeTool_3.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connectionData_0.ParticipantCamShapes.Add(camshapeTool_3);
                }
                else
                {
                    ConnectionData? connectionData3 = camshapeTool_3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData3 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                    }
                }
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connectionData_0);
            }
            Dictionary<string, UndoRedoPartConnectionData>? dictionary = CaptureCommonCutGroups(wPFCamCanvas, camshapeTool_2, camshapeTool_3);
            ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, camshapeTool_2, camshapeTool_3);
            if (string.IsNullOrEmpty(string_0))
            {
                string_0 = ApplicationExtensions.GetUniqueGroupPartFileName();
            }
            cAMShapeTool.Data = string_0;
            _ = new CCAImportExport().Save([cAMShapeTool], string_0);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_2);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool_3);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_2);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool_3);
            ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
            wPFCamCanvas.DataModel.DeselectedAllShapes();
            partConnectionEventArgs_0.IsNewPart = partConnectionEventArgs_0.PartData.Count == 0;
            if (camshapeTool_2.Data is { } firstPartData)
            {
                partConnectionEventArgs_0.PartData.Add(firstPartData);
            }
            if (camshapeTool_3.Data is { } secondPartData)
            {
                partConnectionEventArgs_0.PartData.Add(secondPartData);
            }
            _ = partConnectionEventArgs_0.PartData.Remove(string_0);
            partConnectionEventArgs_0.ConnectedShape = cAMShapeTool;
            partConnectionEventArgs_0.ConnectingLines.Clear();
            partConnectionEventArgs_0.ConnectingLines.Add(lineTool);
            partConnectionEventArgs_0.ConnectingLines.Add(lineTool2);
            List<LineTool> collection = [];
            List<CAMShapeTool> list6 =
            [
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_2, ref collection),
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool_3, ref collection),
            ];
            partConnectionEventArgs_0.RealShapesToConnect = list6;
            partConnectionEventArgs_0.ConnectingLines.InsertRange(0, collection);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(camshapeTool_2, camshapeTool_3, cAMShapeTool, dictionary));
            ConnectPartCommandHelper.ConnectPartManuallyOnPartConnected(wPFCamCanvas, partConnectionEventArgs_0);
        }

        private static void RecordCornerMeetingPoints(ShapeData shape, IDrawObject previous, IDrawObject next)
        {
            if (shape.RevertConnectionType is not Meet meet)
            {
                return;
            }
            if (previous is LineTool previousLine)
            {
                meet.MeetingPoint1 = previousLine.LineParam.EndPoint;
            }
            else if (previous is CurveTool previousCurve)
            {
                meet.MeetingPoint1 = previousCurve.CurveParam.EndPoint;
                shape.EffectiveObject1 = previousCurve;
            }
            if (next is LineTool nextLine)
            {
                meet.MeetingPoint2 = nextLine.LineParam.StartPoint;
            }
            else if (next is CurveTool nextCurve)
            {
                meet.MeetingPoint2 = nextCurve.CurveParam.StartPoint;
                shape.EffectiveObject2 = nextCurve;
            }
        }

        public static bool IsPossibleValidCornerConnectionBetween(IReadOnlyList<IDrawObject> list1)
        {
            ArgumentNullException.ThrowIfNull(list1);
            if (list1.Count < 2)
            {
                return false;
            }

            IDrawObject first = list1[0];
            IDrawObject second = list1[^1];
            return (first, second) switch
            {
                (LineTool, LineTool or CurveTool) or (CurveTool, LineTool) =>
                    MeetAtCorner(first, second, adjustEndpoints: false) != UnitPoint.Null,
                _ => true
            };
        }

        private static List<IDrawObject>? FindCornerNeighbors(ConnectingResult selection, UnitPoint point, double tolerance)
        {
            List<IDrawObject> contour = selection.OuterCloseShapeDrawObjects;
            int index = selection.ObjectIndex;
            if (contour.Count < 2 || index < 0 || index >= contour.Count)
            {
                return null;
            }

            IDrawObject selected = contour[index];
            int previousIndex = ShapeHelper.GetPreviousIndex(index, contour.Count);
            int nextIndex = ShapeHelper.GetNextIndex(index, contour.Count);
            if (selected.ShapeParam.IsGeneratedObject())
            {
                return previousIndex < 0 || nextIndex < 0 || previousIndex == nextIndex
                    ? null
                    : CloneCornerNeighbors(contour[previousIndex], contour[nextIndex]);
            }

            UnitPoint start = ShapeHelper.GetStartPoint(selected);
            bool atStart = start.IsConnected(point, tolerance);
            UnitPoint corner = atStart ? start : ShapeHelper.GetEndPoint(selected);
            IDrawObject neighbor = contour[atStart ? previousIndex : nextIndex];
            UnitPoint neighborEndpoint = atStart ? ShapeHelper.GetEndPoint(neighbor) : ShapeHelper.GetStartPoint(neighbor);
            (IDrawObject first, IDrawObject second) = atStart ? (neighbor, selected) : (selected, neighbor);
            return corner.IsConnected(point, tolerance) && neighborEndpoint.IsConnected(corner, tolerance)
                ? CloneCornerNeighbors(first, second)
                : null;
        }

        private static List<IDrawObject>? CloneCornerNeighbors(IDrawObject previous, IDrawObject next)
        {
            return previous.CloneDrawingObjectWithSameId() is { } previousClone &&
                next.CloneDrawingObjectWithSameId() is { } nextClone
                ? [previousClone, nextClone]
                : null;
        }

        private void Method25()
        {
            foreach (LineTool line in projectionLines)
            {
                CurrentCanvas.DataModel.BackgroundLayer.DeleteObject(line);
            }
            projectionLines = [];
            PreviousObject = null;
            NextObject = null;
            FirstShape = null;
            FirstSelection = null;
        }

        private static (ConnectionContact First, ConnectionContact Second)? FindConnectionContacts(UnitPoint start, UnitPoint end,
            IReadOnlyList<IDrawObject> firstContour, IReadOnlyList<IDrawObject> secondContour)
        {
            LineParameter line = new(start, end);
            return FindContactOnContour(line, firstContour, end) is { } first &&
                FindContactOnContour(line, secondContour, first.Point) is { } second
                ? (first, second)
                : null;
        }

        private static ConnectionContact? FindContactOnContour(LineParameter line, IReadOnlyList<IDrawObject> contour, UnitPoint target)
        {
            const double tolerance = 0.01;
            List<ConnectionContact> contacts = [];
            foreach (IDrawObject edge in contour)
            {
                List<UnitPoint> points = GetIntersectingPoint(edge, line);
                _ = points.RemoveAll(point => !ShapeHelper.IsPointOnGeometry(edge, point, tolerance));
                if (points.Count > 0)
                {
                    UnitPoint nearest = points.MinBy(point => PointHelper.Distance(target.XWhole, target.YWhole, point.XWhole, point.YWhole, bool0: true));
                    contacts.Add(new ConnectionContact(edge, nearest));
                }
            }
            return contacts.MinBy(contact => PointHelper.Distance(target.XWhole, target.YWhole, contact.Point.XWhole, contact.Point.YWhole, bool0: true));
        }

        private ConnectionContact? FindContactOnEdge(LineTool guide, IReadOnlyList<IDrawObject> contour, UnitPoint origin)
        {
            LineParameter line = new(guide.LineParam.StartPoint, guide.LineParam.EndPoint);
            List<ConnectionContact> contacts = [];
            foreach (IDrawObject edge in contour)
            {
                List<UnitPoint> points = GetIntersectingPoint(edge, line);
                _ = points.RemoveAll(point => !edge.PointInObject(CurrentCanvas, point));
                if (points.Count > 0)
                {
                    UnitPoint nearest = points.MinBy(point => PointHelper.Distance(origin.XWhole, origin.YWhole, point.XWhole, point.YWhole, bool0: false));
                    contacts.Add(new ConnectionContact(edge, nearest));
                }
            }
            return contacts.MinBy(contact => PointHelper.Distance(origin.XWhole, origin.YWhole, contact.Point.XWhole, contact.Point.YWhole, bool0: true));
        }

        private static Dictionary<string, UndoRedoPartConnectionData>? CaptureCommonCutGroups(CamCanvas canvas, CAMShapeTool first, CAMShapeTool second)
        {
            Dictionary<string, UndoRedoPartConnectionData> snapshot = [];
            CaptureCommonCutGroup(canvas, first, snapshot);
            CaptureCommonCutGroup(canvas, second, snapshot);
            return snapshot.Count > 0 ? snapshot : null;
        }

        private static void CaptureCommonCutGroup(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_2, Dictionary<string, UndoRedoPartConnectionData> dictionary_0)
        {
            if (camshapeTool_2.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)
            {
                return;
            }
            IEnumerable<CAMShapeTool> enumerable = from cAMShapeTool in wpfcamCanvas_0.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                   where cAMShapeTool.CommoncutGroupId == camshapeTool_2.CommoncutGroupId
                                                   select cAMShapeTool;
            foreach (CAMShapeTool item in enumerable)
            {
                dictionary_0[item.UniqueID] = new UndoRedoPartConnectionData
                {
                    Camshape = item,
                    CommonCutGroupId = item.CommoncutGroupId
                };
            }
        }

        private static List<UnitPoint> GetIntersectingPoint(IDrawObject drawObject, LineParameter lineParam)
        {
            List<UnitPoint> list_0 = [];
            ArgumentNullException.ThrowIfNull(drawObject);
            ArgumentNullException.ThrowIfNull(lineParam);
            LightLineParameter lightLineParameter = new(lineParam);
            switch (drawObject)
            {
                case { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter lineParameter }:
                    {
                        UnitPoint unitPoint3 = LineHelper.FindApparentIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParam.StartPoint, lineParam.EndPoint, bool0: false, bool1: true);
                        if (!(unitPoint3 == UnitPoint.Empty))
                        {
                            list_0.Add(unitPoint3);
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circleParameter }:
                    {
                        double double_ = 0.0;
                        double double_2 = 0.0;
                        double double_3 = 0.0;
                        double double_4 = 0.0;
                        int num3 = CircleHelper.CircleLineIntersects(circleParameter.CenterPoint.XWhole, circleParameter.CenterPoint.YWhole, circleParameter.Radius, lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, ref double_, ref double_2, ref double_3, ref double_4);
                        if (num3 > 0)
                        {
                            list_0.Add(new UnitPoint(double_, double_2));
                            list_0.Add(new UnitPoint(double_3, double_4));
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc }:
                    AddCurveIntersections(arc.GetLightCurveParameter(), lineParam, lightLineParameter, list_0);
                    break;
                case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve }:
                    LightCurveParameter shape = new(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius,
                        curve.StartPoint.XWhole, curve.StartPoint.YWhole, curve.EndPoint.XWhole, curve.EndPoint.YWhole,
                        curve.StartAngle, curve.EndAngle, curve.Direction);
                    AddCurveIntersections(shape, lineParam, lightLineParameter, list_0);
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    {
                        EllipseTool ellipseTool_ = ellipse;
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipseTool_, LineTool.GetLine(lineParam), bool0: true, bool1: true);
                        if (intersectionPoint.Count > 0)
                        {
                            UnitPoint item = intersectionPoint.OrderBy(unitPoint_0 => PointHelper.Distance(lineParam.StartPoint, unitPoint_0)).First();
                            list_0.Add(item);
                        }
                        break;
                    }
                case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.EShape.PolyLine:
                    {
                        PolyLineTool polyLineTool = polyLine;
                        List<UnitPoint> list_1 = polyLineTool.PolyLineParam.PolylinePoints;
                        for (int index = 0; index + 1 < list_1.Count; index++)
                        {
                            UnitPoint point = UnitPoint.Empty;
                            _ = LineHelper.LinesIntersect(list_1[index], list_1[index + 1], lineParam.StartPoint, lineParam.EndPoint, ref point, bool0: false, bool1: true);
                            if (!point.IsEmpty)
                            {
                                list_0.Add(point);
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
            return list_0;
        }

        private static void AddCurveIntersections(LightCurveParameter curve, LineParameter lineParam,
            LightLineParameter lineDirection, List<UnitPoint> points)
        {
            UnitPoint first = UnitPoint.Empty;
            UnitPoint second = UnitPoint.Empty;
            double angle = LineHelper.LineAngleR(lineDirection.X1, lineDirection.Y1, lineDirection.X2, lineDirection.Y2, 0.0);
            double length = lineParam.Length;
            UnitPoint ahead = HitUtil.LineEndpointFloating(lineParam.StartPoint, angle, length, bool0: false);
            UnitPoint behind = HitUtil.LineEndpointFloating(lineParam.StartPoint, angle + Math.PI, length, bool0: false);
            LightLineParameter line = new(ahead.XWhole, ahead.YWhole, behind.XWhole, behind.YWhole);
            if (ShapeIntersectionHelper.CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance,
                ref first, ref second) > 0)
            {
                points.Add(first);
                points.Add(second);
            }
        }

        private static double Method30(double double_1)
        {
            return double_1.RoundToSmallPrecision() % 360.0;
        }
    }
}
