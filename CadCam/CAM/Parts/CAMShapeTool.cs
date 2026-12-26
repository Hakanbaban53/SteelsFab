using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Commands;
using SteelsFab.CadCam.CAM.Lead;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;
using ProtoBuf;
using Avalonia.Media;
using SteelsFab.CadCam.CAM.Rendering;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal partial class CAMShapeTool : IDrawObject
    {

        private readonly object _geomSyncLock = new();

        [NonSerialized]
        private Geometry? overlayOutline;

        [NonSerialized]
        private Geometry? overlayMarking;

        [NonSerialized]
        private Geometry? overlayOpen;

        [NonSerialized]
        private Geometry? overlayCommonCut;

        public override bool IsCloseShape => true;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.CAMShape;

        public override int MaxDrawingPoints => -1;

        public RectangleF CurrentLocation => CAMShapeParam.RequireClosedShapeOuterLayer().CurrentLocation;

        [field: ProtoMember(8)]
        [LegacyName("_DrawingFillColor")]
        public string? DrawingFillColor { get; set; } = TransparentFill;

        public UnitPoint DrawingOffset
        {
            get => _drawingOffset; set => _drawingOffset = value;
        }

        public UnitPoint GeometryOffset
        {
            get => CAMShapeParam.RequireClosedShapeOuterLayer().GeometryOffset; set => CAMShapeParam.RequireClosedShapeOuterLayer().GeometryOffset = value;
        }

        public UnitPoint BoundingBoxCenter => RectangleHelper.RectangleCenterPoint(CurrentLocation);

        public RectangleF BoundingBox
        {
            get => CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox; set => CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox = value;
        }

        public UnitPoint CenterOfGravityPoint
        {
            get => CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint; set => CAMShapeParam.RequireClosedShapeOuterLayer().CenterOfGravityPoint = value;
        }

        public double BoundingArea
        {
            get => CAMShapeParam.RequireClosedShapeOuterLayer().BoundingArea; set => CAMShapeParam.RequireClosedShapeOuterLayer().BoundingArea = value;
        }

        public UnitPoint DistanceOffset
        {
            get => CAMShapeParam.RequireClosedShapeOuterLayer().DistanceOffset; set => CAMShapeParam.RequireClosedShapeOuterLayer().DistanceOffset = value;
        }

        [field: ProtoMember(9)]
        [LegacyName("mRotation")]
        public int Rotation { get; set; } = 1;

        public double RotationAngle
        {
            get => _rotationAngle % 360.0; set => _rotationAngle = value;
        }

        public double RotationAngleAdjusted
        {
            get => _RotationAngleAdjusted % 360.0; set => _RotationAngleAdjusted = value;
        }

        public bool HasHoles => CAMShapeParam.ClosedShapeInnerObjects.Count > 0;

        [field: ProtoMember(12)]
        [LegacyName("mShapeIndex")]
        public int ShapeIndex { get; set; } = -1;

        [field: ProtoMember(13)]
        [LegacyName("mHoleIndex")]
        public int HoleIndex { get; set; } = -1;

        /// <summary>Gets or sets the part index stored independently of its hole index.</summary>
        [field: ProtoMember(14)]
        [LegacyName("mIDIndex")]
        public int IDIndex { get; set; } = -1;

        [field: ProtoMember(15)]
        [LegacyName("mUniqueID")]
        public string UniqueID { get; set; } = string.Empty;

        [field: ProtoMember(17)]
        [LegacyName("mGroupId")]
        public int GroupId { get; set; } = -1;

        [field: ProtoMember(18)]
        [LegacyName("mCommoncutGroupId")]
        public int CommoncutGroupId { get; set; } = DefaultCommonCutGroupId;

        public void UpdateMeasurements()
        {
            Update();
        }

        public void UpdateShapeLocation()
        {
            CAMShapeParam.RequireClosedShapeOuterLayer().UpdateShapeLocation();
        }

        public void UpdateMeasurementsAndLocation()
        {
            Update();
        }

        private void Update()
        {
            lock (_geomSyncLock)
            {
                InvalidateOverlayGeometry();
                isDirty = true;
                CAMShapeParam.RequireClosedShapeOuterLayer().UpdateMeasurementsAndLocation();
                _ = Parallel.ForEach(CAMShapeParam.ClosedShapeInnerObjects, shape =>
                {
                    shape.UpdateMeasurementsAndLocation();
                });
                _ = Parallel.ForEach(CAMShapeParam.MarkingShapes, shape =>
                {
                    shape.UpdateMeasurementsAndLocation();
                });
                _ = Parallel.ForEach(CAMShapeParam.OpenShapes, shape =>
                {
                    shape.UpdateMeasurementsAndLocation();
                });
                _ = Parallel.ForEach(CAMShapeParam.CommonCutObjects, drawObject =>
                {
                    drawObject.ShapeParam.AddOffset(GeometryOffset);
                });
                CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape?.UpdateMeasurementsAndLocation();
                CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape?.UpdateMeasurementsAndLocation();
                foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
                {
                    closedShapeInnerObject.TopBevelCloseShape?.UpdateMeasurementsAndLocation();
                    closedShapeInnerObject.BottomBevelCloseShape?.UpdateMeasurementsAndLocation();
                }
                if (!CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
                {
                    CAMShapeParam.ConnectionDataContainer.AddOffset(DrawingOffset);
                }
                _drawingOffset.X = 0.0;
                _drawingOffset.Y = 0.0;
                InvalidateOverlayGeometry();
                isDirty = true;
            }
        }


        public void MoveShape(UnitPoint unitPoint)
        {
            if (unitPoint.X != 0.0 || unitPoint.Y != 0.0)
            {
                DrawingOffset += unitPoint;
                CAMShapeParam.RequireClosedShapeOuterLayer().MoveShape(unitPoint);
                for (int i = 0; i < CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    CAMShapeParam.ClosedShapeInnerObjects[i].MoveShape(unitPoint);
                }
                for (int j = 0; j < CAMShapeParam.MarkingShapes.Count; j++)
                {
                    CAMShapeParam.MarkingShapes[j].MoveShape(unitPoint);
                }
                for (int k = 0; k < CAMShapeParam.OpenShapes.Count; k++)
                {
                    CAMShapeParam.OpenShapes[k].MoveShape(unitPoint);
                }
                for (int l = 0; l < CAMShapeParam.CommonCutObjects.Count; l++)
                {
                    CAMShapeParam.CommonCutObjects[l].Move(unitPoint);
                }
            }
        }

        public void MoveShape(PointF pointF0)
        {
            UnitPoint unitPoint = new UnitPoint(BoundingBox.Location) - GeometryOffset;
            RectangleF rectangleF = new(new PointF(unitPoint.XWhole, unitPoint.YWhole), BoundingBox.Size);
            if (rectangleF.Location.X != pointF0.X || rectangleF.Location.Y != pointF0.Y)
            {
                UnitPoint moveOffset = new(0.0 - rectangleF.Location.X + pointF0.X, 0.0 - rectangleF.Location.Y + pointF0.Y);
                MoveShape(moveOffset);
            }
        }

        public void MoveShape(PointF pointF0, RectangleF boundingBox)
        {
            if (boundingBox.Location.X != pointF0.X || boundingBox.Location.Y != pointF0.Y)
            {
                UnitPoint offSet = new(0.0 - boundingBox.Location.X, 0.0 - boundingBox.Location.Y);
                offSet += new UnitPoint(pointF0.X, pointF0.Y);
                Move(offSet);
            }
        }

        public void MoveShape(PointF pointF0, RectangleLight rectangleLight0)
        {
            ArgumentNullException.ThrowIfNull(rectangleLight0);
            if (rectangleLight0.Left != pointF0.X || rectangleLight0.Top != pointF0.Y)
            {
                UnitPoint unitPoint = new(0.0 - rectangleLight0.Left, 0.0 - rectangleLight0.Top);
                unitPoint += new UnitPoint(pointF0.X, pointF0.Y);
                MoveShape(unitPoint);
            }
        }

        public CAMShapeTool()
        {
        }

        public CAMShapeTool(List<IDrawObject> drawObjects, bool keepExisting = false, CAMShapeToolOptions? options = null)
            : this(CloseShapeTool.GetClosedShapes(drawObjects), MarkingHelper.GetMarkingShapes(drawObjects), OpenShapeHelper.GetOpenShapes(drawObjects), null, keepExisting, options)
        {
        }

        public CAMShapeTool(List<IDrawObject> drawObjects, double tolerance, bool keepExisting = false)
            : this(keepExisting, tolerance, drawObjects)
        {
        }

        private CAMShapeTool(bool keepExisting, double tolerance, List<IDrawObject> drawObjects, CAMShapeToolOptions? options = null)
        {
            drawObjects.FilterShapes(out List<IDrawObject> firstShapes, out List<IDrawObject> firstDrawObjects, out List<IDrawObject> secondShapes);
            BuildFromDrawObjects(tolerance, firstShapes, firstDrawObjects, secondShapes, keepExisting, options);
        }

        public CAMShapeTool(List<CloseShapeTool>? closeShapes, IEnumerable<CloseShapeTool>? markingShapes, IEnumerable<CloseShapeTool>? openShapes, IEnumerable<IDrawObject>? commonCutObjects = null, bool keepExisting = false, CAMShapeToolOptions? options = null)
        {
            BreakTwoPieceShapes(closeShapes);
            BuildFromCloseShapes(closeShapes, markingShapes, openShapes, commonCutObjects, keepExisting, options);
        }

        private static void BreakTwoPieceShapes(List<CloseShapeTool>? closeShapes)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return;
            }
            try
            {
                foreach (CloseShapeTool item in closeShapes)
                {
                    List<IDrawObject> pieces = item.CloseShapeParam.DrawingObjects.CloneWithSameId();
                    if (pieces.Count != 2)
                    {
                        continue;
                    }
                    if (pieces.Any(piece => piece is ArcTool))
                    {
                        List<ArcTool> arcs = [.. pieces.Where(piece => piece is ArcTool).OfType<ArcTool>()];
                        List<IDrawObject> arcHalves = [];
                        foreach (ArcTool arc in arcs)
                        {
                            IReadOnlyList<ArcTool> halves = ArcHelper.BreakArcAtBisectionalAngle(arc);
                            if (!halves.IsNullOrEmpty())
                            {
                                arcHalves.AddRange(halves);
                            }
                        }
                        if (!arcHalves.IsNullOrEmpty())
                        {
                            _ = item.CloseShapeParam.DrawingObjects.RemoveAll(piece => arcs.Any(arc => arc.Id.Equals(piece.Id, StringComparison.Ordinal)));
                            item.CloseShapeParam.DrawingObjects.AddRange(arcHalves);
                        }
                    }
                    if (!pieces.Any(piece => piece is CurveTool))
                    {
                        continue;
                    }
                    List<CurveTool> curves = [.. pieces.Where(piece => piece is CurveTool).OfType<CurveTool>()];
                    List<IDrawObject> curveHalves = [];
                    foreach (CurveTool curve in curves)
                    {
                        List<CurveTool>? halves = ArcHelper.BreakCurveAtBisectionalAngle(curve);
                        if (!halves.IsNullOrEmpty())
                        {
                            curveHalves.AddRange(halves);
                        }
                    }
                    if (curveHalves.IsNullOrEmpty())
                    {
                        continue;
                    }
                    _ = item.CloseShapeParam.DrawingObjects.RemoveAll(piece => curves.Any(curve => curve.Id.Equals(piece.Id, StringComparison.Ordinal)));
                    item.CloseShapeParam.DrawingObjects.AddRange(curveHalves);
                }
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                ExceptionHelper.LogError(caught);
            }
        }

        private void BuildFromDrawObjects(double tolerance, List<IDrawObject> shapes, List<IDrawObject> markingObjects, List<IDrawObject> openObjects, bool keepExisting = false, CAMShapeToolOptions? options = null)
        {
            List<CloseShapeTool> markingCloseShapes = MarkingHelper.GetMarkingCloseShapes(markingObjects);
            List<CloseShapeTool> openCloseShapes = OpenShapeHelper.GetOpenCloseShapes(openObjects);
            List<CloseShapeTool>? closeShapes = double.IsNaN(tolerance) ? ContourChainBuilder.GetCloseShapes(shapes) : ContourChainBuilder.GetCloseShapes(tolerance, shapes);
            BuildFromCloseShapes(closeShapes, markingCloseShapes, openCloseShapes, null, keepExisting, options);
        }

        private void BuildFromCloseShapes(List<CloseShapeTool>? closeShapes, IEnumerable<CloseShapeTool>? markingShapes, IEnumerable<CloseShapeTool>? openShapes, IEnumerable<IDrawObject>? commonCutObjects = null, bool keepExisting = false, CAMShapeToolOptions? options = null)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                CAMShapeParam.ClosedShapeOuterLayer = null;
                return;
            }
            try
            {
                int outerCount = 0;
                Utils.CheckInsterSectionAndSetParentQuick(closeShapes, options);
                foreach (CloseShapeTool item in closeShapes)
                {
                    if (item.mlstParentObjects.Count > 0)
                    {
                        if (item.mlstParentObjects.Count > 1)
                        {
                            CAMShapeParam.ClosedShapeOuterLayer = null;
                            if (!keepExisting)
                            {
                                CAMShapeParam.ClosedShapeInnerObjects.Clear();
                                CAMShapeParam.CommonCutObjects.Clear();
                            }
                            return;
                        }
                        item.IsOuterShape = false;
                        CAMShapeParam.ClosedShapeInnerObjects.Add(item);
                    }
                    else if (item.mlstParentObjects.Count == 0)
                    {
                        CAMShapeParam.ClosedShapeOuterLayer = item;
                        outerCount++;
                    }
                }
                if (outerCount > 1)
                {
                    CAMShapeParam.ClosedShapeOuterLayer = null;
                    return;
                }
                if (!markingShapes.IsNullOrEmpty())
                {
                    ReplacePointsForCam(markingShapes);
                    CAMShapeParam.MarkingShapes.AddRange(markingShapes);
                }
                if (!openShapes.IsNullOrEmpty())
                {
                    ReplacePointsForCam(openShapes);
                    CAMShapeParam.OpenShapes.AddRange(openShapes);
                }
                if (!commonCutObjects.IsNullOrEmpty())
                {
                    CAMShapeParam.CommonCutObjects.AddRange(commonCutObjects);
                }
                ShowNodePoint = false;
                UniqueID = GenerateNewID("CAM");
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                CAMShapeParam.ClosedShapeOuterLayer = null;
            }
        }

        private static void ReplacePointsForCam(IEnumerable<CloseShapeTool> closeShapes)
        {
            foreach (CloseShapeTool item in closeShapes)
            {
                ReplacePointsForCam(item);
            }
        }

        private static void ReplacePointsForCam(CloseShapeTool closeShape)
        {
            for (int i = 0; i < closeShape.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShape.CloseShapeParam.DrawingObjects[i];
                if (drawObject.ObjectType == CommonEnums.EShape.Point)
                {
                    closeShape.CloseShapeParam.DrawingObjects[i] = ((PointTool)drawObject).GetIDrawForCAM();
                }
            }
        }

        public static CAMShapeTool New(string id, CloseShapeTool closeShape, IReadOnlyList<CloseShapeTool> closeShapes, IReadOnlyList<CloseShapeTool> markingShapes, IReadOnlyList<CloseShapeTool> openShapes, IReadOnlyList<IDrawObject>? drawObjects = null)
        {
            CAMShapeTool cAMShapeTool = new()
            {
                Id = id
            };
            CAMShapeTool cAMShapeTool2 = cAMShapeTool;
            ArgumentNullException.ThrowIfNull(closeShape);
            cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer = (CloseShapeTool)closeShape.Clone();
            cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects = [.. closeShapes.Select(closeShapeTool => (CloseShapeTool)closeShapeTool.Clone())];
            cAMShapeTool2.CAMShapeParam.MarkingShapes.AddRange(markingShapes.Select(closeShapeTool => (CloseShapeTool)closeShapeTool.Clone()));
            cAMShapeTool2.CAMShapeParam.OpenShapes.AddRange(openShapes.Select(closeShapeTool => (CloseShapeTool)closeShapeTool.Clone()));
            if (drawObjects != null)
            {
                cAMShapeTool2.CAMShapeParam.CommonCutObjects.AddRange(drawObjects.Select(drawObject => drawObject.Clone()));
            }
            return cAMShapeTool2;
        }

        public static CAMShapeTool NewRotation(CAMShapeTool camshapeTool0, double degree, UnitPoint unitPoint, int rotation)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool0.Clone();
            cAMShapeTool.Id = camshapeTool0.Id;
            cAMShapeTool.Rotation = rotation;
            cAMShapeTool.RotateShape(degree, unitPoint);
            return cAMShapeTool;
        }

        public static CAMShapeTool? CreateCAMShape(IReadOnlyList<CloseShapeTool>? closeShapes, IEnumerable<CloseShapeTool>? ienumerable0, IEnumerable<CloseShapeTool>? ienumerable1, IEnumerable<IDrawObject>? ienumerable2 = null)
        {
            if (closeShapes.IsNullOrEmpty())
            {
                return null;
            }
            try
            {
                CAMShapeTool part = new([.. closeShapes], ienumerable0, ienumerable1, ienumerable2);
                return part.CAMShapeParam.ClosedShapeOuterLayer != null ? part : null;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
            }
            return null;
        }

        public static CAMShapeTool? CreateCAMShapeV2(IReadOnlyList<CloseShapeTool>? closeShapes, IEnumerable<CloseShapeTool>? ienumerable0, IEnumerable<CloseShapeTool>? ienumerable1, IEnumerable<IDrawObject>? ienumerable2 = null)
        {
            return CreateCAMShape(closeShapes, ienumerable0, ienumerable1, ienumerable2);
        }

        public static CAMShapeTool? CreateCAMShape(IReadOnlyList<IDrawObject>? drawObjects)
        {
            if (drawObjects.IsNullOrEmpty())
            {
                return null;
            }
            try
            {
                CAMShapeTool part = new([.. drawObjects]);
                return part.CAMShapeParam.ClosedShapeOuterLayer != null ? part : null;
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
            }
            return null;
        }

        public static CAMShapeTool? CreateCAMShape(CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            return CreateCAMShape(closeShape.CloseShapeParam.DrawingObjects);
        }

        public static CAMShapeTool CreateDirectCAMShape(CloseShapeTool closeShape)
        {
            List<CloseShapeTool> list = [closeShape];
            return new CAMShapeTool(list, null, null);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            CAMShapeParam.RequireClosedShapeOuterLayer().RotateShape(degree, referencePoint);
            CAMShapeParam.ClosedShapeInnerObjects.ForEach(shape =>
            {
                shape.RotateShape(degree, referencePoint);
            });
            CAMShapeParam.MarkingShapes.ForEach(shape =>
            {
                shape.RotateShape(degree, referencePoint);
            });
            CAMShapeParam.OpenShapes.ForEach(shape =>
            {
                shape.RotateShape(degree, referencePoint);
            });
            CAMShapeParam.CommonCutObjects.ForEach(drawObject =>
            {
                drawObject.RotateShape(degree, referencePoint);
            });
            if (!CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                CAMShapeParam.ConnectionDataContainer.Rotate(degree, referencePoint);
            }
            CAMShapeParam.RequireClosedShapeOuterLayer().TopBevelCloseShape?.RotateShape(degree, referencePoint);
            CAMShapeParam.RequireClosedShapeOuterLayer().BottomBevelCloseShape?.RotateShape(degree, referencePoint);
            foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
            {
                closedShapeInnerObject.TopBevelCloseShape?.RotateShape(degree, referencePoint);
                closedShapeInnerObject.BottomBevelCloseShape?.RotateShape(degree, referencePoint);
            }
            RotationAngle += degree;
            ResetDrawingGeometry();
        }

        protected override IDrawObject CloneMembers()
        {
            CAMShapeTool camShape = new()
            {
                ShapeParam = ShapeParam.CloneParameter(),
                Id = Id,
                UniqueID = GenerateNewID("CAM"),
                GroupId = GroupId,
                CommoncutGroupId = CommoncutGroupId,
                Data = Data,
                ShapeName = ShapeName,
                ShowNodePoint = ShowNodePoint,
                OperationMode = OperationMode,
                Rotation = Rotation,
                RotationAngle = RotationAngle,
                RotationAngleAdjusted = RotationAngleAdjusted,
                DrawingFillColor = DrawingFillColor,
                DrawingOffset = DrawingOffset
            };
            return camShape;
        }

        public override RectangleF GetBoundingRectWOThreshold()
        {
            return CAMShapeParam.RequireClosedShapeOuterLayer().BoundingBox;
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.Done;
        }

        internal void InvalidateOverlayGeometry()
        {
            lock (_geomSyncLock)
            {
                overlayOutline = null;
                overlayMarking = null;
                overlayOpen = null;
                overlayCommonCut = null;
                CAMShapeParam.SetDirty(isDirty: true);
            }
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, IBrush lineBrush,
            IDashStyle? strokeStyle, float strokeWidth)
        {
            if (canvas?.Type != CommonEnums.CanvasType.CAM || CAMShapeParam.ClosedShapeOuterLayer == null)
            {
                return;
            }

            RectangleF viewport = canvas.ViewPort;
            if (viewport != default && !viewport.IntersectsWith(BoundingBox)
                && !viewport.Contains(new PointF(CenterOfGravityPoint.X, CenterOfGravityPoint.Y)))
            {
                return;
            }

            if (!canvas.ConfigurationSettings.ShowBevelSideObjects)
            {
                return;
            }

            Geometry? outline, marking, open, commonCutGeometry;
            lock (_geomSyncLock)
            {
                if (CAMShapeParam.IsDirty || overlayOutline == null)
                {
                    overlayOutline = CanvasContour.CreateGeometry(this);
                    overlayMarking = CanvasContour.CreateGeometry(CAMShapeParam.MarkingShapes ?? []);
                    overlayOpen = CanvasContour.CreateGeometry(CAMShapeParam.OpenShapes ?? []);
                    overlayCommonCut = CanvasContour.CreateGeometry(CAMShapeParam.CommonCutObjects ?? []);
                    CAMShapeParam.SetDirty(isDirty: false);
                }
                outline = overlayOutline;
                marking = overlayMarking;
                open = overlayOpen;
                commonCutGeometry = overlayCommonCut;
            }

            ArgumentNullException.ThrowIfNull(target);
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            DrawingGroup drawing = new();
            using (DrawingContext context = drawing.Open())
            {
                if (outline != null)
                {
                    if (canvas.ConfigurationSettings.IsFillPartsWithColor)
                    {
                        context.DrawGeometry(IsShadowShape ? Brushes.Transparent : CamGeometry.PartBrush(colors.PartFillBrushes, DrawingFillColor), null, outline);
                    }
                    else
                    {
                        DrawContour(outline, colors.DrawingColor);
                    }
                }
                if (marking is not null)
                {
                    DrawContour(marking, colors.MarkingColor);
                }
                if (open is not null)
                {
                    DrawContour(open, colors.OpenShapeColor);
                }
                if (commonCutGeometry is not null)
                {
                    DrawContour(commonCutGeometry, colors.CommonCutColor);
                }

                Pen gapPen = new(colors.GetBrush(colors.BackgroundColor), strokeWidth);
                Pen arrowPen = new(colors.GetBrush(colors.SelectedObjectColor), strokeWidth);
                DrawMicroJoints(context, CAMShapeParam.ClosedShapeOuterLayer, gapPen, arrowPen);
                foreach (CloseShapeTool inner in CAMShapeParam.ClosedShapeInnerObjects)
                {
                    DrawMicroJoints(context, inner, gapPen, arrowPen);
                }

                foreach (IDrawObject commonCut in CAMShapeParam.CommonCutObjects ?? [])
                {
                    DrawMicroJoint(context, commonCut, gapPen);
                }

                void DrawContour(Geometry geometry, Color color)
                {
                    if (geometry != null)
                    {
                        context.DrawGeometry(null, new Pen(colors.GetBrush(color), strokeWidth), geometry);
                    }
                }
            }
            ArgumentNullException.ThrowIfNull(target);
            target.DrawAvaloniaLayer(drawing, strokeWidth, EdgeMode.Antialias);
        }

        private static void DrawMicroJoints(DrawingContext context, CloseShapeTool shape, IPen gapPen, IPen arrowPen)
        {
            foreach (IDrawObject item in shape.CloseShapeParam.DrawingObjects)
            {
                DrawMicroJoint(context, item, gapPen);
            }

            if (shape.LeadPoint == null)
            {
                DrawMicroJointArrows(context, shape, arrowPen);
            }
            else if (shape.LeadPoint is MicroJointCloseShapeLeadPoint { ConnectingMicroJointObjects: { } connections })
            {
                foreach (IDrawObject item in connections)
                {
                    DrawMicroJoint(context, item, gapPen);
                }
            }
        }

        private static void DrawMicroJoint(DrawingContext context, IDrawObject item, IPen pen)
        {
            if (LeadHelper.HasMicroJoint(item))
            {
                CanvasObjectDrawing.Draw(context, item, pen);
            }
        }

        private static void DrawMicroJointArrows(DrawingContext context, CloseShapeTool closeShape, IPen pen)
        {
            List<IDrawObject> list = [.. closeShape.CloseShapeParam.DrawingObjects];
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                List<IDrawObject> drawObjects = [];
                if (i == 0 && LeadHelper.HasMicroJoint(drawObject))
                {
                    int num = list.Count - 1;
                    IDrawObject otherDrawObject = list[num];
                    while (LeadHelper.HasMicroJoint(otherDrawObject))
                    {
                        drawObjects.Add(otherDrawObject);
                        list.RemoveAt(num);
                        num--;
                        if (num == 0 || list.Count == 0)
                        {
                            break;
                        }
                        otherDrawObject = list[num];
                    }
                    drawObjects.Reverse();
                }
                while (LeadHelper.HasMicroJoint(drawObject))
                {
                    drawObjects.Add(drawObject);
                    i++;
                    if (i >= list.Count)
                    {
                        break;
                    }
                    drawObject = list[i];
                }
                if (drawObjects.Count == 0)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = drawObjects.First().GetPolylinePoints(isAllPoints: false);
                UnitPoint unitPoint = polylinePoints[0];
                UnitPoint secondUnitPoint = polylinePoints[1];
                if (drawObjects.Count > 1)
                {
                    UnitPoint[] polylinePoints2 = drawObjects[1].GetPolylinePoints(isAllPoints: false);
                    if (polylinePoints2.First().EqualsInPrecision4(unitPoint) || polylinePoints2.Last().EqualsInPrecision4(unitPoint))
                    {
                        unitPoint = polylinePoints.Last();
                        secondUnitPoint = polylinePoints[^2];
                    }
                }
                DrawMicroJointArrow(context, pen, unitPoint, secondUnitPoint);
                polylinePoints = drawObjects.Last().GetPolylinePoints(isAllPoints: false);
                unitPoint = polylinePoints.Last();
                secondUnitPoint = polylinePoints[^2];
                if (drawObjects.Count > 1)
                {
                    UnitPoint[] polylinePoints3 = drawObjects[^2].GetPolylinePoints(isAllPoints: false);
                    if (polylinePoints3.First().EqualsInPrecision4(unitPoint) || polylinePoints3.Last().EqualsInPrecision4(unitPoint))
                    {
                        unitPoint = polylinePoints[0];
                        secondUnitPoint = polylinePoints[1];
                    }
                }
                DrawMicroJointArrow(context, pen, unitPoint, secondUnitPoint);
            }
        }

        private static void DrawMicroJointArrow(DrawingContext context, IPen pen, UnitPoint unitPoint, UnitPoint secondUnitPoint)
        {
            double length = 5.0 * CommonConstants.MMScan;
            double num = ConversionHelper.DegressToRadians(45.0);
            double segmentAngle = LineHelper.LineAngleR(unitPoint, secondUnitPoint, 0.0);
            UnitPoint point = HitUtil.LineEndpointFloating(unitPoint, segmentAngle + num + Math.PI, length, roundToWhole: false);
            UnitPoint otherPoint = HitUtil.LineEndpointFloating(unitPoint, segmentAngle - num + Math.PI, length, roundToWhole: false);
            context.DrawLine(pen, CanvasContour.ToContourPoint(unitPoint), CanvasContour.ToContourPoint(point));
            context.DrawLine(pen, CanvasContour.ToContourPoint(unitPoint), CanvasContour.ToContourPoint(otherPoint));
        }

        public void SetDirtyFlagOn()
        {
            isDirty = true;
            ShapeParam.SetDirty(isDirty: true);
        }

        public void ResetDrawingGeometry()
        {
            lock (_geomSyncLock)
            {
                CAMShapeParam.RequireClosedShapeOuterLayer().InvalidateContourRegion();
                foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
                {
                    closedShapeInnerObject.InvalidateContourRegion();
                }
                foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
                {
                    markingShape.InvalidateContourRegion();
                }
                foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
                {
                    openShape.InvalidateContourRegion();
                }
                isDirty = true;
                InvalidateOverlayGeometry();
                SetDirty();
            }
        }

        public override string GetInfoAsString()
        {
            return $"ID: {Id}, Unique ID: {UniqueID}, Bounding Rectangle: {BoundingBox}, Inner Layers: {CAMShapeParam.ClosedShapeInnerObjects.Count}";
        }

        public override RectangleF GetRectangle()
        {
            return GetBoundingRectWOThreshold();
        }

        public override Envelope GetEnvelope()
        {
            return CAMShapeParam.RequireClosedShapeOuterLayer().GetEnvelope();
        }

        public UnitPoint GetPointOnShapeBorder(ICanvas canvas, UnitPoint unitPoint, ref IDrawObject? drawObject, ref double lineAngle, bool includeBevels = true)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            CloseShapeTool outerLayer = CAMShapeParam.RequireClosedShapeOuterLayer();
            UnitPoint result = FindPointOnPolyline(outerLayer.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
            if (!result.IsEmpty)
            {
                drawObject = outerLayer;
                return result;
            }
            if (includeBevels)
            {
                if (outerLayer.TopBevelCloseShape is { } topBevel)
                {
                    result = FindPointOnPolyline(topBevel.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        drawObject = topBevel;
                        return result;
                    }
                }
                if (outerLayer.BottomBevelCloseShape is { } bottomBevel)
                {
                    result = FindPointOnPolyline(bottomBevel.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        drawObject = bottomBevel;
                        return result;
                    }
                }
            }
            if (!BoundingBox.ContainsIn4Precision(unitPoint.XWhole, unitPoint.YWhole))
            {
                return UnitPoint.Empty;
            }
            foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
            {
                result = FindPointOnPolyline(closedShapeInnerObject.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                if (result.IsEmpty)
                {
                    if (!includeBevels)
                    {
                        continue;
                    }
                    if (closedShapeInnerObject.TopBevelCloseShape != null)
                    {
                        result = FindPointOnPolyline(closedShapeInnerObject.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                        if (!result.IsEmpty)
                        {
                            drawObject = closedShapeInnerObject.TopBevelCloseShape;
                            return result;
                        }
                    }
                    if (closedShapeInnerObject.BottomBevelCloseShape != null)
                    {
                        result = FindPointOnPolyline(closedShapeInnerObject.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                        if (!result.IsEmpty)
                        {
                            drawObject = closedShapeInnerObject.BottomBevelCloseShape;
                            return result;
                        }
                    }
                    continue;
                }
                drawObject = closedShapeInnerObject;
                return result;
            }
            foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
            {
                result = FindPointOnPolyline(markingShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                if (!result.IsEmpty)
                {
                    drawObject = markingShape;
                    return result;
                }
            }
            foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
            {
                result = FindPointOnPolyline(openShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                if (!result.IsEmpty)
                {
                    drawObject = openShape;
                    return result;
                }
            }
            foreach (IDrawObject commonCutObject in CAMShapeParam.CommonCutObjects)
            {
                result = FindPointOnPolyline(commonCutObject.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                if (!result.IsEmpty)
                {
                    drawObject = commonCutObject;
                    return result;
                }
            }
            return UnitPoint.Empty;
        }

        public UnitPoint GetPointOnShapeBorder(ICanvas canvas, UnitPoint unitPoint, ref IDrawObject? drawObject, ref double lineAngle, ref int innerShapeIndex, bool includeBevels = true)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            CloseShapeTool outerLayer = CAMShapeParam.RequireClosedShapeOuterLayer();
            UnitPoint result = FindPointOnPolyline(outerLayer.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
            if (!result.IsEmpty)
            {
                drawObject = outerLayer;
                return result;
            }
            if (includeBevels)
            {
                if (outerLayer.TopBevelCloseShape is { } topBevel)
                {
                    result = FindPointOnPolyline(topBevel.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        drawObject = topBevel;
                        return result;
                    }
                }
                if (outerLayer.BottomBevelCloseShape is { } bottomBevel)
                {
                    result = FindPointOnPolyline(bottomBevel.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        drawObject = bottomBevel;
                        return result;
                    }
                }
            }
            int i = 0;
            CloseShapeTool closeShapeTool;
            while (true)
            {
                if (i < CAMShapeParam.ClosedShapeInnerObjects.Count)
                {
                    closeShapeTool = CAMShapeParam.ClosedShapeInnerObjects[i];
                    result = FindPointOnPolyline(closeShapeTool.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (result.IsEmpty)
                    {
                        if (includeBevels)
                        {
                            if (closeShapeTool.TopBevelCloseShape != null)
                            {
                                result = FindPointOnPolyline(closeShapeTool.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                                if (!result.IsEmpty)
                                {
                                    innerShapeIndex = i;
                                    drawObject = closeShapeTool.TopBevelCloseShape;
                                    return result;
                                }
                            }
                            if (closeShapeTool.BottomBevelCloseShape != null)
                            {
                                result = FindPointOnPolyline(closeShapeTool.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                                if (!result.IsEmpty)
                                {
                                    break;
                                }
                            }
                        }
                        i++;
                        continue;
                    }
                    drawObject = closeShapeTool;
                    innerShapeIndex = i;
                    return result;
                }
                foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
                {
                    result = FindPointOnPolyline(markingShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        drawObject = markingShape;
                        return result;
                    }
                }
                foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
                {
                    result = FindPointOnPolyline(openShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        drawObject = openShape;
                        return result;
                    }
                }
                foreach (IDrawObject commonCutObject in CAMShapeParam.CommonCutObjects)
                {
                    result = FindPointOnPolyline(commonCutObject.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        drawObject = commonCutObject;
                        return result;
                    }
                }
                return UnitPoint.Empty;
            }
            innerShapeIndex = i;
            drawObject = closeShapeTool.BottomBevelCloseShape;
            return result;
        }

        public UnitPoint GetPointOnShapeBorder(ICanvas canvas, UnitPoint unitPoint, ref IDrawObject? firstDrawObject, ref IDrawObject? secondDrawObject, ref double lineAngle, ref int innerShapeIndex, ref BevelCuttingType bevelSide, bool includeBevels = true, bool cuttingShapesOnly = false)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            CloseShapeTool outerLayer = CAMShapeParam.RequireClosedShapeOuterLayer();
            UnitPoint result = FindPointOnCloseShape(outerLayer, unitPoint, canvas, ref lineAngle, cuttingShapesOnly);
            if (!result.IsEmpty)
            {
                firstDrawObject = outerLayer;
                return result;
            }
            if (includeBevels)
            {
                if (outerLayer.TopBevelCloseShape is { } topBevel)
                {
                    result = FindPointOnPolyline(topBevel.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        secondDrawObject = outerLayer;
                        firstDrawObject = topBevel;
                        bevelSide = BevelCuttingType.Top;
                        return result;
                    }
                }
                if (outerLayer.BottomBevelCloseShape is { } bottomBevel)
                {
                    result = FindPointOnPolyline(bottomBevel.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        secondDrawObject = outerLayer;
                        firstDrawObject = bottomBevel;
                        bevelSide = BevelCuttingType.Bottom;
                        return result;
                    }
                }
            }
            int num = 0;
            CloseShapeTool closeShapeTool;
            while (true)
            {
                if (num < CAMShapeParam.ClosedShapeInnerObjects.Count)
                {
                    closeShapeTool = CAMShapeParam.ClosedShapeInnerObjects[num];
                    result = FindPointOnCloseShape(closeShapeTool, unitPoint, canvas, ref lineAngle, cuttingShapesOnly);
                    if (result.IsEmpty)
                    {
                        if (includeBevels)
                        {
                            if (closeShapeTool.TopBevelCloseShape != null)
                            {
                                result = FindPointOnPolyline(closeShapeTool.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                                if (!result.IsEmpty)
                                {
                                    innerShapeIndex = num;
                                    secondDrawObject = closeShapeTool;
                                    firstDrawObject = closeShapeTool.TopBevelCloseShape;
                                    bevelSide = BevelCuttingType.Top;
                                    return result;
                                }
                            }
                            if (closeShapeTool.BottomBevelCloseShape != null)
                            {
                                result = FindPointOnPolyline(closeShapeTool.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                                if (!result.IsEmpty)
                                {
                                    break;
                                }
                            }
                        }
                        num++;
                        continue;
                    }
                    firstDrawObject = closeShapeTool;
                    innerShapeIndex = num;
                    return result;
                }
                foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
                {
                    result = FindPointOnPolyline(markingShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        firstDrawObject = markingShape;
                        return result;
                    }
                }
                foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
                {
                    result = FindPointOnPolyline(openShape.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        firstDrawObject = openShape;
                        return result;
                    }
                }
                foreach (IDrawObject commonCutObject in CAMShapeParam.CommonCutObjects)
                {
                    result = FindPointOnPolyline(commonCutObject.GetPolylinePoints(isAllPoints: true), unitPoint, canvas, ref lineAngle);
                    if (!result.IsEmpty)
                    {
                        firstDrawObject = commonCutObject;
                        return result;
                    }
                }
                return UnitPoint.Empty;
            }
            innerShapeIndex = num;
            secondDrawObject = closeShapeTool;
            firstDrawObject = closeShapeTool.BottomBevelCloseShape;
            bevelSide = BevelCuttingType.Bottom;
            return result;
        }

        private static UnitPoint FindPointOnPolyline(UnitPoint[]? unitPoints, UnitPoint unitPoint, ICanvas canvas, ref double lineAngle)
        {
            if (unitPoints == null)
            {
                return UnitPoint.Empty;
            }
            int segmentCount = unitPoints.Length - 1;
            double hitWidth = canvas.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            int i = 0;
            while (true)
            {
                if (i < segmentCount)
                {
                    if (LineHelper.IsPointInLine(unitPoints[i], unitPoints[i + 1], unitPoint, hitWidth))
                    {
                        break;
                    }
                    i++;
                    continue;
                }
                return UnitPoint.Empty;
            }
            lineAngle = LineHelper.LineAngle(unitPoints[i], unitPoints[i + 1]);
            return LineHelper.NearestPointOnLine(unitPoints[i], unitPoints[i + 1], unitPoint, isUnbounded: false);
        }

        private static UnitPoint FindPointOnCloseShape(CloseShapeTool closeShape, UnitPoint unitPoint, ICanvas canvas, ref double lineAngle, bool cuttingShapesOnly = false)
        {
            double hitWidth = canvas.CoOrdinateSys.GetHitWidth();
            if (hitWidth > 3.0)
            {
                hitWidth = 3.0;
            }
            return closeShape.GetExactPointOnShapeBorder(unitPoint, isAllPoints: true, ref lineAngle, hitWidth, cuttingShapesOnly);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return IsAddingOrDeletingBevel(canvas) ? IsOnOutline(point, canvas) : IsExtendingBevel(canvas) ? IsOnBevelOutline(point, canvas) : ContainsMaterialPoint(point);
        }

        internal bool ContainsMaterialPoint(UnitPoint point)
        {
            return CAMShapeParam.RequireClosedShapeOuterLayer().IsPointInside(point) &&
            CAMShapeParam.ClosedShapeInnerObjects.All(hole => !hole.IsPointInside(point));
        }

        private bool IsOnOutline(UnitPoint unitPoint, ICanvas canvas)
        {
            if (CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.GetPointInShape(canvas, unitPoint)))
            {
                return true;
            }
            foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (closedShapeInnerObject.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.GetPointInShape(canvas, unitPoint)))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool IsAddingOrDeletingBevel(ICanvas canvas)
        {
            return canvas is CommonCanvas commonCanvas && (commonCanvas.CurrentCommand is BevelCommand || commonCanvas.CurrentCommand is DeleteBevelCommand);
        }

        private static bool IsExtendingBevel(ICanvas canvas)
        {
            return canvas is CommonCanvas commonCanvas && commonCanvas.CurrentCommand is ExtendBevelCommand;
        }

        private bool IsOnBevelOutline(UnitPoint unitPoint, ICanvas canvas)
        {
            CloseShapeTool outerLayer = CAMShapeParam.RequireClosedShapeOuterLayer();
            if (outerLayer.TopBevelCloseShape is { } topBevel && topBevel.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.GetPointInShape(canvas, unitPoint)))
            {
                return true;
            }
            if (outerLayer.BottomBevelCloseShape is { } bottomBevel && bottomBevel.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.GetPointInShape(canvas, unitPoint)))
            {
                return true;
            }
            foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (closedShapeInnerObject.TopBevelCloseShape == null || !closedShapeInnerObject.TopBevelCloseShape.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.GetPointInShape(canvas, unitPoint)))
                {
                    if (closedShapeInnerObject.BottomBevelCloseShape != null && closedShapeInnerObject.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.Any(drawObject => drawObject.GetPointInShape(canvas, unitPoint)))
                    {
                        return true;
                    }
                    continue;
                }
                return true;
            }
            return false;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            PolyLineTool polyLine = GetPolyLine();
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < polyLine.PolyLineParam.PolylinePoints.Count)
                {
                    ArgumentNullException.ThrowIfNull(canvas);
                    if (CircleHelper.CircleHitPoint(polyLine.PolyLineParam.PolylinePoints[num], canvas.CoOrdinateSys.GetHitWidth(), pointToCheck))
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return PointToEdit;
            }
            PointToEdit = num;
            return PointToEdit;
        }

        public override UnitPoint GetCenterPoint()
        {
            UnitPoint center = CenterOfGravityPoint;
            if (!center.IsEmpty && !center.IsNull)
            {
                return center;
            }

            RectangleF bounds = BoundingBox;
            return bounds.IsEmpty ? UnitPoint.Empty : RectangleHelper.RectangleCenterPoint(bounds);
        }

        internal override Entity? GetDXFEntity()
        {
            return null;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShape =>
            {
                closeShape.GetGCodeEntity(sr, hasBevelLead, bevelCutting);
            });
            CAMShapeParam.RequireClosedShapeOuterLayer().GetGCodeEntity(sr, hasBevelLead, bevelCutting);
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            List<UnitPoint> unitPoints = [.. CAMShapeParam.RequireClosedShapeOuterLayer().GetPolylinePoints(isAllPoints: false)];
            CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShape =>
            {
                unitPoints.AddRange(closeShape.GetPolylinePoints(isAllPoints: false));
            });
            return [.. unitPoints];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            List<UnitPoint> unitPoints = [.. CAMShapeParam.RequireClosedShapeOuterLayer().GetPolyLinePointsForDirection() ?? []];
            CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShape =>
            {
                unitPoints.AddRange(closeShape.GetPolyLinePointsForDirection() ?? []);
            });
            return [.. unitPoints];
        }

        public bool IsIntersectWith(CAMShapeTool camshapeTool0)
        {
            ArgumentNullException.ThrowIfNull(camshapeTool0);
            return CAMShapeParam.RequireClosedShapeOuterLayer().IsIntersectWith(camshapeTool0.CAMShapeParam.RequireClosedShapeOuterLayer());
        }

        public List<IDrawObject> GetDrawingObjects()
        {
            List<IDrawObject> list = [];
            if (CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                list.AddRange(CAMShapeParam.RequireClosedShapeOuterLayer().CloseShapeParam.DrawingObjects);
            }
            if (!CAMShapeParam.ClosedShapeInnerObjects.IsNullOrEmpty())
            {
                foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
                {
                    list.AddRange(closedShapeInnerObject.CloseShapeParam.DrawingObjects);
                }
            }
            if (!CAMShapeParam.MarkingShapes.IsNullOrEmpty())
            {
                List<IDrawObject> drawObjects = [.. CAMShapeParam.MarkingShapes.SelectMany(shape => shape.CloseShapeParam.DrawingObjects)];
                drawObjects.ForEach(drawObject =>
                {
                    drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Marking;
                });
                list.AddRange(drawObjects);
            }
            if (!CAMShapeParam.OpenShapes.IsNullOrEmpty())
            {
                List<IDrawObject> otherDrawObjects = [.. CAMShapeParam.OpenShapes.SelectMany(shape => shape.CloseShapeParam.DrawingObjects)];
                otherDrawObjects.ForEach(drawObject =>
                {
                    drawObject.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
                });
                list.AddRange(otherDrawObjects);
            }
            if (!CAMShapeParam.CommonCutObjects.IsNullOrEmpty())
            {
                List<IDrawObject> thirdDrawObjects = [.. CAMShapeParam.CommonCutObjects];
                thirdDrawObjects.ForEach(drawObject =>
                {
                    drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                });
                list.AddRange(thirdDrawObjects);
            }
            return list;
        }

        public override double Area()
        {
            double num = CAMShapeParam.RequireClosedShapeOuterLayer().Area();
            double innerArea = CAMShapeParam.ClosedShapeInnerObjects.Sum(closeShape => closeShape.Area());
            return num - innerArea;
        }

        public override UnitPoint Minimum()
        {
            return CAMShapeParam.RequireClosedShapeOuterLayer().Minimum();
        }

        public override UnitPoint Maximum()
        {
            return CAMShapeParam.RequireClosedShapeOuterLayer().Maximum();
        }

        public double GetNetArea()
        {
            double netArea = CAMShapeParam.RequireClosedShapeOuterLayer().GetNetArea();
            double num = CAMShapeParam.ClosedShapeInnerObjects.Sum(closeShape => closeShape.GetNetArea());
            return netArea - num;
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            List<UnitPoint> candidates = [.. GetContourTools()
                .Select(contour => contour.GetNearestPointOnShape(referencePoint, type))
                .Where(point => !point.IsEmpty && !point.IsNull)];
            return candidates.Count == 0 ? UnitPoint.Empty : PointHelper.GetNearestPoint(referencePoint, candidates);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> endpoints = [];
            foreach (CloseShapeTool contour in GetContourTools())
            {
                if (contour.GetEndPointsInfo() is { } contourEndpoints)
                {
                    endpoints.AddRange(contourEndpoints);
                }
            }
            return endpoints;
        }

        private IEnumerable<CloseShapeTool> GetContourTools()
        {
            if (CAMShapeParam?.ClosedShapeOuterLayer != null)
            {
                yield return CAMShapeParam.ClosedShapeOuterLayer;
            }

            if (CAMShapeParam?.ClosedShapeInnerObjects.IsNullOrEmpty() == false)
            {
                foreach (CloseShapeTool contour in CAMShapeParam.ClosedShapeInnerObjects)
                {
                    if (contour != null)
                    {
                        yield return contour;
                    }
                }
            }
        }

        public CAMShapeTool? Offset(double offsetBy, bool isInsideOffset, bool cloneShapes = false)
        {
            if (CAMShapeParam?.ClosedShapeOuterLayer is not { } outer)
            {
                return null;
            }
            CloseShapeTool outerSource = cloneShapes ? (CloseShapeTool)outer.Clone() : outer;
            CloseShapeTool? offsetOuter = outerSource.Offset(offsetBy, isInsideOffset, cloneShapes);
            if (offsetOuter == null)
            {
                return null;
            }
            double minimumSize = offsetBy * 2.0;
            int innerCount = CAMShapeParam.ClosedShapeInnerObjects.Count;
            List<CloseShapeTool> closeShapes = cloneShapes ? [.. CAMShapeParam.ClosedShapeInnerObjects.Select(inner => (CloseShapeTool)inner.Clone())] : CAMShapeParam.ClosedShapeInnerObjects;
            List<CloseShapeTool> list = [offsetOuter];
            List<CloseShapeTool> otherCloseShapes = list;
            isInsideOffset = !isInsideOffset;
            CloseShapeTool?[] thirdCloseShapes = new CloseShapeTool?[innerCount];
            _ = Parallel.For(0, innerCount, num =>
            {
                CloseShapeTool otherCloseShape = closeShapes[num];
                RectangleF boundingBox = otherCloseShape.BoundingBox;
                if (!boundingBox.Height.LessOrEqualsInPrecision(minimumSize, 0.001) && !boundingBox.Width.LessOrEqualsInPrecision(minimumSize, 0.001))
                {
                    otherCloseShape.IsOuterShape = Data == null && innerCount > 1 && otherCloseShape.IsOuterShape;
                    CloseShapeTool? thirdCloseShape = otherCloseShape.Offset(offsetBy, isInsideOffset);
                    if (thirdCloseShape != null)
                    {
                        thirdCloseShapes[num] = thirdCloseShape;
                    }
                }
            });
            otherCloseShapes.AddRange(thirdCloseShapes.OfType<CloseShapeTool>());
            List<CloseShapeTool> fourthCloseShapes = CAMShapeParam.MarkingShapes;
            if (cloneShapes && !fourthCloseShapes.IsNullOrEmpty())
            {
                fourthCloseShapes = [.. fourthCloseShapes.Select(inner => (CloseShapeTool)inner.Clone())];
            }
            List<CloseShapeTool> closeShapeTools = CAMShapeParam.OpenShapes;
            if (cloneShapes && !closeShapeTools.IsNullOrEmpty())
            {
                closeShapeTools = [.. closeShapeTools.Select(inner => (CloseShapeTool)inner.Clone())];
            }
            List<IDrawObject> drawObjects = CAMShapeParam.CommonCutObjects;
            if (cloneShapes && !drawObjects.IsNullOrEmpty())
            {
                drawObjects = [.. drawObjects.Select(drawObject => drawObject.Clone())];
            }
            CAMShapeTool? cAMShapeTool = CreateCAMShape(otherCloseShapes, fourthCloseShapes, closeShapeTools, drawObjects);
            if (cAMShapeTool == null)
            {
                return null;
            }
            cAMShapeTool.UniqueID = UniqueID;
            cAMShapeTool.DrawingFillColor = DrawingFillColor;
            cAMShapeTool.Rotation = Rotation;
            cAMShapeTool.RotationAngle = RotationAngle;
            cAMShapeTool.RotationAngleAdjusted = RotationAngleAdjusted;
            return cAMShapeTool;
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            if (CAMShapeParam.RequireClosedShapeOuterLayer().Offset(offsetBy, isInsideOffset, (CloseShapeTool)closeShape.Clone(), canResolveLoops) is not CloseShapeTool closeShapeTool)
            {
                return null;
            }
            List<CloseShapeTool> list = [];
            bool isInsideOffset2 = !isInsideOffset;
            for (int i = 0; i < CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool otherCloseShape = CAMShapeParam.ClosedShapeInnerObjects[i];
                if (otherCloseShape.BoundingBox.Height.LessOrEqualsInPrecision(offsetBy * 2.0, 0.001) || otherCloseShape.BoundingBox.Width.LessOrEqualsInPrecision(offsetBy * 2.0, 0.001))
                {
                    continue;
                }
                otherCloseShape.IsOuterShape = Data == null && CAMShapeParam.ClosedShapeInnerObjects.Count > 1 && CAMShapeParam.ClosedShapeInnerObjects[i].IsOuterShape;
                CloseShapeTool thirdCloseShape = (CloseShapeTool)otherCloseShape.Clone();
                if (otherCloseShape.Offset(offsetBy, isInsideOffset2, thirdCloseShape, canResolveLoops: false) is CloseShapeTool offsetInnerShape)
                {
                    CAMShapeTool cAMShapeTool = new(offsetInnerShape.CloseShapeParam.DrawingObjects);
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        list.Add(offsetInnerShape);
                    }
                }
            }
            CAMShapeTool camShape = New(Id, closeShapeTool, list, CAMShapeParam.MarkingShapes, CAMShapeParam.OpenShapes, CAMShapeParam.CommonCutObjects);
            camShape.Id = Id;
            camShape.UniqueID = UniqueID;
            camShape.DrawingFillColor = DrawingFillColor;
            camShape.Rotation = Rotation;
            camShape.RotationAngle = RotationAngle;
            camShape.RotationAngleAdjusted = RotationAngleAdjusted;
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camShape.Clone();
            if (cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer is not { } outerLayer)
            {
                return null;
            }
            List<CloseShapeTool> closeShapes = [outerLayer];
            List<CloseShapeTool> otherCloseShapes = closeShapes;
            otherCloseShapes.AddRange([.. cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects]);
            CAMShapeTool? cAMShapeTool3 = CreateCAMShapeV2(otherCloseShapes, cAMShapeTool2.CAMShapeParam.MarkingShapes, cAMShapeTool2.CAMShapeParam.OpenShapes, cAMShapeTool2.CAMShapeParam.CommonCutObjects);
            return cAMShapeTool3 != null ? camShape : (IDrawObject?)null;
        }

        public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
        {
            CAMShapeParam.ClosedShapeInnerObjects.ForEach(closeShape =>
            {
                closeShape.GetLXDEntity(list, pointOnShape);
            });
            CAMShapeParam.RequireClosedShapeOuterLayer().GetLXDEntity(list, pointOnShape);
        }

        public CloseShapeTool? OffsetPart(double offsetBy)
        {
            CAMShapeTool cAMShapeTool = (CAMShapeTool)Clone();
            CloseShapeTool? outerLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
            if (outerLayer is null)
            {
                return null;
            }
            if (outerLayer.Offset(offsetBy, isInsideOffset: false, outerLayer, canResolveLoops: false) is not CloseShapeTool closeShapeTool)
            {
                return null;
            }
            if (!closeShapeTool.GeometryOffset.IsZero)
            {
                closeShapeTool.SetBoundingBox();
            }
            return closeShapeTool;
        }

        public CloseShapeTool? OffsetPart(double offsetBy, bool isOuterOnly)
        {
            if (!isOuterOnly)
            {
                return OffsetPart(offsetBy);
            }
            CAMShapeTool cAMShapeTool = (CAMShapeTool)Clone();
            CloseShapeTool? outerLayer = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
            if (outerLayer is null)
            {
                return null;
            }
            if (outerLayer.ReverseOffset(offsetBy, isInsideOffset: false, outerLayer, handleLoops: true) is not CloseShapeTool closeShapeTool)
            {
                return null;
            }
            if (!closeShapeTool.GeometryOffset.IsZero)
            {
                closeShapeTool.SetBoundingBox();
            }
            return closeShapeTool;
        }

        public override EntityObject? GetNetDXFEntity()
        {
            return null;
        }

        [ProtoAfterDeserialization]
        [OnDeserialized]
        private void RestoreCommonCutGroup(StreamingContext streamingContext)
        {
            if (CommoncutGroupId == -1)
            {
                CommoncutGroupId = CommonConstants.DefaultCommonCutGroupId;
            }
        }

    }
}
