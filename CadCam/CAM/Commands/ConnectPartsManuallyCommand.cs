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

        private readonly PartConnectionEventArgs partConnectionEventArgs;

        private static int connectionIndex;
        private string data = string.Empty;

        private LineTool[] projectionLines = [];
        private UnitPoint start2;
        private IDrawObject? PreviousObject { get; set; }
        private IDrawObject? NextObject { get; set; }
        private UnitPoint CornerConnectingPoint { get; set; }
        public bool IsCurrentConnectionOnCorner { get; set; }
        public double LineOffset { get; set; }
        private CAMShapeTool? FirstShape { get; set; }
        private ConnectingResult? FirstSelection { get; set; }

        public ConnectPartsManuallyCommand()
        {
            partConnectionEventArgs = new PartConnectionEventArgs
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
                        UpdateEdgeGuide(mousePoint);
                    }
                    else
                    {
                        UpdatePointGuide(mousePoint);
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
                        bool continueCommand = await HandleClickAsync(mousePoint).ConfigureAwait(true);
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
            ClearGuides();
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
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_CONNECTION_START_POINT"),
                (CommandEnums.CommandStatusExtended.Step2, "INPUT_THE_CONNECTION_WIDTH"),
                (CommandEnums.CommandStatusExtended.Step3, "SELECT_CONNECTION_END_POINT"));
        }

        private async Task ConnectEdges(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, ConnectionData connection, ConnectingResult firstConnectingResult, ConnectingResult secondConnectingResult)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            if (connection == null || connection.ConnectionLine1 == null || connection.ConnectionLine2 == null)
            {
                return;
            }
            LineTool connectionLine = connection.ConnectionLine1;
            LineTool connectionLine2 = connection.ConnectionLine2;
            if (!await ConfirmConnection(wPFCamCanvas, connectionLine, connectionLine2, firstCamShape, secondCamShape).ConfigureAwait(true))
            {
                return;
            }

            UnitPoint unitPoint = UnitPoint.Null;
            UnitPoint point = UnitPoint.Null;
            if (FindConnectionContacts(start2, MousePoint, firstConnectingResult.OuterCloseShapeDrawObjects, secondConnectingResult.OuterCloseShapeDrawObjects) is (var firstContact, var secondContact))
            {
                unitPoint = firstContact.Point;
                point = secondContact.Point;
            }
            List<IDrawObject> drawObjects = ConnectPartCommandHelper.UpdateCloseShape(firstConnectingResult.OuterCloseShapeDrawObjects, connection.ShapeData1.RequireEffectiveObject1(), connection.ShapeData1.EffectiveObject2, connectionLine, connectionLine2, 0.01, unitPoint, includeArcs: true, ref connection);
            List<IDrawObject> collection = ConnectPartCommandHelper.UpdateCloseShape(secondConnectingResult.OuterCloseShapeDrawObjects, connection.ShapeData2.RequireEffectiveObject1(), connection.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, point, includeArcs: false, ref connection);
            if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(wPFCamCanvas, firstCamShape, secondCamShape, connectionLine, connectionLine2))
            {
                return;
            }
            drawObjects.AddRange(collection);
            drawObjects.Add(connectionLine);
            drawObjects.Add(connectionLine2);
            List<CloseShapeTool> otherCloseShapes = [.. firstCamShape.CAMShapeParam.ClosedShapeInnerObjects];
            otherCloseShapes.AddRange([.. secondCamShape.CAMShapeParam.ClosedShapeInnerObjects]);
            List<CloseShapeTool> thirdCloseShapes = [.. firstCamShape.CAMShapeParam.MarkingShapes];
            thirdCloseShapes.AddRange([.. secondCamShape.CAMShapeParam.MarkingShapes]);
            List<CloseShapeTool> fourthCloseShapes = [.. firstCamShape.CAMShapeParam.OpenShapes];
            fourthCloseShapes.AddRange([.. secondCamShape.CAMShapeParam.OpenShapes]);
            List<IDrawObject> otherDrawObjects = [.. firstCamShape.CAMShapeParam.CommonCutObjects];
            otherDrawObjects.AddRange([.. secondCamShape.CAMShapeParam.CommonCutObjects]);
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(drawObjects);
            if (closeShapes.IsNullOrEmpty())
            {
                ClearGuides();
                return;
            }
            closeShapes.AddRange(otherCloseShapes);
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, thirdCloseShapes, fourthCloseShapes, otherDrawObjects);
            if (cAMShapeTool == null)
            {
                ClearGuides();
                return;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = firstCamShape.DrawingFillColor;
            connectionIndex++;
            if (!firstCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. firstCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
            }
            if (!secondCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. secondCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
                else
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. secondCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
            }
            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                connection.ConnectionIndex = connectionIndex;
                connection.ParticipantCamShapes.Add(firstCamShape);
                connection.ParticipantCamShapes.Add(secondCamShape);
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([connection]);
            }
            else
            {
                connection.ConnectionIndex = connectionIndex;
                ConnectionData connectionData = connection;
                if (firstCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connection.ParticipantCamShapes.Add(firstCamShape);
                }
                else
                {
                    ConnectionData? connectionData2 = firstCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData2 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
                    }
                }
                if (secondCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    connection.ParticipantCamShapes.Add(secondCamShape);
                }
                else
                {
                    ConnectionData? connectionData3 = secondCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData3 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                    }
                }
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(connection);
            }
            Dictionary<string, UndoRedoPartConnectionData>? dictionary = CaptureCommonCutGroups(wPFCamCanvas, firstCamShape, secondCamShape);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, firstCamShape);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, secondCamShape);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(firstCamShape);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(secondCamShape);
            ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, firstCamShape, secondCamShape);
            if (string.IsNullOrEmpty(data))
            {
                data = ApplicationExtensions.GetUniqueGroupPartFileName();
            }
            cAMShapeTool.Data = data;
            _ = new CCAImportExport().Save([cAMShapeTool], data);
            ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
            wPFCamCanvas.DataModel.DeselectedAllShapes();
            partConnectionEventArgs.IsNewPart = partConnectionEventArgs.PartData.Count == 0;
            if (firstCamShape.Data is { } firstPartData)
            {
                partConnectionEventArgs.PartData.Add(firstPartData);
            }
            if (secondCamShape.Data is { } secondPartData)
            {
                partConnectionEventArgs.PartData.Add(secondPartData);
            }
            _ = partConnectionEventArgs.PartData.Remove(data);
            partConnectionEventArgs.ConnectedShape = cAMShapeTool;
            partConnectionEventArgs.ConnectingLines.Clear();
            partConnectionEventArgs.ConnectingLines.Add(connectionLine);
            partConnectionEventArgs.ConnectingLines.Add(connectionLine2);
            List<LineTool> collection2 = [];
            List<CAMShapeTool> realShapesToConnect =
            [
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, firstCamShape, ref collection2),
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, secondCamShape, ref collection2),
            ];
            partConnectionEventArgs.RealShapesToConnect = realShapesToConnect;
            partConnectionEventArgs.ConnectingLines.InsertRange(0, collection2);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(firstCamShape, secondCamShape, cAMShapeTool, dictionary));
            ConnectPartCommandHelper.ConnectPartManuallyOnPartConnected(wPFCamCanvas, partConnectionEventArgs);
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

        public static IReadOnlyList<LineTool> GetConnectingLinesFromPoints(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double lineOffset)
        {
            double num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint);
            lineOffset /= 2.0;
            double angle = ConversionHelper.DegressToRadians(num + 90.0);
            UnitPoint p = HitUtil.LineEndpointFloating(firstUnitPoint, angle, lineOffset, roundToWhole: false);
            UnitPoint p2 = HitUtil.LineEndpointFloating(secondUnitPoint, angle, lineOffset, roundToWhole: false);
            double offsetAngle = ConversionHelper.DegressToRadians(num - 90.0);
            UnitPoint p3 = HitUtil.LineEndpointFloating(secondUnitPoint, offsetAngle, lineOffset, roundToWhole: false);
            UnitPoint p4 = HitUtil.LineEndpointFloating(firstUnitPoint, offsetAngle, lineOffset, roundToWhole: false);
            LineTool item = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p, p2));
            LineTool shape = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(p3, p4));
            return [item, shape];
        }

        public IReadOnlyList<LineTool>? GetConnectingLinesFromPointsV3(UnitPoint from, UnitPoint unitPoint, double lineOffset,
            UnitPoint firstStartPoint, UnitPoint firstEndPoint, UnitPoint secondEndPoint, UnitPoint secondStartPoint, double firstAngle, double secondAngle,
            IList<IDrawObject> firstCorner, IList<IDrawObject> secondCorner, IReadOnlyList<IDrawObject> firstOuterCloseShapeDrawObjects, IReadOnlyList<IDrawObject> secondOuterCloseShapeDrawObjects,
            out bool isReversed)
        {
            ArgumentNullException.ThrowIfNull(firstCorner);
            ArgumentNullException.ThrowIfNull(secondCorner);
            ArgumentNullException.ThrowIfNull(firstOuterCloseShapeDrawObjects);
            ArgumentNullException.ThrowIfNull(secondOuterCloseShapeDrawObjects);
            isReversed = true;
            if (firstCorner.Count < 2 || secondCorner.Count < 2 ||
                CreateCornerGuides(from, unitPoint, lineOffset, firstStartPoint, firstEndPoint, secondEndPoint, secondStartPoint, firstAngle, secondAngle)
                    is not { } guides)
            {
                return null;
            }

            if (FindConnectionContacts(guides.Second.LineParam.EndPoint, guides.Second.LineParam.StartPoint, firstOuterCloseShapeDrawObjects, secondOuterCloseShapeDrawObjects)
                is not (var firstContact, var secondContact))
            {
                return null;
            }

            LineTool? second = TrimConnectingLine(guides.Second, secondContact.Edge, firstContact.Edge, unitPoint, from);
            if (second == null || !AreDistinctConnectionLines(guides.First, second))
            {
                return null;
            }

            isReversed = !guides.Reversed;
            firstCorner[guides.Reversed ? 0 : 1] = firstContact.Edge;
            secondCorner[guides.Reversed ? 1 : 0] = secondContact.Edge;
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
            UnitPoint far = HitUtil.LineEndpointFloating(CornerConnectingPoint, 0.0, PointHelper.Distance(from, to), roundToWhole: false);
            UnitPoint start = HitUtil.LineEndpointFloating(CornerConnectingPoint, along, 0.0, roundToWhole: false);
            UnitPoint end = HitUtil.LineEndpointFloating(far, along, 0.0, roundToWhole: false);
            UnitPoint offsetEnd = HitUtil.LineEndpointFloating(far, across, width, roundToWhole: false);
            UnitPoint offsetStart = HitUtil.LineEndpointFloating(CornerConnectingPoint, across, width, roundToWhole: false);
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

        private void ResetSelection()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
            FirstShape = null;
            FirstSelection = null;
        }

        private void ShowCornerGuide(UnitPoint cornerConnectingPoint, double lineOffset)
        {
            double length = lineOffset / 2.0;
            start2 = cornerConnectingPoint;
            CornerConnectingPoint = cornerConnectingPoint;
            double num = ConversionHelper.DegressToRadians(-90.0);
            double angle = ConversionHelper.DegressToRadians(90.0);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(start2, num, length, roundToWhole: false);
            UnitPoint end = HitUtil.LineEndpointFloating(start2, angle, length, roundToWhole: false);
            CreateProjectionLines(unitPoint, end);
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

        private void ShowPointGuide(UnitPoint start, UnitPoint secondUnitPoint, double lineOffset)
        {
            double length = lineOffset / 2.0;
            double num = ConversionHelper.DegressToRadians(-90.0);
            double angle = ConversionHelper.DegressToRadians(90.0);
            double length2 = PointHelper.Distance(start, secondUnitPoint);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(start, 0.0, length2, roundToWhole: false);
            UnitPoint first = HitUtil.LineEndpointFloating(start, num, length, roundToWhole: false);
            UnitPoint fourth = HitUtil.LineEndpointFloating(start, angle, length, roundToWhole: false);
            UnitPoint second = HitUtil.LineEndpointFloating(unitPoint, num, length, roundToWhole: false);
            UnitPoint third = HitUtil.LineEndpointFloating(unitPoint, angle, length, roundToWhole: false);
            SetProjectionPoints(first, second, third, fourth);
        }

        private void UpdatePointGuide(UnitPoint unitPoint)
        {
            if (projectionLines.Length == 0)
            {
                return;
            }

            ShowPointGuide(start2, unitPoint, LineOffset);
            double degree = LineHelper.LineAngle(start2, unitPoint);
            foreach (LineTool line in projectionLines)
            {
                line.RotateShape(degree, start2);
            }
        }

        private void ShowEdgeGuide(UnitPoint unitPoint, double lineOffset)
        {
            if (PreviousObject is { } previous && NextObject is { } next &&
                GetCornerGuideEdges(previous, next) is { } edges)
            {
                LineParameter first = edges.Previous;
                LineParameter second = edges.Next;
                UpdateCornerProjection(unitPoint, lineOffset, second.EndPoint, second.StartPoint,
                    first.EndPoint, first.StartPoint, second.Angle, first.Angle);
            }
        }

        private void UpdateCornerProjection(UnitPoint secondUnitPoint, double lineOffset, UnitPoint firstEndPoint, UnitPoint firstStartPoint, UnitPoint secondEndPoint, UnitPoint secondStartPoint, double lineAngle, double rayAngle)
        {
            double angle = LineHelper.LineAngle(CornerConnectingPoint, secondUnitPoint);
            LineTool lineTool = (LineTool)ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(CornerConnectingPoint, secondUnitPoint));
            lineTool.LineParam.Angle = angle;
            double num = LineHelper.AngleBetweenTwoLines(firstEndPoint, firstStartPoint, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            double cornerAngle = LineHelper.AngleBetweenTwoLines(secondEndPoint, secondStartPoint, lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint);
            _ = ConversionHelper.DegressToRadians(-90.0);
            _ = ConversionHelper.DegressToRadians(90.0);
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint second = UnitPoint.Empty;
            UnitPoint third = UnitPoint.Empty;
            UnitPoint fourth = UnitPoint.Empty;
            double length = PointHelper.Distance(CornerConnectingPoint, secondUnitPoint);
            UnitPoint start = HitUtil.LineEndpointFloating(CornerConnectingPoint, ConversionHelper.DegressToRadians(0.0), length, roundToWhole: false);
            double rayAngleRadians;
            double rightAngleRadians;
            if (num > cornerAngle)
            {
                rayAngleRadians = ConversionHelper.DegressToRadians(rayAngle);
                rightAngleRadians = ConversionHelper.DegressToRadians(90.0);
                unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, rayAngleRadians, 0.0, roundToWhole: false);
                second = HitUtil.LineEndpointFloating(CornerConnectingPoint, rightAngleRadians, lineOffset, roundToWhole: false);
                third = HitUtil.LineEndpointFloating(start, rightAngleRadians, lineOffset, roundToWhole: false);
                fourth = HitUtil.LineEndpointFloating(start, rayAngleRadians, 0.0, roundToWhole: false);
            }
            else if (num < cornerAngle)
            {
                rayAngleRadians = ConversionHelper.DegressToRadians(lineAngle);
                rightAngleRadians = ConversionHelper.DegressToRadians(-90.0);
                unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, rayAngleRadians, 0.0, roundToWhole: false);
                second = HitUtil.LineEndpointFloating(CornerConnectingPoint, rightAngleRadians, lineOffset, roundToWhole: false);
                third = HitUtil.LineEndpointFloating(start, rightAngleRadians, lineOffset, roundToWhole: false);
                fourth = HitUtil.LineEndpointFloating(start, rayAngleRadians, 0.0, roundToWhole: false);
            }
            else if (num.EqualsInPrecision4(cornerAngle))
            {
                rayAngleRadians = ConversionHelper.DegressToRadians(lineAngle);
                rightAngleRadians = ConversionHelper.DegressToRadians(-90.0);
                unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, rayAngleRadians, 0.0, roundToWhole: false);
                second = HitUtil.LineEndpointFloating(CornerConnectingPoint, rightAngleRadians, lineOffset, roundToWhole: false);
                third = HitUtil.LineEndpointFloating(start, rightAngleRadians, lineOffset, roundToWhole: false);
                fourth = HitUtil.LineEndpointFloating(start, rayAngleRadians, 0.0, roundToWhole: false);
            }
            SetProjectionPoints(unitPoint, second, third, fourth);
        }

        private void UpdateEdgeGuide(UnitPoint unitPoint)
        {
            if (projectionLines.Length == 0)
            {
                return;
            }

            ShowEdgeGuide(unitPoint, LineOffset);
            double degree = LineHelper.LineAngle(CornerConnectingPoint, unitPoint);
            foreach (LineTool line in projectionLines)
            {
                line.RotateShape(degree, CornerConnectingPoint);
            }
        }

        public void InitializeProjectionLinesV2(UnitPoint unitPoint, double num, double lineOffset, ConnectingResult connectingResult2)
        {
            ArgumentNullException.ThrowIfNull(connectingResult2);
            projectionLines = [];
            PreviousObject = null;
            NextObject = null;
            if (FindCornerNeighbors(connectingResult2, unitPoint, num) is not [var previous, var next])
            {
                return;
            }
            PreviousObject = previous;
            NextObject = next;
            if (previous is LineTool && next is LineTool)
            {
                ConnectAtMeetingLines(lineOffset);
            }
            else if ((previous is CurveTool && next is LineTool) || (previous is LineTool && next is CurveTool))
            {
                ConnectAtCorner(lineOffset);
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
            UnitPoint point = LineHelper.FindApparentIntersectPoint(next, previous, requireOnFirst: true, requireOnSecond: true);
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
            if (IntersectionHelper.CurveLineIntersection(curve, line, ref point, ref other, nearLineEnd: false) == 0)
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

        private void ConnectAtMeetingLines(double lineOffset)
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
            start2 = point;
            CornerConnectingPoint = point;
            if (!point.IsConnected(next.LineParam.EndPoint))
            {
                next.ShapeParam.ChangeParameterOrder();
            }
            ShowFloatingGuide(lineOffset);
        }

        private void ConnectAtCorner(double lineOffset)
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
                ShowFloatingGuide(lineOffset);
            }
        }

        private void ShowFloatingGuide(double length)
        {
            double num = ConversionHelper.DegressToRadians(-90.0);
            double angle = ConversionHelper.DegressToRadians(90.0);
            UnitPoint unitPoint = HitUtil.LineEndpointFloating(CornerConnectingPoint, num, 0.0, roundToWhole: false);
            UnitPoint end = HitUtil.LineEndpointFloating(CornerConnectingPoint, angle, length, roundToWhole: false);
            CreateProjectionLines(unitPoint, end);
        }

        private static int ResolveGeneratedCornerIndex(CloseShapeTool closeShape, int index3, UnitPoint unitPoint, double tolerance)
        {
            List<IDrawObject> drawingObjects = closeShape.CloseShapeParam.DrawingObjects;
            if (index3 < 0 || index3 >= drawingObjects.Count)
            {
                return -1;
            }
            IDrawObject drawObject2 = drawingObjects[index3];
            if (IsGeneratedArc(drawObject2))
            {
                return index3;
            }
            int num = (index3 == 0) ? (drawingObjects.Count - 1) : (index3 - 1);
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject2);
            UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject2);
            double startDistance = PointHelper.Distance(startPoint, unitPoint);
            double endDistance = PointHelper.Distance(endPoint, unitPoint);
            bool flag = false;
            if (startPoint.IsConnected(unitPoint, tolerance))
            {
                flag = true;
            }
            else if (!flag && endPoint.IsConnected(unitPoint, tolerance))
            {
                flag = true;
            }
            if (!flag)
            {
                return index3;
            }
            if (startDistance < endDistance)
            {
                return IsGeneratedArc(drawingObjects[num]) ? num : index3;
            }
            int nextIndex = ShapeHelper.GetNextIndex(index3, drawingObjects.Count);
            IDrawObject drawObject = drawingObjects[nextIndex];
            return IsGeneratedArc(drawObject) ? nextIndex : index3;
        }

        private ConnectingResult FindConnectionTarget(CamCanvas wPFCamCanvas, UnitPoint unitPoint, CAMShapeTool camShape)
        {
            ConnectingResult connectingResult = new()
            {
                IsClickedOnSPorEP = false,
                ObjectIndex = -1,
                OuterCloseShapeDrawObjects = camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects
            };
            ConnectingResult connectingResult2 = connectingResult;
            List<IDrawObject> list = [.. camShape.CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects];
            if (list is [EllipseTool ellipse])
            {
                list = [.. EllipseHelper.ConvertEllipseToLines(ellipse)];
                if (list.Count != 0)
                {
                    List<IDrawObject> outerCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(list, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                    connectingResult2.OuterCloseShapeDrawObjects = outerCloseShapeDrawObjects;
                }
            }
            try
            {
                CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
                if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint))
                {
                    return connectingResult2;
                }
                ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, MousePoint);
                if (@class == null || @class.IsInnerContour)
                {
                    connectingResult2.OuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(connectingResult2.OuterCloseShapeDrawObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                    return connectingResult2;
                }
                double num = wPFCamCanvas.CoOrdinateSys.GetHitWidth();
                if (num > 3.0)
                {
                    num = 3.0;
                }
                ShapeFinder.CloseShapeHit? class2 = ShapeFinder.GetSegmentHit(@class, MousePoint, wPFCamCanvas, null, num);
                if (class2 == null || class2.IsInnerContour)
                {
                    return connectingResult2;
                }
                CloseShapeTool closeShapeTool = class2.Contour.CloneWithSameId();
                List<IDrawObject> drawObjects = closeShapeTool.CloseShapeParam.DrawingObjects;
                int segmentIndex = class2.SegmentIndex;
                if (drawObjects is [EllipseTool selectedEllipse])
                {
                    drawObjects = [.. EllipseHelper.ConvertEllipseToLines(selectedEllipse)];
                    if (drawObjects.Count != 0)
                    {
                        drawObjects = connectingResult2.OuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                        closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
                        int foundIndex = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint, num);
                        segmentIndex = foundIndex;
                    }
                }
                else
                {
                    List<IDrawObject> otherOuterCloseShapeDrawObjects = ShapeHelper.ArrangeShapesInContinuousOrder(drawObjects, CommonEnums.EArc3PDirection.kCW, keepIds: true);
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool.CloseShapeParam.DrawingObjects.AddRange(otherOuterCloseShapeDrawObjects);
                    int cornerSegmentIndex = ShapeFinder.FindSegmentIndex(closeShapeTool, unitPoint, num);
                    segmentIndex = cornerSegmentIndex;
                    connectingResult2.OuterCloseShapeDrawObjects = otherOuterCloseShapeDrawObjects;
                }
                segmentIndex = ResolveGeneratedCornerIndex(closeShapeTool, segmentIndex, unitPoint, num);
                if (segmentIndex < 0 || segmentIndex >= drawObjects.Count)
                {
                    return connectingResult2;
                }
                IDrawObject drawObject = drawObjects[segmentIndex];
                if (drawObject.ShapeParam.IsGeneratedObject())
                {
                    ConnectingResult connectingResult3 = new()
                    {
                        IsClickedOnSPorEP = true,
                        ObjectIndex = segmentIndex,
                        OuterCloseShapeDrawObjects = drawObjects
                    };
                    connectingResult2 = connectingResult3;
                }
                else
                {
                    UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
                    UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                    bool isClickedOnSPorEP = false;
                    if (startPoint.IsConnected(unitPoint, num))
                    {
                        int previousIndex = ShapeHelper.GetPreviousIndex(segmentIndex, drawObjects.Count);
                        IDrawObject otherDrawObject = drawObjects[previousIndex];
                        if (ShapeHelper.GetEndPoint(otherDrawObject).IsConnected(startPoint, num))
                        {
                            IDrawObject thirdDrawObject = drawObjects[previousIndex].CloneDrawingObjectWithSameId();
                            IDrawObject fourthDrawObject = drawObject.CloneDrawingObjectWithSameId();
                            if (thirdDrawObject is LineTool line2 && fourthDrawObject is LineTool line3 && LineHelper.FindApparentIntersectPoint(line3, line2, requireOnFirst: true, requireOnSecond: true).IsNaN)
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                            if ((thirdDrawObject is CurveTool && fourthDrawObject is LineTool) || (fourthDrawObject is CurveTool && thirdDrawObject is LineTool))
                            {
                                connectingResult2.IsClickedOnSPorEP = false;
                                return connectingResult2;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    else if (endPoint.IsConnected(unitPoint, num))
                    {
                        int nextIndex = ShapeHelper.GetNextIndex(segmentIndex, drawObjects.Count);
                        IDrawObject drawObject5 = drawObjects[nextIndex];
                        if (ShapeHelper.GetStartPoint(drawObject5).IsConnected(endPoint, num))
                        {
                            IDrawObject drawObject6 = drawObjects[nextIndex].CloneDrawingObjectWithSameId();
                            IDrawObject drawObject7 = drawObject.CloneDrawingObjectWithSameId();
                            if (drawObject7 is LineTool line4 && drawObject6 is LineTool line5 && LineHelper.FindApparentIntersectPoint(line5, line4, requireOnFirst: true, requireOnSecond: true).IsNaN)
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
                                connectingResult2.ObjectIndex = segmentIndex;
                                return connectingResult2;
                            }
                        }
                        isClickedOnSPorEP = true;
                    }
                    ConnectingResult connectingResult4 = new()
                    {
                        IsClickedOnSPorEP = isClickedOnSPorEP,
                        ObjectIndex = segmentIndex,
                        OuterCloseShapeDrawObjects = drawObjects
                    };
                    connectingResult2 = connectingResult4;
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return connectingResult2;
        }

        private static bool IsGeneratedArc(IDrawObject drawObject)
        {
            return drawObject.ShapeParam.IsGeneratedObject() && (drawObject is CurveTool || drawObject is ArcTool);
        }

        private async Task<bool> HandleClickAsync(UnitPoint unitPoint)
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
                if (!closedShapeOuterLayer.IsPointOnOrInside(unitPoint) || cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any(closeShape => closeShape.IsPointOnOrInside(unitPoint)))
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
                                ResetSelection();
                                break;
                            }
                            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step3);
                            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer is { } connectionDataContainer &&
                                ConnectPartCommandHelper.IsConnectionOnAnotherConnectionOnCorner(wPFCamCanvas, unitPoint, connectionDataContainer))
                            {
                                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                                return true;
                            }
                            ConnectingResult connectingResult2 = FindConnectionTarget(wPFCamCanvas, unitPoint, cAMShapeTool);
                            IsCurrentConnectionOnCorner = connectingResult2.IsClickedOnSPorEP;
                            FirstSelection = connectingResult2;
                            if (!connectingResult2.IsClickedOnSPorEP)
                            {
                                ShowCornerGuide(unitPoint, LineOffset);
                            }
                            else
                            {
                                InitializeProjectionLinesV2(unitPoint, num, LineOffset, connectingResult2);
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
                                ConnectPartCommandHelper.IsConnectionOnAnotherConnectionOnCorner(wPFCamCanvas, unitPoint, connectionDataContainer))
                            {
                                break;
                            }
                            ConnectingResult secondSelection = FindConnectionTarget(wPFCamCanvas, unitPoint, cAMShapeTool);
                            if (!secondSelection.IsClickedOnSPorEP)
                            {
                                if (!firstSelection.IsClickedOnSPorEP)
                                {
                                    ConnectionData? connection = BuildEdgeConnection(start2, unitPoint, firstShape, cAMShapeTool,
                                        firstSelection.OuterCloseShapeDrawObjects, secondSelection.OuterCloseShapeDrawObjects);
                                    if (connection != null)
                                    {
                                        await ConnectEdges(firstShape, cAMShapeTool, connection, firstSelection, secondSelection).ConfigureAwait(true);
                                    }
                                }
                                else
                                {
                                    ConnectShapesForCornerToNonCorner(firstShape, cAMShapeTool, firstSelection, secondSelection, num, CornerConnectingPoint, unitPoint);
                                }
                            }
                            else
                            {
                                try
                                {
                                    await ConnectCorners(firstShape, cAMShapeTool, firstSelection, secondSelection, num).ConfigureAwait(true);
                                }
                                catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
                                {
                                    ExceptionHelper.LogError(exception);
                                }
                            }
                            if (CurrentCanvas.CurrentCommand != this)
                            {
                                return false;
                            }

                            CurrentCanvas.DoInvalidate();
                            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                            ClearGuides();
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

        public void ConnectShapesForCornerToNonCorner(CAMShapeTool camshapeTool2, CAMShapeTool camshapeTool3, ConnectingResult connectingResult2, ConnectingResult connectingResult3, double num, UnitPoint cornerConnectingPoint, UnitPoint unitPoint)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            ArgumentNullException.ThrowIfNull(camshapeTool2);
            ArgumentNullException.ThrowIfNull(camshapeTool3);
            ArgumentNullException.ThrowIfNull(connectingResult2);
            ArgumentNullException.ThrowIfNull(connectingResult3);
            List<IDrawObject>? cornerNeighbors = FindCornerNeighbors(connectingResult2, CornerConnectingPoint, num);
            if (cornerNeighbors is not [var previous, var next] ||
                MeetAtCorner(previous, next) == UnitPoint.Null ||
                GetCornerGuideEdges(previous, next) is not { } edges)
            {
                return;
            }

            (UnitPoint nextStart, UnitPoint nextEnd) = next is CurveTool
                ? (edges.Next.EndPoint, edges.Next.StartPoint)
                : (edges.Next.StartPoint, edges.Next.EndPoint);
            IReadOnlyList<LineTool>? lines = BuildCornerToEdgeLines(cornerConnectingPoint, unitPoint, LineOffset,
                nextStart, nextEnd, edges.Previous.EndPoint, edges.Previous.StartPoint,
                edges.Next.Angle, edges.Previous.Angle, cornerNeighbors, out List<IDrawObject> drawObjects7,
                connectingResult2.OuterCloseShapeDrawObjects, connectingResult3.OuterCloseShapeDrawObjects, out bool isReversed);
            if (lines is not [var lineTool, var otherLine])
            {
                return;
            }

            ConnectionData otherConnectionData = new()
            {
                ConnectionLine1 = lineTool,
                ConnectionLine2 = otherLine,
                ShapeData1 =
                {
                    CamShapeId = camshapeTool2.Id
                },
                ShapeData2 =
                {
                    CamShapeId = camshapeTool3.Id
                }
            };
            IDrawObject otherDrawObject = cornerNeighbors[0];
            IDrawObject thirdDrawObject = cornerNeighbors[1];
            if (!IsPossibleValidCornerConnectionBetween(cornerNeighbors))
            {
                return;
            }
            otherConnectionData.ShapeData1.EffectiveObject1 = otherDrawObject.CloneDrawingObjectWithSameId();
            otherConnectionData.ShapeData1.EffectiveObject2 = thirdDrawObject.CloneDrawingObjectWithSameId();
            otherConnectionData.ShapeData2.EffectiveObject1 = drawObjects7.First().CloneDrawingObjectWithSameId();
            if (!otherConnectionData.ShapeData2.EffectiveObject1.Id.Equals(drawObjects7.Last().Id, StringComparison.Ordinal))
            {
                otherConnectionData.ShapeData2.EffectiveObject2 = drawObjects7.Last().CloneDrawingObjectWithSameId();
            }
            if (otherConnectionData.ShapeData1.EffectiveObject2 == null)
            {
                Merge merge = new()
                {
                    ConnectionPoint1 = lineTool.LineParam.StartPoint,
                    ConnectionPoint2 = otherLine.LineParam.EndPoint
                };
                Merge revertConnectionType = merge;
                otherConnectionData.ShapeData1.RevertConnectionType = revertConnectionType;
            }
            if (otherConnectionData.ShapeData2.EffectiveObject2 == null)
            {
                Merge merge2 = new()
                {
                    ConnectionPoint1 = otherLine.LineParam.StartPoint,
                    ConnectionPoint2 = lineTool.LineParam.EndPoint
                };
                Merge revertConnectionType2 = merge2;
                otherConnectionData.ShapeData2.RevertConnectionType = revertConnectionType2;
            }
            List<IDrawObject> drawObjects = [.. connectingResult2.OuterCloseShapeDrawObjects];
            IDrawObject? fourthDrawObject = null;
            int index = drawObjects.FindIndex(drawObject3 => drawObject3.Id.Equals(thirdDrawObject.Id, StringComparison.Ordinal));
            int index2 = drawObjects.FindIndex(drawObject3 => drawObject3.Id.Equals(otherDrawObject.Id, StringComparison.Ordinal));
            if (index < 0 || index2 < 0)
            {
                return;
            }
            List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawObjects, index2, index);
            List<IDrawObject>? objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(drawObjects, index, index2);
            if (connectingResult2.IsGeneratedObject)
            {
                fourthDrawObject = drawObjects[connectingResult2.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && fourthDrawObject != null)
            {
                if (objectsBetweenIndexes.Any(drawObject3 => drawObject3.Id.Equals(fourthDrawObject.Id, StringComparison.Ordinal)))
                {
                    otherConnectionData.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any(drawObject3 => drawObject3.Id.Equals(fourthDrawObject.Id, StringComparison.Ordinal)))
                {
                    otherConnectionData.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            IDrawObject drawObject = drawObjects[index];
            drawObjects[index] = thirdDrawObject;
            IDrawObject otherPrevious = drawObjects[index2];
            drawObjects[index2] = otherDrawObject;
            LineTool connectionLine = lineTool;
            LineTool connectionLine2 = otherLine;
            UnitPoint start = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            UnitPoint end = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
            UnitPoint otherUnitPoint = UnitPoint.Null;
            UnitPoint point = UnitPoint.Null;
            if (FindConnectionContacts(start, end, drawObjects, connectingResult3.OuterCloseShapeDrawObjects) is (var firstContact, var secondContact))
            {
                otherUnitPoint = firstContact.Point;
                point = secondContact.Point;
            }
            drawObjects = ConnectPartCommandHelper.UpdateCloseShapeForCorner(drawObjects,
                isReversed ? otherConnectionData.ShapeData1.EffectiveObject2 ?? thirdDrawObject : otherConnectionData.ShapeData1.EffectiveObject1,
                isReversed ? otherConnectionData.ShapeData1.EffectiveObject1 : otherConnectionData.ShapeData1.EffectiveObject2,
                connectionLine, connectionLine2, 0.01, isReversed, isCorner: true, objectsBetweenIndexes, objectsBetweenIndexes2, otherUnitPoint, ref otherConnectionData);
            RecordCornerMeetingPoints(otherConnectionData.ShapeData1, otherPrevious, drawObject);
            _ = drawObjects.RemoveAll(drawObject3 => drawObjects.FirstOrDefault(drawObject4 => drawObject4 is LineTool line && line.LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject3.Id, StringComparison.Ordinal) ?? false);
            _ = drawObjects.RemoveAll(drawObject3 => drawObjects.FirstOrDefault(drawObject4 => drawObject4 is CurveTool curve && NormalizedSweep(curve.CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject3.Id, StringComparison.Ordinal) ?? false);
            List<IDrawObject> otherDrawObjects = ConnectPartCommandHelper.UpdateCloseShape(connectingResult3.OuterCloseShapeDrawObjects, otherConnectionData.ShapeData2.RequireEffectiveObject1(), otherConnectionData.ShapeData2.EffectiveObject2, connectionLine, connectionLine2, 0.01, point, includeArcs: false, ref otherConnectionData);
            if (!ConnectPartCommandHelper.IsvalidConnectionToConnection(wPFCamCanvas, camshapeTool2, camshapeTool3, connectionLine, connectionLine2))
            {
                return;
            }
            drawObjects.AddRange(otherDrawObjects);
            drawObjects.Add(connectionLine);
            drawObjects.Add(connectionLine2);
            List<CloseShapeTool> otherCloseShapes = [.. camshapeTool2.CAMShapeParam.ClosedShapeInnerObjects];
            otherCloseShapes.AddRange([.. camshapeTool3.CAMShapeParam.ClosedShapeInnerObjects]);
            List<CloseShapeTool> thirdCloseShapes = [.. camshapeTool2.CAMShapeParam.MarkingShapes];
            thirdCloseShapes.AddRange([.. camshapeTool3.CAMShapeParam.MarkingShapes]);
            List<CloseShapeTool> fourthCloseShapes = [.. camshapeTool2.CAMShapeParam.OpenShapes];
            fourthCloseShapes.AddRange([.. camshapeTool3.CAMShapeParam.OpenShapes]);
            List<IDrawObject> thirdDrawObjects = [.. camshapeTool2.CAMShapeParam.CommonCutObjects];
            thirdDrawObjects.AddRange([.. camshapeTool3.CAMShapeParam.CommonCutObjects]);
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(drawObjects);
            if (closeShapes.IsNullOrEmpty())
            {
                ClearGuides();
                return;
            }
            closeShapes.AddRange(otherCloseShapes);
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, thirdCloseShapes, fourthCloseShapes, thirdDrawObjects);
            if (cAMShapeTool == null)
            {
                ClearGuides();
                return;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = camshapeTool2.DrawingFillColor;
            connectionIndex++;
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
                otherConnectionData.ConnectionIndex = connectionIndex;
                otherConnectionData.ParticipantCamShapes.Add(camshapeTool2);
                otherConnectionData.ParticipantCamShapes.Add(camshapeTool3);
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer
                {
                    ConnectionsList = [otherConnectionData]
                };
            }
            else
            {
                otherConnectionData.ConnectionIndex = connectionIndex;
                ConnectionData connectionData = otherConnectionData;
                if (camshapeTool2.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    otherConnectionData.ParticipantCamShapes.Add(camshapeTool2);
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
                    otherConnectionData.ParticipantCamShapes.Add(camshapeTool3);
                }
                else
                {
                    ConnectionData? connectionData3 = camshapeTool3.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData3 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                    }
                }
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(otherConnectionData);
            }
            Dictionary<string, UndoRedoPartConnectionData>? dictionary = CaptureCommonCutGroups(wPFCamCanvas, camshapeTool2, camshapeTool3);
            ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, camshapeTool2, camshapeTool3);
            if (string.IsNullOrEmpty(data))
            {
                data = ApplicationExtensions.GetUniqueGroupPartFileName();
            }
            cAMShapeTool.Data = data;
            _ = new CCAImportExport().Save([cAMShapeTool], data);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool2);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, camshapeTool3);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool2);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(camshapeTool3);
            ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
            wPFCamCanvas.DataModel.DeselectedAllShapes();
            partConnectionEventArgs.IsNewPart = partConnectionEventArgs.PartData.Count == 0;
            if (camshapeTool2.Data is { } firstPartData)
            {
                partConnectionEventArgs.PartData.Add(firstPartData);
            }
            if (camshapeTool3.Data is { } secondPartData)
            {
                partConnectionEventArgs.PartData.Add(secondPartData);
            }
            _ = partConnectionEventArgs.PartData.Remove(data);
            partConnectionEventArgs.ConnectedShape = cAMShapeTool;
            partConnectionEventArgs.ConnectingLines.Clear();
            partConnectionEventArgs.ConnectingLines.Add(lineTool);
            partConnectionEventArgs.ConnectingLines.Add(otherLine);
            List<LineTool> collection = [];
            List<CAMShapeTool> realShapesToConnect =
            [
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool2, ref collection),
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, camshapeTool3, ref collection),
            ];
            partConnectionEventArgs.RealShapesToConnect = realShapesToConnect;
            partConnectionEventArgs.ConnectingLines.InsertRange(0, collection);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(camshapeTool2, camshapeTool3, cAMShapeTool, dictionary));
            ConnectPartCommandHelper.ConnectPartManuallyOnPartConnected(wPFCamCanvas, partConnectionEventArgs);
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

        private async Task ConnectCorners(CAMShapeTool firstCamShape, CAMShapeTool secondCamShape, ConnectingResult firstConnectingResult, ConnectingResult secondConnectingResult, double num)
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
            {
                return;
            }
            List<IDrawObject>? cornerNeighbors2 = FindCornerNeighbors(secondConnectingResult, MousePoint, num);
            if (cornerNeighbors2 is not [var secondPrevious, var secondNext])
            {
                return;
            }
            UnitPoint otherUnitPoint = MeetAtCorner(secondPrevious, secondNext);
            if (otherUnitPoint == UnitPoint.Null)
            {
                return;
            }

            List<IDrawObject>? cornerNeighbors = FindCornerNeighbors(firstConnectingResult, CornerConnectingPoint, num);
            if (cornerNeighbors is not [var previous, var next])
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
            IReadOnlyList<LineTool>? lines = GetConnectingLinesFromPointsV3(unitPoint, otherUnitPoint, LineOffset,
                nextStart, nextEnd, edges.Previous.EndPoint, edges.Previous.StartPoint,
                edges.Next.Angle, edges.Previous.Angle, cornerNeighbors, cornerNeighbors2, firstConnectingResult.OuterCloseShapeDrawObjects,
                secondConnectingResult.OuterCloseShapeDrawObjects, out bool isReversed);
            if (lines is not [var lineTool, var second])
            {
                return;
            }
            if (!await ConfirmConnection(wPFCamCanvas, lineTool, second, firstCamShape, secondCamShape).ConfigureAwait(true))
            {
                return;
            }

            IDrawObject otherDrawObject = cornerNeighbors[0];
            IDrawObject thirdDrawObject = cornerNeighbors[1];
            if (!IsPossibleValidCornerConnectionBetween(cornerNeighbors))
            {
                return;
            }
            IDrawObject fourthDrawObject = cornerNeighbors2[0];
            IDrawObject drawObject2 = cornerNeighbors2[1];
            if (!IsPossibleValidCornerConnectionBetween(cornerNeighbors2))
            {
                return;
            }
            ConnectionData otherConnectionData = new()
            {
                ConnectionLine1 = lineTool,
                ConnectionLine2 = second
            };
            otherConnectionData.ShapeData1.CamShapeId = firstCamShape.UniqueID;
            otherConnectionData.ShapeData1.EffectiveObject1 = otherDrawObject.CloneDrawingObjectWithSameId();
            otherConnectionData.ShapeData1.EffectiveObject2 = thirdDrawObject.CloneDrawingObjectWithSameId();
            otherConnectionData.ShapeData2.CamShapeId = secondCamShape.UniqueID;
            otherConnectionData.ShapeData2.EffectiveObject1 = fourthDrawObject.CloneDrawingObjectWithSameId();
            otherConnectionData.ShapeData2.EffectiveObject2 = drawObject2.CloneDrawingObjectWithSameId();
            List<IDrawObject> drawObjects = [.. firstConnectingResult.OuterCloseShapeDrawObjects];
            List<IDrawObject> otherDrawObjects = [.. secondConnectingResult.OuterCloseShapeDrawObjects];
            IDrawObject? drawObject3 = null;
            int index = drawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(thirdDrawObject.Id, StringComparison.Ordinal));
            int index2 = drawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(otherDrawObject.Id, StringComparison.Ordinal));
            if (index < 0 || index2 < 0)
            {
                return;
            }
            List<IDrawObject>? objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(drawObjects, index2, index);
            List<IDrawObject>? objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(drawObjects, index, index2);
            if (firstConnectingResult.IsGeneratedObject)
            {
                drawObject3 = drawObjects[firstConnectingResult.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && drawObject3 != null)
            {
                if (objectsBetweenIndexes.Any(drawObject5 => drawObject5.Id.Equals(drawObject3.Id, StringComparison.Ordinal)))
                {
                    otherConnectionData.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any(drawObject5 => drawObject5.Id.Equals(drawObject3.Id, StringComparison.Ordinal)))
                {
                    otherConnectionData.ShapeData1.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            IDrawObject drawObject = drawObjects[index];
            drawObjects[index] = thirdDrawObject;
            IDrawObject otherPrevious = drawObjects[index2];
            drawObjects[index2] = otherDrawObject;
            LineTool connectionLine = otherConnectionData.ConnectionLine1;
            LineTool connectionLine2 = otherConnectionData.ConnectionLine2;
            UnitPoint start = LineHelper.LineMidpoint(connectionLine.LineParam.StartPoint, connectionLine2.LineParam.EndPoint);
            UnitPoint end = LineHelper.LineMidpoint(connectionLine2.LineParam.StartPoint, connectionLine.LineParam.EndPoint);
            UnitPoint thirdUnitPoint = UnitPoint.Null;
            UnitPoint fourthUnitPoint = UnitPoint.Null;
            if (FindConnectionContacts(start, end, drawObjects, otherDrawObjects) is (var firstContact, var secondContact))
            {
                thirdUnitPoint = firstContact.Point;
                fourthUnitPoint = secondContact.Point;
            }
            drawObjects = ConnectPartCommandHelper.UpdateCloseShapeForCorner(drawObjects,
                isReversed ? otherConnectionData.ShapeData1.EffectiveObject2 : otherConnectionData.ShapeData1.EffectiveObject1,
                isReversed ? otherConnectionData.ShapeData1.EffectiveObject1 : otherConnectionData.ShapeData1.EffectiveObject2,
                connectionLine, connectionLine2, 0.01, isReversed, isCorner: true, objectsBetweenIndexes, objectsBetweenIndexes2, thirdUnitPoint, ref otherConnectionData);
            RecordCornerMeetingPoints(otherConnectionData.ShapeData1, otherPrevious, drawObject);
            _ = drawObjects.RemoveAll(drawObject5 => drawObjects.FirstOrDefault(drawObject6 => drawObject6 is LineTool line && line.LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id, StringComparison.Ordinal) ?? false);
            _ = drawObjects.RemoveAll(drawObject5 => drawObjects.FirstOrDefault(drawObject6 => drawObject6 is CurveTool curve && NormalizedSweep(curve.CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id, StringComparison.Ordinal) ?? false);
            IDrawObject? drawObject4 = null;
            int index3 = otherDrawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(drawObject2.Id, StringComparison.Ordinal));
            int index4 = otherDrawObjects.FindIndex(drawObject5 => drawObject5.Id.Equals(fourthDrawObject.Id, StringComparison.Ordinal));
            if (index3 < 0 || index4 < 0)
            {
                return;
            }
            objectsBetweenIndexes = ShapeHelper.GetObjectsBetweenIndexes(otherDrawObjects, index4, index3);
            objectsBetweenIndexes2 = ShapeHelper.GetObjectsBetweenIndexes(otherDrawObjects, index3, index4);
            if (secondConnectingResult.IsGeneratedObject)
            {
                drawObject4 = otherDrawObjects[secondConnectingResult.ObjectIndex];
            }
            if (objectsBetweenIndexes != null && objectsBetweenIndexes2 != null && drawObject4 != null)
            {
                if (objectsBetweenIndexes.Any(drawObject5 => drawObject5.Id.Equals(drawObject4.Id, StringComparison.Ordinal)))
                {
                    otherConnectionData.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes.CloneWithSameId());
                }
                if (objectsBetweenIndexes2.Any(drawObject5 => drawObject5.Id.Equals(drawObject4.Id, StringComparison.Ordinal)))
                {
                    otherConnectionData.ShapeData2.RequireRemovedObjects().AddRange(objectsBetweenIndexes2.CloneWithSameId());
                }
            }
            IDrawObject otherNext = otherDrawObjects[index3];
            otherDrawObjects[index3] = drawObject2;
            IDrawObject thirdPrevious = otherDrawObjects[index4];
            otherDrawObjects[index4] = fourthDrawObject;
            otherDrawObjects = ConnectPartCommandHelper.UpdateCloseShapeForCorner(otherDrawObjects,
                isReversed ? otherConnectionData.ShapeData2.RequireEffectiveObject1() : otherConnectionData.ShapeData2.RequireEffectiveObject2(),
                isReversed ? otherConnectionData.ShapeData2.EffectiveObject2 : otherConnectionData.ShapeData2.EffectiveObject1,
                connectionLine, connectionLine2, 0.01, !isReversed, isCorner: false, objectsBetweenIndexes, objectsBetweenIndexes2, fourthUnitPoint, ref otherConnectionData);
            RecordCornerMeetingPoints(otherConnectionData.ShapeData2, thirdPrevious, otherNext);
            _ = otherDrawObjects.RemoveAll(drawObject5 => otherDrawObjects.FirstOrDefault(drawObject6 => drawObject6 is LineTool line && line.LineParam.Length.EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id, StringComparison.Ordinal) ?? false);
            _ = otherDrawObjects.RemoveAll(drawObject5 => otherDrawObjects.FirstOrDefault(drawObject6 => drawObject6 is CurveTool curve && NormalizedSweep(curve.CurveParam.SweepAngle).EqualsInPrecision4(0.0))?.Id.Equals(drawObject5.Id, StringComparison.Ordinal) ?? false);
            drawObjects.AddRange(otherDrawObjects);
            drawObjects.Add(lineTool);
            drawObjects.Add(second);
            List<CloseShapeTool> otherCloseShapes = [.. firstCamShape.CAMShapeParam.ClosedShapeInnerObjects];
            otherCloseShapes.AddRange([.. secondCamShape.CAMShapeParam.ClosedShapeInnerObjects]);
            List<CloseShapeTool> thirdCloseShapes = [.. firstCamShape.CAMShapeParam.MarkingShapes];
            thirdCloseShapes.AddRange([.. secondCamShape.CAMShapeParam.MarkingShapes]);
            List<CloseShapeTool> fourthCloseShapes = [.. firstCamShape.CAMShapeParam.OpenShapes];
            fourthCloseShapes.AddRange([.. secondCamShape.CAMShapeParam.OpenShapes]);
            List<IDrawObject> thirdDrawObjects = [.. firstCamShape.CAMShapeParam.CommonCutObjects];
            thirdDrawObjects.AddRange([.. secondCamShape.CAMShapeParam.CommonCutObjects]);
            List<CloseShapeTool> closeShapes = ConnectPartCommandHelper.GetCloseShapes(drawObjects);
            if (closeShapes.IsNullOrEmpty())
            {
                ClearGuides();
                return;
            }
            closeShapes.AddRange(otherCloseShapes);
            CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShapes, thirdCloseShapes, fourthCloseShapes, thirdDrawObjects);
            if (cAMShapeTool == null)
            {
                ClearGuides();
                return;
            }
            cAMShapeTool.UniqueID = IDrawObject.GenerateNewID("UID");
            cAMShapeTool.DrawingFillColor = firstCamShape.DrawingFillColor;
            connectionIndex++;
            if (!firstCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. firstCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
            }
            if (!secondCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer([.. secondCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
                else
                {
                    cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.AddRange([.. secondCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList]);
                }
            }
            if (cAMShapeTool.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                otherConnectionData.ConnectionIndex = connectionIndex;
                otherConnectionData.ParticipantCamShapes.Add(firstCamShape);
                otherConnectionData.ParticipantCamShapes.Add(secondCamShape);
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer = new ConnectionDataContainer
                {
                    ConnectionsList = [otherConnectionData]
                };
            }
            else
            {
                otherConnectionData.ConnectionIndex = connectionIndex;
                ConnectionData connectionData = otherConnectionData;
                if (firstCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    otherConnectionData.ParticipantCamShapes.Add(firstCamShape);
                }
                else
                {
                    ConnectionData? connectionData2 = firstCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData2 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData2.ParticipantCamShapes);
                    }
                }
                if (secondCamShape.CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    otherConnectionData.ParticipantCamShapes.Add(secondCamShape);
                }
                else
                {
                    ConnectionData? connectionData3 = secondCamShape.CAMShapeParam.ConnectionDataContainer.ConnectionsList.LastOrDefault();
                    if (connectionData3 != null)
                    {
                        connectionData.ParticipantCamShapes.AddRange(connectionData3.ParticipantCamShapes);
                    }
                }
                cAMShapeTool.CAMShapeParam.ConnectionDataContainer.ConnectionsList.Add(otherConnectionData);
            }
            Dictionary<string, UndoRedoPartConnectionData>? dictionary = CaptureCommonCutGroups(wPFCamCanvas, firstCamShape, secondCamShape);
            ConnectPartCommandHelper.UpdateCommonCutGroupId(wPFCamCanvas, cAMShapeTool, firstCamShape, secondCamShape);
            if (string.IsNullOrEmpty(data))
            {
                data = ApplicationExtensions.GetUniqueGroupPartFileName();
            }
            cAMShapeTool.Data = data;
            _ = new CCAImportExport().Save([cAMShapeTool], data);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, firstCamShape);
            ConnectPartCommandHelper.DeleteFromCanvas(CurrentCanvas, secondCamShape);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(firstCamShape);
            wPFCamCanvas.ToolPath.DeleteAllLeadsOfCamShape(secondCamShape);
            ConnectPartCommandHelper.AddToCanavs(CurrentCanvas, cAMShapeTool);
            wPFCamCanvas.DataModel.DeselectedAllShapes();
            partConnectionEventArgs.IsNewPart = partConnectionEventArgs.PartData.Count == 0;
            if (firstCamShape.Data is { } firstPartData)
            {
                partConnectionEventArgs.PartData.Add(firstPartData);
            }
            if (secondCamShape.Data is { } secondPartData)
            {
                partConnectionEventArgs.PartData.Add(secondPartData);
            }
            _ = partConnectionEventArgs.PartData.Remove(data);
            partConnectionEventArgs.ConnectedShape = cAMShapeTool;
            partConnectionEventArgs.ConnectingLines.Clear();
            partConnectionEventArgs.ConnectingLines.Add(lineTool);
            partConnectionEventArgs.ConnectingLines.Add(second);
            List<LineTool> collection = [];
            List<CAMShapeTool> realShapesToConnect =
            [
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, firstCamShape, ref collection),
                .. ConnectPartCommandHelper.GetRealParts(CurrentCanvas, secondCamShape, ref collection),
            ];
            partConnectionEventArgs.RealShapesToConnect = realShapesToConnect;
            partConnectionEventArgs.ConnectingLines.InsertRange(0, collection);
            CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoPartConnection(firstCamShape, secondCamShape, cAMShapeTool, dictionary));
            ConnectPartCommandHelper.ConnectPartManuallyOnPartConnected(wPFCamCanvas, partConnectionEventArgs);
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

        public static bool IsPossibleValidCornerConnectionBetween(IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count < 2)
            {
                return false;
            }

            IDrawObject first = drawObjects[0];
            IDrawObject second = drawObjects[^1];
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

        private void ClearGuides()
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
                    UnitPoint nearest = points.MinBy(point => PointHelper.Distance(target.XWhole, target.YWhole, point.XWhole, point.YWhole, isRounded: true));
                    contacts.Add(new ConnectionContact(edge, nearest));
                }
            }
            return contacts.MinBy(contact => PointHelper.Distance(target.XWhole, target.YWhole, contact.Point.XWhole, contact.Point.YWhole, isRounded: true));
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
                    UnitPoint nearest = points.MinBy(point => PointHelper.Distance(origin.XWhole, origin.YWhole, point.XWhole, point.YWhole, isRounded: false));
                    contacts.Add(new ConnectionContact(edge, nearest));
                }
            }
            return contacts.MinBy(contact => PointHelper.Distance(origin.XWhole, origin.YWhole, contact.Point.XWhole, contact.Point.YWhole, isRounded: true));
        }

        private static Dictionary<string, UndoRedoPartConnectionData>? CaptureCommonCutGroups(CamCanvas canvas, CAMShapeTool first, CAMShapeTool second)
        {
            Dictionary<string, UndoRedoPartConnectionData> snapshot = [];
            CaptureCommonCutGroup(canvas, first, snapshot);
            CaptureCommonCutGroup(canvas, second, snapshot);
            return snapshot.Count > 0 ? snapshot : null;
        }

        private static void CaptureCommonCutGroup(CamCanvas camCanvas, CAMShapeTool camShape, Dictionary<string, UndoRedoPartConnectionData> snapshot)
        {
            if (camShape.CommoncutGroupId == CommonConstants.DefaultCommonCutGroupId)
            {
                return;
            }
            IEnumerable<CAMShapeTool> enumerable = from cAMShapeTool in camCanvas.DataModel.ActiveDrawingObjects.OfType<CAMShapeTool>()
                                                   where cAMShapeTool.CommoncutGroupId == camShape.CommoncutGroupId
                                                   select cAMShapeTool;
            foreach (CAMShapeTool item in enumerable)
            {
                snapshot[item.UniqueID] = new UndoRedoPartConnectionData
                {
                    Camshape = item,
                    CommonCutGroupId = item.CommoncutGroupId
                };
            }
        }

        private static List<UnitPoint> GetIntersectingPoint(IDrawObject drawObject, LineParameter lineParam)
        {
            List<UnitPoint> points = [];
            ArgumentNullException.ThrowIfNull(drawObject);
            ArgumentNullException.ThrowIfNull(lineParam);
            LightLineParameter lightLineParameter = new(lineParam);
            switch (drawObject)
            {
                case { ObjectType: CommonEnums.EShape.Line, ShapeParam: LineParameter lineParameter }:
                    {
                        UnitPoint apparentIntersectPoint = LineHelper.FindApparentIntersectPoint(lineParameter.StartPoint, lineParameter.EndPoint, lineParam.StartPoint, lineParam.EndPoint, requireOnFirst: false, requireOnSecond: true);
                        if (!(apparentIntersectPoint == UnitPoint.Empty))
                        {
                            points.Add(apparentIntersectPoint);
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Circle, ShapeParam: CircleParameter circleParameter }:
                    {
                        double intersectionX = 0.0;
                        double intersectionY = 0.0;
                        double secondX = 0.0;
                        double secondY = 0.0;
                        int hitCount = CircleHelper.CircleLineIntersects(circleParameter.CenterPoint.XWhole, circleParameter.CenterPoint.YWhole, circleParameter.Radius, lightLineParameter.X1, lightLineParameter.Y1, lightLineParameter.X2, lightLineParameter.Y2, ref intersectionX, ref intersectionY, ref secondX, ref secondY);
                        if (hitCount > 0)
                        {
                            points.Add(new UnitPoint(intersectionX, intersectionY));
                            points.Add(new UnitPoint(secondX, secondY));
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Arc, ShapeParam: ArcParameter arc }:
                    AddCurveIntersections(arc.GetLightCurveParameter(), lineParam, lightLineParameter, points);
                    break;
                case { ObjectType: CommonEnums.EShape.Curve, ShapeParam: CurveParameter curve }:
                    LightCurveParameter shape = new(curve.CenterPoint.XWhole, curve.CenterPoint.YWhole, curve.Radius,
                        curve.StartPoint.XWhole, curve.StartPoint.YWhole, curve.EndPoint.XWhole, curve.EndPoint.YWhole,
                        curve.StartAngle, curve.EndAngle, curve.Direction);
                    AddCurveIntersections(shape, lineParam, lightLineParameter, points);
                    break;
                case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                    {
                        EllipseTool ellipseTool = ellipse;
                        List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(ellipseTool, LineTool.GetLine(lineParam), onEllipseOnly: true, onShapeOnly: true);
                        if (intersectionPoint.Count > 0)
                        {
                            UnitPoint item = intersectionPoint.OrderBy(unitPoint => PointHelper.Distance(lineParam.StartPoint, unitPoint)).First();
                            points.Add(item);
                        }
                        break;
                    }
                case PolyLineTool polyLine when polyLine.ObjectType == CommonEnums.EShape.PolyLine:
                    {
                        PolyLineTool polyLineTool = polyLine;
                        List<UnitPoint> unitPoints = polyLineTool.PolyLineParam.PolylinePoints;
                        for (int index = 0; index + 1 < unitPoints.Count; index++)
                        {
                            UnitPoint point = UnitPoint.Empty;
                            _ = LineHelper.LinesIntersect(unitPoints[index], unitPoints[index + 1], lineParam.StartPoint, lineParam.EndPoint, ref point, requireOnFirst: false, requireOnSecond: true);
                            if (!point.IsEmpty)
                            {
                                points.Add(point);
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
            return points;
        }

        private static void AddCurveIntersections(LightCurveParameter curve, LineParameter lineParam,
            LightLineParameter lineDirection, List<UnitPoint> points)
        {
            UnitPoint first = UnitPoint.Empty;
            UnitPoint second = UnitPoint.Empty;
            double angle = LineHelper.LineAngleR(lineDirection.X1, lineDirection.Y1, lineDirection.X2, lineDirection.Y2, 0.0);
            double length = lineParam.Length;
            UnitPoint ahead = HitUtil.LineEndpointFloating(lineParam.StartPoint, angle, length, roundToWhole: false);
            UnitPoint behind = HitUtil.LineEndpointFloating(lineParam.StartPoint, angle + Math.PI, length, roundToWhole: false);
            LightLineParameter line = new(ahead.XWhole, ahead.YWhole, behind.XWhole, behind.YWhole);
            if (ShapeIntersectionHelper.CurveLineIntersectionExtended(curve, line, CommonConstants.IntersectionTestTolerance,
                ref first, ref second) > 0)
            {
                points.Add(first);
                points.Add(second);
            }
        }

        private static double NormalizedSweep(double sweepAngle)
        {
            return sweepAngle.RoundToSmallPrecision() % 360.0;
        }
    }
}
