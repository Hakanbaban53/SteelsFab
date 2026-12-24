using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Nesting;
using SteelsCAM.CadCam.CAM.Sheets;
using SteelsCAM.CadCam.Shared.Canvases;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using SteelsCAM.CadCam.Shared.UndoRedo;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Commands;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.Shared.Core
{
    internal class CanvasCommandHelper(CommonCanvas wpfcommonCanvas0)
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
        private List<CompositeDimensionTool> list_1 = [];
        private List<CompositeDimensionTool> list_3 = [];
        private List<CAMShapeTool> list_6 = [];

        public List<CAMShapeTool> ShadowCopyOfCAMShapes = [];

        private List<CAMShapeTool> list_7 = [];

        private UnitPoint unitPoint_0 = UnitPoint.Empty;

        private UnitPoint unitPoint_1 = UnitPoint.Empty;

        public CommonCanvas Canvas { get; set; } = wpfcommonCanvas0;
        private static bool bool_0;

        private static List<PreparedDataShape>? list_8;

        private static Dictionary<CloseShapeTool, PreparedDataShape>? dictionary_0;

        public List<IDrawObject> LstOriginals { get; private set; } = [];

        public List<IDrawObject> LstCopy { get; private set; } = [];

        public List<CAMShapeTool> OriginalCAMShapes { get; private set; } = [];

        public List<CAMShapeTool> CopyOfCAMShapes => list_6;

        public IPartInfo? LastPartInfo { get; private set; }

        public UnitPoint OriginPoint
        {
            get => unitPoint_0; set => unitPoint_0 = value;
        }

        public UnitPoint LastPoint => unitPoint_1;

        public void Reset()
        {
            if (Canvas is CamCanvas)
            {
                OriginalCAMShapes = [];
                list_6 = [];
                ShadowCopyOfCAMShapes = [];
                list_7 = [];
            }
            LstOriginals = [];
            list_1 = [];
            LstCopy = [];
            list_3 = [];
            unitPoint_0 = new UnitPoint(0.0, 0.0);
            unitPoint_1 = new UnitPoint(0.0, 0.0);
            ManualNestingMovingCamShapeData = new MovingCamShapeData();
            Method0();
        }

        public bool HandleMouseMoveForManualNestingExtended(ref UnitPoint unitPoint3)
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
            double num2;
            if (ManualNesting.ShapeLastPosition.IsEmpty)
            {
                num = 0.0;
                num2 = 0.0;
                ManualNesting.ShapeLastPosition = new UnitPoint(num, num2);
            }
            else
            {
                num = ManualNesting.ShapeLastPosition.XWhole;
                num2 = ManualNesting.ShapeLastPosition.YWhole;
            }
            double xWhole = unitPoint3.XWhole;
            double yWhole = unitPoint3.YWhole;
            RectangleLight rectangleLight = RectangleLight.New(currentShapeShadow.CurrentLocation);
            RectangleLight sheetRectangle = ManualNesting.SheetRectangle;
            double double_ = xWhole < sheetRectangle.Left
                ? sheetRectangle.Left - rectangleLight.Left
                : (!(xWhole > sheetRectangle.Right)) ? (xWhole - num) : (sheetRectangle.Right - rectangleLight.Right);
            double double_2 = yWhole < sheetRectangle.Top
                ? sheetRectangle.Top - rectangleLight.Top
                : (!(yWhole > sheetRectangle.Bottom)) ? (yWhole - num2) : (sheetRectangle.Bottom - rectangleLight.Bottom);
            UnitPoint unitPoint = new(double_, double_2);
            if (unitPoint.IsZero)
            {
                return false;
            }
            rectangleLight.Offset(double_, double_2);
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
            if (!Smethod5(currentShape.CAMShapeParam.RequireClosedShapeOuterLayer(), currentShapeOffsetted, sheetShapes, rectangleLight, sheetRectangle))
            {
                UnitPoint unitPoint2 = new(currentShapeShadow.CurrentLocation.Left - currentShape.CurrentLocation.Left, currentShapeShadow.CurrentLocation.Top - currentShape.CurrentLocation.Top);
                currentShape.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint2);
                ManualNestingMovingCamShapeData.Offset += unitPoint2;
            }
            else
            {
                Method5(currentShape, sheetShapes, sheetRectangle);
            }
            ManualNesting.ShapeLastPosition = new UnitPoint(num + unitPoint.XWhole, num2 + unitPoint.YWhole);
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
            if (!Smethod5(currentShape.CAMShapeParam.RequireClosedShapeOuterLayer(), currentShape.CAMShapeParam.RequireClosedShapeOuterLayer(), sheetShapes, RectangleLight.New(boundingBox), ManualNesting.SheetRectangle))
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
                CAMShapeTool? cAMShapeTool = (CAMShapeTool?)Canvas.DataModel.DrawingObjects.FirstOrDefault(idrawObject_0 => idrawObject_0.Id == currentShape.Id);
                if (cAMShapeTool != null)
                {
                    cAMShapeTool.IsSelected = false;
                    cAMShapeTool.UpdateMeasurements();
                    List<CAMShapeTool> list = [.. sheetShapes.Where(camshapeTool_0 => camshapeTool_0.Id != currentShape.Id)];
                    for (int num = 0; num < list.Count; num++)
                    {
                        CAMShapeTool cAMShapeTool2 = list[num];
                        int num2 = 0;
                        while (num2 < cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.Count)
                        {
                            CloseShapeTool closeShapeTool = cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects[num2];
                            if (!closeShapeTool.IsPointInside(cAMShapeTool.CenterOfGravityPoint))
                            {
                                num2++;
                                continue;
                            }
                            goto IL_01e8;
                        }
                        continue;
                    IL_01e8:
                        cAMShapeTool.ShapeIndex = num;
                        cAMShapeTool.HoleIndex = num2;
                        break;
                    }
                    cAMShapeTool.UpdateMeasurementsAndLocation();
                }
                ManualNesting.ShapeLastPosition = UnitPoint.Empty;
                Method0();
            }
            Canvas.DoInvalidate();
            return result;
        }

        private void Method0()
        {
            ManualNestingMovingCamShapeData.Method_0();
            Smethod4();
        }

        public void ResetMoveOffsetData()
        {
            ManualNestingMovingCamShapeData.Method_1();
            Smethod4();
        }

        public static void MoveExceptOuter(CAMShapeTool camshapeTool0, UnitPoint unitPoint3)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            camshapeTool0.DrawingOffset += unitPoint3;
            camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.Move(unitPoint3);
            });
            camshapeTool0.CAMShapeParam.MarkingShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.Move(unitPoint3);
            });
            camshapeTool0.CAMShapeParam.OpenShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.Move(unitPoint3);
            });
            camshapeTool0.CAMShapeParam.CommonCutObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.Move(unitPoint3);
            });
            camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape?.Move(unitPoint3);
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                closedShapeInnerObject.TopBevelCloseShape?.Move(unitPoint3);
                closedShapeInnerObject.BottomBevelCloseShape?.Move(unitPoint3);
            }
        }

        public bool HandleMouseMoveForMove(UnitPoint unitPoint3)
        {
            if (LstOriginals.Count == 0)
            {
                return false;
            }
            double double_ = unitPoint3.X - unitPoint_1.X;
            double double_2 = unitPoint3.Y - unitPoint_1.Y;
            UnitPoint offSet = new(double_, double_2);
            unitPoint_1 = unitPoint3;
            for (int i = 0; i < LstCopy.Count; i++)
            {
                LstCopy[i].Move(offSet);
            }
            return true;
        }

        public bool HandleMouseMoveForMoveQuick(UnitPoint unitPoint3)
        {
            if (LstCopy.Count == 0)
            {
                return false;
            }
            unitPoint_1 = unitPoint3;
            return true;
        }

        public bool HandleMouseMoveCAMShapeForMoveExtended(double double0, ref UnitPoint unitPoint3)
        {
            lock (moveLock)
            {
                if (list_6.Count == 0)
                {
                    return false;
                }
                list_6.ForEach(camshapeTool_0 =>
                {
                    if (camshapeTool_0.OffsettedPart == null)
                    {
                        camshapeTool_0.OffsettedPart = camshapeTool_0.OffsetPart(double0);
                        camshapeTool_0.OffsettedPart ??= ShapeHelper.OffsetCloseShapeForMovingPartOnly(double0, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                    }
                    CloseShapeTool offsettedPart = camshapeTool_0.OffsettedPart ?? throw new InvalidOperationException("The CAM shape offset could not be created.");
                    BevelOffset.OffsetBevelCloseShape(offsettedPart, BevelCuttingType.Bottom, double0, bool3: false);
                    UnitPoint unitPoint5 = camshapeTool_0.CenterOfGravityPoint - offsettedPart.CenterOfGravityPoint;
                    offsettedPart.Move(unitPoint5);
                    Method30(offsettedPart, BevelCuttingType.Bottom, unitPoint5);
                    camshapeTool_0.UpdateMeasurementsAndLocation();
                    offsettedPart.UpdateMeasurementsAndLocation();
                });
                ShadowCopyOfCAMShapes.ForEach(camshapeTool_0 =>
                {
                    if (camshapeTool_0.OffsettedPart == null)
                    {
                        camshapeTool_0.OffsettedPart = camshapeTool_0.OffsetPart(double0);
                        camshapeTool_0.OffsettedPart ??= ShapeHelper.OffsetCloseShapeForMovingPartOnly(double0, camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer());
                    }
                    CloseShapeTool offsettedPart = camshapeTool_0.OffsettedPart ?? throw new InvalidOperationException("The CAM shape offset could not be created.");
                    BevelOffset.OffsetBevelCloseShape(offsettedPart, BevelCuttingType.Bottom, double0, bool3: false);
                    UnitPoint unitPoint5 = camshapeTool_0.CenterOfGravityPoint - offsettedPart.CenterOfGravityPoint;
                    offsettedPart.Move(unitPoint5);
                    Method30(offsettedPart, BevelCuttingType.Bottom, unitPoint5);
                    camshapeTool_0.UpdateMeasurementsAndLocation();
                    offsettedPart.UpdateMeasurementsAndLocation();
                });
                CamCanvas sheetRectange = (CamCanvas)Canvas;
                RectangleLight rectangleLight = SetSheetRectange(sheetRectange);
                double xWhole = unitPoint3.XWhole;
                double yWhole = unitPoint3.YWhole;
                double left = rectangleLight.Left;
                double right = rectangleLight.Right;
                RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(ShadowCopyOfCAMShapes);
                double double_1 = unitPoint3.X < left
                    ? left - boundingRectangleLightCachedIncludingBevel.Left
                    : (!(xWhole > right)) ? (xWhole - unitPoint_1.X) : (right - boundingRectangleLightCachedIncludingBevel.Right);
                double top = rectangleLight.Top;
                double bottom = rectangleLight.Bottom;
                double double_2 = yWhole < top
                    ? top - boundingRectangleLightCachedIncludingBevel.Top
                    : (!(yWhole > bottom)) ? (yWhole - unitPoint_1.Y) : (bottom - boundingRectangleLightCachedIncludingBevel.Bottom);
                UnitPoint unitPoint = new(double_1, double_2);
                if (unitPoint.IsZero)
                {
                    return false;
                }
                boundingRectangleLightCachedIncludingBevel.Offset(unitPoint.XWhole, unitPoint.YWhole);
                Method28(ref ShadowCopyOfCAMShapes, unitPoint);
                ManualNestingMovingCamShapeData.ShadowOffset += unitPoint;
                unitPoint_1.XWhole += unitPoint.XWhole;
                unitPoint_1.YWhole += unitPoint.YWhole;
                boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(ShadowCopyOfCAMShapes);
                if (boundingRectangleLightCachedIncludingBevel.Left.RoundToThreePrecision() < rectangleLight.Left.RoundToThreePrecision() || boundingRectangleLightCachedIncludingBevel.Right.RoundToThreePrecision() > rectangleLight.Right.RoundToThreePrecision())
                {
                    UnitPoint unitPoint2 = new(0.0 - unitPoint.XWhole, 0.0);
                    Method28(ref ShadowCopyOfCAMShapes, unitPoint2);
                    ManualNestingMovingCamShapeData.ShadowOffset += unitPoint2;
                    unitPoint_1.XWhole += unitPoint2.XWhole;
                    unitPoint_1.YWhole += unitPoint2.YWhole;
                    unitPoint.XWhole = 0.0;
                }
                if (boundingRectangleLightCachedIncludingBevel.Top.RoundToThreePrecision() < rectangleLight.Top.RoundToThreePrecision() || boundingRectangleLightCachedIncludingBevel.Bottom.RoundToThreePrecision() > rectangleLight.Bottom.RoundToThreePrecision())
                {
                    UnitPoint verticalCorrection = new(0.0, 0.0 - unitPoint.YWhole);
                    Method28(ref ShadowCopyOfCAMShapes, verticalCorrection);
                    ManualNestingMovingCamShapeData.ShadowOffset += verticalCorrection;
                    unitPoint_1.XWhole += verticalCorrection.XWhole;
                    unitPoint_1.YWhole += verticalCorrection.YWhole;
                    unitPoint.YWhole = 0.0;
                }
                bool flag = false;
                boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(ShadowCopyOfCAMShapes);
                foreach (CAMShapeTool shadowCopyOfCAMShape in ShadowCopyOfCAMShapes)
                {
                    CloseShapeTool offsettedPart = shadowCopyOfCAMShape.OffsettedPart ?? throw new InvalidOperationException("The CAM shape offset could not be created.");
                    if (Smethod5(shadowCopyOfCAMShape.CAMShapeParam.RequireClosedShapeOuterLayer(), offsettedPart, list_7, boundingRectangleLightCachedIncludingBevel, rectangleLight))
                    {
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    RectangleLight boundingRectangleLightCachedIncludingBevel2 = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list_6);
                    UnitPoint unitPoint4 = new(boundingRectangleLightCachedIncludingBevel.Left - boundingRectangleLightCachedIncludingBevel2.Left, boundingRectangleLightCachedIncludingBevel.Top - boundingRectangleLightCachedIncludingBevel2.Top);
                    if (!Method_1(ref list_6, unitPoint4, rectangleLight))
                    {
                        return false;
                    }
                    ManualNestingMovingCamShapeData.Offset += unitPoint4;
                }
                else
                {
                    ManualNestingMovingCamShapeData.Offset += Method3(ref list_6, rectangleLight);
                }
                return true;
            }
        }

        private bool Method_1(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3, RectangleLight rectangleLight_0)
        {
            bool result = true;
            for (int i = 0; i < list_9.Count; i++)
            {
                CAMShapeTool cAMShapeTool = list_9[i];
                CloseShapeTool offsettedPart = cAMShapeTool.OffsettedPart ?? throw new InvalidOperationException("The CAM shape offset could not be created.");
                offsettedPart.Move(unitPoint_3);
                Method30(offsettedPart, BevelCuttingType.Bottom, unitPoint_3);
                cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint_3);
                Method30(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, unitPoint_3);
                offsettedPart.UpdateMeasurementsAndLocation();
                cAMShapeTool.UpdateMeasurementsAndLocation();
                if (Smethod5(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool), rectangleLight_0))
                {
                    UnitPoint unitPoint = new(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
                    for (int j = 0; j <= i; j++)
                    {
                        CAMShapeTool cAMShapeTool2 = list_9[j];
                        CloseShapeTool offsettedPart2 = cAMShapeTool2.OffsettedPart ?? throw new InvalidOperationException("The CAM shape offset could not be created.");
                        offsettedPart2.Move(unitPoint);
                        Method30(offsettedPart2, BevelCuttingType.Bottom, unitPoint);
                        cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint);
                        Method30(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, unitPoint_3);
                        cAMShapeTool2.UpdateMeasurementsAndLocation();
                        offsettedPart2.UpdateMeasurementsAndLocation();
                    }
                    result = false;
                    break;
                }
            }
            return result;
        }

        private UnitPoint Method3(ref List<CAMShapeTool> list_9, RectangleLight rectangleLight_0)
        {
            UnitPoint unitPoint = new(0.0, 0.0);
            unitPoint += Method26(ref list_9, rectangleLight_0, 0);
            unitPoint += Method26(ref list_9, rectangleLight_0, 1);
            return unitPoint + Method26(ref list_9, rectangleLight_0, 2);
        }

        private void Method5(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_9, RectangleLight rectangleLight_0)
        {
            Method24(camshapeTool_0, list_9, rectangleLight_0, 0);
            Method24(camshapeTool_0, list_9, rectangleLight_0, 1);
            Method24(camshapeTool_0, list_9, rectangleLight_0, 2);
        }

        public void HandleCancelMove()
        {
            Method7();
        }

        private void Method7()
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
                    foreach (CAMShapeTool item2 in OriginalCAMShapes)
                    {
                        Canvas.DataModel.AddObjectToSelectedList(item2);
                    }
                    OriginalCAMShapes.Clear();
                    OriginalCAMShapes = [];
                    foreach (CAMShapeTool item3 in list_6)
                    {
                        Canvas.DataModel.DeleteObject(item3);
                    }
                    list_6.Clear();
                    list_6 = [];
                    foreach (CAMShapeTool shadowCopyOfCAMShape in ShadowCopyOfCAMShapes)
                    {
                        Canvas.DataModel.DeleteObject(shadowCopyOfCAMShape);
                    }
                    ShadowCopyOfCAMShapes.Clear();
                    ShadowCopyOfCAMShapes = [];
                    Method0();
                    break;
                case CommonEnums.CanvasType.Static:
                case CommonEnums.CanvasType.Preview:
                default:
                    break;
            }
            list_1 = [];
            list_3 = [];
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
            list_7.Clear();
            list_7 = [];
            DimensionUpdateHelper.ClearOriginalCloneObjectMapping();
        }

        public void HandleMouseDownForMove(UnitPoint unitPoint3, CommonEnums.ECommandType eCommandType0)
        {
            if (eCommandType0 == CommonEnums.ECommandType.Copy)
            {
                if (LstCopy.Count == 0)
                {
                    Method13(unitPoint3);
                }
                else
                {
                    Method16(unitPoint3);
                }
            }
            else if (LstOriginals.Count == 0)
            {
                Method9(unitPoint3);
            }
            else
            {
                Method_12(unitPoint3);
            }
        }

        private void Method9(UnitPoint unitPoint_3)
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
                    List<CompositeDimensionTool> list2 = DimensionHelper.FindAssociatedDimensions(item, allDimensionShapes);
                    if (list2.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (CompositeDimensionTool item2 in list2)
                    {
                        _ = dictionary.Add(item2);
                    }
                }
                if (!dictionary.IsNullOrEmpty())
                {
                    list_1.AddRange(dictionary);
                    dictionary.Clear();
                }
            }
            if (Canvas.DataModel.TemporaryLayer.LayerGeometry is not TemporaryLayerGeometry temporaryLayerGeometry)
            {
                throw new InvalidOperationException("The temporary layer does not contain drawing geometry.");
            }
            temporaryLayerGeometry.ImportObjects(LstCopy);
            unitPoint_0 = unitPoint_3;
            unitPoint_1 = unitPoint_3;
        }

        private void Method_12(UnitPoint unitPoint_3)
        {
            double double_ = unitPoint_3.X - unitPoint_0.X;
            double double_2 = unitPoint_3.Y - unitPoint_0.Y;
            UnitPoint offSet = new(double_, double_2);
            Canvas.DataModel.ClearTemporaryLayer();
            foreach (IDrawObject item in LstOriginals)
            {
                item.Move(offSet);
                item.UpdateInRTree();
                Canvas.DataModel.AddObjectToSelectedList(item);
            }
            foreach (CompositeDimensionTool item2 in list_1)
            {
                item2.MoveDimension(offSet);
                item2.UpdateInRTree();
            }
            Canvas.DataModel.UpdateRTree();
            Canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            Canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMove(offSet, LstOriginals));
            if (!list_1.IsNullOrEmpty())
            {
                Canvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveCompositeDimension(offSet, list_1));
            }
            Canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            LstOriginals = [];
            list_1 = [];
            LstCopy = [];
        }

        private void Method13(UnitPoint unitPoint_3)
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
                    List<CompositeDimensionTool> list2 = DimensionHelper.FindAssociatedDimensions(item, allDimensionShapes);
                    if (list2.IsNullOrEmpty())
                    {
                        continue;
                    }
                    foreach (CompositeDimensionTool item2 in list2)
                    {
                        _ = dictionary.Add(item2);
                    }
                }
                if (!dictionary.IsNullOrEmpty())
                {
                    list_3.AddRange(dictionary);
                    dictionary.Clear();
                    dictionary = [];
                }
            }
            LstCopy.ForEach(idrawObject_0 =>
            {
                idrawObject_0.IsSelected = false;
            });
            if (Canvas.DataModel.TemporaryLayer.LayerGeometry is not TemporaryLayerGeometry temporaryLayerGeometry)
            {
                throw new InvalidOperationException("The temporary layer does not contain drawing geometry.");
            }
            temporaryLayerGeometry.ImportObjects(LstCopy);
            unitPoint_0 = unitPoint_3;
            unitPoint_1 = unitPoint_3;
        }

        private void Method16(UnitPoint unitPoint_3)
        {
            double double_ = unitPoint_3.X - unitPoint_0.X;
            double double_2 = unitPoint_3.Y - unitPoint_0.Y;
            UnitPoint offSet = new(double_, double_2);
            Dictionary<IDrawObject, IDrawObject> dictionary = [];
            Dictionary<IDrawObject, IDrawObject> dictionary2 = [];
            Dictionary<CompositeDimensionTool, CompositeDimensionTool> dictionary3 = [];
            for (int i = 0; i < LstCopy.Count; i++)
            {
                IDrawObject drawObject = LstCopy[i];
                IDrawObject drawObject2 = drawObject.Clone();
                drawObject2.Move(offSet);
                drawObject2.IsSelected = false;
                if (drawObject.ObjectType == CommonEnums.EShape.Image)
                {
                    dictionary2.Add(drawObject, drawObject2);
                }
                else
                {
                    dictionary.Add(drawObject, drawObject2);
                }
            }
            if (!list_3.IsNullOrEmpty())
            {
                foreach (KeyValuePair<IDrawObject, IDrawObject> item in dictionary2)
                {
                    List<CompositeDimensionTool> list = DimensionHelper.FindAssociatedDimensions(item.Key, list_3);
                    if (list.IsNullOrEmpty())
                    {
                        continue;
                    }
                    IDrawObject value = item.Value;
                    foreach (CompositeDimensionTool item2 in list)
                    {
                        if (dictionary3.TryGetValue(item2, out CompositeDimensionTool? value2))
                        {
                            value2.UpdateOwnerObject(item.Key, value);
                            continue;
                        }
                        value2 = (CompositeDimensionTool)item2.Clone();
                        value2.MoveDimension(offSet);
                        value2.UpdateOwnerObject(item.Key, value);
                        dictionary3.Add(item2, value2);
                    }
                }
                foreach (KeyValuePair<IDrawObject, IDrawObject> item3 in dictionary)
                {
                    List<CompositeDimensionTool> list2 = DimensionHelper.FindAssociatedDimensions(item3.Key, list_3);
                    if (list2.IsNullOrEmpty())
                    {
                        continue;
                    }
                    IDrawObject value3 = item3.Value;
                    foreach (CompositeDimensionTool item4 in list2)
                    {
                        if (dictionary3.TryGetValue(item4, out CompositeDimensionTool? value4))
                        {
                            value4.UpdateOwnerObject(item3.Key, value3);
                            continue;
                        }
                        value4 = (CompositeDimensionTool)item4.Clone();
                        value4.MoveDimension(offSet);
                        value4.UpdateOwnerObjects(item3.Key, value3);
                        dictionary3.Add(item4, value4);
                    }
                }
            }
            Canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            if (!dictionary2.IsNullOrEmpty())
            {
                Canvas.DataModel.AddObjects(Canvas.DataModel.ImageLayer, [.. dictionary2.Values]);
            }
            if (!dictionary.IsNullOrEmpty())
            {
                Canvas.DataModel.AddObjects(Canvas.DataModel.ActiveLayer, [.. dictionary.Values]);
            }
            if (!dictionary3.IsNullOrEmpty())
            {
                Canvas.DataModel.AddObjects(Canvas.DataModel.DimensionLayer, [.. dictionary3.Values.Cast<IDrawObject>()]);
            }
            Canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
        }

        public bool HandleMouseDownForMoveCAMShapesExtended(IReadOnlyList<IDrawObject> list9, ref UnitPoint unitPoint3, CommonEnums.ECommandType eCommandType0, IPartInfo? ipartInfo1 = null)
        {
            ArgumentNullException.ThrowIfNull(list9);
            bool result = false;
            if (ipartInfo1 != null)
            {
                LastPartInfo = ipartInfo1;
            }
            if (OriginalCAMShapes.Count == 0)
            {
                Method18(eCommandType0, unitPoint3, list9);
            }
            else if (!Method19())
            {
                list_6.ForEach(camshapeTool_0 =>
                {
                    MoveExceptOuter(camshapeTool_0, ManualNestingMovingCamShapeData.Offset);
                    camshapeTool_0.UpdateMeasurementsAndLocation();
                });
                ShadowCopyOfCAMShapes.ForEach(camshapeTool_0 =>
                {
                    MoveExceptOuter(camshapeTool_0, ManualNestingMovingCamShapeData.ShadowOffset);
                    camshapeTool_0.UpdateMeasurementsAndLocation();
                });
                result = true;
                if (eCommandType0 is CommonEnums.ECommandType.Copy or CommonEnums.ECommandType.GroupObjects or CommonEnums.ECommandType.ConnectObjects)
                {
                    Method21(eCommandType0, unitPoint3);
                }
                if (eCommandType0 == CommonEnums.ECommandType.Move)
                {
                    Method20();
                }
                if (eCommandType0 != CommonEnums.ECommandType.Copy)
                {
                    OriginalCAMShapes.Clear();
                    list_1 = [];
                    list_3 = [];
                    foreach (CAMShapeTool item in list_6)
                    {
                        Canvas.DataModel.DeleteObject(item);
                    }
                    foreach (CAMShapeTool shadowCopyOfCAMShape in ShadowCopyOfCAMShapes)
                    {
                        Canvas.DataModel.DeleteObject(shadowCopyOfCAMShape);
                    }
                    list_7.Clear();
                }
                IEnumerable<CAMShapeTool> ienumerable_0 = Canvas.DataModel.SelectedObjects.OfType<CAMShapeTool>();
                IEnumerable<CAMShapeTool> enumerable = ienumerable_0.Where(camshapeTool_0 => ienumerable_0.Count(cAMShapeTool => cAMShapeTool.UniqueID == camshapeTool_0.UniqueID) > 1).Distinct(new CAMShapeIDComparer());
                foreach (CAMShapeTool item2 in enumerable)
                {
                    Canvas.DataModel.DeleteObject(item2);
                }
                Method0();
            }
            return result;
        }

        public bool HandleMouseDownForMoveCAMShapesAcrossSheetsExtended(ref UnitPoint unitPoint3, CommonEnums.ECommandType eCommandType0, CrossSheetCommands crossSheetCommands0, CamCanvas wpfcamCanvas0)
        {
            UnitPoint unitPoint = unitPoint3;
            bool result = false;
            if (OriginalCAMShapes.Count == 0)
            {
                ArgumentNullException.ThrowIfNull(crossSheetCommands0);
                foreach (CAMShapeTool shape in crossSheetCommands0.Shapes)
                {
                    OriginalCAMShapes.Add(shape);
                    CAMShapeTool cAMShapeTool = (CAMShapeTool)shape.Clone();
                    list_6.Add(cAMShapeTool);
                    Canvas.DataModel.AddObject(cAMShapeTool);
                }
                foreach (IDrawObject drawingObject in Canvas.DataModel.DrawingObjects)
                {
                    if (drawingObject is CAMShapeTool && !drawingObject.IsSelected)
                    {
                        list_7.Add((CAMShapeTool)drawingObject.Clone());
                    }
                    if (Canvas.CommandType == CommonEnums.ECommandType.Copy)
                    {
                        list_7.AddRange(OriginalCAMShapes);
                    }
                }
                unitPoint_0 = unitPoint;
                unitPoint_1 = unitPoint;
            }
            else
            {
                double double_ = unitPoint.X - unitPoint_0.X;
                double double_2 = unitPoint.Y - unitPoint_0.Y;
                UnitPoint offset = new(double_, double_2);
                bool flag = false;
                if (list_7.Count > 0)
                {
                    RectangleLight boundingRectangleLight = RectangleHelper.GetBoundingRectangleLight(list_6);
                    RectangleLight rectangleLight_ = SetSheetRectange(wpfcamCanvas0);
                    foreach (CAMShapeTool item in list_6)
                    {
                        if (item.OffsettedPart == null)
                        {
                            Configuration configuration = Configuration.GetConfiguration();
                            double double_3 = configuration.DistanceBetweenShapes + (configuration.CuttingOffset / 2.0);
                            item.OffsettedPart = item.OffsetPart(double_3);
                        }
                        if (item.OffsettedPart is not { } offsettedPart)
                        {
                            throw new InvalidOperationException("The CAM shape offset could not be created.");
                        }
                        offsettedPart.UpdateShapeLocation();
                        if (flag = Smethod1(offsettedPart, list_7, boundingRectangleLight, rectangleLight_))
                        {
                            break;
                        }
                    }
                }
                if (!flag)
                {
                    result = true;
                    if (eCommandType0 == CommonEnums.ECommandType.Copy)
                    {
                        Canvas.DataModel.CopyObjects(offset, OriginalCAMShapes.ConvertAll((Converter<CAMShapeTool, IDrawObject>)(camshapeTool_0 => camshapeTool_0)));
                    }
                    if (eCommandType0 == CommonEnums.ECommandType.Move)
                    {
                        foreach (CAMShapeTool item2 in list_6)
                        {
                            item2.IsSelected = false;
                            Canvas.DataModel.AddObject(item2);
                            item2.UpdateShapeLocation();
                        }
                    }
                    OriginalCAMShapes.Clear();
                    list_6.Clear();
                    list_7.Clear();
                    IEnumerable<CAMShapeTool> ienumerable_0 = Canvas.DataModel.DrawingObjects.OfType<CAMShapeTool>();
                    IEnumerable<CAMShapeTool> enumerable = ienumerable_0.Where(camshapeTool_0 => ienumerable_0.Count(cAMShapeTool2 => cAMShapeTool2.UniqueID == camshapeTool_0.UniqueID) > 1).Distinct(new CAMShapeIDComparer());
                    foreach (CAMShapeTool item3 in enumerable)
                    {
                        Canvas.DataModel.DeleteObject(item3);
                    }
                    if (crossSheetCommands0 != null)
                    {
                        crossSheetCommands0.OperationStatus = CrossSheetCommands.Status.Completed;
                    }
                    Canvas.SetCommand(CommonEnums.ECommandType.Select);
                }
            }
            Canvas.DoInvalidate();
            return result;
        }

        private void Method18(CommonEnums.ECommandType eCommandType_0, UnitPoint unitPoint_3, IReadOnlyList<IDrawObject> list_9)
        {
            list_6.ForEach(Canvas.DataModel.DeleteObject);
            ShadowCopyOfCAMShapes.ForEach(Canvas.DataModel.DeleteObject);
            list_7.Clear();
            list_6.Clear();
            ShadowCopyOfCAMShapes.Clear();
            ManualNestingMovingCamShapeData.Method_1();
            for (int i = 0; i < list_9.Count; i++)
            {
                IDrawObject drawObject = list_9[i];
                if (drawObject is not CAMShapeTool cAMShapeTool)
                {
                    continue;
                }
                CAMShapeTool cAMShapeTool2 = cAMShapeTool.Clone() as CAMShapeTool ?? throw new InvalidOperationException("The CAM shape clone has an unexpected type.");
                CAMShapeTool cAMShapeTool3 = cAMShapeTool.Clone() as CAMShapeTool ?? throw new InvalidOperationException("The CAM shape clone has an unexpected type.");
                cAMShapeTool3.IsShadowShape = true;
                List<CompositeDimensionTool> list = DimensionHelper.FindAssociatedDimensions(Canvas, cAMShapeTool);
                if (!list.IsNullOrEmpty())
                {
                    for (int j = 0; j < list.Count; j++)
                    {
                        CompositeDimensionTool dimensionToolV = list[j];
                        int num = list_1.IndexOf(dimensionToolV);
                        if (num < 0)
                        {
                            CompositeDimensionTool dimensionToolV2 = (CompositeDimensionTool)dimensionToolV.Clone();
                            dimensionToolV2.UpdateOwnerObject(cAMShapeTool, cAMShapeTool2);
                            list_1.Add(dimensionToolV);
                            list_3.Add(dimensionToolV2);
                        }
                        else
                        {
                            list_3.ElementAtOrDefault(num)?.UpdateOwnerObject(cAMShapeTool, cAMShapeTool2);
                        }
                    }
                }
                OriginalCAMShapes.Add(cAMShapeTool);
                list_6.Add(cAMShapeTool2);
                ShadowCopyOfCAMShapes.Add(cAMShapeTool3);
                Canvas.DataModel.AddObject(Canvas.DataModel.TemporaryLayer, cAMShapeTool2);
                Canvas.DataModel.AddObject(Canvas.DataModel.TemporaryLayer, cAMShapeTool3);
            }
            for (int k = 0; k < Canvas.DataModel.DrawingObjects.Count; k++)
            {
                IDrawObject drawObject2 = Canvas.DataModel.DrawingObjects[k];
                if (drawObject2 is CAMShapeTool && !drawObject2.IsSelected)
                {
                    list_7.Add((CAMShapeTool)drawObject2.Clone());
                }
            }
            if (eCommandType_0 == CommonEnums.ECommandType.Copy)
            {
                list_7.AddRange(OriginalCAMShapes);
            }
            unitPoint_0 = unitPoint_3;
            unitPoint_1 = unitPoint_3;
            ManualNestingMovingCamShapeData.MovingStartPoint = unitPoint_3;
        }

        private bool Method19()
        {
            if (list_7.IsNullOrEmpty())
            {
                return false;
            }
            RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list_6);
            RectangleLight rectangleLight_ = SetSheetRectange(Canvas);
            int num = 0;
            while (true)
            {
                if (num < list_6.Count)
                {
                    CAMShapeTool cAMShapeTool = list_6[num];
                    if (cAMShapeTool.OffsettedPart == null)
                    {
                        Configuration configuration = Configuration.GetConfiguration();
                        double double_ = configuration.DistanceBetweenShapes + (configuration.CuttingOffset / 2.0);
                        cAMShapeTool.OffsettedPart = cAMShapeTool.OffsetPart(double_);
                        if (cAMShapeTool.OffsettedPart is { } newlyCreatedOffset)
                        {
                            BevelOffset.OffsetBevelCloseShape(newlyCreatedOffset, BevelCuttingType.Bottom, double_, bool3: false);
                        }
                    }
                    if (cAMShapeTool.OffsettedPart is { } offsettedPart)
                    {
                        offsettedPart.UpdateMeasurementsAndLocation();
                        if (Smethod5(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), offsettedPart, list_7, boundingRectangleLightCachedIncludingBevel, rectangleLight_))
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

        private void Method20()
        {
            CamCanvas wPFCamCanvas = Canvas as CamCanvas ?? throw new InvalidOperationException("This operation requires a CAM canvas.");
            List<CAMShapeTool> list = [.. OriginalCAMShapes.Cast<CAMShapeTool>()];
            Canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(RectangleHelper.GetBoundingRectangleIncludingBevel(OriginalCAMShapes));
            double num = list_6[0].RotationAngle - OriginalCAMShapes[0].RotationAngle;
            if (num.Round(1) != 0.0)
            {
                RotationHelper.RotateParts(wPFCamCanvas, list, num, unitPoint, bool0: true);
            }
            RectangleLight boundingRectangleLightCachedIncludingBevel = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list_6);
            RectangleLight boundingRectangleLightCachedIncludingBevel2 = RectangleHelper.GetBoundingRectangleLightCachedIncludingBevel(list.Select(camshapeTool_0 => camshapeTool_0).ToList());
            UnitPoint offSet = new(boundingRectangleLightCachedIncludingBevel.Left - boundingRectangleLightCachedIncludingBevel2.Left, boundingRectangleLightCachedIncludingBevel.Top - boundingRectangleLightCachedIncludingBevel2.Top);
            for (int num2 = 0; num2 < list.Count; num2++)
            {
                CAMShapeTool cAMShapeTool = list[num2];
                List<CompositeDimensionTool> list2 = DimensionHelper.FindAssociatedDimensions(cAMShapeTool, list_1);
                if (!list2.IsNullOrEmpty())
                {
                    for (int num3 = 0; num3 < list2.Count; num3++)
                    {
                        CompositeDimensionTool dimensionToolV = list2[num3];
                        dimensionToolV.MoveDimension(offSet);
                        wPFCamCanvas.DataModel.UndoRedoBuffer.AddCommand(new UndoRedoMoveDimensionSingle(offSet, dimensionToolV.Id));
                        dimensionToolV.UpdateInRTree();
                        _ = list_1.Remove(dimensionToolV);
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

        private void Method21(CommonEnums.ECommandType eCommandType_0, UnitPoint unitPoint_3)
        {
            double double_ = unitPoint_1.X - unitPoint_0.X;
            double double_2 = unitPoint_1.Y - unitPoint_0.Y;
            UnitPoint offSet = new(double_, double_2);
            CommonCutBySelectionCommand.UpdateCommonCutGroupID(list_6);
            MoveCommand? moveCommand = null;
            bool flag = false;
            double degree = 0.0;
            UnitPoint referencePoint = UnitPoint.Empty;
            CAMShapeTool? cAMShapeTool = OriginalCAMShapes.FirstOrDefault();
            CAMShapeTool? cAMShapeTool2 = list_6.FirstOrDefault();
            if (cAMShapeTool != null && cAMShapeTool2 != null && cAMShapeTool.RotationAngle != cAMShapeTool2.RotationAngle)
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
                    UnitPoint unitPoint2 = new(unitPoint_3.X - mousePointAtTypeOfRotation.X, unitPoint_3.Y - mousePointAtTypeOfRotation.Y);
                    referencePoint += unitPoint2;
                    referencePoint += unitPoint;
                }
            }
            List<CompositeDimensionTool> list = [];
            Canvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            for (int i = 0; i < list_6.Count; i++)
            {
                CAMShapeTool cAMShapeTool3 = list_6[i];
                CAMShapeTool cAMShapeTool4 = ShadowCopyOfCAMShapes[i];
                cAMShapeTool3.UpdateMeasurementsAndLocation();
                cAMShapeTool4.UpdateMeasurementsAndLocation();
                CAMShapeTool cAMShapeTool5 = (CAMShapeTool)cAMShapeTool3.Clone();
                if (eCommandType_0 == CommonEnums.ECommandType.Copy)
                {
                    List<CompositeDimensionTool> list2 = DimensionHelper.FindAssociatedDimensions(cAMShapeTool3, list_3);
                    if (!list2.IsNullOrEmpty())
                    {
                        for (int j = 0; j < list2.Count; j++)
                        {
                            CompositeDimensionTool dimensionToolV = list2[j];
                            List<CompositeDimensionTool> list3 = DimensionHelper.FindAssociatedDimensions(cAMShapeTool3, list);
                            if (list3.IsNullOrEmpty())
                            {
                                dimensionToolV.MoveDimension(offSet);
                                if (flag)
                                {
                                    dimensionToolV.RotateDimension(degree, referencePoint);
                                }
                                CompositeDimensionTool dimensionToolV2 = (CompositeDimensionTool)dimensionToolV.Clone();
                                dimensionToolV2.UpdateOwnerObject(cAMShapeTool3, cAMShapeTool5);
                                list.Add(dimensionToolV2);
                            }
                            else
                            {
                                for (int k = 0; k < list3.Count; k++)
                                {
                                    list3[k].UpdateOwnerObject(cAMShapeTool3, cAMShapeTool5);
                                }
                            }
                            cAMShapeTool3.IsRotateObject = false;
                            cAMShapeTool5.IsRotateObject = false;
                        }
                    }
                }
                cAMShapeTool5.IsSelected = false;
                Canvas.DataModel.AddObject(Canvas.DataModel.ActiveLayer, cAMShapeTool5);
            }
            if (!list.IsNullOrEmpty())
            {
                Canvas.DataModel.AddObjects(Canvas.DataModel.DimensionLayer, [.. list.Cast<IDrawObject>()]);
            }
            Canvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            list.Clear();
            int num = Canvas.DataModel.ActiveDrawingObjects.Count - list_6.Count;
            for (int l = num; l < Canvas.DataModel.ActiveDrawingObjects.Count; l++)
            {
                list_7.Add((CAMShapeTool)Canvas.DataModel.ActiveDrawingObjects[l]);
            }
            unitPoint_0 = unitPoint_1;
            if (moveCommand != null)
            {
                moveCommand.RotationAngle = 0.0;
                moveCommand.RotationReferencePoint = UnitPoint.Empty;
                moveCommand.MousePointAtTypeOfRotation = UnitPoint.Empty;
            }
        }

        public static RectangleLight SetSheetRectange(CommonCanvas wpfcommonCanvas0)
        {
            ArgumentNullException.ThrowIfNull(wpfcommonCanvas0);
            double double_ = wpfcommonCanvas0.CanvasRect.X + wpfcommonCanvas0.ConfigurationSettings.SheetLeftMargin;
            double double_2 = wpfcommonCanvas0.CanvasRect.Y + wpfcommonCanvas0.ConfigurationSettings.SheetTopMargin;
            double double_3 = wpfcommonCanvas0.CanvasRect.Width - wpfcommonCanvas0.ConfigurationSettings.SheetLeftMargin - wpfcommonCanvas0.ConfigurationSettings.SheetRightMargin;
            double double_4 = wpfcommonCanvas0.CanvasRect.Height - wpfcommonCanvas0.ConfigurationSettings.SheetBottomMargin - wpfcommonCanvas0.ConfigurationSettings.SheetTopMargin;
            return RectangleLight.New(double_, double_2, double_3, double_4);
        }

        private static bool Smethod1(CloseShapeTool closeShapeTool_0, List<CAMShapeTool>? list_9, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1)
        {
            if (!Utils.IsInsideSheet(rectangleLight_0, rectangleLight_1))
            {
                return true;
            }
            if (list_9 == null)
            {
                return false;
            }
            List<CAMShapeTool> list = [];
            for (int i = 0; i < list_9.Count; i++)
            {
                list.Add(list_9[i]);
            }
            for (int j = 0; j < list.Count; j++)
            {
                CAMShapeTool cAMShapeTool = list[j];
                bool flag;
                ManualNestingCollisionResult manualNestingCollisionResult = (flag = cAMShapeTool.BoundingArea < closeShapeTool_0.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(closeShapeTool_0, cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer()) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersects(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), closeShapeTool_0);
                switch (manualNestingCollisionResult.IntersectionResult)
                {
                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                        if (!flag)
                        {
                            bool flag2 = false;
                            for (int k = 0; k < cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Count; k++)
                            {
                                CloseShapeTool closeShapeTool = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects[k];
                                ManualNestingCollisionResult manualNestingCollisionResult2 = (flag = closeShapeTool.BoundingArea < closeShapeTool_0.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(closeShapeTool_0, closeShapeTool) : ShapeIntersectionRemovalHelper.ManualNestingInsideCloseShapeIntersects(closeShapeTool, closeShapeTool_0);
                                switch (manualNestingCollisionResult2.IntersectionResult)
                                {
                                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                                        if (!flag)
                                        {
                                            _ = list.Remove(cAMShapeTool);
                                            j = -1;
                                            flag2 = true;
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
                                if (flag2)
                                {
                                    break;
                                }
                            }
                            if (!flag2)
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

        public bool HandleMouseDown(UnitPoint unitPoint3, ref bool bool1)
        {
            bool1 = false;
            if (Canvas.DataModel.SelectedCount > 0)
            {
                foreach (IDrawObject selectedObject in Canvas.DataModel.SelectedObjects)
                {
                    int editPoint = selectedObject.GetEditPoint(Canvas, unitPoint3);
                    if (editPoint < 0)
                    {
                        Canvas.DataModel.ObjectToEdit = null;
                        continue;
                    }
                    Canvas.DataModel.ObjectToEdit = selectedObject;
                    selectedObject.PointToDraw = editPoint;
                    bool1 = true;
                    Canvas.DoInvalidate();
                    return true;
                }
            }
            return false;
        }

        public void HandleRotate(double double0, UnitPoint unitPoint3)
        {
            HandleRotate(double0, unitPoint3, Canvas.DataModel.SelectedObjects);
            Canvas.DataModel.SetUndoRedoRotatedShapes([.. Canvas.DataModel.SelectedObjects.Select(idrawObject_0 => (idrawObject_0 is not CAMShapeTool camShape) ? idrawObject_0.Id : camShape.UniqueID)], double0, unitPoint3);
        }

        public void HandleRotate(double double0, UnitPoint unitPoint3, IEnumerable<IDrawObject> ienumerable0)
        {
            ArgumentNullException.ThrowIfNull(ienumerable0);
            foreach (IDrawObject item in ienumerable0)
            {
                bool flag = true;
                item.RotateShape(double0, unitPoint3);
                if (Canvas is CamCanvas && item is CAMShapeTool cAMShape)
                {
                    flag = Method22(double0, unitPoint3, cAMShape);
                }
                if (!flag)
                {
                    item.RotateShape(0.0 - double0, unitPoint3);
                }
            }
        }

        private bool Method22(double double_0, UnitPoint unitPoint_3, CAMShapeTool camshapeTool_0)
        {
            bool result = true;
            if (Canvas is CamCanvas wPFCamCanvas)
            {
                result = wPFCamCanvas.ToolPath.RotateLeadPoint(camshapeTool_0, double_0, unitPoint_3, wPFCamCanvas);
            }
            return result;
        }

        public static void HandleFlipForCAMWithoutIntersection(List<IDrawObject> list9, CommonEnums.EFlipType eFlipType0)
        {
            ArgumentNullException.ThrowIfNull(list9);
            if (list9.Count > 0)
            {
                FlipSelectedCAMShapes(list9, eFlipType0);
            }
        }

        public static void HandleFlipForCAD(List<IDrawObject> list9, CommonEnums.EFlipType eFlipType0)
        {
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list9);
            PointF location = boundingRectangle.Location;
            double double_ = (eFlipType0 == CommonEnums.EFlipType.XFlip) ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + boundingRectangle.Width, location.Y)).X : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + boundingRectangle.Height)).Y;
            MirrorHelper.MirrorDrawingObjects(double_, list9, eFlipType0);
        }

        public static void HandleFlipForCAD(IReadOnlyList<IDrawObject> list9, CommonEnums.EFlipType eFlipType0, RectangleF rectangleF0)
        {
            PointF location = rectangleF0.Location;
            double double_ = (eFlipType0 == CommonEnums.EFlipType.XFlip) ? LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X + rectangleF0.Width, location.Y)).X : LineHelper.LineMidpoint(new UnitPoint(location), new UnitPoint(location.X, location.Y + rectangleF0.Height)).Y;
            MirrorHelper.MirrorDrawingObjects(double_, list9, eFlipType0);
        }

        public static void HandleFlipForCADV2(IReadOnlyList<IDrawObject> list9, UnitPoint unitPoint3)
        {
            ArgumentNullException.ThrowIfNull(list9);
            foreach (IDrawObject item in list9)
            {
                item.IsRotateObject = false;
                item.RotateShape(180.0, unitPoint3);
                item.UpdateInRTree();
            }
        }

        public static void FlipSelectedCAMShapes(List<IDrawObject> list9, CommonEnums.EFlipType eFlipType0)
        {
            ArgumentNullException.ThrowIfNull(list9);
            list9.ForEach(idrawObject_0 =>
            {
                if (idrawObject_0 is CAMShapeTool cAMShape2)
                {
                    cAMShape2.UpdateMeasurementsAndLocation();
                }
                else if (idrawObject_0 is CloseShapeTool closeShape)
                {
                    closeShape.UpdateMeasurementsAndLocation();
                }
            });
            RectangleF boundingRectangle = RectangleHelper.GetBoundingRectangle(list9.Where(idrawObject_0 => idrawObject_0 is CAMShapeTool).ToList());
            UnitPoint unitPoint = RectangleHelper.RectangleCenterPoint(boundingRectangle);
            double double_ = DimensionUpdateHelper.AxisForFlip = (eFlipType0 == CommonEnums.EFlipType.XFlip) ? unitPoint.X : unitPoint.Y;
            foreach (IDrawObject item in list9)
            {
                if (item.ObjectType == CommonEnums.EShape.CAMShape)
                {
                    MirrorHelper.MirrorCamShapeV2(double_, eFlipType0, (CAMShapeTool)item);
                    continue;
                }
                CloseShapeTool closeShapeTool = (CloseShapeTool)item;
                MirrorHelper.MirrorCloseShape(double_, closeShapeTool, eFlipType0);
                closeShapeTool.InvalidateContourRegion();
            }
        }

        public static UnitPoint GetAngleSnapPoints(UnitPoint unitPoint3, UnitPoint unitPoint4)
        {
            double num = LineHelper.LineAngle(unitPoint3, unitPoint4) % 360.0;
            double double_ = PointHelper.Distance(unitPoint3, unitPoint4);
            double double_2 = num;
            if (num is (> 0.0 and <= 45.0) or (>= 315.0 and <= 360.0))
            {
                double_2 = 0.0;
            }
            else if (num is >= 45.0 and <= 135.0)
            {
                double_2 = 90.0;
            }
            else if (num is >= 135.0 and <= 225.0)
            {
                double_2 = 180.0;
            }
            else if (num is >= 225.0 and <= 315.0)
            {
                double_2 = 270.0;
            }
            return HitUtil.LineEndpointFloating(unitPoint3, ConversionHelper.DegressToRadians(double_2), double_, bool0: false);
        }

        public static UnitPoint GetAngleSnapPointsAtInterval(UnitPoint unitPoint3, UnitPoint unitPoint4, double double0)
        {
            double num = LineHelper.LineAngle(unitPoint3, unitPoint4) % 360.0;
            double double_1 = num - (num % double0);
            double double_2 = PointHelper.Distance(unitPoint3, unitPoint4);
            return HitUtil.LineEndpointFloating(unitPoint3, ConversionHelper.DegressToRadians(double_1), double_2, bool0: true);
        }

        private static void Smethod4()
        {
            bool_0 = false;
            list_8 = null;
            dictionary_0 = null;
        }

        public static PreparedDataShape PrepareSideData(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CloseShapeTool closedShapeOuterLayer = camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer();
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
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool0.CAMShapeParam.ClosedShapeInnerObjects)
            {
                CloseShapeTool closeShapeTool = closedShapeInnerObject;
                CloseShapeTool? sideBevelShape2 = null;
                bool checkBothSideShapes2 = false;
                bool shapeHasBottomBevel2;
                if (shapeHasBottomBevel2 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool, BevelCuttingType.Bottom))
                {
                    sideBevelShape2 = closeShapeTool.BottomBevelCloseShape;
                    checkBothSideShapes2 = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool);
                }
                PreparedData preparedData2 = new()
                {
                    SideShape = closeShapeTool,
                    SideBevelShape = sideBevelShape2,
                    CheckBothSideShapes = checkBothSideShapes2,
                    ShapeHasBottomBevel = shapeHasBottomBevel2
                };
                preparedDataShape.Inner.Add(preparedData2);
            }
            return preparedDataShape;
        }

        private static bool Smethod5(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1, List<CAMShapeTool>? list_9, RectangleLight rectangleLight_0, RectangleLight rectangleLight_1)
        {
            if (!Utils.IsInsideSheet(rectangleLight_0, rectangleLight_1))
            {
                return true;
            }
            if (list_9 == null)
            {
                return false;
            }
            List<CAMShapeTool> source = [.. list_9];
            CloseShapeTool closeShapeTool = closeShapeTool_1;
            CloseShapeTool? closeShapeTool2 = null;
            bool flag = false;
            bool flag2 = false;
            if (!bool_0)
            {
                list_8 = [.. source.Select(PrepareSideData)];
                bool_0 = true;
            }
            dictionary_0 ??= [];
            if (!dictionary_0.TryGetValue(closeShapeTool_1, out PreparedDataShape? value))
            {
                if (flag2 = BevelShapeHelper.HasBevelCloseShape(closeShapeTool_1, BevelCuttingType.Bottom))
                {
                    closeShapeTool2 = closeShapeTool.BottomBevelCloseShape;
                    flag = ShapeIntersectionRemovalHelper.CheckIntersectionForBothCloseShapes(closeShapeTool_0);
                }
                PreparedData preparedData = new()
                {
                    SideShape = closeShapeTool,
                    SideBevelShape = closeShapeTool2,
                    CheckBothSideShapes = flag,
                    ShapeHasBottomBevel = flag2
                };
                PreparedData outer = preparedData;
                PreparedDataShape preparedDataShape = new()
                {
                    Outer = outer
                };
                value = preparedDataShape;
                dictionary_0.Add(closeShapeTool_1, value);
            }
            else
            {
                closeShapeTool = closeShapeTool_1;
                closeShapeTool2 = closeShapeTool.BottomBevelCloseShape;
                flag = value.Outer.CheckBothSideShapes;
                flag2 = value.Outer.ShapeHasBottomBevel;
            }
            List<PreparedDataShape> list = [.. list_8 ?? throw new UnreachableException("list_8 has no value.")];
            for (int num = 0; num < list.Count; num++)
            {
                PreparedDataShape preparedDataShape2 = list[num];
                PreparedData outer2 = preparedDataShape2.Outer;
                switch (CheckIntersection(closeShapeTool, closeShapeTool2, outer2.SideShape, outer2.SideBevelShape, flag, flag2, outer2.CheckBothSideShapes, outer2.ShapeHasBottomBevel))
                {
                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                        {
                            bool flag3 = false;
                            foreach (PreparedData item in preparedDataShape2.Inner)
                            {
                                IntersectionDetectionHelper.IntersectionResult intersectionResult = CheckIntersection(closeShapeTool, closeShapeTool2, item.SideShape, item.SideBevelShape, flag, flag2, item.CheckBothSideShapes, item.ShapeHasBottomBevel);
                                switch (intersectionResult)
                                {
                                    case IntersectionDetectionHelper.IntersectionResult.IsInside:
                                        list.RemoveAt(num);
                                        num = -1;
                                        flag3 = true;
                                        goto default;
                                    case IntersectionDetectionHelper.IntersectionResult.NoIntersection:
                                    case IntersectionDetectionHelper.IntersectionResult.Parallel:
                                    default:
                                        if (!flag3 && intersectionResult != IntersectionDetectionHelper.IntersectionResult.IsInside)
                                        {
                                            continue;
                                        }
                                        break;
                                    case IntersectionDetectionHelper.IntersectionResult.Intersection:
                                        return true;
                                }
                                break;
                            }
                            if (!flag3)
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

        public static IntersectionDetectionHelper.IntersectionResult CheckIntersection(CloseShapeTool closeShapeTool0, CloseShapeTool? closeShapeTool1, CloseShapeTool? closeShapeTool2, CloseShapeTool? closeShapeTool3, bool bool1, bool bool2, bool bool3, bool bool4)
        {
            IntersectionDetectionHelper.IntersectionResult intersectionResult;
            bool flag;
            bool flag2;
            if (bool1)
            {
                if (bool3)
                {
                    flag = true;
                    intersectionResult = Smethod8(closeShapeTool1, closeShapeTool3, bool_1: true, bool_2: true);
                    if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        intersectionResult = Smethod8(closeShapeTool1, closeShapeTool2, flag, bool_2: false);
                    }
                    if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        intersectionResult = Smethod8(closeShapeTool0, closeShapeTool3, bool_1: false, bool_2: true);
                        if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            intersectionResult = Smethod8(closeShapeTool0, closeShapeTool2, bool_1: false, bool_2: false);
                        }
                    }
                }
                else
                {
                    flag2 = false;
                    if (bool4)
                    {
                        intersectionResult = Smethod8(closeShapeTool1, closeShapeTool3, bool_1: true, flag2);
                        if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            intersectionResult = Smethod8(closeShapeTool0, closeShapeTool3, bool_1: false, flag2);
                        }
                    }
                    else
                    {
                        IntersectionDetectionHelper.IntersectionResult intersectionResult2 = Smethod8(closeShapeTool1, closeShapeTool2, bool_1: true, flag2);
                        IntersectionDetectionHelper.IntersectionResult intersectionResult3 = Smethod8(closeShapeTool0, closeShapeTool2, bool_1: false, flag2);
                        intersectionResult = (intersectionResult2 != IntersectionDetectionHelper.IntersectionResult.NoIntersection || intersectionResult3 != IntersectionDetectionHelper.IntersectionResult.NoIntersection) ? ((intersectionResult2 != IntersectionDetectionHelper.IntersectionResult.IsInside || intersectionResult3 != IntersectionDetectionHelper.IntersectionResult.IsInside) ? IntersectionDetectionHelper.IntersectionResult.Intersection : IntersectionDetectionHelper.IntersectionResult.IsInside) : IntersectionDetectionHelper.IntersectionResult.NoIntersection;
                    }
                }
            }
            else
            {
                flag = false;
                if (bool2)
                {
                    if (bool3)
                    {
                        intersectionResult = Smethod8(closeShapeTool1, closeShapeTool3, flag, bool_2: true);
                        if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                        {
                            intersectionResult = Smethod8(closeShapeTool1, closeShapeTool2, flag, bool_2: false);
                        }
                    }
                    else
                    {
                        flag2 = false;
                        intersectionResult = (!bool4) ? Smethod8(closeShapeTool1, closeShapeTool2, flag, flag2) : Smethod8(closeShapeTool1, closeShapeTool3, flag, flag2);
                    }
                }
                else if (bool3)
                {
                    intersectionResult = Smethod8(closeShapeTool0, closeShapeTool3, flag, bool_2: true);
                    if (intersectionResult == IntersectionDetectionHelper.IntersectionResult.NoIntersection)
                    {
                        intersectionResult = Smethod8(closeShapeTool0, closeShapeTool2, flag, bool_2: false);
                    }
                }
                else
                {
                    flag2 = false;
                    intersectionResult = (!bool4) ? Smethod8(closeShapeTool0, closeShapeTool2, flag, flag2) : Smethod8(closeShapeTool0, closeShapeTool3, flag, flag2);
                }
            }
            return intersectionResult;
        }

        private static IntersectionDetectionHelper.IntersectionResult Smethod8(CloseShapeTool? closeShapeTool_0, CloseShapeTool? closeShapeTool_1, bool bool_1, bool bool_2)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool_0);
            ArgumentNullException.ThrowIfNull(closeShapeTool_1);

            bool flag;
            ManualNestingCollisionResult manualNestingCollisionResult = (flag = closeShapeTool_1.BoundingArea < closeShapeTool_0.BoundingArea) ? ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_0, closeShapeTool_1, bool_1, bool_2) : ShapeIntersectionRemovalHelper.ManualNestingCloseShapeIntersectsIncludingBevel(closeShapeTool_1, closeShapeTool_0, bool_2, bool_1);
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

        private void Method24(CAMShapeTool camshapeTool_0, List<CAMShapeTool> list_9, RectangleLight rectangleLight_0, int int_0)
        {
            UnitPoint unitPoint_3 = ManualNesting.RequireCurrentShapeShadow().BoundingBoxCenter - camshapeTool_0.BoundingBoxCenter;
            switch (int_0)
            {
                case 1:
                    unitPoint_3 = new UnitPoint(unitPoint_3.XWhole, 0.0);
                    break;
                case 2:
                    unitPoint_3 = new UnitPoint(0.0, unitPoint_3.YWhole);
                    break;
                default:
                    break;
            }
            bool flag = false;
            UnitPoint unitPoint = unitPoint_3;
            UnitPoint unitPoint2 = new(0.0, 0.0);
            CloseShapeTool closedShapeOuterLayer = camshapeTool_0.CAMShapeParam.RequireClosedShapeOuterLayer();
            CloseShapeTool? offsettedPart = camshapeTool_0.OffsettedPart;
            while (!flag)
            {
                flag = true;
                (offsettedPart ?? throw new UnreachableException("offsettedPart has no value.")).Move(unitPoint_3 + RectangleHelper.RectangleCenterPoint(closedShapeOuterLayer.BoundingBox) - RectangleHelper.RectangleCenterPoint(offsettedPart.BoundingBox));
                closedShapeOuterLayer.Move(unitPoint_3);
                unitPoint2 += unitPoint_3;
                offsettedPart.UpdateMeasurementsAndLocation();
                if (Smethod5(closedShapeOuterLayer, offsettedPart, list_9, RectangleHelper.GetBoundingRectangleLight(closedShapeOuterLayer), rectangleLight_0))
                {
                    UnitPoint unitPoint3 = new(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
                    closedShapeOuterLayer.Move(unitPoint3);
                    offsettedPart.Move(unitPoint3);
                    unitPoint2 += unitPoint3;
                    flag = false;
                }
                if (!flag)
                {
                    unitPoint_3 = new UnitPoint(unitPoint_3.XWhole / 2.0, unitPoint_3.YWhole / 2.0);
                }
                if (Math.Abs(unitPoint_3.XWhole) < 0.001)
                {
                    unitPoint_3.XWhole = 0.0;
                }
                if (Math.Abs(unitPoint_3.YWhole) < 0.001)
                {
                    unitPoint_3.YWhole = 0.0;
                }
                if (unitPoint_3.IsZero || Math.Abs(unitPoint_3.XWhole) > Math.Abs(unitPoint.XWhole) || Math.Abs(unitPoint_3.YWhole) > Math.Abs(unitPoint.YWhole))
                {
                    break;
                }
            }
            double num = (unitPoint_3.XWhole < 0.001) ? 0.0 : unitPoint_3.XWhole;
            double num2 = (unitPoint_3.YWhole < 0.001) ? 0.0 : unitPoint_3.YWhole;
            while (flag)
            {
                unitPoint_3 += new UnitPoint(num, num2);
                if (Math.Abs(unitPoint_3.XWhole) >= Math.Abs(unitPoint.XWhole))
                {
                    unitPoint_3.XWhole = 0.0;
                }
                if (Math.Abs(unitPoint_3.YWhole) >= Math.Abs(unitPoint.YWhole))
                {
                    unitPoint_3.YWhole = 0.0;
                }
                if ((unitPoint_3.X == 0.0 && num2 == 0.0) || (unitPoint_3.Y == 0.0 && num == 0.0) || !rectangleLight_0.Contains(unitPoint2.XWhole, unitPoint2.YWhole))
                {
                    break;
                }
                closedShapeOuterLayer.Move(unitPoint_3);
                (offsettedPart ?? throw new UnreachableException("offsettedPart has no value.")).Move(unitPoint_3);
                unitPoint2 += unitPoint_3;
                if (Smethod5(closedShapeOuterLayer, offsettedPart, list_9, RectangleHelper.GetBoundingRectangleLight(closedShapeOuterLayer), rectangleLight_0))
                {
                    UnitPoint unitPoint4 = new(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
                    closedShapeOuterLayer.Move(unitPoint4);
                    offsettedPart.Move(unitPoint4);
                    unitPoint2 += unitPoint4;
                    flag = false;
                }
                if (Math.Abs(unitPoint_3.XWhole) < 0.001 && Math.Abs(unitPoint_3.YWhole) < 0.001)
                {
                    break;
                }
            }
            ManualNestingMovingCamShapeData.Offset += unitPoint2;
        }

        private UnitPoint Method26(ref List<CAMShapeTool> list_9, RectangleLight rectangleLight_0, int int_0)
        {
            RectangleF boundingRectangleIncludingBevel = RectangleHelper.GetBoundingRectangleIncludingBevel(list_9);
            RectangleF boundingRectangleIncludingBevel2 = RectangleHelper.GetBoundingRectangleIncludingBevel(ShadowCopyOfCAMShapes);
            UnitPoint unitPoint_3 = new(boundingRectangleIncludingBevel2.Left - boundingRectangleIncludingBevel.Left, boundingRectangleIncludingBevel2.Top - boundingRectangleIncludingBevel.Top);
            UnitPoint unitPoint = unitPoint_3;
            UnitPoint result = new(0.0, 0.0);
            switch (int_0)
            {
                case 1:
                    unitPoint_3 = new UnitPoint(unitPoint_3.XWhole, 0.0);
                    break;
                case 2:
                    unitPoint_3 = new UnitPoint(0.0, unitPoint_3.YWhole);
                    break;
                default:
                    break;
            }
            bool flag = false;
            while (!flag)
            {
                flag = true;
                for (int i = 0; i < list_9.Count; i++)
                {
                    CAMShapeTool cAMShapeTool = list_9[i];
                    (cAMShapeTool.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).Move(cAMShapeTool.BoundingBoxCenter - RectangleHelper.RectangleCenterPoint(cAMShapeTool.OffsettedPart.BoundingBox));
                    cAMShapeTool.OffsettedPart.Move(unitPoint_3);
                    if (BevelShapeHelper.HasBevelCloseShape(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom) && !BevelShapeHelper.IsBevelAppliedOnEdges(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer))
                    {
                        UnitPoint unitPoint_4 = RectangleHelper.RectangleCenterPoint((cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).BoundingBox) - RectangleHelper.RectangleCenterPoint((cAMShapeTool.OffsettedPart.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).BoundingBox);
                        Method30(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, unitPoint_4);
                    }
                    Method30(cAMShapeTool.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint_3);
                    Method30(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, unitPoint_3);
                    cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().UpdateMeasurementsAndLocation();
                    cAMShapeTool.OffsettedPart.UpdateMeasurementsAndLocation();
                    if (Smethod5(cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool), rectangleLight_0))
                    {
                        UnitPoint unitPoint2 = new(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
                        for (int j = 0; j <= i; j++)
                        {
                            CAMShapeTool cAMShapeTool2 = list_9[j];
                            (cAMShapeTool2.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).Move(unitPoint2);
                            Method30(cAMShapeTool2.OffsettedPart, BevelCuttingType.Bottom, unitPoint2);
                            cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint2);
                            Method30(cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, unitPoint2);
                            cAMShapeTool2.CAMShapeParam.RequireClosedShapeOuterLayer().UpdateMeasurementsAndLocation();
                            cAMShapeTool2.OffsettedPart.UpdateMeasurementsAndLocation();
                        }
                        flag = false;
                        break;
                    }
                }
                if (!flag)
                {
                    unitPoint_3 = new UnitPoint(unitPoint_3.XWhole / 2.0, unitPoint_3.YWhole / 2.0);
                }
                if (Math.Abs(unitPoint_3.X) < 0.001)
                {
                    unitPoint_3.X = 0.0;
                }
                if (Math.Abs(unitPoint_3.Y) < 0.001)
                {
                    unitPoint_3.Y = 0.0;
                }
                if (unitPoint_3.IsZero || Math.Abs(unitPoint_3.X) > Math.Abs(unitPoint.X) || Math.Abs(unitPoint_3.Y) > Math.Abs(unitPoint.Y))
                {
                    break;
                }
            }
            result += unitPoint_3;
            double num = (Math.Abs(unitPoint_3.X.RoundToThreePrecision()) < 0.001) ? 0.0 : unitPoint_3.X;
            double num2 = (Math.Abs(unitPoint_3.Y.RoundToThreePrecision()) < 0.001) ? 0.0 : unitPoint_3.Y;
            while (flag && (num != 0.0 || num2 != 0.0))
            {
                unitPoint_3 += new UnitPoint(num, num2);
                if (Math.Abs(unitPoint_3.X) >= Math.Abs(unitPoint.X))
                {
                    unitPoint_3.X = 0.0;
                }
                if (Math.Abs(unitPoint_3.Y) >= Math.Abs(unitPoint.Y))
                {
                    unitPoint_3.Y = 0.0;
                }
                if ((unitPoint_3.X == 0.0 && num2 == 0.0) || (unitPoint_3.Y == 0.0 && num == 0.0))
                {
                    break;
                }
                for (int k = 0; k < list_9.Count; k++)
                {
                    CAMShapeTool cAMShapeTool3 = list_9[k];
                    cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint_3);
                    (cAMShapeTool3.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).Move(unitPoint_3);
                    Method30(cAMShapeTool3.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
                    Method30(cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, unitPoint_3);
                    cAMShapeTool3.OffsettedPart.UpdateMeasurementsAndLocation();
                    cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer().UpdateMeasurementsAndLocation();
                    if (Smethod5(cAMShapeTool3.CAMShapeParam.RequireClosedShapeOuterLayer(), cAMShapeTool3.OffsettedPart, list_7, RectangleHelper.GetBoundingRectangleLightIncludingBevel(cAMShapeTool3), rectangleLight_0))
                    {
                        UnitPoint unitPoint3 = new(0.0 - unitPoint_3.XWhole, 0.0 - unitPoint_3.YWhole);
                        for (int l = 0; l <= k; l++)
                        {
                            CAMShapeTool cAMShapeTool4 = list_9[l];
                            (cAMShapeTool4.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).Move(unitPoint3);
                            Method30(cAMShapeTool4.OffsettedPart, BevelCuttingType.Bottom, unitPoint3);
                            cAMShapeTool4.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint3);
                            Method30(cAMShapeTool4.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, unitPoint3);
                            cAMShapeTool4.OffsettedPart.UpdateMeasurementsAndLocation();
                            cAMShapeTool4.CAMShapeParam.RequireClosedShapeOuterLayer().UpdateMeasurementsAndLocation();
                        }
                        flag = false;
                        break;
                    }
                }
                if (flag)
                {
                    result += unitPoint_3;
                }
                if (Math.Abs(unitPoint_3.X) < 0.001 && Math.Abs(unitPoint_3.Y) < 0.001)
                {
                    break;
                }
            }
            return result;
        }

        private static void Method28(ref List<CAMShapeTool> list_9, UnitPoint unitPoint_3)
        {
            foreach (CAMShapeTool item in list_9)
            {
                (item.OffsettedPart ?? throw new UnreachableException("OffsettedPart has no value.")).Move(unitPoint_3);
                item.CAMShapeParam.RequireClosedShapeOuterLayer().Move(unitPoint_3);
                Method30(item.OffsettedPart, BevelCuttingType.Bottom, unitPoint_3);
                Method30(item.CAMShapeParam.RequireClosedShapeOuterLayer(), BevelCuttingType.Bottom, unitPoint_3);
                item.OffsettedPart.UpdateMeasurementsAndLocation();
                item.UpdateMeasurementsAndLocation();
            }
        }

        private static void Method30(CloseShapeTool closeShapeTool_0, BevelCuttingType bevelCuttingType_0, UnitPoint unitPoint_3)
        {
            if (closeShapeTool_0 != null && BevelShapeHelper.HasBevelCloseShape(closeShapeTool_0, bevelCuttingType_0))
            {
                switch (bevelCuttingType_0)
                {
                    case BevelCuttingType.Top:
                        (closeShapeTool_0.TopBevelCloseShape ?? throw new UnreachableException("TopBevelCloseShape has no value.")).Move(unitPoint_3);
                        closeShapeTool_0.TopBevelCloseShape.UpdateMeasurementsAndLocation();
                        break;
                    case BevelCuttingType.Bottom:
                        (closeShapeTool_0.BottomBevelCloseShape ?? throw new UnreachableException("BottomBevelCloseShape has no value.")).Move(unitPoint_3);
                        closeShapeTool_0.BottomBevelCloseShape.UpdateMeasurementsAndLocation();
                        break;
                    case BevelCuttingType.Side:
                    default:
                        break;
                }
            }
        }
    }
}
