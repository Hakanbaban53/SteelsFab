using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class JoinTool : IDrawObject
    {
        [NonSerialized]
        private RectangleF mBoundingBox = RectangleF.Null;

        [NonSerialized]
        private UnitPoint mCenter = UnitPoint.Null;

        [NonSerialized]
        private double mArea = double.PositiveInfinity;

        [NonSerialized]
        private List<UnitPoint> mPolylinePoints = new();

        [NonSerialized]
        private List<UnitPoint> _mPolylinePointsAll = new();

        public JointToolParameter JointToolParameter => (JointToolParameter)ShapeParam;

        public UnitPoint DistanceOffset
        {
            get
            {
                return mOffset;
            }
            set
            {
                mOffset = value;
            }
        }

        public UnitPoint FirstShapePoint
        {
            get
            {
                if (mFirstShapePoint.IsNull)
                {
                    mFirstShapePoint = JointToolParameter.DrawingObjects[0].ShapeParam.Points[0];
                }
                if (!_geometryOffset.IsZero)
                {
                    return mFirstShapePoint + _geometryOffset;
                }
                return mFirstShapePoint;
            }
            set
            {
                mFirstShapePoint = value;
            }
        }

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.JoinTool;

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
                if (!_geometryOffset.IsNaN && !_geometryOffset.IsZero)
                {
                    return new RectangleF(mBoundingBox.X + _geometryOffset.XWhole, mBoundingBox.Y + _geometryOffset.YWhole, mBoundingBox.Width, mBoundingBox.Height);
                }
                return mBoundingBox;
            }
            set
            {
                mBoundingBox = value;
            }
        }

        public UnitPoint CenterOfGravityPoint
        {
            get
            {
                if (mCenter.IsNull)
                {
                    SetCenterOfGravity();
                }
                if (!_geometryOffset.IsZero)
                {
                    return mCenter + _geometryOffset;
                }
                return mCenter;
            }
            set
            {
                mCenter = value;
            }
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
            set
            {
                mArea = value;
            }
        }

        public List<UnitPoint> PolylinePoints
        {
            get
            {
                if (mPolylinePoints.Count == 0)
                {
                    mPolylinePoints.AddRange(GetPolylinePoints(isAllPoints: false));
                }
                if (!_geometryOffset.IsZero)
                {
                    return mPolylinePoints.Select((UnitPoint unitPoint_0) => unitPoint_0 + _geometryOffset).ToList();
                }
                return mPolylinePoints;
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
            get
            {
                return _mPolylinePointsAll;
            }
            set
            {
                _mPolylinePointsAll = value;
            }
        }

        public RectangleF CurrentLocation => BoundingBox;

        private JoinTool(JointToolParameter jointToolParameter_0)
        {
            ShapeParam = jointToolParameter_0;
        }

        [ProtoAfterDeserialization]
        private void method_0()
        {
            if (mPolylinePoints == null)
            {
                mPolylinePoints = new List<UnitPoint>();
            }
            if (_mPolylinePointsAll == null)
            {
                _mPolylinePointsAll = new List<UnitPoint>();
            }
        }

        public static JoinTool GetJoinTool(JointToolParameter jointToolParameter_0)
        {
            return new JoinTool(jointToolParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            JointToolParameter jointToolParameter_0 = new();
            JointToolParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                IDrawObject item = idrawObject_0.Clone();
                jointToolParameter_0.DrawingObjects.Add(item);
            });
            JoinTool joinTool = new(jointToolParameter_0);
            joinTool.FamilyId = FamilyId;
            joinTool.BoundingArea = BoundingArea;
            joinTool.CenterOfGravityPoint = CenterOfGravityPoint - GeometryOffset;
            joinTool.GeometryOffset = GeometryOffset;
            joinTool.OperationMode = OperationMode;
            return joinTool;
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            JointToolParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                IDrawObject drawObject = idrawObject_0.Clone();
                if (!GeometryOffset.IsZero)
                {
                    drawObject.ShapeParam.AddOffset(GeometryOffset);
                }
                if (drawObject.ObjectType == CommonEnums.eShape.Spline && IsSelected)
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
            return ScreenUtils.smethod_5(JointToolParameter.DrawingObjects);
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
                    if (!(pointInShape = drawObject.GetPointInShape(canvas, point)) && drawObject.ObjectType == CommonEnums.eShape.Spline)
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
            if (canvas == null)
            {
                throw new ArgumentNullException("canvas");
            }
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
            List<UnitPoint> list = new();
            for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
            {
                List<UnitPoint> list2 = new(JointToolParameter.DrawingObjects[i].GetPolylinePoints(isAllPoints));
                if (i == 0)
                {
                    list.AddRange(list2);
                    continue;
                }
                bool flag = false;
                if (smethod_0(list[list.Count - 1], list2[0]))
                {
                    flag = true;
                }
                else if (smethod_0(list[list.Count - 1], list2[list2.Count - 1]))
                {
                    list2.Reverse();
                    flag = true;
                }
                else if (smethod_0(list[0], list2[0]))
                {
                    list.Reverse();
                    flag = true;
                }
                else if (smethod_0(list[0], list2[list2.Count - 1]))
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
            return list.ToArray();
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            List<UnitPoint> list = new();
            for (int i = 0; i < JointToolParameter.DrawingObjects.Count; i++)
            {
                List<UnitPoint> list2 = new(JointToolParameter.DrawingObjects[i].GetPolyLinePointsForDirection());
                if (i == 0)
                {
                    list.AddRange(list2);
                    continue;
                }
                bool flag = false;
                if (smethod_0(list[list.Count - 1], list2[0]))
                {
                    flag = true;
                }
                else if (smethod_0(list[list.Count - 1], list2[list2.Count - 1]))
                {
                    list2.Reverse();
                    flag = true;
                }
                else if (smethod_0(list[0], list2[0]))
                {
                    list.Reverse();
                    flag = true;
                }
                else if (smethod_0(list[0], list2[list2.Count - 1]))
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
            return list.ToArray();
        }

        private static bool smethod_0(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            if (Convert.ToInt32(unitPoint_0.X) == Convert.ToInt32(unitPoint_1.X))
            {
                return Convert.ToInt32(unitPoint_0.Y) == Convert.ToInt32(unitPoint_1.Y);
            }
            return false;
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

        public override Entity GetDXFEntity()
        {
            return method_11(JointToolParameter.DrawingObjects);
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            JointToolParameter.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.GetGCodeEntity(sr, hasBevelLead);
            });
        }

        public List<IDrawObject> GetDrawingObjects()
        {
            return JointToolParameter.DrawingObjects.ToList();
        }

        public override double Area()
        {
            if (JointToolParameter.DrawingObjects.Count != 1)
            {
                return method_2();
            }
            return JointToolParameter.DrawingObjects[0].Area();
        }

        private double method_1()
        {
            List<IDrawObject> drawingObjects = JointToolParameter.DrawingObjects;
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_);
            IEnumerable<UnitPoint> enumerable = ShapeHelper.GetShapePoints(list_);
            IEnumerable<UnitPoint> ienumerable_ = enumerable.First().IsEqual(enumerable.Last()) ? enumerable.Take(enumerable.Count() - 1) : enumerable;
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(ienumerable_);
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                enumerable = enumerable.Reverse();
            }
            List<UnitPoint> list = enumerable.ToList();
            list.Add(enumerable.First());
            double num = 0.0;
            for (int i = 1; i < list.Count; i++)
            {
                num += (list[i].X - list[i - 1].X) * (list[i - 1].Y + list[i].Y);
            }
            return Math.Abs(num * 0.5);
        }

        private double method_2()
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
            if (!(num < 0.0))
            {
                return num;
            }
            return 0.0 - num;
        }

        private UnitPoint method_3()
        {
            double num = 0.0;
            double num2 = 0.0;
            int count = PolylinePoints.Count;
            double num3;
            for (int i = 0; i < count; i++)
            {
                int index = (i + 1) % count;
                num3 = PolylinePoints[i].X * PolylinePoints[index].Y - PolylinePoints[index].X * PolylinePoints[i].Y;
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
            if (JointToolParameter.DrawingObjects.Count != 1)
            {
                return method_3();
            }
            return JointToolParameter.DrawingObjects[0].CenterOfGravity();
        }

        public static JoinTool CreateJoinToolFromShapes(List<IDrawObject> list_0)
        {
            if (list_0.Count == 0)
            {
                return null;
            }
            JointToolParameter jointToolParameter_0 = new();
            list_0.ForEach((IDrawObject idrawObject_0) =>
            {
                IDrawObject item = ShapeHelper.CloneDrawingObjectWithSameId(idrawObject_0);
                jointToolParameter_0.DrawingObjects.Add(item);
            });
            JoinTool joinTool = (JoinTool)ShapeFactory.CreateShape(CommonEnums.eShape.JoinTool, jointToolParameter_0);
            joinTool.OperationMode = list_0[0].OperationMode;
            joinTool.MarkingGroupId = list_0[0].MarkingGroupId;
            return joinTool;
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            if (JointToolParameter?.DrawingObjects.IsNullOrEmpty() != false)
            {
                return UnitPoint.Empty;
            }

            List<UnitPoint> candidates = JointToolParameter.DrawingObjects
                .Where(drawingObject => drawingObject != null)
                .Select(drawingObject => drawingObject.GetNearestPointOnShape(referencePoint, type))
                .Where(point => !point.IsEmpty && !point.IsNull)
                .ToList();
            return candidates.Count == 0 ? UnitPoint.Empty : PointHelper.GetNearestPoint(referencePoint, candidates);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            if (JointToolParameter?.DrawingObjects.IsNullOrEmpty() != false)
            {
                return [];
            }

            List<EndPointsInfo> endpoints = new();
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
            return new UnitPoint(polylinePoints.Min((UnitPoint unitPoint_0) => unitPoint_0.XWhole), polylinePoints.Min((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
        }

        public override UnitPoint Maximum()
        {
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
            return new UnitPoint(polylinePoints.Max((UnitPoint unitPoint_0) => unitPoint_0.XWhole), polylinePoints.Max((UnitPoint unitPoint_0) => unitPoint_0.YWhole));
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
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
                    if (!list.Exists((ISnapPoint snapPoint) => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
                    {
                        list.Add(isnapPoint_0);
                    }
                }
            }
            return list;
        }

        protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            List<ISnapPoint> list = new();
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
                    if (!list.Exists((ISnapPoint snapPoint) => snapPoint.SnapPoint.EqualsInPrecision4(isnapPoint_0.SnapPoint)))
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

        public override EntityObject GetNetDXFEntity()
        {
            if (!IsDxfHatch)
            {
                return method_6(JointToolParameter.DrawingObjects);
            }

            IEnumerable<HatchBoundaryPath> paths = JointToolParameter.DrawingObjects.OfType<JoinTool>()
                .Select(loop => new HatchBoundaryPath(loop.JointToolParameter.DrawingObjects.Select(edge => edge.GetNetDXFEntity())));
            return new Hatch(HatchPattern.Solid, paths, associative: false);
        }

        private EntityObject method_6(List<IDrawObject> list_0)
        {
            string markgroupIdInCommentFormat = GetMarkgroupIdInCommentFormat(MarkingGroupId);
            List<IDrawObject> list_1 = method_7(list_0).CloneWithSameId();
            if (list_1.Count == 0)
            {
                return null;
            }

            ShapeHelper.ArrangeShapesInStartEndFormat(ref list_1);
            bool closed = ShapeHelper.GetStartPoint(list_1[0]).IsConnected(ShapeHelper.GetEndPoint(list_1[^1]), 1e-9);
            List<Polyline2DVertex> list = list_1.Select((IDrawObject idrawObject_0) => method_8(idrawObject_0, bool_0: true)).ToList();
            if (!closed)
            {
                list.Add(method_8(list_1[^1], bool_0: false));
            }

            Polyline2D lwPolyline = new(list, closed);
            lwPolyline.Color = new AciColor(OperationMode.ToColorCode());
            lwPolyline.SetDxfComment(markgroupIdInCommentFormat);
            return lwPolyline;
        }

        private List<IDrawObject> method_7(List<IDrawObject> list_0)
        {
            return ShapeHelper.ConvertShapesToLineCurveCirclEllipseOnly(list_0);
        }

        private Polyline2DVertex method_8(IDrawObject idrawObject_0, bool bool_0)
        {
            if (!bool_0)
            {
                UnitPoint endPoint = ShapeHelper.GetEndPoint(idrawObject_0);
                return new Polyline2DVertex(endPoint.XWhole, endPoint.YWhole);
            }
            UnitPoint startPoint = ShapeHelper.GetStartPoint(idrawObject_0);
            switch (idrawObject_0.ObjectType)
            {
                default:
                    return new Polyline2DVertex(startPoint.XWhole, startPoint.YWhole);
                case CommonEnums.eShape.Curve:
                    {
                        double double_ = method_10(idrawObject_0);
                        return new Polyline2DVertex(startPoint.XWhole, startPoint.YWhole, method_9(double_));
                    }
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Arc2:
                case CommonEnums.eShape.Arc3:
                    {
                        double double_ = method_10(idrawObject_0);
                        return new Polyline2DVertex(startPoint.XWhole, startPoint.YWhole, method_9(double_));
                    }
            }
        }

        private double method_9(double double_0)
        {
            return Math.Tan(ConversionHelper.DegressToRadians(double_0 / 4.0));
        }

        private double method_10(IDrawObject idrawObject_0)
        {
            switch (idrawObject_0.ObjectType)
            {
                default:
                    return 0.0;
                case CommonEnums.eShape.Curve:
                    {
                        CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
                        return curveParam.SweepAngle;
                    }
                case CommonEnums.eShape.Arc2:
                case CommonEnums.eShape.Arc3:
                    return (idrawObject_0 as Arc3Tool).Arc3Param.SweepAngle;
                case CommonEnums.eShape.Arc:
                    return (idrawObject_0 as ArcTool).ArcParam.SweepAngle;
            }
        }

        private Entity method_11(List<IDrawObject> list_0)
        {
            string text = "0";
            LWPolyLine lWPolyLine = new(text, OperationMode.ToColorCode());
            List<IDrawObject> list = method_7(list_0);
            foreach (IDrawObject item in list)
            {
                lWPolyLine.AddVertex(method_12(text, item, bool_0: true));
            }
            lWPolyLine.AddVertex(method_12(text, list.Last(), bool_0: true));
            return lWPolyLine;
        }

        private Vertex method_12(string string_0, IDrawObject idrawObject_0, bool bool_0)
        {
            if (bool_0)
            {
                UnitPoint unitPoint = idrawObject_0.ShapeParam.Points.First();
                return new Vertex(unitPoint.X, unitPoint.Y, string_0);
            }
            UnitPoint unitPoint2 = idrawObject_0.ShapeParam.Points.Last();
            switch (idrawObject_0.ObjectType)
            {
                default:
                    return new Vertex(unitPoint2.X, unitPoint2.Y, string_0);
                case CommonEnums.eShape.Arc:
                case CommonEnums.eShape.Arc2:
                case CommonEnums.eShape.Arc3:
                    {
                        double double_ = method_10(idrawObject_0);
                        return new Vertex(unitPoint2.X, unitPoint2.Y, string_0, method_9(double_));
                    }
            }
        }

    }
}
