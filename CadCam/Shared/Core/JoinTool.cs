using SteelsCAM.CadCam.CAM.Bevel;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.Rendering;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Runtime.Serialization;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf;
using netDxf.Entities;
using SteelsCAM.CadCam.Shared.DXFLibrary;

namespace SteelsCAM.CadCam.Shared.Core
{
    [Serializable]
    internal partial class JoinTool : IDrawObject
    {
        // Empty lists are not stored, and loading skips the field initializers.
        [OnDeserialized]
        private void RestoreEmptyLists(StreamingContext context)
        {
            mPolylinePoints ??= [];
            _mPolylinePointsAll ??= [];
        }

        [NonSerialized]
        private RectangleF mBoundingBox = RectangleF.Null;

        [NonSerialized]
        private UnitPoint mCenter = UnitPoint.Null;

        [NonSerialized]
        private double mArea = double.PositiveInfinity;

        [NonSerialized]
        private List<UnitPoint> mPolylinePoints = [];

        [NonSerialized]
        private List<UnitPoint> _mPolylinePointsAll = [];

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
                    ? [.. mPolylinePoints.Select(unitPoint_0 => unitPoint_0 + _geometryOffset)]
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

        public List<UnitPoint> PolylinePointsAll
        {
            get => _mPolylinePointsAll; set => _mPolylinePointsAll = value;
        }

        public RectangleF CurrentLocation => BoundingBox;

        private JoinTool(JointToolParameter jointToolParameter_0)
        {
            ShapeParam = jointToolParameter_0;
        }

        public static JoinTool GetJoinTool(JointToolParameter jointToolParameter0)
        {
            return new JoinTool(jointToolParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            JointToolParameter jointToolParameter_0 = new();
            JointToolParameter.DrawingObjects.ForEach(idrawObject_0 =>
            {
                IDrawObject item = idrawObject_0.Clone();
                jointToolParameter_0.DrawingObjects.Add(item);
            });
            JoinTool joinTool = new(jointToolParameter_0)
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
            JointToolParameter.DrawingObjects.ForEach(idrawObject_0 =>
            {
                IDrawObject drawObject = idrawObject_0.Clone();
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
                List<UnitPoint> list2 = [.. JointToolParameter.DrawingObjects[i].GetPolylinePoints(isAllPoints)];
                if (i == 0)
                {
                    list.AddRange(list2);
                    continue;
                }
                bool flag = false;
                if (Smethod0(list[^1], list2[0]))
                {
                    flag = true;
                }
                else if (Smethod0(list[^1], list2[^1]))
                {
                    list2.Reverse();
                    flag = true;
                }
                else if (Smethod0(list[0], list2[0]))
                {
                    list.Reverse();
                    flag = true;
                }
                else if (Smethod0(list[0], list2[^1]))
                {
                    list.Reverse();
                    list2.Reverse();
                    flag = true;
                }
                if (flag)
                {
                    list2.RemoveAt(0);
                }
                list.AddRange(list2);
            }
            list.Reverse();
            return [.. list];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            List<UnitPoint> list = [];
            for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
            {
                List<UnitPoint> list2 = [.. JointToolParameter.DrawingObjects[i].GetPolyLinePointsForDirection() ?? throw new UnreachableException("GetPolyLinePointsForDirection has no value.")];
                if (i == 0)
                {
                    list.AddRange(list2);
                    continue;
                }
                bool flag = false;
                if (Smethod0(list[^1], list2[0]))
                {
                    flag = true;
                }
                else if (Smethod0(list[^1], list2[^1]))
                {
                    list2.Reverse();
                    flag = true;
                }
                else if (Smethod0(list[0], list2[0]))
                {
                    list.Reverse();
                    flag = true;
                }
                else if (Smethod0(list[0], list2[^1]))
                {
                    list.Reverse();
                    list2.Reverse();
                    flag = true;
                }
                if (flag)
                {
                    list2.RemoveAt(0);
                }
                list.AddRange(list2);
            }
            list.Reverse();
            return [.. list];
        }

        private static bool Smethod0(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            return Convert.ToInt32(unitPoint_0.X) == Convert.ToInt32(unitPoint_1.X) && Convert.ToInt32(unitPoint_0.Y) == Convert.ToInt32(unitPoint_1.Y);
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
            double num2 = 0.0;
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
            int num3 = polylinePoints.Length - 1;
            for (int i = 0; i < num3; i++)
            {
                num += polylinePoints[i].X;
                num2 += polylinePoints[i].Y;
            }
            return new UnitPoint(num / num3, num2 / num3);
        }

        internal override Entity GetDXFEntity()
        {
            return Method11(JointToolParameter.DrawingObjects);
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            JointToolParameter.DrawingObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.GetGCodeEntity(sr, hasBevelLead);
            });
        }

        public List<IDrawObject> GetDrawingObjects()
        {
            return [.. JointToolParameter.DrawingObjects];
        }

        public override double Area()
        {
            return JointToolParameter.DrawingObjects.Count != 1 ? Method2() : JointToolParameter.DrawingObjects[0].Area();
        }

        private double Method2()
        {
            int count = PolylinePoints.Count;
            double num = 0.0;
            for (int i = 0; i < count; i++)
            {
                int index = (i + 1) % count;
                num += PolylinePoints[i].X * PolylinePoints[index].Y;
                num -= PolylinePoints[i].Y * PolylinePoints[index].X;
            }
            num /= 2.0;
            mIsCogAreaPositive = num >= 0.0;
            return !(num < 0.0) ? num : 0.0 - num;
        }

        private UnitPoint Method3()
        {
            double num = 0.0;
            double num2 = 0.0;
            int count = PolylinePoints.Count;
            double num3;
            for (int i = 0; i < count; i++)
            {
                int index = (i + 1) % count;
                num3 = (PolylinePoints[i].X * PolylinePoints[index].Y) - (PolylinePoints[index].X * PolylinePoints[i].Y);
                num += (PolylinePoints[i].X + PolylinePoints[index].X) * num3;
                num2 += (PolylinePoints[i].Y + PolylinePoints[index].Y) * num3;
            }
            double boundingArea = BoundingArea;
            boundingArea = mIsCogAreaPositive ? boundingArea : (0.0 - boundingArea);
            boundingArea *= 6.0;
            num3 = 1.0 / boundingArea;
            num *= num3;
            num2 *= num3;
            return new UnitPoint(num, num2);
        }

        public override UnitPoint CenterOfGravity()
        {
            return JointToolParameter.DrawingObjects.Count != 1 ? Method3() : JointToolParameter.DrawingObjects[0].CenterOfGravity();
        }

        public static JoinTool? CreateJoinToolFromShapes(IReadOnlyList<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count == 0)
            {
                return null;
            }
            JointToolParameter jointToolParameter = new();
            foreach (IDrawObject drawing in list0)
            {
                jointToolParameter.DrawingObjects.Add(ShapeHelper.CloneDrawingObjectWithSameId(drawing));
            }
            JoinTool joinTool = (JoinTool)ShapeFactory.CreateShape(CommonEnums.EShape.JoinTool, jointToolParameter);
            joinTool.OperationMode = list0[0].OperationMode;
            joinTool.MarkingGroupId = list0[0].MarkingGroupId;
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
            return new UnitPoint(polylinePoints.Min(unitPoint_0 => unitPoint_0.XWhole), polylinePoints.Min(unitPoint_0 => unitPoint_0.YWhole));
        }

        public override UnitPoint Maximum()
        {
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
            return new UnitPoint(polylinePoints.Max(unitPoint_0 => unitPoint_0.XWhole), polylinePoints.Max(unitPoint_0 => unitPoint_0.YWhole));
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
                    ISnapPoint isnapPoint_0 = snapPoints[j];
                    if (!list.Exists(snapPoint => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
                    {
                        list.Add(isnapPoint_0);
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
                    ISnapPoint isnapPoint_0 = snapPoints[j];
                    if (!list.Exists(snapPoint => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
                    {
                        list.Add(isnapPoint_0);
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
                return Method6(JointToolParameter.DrawingObjects);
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

        private Polyline2D? Method6(List<IDrawObject> list_0)
        {
            string markgroupIdInCommentFormat = GetMarkgroupIdInCommentFormat(MarkingGroupId);
            List<IDrawObject> list_1 = Method7(list_0).CloneWithSameId();
            if (list_1.Count == 0)
            {
                return null;
            }

            ShapeHelper.ArrangeShapesInStartEndFormat(ref list_1);
            bool closed = ShapeHelper.GetStartPoint(list_1[0]).IsConnected(ShapeHelper.GetEndPoint(list_1[^1]), 1e-9);
            List<Polyline2DVertex> list = [.. list_1.Select(idrawObject_0 => Method8(idrawObject_0, bool_0: true))];
            if (!closed)
            {
                list.Add(Method8(list_1[^1], bool_0: false));
            }

            Polyline2D lwPolyline = new(list, closed)
            {
                Color = new AciColor(OperationMode.ToColorCode())
            };
            lwPolyline.SetDxfComment(markgroupIdInCommentFormat);
            return lwPolyline;
        }

        private static List<IDrawObject> Method7(List<IDrawObject> list_0)
        {
            return ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_0);
        }

        private static Polyline2DVertex Method8(IDrawObject idrawObject_0, bool bool_0)
        {
            if (!bool_0)
            {
                UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
                return new Polyline2DVertex(endPoint.XWhole, endPoint.YWhole);
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
            switch (idrawObject_0.ObjectType)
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
                        double double_ = Method10(idrawObject_0);
                        return new Polyline2DVertex(startPoint.XWhole, startPoint.YWhole, Method9(double_));
                    }
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                    {
                        double double_ = Method10(idrawObject_0);
                        return new Polyline2DVertex(startPoint.XWhole, startPoint.YWhole, Method9(double_));
                    }
            }
        }

        private static double Method9(double double_0)
        {
            return Math.Tan(ConversionHelper.DegressToRadians(double_0 / 4.0));
        }

        private static double Method10(IDrawObject idrawObject_0)
        {
            switch (idrawObject_0)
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
                    return ((Arc3Tool)idrawObject_0).Arc3Param.SweepAngle;
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    return arc.ArcParam.SweepAngle;
            }
        }

        private LWPolyLine Method11(List<IDrawObject> list_0)
        {
            string text = "0";
            LWPolyLine lWPolyLine = new(text, OperationMode.ToColorCode());
            List<IDrawObject> list = Method7(list_0);
            foreach (IDrawObject item in list)
            {
                lWPolyLine.AddVertex(Method_12(text, item, bool_0: true));
            }
            lWPolyLine.AddVertex(Method_12(text, list.Last(), bool_0: true));
            return lWPolyLine;
        }

        private static Vertex Method_12(string string_0, IDrawObject idrawObject_0, bool bool_0)
        {
            if (bool_0)
            {
                UnitPoint unitPoint = idrawObject_0.ShapeParam.Points.First();
                return new Vertex(unitPoint.X, unitPoint.Y, string_0);
            }
            UnitPoint unitPoint2 = idrawObject_0.ShapeParam.Points.Last();
            switch (idrawObject_0.ObjectType)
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
                    return new Vertex(unitPoint2.X, unitPoint2.Y, string_0);
                case CommonEnums.EShape.Arc:
                case CommonEnums.EShape.Arc2:
                case CommonEnums.EShape.Arc3:
                    {
                        double double_ = Method10(idrawObject_0);
                        return new Vertex(unitPoint2.X, unitPoint2.Y, string_0, Method9(double_));
                    }
            }
        }

    }
}
