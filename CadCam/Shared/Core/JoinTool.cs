using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Runtime.Serialization;
using System.Diagnostics;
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
            return ScreenUtils.Smethod5(JointToolParameter.DrawingObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            List<IDrawObject> drawingObjects = JointToolParameter.DrawingObjects;
            int num = 0;
            while (true)
            {
                if (num < drawingObjects.Count)
                {
                    IDrawObject drawObject = drawingObjects[num];
                    bool pointInShape;
                    if (!(pointInShape = drawObject.GetPointInShape(canvas, point)) && drawObject.ObjectType == CommonEnums.EShape.Spline)
                    {
                        bool isSelected = drawObject.IsSelected;
                        drawObject.IsSelected = true;
                        pointInShape = drawObject.GetPointInShape(canvas, point);
                        drawObject.IsSelected = isSelected;
                    }
                    if (pointInShape)
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return false;
            }
            return true;
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < JointToolParameter.DrawingObjects.Count)
                {
                    PointToEdit = JointToolParameter.DrawingObjects[num].IsHitPoint(canvas, pointToCheck);
                    if (PointToEdit >= 0)
                    {
                        break;
                    }
                    num++;
                    continue;
                }
                return PointToEdit;
            }
            return PointToEdit;
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            List<UnitPoint> list = [];
            for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
            {
                List<UnitPoint> unitPoints = [.. JointToolParameter.DrawingObjects[i].GetPolylinePoints(isAllPoints)];
                if (i == 0)
                {
                    list.AddRange(unitPoints);
                    continue;
                }
                bool flag = false;
                if (IsSameWholePoint(list[^1], unitPoints[0]))
                {
                    flag = true;
                }
                else if (IsSameWholePoint(list[^1], unitPoints[^1]))
                {
                    unitPoints.Reverse();
                    flag = true;
                }
                else if (IsSameWholePoint(list[0], unitPoints[0]))
                {
                    list.Reverse();
                    flag = true;
                }
                else if (IsSameWholePoint(list[0], unitPoints[^1]))
                {
                    list.Reverse();
                    unitPoints.Reverse();
                    flag = true;
                }
                if (flag)
                {
                    unitPoints.RemoveAt(0);
                }
                list.AddRange(unitPoints);
            }
            list.Reverse();
            return [.. list];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            List<UnitPoint> list = [];
            for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
            {
                List<UnitPoint> unitPoints = [.. JointToolParameter.DrawingObjects[i].GetPolyLinePointsForDirection() ?? throw new UnreachableException("GetPolyLinePointsForDirection has no value.")];
                if (i == 0)
                {
                    list.AddRange(unitPoints);
                    continue;
                }
                bool flag = false;
                if (IsSameWholePoint(list[^1], unitPoints[0]))
                {
                    flag = true;
                }
                else if (IsSameWholePoint(list[^1], unitPoints[^1]))
                {
                    unitPoints.Reverse();
                    flag = true;
                }
                else if (IsSameWholePoint(list[0], unitPoints[0]))
                {
                    list.Reverse();
                    flag = true;
                }
                else if (IsSameWholePoint(list[0], unitPoints[^1]))
                {
                    list.Reverse();
                    unitPoints.Reverse();
                    flag = true;
                }
                if (flag)
                {
                    unitPoints.RemoveAt(0);
                }
                list.AddRange(unitPoints);
            }
            list.Reverse();
            return [.. list];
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
            int num3 = polylinePoints.Length - 1;
            for (int i = 0; i < num3; i++)
            {
                num += polylinePoints[i].X;
                y += polylinePoints[i].Y;
            }
            return new UnitPoint(num / num3, y / num3);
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

        public List<IDrawObject> GetDrawingObjects()
        {
            return [.. JointToolParameter.DrawingObjects];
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
            List<ISnapPoint> list = [];
            List<IDrawObject> drawingObjects = JointToolParameter.DrawingObjects;
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                IDrawObject drawObject = drawingObjects[i];
                if (drawObject == null)
                {
                    continue;
                }
                List<ISnapPoint> snapPoints = drawObject.GetSnapPoints(snapPointMode, canvas, snapPointSettings, mousePoint, newDrawingObject);
                if (snapPoints.IsNullOrEmpty())
                {
                    continue;
                }
                for (int j = 0; j < snapPoints.Count; j++)
                {
                    ISnapPoint otherSnapPoint = snapPoints[j];
                    if (!list.Exists(snapPoint => snapPoint.SnapPoint.EqualsInPrecision4(otherSnapPoint.SnapPoint)))
                    {
                        list.Add(otherSnapPoint);
                    }
                }
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            List<ISnapPoint> list = [];
            List<IDrawObject> drawingObjects = JointToolParameter.DrawingObjects;
            for (int i = 0; i < drawingObjects.Count; i++)
            {
                IDrawObject drawObject = drawingObjects[i];
                if (drawObject == null)
                {
                    continue;
                }
                List<ISnapPoint> snapPoints = drawObject.GetSnapPoints(CommonEnums.SnapPointMode.NonCalculative, canvas, snapPointSettings, mousePoint, newDrawingObject);
                if (snapPoints.IsNullOrEmpty())
                {
                    continue;
                }
                for (int j = 0; j < snapPoints.Count; j++)
                {
                    ISnapPoint otherSnapPoint = snapPoints[j];
                    if (!list.Exists(snapPoint => snapPoint.SnapPoint.EqualsInPrecision4(otherSnapPoint.SnapPoint)))
                    {
                        list.Add(otherSnapPoint);
                    }
                }
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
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
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                    CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                    CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    return new Polyline2DVertex(startPoint.XWhole, startPoint.YWhole);
                case CommonEnums.EShape.Curve:
                    {
                        double sweep = GetSweepAngle(drawObject);
                        return new Polyline2DVertex(startPoint.XWhole, startPoint.YWhole, GetBulge(sweep));
                    }
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                    {
                        double sweep = GetSweepAngle(drawObject);
                        return new Polyline2DVertex(startPoint.XWhole, startPoint.YWhole, GetBulge(sweep));
                    }
            }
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
            string text = "0";
            LWPolyLine lWPolyLine = new(text, OperationMode.ToColorCode());
            List<IDrawObject> list = ConvertToBasicShapes(drawObjects);
            foreach (IDrawObject item in list)
            {
                lWPolyLine.AddVertex(CreateVertex(text, item, atStart: true));
            }
            lWPolyLine.AddVertex(CreateVertex(text, list.Last(), atStart: true));
            return lWPolyLine;
        }

        private static Vertex CreateVertex(string layer, IDrawObject drawObject, bool atStart)
        {
            if (atStart)
            {
                UnitPoint unitPoint = drawObject.ShapeParam.Points.First();
                return new Vertex(unitPoint.X, unitPoint.Y, layer);
            }
            UnitPoint otherUnitPoint = drawObject.ShapeParam.Points.Last();
            switch (drawObject.ObjectType)
            {
                case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                    CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                    CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or CommonEnums.EShape.LeadInLeadOut or
                    CommonEnums.EShape.CAMShape or CommonEnums.EShape.CuttingTool or CommonEnums.EShape.BezierCurve or
                    CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or CommonEnums.EShape.Curve or
                    CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                    CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                    CommonEnums.EShape.RectangleUsingStartPointEndPoint or CommonEnums.EShape.LineUsingInputDialog or
                    CommonEnums.EShape.CircleUsingInputDialog or CommonEnums.EShape.PolygonUsingInputDialog or
                    CommonEnums.EShape.EllipseUsingInputDialog or CommonEnums.EShape.ErrorTool or
                    CommonEnums.EShape.Point or CommonEnums.EShape.Oval or CommonEnums.EShape.RadiusSlot or
                    CommonEnums.EShape.CommonCutGuide or CommonEnums.EShape.CommonCutLeadGuide or
                    CommonEnums.EShape.CommonCutLeadDirectionGuide or CommonEnums.EShape.JoinTool or
                    CommonEnums.EShape.Square or CommonEnums.EShape.EquilateralTriangle or
                    CommonEnums.EShape.Triangle or CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                    CommonEnums.EShape.TextMark:
                default:
                    return new Vertex(otherUnitPoint.X, otherUnitPoint.Y, layer);
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                    {
                        double sweep = GetSweepAngle(drawObject);
                        return new Vertex(otherUnitPoint.X, otherUnitPoint.Y, layer, GetBulge(sweep));
                    }
            }
        }

    }
}
