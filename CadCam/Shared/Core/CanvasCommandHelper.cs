using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Nesting;
using SteelsFab.CadCam.CAM.Sheets;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal class CanvasCommandHelper(CommonCanvas commonCanvas)
    {
        private readonly object moveLock = new();

        public class PreparedData
        {
            public CloseShapeTool? SideShape { get; set; }

            public CloseShapeTool? SideBevelShape { get; set; }

            public bool CheckBothSideShapes { get; set; }

            public bool ShapeHasBottomBevel { get; set; }
        }

        public class PreparedDataShape
        {
            private readonly List<PreparedData>? inner;

            public required PreparedData Outer { get; set; }

            public List<PreparedData> Inner
            {
                get => inner ?? throw new UnreachableException("Inner has no value.");
                init => inner = value;
            }
        }

        public MovingCamShapeData ManualNestingMovingCamShapeData { get; set; } = new();

        public CopyArrayCommandData? CopyArrayMouseMoveCommandData { get; set; }
        private List<CompositeDimensionTool> compositeDimensions = [];
        private List<CompositeDimensionTool> compositeDimensionTools = [];
        private List<CAMShapeTool> otherCamShapes = [];

        public List<CAMShapeTool> ShadowCopyOfCAMShapes = [];

        private List<CAMShapeTool> secondCamShapes = [];

        private UnitPoint point = UnitPoint.Empty;

        private UnitPoint lastPoint = UnitPoint.Empty;

        public CommonCanvas Canvas { get; set; } = commonCanvas;
        private static bool isMoveStarted;

        private static List<PreparedDataShape>? preparedDataShapes;

        private static Dictionary<CloseShapeTool, PreparedDataShape>? lookup;

        public List<IDrawObject> LstOriginals { get; private set; } = [];

        public List<IDrawObject> LstCopy { get; private set; } = [];

        public List<CAMShapeTool> OriginalCAMShapes { get; private set; } = [];

        public List<CAMShapeTool> CopyOfCAMShapes => otherCamShapes;

        public IPartInfo? LastPartInfo { get; private set; }

        public UnitPoint OriginPoint
        {
            get => point; set => point = value;
        }

        public UnitPoint LastPoint => lastPoint;

        public void Reset()
        {
            if (Canvas is CamCanvas)
            {
                OriginalCAMShapes = [];
                otherCamShapes = [];
                ShadowCopyOfCAMShapes = [];
                secondCamShapes = [];
            }
            LstOriginals = [];
            compositeDimensions = [];
            LstCopy = [];
            compositeDimensionTools = [];
            point = new UnitPoint(0.0, 0.0);
            lastPoint = new UnitPoint(0.0, 0.0);
            ManualNestingMovingCamShapeData = new MovingCamShapeData();
            ResetManualNesting();
        }

        public bool HandleMouseMoveForManualNestingExtended(ref UnitPoint mousePoint)
        {
            CAMShapeTool? currentShape = ManualNesting.CurrentShape;
            CAMShapeTool? currentShapeShadow = ManualNesting.CurrentShapeShadow;
            CloseShapeTool? currentShapeOffsetted = ManualNesting.CurrentShapeOffsetted;
            List<CAMShapeTool>? sheetShapes = ManualNesting.SheetShapes;
            if (currentShape == null || currentShapeShadow == null || currentShapeOffsetted == null || sheetShapes == null)
            {
                return false;
            }
            double num;
            double lastY;
            if (ManualNesting.ShapeLastPosition.IsEmpty)
            {
                num = 0.0;
                lastY = 0.0;
                ManualNesting.ShapeLastPosition = new UnitPoint(num, lastY);
            }
            else
            {
                num = ManualNesting.ShapeLastPosition.XWhole;
                lastY = ManualNesting.ShapeLastPosition.YWhole;
            }
            double xWhole = mousePoint.XWhole;
            double yWhole = mousePoint.YWhole;
            RectangleLight rectangleLight = RectangleLight.New(currentShapeShadow.CurrentLocation);
            RectangleLight sheetRectangle = ManualNesting.SheetRectangle;
            double unitPointX = xWhole < sheetRectangle.Left
                ? sheetRectangle.Left - rectangleLight.Left
                : (!(xWhole > sheetRectangle.Right)) ? (xWhole - num) : (sheetRectangle.Right - rectangleLight.Right);
            double otherYWhole = yWhole < sheetRectangle.Top
                ? sheetRectangle.Top - rectangleLight.Top
                : (!(yWhole > sheetRectangle.Bottom)) ? (yWhole - lastY) : (sheetRectangle.Bottom - rectangleLight.Bottom);
            UnitPoint unitPoint = new(unitPointX, otherYWhole);
            if (unitPoint.IsZero)
            {
                return false;
            }
            rectangleLight.Offset(unitPointX, otherYWhole);
            currentShapeShadow.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint);
            currentShapeOffsetted.Move(currentShapeShadow.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(currentShapeOffsetted.BoundingBox));
            rectangleLight = RectangleLight.New(currentShapeShadow.BoundingBox);
            UnitPoint offSet = default;
            if (rectangleLight.Left.LessThanInPrecision(sheetRectangle.Left, 3) || rectangleLight.Right.GreaterThanInPrecision(sheetRectangle.Right, 3))
            {
                offSet = new UnitPoint(0.0 - unitPoint.XWhole, 0.0);
                unitPoint.XWhole = 0.0;
            }
            if (rectangleLight.Top.LessThanInPrecision(sheetRectangle.Top, 3) || rectangleLight.Bottom.GreaterThanInPrecision(sheetRectangle.Bottom, 4))
            {
                offSet = new UnitPoint(offSet.XWhole, 0.0 - unitPoint.YWhole);
                unitPoint.YWhole = 0.0;
            }
            currentShapeOffsetted.Move(offSet);
            currentShapeShadow.CAMShapeParam.RequireClosedShapeOuterLayer().Move(offSet);
            if (unitPoint == new UnitPoint(0.0, 0.0))
            {
                return false;
            }
            ManualNestingMovingCamShapeData.ShadowOffset += unitPoint;
            rectangleLight = RectangleLight.New(currentShapeShadow.BoundingBox);
            currentShapeOffsetted.UpdateMeasurementsAndLocation();
            if (!ContoursCollideWithParts(currentShape.CAMShapeParam.RequireClosedShapeOuterLayer(), currentShapeOffsetted, sheetShapes, rectangleLight, sheetRectangle))
            {
                UnitPoint otherOffSet = new(currentShapeShadow.CurrentLocation.Left - currentShape.CurrentLocation.Left, currentShapeShadow.CurrentLocation.Top - currentShape.CurrentLocation.Top);
                currentShape.CAMShapeParam.RequireClosedShapeOuterLayer().Move(otherOffSet);
                ManualNestingMovingCamShapeData.Offset += otherOffSet;
            }
            else
            {
                SnapShadowToShape(currentShape, sheetShapes, sheetRectangle);
            }
            ManualNesting.ShapeLastPosition = new UnitPoint(num + unitPoint.XWhole, lastY + unitPoint.YWhole);
            Canvas.DoInvalidate();
            return true;
        }

        public bool HandleMouseUpForManualNestingExtended()
        {
            CAMShapeTool? currentShape = ManualNesting.CurrentShape;
            CAMShapeTool? currentShapeShadow = ManualNesting.CurrentShapeShadow;
            CloseShapeTool? currentShapeOffsetted = ManualNesting.CurrentShapeOffsetted;
            List<CAMShapeTool>? sheetShapes = ManualNesting.SheetShapes;
            if (currentShape == null || currentShapeShadow == null || currentShapeOffsetted == null || sheetShapes == null)
            {
                return false;
            }
            bool result = false;
            currentShapeOffsetted.UpdateMeasurementsAndLocation();
            currentShape.UpdateMeasurementsAndLocation();
            RectangleF boundingBox = currentShape.BoundingBox;
            if (!ContoursCollideWithParts(currentShape.CAMShapeParam.RequireClosedShapeOuterLayer(), currentShape.CAMShapeParam.RequireClosedShapeOuterLayer(), sheetShapes, RectangleLight.New(boundingBox), ManualNesting.SheetRectangle))
            {
                MoveExceptOuter(currentShape, ManualNestingMovingCamShapeData.Offset);
                currentShape.UpdateMeasurementsAndLocation();
                MoveExceptOuter(currentShapeShadow, ManualNestingMovingCamShapeData.ShadowOffset);
                currentShapeShadow.UpdateMeasurementsAndLocation();
                result = true;
                Canvas.DataModel.DeleteObject(currentShapeShadow);
                IDrawObject drawObject = currentShape.Clone();
                drawObject.Id = currentShape.Id;
                Canvas.DataModel.DeleteObject(currentShape);
                Canvas.DataModel.AddObject(Canvas.DataModel.ActiveLayer, drawObject);
                CAMShapeTool? cAMShapeTool = (CAMShapeTool?)Canvas.DataModel.DrawingObjects.FirstOrDefault(otherDrawObject => otherDrawObject.Id == currentShape.Id);
                if (cAMShapeTool != null)
                {
                    cAMShapeTool.IsSelected = false;
                    cAMShapeTool.UpdateMeasurements();
                    List<CAMShapeTool> list = [.. sheetShapes.Where(camShape => camShape.Id != currentShape.Id)];
                    for (int num = 0; num < list.Count; num++)
                    {
                        CAMShapeTool camShapeTool = list[num];
                        int holeIndex = camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.FindIndex(hole => hole.IsPointInside(cAMShapeTool.CenterOfGravityPoint));
                        if (holeIndex >= 0)
                        {
                            cAMShapeTool.ShapeIndex = num;
                            cAMShapeTool.HoleIndex = holeIndex;
                            break;
                        }
                    }
                    cAMShapeTool.UpdateMeasurementsAndLocation();
                }
                ManualNesting.ShapeLastPosition = UnitPoint.Empty;
                ResetManualNesting();
            }
            Canvas.DoInvalidate();
            return result;
        }

        private void ResetManualNesting()
        {
            ManualNestingMovingCamShapeData.Reset();
            ClearPreparedShapes();
        }

        public void ResetMoveOffsetData()
        {
            ManualNestingMovingCamShapeData.CommitOffset();
            ClearPreparedShapes();
        }

        public static void MoveExceptOuter(CAMShapeTool camShapeTool, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            camShapeTool.DrawingOffset += unitPoint;
            camShapeTool.CAMShapeParam.ClosedShapeInnerObjects.ForEach(contour =>
            {
                contour.Move(unitPoint);
            });
            camShapeTool.CAMShapeParam.MarkingShapes.ForEach(otherContour =>
            {
                otherContour.Move(unitPoint);
            });
            camShapeTool.CAMShapeParam.OpenShapes.ForEach(secondContour =>
            {
                secondContour.Move(unitPoint);
            });
            camShapeTool.CAMShapeParam.CommonCutObjects.ForEach(drawObject =>
            {
                drawObject.Move(unitPoint);
            });
            camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape?.Move(unitPoint);
            foreach (CloseShapeTool closedShapeInnerObject in camShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
            {
                closedShapeInnerObject.TopBevelCloseShape?.Move(unitPoint);
                closedShapeInnerObject.BottomBevelCloseShape?.Move(unitPoint);
            }
        }

        public bool HandleMouseMoveForMoveQuick(UnitPoint unitPoint)
        {
            if (LstCopy.Count == 0)
            {
                return false;
            }
            lastPoint = unitPoint;
            return true;
        }

        public bool HandleMouseMoveCAMShapeForMoveExtended(double offsetBy, ref UnitPoint targetPoint)
        {
            lock (moveLock)
            {
                if (otherCamShapes.Count == 0)
                {
                    return false;
                }
                otherCamShapes.ForEach(camShape =>
                {
                    if (camShape.OffsettedPart == null)
                    {
                        camShape.OffsettedPart = camShape.OffsetPart(offsetBy);
                        camShape.OffsettedPart ??= ShapeHelper.OffsetCloseShapeForMovingPartOnly(offsetBy, camShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                    }
                    CloseShapeTool offsettedPart = camShape.OffsettedPart ?? throw new InvalidOperationException("The CAM shape offset could not be created.");
                    BevelOffset.OffsetBevelCloseShape(offsettedPart, BevelCuttingType.Bottom, offsetBy, isInsideOffset: false);
                    UnitPoint otherUnitPoint = camShape.CenterOfGravityPoint - offsettedPart.CenterOfGravityPoint;
                    offsettedPart.Move(otherUnitPoint);
                    MoveBevelContour(offsettedPart, BevelCuttingType.Bottom, otherUnitPoint);
                    camShape.UpdateMeasurementsAndLocation();
                    offsettedPart.UpdateMeasurementsAndLocation();
                });
                ShadowCopyOfCAMShapes.ForEach(otherCamShape =>
                {
                    if (otherCamShape.OffsettedPart == null)
                    {
                        otherCamShape.OffsettedPart = otherCamShape.OffsetPart(offsetBy);
                        otherCamShape.OffsettedPart ??= ShapeHelper.OffsetCloseShapeForMovingPartOnly(offsetBy, otherCamShape.CAMShapeParam.RequireClosedShapeOuterLayer());
                    }
                    CloseShapeTool offsettedPart = otherCamShape.OffsettedPart ?? throw new InvalidOperationException("The CAM shape offset could not be created.");
                    BevelOffset.OffsetBevelCloseShape(offsettedPart, BevelCuttingType.Bottom, offsetBy, isInsideOffset: false);
                    UnitPoint thirdUnitPoint = otherCamShape.CenterOfGravityPoint - offsettedPart.CenterOfGravityPoint;
                    offsettedPart.Move(thirdUnitPoint);
                    MoveBevelContour(offsettedPart, BevelCuttingType.Bottom, thirdUnitPoint);
                    otherCamShape.UpdateMeasurementsAndLocation();
                    offsettedPart.UpdateMeasurementsAndLocation();
                });
                CamCanvas sheetRectange = (CamCanvas)Canvas;
                RectangleLight rectangleLight = SetSheetRectange(sheetRectange);
                double xWhole = targetPoint.XWhole;
                double yWhole = targetPoint.YWhole;
                double left = rectangleLight.Left;
                double right = rectangleLight.Right;
                RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(ShadowCopyOfCAMShapes);
                double clampedX = targetPoint.X < left
                    ? left - boundingRectangleLightCachedIncludingBevel.Left
                    : (!(xWhole > right)) ? (xWhole - lastPoint.X) : (right - boundingRectangleLightCachedIncludingBevel.Right);
                double top = rectangleLight.Top;
                double bottom = rectangleLight.Bottom;
                double clampedY = yWhole < top
                    ? top - boundingRectangleLightCachedIncludingBevel.Top
                    : (!(yWhole > bottom)) ? (yWhole - lastPoint.Y) : (bottom - boundingRectangleLightCachedIncludingBevel.Bottom);
                UnitPoint unitPoint = new(clampedX, clampedY);
                if (unitPoint.IsZero)
                {
                    return false;
                }
                boundingRectangleLightCachedIncludingBevel.Offset(unitPoint.XWhole, unitPoint.YWhole);
                MoveParts(ref ShadowCopyOfCAMShapes, unitPoint);
                ManualNestingMovingCamShapeData.ShadowOffset += unitPoint;
                lastPoint.XWhole += unitPoint.XWhole;
                lastPoint.YWhole += unitPoint.YWhole;
                boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(ShadowCopyOfCAMShapes);
                if (boundingRectangleLightCachedIncludingBevel.Left.RoundToThreePrecision() < rectangleLight.Left.RoundToThreePrecision() || boundingRectangleLightCachedIncludingBevel.Right.RoundToThreePrecision() > rectangleLight.Right.RoundToThreePrecision())
                {
                    UnitPoint fourthUnitPoint = new(0.0 - unitPoint.XWhole, 0.0);
                    MoveParts(ref ShadowCopyOfCAMShapes, fourthUnitPoint);
                    ManualNestingMovingCamShapeData.ShadowOffset += fourthUnitPoint;
                    lastPoint.XWhole += fourthUnitPoint.XWhole;
                    lastPoint.YWhole += fourthUnitPoint.YWhole;
                    unitPoint.XWhole = 0.0;
                }
                if (boundingRectangleLightCachedIncludingBevel.Top.RoundToThreePrecision() < rectangleLight.Top.RoundToThreePrecision() || boundingRectangleLightCachedIncludingBevel.Bottom.RoundToThreePrecision() > rectangleLight.Bottom.RoundToThreePrecision())
                {
                    UnitPoint verticalCorrection = new(0.0, 0.0 - unitPoint.YWhole);
                    MoveParts(ref ShadowCopyOfCAMShapes, verticalCorrection);
                    ManualNestingMovingCamShapeData.ShadowOffset += verticalCorrection;
                    lastPoint.XWhole += verticalCorrection.XWhole;
                    lastPoint.YWhole += verticalCorrection.YWhole;
                    unitPoint.YWhole = 0.0;
                }
                bool flag = false;
                boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(ShadowCopyOfCAMShapes);
                foreach (CAMShapeTool shadowCopyOfCAMShape in ShadowCopyOfCAMShapes)
                {
                    CloseShapeTool offsettedPart = shadowCopyOfCAMShape.OffsettedPart ?? throw new InvalidOperationException("The CAM shape offset could not be created.");
                    if (ContoursCollideWithParts(shadowCopyOfCAMShape.CAMShapeParam.RequireClosedShapeOuterLayer(), offsettedPart, secondCamShapes, boundingRectangleLightCachedIncludingBevel, rectangleLight))
                    {
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    RectangleLight otherBoundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(otherCamShapes);
                    UnitPoint offSet = new(boundingRectangleLightCachedIncludingBevel.Left - otherBoundingRectangleLightCachedIncludingBevel.Left, boundingRectangleLightCachedIncludingBevel.Top - otherBoundingRectangleLightCachedIncludingBevel.Top);
                    if (!OverlapsOrLeavesSheet(ref otherCamShapes, offSet, rectangleLight))
                    {
                        return false;
                    }
                    ManualNestingMovingCamShapeData.Offset += offSet;
                }
                else
                {
                    ManualNestingMovingCamShapeData.Offset += SnapToNeighbours(ref otherCamShapes, rectangleLight);
                }
                return true;
            }
        }

        private bool OverlapsOrLeavesSheet(ref List<CAMShapeTool> camShapes, UnitPoint offSet, RectangleLight rectangleLight)
        {
            bool result = true;
            for (int i = 0; i < camShapes.Count; i++)
            {
                CAMShapeTool cAMShapeTool = camShapes[i];
                CloseShapeTool offsettedPart = cAMShapeTool.OffsettedPart ?? throw new InvalidOperationException("The CAM shape offset could not be created.");
                offsettedPart.Move(offSet);
                MoveBevelContour(offsettedPart, BevelCuttingType.Bottom, offSet);
                cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Move(offSet);
                MoveBevelContour(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, offSet);
                offsettedPart.UpdateMeasurementsAndLocation();
                cAMShapeTool.UpdateMeasurementsAndLocation();
                if (ContoursCollideWithParts(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool.OffsettedPart, secondCamShapes, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool), rectangleLight))
                {
                    UnitPoint unitPoint = new(0.0 - offSet.XWhole, 0.0 - offSet.YWhole);
                    for (int j = 0; j <= i; j++)
                    {
                        CAMShapeTool camShapeTool = camShapes[j];
                        CloseShapeTool otherOffsettedPart = camShapeTool.OffsettedPart ?? throw new InvalidOperationException("The CAM shape offset could not be created.");
                        otherOffsettedPart.Move(unitPoint);
                        MoveBevelContour(otherOffsettedPart, BevelCuttingType.Bottom, unitPoint);
                        camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint);
                        MoveBevelContour(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, offSet);
                        camShapeTool.UpdateMeasurementsAndLocation();
                        otherOffsettedPart.UpdateMeasurementsAndLocation();
                    }
                    result = false;
                    break;
                }
            }
            return result;
        }

        private UnitPoint SnapToNeighbours(ref List<CAMShapeTool> camShapes, RectangleLight rectangleLight)
        {
            UnitPoint unitPoint = new(0.0, 0.0);
            unitPoint += SnapGroupAlongAxis(ref camShapes, rectangleLight, 0);
            unitPoint += SnapGroupAlongAxis(ref camShapes, rectangleLight, 1);
            return unitPoint + SnapGroupAlongAxis(ref camShapes, rectangleLight, 2);
        }

        private void SnapShadowToShape(CAMShapeTool camShape, List<CAMShapeTool> camShapes, RectangleLight rectangleLight)
        {
            SnapAlongAxis(camShape, camShapes, rectangleLight, 0);
            SnapAlongAxis(camShape, camShapes, rectangleLight, 1);
            SnapAlongAxis(camShape, camShapes, rectangleLight, 2);
        }

        public void HandleCancelMove()
        {
            RestoreOriginalSelection();
        }

        private void RestoreOriginalSelection()
        {
            switch (Canvas.Type)
            {
                case CommonEnums.CanvasType.CAD:
                    foreach (IDrawObject item in LstOriginals)
                    {
                        Canvas.DataModel.AddObjectToSelectedList(item);
                    }
                    LstOriginals.Clear();
                    LstOriginals = [];
                    Canvas.DataModel.ClearTemporaryLayer();
                    LstCopy.Clear();
                    LstCopy = [];
                    break;
                case CommonEnums.CanvasType.CAM:
                    foreach (CAMShapeTool drawobject in OriginalCAMShapes)
                    {
                        Canvas.DataModel.AddObjectToSelectedList(drawobject);
                    }
                    OriginalCAMShapes.Clear();
                    OriginalCAMShapes = [];
                    foreach (CAMShapeTool objShape in otherCamShapes)
                    {
                        Canvas.DataModel.DeleteObject(objShape);
                    }
                    otherCamShapes.Clear();
                    otherCamShapes = [];
                    foreach (CAMShapeTool shadowCopyOfCAMShape in ShadowCopyOfCAMShapes)
                    {
                        Canvas.DataModel.DeleteObject(shadowCopyOfCAMShape);
                    }
                    ShadowCopyOfCAMShapes.Clear();
                    ShadowCopyOfCAMShapes = [];
                    ResetManualNesting();
                    break;
                case CommonEnums.CanvasType.Static:
                case CommonEnums.CanvasType.Preview:
                default:
                    break;
            }
            compositeDimensions = [];
            compositeDimensionTools = [];
            if (ManualNesting.CurrentShape is { } currentShape)
            {
                MoveExceptOuter(currentShape, ManualNestingMovingCamShapeData.Offset);
                currentShape.UpdateMeasurementsAndLocation();
            }
            if (ManualNesting.CurrentShape is { } shapeToDelete)
            {
                Canvas.DataModel.DeleteObject(shapeToDelete);
            }
            if (ManualNesting.CurrentShapeShadow is { } shadowToDelete)
            {
                Canvas.DataModel.DeleteObject(shadowToDelete);
            }
            ManualNesting.ClearAll();
            secondCamShapes.Clear();
            secondCamShapes = [];
            DimensionUpdateHelper.ClearOriginalCloneObjectMapping();
        }

        public void HandleMouseDownForMove(UnitPoint unitPoint, CommonEnums.ECommandType commandType)
        {
            if (commandType == CommonEnums.ECommandType.Copy)
            {
                if (LstCopy.Count == 0)
                {
                    BeginDimensionCopy(unitPoint);
                }
                else
                {
                    UpdateDimensionPreview(unitPoint);
                }
            }
            else if (LstOriginals.Count == 0)
            {
                BeginDimensionMove(unitPoint);
            }
            else
            {
                MoveSelectionPreview(unitPoint);
            }
        }

        private void BeginDimensionMove(UnitPoint unitPoint)
        {
            List<IDrawObject> list = [.. Canvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Dimension)];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            LstOriginals = list;
            LstCopy = [.. list];
            List<CompositeDimensionTool>? allDimensionShapes = Canvas.GetAllDimensionShapes();
            if (!allDimensionShapes.IsNullOrEmpty())
            {
                HashSet<CompositeDimensionTool> dictionary = [];
                foreach (IDrawObject item in LstOriginals)
                {
                    List<CompositeDimensionTool> associatedDimensions = DimensionHelper.FindAssociatedDimensions(item, allDimensionShapes);
                    if (associatedDimensions.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (CompositeDimensionTool compositeDimension in associatedDimensions)
                    {
                        _ = dictionary.Add(compositeDimension);
                    }
                }
                if (!dictionary.IsNullOrEmpty())
                {
                    compositeDimensions.AddRange(dictionary);
                    dictionary.Clear();
                }
            }
            if (Canvas.DataModel.TemporaryLayer.LayerGeometry is not TemporaryLayerGeometry temporaryLayerGeometry)
            {
                throw new InvalidOperationException("The temporary layer does not contain drawing geometry.");
            }
            temporaryLayerGeometry.ImportObjects(LstCopy);
            point = unitPoint;
            lastPoint = unitPoint;
        }

        private void MoveSelectionPreview(UnitPoint unitPoint)
        {
            double deltaX = unitPoint.X - point.X;
            double deltaY = unitPoint.Y - point.Y;
            UnitPoint offSet = new(deltaX, deltaY);
            Canvas.DataModel.ClearTemporaryLayer();
            foreach (IDrawObject item in LstOriginals)
            {
                item.Move(offSet);
                item.UpdateInRTree();
                Canvas.DataModel.AddObjectToSelectedList(item);
            }
            foreach (CompositeDimensionTool compositeDimension in compositeDimensions)
            {
                compositeDimension.MoveDimension(offSet);
                compositeDimension.UpdateInRTree();
            }
            Canvas.DataModel.UpdateRTree();
            Canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            Canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMove(offSet, LstOriginals));
            if (!compositeDimensions.IsNullOrEmpty())
            {
                Canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveCompositeDimension(offSet, compositeDimensions));
            }
            Canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            LstOriginals = [];
            compositeDimensions = [];
            LstCopy = [];
        }

        private void BeginDimensionCopy(UnitPoint unitPoint)
        {
            List<IDrawObject> list = [.. Canvas.DataModel.GetSelectedObjects(CommonEnums.EShape.Dimension)];
            if (list.IsNullOrEmpty())
            {
                return;
            }
            LstCopy = list;
            List<CompositeDimensionTool>? allDimensionShapes = Canvas.GetAllDimensionShapes();
            if (!allDimensionShapes.IsNullOrEmpty())
            {
                HashSet<CompositeDimensionTool> dictionary = [];
                foreach (IDrawObject item in list)
                {
                    List<CompositeDimensionTool> associatedDimensions = DimensionHelper.FindAssociatedDimensions(item, allDimensionShapes);
                    if (associatedDimensions.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (CompositeDimensionTool compositeDimension in associatedDimensions)
                    {
                        _ = dictionary.Add(compositeDimension);
                    }
                }
                if (!dictionary.IsNullOrEmpty())
                {
                    compositeDimensionTools.AddRange(dictionary);
                    dictionary.Clear();
                    dictionary = [];
                }
            }
            LstCopy.ForEach(drawObject =>
            {
                drawObject.IsSelected = false;
            });
            if (Canvas.DataModel.TemporaryLayer.LayerGeometry is not TemporaryLayerGeometry temporaryLayerGeometry)
            {
                throw new InvalidOperationException("The temporary layer does not contain drawing geometry.");
            }
            temporaryLayerGeometry.ImportObjects(LstCopy);
            point = unitPoint;
            lastPoint = unitPoint;
        }

        private void UpdateDimensionPreview(UnitPoint unitPoint)
        {
            double deltaX = unitPoint.X - point.X;
            double deltaY = unitPoint.Y - point.Y;
            UnitPoint offSet = new(deltaX, deltaY);
            Dictionary<IDrawObject, IDrawObject> dictionary = [];
            Dictionary<IDrawObject, IDrawObject> previewPairs = [];
            Dictionary<CompositeDimensionTool, CompositeDimensionTool> dimensionPairs = [];
            for (int i = 0; i < LstCopy.Count; i++)
            {
                IDrawObject drawObject = LstCopy[i];
                IDrawObject otherDrawObject = drawObject.Clone();
                otherDrawObject.Move(offSet);
                otherDrawObject.IsSelected = false;
                if (drawObject.ObjectType == CommonEnums.EShape.Image)
                {
                    previewPairs.Add(drawObject, otherDrawObject);
                }
                else
                {
                    dictionary.Add(drawObject, otherDrawObject);
                }
            }
            if (!compositeDimensionTools.IsNullOrEmpty())
            {
                foreach (KeyValuePair<IDrawObject, IDrawObject> item in previewPairs)
                {
                    List<CompositeDimensionTool> list = DimensionHelper.FindAssociatedDimensions(item.Key, compositeDimensionTools);
                    if (list.IsNullOrEmpty())
                    {
                        continue;
                    }
                    IDrawObject value = item.Value;
                    foreach (CompositeDimensionTool compositeDimension in list)
                    {
                        if (dimensionPairs.TryGetValue(compositeDimension, out CompositeDimensionTool? otherCompositeDimension))
                        {
                            otherCompositeDimension.UpdateOwnerObject(item.Key, value);
                            continue;
                        }
                        otherCompositeDimension = (CompositeDimensionTool)compositeDimension.Clone();
                        otherCompositeDimension.MoveDimension(offSet);
                        otherCompositeDimension.UpdateOwnerObject(item.Key, value);
                        dimensionPairs.Add(compositeDimension, otherCompositeDimension);
                    }
                }
                foreach (KeyValuePair<IDrawObject, IDrawObject> objectPair in dictionary)
                {
                    List<CompositeDimensionTool> associatedDimensions = DimensionHelper.FindAssociatedDimensions(objectPair.Key, compositeDimensionTools);
                    if (associatedDimensions.IsNullOrEmpty())
                    {
                        continue;
                    }
                    IDrawObject ownerObject = objectPair.Value;
                    foreach (CompositeDimensionTool thirdCompositeDimension in associatedDimensions)
                    {
                        if (dimensionPairs.TryGetValue(thirdCompositeDimension, out CompositeDimensionTool? fourthCompositeDimension))
                        {
                            fourthCompositeDimension.UpdateOwnerObject(objectPair.Key, ownerObject);
                            continue;
                        }
                        fourthCompositeDimension = (CompositeDimensionTool)thirdCompositeDimension.Clone();
                        fourthCompositeDimension.MoveDimension(offSet);
                        fourthCompositeDimension.UpdateOwnerObjects(objectPair.Key, ownerObject);
                        dimensionPairs.Add(thirdCompositeDimension, fourthCompositeDimension);
                    }
                }
            }
            Canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (!previewPairs.IsNullOrEmpty())
            {
                Canvas.DataModel.AddObjects(Canvas.DataModel.ImageLayer, [.. previewPairs.Values]);
            }
            if (!dictionary.IsNullOrEmpty())
            {
                Canvas.DataModel.AddObjects(Canvas.DataModel.ActiveLayer, [.. dictionary.Values]);
            }
            if (!dimensionPairs.IsNullOrEmpty())
            {
                Canvas.DataModel.AddObjects(Canvas.DataModel.DimensionLayer, [.. dimensionPairs.Values.Cast<IDrawObject>()]);
            }
            Canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        public bool HandleMouseDownForMoveCAMShapesExtended(IReadOnlyList<IDrawObject> drawObjects, ref UnitPoint unitPoint, CommonEnums.ECommandType commandType, IPartInfo? partInfo = null)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            bool result = false;
            if (partInfo != null)
            {
                LastPartInfo = partInfo;
            }
            if (OriginalCAMShapes.Count == 0)
            {
                FinishPreview(commandType, unitPoint, drawObjects);
            }
            else if (!IsPreviewColliding())
            {
                otherCamShapes.ForEach(camShape =>
                {
                    MoveExceptOuter(camShape, ManualNestingMovingCamShapeData.Offset);
                    camShape.UpdateMeasurementsAndLocation();
                });
                ShadowCopyOfCAMShapes.ForEach(otherCamShape =>
                {
                    MoveExceptOuter(otherCamShape, ManualNestingMovingCamShapeData.ShadowOffset);
                    otherCamShape.UpdateMeasurementsAndLocation();
                });
                result = true;
                if (commandType is CommonEnums.ECommandType.Copy or CommonEnums.ECommandType.GroupObjects or CommonEnums.ECommandType.ConnectObjects)
                {
                    CommitTransform(commandType, unitPoint);
                }
                if (commandType == CommonEnums.ECommandType.Move)
                {
                    CommitManualNesting();
                }
                if (commandType != CommonEnums.ECommandType.Copy)
                {
                    OriginalCAMShapes.Clear();
                    compositeDimensions = [];
                    compositeDimensionTools = [];
                    foreach (CAMShapeTool item in otherCamShapes)
                    {
                        Canvas.DataModel.DeleteObject(item);
                    }
                    foreach (CAMShapeTool shadowCopyOfCAMShape in ShadowCopyOfCAMShapes)
                    {
                        Canvas.DataModel.DeleteObject(shadowCopyOfCAMShape);
                    }
                    secondCamShapes.Clear();
                }
                IEnumerable<CAMShapeTool> camShapes = Canvas.DataModel.SelectedObjects.OfType<CAMShapeTool>();
                IEnumerable<CAMShapeTool> enumerable = camShapes.Where(secondCamShape => camShapes.Count(cAMShapeTool => cAMShapeTool.UniqueID == secondCamShape.UniqueID) > 1).Distinct(new CAMShapeIDComparer());
                foreach (CAMShapeTool objShape in enumerable)
                {
                    Canvas.DataModel.DeleteObject(objShape);
                }
                ResetManualNesting();
            }
            return result;
        }

        public bool HandleMouseDownForMoveCAMShapesAcrossSheetsExtended(ref UnitPoint clickPoint, CommonEnums.ECommandType commandType, CrossSheetCommands crossSheetCommands, CamCanvas camCanvas)
        {
            UnitPoint unitPoint = clickPoint;
            bool result = false;
            if (OriginalCAMShapes.Count == 0)
            {
                ArgumentNullException.ThrowIfNull(crossSheetCommands);
                foreach (CAMShapeTool shape in crossSheetCommands.Shapes)
                {
                    OriginalCAMShapes.Add(shape);
                    CAMShapeTool cAMShapeTool = (CAMShapeTool)shape.Clone();
                    otherCamShapes.Add(cAMShapeTool);
                    Canvas.DataModel.AddObject(cAMShapeTool);
                }
                foreach (IDrawObject drawingObject in Canvas.DataModel.DrawingObjects)
                {
                    if (drawingObject is CAMShapeTool && !drawingObject.IsSelected)
                    {
                        secondCamShapes.Add((CAMShapeTool)drawingObject.Clone());
                    }
                    if (Canvas.CommandType == CommonEnums.ECommandType.Copy)
                    {
                        secondCamShapes.AddRange(OriginalCAMShapes);
                    }
                }
                point = unitPoint;
                lastPoint = unitPoint;
            }
            else
            {
                double deltaX = unitPoint.X - point.X;
                double deltaY = unitPoint.Y - point.Y;
                UnitPoint offset = new(deltaX, deltaY);
                bool flag = false;
                if (secondCamShapes.Count > 0)
                {
                    RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(otherCamShapes);
                    RectangleLight rectangleLight = SetSheetRectange(camCanvas);
                    foreach (CAMShapeTool item in otherCamShapes)
                    {
                        if (item.OffsettedPart == null)
                        {
                            Configuration configuration = Configuration.GetConfiguration();
                            double offsetBy = configuration.DistanceBetweenShapes + (configuration.CuttingOffset / 2.0);
                            item.OffsettedPart = item.OffsetPart(offsetBy);
                        }
                        if (item.OffsettedPart is not { } offsettedPart)
                        {
                            throw new InvalidOperationException("The CAM shape offset could not be created.");
                        }
                        offsettedPart.UpdateShapeLocation();
                        if (flag = CollidesWithParts(offsettedPart, secondCamShapes, boundingRectangleLight, rectangleLight))
                        {
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    result = true;
                    if (commandType == CommonEnums.ECommandType.Copy)
                    {
                        Canvas.DataModel.CopyObjects(offset, OriginalCAMShapes.ConvertAll((Converter<CAMShapeTool, IDrawObject>)(camShape => camShape)));
                    }
                    if (commandType == CommonEnums.ECommandType.Move)
                    {
                        foreach (CAMShapeTool drawObject in otherCamShapes)
                        {
                            drawObject.IsSelected = false;
                            Canvas.DataModel.AddObject(drawObject);
                            drawObject.UpdateShapeLocation();
                        }
                    }
                    OriginalCAMShapes.Clear();
                    otherCamShapes.Clear();
                    secondCamShapes.Clear();
                    IEnumerable<CAMShapeTool> camShapes = Canvas.DataModel.DrawingObjects.OfType<CAMShapeTool>();
                    IEnumerable<CAMShapeTool> enumerable = camShapes.Where(otherCamShape => camShapes.Count(camShapeTool => camShapeTool.UniqueID == otherCamShape.UniqueID) > 1).Distinct(new CAMShapeIDComparer());
                    foreach (CAMShapeTool objShape in enumerable)
                    {
                        Canvas.DataModel.DeleteObject(objShape);
                    }
                    if (crossSheetCommands != null)
                    {
                        crossSheetCommands.OperationStatus = CrossSheetCommands.Status.Completed;
                    }
                    Canvas.SetCommand(CommonEnums.ECommandType.Select);
                }
            }
            Canvas.DoInvalidate();
            return result;
        }

        private void FinishPreview(CommonEnums.ECommandType eCommandType, UnitPoint unitPoint, IReadOnlyList<IDrawObject> drawObjects)
        {
            otherCamShapes.ForEach(Canvas.DataModel.DeleteObject);
            ShadowCopyOfCAMShapes.ForEach(Canvas.DataModel.DeleteObject);
            secondCamShapes.Clear();
            otherCamShapes.Clear();
            ShadowCopyOfCAMShapes.Clear();
            ManualNestingMovingCamShapeData.CommitOffset();
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                if (drawObject is not CAMShapeTool cAMShapeTool)
                {
                    continue;
                }
                CAMShapeTool camShapeTool = cAMShapeTool.Clone() as CAMShapeTool ?? throw new InvalidOperationException("The CAM shape clone has an unexpected type.");
                CAMShapeTool otherCamShapeTool = cAMShapeTool.Clone() as CAMShapeTool ?? throw new InvalidOperationException("The CAM shape clone has an unexpected type.");
                otherCamShapeTool.IsShadowShape = true;
                List<CompositeDimensionTool> list = DimensionHelper.FindAssociatedDimensions(Canvas, cAMShapeTool);
                if (!list.IsNullOrEmpty())
                {
                    for (int j = 0; j < list.Count; j++)
                    {
                        CompositeDimensionTool dimensionToolV = list[j];
                        int num = compositeDimensions.IndexOf(dimensionToolV);
                        if (num < 0)
                        {
                            CompositeDimensionTool otherDimensionToolV = (CompositeDimensionTool)dimensionToolV.Clone();
                            otherDimensionToolV.UpdateOwnerObject(cAMShapeTool, camShapeTool);
                            compositeDimensions.Add(dimensionToolV);
                            compositeDimensionTools.Add(otherDimensionToolV);
                        }
                        else
                        {
                            compositeDimensionTools.ElementAtOrDefault(num)?.UpdateOwnerObject(cAMShapeTool, camShapeTool);
                        }
                    }
                }
                OriginalCAMShapes.Add(cAMShapeTool);
                otherCamShapes.Add(camShapeTool);
                ShadowCopyOfCAMShapes.Add(otherCamShapeTool);
                Canvas.DataModel.AddObject(Canvas.DataModel.TemporaryLayer, camShapeTool);
                Canvas.DataModel.AddObject(Canvas.DataModel.TemporaryLayer, otherCamShapeTool);
            }
            for (int k = 0; k < Canvas.DataModel.DrawingObjects.Count; k++)
            {
                IDrawObject otherDrawObject = Canvas.DataModel.DrawingObjects[k];
                if (otherDrawObject is CAMShapeTool && !otherDrawObject.IsSelected)
                {
                    secondCamShapes.Add((CAMShapeTool)otherDrawObject.Clone());
                }
            }
            if (eCommandType == CommonEnums.ECommandType.Copy)
            {
                secondCamShapes.AddRange(OriginalCAMShapes);
            }
            point = unitPoint;
            lastPoint = unitPoint;
            ManualNestingMovingCamShapeData.MovingStartPoint = unitPoint;
        }

        private bool IsPreviewColliding()
        {
            if (secondCamShapes.IsNullOrEmpty())
            {
                return false;
            }
            RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(otherCamShapes);
            RectangleLight rectangleLight = SetSheetRectange(Canvas);
            int num = 0;
            while (true)
            {
                if (num < otherCamShapes.Count)
                {
                    CAMShapeTool cAMShapeTool = otherCamShapes[num];
                    if (cAMShapeTool.OffsettedPart == null)
                    {
                        Configuration configuration = Configuration.GetConfiguration();
                        double offsetBy = configuration.DistanceBetweenShapes + (configuration.CuttingOffset / 2.0);
                        cAMShapeTool.OffsettedPart = cAMShapeTool.OffsetPart(offsetBy);
                        if (cAMShapeTool.OffsettedPart is { } newlyCreatedOffset)
                        {
                            BevelOffset.OffsetBevelCloseShape(newlyCreatedOffset, BevelCuttingType.Bottom, offsetBy, isInsideOffset: false);
                        }
                    }
                    if (cAMShapeTool.OffsettedPart is { } offsettedPart)
                    {
                        offsettedPart.UpdateMeasurementsAndLocation();
                        if (ContoursCollideWithParts(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), offsettedPart, secondCamShapes, boundingRectangleLightCachedIncludingBevel, rectangleLight))
                        {
                            break;
                        }
                        num++;
                        continue;
                    }
                    return true;
                }
                return false;
            }
            return true;
        }

        private void CommitManualNesting()
        {
            CamCanvas wPFCamCanvas = Canvas as CamCanvas ?? throw new InvalidOperationException("This operation requires a CAM canvas.");
            List<CAMShapeTool> list = [.. OriginalCAMShapes.Cast<CAMShapeTool>()];
            Canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleIncludingBevel(OriginalCAMShapes));
            double num = otherCamShapes[0].RotationAngle - OriginalCAMShapes[0].RotationAngle;
            if (num.Round(1) != 0.0)
            {
                RotationHelper.RotateParts(wPFCamCanvas, list, num, unitPoint, isUndoable: true);
            }
            RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(otherCamShapes);
            RectangleLight otherBoundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list.Select(camShape => camShape).ToList());
            UnitPoint offSet = new(boundingRectangleLightCachedIncludingBevel.Left - otherBoundingRectangleLightCachedIncludingBevel.Left, boundingRectangleLightCachedIncludingBevel.Top - otherBoundingRectangleLightCachedIncludingBevel.Top);
            for (int index = 0; index < list.Count; index++)
            {
                CAMShapeTool cAMShapeTool = list[index];
                List<CompositeDimensionTool> associatedDimensions = DimensionHelper.FindAssociatedDimensions(cAMShapeTool, compositeDimensions);
                if (!associatedDimensions.IsNullOrEmpty())
                {
                    for (int dimensionIndex = 0; dimensionIndex < associatedDimensions.Count; dimensionIndex++)
                    {
                        CompositeDimensionTool dimensionToolV = associatedDimensions[dimensionIndex];
                        dimensionToolV.MoveDimension(offSet);
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveDimensionSingle(offSet, dimensionToolV.Id));
                        dimensionToolV.UpdateInRTree();
                        _ = compositeDimensions.Remove(dimensionToolV);
                    }
                }
                cAMShapeTool.Move(offSet);
                cAMShapeTool.UpdateMeasurementsAndLocation();
                wPFCamCanvas.ToolPath.MoveLeadPoint(cAMShapeTool, offSet);
                wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveSingle(offSet, cAMShapeTool.UniqueID));
                cAMShapeTool.IsSelected = false;
                cAMShapeTool.UpdateInRTree();
            }
            wPFCamCanvas.DataModel.UpdateRTree();
            Canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        private void CommitTransform(CommonEnums.ECommandType eCommandType, UnitPoint targetPoint)
        {
            double offsetX = lastPoint.X - point.X;
            double offsetY = lastPoint.Y - point.Y;
            UnitPoint offSet = new(offsetX, offsetY);
            CommonCutBySelectionCommand.UpdateCommonCutGroupID(otherCamShapes);
            MoveCommand? moveCommand = null;
            bool flag = false;
            double degree = 0.0;
            UnitPoint referencePoint = UnitPoint.Empty;
            CAMShapeTool? cAMShapeTool = OriginalCAMShapes.FirstOrDefault();
            CAMShapeTool? camShapeTool = otherCamShapes.FirstOrDefault();
            if (cAMShapeTool != null && camShapeTool != null && cAMShapeTool.RotationAngle != camShapeTool.RotationAngle)
            {
                flag = true;
            }
            if (flag && Canvas.CurrentCommand is MoveCommand activeMoveCommand)
            {
                moveCommand = activeMoveCommand;
                degree = moveCommand.RotationAngle;
                referencePoint = moveCommand.RotationReferencePoint;
                if (!referencePoint.IsEmpty)
                {
                    UnitPoint mousePointAtTypeOfRotation = moveCommand.MousePointAtTypeOfRotation;
                    UnitPoint unitPoint = new(referencePoint.X - mousePointAtTypeOfRotation.X, referencePoint.Y - mousePointAtTypeOfRotation.Y);
                    UnitPoint otherUnitPoint = new(targetPoint.X - mousePointAtTypeOfRotation.X, targetPoint.Y - mousePointAtTypeOfRotation.Y);
                    referencePoint += otherUnitPoint;
                    referencePoint += unitPoint;
                }
            }
            List<CompositeDimensionTool> list = [];
            Canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            for (int i = 0; i < otherCamShapes.Count; i++)
            {
                CAMShapeTool otherCamShapeTool = otherCamShapes[i];
                CAMShapeTool secondCamShapeTool = ShadowCopyOfCAMShapes[i];
                otherCamShapeTool.UpdateMeasurementsAndLocation();
                secondCamShapeTool.UpdateMeasurementsAndLocation();
                CAMShapeTool thirdCamShapeTool = (CAMShapeTool)otherCamShapeTool.Clone();
                if (eCommandType == CommonEnums.ECommandType.Copy)
                {
                    List<CompositeDimensionTool> associatedDimensions = DimensionHelper.FindAssociatedDimensions(otherCamShapeTool, compositeDimensionTools);
                    if (!associatedDimensions.IsNullOrEmpty())
                    {
                        for (int j = 0; j < associatedDimensions.Count; j++)
                        {
                            CompositeDimensionTool dimensionToolV = associatedDimensions[j];
                            List<CompositeDimensionTool> compositeDimensions = DimensionHelper.FindAssociatedDimensions(otherCamShapeTool, list);
                            if (compositeDimensions.IsNullOrEmpty())
                            {
                                dimensionToolV.MoveDimension(offSet);
                                if (flag)
                                {
                                    dimensionToolV.RotateDimension(degree, referencePoint);
                                }
                                CompositeDimensionTool otherDimensionToolV = (CompositeDimensionTool)dimensionToolV.Clone();
                                otherDimensionToolV.UpdateOwnerObject(otherCamShapeTool, thirdCamShapeTool);
                                list.Add(otherDimensionToolV);
                            }
                            else
                            {
                                for (int k = 0; k < compositeDimensions.Count; k++)
                                {
                                    compositeDimensions[k].UpdateOwnerObject(otherCamShapeTool, thirdCamShapeTool);
                                }
                            }
                            otherCamShapeTool.IsRotateObject = false;
                            thirdCamShapeTool.IsRotateObject = false;
                        }
                    }
                }
                thirdCamShapeTool.IsSelected = false;
                Canvas.DataModel.AddObject(Canvas.DataModel.ActiveLayer, thirdCamShapeTool);
            }
            if (!list.IsNullOrEmpty())
            {
                Canvas.DataModel.AddObjects(Canvas.DataModel.DimensionLayer, [.. list.Cast<IDrawObject>()]);
            }
            Canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            list.Clear();
            int num = Canvas.DataModel.ActiveDrawingObjects.Count - otherCamShapes.Count;
            for (int l = num; l < Canvas.DataModel.ActiveDrawingObjects.Count; l++)
            {
                secondCamShapes.Add((CAMShapeTool)Canvas.DataModel.ActiveDrawingObjects[l]);
            }
            if (moveCommand != null)
            {
                moveCommand.RotationAngle = 0.0;
                moveCommand.RotationReferencePoint = UnitPoint.Empty;
                moveCommand.MousePointAtTypeOfRotation = UnitPoint.Empty;
            }
        }

        public static RectangleLight SetSheetRectange(CommonCanvas commonCanvas)
        {
            ArgumentNullException.ThrowIfNull(commonCanvas);
            double sheetLeft = commonCanvas.CanvasRect.X + commonCanvas.ConfigurationSettings.SheetLeftMargin;
            double top = commonCanvas.CanvasRect.Y + commonCanvas.ConfigurationSettings.SheetTopMargin;
            double usableWidth = commonCanvas.CanvasRect.Width - commonCanvas.ConfigurationSettings.SheetLeftMargin - commonCanvas.ConfigurationSettings.SheetRightMargin;
            double usableHeight = commonCanvas.CanvasRect.Height - commonCanvas.ConfigurationSettings.SheetBottomMargin - commonCanvas.ConfigurationSettings.SheetTopMargin;
            return RectangleLight.New(sheetLeft, top, usableWidth, usableHeight);
        }

        private static bool CollidesWithParts(CloseShapeTool closeShape, List<CAMShapeTool>? camShapes, RectangleLight firstRectangleLight, RectangleLight secondRectangleLight)
        {
            if (!Utils.IsInsideSheet(firstRectangleLight, secondRectangleLight))
            {
                return true;
            }
            if (camShapes == null)
            {
                return false;
            }
            List<CAMShapeTool> list = [];
            for (int i = 0; i < camShapes.Count; i++)
            {
                list.Add(camShapes[i]);
            }
            for (int j = 0; j < list.Count; j++)
            {
                CAMShapeTool cAMShapeTool = list[j];
                bool flag;
                ManualNestingCollisionResult manualNestingCollisionResult = (flag = cAMShapeTool.BoundingArea < closeShape.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShape, cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), closeShape);
                switch (manualNestingCollisionResult.IntersectionResult)
                {
                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                        if (!flag)
                        {
                            bool hasCollision = false;
                            for (int k = 0; k < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; k++)
                            {
                                CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[k];
                                ManualNestingCollisionResult otherManualNestingCollisionResult = (flag = closeShapeTool.BoundingArea < closeShape.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(closeShape, closeShapeTool) : ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(closeShapeTool, closeShape);
                                switch (otherManualNestingCollisionResult.IntersectionResult)
                                {
                                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                                        if (!flag)
                                        {
                                            _ = list.Remove(cAMShapeTool);
                                            j = -1;
                                            hasCollision = true;
                                            break;
                                        }
                                        return true;
                                    case IntersectionDetectionHelper.IntersectionResult.Intersection:
                                        return true;
                                    case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                                    case IntersectionDetectionHelper.IntersectionResult.Parallel:
                                    default:
                                        break;
                                }
                                if (hasCollision)
                                {
                                    break;
                                }
                            }
                            if (!hasCollision)
                            {
                                return true;
                            }
                            break;
                        }
                        return true;
                    case IntersectionDetectionHelper.IntersectionResult.Intersection:
                        return true;
                    case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                    case IntersectionDetectionHelper.IntersectionResult.Parallel:
                    default:
                        break;
                }
            }
            return false;
        }

        public bool HandleMouseDown(UnitPoint unitPoint, ref bool isHandled)
        {
            isHandled = false;
            if (Canvas.DataModel.SelectedCount > 0)
            {
                foreach (IDrawObject selectedObject in Canvas.DataModel.SelectedObjects)
                {
                    int editPoint = selectedObject.GetEditPoint(Canvas, unitPoint);
                    if (editPoint < 0)
                    {
                        Canvas.DataModel.ObjectToEdit = null;
                        continue;
                    }
                    Canvas.DataModel.ObjectToEdit = selectedObject;
                    selectedObject.PointToDraw = editPoint;
                    isHandled = true;
                    Canvas.DoInvalidate();
                    return true;
                }
            }
            return false;
        }

        public void HandleRotate(double degree, UnitPoint unitPoint)
        {
            HandleRotate(degree, unitPoint, Canvas.DataModel.SelectedObjects);
            Canvas.DataModel.SetUndoRedoRotatedShapes([.. Canvas.DataModel.SelectedObjects.Select(drawObject => (drawObject is not CAMShapeTool camShape) ? drawObject.Id : camShape.UniqueID)], degree, unitPoint);
        }

        public void HandleRotate(double degree, UnitPoint unitPoint, IEnumerable<IDrawObject> items)
        {
            ArgumentNullException.ThrowIfNull(items);
            foreach (IDrawObject item in items)
            {
                bool flag = true;
                item.RotateShape(degree, unitPoint);
                if (Canvas is CamCanvas && item is CAMShapeTool cAMShape)
                {
                    flag = RotateLeads(degree, unitPoint, cAMShape);
                }
                if (!flag)
                {
                    item.RotateShape(0.0 - degree, unitPoint);
                }
            }
        }

        private bool RotateLeads(double degree, UnitPoint unitPoint, CAMShapeTool camShape)
        {
            bool result = true;
            if (Canvas is CamCanvas wPFCamCanvas)
            {
                result = wPFCamCanvas.ToolPath.RotateLeadPoint(camShape, degree, unitPoint, wPFCamCanvas);
            }
            return result;
        }

        public static void HandleFlipForCAMWithoutIntersection(List<IDrawObject> drawObjects, CommonEnums.EFlipType flipType)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count > 0)
            {
                FlipSelectedCAMShapes(drawObjects, flipType);
            }
        }

        public static void HandleFlipForCAD(List<IDrawObject> drawObjects, CommonEnums.EFlipType flipType)
        {
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects);
            PointF location = boundingRectangle.Location;
            double axisForFlip = (flipType == CommonEnums.EFlipType.XFlip) ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + boundingRectangle.Width, location.Y)).X : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + boundingRectangle.Height)).Y;
            MirrorHelper.MirrorDrawingObjects(axisForFlip, drawObjects, flipType);
        }

        public static void HandleFlipForCAD(IReadOnlyList<IDrawObject> drawObjects, CommonEnums.EFlipType flipType, RectangleF boundingRectangle)
        {
            PointF location = boundingRectangle.Location;
            double axisForFlip = (flipType == CommonEnums.EFlipType.XFlip) ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + boundingRectangle.Width, location.Y)).X : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + boundingRectangle.Height)).Y;
            MirrorHelper.MirrorDrawingObjects(axisForFlip, drawObjects, flipType);
        }

        public static void HandleFlipForCADV2(IReadOnlyList<IDrawObject> drawObjects, UnitPoint unitPoint)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            foreach (IDrawObject item in drawObjects)
            {
                item.IsRotateObject = false;
                item.RotateShape(180.0, unitPoint);
                item.UpdateInRTree();
            }
        }

        public static void FlipSelectedCAMShapes(List<IDrawObject> drawObjects, CommonEnums.EFlipType flipType)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            drawObjects.ForEach(drawObject =>
            {
                if (drawObject is CAMShapeTool camShape)
                {
                    camShape.UpdateMeasurementsAndLocation();
                }
                else if (drawObject is CloseShapeTool closeShape)
                {
                    closeShape.UpdateMeasurementsAndLocation();
                }
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(drawObjects.Where(otherDrawObject => otherDrawObject is CAMShapeTool).ToList());
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            double axisForFlip = DimensionUpdateHelper.AxisForFlip = (flipType == CommonEnums.EFlipType.XFlip) ? unitPoint.X : unitPoint.Y;
            foreach (IDrawObject item in drawObjects)
            {
                if (item.ObjectType == CommonEnums.EShape.CAMShape)
                {
                    MirrorHelper.MirrorCamShapeV2(axisForFlip, flipType, (CAMShapeTool)item);
                    continue;
                }
                CloseShapeTool closeShapeTool = (CloseShapeTool)item;
                MirrorHelper.MirrorCloseShape(axisForFlip, closeShapeTool, flipType);
                closeShapeTool.InvalidateContourRegion();
            }
        }

        public static UnitPoint GetAngleSnapPoints(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            double num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint) % 360.0;
            double length = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
            double snappedAngle = num;
            if (num is (> 0.0 and <= 45.0) or (>= 315.0 and <= 360.0))
            {
                snappedAngle = 0.0;
            }
            else if (num is >= 45.0 and <= 135.0)
            {
                snappedAngle = 90.0;
            }
            else if (num is >= 135.0 and <= 225.0)
            {
                snappedAngle = 180.0;
            }
            else if (num is >= 225.0 and <= 315.0)
            {
                snappedAngle = 270.0;
            }
            return HitUtil.LineEndpointFloating(firstUnitPoint, ConversionHelper.DegressToRadians(snappedAngle), length, roundToWhole: false);
        }

        public static UnitPoint GetAngleSnapPointsAtInterval(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint, double angleInterval)
        {
            double num = LineHelper.LineAngle(firstUnitPoint, secondUnitPoint) % 360.0;
            double snappedAngle = num - (num % angleInterval);
            double length = PointHelper.Distance(firstUnitPoint, secondUnitPoint);
            return HitUtil.LineEndpointFloating(firstUnitPoint, ConversionHelper.DegressToRadians(snappedAngle), length, roundToWhole: true);
        }

        private static void ClearPreparedShapes()
        {
            isMoveStarted = false;
            preparedDataShapes = null;
            lookup = null;
        }

        public static PreparedDataShape PrepareSideData(CAMShapeTool camShapeTool)
        {
            ArgumentNullException.ThrowIfNull(camShapeTool);
            CloseShapeTool closedShapeOuterLayer = camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer();
            CloseShapeTool? sideBevelShape = null;
            bool checkBothSideShapes = false;
            bool shapeHasBottomBevel;
            if (shapeHasBottomBevel = BevelShapeHelper.HasBevelCloseShape(closedShapeOuterLayer, BevelCuttingType.Bottom))
            {
                sideBevelShape = closedShapeOuterLayer.BottomBevelCloseShape;
                checkBothSideShapes = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closedShapeOuterLayer);
            }
            PreparedData preparedData = new()
            {
                SideShape = closedShapeOuterLayer,
                SideBevelShape = sideBevelShape,
                CheckBothSideShapes = checkBothSideShapes,
                ShapeHasBottomBevel = shapeHasBottomBevel
            };
            PreparedDataShape preparedDataShape = new()
            {
                Outer = preparedData,
                Inner = []
            };
            foreach (CloseShapeTool closedShapeInnerObject in camShapeTool.CAMShapeParam.ClosedShapeInnerObjects)
            {
                CloseShapeTool closeShapeTool = closedShapeInnerObject;
                CloseShapeTool? otherSideBevelShape = null;
                bool otherCheckBothSideShapes = false;
                bool otherShapeHasBottomBevel;
                if (otherShapeHasBottomBevel = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom))
                {
                    otherSideBevelShape = closeShapeTool.BottomBevelCloseShape;
                    otherCheckBothSideShapes = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool);
                }
                PreparedData otherPreparedData = new()
                {
                    SideShape = closeShapeTool,
                    SideBevelShape = otherSideBevelShape,
                    CheckBothSideShapes = otherCheckBothSideShapes,
                    ShapeHasBottomBevel = otherShapeHasBottomBevel
                };
                preparedDataShape.Inner.Add(otherPreparedData);
            }
            return preparedDataShape;
        }

        private static bool ContoursCollideWithParts(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape, List<CAMShapeTool>? camShapes, RectangleLight firstRectangleLight, RectangleLight secondRectangleLight)
        {
            if (!Utils.IsInsideSheet(firstRectangleLight, secondRectangleLight))
            {
                return true;
            }
            if (camShapes == null)
            {
                return false;
            }
            List<CAMShapeTool> source = [.. camShapes];
            CloseShapeTool closeShapeTool = secondCloseShape;
            CloseShapeTool? sideBevelShape = null;
            bool flag = false;
            bool hasBevelCloseShape = false;
            if (!isMoveStarted)
            {
                preparedDataShapes = [.. source.Select(PrepareSideData)];
                isMoveStarted = true;
            }
            lookup ??= [];
            if (!lookup.TryGetValue(secondCloseShape, out PreparedDataShape? value))
            {
                if (hasBevelCloseShape = BevelShapeHelper.HasBevelCloseShape(secondCloseShape, BevelCuttingType.Bottom))
                {
                    sideBevelShape = closeShapeTool.BottomBevelCloseShape;
                    flag = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(firstCloseShape);
                }
                PreparedData preparedData = new()
                {
                    SideShape = closeShapeTool,
                    SideBevelShape = sideBevelShape,
                    CheckBothSideShapes = flag,
                    ShapeHasBottomBevel = hasBevelCloseShape
                };
                PreparedData outer = preparedData;
                PreparedDataShape preparedDataShape = new()
                {
                    Outer = outer
                };
                value = preparedDataShape;
                lookup.Add(secondCloseShape, value);
            }
            else
            {
                closeShapeTool = secondCloseShape;
                sideBevelShape = closeShapeTool.BottomBevelCloseShape;
                flag = value.Outer.CheckBothSideShapes;
                hasBevelCloseShape = value.Outer.ShapeHasBottomBevel;
            }
            List<PreparedDataShape> list = [.. preparedDataShapes ?? throw new UnreachableException("preparedDataShapes has no value.")];
            for (int num = 0; num < list.Count; num++)
            {
                PreparedDataShape otherPreparedDataShape = list[num];
                PreparedData otherOuter = otherPreparedDataShape.Outer;
                switch (CheckIntersection(closeShapeTool, sideBevelShape, otherOuter.SideShape, otherOuter.SideBevelShape, flag, hasBevelCloseShape, otherOuter.CheckBothSideShapes, otherOuter.ShapeHasBottomBevel))
                {
                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                        {
                            bool hasContainment = false;
                            foreach (PreparedData item in otherPreparedDataShape.Inner)
                            {
                                IntersectionDetectionHelper.IntersectionResult intersectionResult = CheckIntersection(closeShapeTool, sideBevelShape, item.SideShape, item.SideBevelShape, flag, hasBevelCloseShape, item.CheckBothSideShapes, item.ShapeHasBottomBevel);
                                switch (intersectionResult)
                                {
                                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                                        list.RemoveAt(num);
                                        num = -1;
                                        hasContainment = true;
                                        break;
                                    case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                                    case IntersectionDetectionHelper.IntersectionResult.Parallel:
                                    default:
                                        if (!hasContainment && intersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside)
                                        {
                                            continue;
                                        }
                                        break;
                                    case IntersectionDetectionHelper.IntersectionResult.Intersection:
                                        return true;
                                }
                                break;
                            }
                            if (!hasContainment)
                            {
                                return true;
                            }
                            break;
                        }
                    case IntersectionDetectionHelper.IntersectionResult.Intersection:
                        return true;
                    case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                    case IntersectionDetectionHelper.IntersectionResult.Parallel:
                    default:
                        break;
                }
            }
            return false;
        }

        public static IntersectionDetectionHelper.IntersectionResult CheckIntersection(CloseShapeTool firstFirstCloseShape, CloseShapeTool? secondFirstCloseShape, CloseShapeTool? secondCloseShape, CloseShapeTool? sideBevelShape, bool checkMovingBothSides, bool movingHasBottomBevel, bool checkBothSideShapes, bool fixedHasBottomBevel)
        {
            IntersectionDetectionHelper.IntersectionResult intersectionResult;
            bool flag;
            bool hasBevelCollision;
            if (checkMovingBothSides)
            {
                if (checkBothSideShapes)
                {
                    flag = true;
                    intersectionResult = FindContourIntersection(secondFirstCloseShape, sideBevelShape, checkFixedOuter: true, checkMovingOuter: true);
                    if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        intersectionResult = FindContourIntersection(secondFirstCloseShape, secondCloseShape, flag, checkMovingOuter: false);
                    }
                    if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        intersectionResult = FindContourIntersection(firstFirstCloseShape, sideBevelShape, checkFixedOuter: false, checkMovingOuter: true);
                        if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            intersectionResult = FindContourIntersection(firstFirstCloseShape, secondCloseShape, checkFixedOuter: false, checkMovingOuter: false);
                        }
                    }
                }
                else
                {
                    hasBevelCollision = false;
                    if (fixedHasBottomBevel)
                    {
                        intersectionResult = FindContourIntersection(secondFirstCloseShape, sideBevelShape, checkFixedOuter: true, hasBevelCollision);
                        if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            intersectionResult = FindContourIntersection(firstFirstCloseShape, sideBevelShape, checkFixedOuter: false, hasBevelCollision);
                        }
                    }
                    else
                    {
                        IntersectionDetectionHelper.IntersectionResult otherIntersectionResult = FindContourIntersection(secondFirstCloseShape, secondCloseShape, checkFixedOuter: true, hasBevelCollision);
                        IntersectionDetectionHelper.IntersectionResult secondIntersectionResult = FindContourIntersection(firstFirstCloseShape, secondCloseShape, checkFixedOuter: false, hasBevelCollision);
                        intersectionResult = (otherIntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection || secondIntersectionResult != IntersectionDetectionHelper.IntersectionResult.NoIntersection) ? ((otherIntersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside || secondIntersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside) ? IntersectionDetectionHelper.IntersectionResult.Intersection : IntersectionDetectionHelper.IntersectionResult.IsInside) : IntersectionDetectionHelper.IntersectionResult.NoIntersection;
                    }
                }
            }
            else
            {
                flag = false;
                if (movingHasBottomBevel)
                {
                    if (checkBothSideShapes)
                    {
                        intersectionResult = FindContourIntersection(secondFirstCloseShape, sideBevelShape, flag, checkMovingOuter: true);
                        if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            intersectionResult = FindContourIntersection(secondFirstCloseShape, secondCloseShape, flag, checkMovingOuter: false);
                        }
                    }
                    else
                    {
                        hasBevelCollision = false;
                        intersectionResult = (!fixedHasBottomBevel) ? FindContourIntersection(secondFirstCloseShape, secondCloseShape, flag, hasBevelCollision) : FindContourIntersection(secondFirstCloseShape, sideBevelShape, flag, hasBevelCollision);
                    }
                }
                else if (checkBothSideShapes)
                {
                    intersectionResult = FindContourIntersection(firstFirstCloseShape, sideBevelShape, flag, checkMovingOuter: true);
                    if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        intersectionResult = FindContourIntersection(firstFirstCloseShape, secondCloseShape, flag, checkMovingOuter: false);
                    }
                }
                else
                {
                    hasBevelCollision = false;
                    intersectionResult = (!fixedHasBottomBevel) ? FindContourIntersection(firstFirstCloseShape, secondCloseShape, flag, hasBevelCollision) : FindContourIntersection(firstFirstCloseShape, sideBevelShape, flag, hasBevelCollision);
                }
            }
            return intersectionResult;
        }

        private static IntersectionDetectionHelper.IntersectionResult FindContourIntersection(CloseShapeTool? firstCloseShape, CloseShapeTool? secondCloseShape, bool checkFixedOuter, bool checkMovingOuter)
        {
            ArgumentNullException.ThrowIfNull(firstCloseShape);
            ArgumentNullException.ThrowIfNull(secondCloseShape);

            bool flag;
            ManualNestingCollisionResult manualNestingCollisionResult = (flag = secondCloseShape.BoundingArea < firstCloseShape.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(firstCloseShape, secondCloseShape, checkFixedOuter, checkMovingOuter) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(secondCloseShape, firstCloseShape, checkMovingOuter, checkFixedOuter);
            switch (manualNestingCollisionResult.IntersectionResult)
            {
                case IntersectionDetectionHelper.IntersectionResult.Parallel:
                default:
                    return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
                case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                    return IntersectionDetectionHelper.IntersectionResult.NoIntersection;
                case IntersectionDetectionHelper.IntersectionResult.Intersection:
                    return IntersectionDetectionHelper.IntersectionResult.Intersection;
                case IntersectionDetectionHelper.IntersectionResult.IsInside:
                    if (flag)
                    {
                        return IntersectionDetectionHelper.IntersectionResult.Intersection;
                    }
                    return IntersectionDetectionHelper.IntersectionResult.IsInside;
            }
        }

        private void SnapAlongAxis(CAMShapeTool camShape, List<CAMShapeTool> camShapes, RectangleLight rectangleLight, int direction)
        {
            UnitPoint offSet = ManualNesting.RequireCurrentShapeShadow().BoundingBoxCenter - camShape.BoundingBoxCenter;
            switch (direction)
            {
                case 1:
                    offSet = new UnitPoint(offSet.XWhole, 0.0);
                    break;
                case 2:
                    offSet = new UnitPoint(0.0, offSet.YWhole);
                    break;
                default:
                    break;
            }
            bool flag = false;
            UnitPoint unitPoint = offSet;
            UnitPoint otherUnitPoint = new(0.0, 0.0);
            CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            CloseShapeTool? offsettedPart = camShape.OffsettedPart;
            while (!flag)
            {
                flag = true;
                (offsettedPart ?? throw new UnreachableException("offsettedPart has no value.")).Move(offSet + RectangleHelper.RectangleCenterPoint(closedShapeOuterLayer.BoundingBox) - RectangleHelper.RectangleCenterPoint(offsettedPart.BoundingBox));
                closedShapeOuterLayer.Move(offSet);
                otherUnitPoint += offSet;
                offsettedPart.UpdateMeasurementsAndLocation();
                if (ContoursCollideWithParts(closedShapeOuterLayer, offsettedPart, camShapes, RectangleHelper.GetBoundingRectangleLight(closedShapeOuterLayer), rectangleLight))
                {
                    UnitPoint otherOffSet = new(0.0 - offSet.XWhole, 0.0 - offSet.YWhole);
                    closedShapeOuterLayer.Move(otherOffSet);
                    offsettedPart.Move(otherOffSet);
                    otherUnitPoint += otherOffSet;
                    flag = false;
                }
                if (!flag)
                {
                    offSet = new UnitPoint(offSet.XWhole / 2.0, offSet.YWhole / 2.0);
                }
                if (Math.Abs(offSet.XWhole) < 0.001)
                {
                    offSet.XWhole = 0.0;
                }
                if (Math.Abs(offSet.YWhole) < 0.001)
                {
                    offSet.YWhole = 0.0;
                }
                if (offSet.IsZero || Math.Abs(offSet.XWhole) > Math.Abs(unitPoint.XWhole) || Math.Abs(offSet.YWhole) > Math.Abs(unitPoint.YWhole))
                {
                    break;
                }
            }
            double num = (offSet.XWhole < 0.001) ? 0.0 : offSet.XWhole;
            double stepY = (offSet.YWhole < 0.001) ? 0.0 : offSet.YWhole;
            while (flag)
            {
                offSet += new UnitPoint(num, stepY);
                if (Math.Abs(offSet.XWhole) >= Math.Abs(unitPoint.XWhole))
                {
                    offSet.XWhole = 0.0;
                }
                if (Math.Abs(offSet.YWhole) >= Math.Abs(unitPoint.YWhole))
                {
                    offSet.YWhole = 0.0;
                }
                if ((offSet.X == 0.0 && stepY == 0.0) || (offSet.Y == 0.0 && num == 0.0) || !rectangleLight.Contains(otherUnitPoint.XWhole, otherUnitPoint.YWhole))
                {
                    break;
                }
                closedShapeOuterLayer.Move(offSet);
                (offsettedPart ?? throw new UnreachableException("offsettedPart has no value.")).Move(offSet);
                otherUnitPoint += offSet;
                if (ContoursCollideWithParts(closedShapeOuterLayer, offsettedPart, camShapes, RectangleHelper.GetBoundingRectangleLight(closedShapeOuterLayer), rectangleLight))
                {
                    UnitPoint thirdOffSet = new(0.0 - offSet.XWhole, 0.0 - offSet.YWhole);
                    closedShapeOuterLayer.Move(thirdOffSet);
                    offsettedPart.Move(thirdOffSet);
                    otherUnitPoint += thirdOffSet;
                    flag = false;
                }
                if (Math.Abs(offSet.XWhole) < 0.001 && Math.Abs(offSet.YWhole) < 0.001)
                {
                    break;
                }
            }
            ManualNestingMovingCamShapeData.Offset += otherUnitPoint;
        }

        private UnitPoint SnapGroupAlongAxis(ref List<CAMShapeTool> camShapes, RectangleLight rectangleLight, int direction)
        {
            RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(camShapes);
            RectangleF otherBoundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(ShadowCopyOfCAMShapes);
            UnitPoint otherUnitPoint = new(otherBoundingRectangleIncludingBevel.Left - boundingRectangleIncludingBevel.Left, otherBoundingRectangleIncludingBevel.Top - boundingRectangleIncludingBevel.Top);
            UnitPoint unitPoint = otherUnitPoint;
            UnitPoint result = new(0.0, 0.0);
            switch (direction)
            {
                case 1:
                    otherUnitPoint = new UnitPoint(otherUnitPoint.XWhole, 0.0);
                    break;
                case 2:
                    otherUnitPoint = new UnitPoint(0.0, otherUnitPoint.YWhole);
                    break;
                default:
                    break;
            }
            bool flag = false;
            while (!flag)
            {
                flag = true;
                for (int i = 0; i < camShapes.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = camShapes[i];
                    (cAMShapeTool.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).Move(cAMShapeTool.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(cAMShapeTool.OffsettedPart.BoundingBox));
                    cAMShapeTool.OffsettedPart.Move(otherUnitPoint);
                    if (BevelShapeHelper.HasBevelCloseShape(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom) && !BevelShapeHelper.IsBevelAppliedOnEdges(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))
                    {
                        UnitPoint thirdUnitPoint = RectangleHelper.RectangleCenterPoint((cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).BoundingBox) - RectangleHelper.RectangleCenterPoint((cAMShapeTool.OffsettedPart.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).BoundingBox);
                        MoveBevelContour(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, thirdUnitPoint);
                    }
                    MoveBevelContour(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, otherUnitPoint);
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Move(otherUnitPoint);
                    MoveBevelContour(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, otherUnitPoint);
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().UpdateMeasurementsAndLocation();
                    cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
                    if (ContoursCollideWithParts(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool.OffsettedPart, secondCamShapes, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool), rectangleLight))
                    {
                        UnitPoint fourthUnitPoint = new(0.0 - otherUnitPoint.XWhole, 0.0 - otherUnitPoint.YWhole);
                        for (int j = 0; j <= i; j++)
                        {
                            CAMShapeTool camShapeTool = camShapes[j];
                            (camShapeTool.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).Move(fourthUnitPoint);
                            MoveBevelContour(camShapeTool.OffsettedPart, BevelCuttingType.Bottom, fourthUnitPoint);
                            camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Move(fourthUnitPoint);
                            MoveBevelContour(camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, fourthUnitPoint);
                            camShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().UpdateMeasurementsAndLocation();
                            camShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
                        }
                        flag = false;
                        break;
                    }
                }
                if (!flag)
                {
                    otherUnitPoint = new UnitPoint(otherUnitPoint.XWhole / 2.0, otherUnitPoint.YWhole / 2.0);
                }
                if (Math.Abs(otherUnitPoint.X) < 0.001)
                {
                    otherUnitPoint.X = 0.0;
                }
                if (Math.Abs(otherUnitPoint.Y) < 0.001)
                {
                    otherUnitPoint.Y = 0.0;
                }
                if (otherUnitPoint.IsZero || Math.Abs(otherUnitPoint.X) > Math.Abs(unitPoint.X) || Math.Abs(otherUnitPoint.Y) > Math.Abs(unitPoint.Y))
                {
                    break;
                }
            }
            result += otherUnitPoint;
            double num = (Math.Abs(otherUnitPoint.X.RoundToThreePrecision()) < 0.001) ? 0.0 : otherUnitPoint.X;
            double stepY = (Math.Abs(otherUnitPoint.Y.RoundToThreePrecision()) < 0.001) ? 0.0 : otherUnitPoint.Y;
            while (flag && (num != 0.0 || stepY != 0.0))
            {
                otherUnitPoint += new UnitPoint(num, stepY);
                if (Math.Abs(otherUnitPoint.X) >= Math.Abs(unitPoint.X))
                {
                    otherUnitPoint.X = 0.0;
                }
                if (Math.Abs(otherUnitPoint.Y) >= Math.Abs(unitPoint.Y))
                {
                    otherUnitPoint.Y = 0.0;
                }
                if ((otherUnitPoint.X == 0.0 && stepY == 0.0) || (otherUnitPoint.Y == 0.0 && num == 0.0))
                {
                    break;
                }
                for (int k = 0; k < camShapes.Count; k++)
                {
                    CAMShapeTool otherCamShapeTool = camShapes[k];
                    otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Move(otherUnitPoint);
                    (otherCamShapeTool.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).Move(otherUnitPoint);
                    MoveBevelContour(otherCamShapeTool.OffsettedPart, BevelCuttingType.Bottom, otherUnitPoint);
                    MoveBevelContour(otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, otherUnitPoint);
                    otherCamShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
                    otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().UpdateMeasurementsAndLocation();
                    if (ContoursCollideWithParts(otherCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), otherCamShapeTool.OffsettedPart, secondCamShapes, RectangleHelper.GetBoundingRectangleLightIncludingBevel(otherCamShapeTool), rectangleLight))
                    {
                        UnitPoint offSet = new(0.0 - otherUnitPoint.XWhole, 0.0 - otherUnitPoint.YWhole);
                        for (int l = 0; l <= k; l++)
                        {
                            CAMShapeTool secondCamShapeTool = camShapes[l];
                            (secondCamShapeTool.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).Move(offSet);
                            MoveBevelContour(secondCamShapeTool.OffsettedPart, BevelCuttingType.Bottom, offSet);
                            secondCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Move(offSet);
                            MoveBevelContour(secondCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, offSet);
                            secondCamShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
                            secondCamShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().UpdateMeasurementsAndLocation();
                        }
                        flag = false;
                        break;
                    }
                }
                if (flag)
                {
                    result += otherUnitPoint;
                }
                if (Math.Abs(otherUnitPoint.X) < 0.001 && Math.Abs(otherUnitPoint.Y) < 0.001)
                {
                    break;
                }
            }
            return result;
        }

        private static void MoveParts(ref List<CAMShapeTool> camShapes, UnitPoint unitPoint)
        {
            foreach (CAMShapeTool item in camShapes)
            {
                (item.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).Move(unitPoint);
                item.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint);
                MoveBevelContour(item.OffsettedPart, BevelCuttingType.Bottom, unitPoint);
                MoveBevelContour(item.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, unitPoint);
                item.OffsettedPart.UpdateMeasurementsAndLocation();
                item.UpdateMeasurementsAndLocation();
            }
        }

        private static void MoveBevelContour(CloseShapeTool closeShape, BevelCuttingType bevelCuttingType, UnitPoint unitPoint)
        {
            if (closeShape != null && BevelShapeHelper.HasBevelCloseShape(closeShape, bevelCuttingType))
            {
                switch (bevelCuttingType)
                {
                    case BevelCuttingType.Top:
                        (closeShape.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).Move(unitPoint);
                        closeShape.TopBevelCloseShape.UpdateMeasurementsAndLocation();
                        break;
                    case BevelCuttingType.Bottom:
                        (closeShape.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).Move(unitPoint);
                        closeShape.BottomBevelCloseShape.UpdateMeasurementsAndLocation();
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
        }
    }
}
