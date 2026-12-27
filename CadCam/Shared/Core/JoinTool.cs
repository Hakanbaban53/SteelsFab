using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Runtime.Serialization;
using System.Diagnostics;
using System.Globalization;
using SteelsFab.CommonResources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class JoinTool : IDrawObject
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            mPolylinePoints ??= [];
            PolylinePointsAll ??= [];
        }

        [NonSerialized]
        private RectangleF mBoundingBox = RectangleF.Null;

        [NonSerialized]
        private UnitPoint mCenter = UnitPoint.Null;

        [NonSerialized]
        private double mArea = double.PositiveInfinity;

        [NonSerialized]
        private List<UnitPoint> mPolylinePoints = [];

        public JointToolParameter JointToolParameter => (JointToolParameter)ShapeParam;

        public UnitPoint DistanceOffset
        {
            get => mOffset; set => mOffset = value;
        }

        public UnitPoint FirstShapePoint
        {
            get
            {
                if (mFirstShapePoint.IsNull)
                {
                    mFirstShapePoint = JointToolParameter.DrawingObjects[0].ShapeParam.Points[0];
                }
                return !_geometryOffset.IsZero ? mFirstShapePoint + _geometryOffset : mFirstShapePoint;
            }

            set => mFirstShapePoint = value;
        }

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.JoinTool;

        public override int MaxDrawingPoints => -1;

        public override bool IsCloseShape => false;

        public RectangleF BoundingBox
        {
            get
            {
                if (mBoundingBox.IsNull)
                {
                    SetBoundingBox();
                }
                return !_geometryOffset.IsNaN && !_geometryOffset.IsZero
                    ? new RectangleF(mBoundingBox.X + _geometryOffset.XWhole, mBoundingBox.Y + _geometryOffset.YWhole, mBoundingBox.Width, mBoundingBox.Height)
                    : mBoundingBox;
            }

            set => mBoundingBox = value;
        }

        public UnitPoint CenterOfGravityPoint
        {
            get
            {
                if (mCenter.IsNull)
                {
                    SetCenterOfGravity();
                }
                return !_geometryOffset.IsZero ? mCenter + _geometryOffset : mCenter;
            }

            set => mCenter = value;
        }

        public double BoundingArea
        {
            get
            {
                if (mArea.IsNull())
                {
                    SetArea();
                }
                return mArea;
            }

            set => mArea = value;
        }

        public List<UnitPoint> PolylinePoints
        {
            get
            {
                if (mPolylinePoints.Count == 0)
                {
                    mPolylinePoints.AddRange(GetPolylinePoints(isAllPoints: false));
                }
                return !_geometryOffset.IsZero
                    ? [.. mPolylinePoints.Select(unitPoint => unitPoint + _geometryOffset)]
                    : mPolylinePoints;
            }
            set
            {
                mPolylinePoints = value;
                FirstShapePoint = mPolylinePoints.ElementAtOrDefault(0);
            }
        }

        public List<UnitPoint> PolylinePointsDirect
        {
            get
            {
                if (mPolylinePoints.Count == 0)
                {
                    mPolylinePoints.AddRange(GetPolylinePoints(isAllPoints: false));
                }
                return mPolylinePoints;
            }
        }

        [field: NonSerialized]
        [LegacyName("_mPolylinePointsAll")]
        public List<UnitPoint> PolylinePointsAll { get; set; } = [];

        public RectangleF CurrentLocation => BoundingBox;

        private JoinTool(JointToolParameter parameter)
        {
            ShapeParam = parameter;
        }

        public static JoinTool GetJoinTool(JointToolParameter parameter)
        {
            return new JoinTool(parameter);
        }

        protected override IDrawObject CloneMembers()
        {
            JointToolParameter jointToolParameter = new();
            JointToolParameter.DrawingObjects.ForEach(drawObject =>
            {
                IDrawObject item = drawObject.Clone();
                jointToolParameter.DrawingObjects.Add(item);
            });
            JoinTool joinTool = new(jointToolParameter)
            {
                FamilyId = FamilyId,
                BoundingArea = BoundingArea,
                CenterOfGravityPoint = CenterOfGravityPoint - GeometryOffset,
                GeometryOffset = GeometryOffset,
                OperationMode = OperationMode
            };
            return joinTool;
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.Done;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle? strokeStyle, float strokeWidth)
        {
            JointToolParameter.DrawingObjects.ForEach(child =>
            {
                IDrawObject drawObject = child.Clone();
                if (!GeometryOffset.IsZero)
                {
                    drawObject.ShapeParam.AddOffset(GeometryOffset);
                }
                if (drawObject.ObjectType == CommonEnums.EShape.Spline && IsSelected)
                {
                    bool isSelected = drawObject.IsSelected;
                    drawObject.IsSelected = true;
                    drawObject.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
                    drawObject.IsSelected = isSelected;
                }
                else
                {
                    drawObject.DrawShapeDx(target, canvas, lineBrush, strokeStyle, strokeWidth);
                }
            });
        }

        public override string GetInfoAsString()
        {
            if (RoundedRectangle.TryRead(this, out RectangleF outline, out double radius))
            {
                static string Part(string key, double value)
                {
                    return $"{CustomResourceManager.GetUIMessage(key)}= {value.RoundToThreePrecision().ToString(CultureInfo.CurrentCulture)}";
                }

                return $"{CustomResourceManager.GetUIMessage("RECTANGLE")} : {Part("WIDTH", outline.Width)} | {Part("HEIGHT", outline.Height)} | {Part("RADIUS", radius)}";
            }
            return "Join Tool : Total " + JointToolParameter.DrawingObjects.Count + " Objects";
        }

        public RectangleF GetBoundingRectangle()
        {
            RectangleF rectangleF = JointToolParameter.DrawingObjects[0].GetBoundingRect();
            for (int i = 1; i < JointToolParameter.DrawingObjects.Count; i++)
            {
                rectangleF = RectangleF.Union(rectangleF, JointToolParameter.DrawingObjects[i].GetBoundingRect());
            }
            return rectangleF;
        }

        public override RectangleF GetRectangle()
        {
            return GetBoundingRectangle();
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.GetObjectsEnvelope(JointToolParameter.DrawingObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            foreach (IDrawObject drawObject in JointToolParameter.DrawingObjects)
            {
                bool pointInShape = drawObject.GetPointInShape(canvas, point);
                if (!pointInShape && drawObject.ObjectType == CommonEnums.EShape.Spline)
                {
                    bool isSelected = drawObject.IsSelected;
                    drawObject.IsSelected = true;
                    pointInShape = drawObject.GetPointInShape(canvas, point);
                    drawObject.IsSelected = isSelected;
                }
                if (pointInShape)
                {
                    return true;
                }
            }
            return false;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            PointToEdit = -1;
            foreach (IDrawObject drawObject in JointToolParameter.DrawingObjects)
            {
                PointToEdit = drawObject.IsHitPoint(canvas, pointToCheck);
                if (PointToEdit >= 0)
                {
                    break;
                }
            }
            return PointToEdit;
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return ChainPoints(drawObject => drawObject.GetPolylinePoints(isAllPoints));
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return ChainPoints(drawObject => drawObject.GetPolyLinePointsForDirection() ?? throw new UnreachableException("GetPolyLinePointsForDirection has no value."));
        }

        /// <summary>Joins the points of the objects end to end, turning either side round where needed.</summary>
        private UnitPoint[] ChainPoints(Func<IDrawObject, UnitPoint[]> getPoints)
        {
            List<UnitPoint> chain = [];
            for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
            {
                List<UnitPoint> points = [.. getPoints(JointToolParameter.DrawingObjects[i])];
                if (i == 0)
                {
                    chain.AddRange(points);
                    continue;
                }
                if (TryAlign(chain, points))
                {
                    points.RemoveAt(0);
                }
                chain.AddRange(points);
            }
            chain.Reverse();
            return [.. chain];
        }

        /// <summary>Turns the lists so that <paramref name="points"/> starts where <paramref name="chain"/> ends.</summary>
        private static bool TryAlign(List<UnitPoint> chain, List<UnitPoint> points)
        {
            if (IsSameWholePoint(chain[^1], points[0]))
            {
                return true;
            }
            if (IsSameWholePoint(chain[^1], points[^1]))
            {
                points.Reverse();
                return true;
            }
            if (IsSameWholePoint(chain[0], points[0]))
            {
                chain.Reverse();
                return true;
            }
            if (IsSameWholePoint(chain[0], points[^1]))
            {
                chain.Reverse();
                points.Reverse();
                return true;
            }
            return false;
        }

        private static bool IsSameWholePoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return Convert.ToInt32(firstUnitPoint.X) == Convert.ToInt32(secondUnitPoint.X) && Convert.ToInt32(firstUnitPoint.Y) == Convert.ToInt32(secondUnitPoint.Y);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
            {
                JointToolParameter.DrawingObjects[i].RotateShape(degree, referencePoint);
            }
            mBoundingBox = RectangleF.Null;
            if (!mCenter.IsNull && !mCenter.IsZero)
            {
                mCenter = PointHelper.GetRotatedPoint(mCenter, referencePoint, degree);
            }
            mFirstShapePoint = UnitPoint.Null;
            JointToolParameter.SetDirty(isDirty: true);
        }

        public override UnitPoint GetCenterPoint()
        {
            double num = 0.0;
            double y = 0.0;
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
            int pointCount = polylinePoints.Length - 1;
            for (int i = 0; i < pointCount; i++)
            {
                num += polylinePoints[i].X;
                y += polylinePoints[i].Y;
            }
            return new UnitPoint(num / pointCount, y / pointCount);
        }

        internal override Entity GetDXFEntity()
        {
            return CreateLwPolyline(JointToolParameter.DrawingObjects);
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            JointToolParameter.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.GetGCodeEntity(sr, hasBevelLead);
            });
        }

        public override double Area()
        {
            return JointToolParameter.DrawingObjects.Count != 1 ? CloseShapeTool.PolygonArea(PolylinePoints, out mIsCogAreaPositive) : JointToolParameter.DrawingObjects[0].Area();
        }

        public override UnitPoint CenterOfGravity()
        {
            return JointToolParameter.DrawingObjects.Count != 1 ? CloseShapeTool.PolygonCenterOfGravity(PolylinePoints, BoundingArea, mIsCogAreaPositive) : JointToolParameter.DrawingObjects[0].CenterOfGravity();
        }

        public static JoinTool? CreateJoinToolFromShapes(IReadOnlyList<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count == 0)
            {
                return null;
            }
            JointToolParameter jointToolParameter = new();
            foreach (IDrawObject drawing in drawObjects)
            {
                jointToolParameter.DrawingObjects.Add(ShapeHelper.CloneDrawingObjectWithSameId(drawing));
            }
            JoinTool joinTool = (JoinTool)ShapeFactory.CreateShape(CommonEnums.EShape.JoinTool, jointToolParameter);
            joinTool.OperationMode = drawObjects[0].OperationMode;
            joinTool.MarkingGroupId = drawObjects[0].MarkingGroupId;
            return joinTool;
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            if (JointToolParameter?.DrawingObjects.IsNullOrEmpty() != false)
            {
                return UnitPoint.Empty;
            }

            List<UnitPoint> candidates = [.. JointToolParameter.DrawingObjects
                .Where(drawingObject => drawingObject != null)
                .Select(drawingObject => drawingObject.GetNearestPointOnShape(referencePoint, type))
                .Where(point => !point.IsEmpty && !point.IsNull)];
            return candidates.Count == 0 ? UnitPoint.Empty : PointHelper.GetNearestPoint(referencePoint, candidates);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            if (JointToolParameter?.DrawingObjects.IsNullOrEmpty() != false)
            {
                return [];
            }

            List<EndPointsInfo> endpoints = [];
            foreach (IDrawObject drawingObject in JointToolParameter.DrawingObjects)
            {
                if (drawingObject?.GetEndPointsInfo() is { } childEndpoints)
                {
                    endpoints.AddRange(childEndpoints);
                }
            }
            return endpoints;
        }

        public override UnitPoint Minimum()
        {
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
            return new UnitPoint(polylinePoints.Min(point => point.XWhole), polylinePoints.Min(point => point.YWhole));
        }

        public override UnitPoint Maximum()
        {
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
            return new UnitPoint(polylinePoints.Max(point => point.XWhole), polylinePoints.Max(point => point.YWhole));
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            return CollectSnapPoints(snapPointMode, canvas, snapPointSettings, mousePoint, newDrawingObject);
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> snapPoints = CollectSnapPoints(CommonEnums.SnapPointMode.NonCalculative, canvas, snapPointSettings, mousePoint, newDrawingObject);
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, snapPoints);
        }

        private List<ISnapPoint> CollectSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            foreach (IDrawObject drawObject in JointToolParameter.DrawingObjects)
            {
                List<ISnapPoint>? snapPoints = drawObject?.GetSnapPoints(snapPointMode, canvas, snapPointSettings, mousePoint, newDrawingObject);
                if (snapPoints.IsNullOrEmpty())
                {
                    continue;
                }
                foreach (ISnapPoint candidate in snapPoints)
                {
                    if (!list.Exists(snapPoint => snapPoint.SnapPoint.EqualsInPrecision4(candidate.SnapPoint)))
                    {
                        list.Add(candidate);
                    }
                }
            }
            return list;
        }

        public void SetBoundingBox()
        {
            mBoundingBox = GetBoundingRectangle();
        }

        public void SetArea()
        {
            mArea = Area();
        }

        public void SetCenterOfGravity()
        {
            mCenter = CenterOfGravity();
        }

        public override EntityObject? GetNetDXFEntity()
        {
            if (!IsDxfHatch)
            {
                return CreatePolyline2D(JointToolParameter.DrawingObjects);
            }

            List<HatchBoundaryPath> paths = [];
            foreach (JoinTool loop in JointToolParameter.DrawingObjects.OfType<JoinTool>())
            {
                List<EntityObject> edges = [];
                foreach (IDrawObject edge in loop.JointToolParameter.DrawingObjects)
                {
                    if (edge.GetNetDXFEntity() is not { } entity)
                    {
                        return null;
                    }
                    edges.Add(entity);
                }
                if (edges.Count == 0)
                {
                    return null;
                }
                paths.Add(new HatchBoundaryPath(edges));
            }
            return paths.Count == 0 ? null : new Hatch(HatchPattern.Solid, paths, associative: false);
        }

        private Polyline2D? CreatePolyline2D(List<IDrawObject> drawingObjects)
        {
            string markgroupIdInCommentFormat = GetMarkgroupIdInCommentFormat(MarkingGroupId);
            List<IDrawObject> drawObjects = ConvertToBasicShapes(drawingObjects).CloneWithSameId();
            if (drawObjects.Count == 0)
            {
                return null;
            }

            ShapeHelper.ArrangeShapesInStartEndFormat(ref drawObjects);
            bool closed = ShapeHelper.GetStartPoint(drawObjects[0]).IsConnected(ShapeHelper.GetEndPoint(drawObjects[^1]), 1e-9);
            List<Polyline2DVertex> list = [.. drawObjects.Select(drawObject => CreatePolyline2DVertex(drawObject, atStart: true))];
            if (!closed)
            {
                list.Add(CreatePolyline2DVertex(drawObjects[^1], atStart: false));
            }

            Polyline2D lwPolyline = new(list, closed)
            {
                Color = new AciColor(OperationMode.ToColorCode())
            };
            lwPolyline.SetDxfComment(markgroupIdInCommentFormat);
            return lwPolyline;
        }

        private static List<IDrawObject> ConvertToBasicShapes(List<IDrawObject> drawObjects)
        {
            return ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(drawObjects);
        }

        private static Polyline2DVertex CreatePolyline2DVertex(IDrawObject drawObject, bool atStart)
        {
            if (!atStart)
            {
                UnitPoint endPoint = ShapeHelper.GetEndPoint(drawObject);
                return new Polyline2DVertex(endPoint.XWhole, endPoint.YWhole);
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(drawObject);
            return drawObject.ObjectType is CommonEnums.EShape.Curve or CommonEnums.EShape.Arc or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3
                ? new Polyline2DVertex(startPoint.XWhole, startPoint.YWhole, GetBulge(GetSweepAngle(drawObject)))
                : new Polyline2DVertex(startPoint.XWhole, startPoint.YWhole);
        }

        private static double GetBulge(double sweepAngle)
        {
            return Math.Tan(ConversionHelper.DegressToRadians(sweepAngle / 4.0));
        }

        private static double GetSweepAngle(IDrawObject drawObject)
        {
            switch (drawObject)
            {
                default:
                    return 0.0;
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveParameter curveParam = curve.CurveParam;
                        return curveParam.SweepAngle;
                    }
                case { ObjectType: CommonEnums.EShape.Arc2 }:
                case { ObjectType: CommonEnums.EShape.Arc3 }:
                    return ((Arc3Tool)drawObject).Arc3Param.SweepAngle;
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    return arc.ArcParam.SweepAngle;
            }
        }

        private LWPolyLine CreateLwPolyline(List<IDrawObject> drawObjects)
        {
            string layer = "0";
            LWPolyLine polyline = new(layer, OperationMode.ToColorCode());
            List<IDrawObject> shapes = ConvertToBasicShapes(drawObjects).CloneWithSameId();
            ShapeHelper.ArrangeShapesInStartEndFormat(ref shapes);
            foreach (IDrawObject shape in shapes)
            {
                Polyline2DVertex start = CreatePolyline2DVertex(shape, atStart: true);
                polyline.AddVertex(new Vertex(start.Position.X, start.Position.Y, layer, start.Bulge));
            }
            UnitPoint end = ShapeHelper.GetEndPoint(shapes[^1]);
            polyline.AddVertex(new Vertex(end.XWhole, end.YWhole, layer));
            return polyline;
        }
    }
}
