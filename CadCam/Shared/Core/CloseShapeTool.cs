using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.ImportExport;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using SteelsFab.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading;
using SteelsFab.CadCam.CAM.Lead;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;
using ProtoBuf;
using NetTopologySuite.Geometries.Utilities;
using ContourRegion = NetTopologySuite.Geometries.Geometry;
using SteelsFab.CadCam.CAM.Commands;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class CloseShapeTool : IDrawObject
    {
        public enum RayCastScanType
        {
            Diagonal,
            Vertical,
            Horizontal
        }

        private object _geomSyncLock = new();

        [NonSerialized]
        private object? contourLock;

        private object ContourLock => LazyInitializer.EnsureInitialized(ref contourLock);

        [ProtoMember(8, AsReference = true)]
        private LeadPoint? mLeadPoint;

        [NonSerialized]
        private List<IShapeParameter> mLineCurvesParameters = [];

        [NonSerialized]
        private RectangleF mBoundingBox = RectangleF.Null;

        [NonSerialized]
        private UnitPoint mCenter = UnitPoint.Null;

        [NonSerialized]
        private double mArea = double.PositiveInfinity;

        [NonSerialized]
        private CanvasContour? analysisContour;

        [NonSerialized]
        private Dictionary<double, ContourRegion>? analysisRegions;

        [NonSerialized]
        private List<UnitPoint> mPolylinePoints = [];
        [NonSerialized]
        private List<IShapeParameter> mLinesCurvesList = [];

        [NonSerialized]
        private List<IShapeParameter> mLinesCurvesLightList = [];

        [NonSerialized]
        private List<Edge> mEdges = [];

        public List<IShapeParameter> LineCurvesParameters
        {
            get
            {
                mLineCurvesParameters ??= [];
                if (mLineCurvesParameters.Count == 0)
                {
                    mLineCurvesParameters.AddRange(Smethod13(CloseShapeParam.DrawingObjects));
                }
                return mLineCurvesParameters;
            }

            set => mLineCurvesParameters = value;
        }

        public LeadPoint? LeadPoint
        {
            get => mLeadPoint;
            set
            {
                if (value != null && value.CamShape != null)
                {
                    value.RequireCamShape().CAMShapeParam.SetDirty(isDirty: true);
                }
                else if (mLeadPoint != null && mLeadPoint.CamShape != null)
                {
                    mLeadPoint.RequireCamShape().CAMShapeParam.SetDirty(isDirty: true);
                }
                mLeadPoint = value;
            }
        }

        public CloseShapeParameter CloseShapeParam => (CloseShapeParameter)ShapeParam;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.ClosedShape;

        public override int MaxDrawingPoints => -1;

        public override bool IsCloseShape => true;

        [field: ProtoMember(1)]
        [LegacyName("isOuterShape")]
        public bool IsOuterShape { get; set; } = true;

        public bool IsTopBevelDirty
        {
            get => mIsTopBevelDirty;
            set
            {
                mIsTopBevelDirty = value;
                ShapeParam.SetDirty(isDirty: true);
            }
        }

        public bool IsBottomBevelDirty
        {
            get => mIsBottomBevelDirty;
            set
            {
                mIsBottomBevelDirty = value;
                ShapeParam.SetDirty(isDirty: true);
            }
        }

        public CloseShapeTool? TopBevelCloseShape => Method8();

        public CloseShapeTool? BottomBevelCloseShape => Method9();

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
                    mFirstShapePoint = CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0];
                }
                return !_geometryOffset.IsZero ? mFirstShapePoint + _geometryOffset : mFirstShapePoint;
            }

            set => mFirstShapePoint = value;
        }

        public bool IsCircle
        {
            get
            {
                if (IsCircleFlag == -1 && CloseShapeParam.DrawingObjects.Count > 0)
                {
                    mIsCircle = CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.EShape.Circle;
                }
                return mIsCircle;
            }
        }

        [field: ProtoMember(16, AsReference = true)]
        [LegacyName("mChildren")]
        public List<CAMShapeTool> Children { get; private set; } = [];

        public RectangleF CurrentLocation => BoundingBox;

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

        [field: NonSerialized]
        [LegacyName("_mPolylinePointsAll")]
        public List<UnitPoint> PolylinePointsAll { get; set; } = [];

        public List<IShapeParameter> LineCurves
        {
            get
            {
                if (mLinesCurvesList.Count == 0)
                {
                    mLinesCurvesList.AddRange(Smethod9(CloseShapeParam.DrawingObjects));
                }
                if (!_geometryOffset.IsZero)
                {
                    List<IShapeParameter> list = [];
                    {
                        foreach (IShapeParameter mLinesCurves in mLinesCurvesList)
                        {
                            IShapeParameter shapeParameter = mLinesCurves.CloneParameter();
                            shapeParameter.AddOffset(_geometryOffset);
                            list.Add(shapeParameter);
                        }
                        return list;
                    }
                }
                return mLinesCurvesList;
            }
        }

        public List<IShapeParameter> LineCurvesLight
        {
            get
            {
                if (mLinesCurvesLightList.Count == 0)
                {
                    mLinesCurvesLightList.AddRange(Smethod10(CloseShapeParam.DrawingObjects));
                }
                if (!_geometryOffset.IsZero)
                {
                    List<IShapeParameter> list = [];
                    {
                        foreach (IShapeParameter mLinesCurvesLight in mLinesCurvesLightList)
                        {
                            IShapeParameter shapeParameter = mLinesCurvesLight.CloneParameter();
                            shapeParameter.AddOffset(_geometryOffset);
                            list.Add(shapeParameter);
                        }
                        return list;
                    }
                }
                return mLinesCurvesLightList;
            }
        }

        public List<Edge> Edges
        {
            get
            {
                if (mEdges.Count == 0)
                {
                    mEdges.AddRange(Smethod11(GetPolylinePoints(isAllPoints: false)));
                }
                return !_geometryOffset.IsZero
                    ? [.. mEdges.Select(edge_0 => new Edge
                    {
                        StartPoint = new UnitPoint(edge_0.StartPoint.XWhole + _geometryOffset.XWhole, edge_0.StartPoint.YWhole + _geometryOffset.YWhole),
                        EndPoint = new UnitPoint(edge_0.EndPoint.XWhole + _geometryOffset.XWhole, edge_0.EndPoint.YWhole + _geometryOffset.YWhole)
                    })]
                    : mEdges;
            }
        }

        internal void InvalidateContourRegion()
        {
            lock (_geomSyncLock)
            {
                analysisContour = null;
                analysisRegions = null;
            }
        }

        internal ContourRegion GetContourRegion(double tolerance)
        {
            lock (_geomSyncLock)
            {
                analysisContour ??= CanvasContour.PrepareContour(CloseShapeParam.DrawingObjects, useFullPrecision: true);
                analysisRegions ??= [];
                if (!analysisRegions.TryGetValue(tolerance, out ContourRegion? region))
                {
                    analysisRegions.Add(tolerance, region = ShapeClippingHelper.CreateRegion(analysisContour, tolerance));
                }

                return _geometryOffset.IsZero
                    ? region
                    : AffineTransformation.TranslationInstance(_geometryOffset.XWhole, -_geometryOffset.YWhole).Transform(region);
            }
        }

        internal ContourRelation CompareContour(CloseShapeTool other, double tolerance = 0.25)
        {
            // WPF clamps an absolute tolerance of zero to 0.000001.
            tolerance = Math.Max(tolerance, 0.000001);
            return ShapeClippingHelper.Classify(GetContourRegion(tolerance), other.GetContourRegion(tolerance));
        }

        private CloseShapeTool(CloseShapeParameter closeShapeParameter_0)
        {
            ShapeParam = closeShapeParameter_0;
        }

        public static CloseShapeTool GetClosedShape(CloseShapeParameter closeShapeParameter0)
        {
            return new CloseShapeTool(closeShapeParameter0);
        }

        protected override IDrawObject CloneMembers()
        {
            CloseShapeParameter closeShapeParameter_0 = new();
            CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                IDrawObject item = idrawObject_0.Clone();
                closeShapeParameter_0.DrawingObjects.Add(item);
            });
            Dictionary<int, string> originalDrawingObjectMapping = [];
            closeShapeParameter_0.OriginalDrawingObjectMapping = originalDrawingObjectMapping;
            for (int num = 0; num < closeShapeParameter_0.DrawingObjects.Count; num++)
            {
                IDrawObject drawObject = closeShapeParameter_0.DrawingObjects[num];
                if (!originalDrawingObjectMapping.ContainsKey(num))
                {
                    originalDrawingObjectMapping.Add(num, drawObject.Id);
                }
            }
            CloseShapeTool closeShapeTool = new(closeShapeParameter_0)
            {
                IsOuterShape = IsOuterShape,
                BoundingArea = BoundingArea,
                CenterOfGravityPoint = CenterOfGravityPoint - GeometryOffset,
                GeometryOffset = GeometryOffset,
                CloseShapeCuttingSequence = CloseShapeCuttingSequence?.Clone()
            };
            return closeShapeTool;
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.Done;
        }

        public override string GetInfoAsString()
        {
            return "Closed Shape : Total " + CloseShapeParam.DrawingObjects.Count + " Objects";
        }

        public RectangleF GetBoundingRectangle()
        {
            if (CloseShapeParam.DrawingObjects.Count == 0)
            {
                return RectangleF.Empty;
            }
            RectangleF rectangleF = CloseShapeParam.DrawingObjects[0].GetBoundingRect();
            for (int i = 1; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                rectangleF = RectangleF.Union(rectangleF, CloseShapeParam.DrawingObjects[i].GetBoundingRect());
            }
            return rectangleF;
        }

        public override RectangleF GetRectangle()
        {
            return ScreenUtils.GetRect(PolylinePoints);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod_4(PolylinePoints);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            PolyLineTool polyLine = GetPolyLine();
            return polyLine.GetPointInShape(canvas, point);
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            PolyLineTool polyLine = GetPolyLine();
            PointToEdit = -1;
            int num = 0;
            while (true)
            {
                if (num < polyLine.PolyLineParam.PolylinePoints.Count)
                {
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

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            List<UnitPoint> list = [];
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                List<UnitPoint> list2 = [.. CloseShapeParam.DrawingObjects[i].GetPolylinePoints(isAllPoints)];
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

        public override UnitPoint[]? GetPolyLinePointsForDirection()
        {
            List<UnitPoint> list = [];
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                List<UnitPoint> list2 = [.. CloseShapeParam.DrawingObjects[i].GetPolyLinePointsForDirection() ?? []];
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
            CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.RotateShape(degree, referencePoint);
            });
            mBoundingBox = RectangleF.Null;
            if (!mCenter.IsNull && !mCenter.IsZero)
            {
                mCenter = PointHelper.GetRotatedPoint(mCenter, referencePoint, degree);
            }
            mFirstShapePoint = UnitPoint.Null;
            mPolylinePoints.Clear();
            SetDirty();
        }

        public override UnitPoint GetCenterPoint()
        {
            double num = 0.0;
            double num2 = 0.0;
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
            int num3 = polylinePoints.Length - 1;
            if (num3 <= 0)
            {
                return UnitPoint.Empty;
            }

            for (int i = 0; i < num3; i++)
            {
                num += polylinePoints[i].X;
                num2 += polylinePoints[i].Y;
            }
            return new UnitPoint(num / num3, num2 / num3);
        }

        internal override Entity? GetDXFEntity()
        {
            UnitPoint[] points = GetExportPoints();
            if (points.Length < 2)
            {
                return null;
            }

            PolyLine polyLine = new("0", OperationMode.ToColorCode());
            polyLine.AddData(66, Convert.ToInt16(1));
            polyLine.AddData(10, 0f);
            polyLine.AddData(20, 0f);
            polyLine.AddData(30, 0f);
            polyLine.AddData(70, (short)(PolyLine.ContinuousLinetypeFlag | PolyLine.ClosedFlag));
            polyLine.AddData(40, 0f);
            polyLine.AddData(41, 0f);
            foreach (UnitPoint point in points)
            {
                polyLine.AddVertex(point.XWhole, point.YWhole);
            }

            return polyLine;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.GetGCodeEntity(sr, hasBevelLead);
            });
        }

        public bool IsPointOnOrInside(UnitPoint unitPoint0, bool bool0, double double0 = 0.0001)
        {
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = CloseShapeParam.DrawingObjects[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint0, double0, curveTool.CurveParam.Direction))
                            {
                                return true;
                            }
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint0, double0))
                            {
                                return true;
                            }
                            continue;
                        }
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        {
                            CircleTool circleTool = circle;
                            if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint0, double0))
                            {
                                return true;
                            }
                            continue;
                        }
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = arc;
                            if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle, arcTool.ArcParam.EndAngle, unitPoint0, double0))
                            {
                                return true;
                            }
                            continue;
                        }
                    default:
                        break;
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(bool0);
                List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool0: true);
                if (lines.Cast<LineTool>().Any(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint0, double0)))
                {
                    return true;
                }
            }
            return IsPointInside(unitPoint0);
        }

        public bool IsPointOn(UnitPoint unitPoint0, bool bool0, double double0 = 0.001)
        {
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = CloseShapeParam.DrawingObjects[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint0, double0, curveTool.CurveParam.Direction))
                            {
                                return true;
                            }
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint0, double0))
                            {
                                return true;
                            }
                            continue;
                        }
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        {
                            CircleTool circleTool = circle;
                            if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint0, double0))
                            {
                                return true;
                            }
                            continue;
                        }
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = arc;
                            if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle.RoundToThreePrecision(), arcTool.ArcParam.EndAngle.RoundToThreePrecision(), unitPoint0, double0))
                            {
                                return true;
                            }
                            continue;
                        }
                    default:
                        break;
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(bool0);
                List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool0: true);
                if (lines.Cast<LineTool>().Any(lineTool_0 => LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint0, double0)))
                {
                    return true;
                }
            }
            return false;
        }

        public UnitPoint GetExactPointOnShapeBorder(UnitPoint unitPoint0, bool bool0, ref double double0, double double1 = 0.001, bool bool1 = false)
        {
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = CloseShapeParam.DrawingObjects[i];
                if (bool1 && !drawObject.OperationMode.IsApplicableForCutting())
                {
                    continue;
                }
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint0, double1, curveTool.CurveParam.Direction))
                            {
                                double num2 = LineHelper.LineAngleR(curveTool.CurveParam.CenterPoint, unitPoint0, 0.0);
                                double0 = ConversionHelper.RadiansToDegrees(num2);
                                return CircleHelper.PointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num2);
                            }
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint0, double1))
                            {
                                double0 = ConversionHelper.RadiansToDegrees(lineTool.LineParam.Angle);
                                return LineHelper.NearestPointOnLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint0, bool0: false);
                            }
                            continue;
                        }
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        {
                            CircleTool circleTool = circle;
                            if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint0, double1))
                            {
                                double num = LineHelper.LineAngleR(circleTool.CircleParam.CenterPoint, unitPoint0, 0.0);
                                double0 = ConversionHelper.RadiansToDegrees(num);
                                return CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num);
                            }
                            continue;
                        }
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = arc;
                            if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle.RoundToThreePrecision(), arcTool.ArcParam.EndAngle.RoundToThreePrecision(), unitPoint0, double1))
                            {
                                double num3 = LineHelper.LineAngleR(arcTool.ArcParam.CenterPoint, unitPoint0, 0.0);
                                double0 = ConversionHelper.RadiansToDegrees(num3);
                                return CircleHelper.PointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, num3);
                            }
                            continue;
                        }
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        {
                            EllipseTool ellipseTool = ellipse;
                            UnitPoint[] polylinePoints = ellipseTool.GetPolylinePoints(bool0);
                            for (int j = 0; j < polylinePoints.Length - 1; j++)
                            {
                                if (LineHelper.IsPointInLine(polylinePoints[j], polylinePoints[j + 1], unitPoint0, double1))
                                {
                                    double0 = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint0);
                                    return LineHelper.NearestPointOnLine(polylinePoints[j], polylinePoints[j + 1], unitPoint0, bool0: false);
                                }
                            }
                            continue;
                        }
                    default:
                        break;
                }
                UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(bool0);
                for (int k = 0; k < polylinePoints2.Length - 1; k++)
                {
                    if (LineHelper.IsPointInLine(polylinePoints2[k], polylinePoints2[k + 1], unitPoint0, double1))
                    {
                        double0 = LineHelper.LineAngle(polylinePoints2[k], polylinePoints2[k + 1]);
                        return LineHelper.NearestPointOnLine(polylinePoints2[k], polylinePoints2[k + 1], unitPoint0, bool0: false);
                    }
                }
            }
            return UnitPoint.Empty;
        }

        public bool IsPointOnOrInside(UnitPoint unitPoint0)
        {
            return IsPointOnOrInside(unitPoint0, bool0: false);
        }

        public bool IsPointInside(UnitPoint unitPoint0)
        {
            return CloseShapeParam.DrawingObjects.Count == 1 && CloseShapeParam.DrawingObjects.First() is CircleTool circleTool
                ? CircleHelper.IsPointInsideCircle(circleTool.CircleParam, unitPoint0)
                : IsPointInsideContour(unitPoint0);
        }

        public bool IsLeadPointValid(UnitPoint unitPoint0, bool bool0)
        {
            if (CloseShapeParam.DrawingObjects.Count == 1 && CloseShapeParam.DrawingObjects.First() is CircleTool circleTool)
            {
                bool flag = CircleHelper.IsPointInsideCircle(circleTool.CircleParam, unitPoint0);
                return bool0 ? !flag : flag;
            }
            ContourRelation intersectionDetail = Method0(unitPoint0);
            return bool0 ? intersectionDetail == ContourRelation.Disjoint : intersectionDetail == ContourRelation.Contains;
        }

        private ContourRelation Method0(UnitPoint unitPoint_0)
        {
            lock (ContourLock)
            {
                double num = 0.0005;
                double num2 = CommonConstants.IntersectionTestTolerance.Round(4);
                if (num2.EqualsInPrecision(0.0, 1E-05))
                {
                    num2 = num;
                }
                Avalonia.Point center = new(Math.Round(unitPoint_0.XWhole, 6), Math.Round(-unitPoint_0.YWhole, 6));
                ContourRegion region = GetContourRegion(0.000001);
                return ShapeClippingHelper.Classify(region, ShapeClippingHelper.CircleRegion(center, num2));
            }
        }

        public bool IsPointInsideExtended(UnitPoint unitPoint0)
        {
            return IsPointInsideUsingRayCast(unitPoint0);
        }

        public bool IsPointInsideUsingRayCast(UnitPoint unitPoint0, RayCastScanType rayCastScanType0 = RayCastScanType.Vertical)
        {
            double tolerance = CommonConstants.LineIntersectionTolerance;
            UnitPoint p = rayCastScanType0 switch
            {
                RayCastScanType.Diagonal => new UnitPoint(BoundingBox.Left - 10.0, BoundingBox.Top - 10.0),
                RayCastScanType.Vertical => new UnitPoint(unitPoint0.XWhole, BoundingBox.Top - 10.0),
                RayCastScanType.Horizontal => new UnitPoint(BoundingBox.Left - 10.0, unitPoint0.YWhole),
                _ => new UnitPoint(0.0, 0.0),
            };
            LightLineParameter lightLineParameter = new(p, unitPoint0);
            List<UnitPoint> list = [];
            UnitPoint iP = default;
            UnitPoint iP2 = default;
            if (IsCircle)
            {
                UnitPoint ciP = default;
                UnitPoint ciP2 = default;
                return CloseShapeParam.DrawingObjects[0].ShapeParam is CircleParameter circle && ShapeIntersectionHelper.CircleLineIntersectionExtended(circle, lightLineParameter, tolerance, ref iP, ref iP2, ref ciP, ref ciP2) switch
                {
                    0 => false,
                    1 => true,
                    _ => false,
                };
            }
            List<IShapeParameter> lineCurvesLight = LineCurvesLight;
            foreach (IShapeParameter item in lineCurvesLight)
            {
                if (item is LightCurveParameter curve)
                {
                    int num = ShapeIntersectionHelper.CurveLineIntersectionExtended(curve, lightLineParameter, tolerance, ref iP, ref iP2);
                    if (num is not 0 and not 2 and 1)
                    {
                        list.Add(iP);
                    }
                }
                else if (item is LightLineParameter lightLineParameter2)
                {
                    switch (ShapeIntersectionHelper.LineLineIntersectionExtended(lightLineParameter2, lightLineParameter, tolerance, ref iP))
                    {
                        case 1:
                            list.Add(iP);
                            break;
                        default:
                            list.Add((lightLineParameter2.Y1 > lightLineParameter2.Y2) ? new UnitPoint(lightLineParameter2.X1, lightLineParameter2.Y1) : new UnitPoint(lightLineParameter2.X2, lightLineParameter2.Y2));
                            break;
                        case 0:
                            break;
                    }
                }
            }
            return list.Distinct(new UnitPointComparer(0.0001)).Count() % 2 != 0;
        }

        public bool IsPointInsideContour(UnitPoint unitPoint0)
        {
            lock (ContourLock)
            {
                if (!CurrentLocation.Contains(new PointF(unitPoint0.XWhole, unitPoint0.YWhole)))
                {
                    return false;
                }
                Avalonia.Point point = new(Math.Round(unitPoint0.XWhole, 6), Math.Round(-unitPoint0.YWhole, 6));
                return ShapeClippingHelper.ContainsPoint(GetContourRegion(0.001), point, boundaryTolerance: 0.01);
            }
        }

        internal ContourRelation CompareContourForNesting(CloseShapeTool other)
        {
            lock (ContourLock)
            {
                return CompareContour(other, tolerance: 0.5);
            }
        }

        public bool IsIntersectWithAndSetParent(CloseShapeTool closeShapeTool0, CAMShapeToolOptions? camshapeToolOptions0 = null)
        {
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            switch (CompareContour(closeShapeTool0))
            {
                case ContourRelation.Overlaps:
                    if (Smethod3(this, closeShapeTool0))
                    {
                        closeShapeTool0.mlstParentObjects.Add(this);
                        if (camshapeToolOptions0 != null)
                        {
                            camshapeToolOptions0.IsSelfIntersectionFound = true;
                        }
                    }
                    return true;
                case ContourRelation.Contains:
                    closeShapeTool0.mlstParentObjects.Add(this);
                    return false;
                case ContourRelation.Disjoint:
                case ContourRelation.Within:
                default:
                    return false;
            }
        }

        private static bool Smethod3(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            IDrawObject? drawObject = null;
            IDrawObject? objB = null;
            if (!closeShapeTool_0.mlstParentObjects.IsNullOrEmpty())
            {
                drawObject = closeShapeTool_0.mlstParentObjects.First();
            }
            if (!closeShapeTool_1.mlstParentObjects.IsNullOrEmpty())
            {
                objB = closeShapeTool_1.mlstParentObjects.First();
            }
            return drawObject != null && ReferenceEquals(drawObject, objB);
        }

        public bool IsIntersectWith(CloseShapeTool closeShapeTool0)
        {
            UnitPoint unitPoint = default;
            UnitPoint unitPoint2 = default;
            bool flag = false;
            bool flag2 = false;
            PolyLineTool polyLine = GetPolyLine();
            UnitPoint[] points = polyLine.ShapeParam.Points;
            ArgumentNullException.ThrowIfNull(closeShapeTool0);
            PolyLineTool polyLine2 = closeShapeTool0.GetPolyLine();
            UnitPoint[] points2 = polyLine2.ShapeParam.Points;
            int num = 0;
            while (true)
            {
                if (num < points2.Length)
                {
                    UnitPoint unitPoint3 = points2[num];
                    double num2 = 0.0;
                    for (int i = 0; i < points.Length; i++)
                    {
                        unitPoint.X = points[i].X - unitPoint3.X;
                        unitPoint.Y = points[i].Y - unitPoint3.Y;
                        unitPoint2.X = points[(i + 1) % points.Length].X - unitPoint3.X;
                        unitPoint2.Y = points[(i + 1) % points.Length].Y - unitPoint3.Y;
                        num2 += HitUtil.Angle2D(unitPoint.X, unitPoint.Y, unitPoint2.X, unitPoint2.Y);
                    }
                    if (Math.Abs(num2) < Math.PI)
                    {
                        flag2 = true;
                        if (flag)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        flag = true;
                        if (flag2)
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return false;
            }
            return true;
        }

        private double Method_1()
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

        public override double Area()
        {
            return CloseShapeParam.DrawingObjects.Count != 1 ? Method_1() : CloseShapeParam.DrawingObjects[0].Area();
        }

        public override UnitPoint Minimum()
        {
            return CloseShapeParam.DrawingObjects.Min(idrawObject_0 => idrawObject_0.Minimum());
        }

        public override UnitPoint Maximum()
        {
            return CloseShapeParam.DrawingObjects.Max(idrawObject_0 => idrawObject_0.Maximum());
        }

        public double GetNetArea()
        {
            return CloseShapeParam.DrawingObjects.Count != 1 ? Method2() : CloseShapeParam.DrawingObjects[0].Area();
        }

        private double Method2()
        {
            List<IDrawObject> drawingObjects = CloseShapeParam.DrawingObjects;
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref list_);
            List<UnitPoint> list = [.. ShapeHelper.GetShapePoints(list_)];
            if (list.Count == 0)
            {
                return 0.0;
            }

            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(
                list[0].IsEqual(list[^1]) ? list.Take(list.Count - 1) : list);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                list.Reverse();
            }
            list.Add(list[0]);
            double num = 0.0;
            for (int i = 1; i < list.Count; i++)
            {
                num += (list[i].X - list[i - 1].X) * (list[i - 1].Y + list[i].Y);
            }
            return Math.Abs(num * 0.5);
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
            return CloseShapeParam.DrawingObjects.Count != 1 ? Method3() : CloseShapeParam.DrawingObjects[0].CenterOfGravity();
        }

        public static CloseShapeTool CreateCloseShapeFromDrawObject(IDrawObject idrawObject0)
        {
            ArgumentNullException.ThrowIfNull(idrawObject0);
            CloseShapeParameter closeShapeParameter = new();
            closeShapeParameter.DrawingObjects.Add(idrawObject0);
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.EShape.ClosedShape, closeShapeParameter);
            closeShapeTool.OperationMode = idrawObject0.OperationMode;
            return closeShapeTool;
        }

        public static CloseShapeTool? CreateCloseShapeFromShapes(List<IDrawObject>? list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count == 0)
            {
                return null;
            }
            CloseShapeParameter closeShapeParameter_0 = new();
            list0.ForEach(idrawObject_0 =>
            {
                IDrawObject drawObject = idrawObject_0.Clone();
                drawObject.Id = idrawObject_0.Id;
                closeShapeParameter_0.DrawingObjects.Add(drawObject);
            });
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.EShape.ClosedShape, closeShapeParameter_0);
            closeShapeTool.OperationMode = list0[0].OperationMode;
            closeShapeTool.MarkingGroupId = list0[0].MarkingGroupId;
            return closeShapeTool;
        }

        public static CloseShapeTool? CreateCloseShapeFromShapes(bool bool0, List<IDrawObject> list0)
        {
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count == 0)
            {
                return null;
            }
            CloseShapeParameter closeShapeParameter_0 = new();
            if (bool0)
            {
                list0.ForEach(idrawObject_0 =>
                {
                    IDrawObject drawObject = idrawObject_0.Clone();
                    drawObject.Id = idrawObject_0.Id;
                    closeShapeParameter_0.DrawingObjects.Add(drawObject);
                });
            }
            else
            {
                closeShapeParameter_0.DrawingObjects.AddRange([.. list0]);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.EShape.ClosedShape, closeShapeParameter_0);
            closeShapeTool.OperationMode = list0[0].OperationMode;
            return closeShapeTool;
        }

        public static CloseShapeTool? CreateCloseShapeFromShapes(List<IDrawObject> list0, bool bool0)
        {
            if (!bool0)
            {
                return CreateCloseShapeFromShapes(list0);
            }
            ArgumentNullException.ThrowIfNull(list0);
            if (list0.Count == 0)
            {
                return null;
            }
            CloseShapeParameter closeShapeParameter = new();
            List<IDrawObject> collection = list0.CloneWithSameId();
            closeShapeParameter.DrawingObjects.AddRange(collection);
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.EShape.ClosedShape, closeShapeParameter);
            closeShapeTool.OperationMode = list0[0].OperationMode;
            return closeShapeTool;
        }

        internal static List<CloseShapeTool> CreateCloseShapesFromContours(IEnumerable<List<UnitPoint>> contours, float simplifyTolerance = 0)
        {
            List<CloseShapeTool> shapes = [];
            foreach (List<UnitPoint> contour in contours)
            {
                List<UnitPoint> points = contour;
                if (simplifyTolerance > 0)
                {
                    UnitPoint origin = contour[0];
                    List<UnitPoint> relativePoints = [.. contour.Select(point => point - origin)];
                    List<UnitPoint> simplified = [.. FPSimplifyHelper.Simplify(relativePoints, simplifyTolerance).Select(point => point + origin)];
                    if (simplified.Count >= 4)
                    {
                        points = simplified;
                    }
                }

                PolyLineTool polyline = PolyLineTool.GetPolyLine([.. points]);
                shapes.Add(CreateCloseShapeFromShapes([polyline])
                    ?? throw new InvalidOperationException("A polyline must produce a close shape."));
            }
            return shapes;
        }

        public static List<CloseShapeTool> GetClosedShapes(List<IDrawObject> list0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            return Smethod5(list0, configuration.ToleranceValue);
        }

        public static List<CloseShapeTool> GetClosedShapes(List<IDrawObject> list0, double double0, ref List<IShapeParameter> list1)
        {
            list0 = [.. list0.Where(drawObject4 => drawObject4.OperationMode.Mode != CommonEnums.EOperationMode.Marking)];
            list0 = [.. list0.Where(drawObject4 => drawObject4.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)];
            list0 = [.. list0.Where(drawObject4 => drawObject4.ObjectType != CommonEnums.EShape.Dimension)];
            list0 = [.. list0.Where(drawObject4 => drawObject4.ObjectType != CommonEnums.EShape.Insert)];
            list0 = [.. list0.Where(drawObject4 => drawObject4.ObjectType != CommonEnums.EShape.MText)];
            List<CloseShapeTool> list_2 = [];
            List<IDrawObject> list = [.. list0];
            for (int num = 0; num < list0.Count; num++)
            {
                IDrawObject drawObject = list0[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc3:
                        {
                            Arc3Parameter arc3Parameter = (Arc3Parameter)drawObject.ShapeParam;
                            list0[num] = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc3Parameter.GetCurveParameter());
                            list0[num].ShapeParam.OriginalDrawing = list[num];
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            CurveParameter shapeParam = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.Direction);
                            list0[num] = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                            list0[num].ShapeParam.OriginalDrawing = list[num];
                            break;
                        }
                    case CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Curve or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
            }
            List<PointOfShape> list_3 = [];
            list0.ForEach(drawObject4 =>
            {
                if (drawObject4.IsCloseShape)
                {
                    list_2.Add(CreateCloseShapeFromDrawObject(drawObject4));
                }
                else if (drawObject4.ObjectType != CommonEnums.EShape.Line || PointHelper.Distance(drawObject4.ShapeParam.Points[0], drawObject4.ShapeParam.Points[1]) != 0.0)
                {
                    Smethod8(list_3, drawObject4);
                }
            });
            IDrawObject? drawObject2 = null;
            UnitPoint unitPoint_0 = UnitPoint.Empty;
            CommonEnums.EShapePoints eShapePoints = CommonEnums.EShapePoints.Start;
            CloseShapeTool? closeShapeTool = null;
            while (list_3.Count > 0)
            {
                if (drawObject2 == null)
                {
                    drawObject2 = list_3[0].DrawObject;
                    unitPoint_0 = list_3[0].PointOfObject;
                    eShapePoints = list_3[0].WhichPoint;
                    list_3.RemoveAt(0);
                    CloseShapeTool newCloseShapeTool = CreateCloseShapeFromDrawObject(drawObject2);
                    closeShapeTool = newCloseShapeTool;
                    list_2.Add(newCloseShapeTool);
                }
                CloseShapeTool activeCloseShapeTool = closeShapeTool ?? throw new InvalidOperationException("The current close shape must be initialized before adding connected objects.");
                int num2 = list_3.FindIndex(pointOfShape_0 => pointOfShape_0.PointOfObject.IsConnected(unitPoint_0));
                if (num2 == -1)
                {
                    List<ShapeHelper.VertexConnection2> points = [];
                    for (int num3 = 0; num3 < list_3.Count; num3++)
                    {
                        PointOfShape pointOfShape = list_3[num3];
                        double double_1 = double.NaN;
                        if (pointOfShape.PointOfObject.IsConnected(unitPoint_0, double0, ref double_1))
                        {
                            points.Add(new ShapeHelper.VertexConnection2
                            {
                                Index = num3,
                                Distance = double_1
                            });
                        }
                    }
                    ShapeHelper.VertexConnection2? vertexConnection = points.FirstOrDefault(vertexConnection2_0 => vertexConnection2_0.Distance == points.Min(vertexConnection2 => vertexConnection2.Distance));
                    if (vertexConnection != null)
                    {
                        num2 = vertexConnection.Index;
                    }
                }
                if (num2 != -1)
                {
                    IDrawObject idrawObject_0 = list_3[num2].DrawObject;
                    if (eShapePoints == list_3[num2].WhichPoint)
                    {
                        idrawObject_0.ShapeParam.ChangeParameterOrder();
                    }
                    list_3.RemoveAt(num2);
                    if (list_3.Count == 0)
                    {
                        break;
                    }
                    int num4 = list_3.FindIndex(pointOfShape_0 => pointOfShape_0.DrawObject == idrawObject_0);
                    if (num4 < 0)
                    {
                        drawObject2 = null;
                        continue;
                    }
                    activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, idrawObject_0);
                    PointOfShape pointOfShape2 = list_3[num4];
                    drawObject2 = pointOfShape2.DrawObject;
                    unitPoint_0 = pointOfShape2.PointOfObject;
                    _ = list_3.Remove(pointOfShape2);
                }
                else
                {
                    ArgumentNullException.ThrowIfNull(list1);
                    if (!list1.Contains(drawObject2.ShapeParam))
                    {
                        list1.Add(drawObject2.ShapeParam);
                    }
                    drawObject2 = list_3[0].DrawObject;
                    unitPoint_0 = list_3[0].PointOfObject;
                    eShapePoints = list_3[0].WhichPoint;
                    list_3.RemoveAt(0);
                    if (list_3.Count == 0)
                    {
                        break;
                    }
                }
            }
            List<IShapeParameter> list_4 = [];
            int num5 = list_2.FindIndex(closeShapeTool_0 =>
            {
                List<PointOfShape> list_5 = [];
                closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(drawObject4 =>
                {
                    if (!drawObject4.IsCloseShape)
                    {
                        Smethod8(list_5, drawObject4);
                    }
                });
                return (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count != 1 || !closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape) && HitUtil.IsShapeSelfIntersectsForAllExtended(closeShapeTool_0.GetLineCurvesLightWeightWithoutOrder(), ref list_4, double0);
            });
            if (num5 >= 0)
            {
                list1 = list_4;
                return [];
            }
            foreach (CloseShapeTool item in list_2)
            {
                for (int num6 = 0; num6 < item.CloseShapeParam.DrawingObjects.Count; num6++)
                {
                    IDrawObject drawObject3 = item.CloseShapeParam.DrawingObjects[num6];
                    if (drawObject3.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject3.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        item.CloseShapeParam.DrawingObjects[num6] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                    }
                }
            }
            return list_2;
        }

        public static List<CloseShapeTool> GetClosedShapes(List<IDrawObject> list0, double double0)
        {
            return Smethod5(list0, double0);
        }

        private static List<CloseShapeTool> Smethod5(List<IDrawObject> list_0, double double_0)
        {
            return GetClosedShape(list_0, double_0, bool0: false, bool1: false);
        }

        public static List<CloseShapeTool> GetClosedShape(List<IDrawObject> list0, double double0, bool bool0, bool bool1)
        {
            double num = 0.1 * CommonConstants.MMScan;
            if (double0 <= num)
            {
                double0 = num;
            }
            double double_1 = CommonConstants.ConnectionTolerance;
            list0 = [.. list0];
            for (int num2 = list0.Count - 1; num2 >= 0; num2--)
            {
                IDrawObject drawObject = list0[num2];
                if ((!bool0 && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Marking) || (!bool1 && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape))
                {
                    list0.RemoveAt(num2);
                }
                else
                {
                    switch (drawObject)
                    {
                        case Arc3Tool arc3 when arc3.ObjectType == CommonEnums.EShape.Arc3:
                            {
                                Arc3Tool arc3Tool = arc3;
                                list0[num2] = CurveTool.GetCurve(arc3Tool.Arc3Param.GetCurveParameter());
                                break;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            list0[num2] = ArcHelper.ConvertArcToCurve(arc);
                            break;
                        case PointTool point when point.ObjectType == CommonEnums.EShape.Point:
                            list0[num2] = point.GetIDrawForCAM();
                            break;
                        case { ObjectType: CommonEnums.EShape.Dimension }:
                        case { ObjectType: CommonEnums.EShape.Insert }:
                        case { ObjectType: CommonEnums.EShape.MText }:
                            list0.RemoveAt(num2);
                            break;
                        default:
                            break;
                    }
                }
            }
            Dictionary<int, PointOfShape> dictionary_0 = [];
            List<CloseShapeTool> list_1 = [];
            List<PointOfShape> list2 = [];
            int num3 = 0;
            foreach (IDrawObject item3 in list0)
            {
                if (item3.IsCloseShape)
                {
                    list_1.Add(CreateCloseShapeFromDrawObject(item3));
                }
                else if (item3.ObjectType != CommonEnums.EShape.Line || PointHelper.Distance(item3.ShapeParam.Points[0], item3.ShapeParam.Points[1]) != 0.0)
                {
                    PointOfShape[] array = Smethod6(item3.Clone(), ++num3, ++num3);
                    PointOfShape pointOfShape = array[0];
                    list2.Add(pointOfShape);
                    dictionary_0.Add(pointOfShape.Id, pointOfShape);
                    PointOfShape pointOfShape2 = array[1];
                    list2.Add(pointOfShape2);
                    dictionary_0.Add(pointOfShape2.Id, pointOfShape2);
                }
            }
            IDrawObject? drawObject2 = null;
            UnitPoint unitPoint = UnitPoint.Empty;
            CommonEnums.EShapePoints eShapePoints_0 = CommonEnums.EShapePoints.Start;
            CloseShapeTool? closeShapeTool = null;
            bool flag = true;
            PointOfShapeIndex? pointIndex = null;
            if (dictionary_0.Count > 0)
            {
                pointIndex = new PointOfShapeIndex(list2);
            }
            while (dictionary_0.Count > 0)
            {
                if (drawObject2 == null)
                {
                    foreach (PointOfShape value in dictionary_0.Values)
                    {
                        if (value.DrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            drawObject2 = value.DrawObject;
                            unitPoint = value.PointOfObject;
                            eShapePoints_0 = value.WhichPoint;
                            _ = dictionary_0.Remove(value.Id);
                            break;
                        }
                    }
                    if (drawObject2 == null)
                    {
                        break;
                    }
                    CloseShapeTool newCloseShapeTool = CreateCloseShapeFromDrawObject(drawObject2);
                    closeShapeTool = newCloseShapeTool;
                    list_1.Add(newCloseShapeTool);
                }
                CloseShapeTool activeCloseShapeTool = closeShapeTool ?? throw new InvalidOperationException("The current close shape must be initialized before adding connected objects.");
                PointOfShape? pointOfShape3 = null;
                int num4 = -1;
                int num5 = -1;
                if (pointIndex != null)
                {
                    PointOfShape[] array2 = pointIndex.Nearest(unitPoint.XWhole, unitPoint.YWhole, 10);
                    for (int i = 0; i < array2.Length; i++)
                    {
                        PointOfShape item = array2[i];
                        if (!dictionary_0.ContainsKey(item.Id))
                        {
                            continue;
                        }
                        double num6 = PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, item.PointOfObject.XWhole, item.PointOfObject.YWhole, bool0: true);
                        if (num6 <= double_1)
                        {
                            if (num4 == -1)
                            {
                                num4 = i;
                            }
                            if (item.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop && item.WhichPoint == CommonEnums.EShapePoints.End)
                            {
                                pointOfShape3 = item;
                                break;
                            }
                        }
                        else if (num6 <= double0 && num5 == -1)
                        {
                            num5 = i;
                        }
                    }
                    if (pointOfShape3 == null)
                    {
                        if (num4 > -1)
                        {
                            pointOfShape3 = array2[num4];
                        }
                        else if (num5 > -1)
                        {
                            pointOfShape3 = array2[num5];
                        }
                    }
                }
                if (pointOfShape3 != null)
                {
                    IDrawObject drawObject3 = pointOfShape3.DrawObject;
                    if (eShapePoints_0 == pointOfShape3.WhichPoint)
                    {
                        drawObject3.ShapeParam.ChangeParameterOrder();
                    }
                    _ = dictionary_0.Remove(pointOfShape3.Id);
                    if (dictionary_0.Count == 0)
                    {
                        break;
                    }
                    if (!dictionary_0.ContainsKey((pointOfShape3.OtherReference ?? throw new UnreachableException("OtherReference has no value.")).Id))
                    {
                        drawObject2 = null;
                        continue;
                    }
                    activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, drawObject3);
                    if (drawObject3.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        List<PointOfShape> list_2 = [.. from pointOfShape5 in dictionary_0.Values.ToArray()
                                                     where pointOfShape5.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop
                                                     select pointOfShape5];
                        PointOfShape pointOfShape_0 = pointOfShape3.OtherReference;
                        UnitPoint unitPoint_0 = pointOfShape_0.PointOfObject;
                        _ = list_2.RemoveAll(pointOfShape5 => pointOfShape5.DrawObject == pointOfShape_0.DrawObject);
                        _ = dictionary_0.Remove(pointOfShape3.OtherReference.Id);
                        List<PointOfShape> list_3 = [.. list_2.Where(pointOfShape5 => pointOfShape5.PointOfObject.IsConnected(unitPoint_0, double_1))];
                        List<PointOfShape> list3 = [];
                        int int_0;
                        for (int_0 = 0; int_0 < list_3.Count; int_0++)
                        {
                            list3.AddRange([.. list_2.Where(pointOfShape5 => pointOfShape5.DrawObject == list_3[int_0].DrawObject)]);
                        }
                        list3.ForEach(item3 =>
                        {
                            _ = list_2.Remove(item3);
                        });
                        for (int num7 = 0; num7 < list3.Count; num7++)
                        {
                            PointOfShape pointOfShape_1 = list3[num7];
                            List<PointOfShape> list4 = [.. list_2.Where(pointOfShape5 => pointOfShape5.PointOfObject.IsConnected(pointOfShape_1.PointOfObject, double_1))];
                            if (list4.Count == 0)
                            {
                                continue;
                            }
                            list4.ForEach(item3 =>
                            {
                                _ = list_2.Remove(item3);
                            });
                            List<PointOfShape> list_4 = [];
                            list4.ForEach(pointOfShape5 =>
                            {
                                list_4.AddRange(list_2.Where(pointOfShape6 => pointOfShape6.DrawObject == pointOfShape5.DrawObject));
                            });
                            list_4.ForEach(item3 =>
                            {
                                _ = list_2.Remove(item3);
                            });
                            list4.AddRange(list_4);
                            list3.AddRange(list4);
                            if (list_2.Count == 0)
                            {
                                break;
                            }
                        }
                        PointOfShape? pointOfShape_2 = null;
                        List<UnitPoint> list5 = [unitPoint_0];
                        List<UnitPoint> list6 = list5;
                        list6.AddRange(list3.Select(pointOfShape5 => pointOfShape5.PointOfObject));
                        for (int num8 = 0; num8 < list3.Count; num8++)
                        {
                            PointOfShape pointOfShape_3 = list3[num8];
                            if (Enumerable.Count(list6, unitPoint2 => unitPoint2.IsConnected(pointOfShape_3.PointOfObject, double_1)) <= 1)
                            {
                                pointOfShape_2 = pointOfShape_3;
                                _ = list3.RemoveAll(pointOfShape5 => pointOfShape5.DrawObject == pointOfShape_3.DrawObject);
                                break;
                            }
                        }
                        UnitPoint unitPoint_1 = unitPoint_0;
                        for (int num9 = 0; num9 < list3.Count; num9++)
                        {
                            PointOfShape? pointOfShape_4 = list3.FirstOrDefault(pointOfShape5 => pointOfShape5.PointOfObject.IsConnected(unitPoint_1, double_1) && pointOfShape5.WhichPoint == eShapePoints_0);
                            if (pointOfShape_4 == null)
                            {
                                pointOfShape_4 = list3.FirstOrDefault(pointOfShape5 => pointOfShape5.PointOfObject.IsConnected(unitPoint_1, double_1));
                                if (pointOfShape_4 == null)
                                {
                                    continue;
                                }
                            }
                            _ = list3.Remove(pointOfShape_4);
                            PointOfShape? pointOfShape4 = list3.FirstOrDefault(pointOfShape5 => pointOfShape5.DrawObject == pointOfShape_4.DrawObject);
                            if (pointOfShape4 != null)
                            {
                                unitPoint_1 = pointOfShape4.PointOfObject;
                                _ = list3.Remove(pointOfShape4);
                                activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_4.DrawObject);
                            }
                            else
                            {
                                unitPoint_1 = pointOfShape_4.PointOfObject;
                            }
                            _ = dictionary_0.Remove(pointOfShape_4.Id);
                            _ = dictionary_0.Remove((pointOfShape_4.OtherReference ?? throw new UnreachableException("OtherReference has no value.")).Id);
                            num9 = -1;
                        }
                        if (pointOfShape_2 == null)
                        {
                            drawObject2 = null;
                            continue;
                        }
                        List<PointOfShape> list7 = [.. from pointOfShape5 in dictionary_0.Values.ToArray()
                                                    where pointOfShape5.DrawObject == pointOfShape_2.DrawObject
                                                    select pointOfShape5];
                        _ = list7.Remove(pointOfShape_2);
                        list7.ForEach(pointOfShape5 =>
                        {
                            _ = dictionary_0.Remove(pointOfShape5.Id);
                        });
                        pointOfShape3.OtherReference = pointOfShape_2;
                        activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_2.DrawObject);
                    }
                    PointOfShape otherReference = pointOfShape3.OtherReference;
                    drawObject2 = otherReference.DrawObject;
                    unitPoint = otherReference.PointOfObject;
                    _ = dictionary_0.Remove(otherReference.Id);
                    continue;
                }
                flag = false;
                break;
            }
            if (!flag)
            {
                return [];
            }
            List<IShapeParameter> list_5 = [];
            int num10 = list_1.FindIndex(closeShapeTool_0 =>
            {
                List<PointOfShape> list_7 = [];
                closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
                {
                    if (!idrawObject_0.IsCloseShape)
                    {
                        Smethod8(list_7, idrawObject_0);
                    }
                });
                return (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count != 1 || !closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape) && HitUtil.IsShapeSelfIntersectsForAllExtended(closeShapeTool_0.LineCurvesLight, ref list_5, double0);
            });
            if (num10 >= 0)
            {
                return [];
            }
            List<CircleTool> list_6 = [];
            list_1.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
                {
                    if (idrawObject_0.IsCloseShape && idrawObject_0 is CircleTool circle2)
                    {
                        list_6.Add(circle2);
                    }
                });
            });
            foreach (CloseShapeTool item4 in list_1)
            {
                for (int num11 = 0; num11 < item4.CloseShapeParam.DrawingObjects.Count; num11++)
                {
                    IDrawObject drawObject4 = item4.CloseShapeParam.DrawingObjects[num11];
                    if (drawObject4.ObjectType == CommonEnums.EShape.Curve)
                    {
                        item4.CloseShapeParam.DrawingObjects[num11] = ArcHelper.ConvertCurveToArc((CurveTool)drawObject4);
                    }
                }
            }
            List<CloseShapeTool> list8 = [.. list_1.Where(closeShapeTool_0 => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum(idrawObject_0 => Utils.CalculatePerimeter(idrawObject_0)) < CommonConstants.MMScan)];
            if (list8.Count > 0)
            {
                list8.ForEach(closeShapeTool_0 =>
                {
                    _ = list_1.Remove(closeShapeTool_0);
                });
            }
            return list_1;
        }

        private static PointOfShape[] Smethod6(IDrawObject idrawObject_0, int int_0, int int_1)
        {
            PointOfShape pointOfShape = new()
            {
                Id = int_0,
                DrawObject = idrawObject_0,
                PointOfObject = ShapeHelper.GetStartPoint(idrawObject_0),
                WhichPoint = CommonEnums.EShapePoints.Start
            };
            PointOfShape pointOfShape2 = pointOfShape;
            PointOfShape pointOfShape3 = new()
            {
                Id = int_1,
                DrawObject = idrawObject_0,
                PointOfObject = ShapeHelper.GetEndPoint(idrawObject_0),
                WhichPoint = CommonEnums.EShapePoints.End
            };
            PointOfShape pointOfShape4 = pointOfShape2.OtherReference = pointOfShape3;
            pointOfShape4.OtherReference = pointOfShape2;
            return [pointOfShape2, pointOfShape4];
        }

        public static List<CloseShapeTool> GetClosedShape(List<IDrawObject> list0, double double0, bool bool0, bool bool1, bool bool2)
        {
            double double_1 = CommonConstants.ConnectionTolerance;
            if (!bool0)
            {
                list0 = [.. list0.Where(drawObject4 => drawObject4.OperationMode.Mode != CommonEnums.EOperationMode.Marking)];
            }
            if (!bool1)
            {
                list0 = [.. list0.Where(drawObject4 => drawObject4.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)];
            }
            list0 = [.. list0.Where(drawObject4 => drawObject4.ObjectType != CommonEnums.EShape.Dimension)];
            list0 = [.. list0.Where(drawObject4 => drawObject4.ObjectType != CommonEnums.EShape.Insert)];
            list0 = [.. list0.Where(drawObject4 => drawObject4.ObjectType != CommonEnums.EShape.MText)];
            List<CloseShapeTool> list_1 = [];
            for (int num = 0; num < list0.Count; num++)
            {
                IDrawObject drawObject = list0[num];
                if (drawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    list0[num] = ArcHelper.ConvertArcToCurve((ArcTool)drawObject);
                }
            }
            List<PointOfShape> list_2 = [];
            list0.ForEach(drawObject4 =>
            {
                if (drawObject4.IsCloseShape)
                {
                    list_1.Add(CreateCloseShapeFromDrawObject(drawObject4));
                }
                else if (drawObject4.ObjectType != CommonEnums.EShape.Line || PointHelper.Distance(drawObject4.ShapeParam.Points[0], drawObject4.ShapeParam.Points[1]) != 0.0)
                {
                    Smethod8(list_2, drawObject4.Clone());
                }
            });
            IDrawObject? drawObject2 = null;
            UnitPoint unitPoint_0 = UnitPoint.Empty;
            CommonEnums.EShapePoints eShapePoints_0 = CommonEnums.EShapePoints.Start;
            CloseShapeTool? closeShapeTool = null;
            bool flag = true;
            while (list_2.Count > 0)
            {
                if (drawObject2 == null)
                {
                    int num2 = -1;
                    while (num2 < list_2.Count - 1)
                    {
                        num2++;
                        if (list_2[num2].DrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            break;
                        }
                    }
                    drawObject2 = list_2[num2].DrawObject;
                    unitPoint_0 = list_2[num2].PointOfObject;
                    eShapePoints_0 = list_2[num2].WhichPoint;
                    list_2.RemoveAt(num2);
                    if (drawObject2 == null)
                    {
                        break;
                    }
                    CloseShapeTool newCloseShapeTool = CreateCloseShapeFromDrawObject(drawObject2);
                    closeShapeTool = newCloseShapeTool;
                    list_1.Add(newCloseShapeTool);
                }
                CloseShapeTool activeCloseShapeTool = closeShapeTool ?? throw new InvalidOperationException("The current close shape must be initialized before adding connected objects.");
                int num3 = list_2.FindIndex(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double_1) && pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop && pointOfShape4.WhichPoint == CommonEnums.EShapePoints.End);
                int num4 = num3;
                if (num4 == -1)
                {
                    num4 = list_2.FindIndex(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double_1));
                }
                if (num4 == -1)
                {
                    List<ShapeHelper.VertexConnection2> points = [];
                    for (int num5 = 0; num5 < list_2.Count; num5++)
                    {
                        PointOfShape pointOfShape = list_2[num5];
                        double double_2 = double.NaN;
                        if (pointOfShape.PointOfObject.IsConnected(unitPoint_0, double0, ref double_2))
                        {
                            points.Add(new ShapeHelper.VertexConnection2
                            {
                                Index = num5,
                                Distance = double_2
                            });
                        }
                    }
                    ShapeHelper.VertexConnection2? vertexConnection = points.FirstOrDefault(vertexConnection2_0 => vertexConnection2_0.Distance == points.Min(vertexConnection2 => vertexConnection2.Distance));
                    if (vertexConnection != null)
                    {
                        num4 = vertexConnection.Index;
                    }
                }
                if (num4 != -1)
                {
                    IDrawObject idrawObject_0 = list_2[num4].DrawObject;
                    if (eShapePoints_0 == list_2[num4].WhichPoint)
                    {
                        idrawObject_0.ShapeParam.ChangeParameterOrder();
                    }
                    list_2.RemoveAt(num4);
                    if (list_2.Count == 0)
                    {
                        break;
                    }
                    int num6 = list_2.FindIndex(pointOfShape4 => pointOfShape4.DrawObject == idrawObject_0);
                    if (num6 < 0)
                    {
                        drawObject2 = null;
                        continue;
                    }
                    activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, idrawObject_0);
                    if (idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        List<PointOfShape> list_3 = [.. list_2.Where(pointOfShape4 => pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)];
                        PointOfShape pointOfShape_0 = list_2[num6];
                        UnitPoint unitPoint_1 = pointOfShape_0.PointOfObject;
                        _ = list_3.RemoveAll(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_0.DrawObject);
                        list_2.RemoveAt(num6);
                        List<PointOfShape> list_4 = [.. list_3.Where(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_1, double_1))];
                        List<PointOfShape> list = [];
                        int int_0;
                        for (int_0 = 0; int_0 < list_4.Count; int_0++)
                        {
                            list.AddRange([.. list_3.Where(pointOfShape4 => pointOfShape4.DrawObject == list_4[int_0].DrawObject)]);
                        }
                        list.ForEach(item =>
                        {
                            _ = list_3.Remove(item);
                        });
                        for (int num7 = 0; num7 < list.Count; num7++)
                        {
                            PointOfShape pointOfShape_1 = list[num7];
                            List<PointOfShape> list2 = [.. list_3.Where(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(pointOfShape_1.PointOfObject, double_1))];
                            if (list2.Count == 0)
                            {
                                continue;
                            }
                            list2.ForEach(item =>
                            {
                                _ = list_3.Remove(item);
                            });
                            List<PointOfShape> list_5 = [];
                            list2.ForEach(pointOfShape4 =>
                            {
                                list_5.AddRange(list_3.Where(pointOfShape5 => pointOfShape5.DrawObject == pointOfShape4.DrawObject));
                            });
                            list_5.ForEach(item =>
                            {
                                _ = list_3.Remove(item);
                            });
                            list2.AddRange(list_5);
                            list.AddRange(list2);
                            if (list_3.Count == 0)
                            {
                                break;
                            }
                        }
                        PointOfShape? pointOfShape_2 = null;
                        List<UnitPoint> list3 = [unitPoint_1];
                        List<UnitPoint> list4 = list3;
                        list4.AddRange(list.Select(pointOfShape4 => pointOfShape4.PointOfObject));
                        for (int num8 = 0; num8 < list.Count; num8++)
                        {
                            PointOfShape pointOfShape_3 = list[num8];
                            if (Enumerable.Count(list4, unitPoint => unitPoint.IsConnected(pointOfShape_3.PointOfObject, double_1)) <= 1)
                            {
                                pointOfShape_2 = pointOfShape_3;
                                _ = list.RemoveAll(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_3.DrawObject);
                                break;
                            }
                        }
                        UnitPoint unitPoint_2 = unitPoint_1;
                        for (int num9 = 0; num9 < list.Count; num9++)
                        {
                            PointOfShape? pointOfShape_4 = list.FirstOrDefault(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double_1) && pointOfShape4.WhichPoint == eShapePoints_0);
                            if (pointOfShape_4 == null)
                            {
                                pointOfShape_4 = list.FirstOrDefault(pointOfShape4 => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double_1));
                                if (pointOfShape_4 == null)
                                {
                                    continue;
                                }
                            }
                            _ = list.Remove(pointOfShape_4);
                            PointOfShape? pointOfShape2 = list.FirstOrDefault(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
                            if (pointOfShape2 != null)
                            {
                                unitPoint_2 = pointOfShape2.PointOfObject;
                                _ = list.Remove(pointOfShape2);
                                activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_4.DrawObject);
                            }
                            else
                            {
                                unitPoint_2 = pointOfShape_4.PointOfObject;
                            }
                            _ = list_2.RemoveAll(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
                            num9 = -1;
                        }
                        if (pointOfShape_2 == null)
                        {
                            drawObject2 = null;
                            continue;
                        }
                        List<PointOfShape> list5 = [.. list_2.Where(pointOfShape4 => pointOfShape4.DrawObject == pointOfShape_2.DrawObject)];
                        _ = list5.Remove(pointOfShape_2);
                        list5.ForEach(item =>
                        {
                            _ = list_2.Remove(item);
                        });
                        num6 = list_2.IndexOf(pointOfShape_2);
                        activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_2.DrawObject);
                    }
                    PointOfShape pointOfShape3 = list_2[num6];
                    drawObject2 = pointOfShape3.DrawObject;
                    unitPoint_0 = pointOfShape3.PointOfObject;
                    _ = list_2.Remove(pointOfShape3);
                    continue;
                }
                flag = false;
                break;
            }
            if (!flag)
            {
                return [];
            }
            if (bool2)
            {
                List<IShapeParameter> list_6 = [];
                int num10 = list_1.FindIndex(closeShapeTool_0 =>
                {
                    List<PointOfShape> list_7 = [];
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach(drawObject4 =>
                    {
                        if (!drawObject4.IsCloseShape)
                        {
                            Smethod8(list_7, drawObject4);
                        }
                    });
                    return (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count != 1 || !closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape) && HitUtil.IsShapeSelfIntersectsForAllExtended(closeShapeTool_0.LineCurvesLight, ref list_6, double0);
                });
                if (num10 >= 0)
                {
                    return [];
                }
            }
            foreach (CloseShapeTool item in list_1)
            {
                for (int num11 = 0; num11 < item.CloseShapeParam.DrawingObjects.Count; num11++)
                {
                    IDrawObject drawObject3 = item.CloseShapeParam.DrawingObjects[num11];
                    if (drawObject3.ObjectType == CommonEnums.EShape.Curve)
                    {
                        item.CloseShapeParam.DrawingObjects[num11] = ArcHelper.ConvertCurveToArc((CurveTool)drawObject3);
                    }
                }
            }
            return list_1;
        }

        private static void Smethod8(List<PointOfShape> list_0, IDrawObject idrawObject_0)
        {
            PointOfShape pointOfShape = new()
            {
                DrawObject = idrawObject_0,
                PointOfObject = ShapeHelper.GetStartPoint(idrawObject_0),
                WhichPoint = CommonEnums.EShapePoints.Start
            };
            PointOfShape item = pointOfShape;
            list_0.Add(item);
            PointOfShape pointOfShape2 = new()
            {
                DrawObject = idrawObject_0,
                PointOfObject = ShapeHelper.GetEndPoint(idrawObject_0),
                WhichPoint = CommonEnums.EShapePoints.End
            };
            PointOfShape item2 = pointOfShape2;
            list_0.Add(item2);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            List<UnitPoint> list = [];
            if (type == CommonEnums.ENearestPointType.NearestMidPoint)
            {
                list.AddRange(CloseShapeParam.DrawingObjects.Select(idrawObject_0 => idrawObject_0.GetNearestPointOnShape(referencePoint, type)));
                return PointHelper.GetNearestPoint(referencePoint, list);
            }
            return default;
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            if (CloseShapeParam?.DrawingObjects.IsNullOrEmpty() != false)
            {
                return [];
            }

            List<EndPointsInfo> endpoints = [];
            foreach (IDrawObject drawingObject in CloseShapeParam.DrawingObjects)
            {
                if (drawingObject?.GetEndPointsInfo() is { } childEndpoints)
                {
                    endpoints.AddRange(childEndpoints);
                }
            }
            return endpoints;
        }

        public CloseShapeTool? Offset(double double0, bool bool0)
        {
            return Offset(bool0, double0, this);
        }

        public CloseShapeTool? Offset(double double0, bool bool0, bool bool1)
        {
            return Offset(bool0, double0, bool1 ? (Clone() as CloseShapeTool) : this);
        }

        private static CloseShapeTool? Offset(bool bool_0, double double_0, CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            OffsetShape offsetShape = new()
            {
                OffsetBy = double_0,
                OffsetInside = bool_0,
                CanResolveLoop = true
            };
            OffsetShape offsetShape_ = offsetShape;
            return ShapeHelper.OffsetCloseShapeQuick(closeShapeTool_0, offsetShape_);
        }

        public override IDrawObject? Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            if (!OffsetContour(offsetBy, isInsideOffset, closeShape, canResolveLoops))
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShape);
                if (cAMShapeTool == null)
                {
                    return null;
                }
            }
            ShapeHelper.AssignExistingFamilyId(this, closeShape);
            return closeShape;
        }

        public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
        {
            CloseShapeParam.DrawingObjects.ForEach(idrawObject_0 =>
            {
                idrawObject_0.GetLXDEntity(list, pointOnShape);
            });
        }

        private static bool OffsetContour(double double_0, bool bool_0, CloseShapeTool closeShapeTool_0, bool bool_2 = true)
        {
            OffsetShape offsetShape = new()
            {
                OffsetBy = double_0,
                OffsetInside = bool_0,
                CanResolveLoop = bool_2
            };
            OffsetShape offsetShape_ = offsetShape;
            CloseShapeTool? closeShapeTool_1 = (CloseShapeTool)closeShapeTool_0.Clone();
            ShapeHelper.OffsetCloseShape(ref closeShapeTool_1, offsetShape_);
            if (closeShapeTool_1 != null)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (drawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                        drawObject2.OperationMode = new OperationInfo(drawObject.OperationMode.Mode);
                        drawingObjects[i] = drawObject2;
                    }
                }
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                return true;
            }
            return false;
        }

        private static List<IShapeParameter> Smethod9(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IShapeParameter> list = [];
            List<IDrawObject> list2 = [.. ienumerable_0.OrderByDescending(idrawObject_0 => idrawObject_0.Maximum().YWhole - idrawObject_0.Minimum().YWhole)];
            for (int num = 0; num < list2.Count; num++)
            {
                IDrawObject drawObject = list2[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curve = (CurveParameter)drawObject.ShapeParam;
                            list.Add(CurveParameter.NewCurve(curve));
                            continue;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter line = (LineParameter)drawObject.ShapeParam;
                            list.Add(LineParameter.NewLine(line));
                            continue;
                        }
                    case CommonEnums.EShape.Circle:
                        {
                            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                            list.Add(CircleParameter.NewCircle(circleParameter));
                            continue;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            list.Add(arcParameter.GetCurveParameter());
                            continue;
                        }
                    case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                        CommonEnums.EShape.Polygon or CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> list3;
                if (polylinePoints[0].IsConnected(polylinePoints[^1]))
                {
                    list3 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                    list3.Add(polylinePoints[0]);
                }
                else
                {
                    list3 = [.. polylinePoints.Distinct()];
                }
                IEnumerable<LineParameter> lines = LineParameter.GetLines(list3);
                list.AddRange(lines.Cast<IShapeParameter>());
            }
            return list;
        }

        private static List<IShapeParameter> Smethod10(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IShapeParameter> list = [];
            List<IDrawObject> list2 = [.. ienumerable_0.OrderByDescending(idrawObject_0 => idrawObject_0.Maximum().YWhole - idrawObject_0.Minimum().YWhole)];
            for (int num = 0; num < list2.Count; num++)
            {
                IDrawObject drawObject = list2[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] polylinePoints3 = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> unitPoints = (!polylinePoints3[0].IsConnected(polylinePoints3[^1])) ? [.. polylinePoints3.Distinct()] : [.. polylinePoints3.Take(polylinePoints3.Length - 1).Distinct()];
                            IEnumerable<LightLineParameter> lines3 = LightLineParameter.GetLines(unitPoints);
                            list.AddRange(lines3.Cast<IShapeParameter>());
                            break;
                        }
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curve = (CurveParameter)drawObject.ShapeParam;
                            list.Add(LightCurveParameter.NewCurve(curve));
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter line = (LineParameter)drawObject.ShapeParam;
                            LightLineParameter lightLineParameter = LightLineParameter.NewLine(line);
                            lightLineParameter.OriginalDrawing = drawObject;
                            list.Add(lightLineParameter);
                            break;
                        }
                    case CommonEnums.EShape.Circle:
                        {
                            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                            list.Add(CircleParameter.NewCircle(circleParameter));
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            list.Add(arcParameter.GetLightCurveParameter());
                            break;
                        }
                    case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        {
                            UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list4;
                            if (polylinePoints2[0].IsConnected(polylinePoints2[^1]))
                            {
                                list4 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                                list4.Add(polylinePoints2[0]);
                            }
                            else
                            {
                                list4 = [.. polylinePoints2.Distinct()];
                            }
                            IEnumerable<LightLineParameter> lines2 = LightLineParameter.GetLines(list4);
                            list.AddRange(lines2.Cast<IShapeParameter>());
                            break;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list3;
                            if (polylinePoints[0].IsConnected(polylinePoints[^1]))
                            {
                                list3 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list3.Add(polylinePoints[0]);
                            }
                            else
                            {
                                list3 = [.. polylinePoints.Distinct()];
                                list3.Add(polylinePoints[0]);
                            }
                            IEnumerable<LightLineParameter> lines = LightLineParameter.GetLines(list3);
                            list.AddRange(lines.Cast<IShapeParameter>());
                            break;
                        }
                }
            }
            return list;
        }

        public static IEnumerable<IShapeParameter> GetLineCurvesLightWeightWithoutOrder(IEnumerable<IDrawObject> ienumerable0)
        {
            List<IShapeParameter> list = [];
            List<IDrawObject> list2 = [.. ienumerable0];
            for (int i = 0; i < list2.Count; i++)
            {
                IDrawObject drawObject = list2[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curve = (CurveParameter)drawObject.ShapeParam;
                            LightCurveParameter lightCurveParameter = LightCurveParameter.NewCurve(curve);
                            lightCurveParameter.OriginalDrawing = drawObject;
                            list.Add(lightCurveParameter);
                            continue;
                        }
                    case CommonEnums.EShape.Arc3:
                        {
                            Arc3Parameter arc3Parameter = (Arc3Parameter)drawObject.ShapeParam;
                            LightCurveParameter lightCurveParameter2 = arc3Parameter.GetLightCurveParameter();
                            lightCurveParameter2.OriginalDrawing = drawObject;
                            list.Add(lightCurveParameter2);
                            continue;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter line = (LineParameter)drawObject.ShapeParam;
                            LightLineParameter lightLineParameter = LightLineParameter.NewLine(line);
                            lightLineParameter.OriginalDrawing = drawObject;
                            list.Add(lightLineParameter);
                            continue;
                        }
                    case CommonEnums.EShape.Circle:
                        {
                            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                            CircleParameter circleParameter2 = CircleParameter.NewCircle(circleParameter);
                            circleParameter2.OriginalDrawing = drawObject;
                            list.Add(circleParameter2);
                            continue;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            LightCurveParameter lightCurveParameter3 = arcParameter.GetLightCurveParameter();
                            lightCurveParameter3.OriginalDrawing = drawObject;
                            list.Add(lightCurveParameter3);
                            continue;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list3;
                            if (polylinePoints[0].IsConnected(polylinePoints[^1]))
                            {
                                list3 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list3.Add(polylinePoints[0]);
                            }
                            else
                            {
                                list3 = [.. polylinePoints.Distinct()];
                                list3.Add(polylinePoints[0]);
                            }
                            IEnumerable<LightLineParameter> lines = LightLineParameter.GetLines(list3);
                            foreach (LightLineParameter item in lines)
                            {
                                item.OriginalDrawing = drawObject;
                            }
                            list.AddRange(lines.Cast<IShapeParameter>());
                            continue;
                        }
                    case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.BezierCurve or
                        CommonEnums.EShape.PolyBezierCurve or CommonEnums.EShape.Remnant or
                        CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or CommonEnums.EShape.Spline or
                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
                UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> list4;
                if (polylinePoints2[0].IsConnected(polylinePoints2[^1]))
                {
                    list4 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                    list4.Add(polylinePoints2[0]);
                }
                else
                {
                    list4 = [.. polylinePoints2.Distinct()];
                }
                IEnumerable<LightLineParameter> lines2 = LightLineParameter.GetLines(list4);
                foreach (LightLineParameter item2 in lines2)
                {
                    item2.OriginalDrawing = drawObject;
                }
                list.AddRange(lines2.Cast<IShapeParameter>());
            }
            return list;
        }

        public List<IShapeParameter> GetLineCurvesLightWeightWithoutOrder()
        {
            List<IShapeParameter> list = [];
            List<IDrawObject> list2 = [.. CloseShapeParam.DrawingObjects];
            for (int i = 0; i < list2.Count; i++)
            {
                IDrawObject drawObject = list2[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                            LightCurveParameter lightCurveParameter2 = LightCurveParameter.NewCurve(curveParameter);
                            lightCurveParameter2.OriginalDrawing = curveParameter.OriginalDrawing;
                            list.Add(lightCurveParameter2);
                            continue;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter line = (LineParameter)drawObject.ShapeParam;
                            LightLineParameter lightLineParameter = LightLineParameter.NewLine(line);
                            lightLineParameter.OriginalDrawing = drawObject;
                            list.Add(lightLineParameter);
                            continue;
                        }
                    case CommonEnums.EShape.Circle:
                        {
                            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                            CircleParameter circleParameter2 = CircleParameter.NewCircle(circleParameter);
                            circleParameter2.OriginalDrawing = drawObject;
                            list.Add(circleParameter2);
                            continue;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            LightCurveParameter lightCurveParameter = arcParameter.GetLightCurveParameter();
                            lightCurveParameter.OriginalDrawing = drawObject;
                            list.Add(lightCurveParameter);
                            continue;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list3;
                            if (polylinePoints[0].IsConnected(polylinePoints[^1]))
                            {
                                list3 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list3.Add(polylinePoints[0]);
                            }
                            else
                            {
                                list3 = [.. polylinePoints.Distinct()];
                                list3.Add(polylinePoints[0]);
                            }
                            IEnumerable<LightLineParameter> lines = LightLineParameter.GetLines(list3);
                            foreach (LightLineParameter item in lines)
                            {
                                item.OriginalDrawing = drawObject;
                            }
                            list.AddRange(lines.Cast<IShapeParameter>());
                            continue;
                        }
                    case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.Spline or CommonEnums.EShape.MText or
                        CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        break;
                }
                UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> list4;
                if (polylinePoints2[0].IsConnected(polylinePoints2[^1]))
                {
                    list4 = [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                    list4.Add(polylinePoints2[0]);
                }
                else
                {
                    list4 = [.. polylinePoints2.Distinct()];
                }
                IEnumerable<LightLineParameter> lines2 = LightLineParameter.GetLines(list4);
                foreach (LightLineParameter item2 in lines2)
                {
                    item2.OriginalDrawing = drawObject;
                }
                list.AddRange(lines2.Cast<IShapeParameter>());
            }
            return list;
        }

        private static IEnumerable<Edge> Smethod11(UnitPoint[] ilist_0)
        {
            List<Edge> list = [];
            int num = ilist_0.Length - 1;
            for (int i = 1; i <= num; i++)
            {
                list.Add(new Edge
                {
                    StartPoint = ilist_0[i - 1],
                    EndPoint = ilist_0[i % num]
                });
            }
            return [.. list.OrderByDescending(edge_0 => Math.Abs(edge_0.StartPoint.Y - edge_0.EndPoint.Y))];
        }

        private void Update()
        {
            if (!_geometryOffset.IsNaN && !_geometryOffset.IsNull && !_geometryOffset.IsZero)
            {
                Method5();
            }
        }

        private void Method5()
        {
            CloseShapeParam.AddOffset(_geometryOffset);
            InvalidateContourRegion();
            if (mBoundingBox.IsNull)
            {
                SetBoundingBox();
            }
            else
            {
                mBoundingBox.Location = new PointF(mBoundingBox.X + _geometryOffset.XWhole, mBoundingBox.Y + _geometryOffset.YWhole);
            }
            if (!mCenter.IsNull)
            {
                mCenter += _geometryOffset;
            }
            if (!mFirstShapePoint.IsNull)
            {
                mFirstShapePoint += _geometryOffset;
            }
            mEdges.Clear();
            mLinesCurvesList.Clear();
            mLinesCurvesLightList.Clear();
            mPolylinePoints.Clear();
            _geometryOffset.X = 0.0;
            _geometryOffset.Y = 0.0;
        }

        public void ForceUpdate()
        {
            CloseShapeParam.AddOffset(_geometryOffset);
            InvalidateContourRegion();
            SetBoundingBox();
            mPolylinePoints.Clear();
            SetArea();
            SetCenterOfGravity();
            if (!mFirstShapePoint.IsNull)
            {
                mFirstShapePoint += _geometryOffset;
            }
            mEdges.Clear();
            mLinesCurvesList.Clear();
            mLinesCurvesLightList.Clear();
            _geometryOffset.X = 0.0;
            _geometryOffset.Y = 0.0;
        }

        public void UpdateMeasurementsAndLocation()
        {
            Update();
        }

        internal void ApplyStoredOffsets()
        {
            Update();
            mTopBevelCloseShape?.Update();
            mBottomBevelCloseShape?.Update();
        }

        public void UpdateMeasurements()
        {
            Update();
        }

        public void UpdateLocation()
        {
            Update();
        }

        public void UpdateShapeLocation()
        {
            Update();
        }

        public void UpdateLightLineCurveObjects()
        {
            mLinesCurvesLightList.Clear();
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

        public void MoveShape(UnitPoint unitPoint0)
        {
            GeometryOffset += unitPoint0;
        }


        public void MoveShape(UnitPoint unitPoint0, bool bool0)
        {
            GeometryOffset += unitPoint0;
            if (bool0)
            {
                MoveBevelCloseShape(unitPoint0);
            }
        }

        public void MoveBevelCloseShape(UnitPoint unitPoint0)
        {
            if (BevelShapeHelper.HasBevelCloseShape(this, BevelCuttingType.Top) && TopBevelCloseShape is { } topBevelCloseShape)
            {
                topBevelCloseShape.MoveShape(unitPoint0);
            }
            if (BevelShapeHelper.HasBevelCloseShape(this, BevelCuttingType.Bottom) && BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                bottomBevelCloseShape.MoveShape(unitPoint0);
            }
        }

        public CloseShapeTool? OffsetPartInside(double double0)
        {
            CloseShapeTool closeShapeTool = (CloseShapeTool)Clone();
            return closeShapeTool.Offset(double0, isInsideOffset: true, closeShapeTool) as CloseShapeTool;
        }

        public CloseShapeTool? OffsetPartInside(double double0, bool bool0)
        {
            if (!bool0)
            {
                return OffsetPartInside(double0);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)Clone();
            return closeShapeTool.ReverseOffset(double0, isInsideOffset: true, closeShapeTool, handleLoops: true) as CloseShapeTool;
        }

        private CloseShapeTool? Method8()
        {
            if (IsTopBevelDirty)
            {
                List<IDrawObject> distinctBevelDrawingObjects = BevelShapeHelper.GetDistinctBevelDrawingObjects(CloseShapeParam.DrawingObjects, BevelCuttingType.Top);
                CloseShapeTool closeShapeTool = (CloseShapeTool)Clone();
                if (mTopBevelCloseShape != null)
                {
                    closeShapeTool.Id = mTopBevelCloseShape.Id;
                }
                if (distinctBevelDrawingObjects.Count > 0)
                {
                    IsTopBevelDirty = false;
                    mTopBevelCloseShape = Method10(BevelCuttingType.Top, distinctBevelDrawingObjects, closeShapeTool);
                    if (ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
                    {
                        this.UpdateParameterAsPerSide(mTopBevelCloseShape.CloseShapeParam.DrawingObjects);
                    }
                }
                Smethod12(mTopBevelCloseShape);
                if (distinctBevelDrawingObjects.Count == 0)
                {
                    IsTopBevelDirty = false;
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    mTopBevelCloseShape = null;
                }
            }
            return mTopBevelCloseShape;
        }

        public void SetTopBevelCloseShape()
        {
            string text = string.Empty;
            if (mTopBevelCloseShape != null)
            {
                text = mTopBevelCloseShape.Id;
            }
            mTopBevelCloseShape = null;
            CloseShapeTool closeShapeTool = (CloseShapeTool)Clone();
            List<IDrawObject> distinctBevelDrawingObjects = BevelShapeHelper.GetDistinctBevelDrawingObjects(CloseShapeParam.DrawingObjects, BevelCuttingType.Top);
            if (!string.IsNullOrEmpty(text))
            {
                closeShapeTool.Id = text;
            }
            if (distinctBevelDrawingObjects.Count > 0)
            {
                mTopBevelCloseShape = Method10(BevelCuttingType.Top, distinctBevelDrawingObjects, closeShapeTool);
            }
            Smethod12(mBottomBevelCloseShape);
            if (distinctBevelDrawingObjects.Count == 0)
            {
                IsTopBevelDirty = false;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                mTopBevelCloseShape = null;
            }
        }

        public void SetTopBevelCloseShape(CloseShapeTool? closeShapeTool0)
        {
            mTopBevelCloseShape = closeShapeTool0;
            IsTopBevelDirty = false;
        }

        private CloseShapeTool? Method9()
        {
            if (IsBottomBevelDirty)
            {
                List<IDrawObject> distinctBevelDrawingObjects = BevelShapeHelper.GetDistinctBevelDrawingObjects(CloseShapeParam.DrawingObjects, BevelCuttingType.Bottom);
                CloseShapeTool closeShapeTool = (CloseShapeTool)Clone();
                if (mBottomBevelCloseShape != null)
                {
                    closeShapeTool.Id = mBottomBevelCloseShape.Id;
                }
                if (distinctBevelDrawingObjects.Count > 0)
                {
                    IsBottomBevelDirty = false;
                    mBottomBevelCloseShape = Method10(BevelCuttingType.Bottom, distinctBevelDrawingObjects, closeShapeTool);
                }
                Smethod12(mBottomBevelCloseShape);
                if (distinctBevelDrawingObjects.Count == 0)
                {
                    IsBottomBevelDirty = false;
                    closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                    mBottomBevelCloseShape = null;
                }
            }
            return mBottomBevelCloseShape;
        }

        public void SetBottomBevelCloseShape()
        {
            string text = string.Empty;
            if (mBottomBevelCloseShape != null)
            {
                text = mBottomBevelCloseShape.Id;
            }
            mBottomBevelCloseShape = null;
            CloseShapeTool closeShapeTool = (CloseShapeTool)Clone();
            List<IDrawObject> distinctBevelDrawingObjects = BevelShapeHelper.GetDistinctBevelDrawingObjects(CloseShapeParam.DrawingObjects, BevelCuttingType.Bottom);
            if (!string.IsNullOrEmpty(text))
            {
                closeShapeTool.Id = text;
            }
            if (distinctBevelDrawingObjects.Count > 0)
            {
                mBottomBevelCloseShape = Method10(BevelCuttingType.Bottom, distinctBevelDrawingObjects, closeShapeTool);
            }
            Smethod12(mBottomBevelCloseShape);
            if (distinctBevelDrawingObjects.Count == 0)
            {
                IsBottomBevelDirty = false;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                mBottomBevelCloseShape = null;
            }
        }

        public void SetBottomBevelCloseShape(CloseShapeTool? closeShapeTool0)
        {
            mBottomBevelCloseShape = closeShapeTool0;
            IsBottomBevelDirty = false;
        }

        private CloseShapeTool Method10(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0)
        {
            foreach (IDrawObject item in list_0)
            {
                if (item.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
                {
                    item.OperationMode = new OperationInfo(CommonEnums.EOperationMode.Cutting);
                }
            }
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(this)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(this, bevelCuttingType_0);
            }
            bool flag3;
            bool flag2 = !(flag3 = !flag);
            if (!flag3)
            {
                flag3 = BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnParameters(this, bevelCuttingType_0);
            }
            if (flag3)
            {
                flag = false;
                CommonEnums.EArc3PDirection eArc3PDirection_ = (!IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                list_0 = ShapeHelper.ArrangeShapesInContinuousOrderExtended(list_0, eArc3PDirection_, bool0: true);
                ShapeHelper.ConvertCurveToArc(list_0, bool0: true);
            }
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_0);
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(bevelCuttingType_0, closeShapeTool_0, flag, bool1: true);
            if (flag2)
            {
                OneBlastingHelper.Smethod_0(this, closeShapeTool_0, bevelCuttingType_0);
            }
            return closeShapeTool_0;
        }

        private static void Smethod12(CloseShapeTool? closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            try
            {
                if (list.Count == 1 && list[0].ObjectType == CommonEnums.EShape.Circle)
                {
                    return;
                }
                List<IDrawObject> generated = list.FindAll(shape => shape.ShapeParam.IsGeneratedObject());
                if (generated.Count == 0)
                {
                    return;
                }
                List<string> list_0 = [];
                if (list.Count == 2 && generated.Count == 1)
                {
                    list_0.Add(generated[0].Id);
                }
                else
                {
                    list = ShapeHelper.ConvertShapesToLinesAndCurves(list, bool0: true);
                    ShapeHelper.ArrangeShapesInStartEndFormat(ref list);
                    for (int num = 0; num < list.Count; num++)
                    {
                        IDrawObject drawObject = list[num];
                        IDrawObject? idrawObject_ = ShapeHelper.GetPreviousNonLoopShape(drawObject, list, bool_0: false);
                        IDrawObject? idrawObject_2 = ShapeHelper.GetNextNonLoopShape(drawObject, list, bool_0: false);
                        if (drawObject.ShapeParam.IsGeneratedObject() && (!ShapeHelper.IsObjectsConnected(drawObject, idrawObject_2) || !ShapeHelper.IsObjectsConnected(drawObject, idrawObject_)))
                        {
                            list_0.Add(drawObject.Id);
                        }
                    }
                }
                if (!list_0.IsNullOrEmpty())
                {
                    _ = closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAll(drawObject2 => list_0.Contains(drawObject2.Id));
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        [OnDeserialized]
        private void ResetDerivedGeometry(StreamingContext streamingContext_0)
        {
            mEdges = [];
            mLinesCurvesLightList = [];
            mLinesCurvesList = [];
            mPolylinePoints = [];
            PolylinePointsAll = [];
            Children ??= [];
            mBoundingBox = RectangleF.Null;
            mArea = double.PositiveInfinity;
            mCenter = UnitPoint.Null;
            _geomSyncLock = new object();
        }

        public override EntityObject? GetNetDXFEntity()
        {
            UnitPoint[] points = GetExportPoints();
            return points.Length < 2
                ? null
                : (EntityObject)new Polyline2D(points.Select(DxfGeometry.ToVector), isClosed: true)
                {
                    Color = new netDxf.AciColor(OperationMode.ToColorCode())
                };
        }

        private UnitPoint[] GetExportPoints()
        {
            UnitPoint[] points = GetPolylinePoints(isAllPoints: false) ?? [];
            return points.Length > 1 && points[0].IsConnected(points[^1]) ? points[..^1] : points;
        }

        public override IDrawObject? ReverseOffset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            if (!Method13(offsetBy, isInsideOffset, bool_1: false, closeShape, bool_2: true))
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShape);
                if (cAMShapeTool == null)
                {
                    return null;
                }
            }
            return closeShape;
        }

        public override IDrawObject? ReverseOffset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool handleLoops)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            if (!Method13(offsetBy, isInsideOffset, handleLoops, closeShape, bool_2: false))
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShape);
                if (cAMShapeTool == null)
                {
                    return null;
                }
            }
            return closeShape;
        }

        private static bool Method13(double double_0, bool bool_0, bool bool_1, CloseShapeTool closeShapeTool_0, bool bool_2)
        {
            try
            {
                OffsetShape offsetShape = new()
                {
                    OffsetBy = double_0,
                    OffsetInside = bool_0,
                    CanResolveLoop = bool_2
                };
                OffsetShape offsetShape_ = offsetShape;
                CloseShapeTool? closeShapeTool_1 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
                ShapeHelper.ReverseOffsetCloseShape(ref closeShapeTool_1, offsetShape_, bool_1);
                if (closeShapeTool_1 != null)
                {
                    List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                    IBevel? bevel = null;
                    bool flag = false;
                    IDrawObject? drawObject = drawingObjects.FirstOrDefault(idrawObject_0 => idrawObject_0.ShapeParam.Bevel != null);
                    if (drawObject?.ShapeParam.Bevel is { } foundBevel)
                    {
                        bevel = foundBevel;
                        if (foundBevel.AppliedOn is 1 or 2)
                        {
                            flag = true;
                        }
                    }
                    for (int num = 0; num < drawingObjects.Count; num++)
                    {
                        IDrawObject drawObject2 = drawingObjects[num];
                        if ((drawObject2.ShapeParam.IsGenerated || drawObject2.ShapeParam.Bevel == null) && flag)
                        {
                            drawObject2.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                        }
                        if (drawObject2.ObjectType == CommonEnums.EShape.Curve)
                        {
                            ArcTool arcTool = ArcHelper.ConvertCurveToArc((CurveTool)drawObject2);
                            ShapeHelper.AssignExistingObjectId(drawObject2, arcTool);
                            drawingObjects[num] = arcTool;
                        }
                    }
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                    closeShapeTool_0.InvalidateContourRegion();
                    closeShapeTool_0.ForceUpdate();
                    return true;
                }
            }
            catch (Exception exception_) when (ErrorPolicy.IsRecoverable(exception_))
            {
                ExceptionHelper.LogError(exception_);
            }
            return false;
        }

        public void SetParentCloseShape(CloseShapeTool? closeShapeTool0)
        {
            if (closeShapeTool0 != null)
            {
                mlstParentObjects.Add(closeShapeTool0);
            }
        }

        public List<IDrawObject> GetCloseShapeDrawingObjectsToRender()
        {
            List<IDrawObject>? list = null;
            LeadPoint? leadPoint = LeadPoint;
            if (leadPoint?.DrawObjects is { Count: > 0 })
            {
                if (leadPoint is LastCutCloseShapeLeadPoint)
                {
                    if (leadPoint is LastCutCloseShapeLeadPoint { LastCutEdgeLeadPoints: not null } lastCutCloseShapeLeadPoint)
                    {
                        list = lastCutCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
                    }
                    if (list == null || list.Count == 0)
                    {
                        list = leadPoint.DrawObjects;
                    }
                }
                else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    List<LeadPoint> list2 = CamCanvas.CurrentInstance is { } currentCanvas
                        ? [.. currentCanvas.ToolPath.Where(leadPoint_0 => leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint && leadPoint_0.RequireOriginalDrawObject().Id == Id)]
                        : [];
                    if (!list2.IsNullOrEmpty() && list2.Count > 1)
                    {
                        list = [];
                        foreach (LeadPoint item in list2)
                        {
                            if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint { CutEdgeNotCutEdgeLeadPoints: not null } cutEdgeNotCutEdgeCloseShapeLeadPoint)
                            {
                                List<IDrawObject>? list3 = cutEdgeNotCutEdgeCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
                                if (list3 == null || list3.Count == 0)
                                {
                                    list3 = leadPoint.DrawObjects;
                                }
                                if (!list3.IsNullOrEmpty())
                                {
                                    list.AddRange(list3);
                                }
                            }
                        }
                        List<IDrawObject> list4 = [];
                        using (List<IDrawObject>.Enumerator enumerator2 = CloseShapeParam.DrawingObjects.GetEnumerator())
                        {
                            while (enumerator2.MoveNext())
                            {
                                Func<IDrawObject, bool>? func = null;
                                IDrawObject idrawObject_0 = enumerator2.Current;
                                List<IDrawObject> source = list;
                                func = drawObject2 => drawObject2.Id == idrawObject_0.Id;
                                IDrawObject? drawObject = source.FirstOrDefault(func);
                                if (drawObject != null)
                                {
                                    list4.Add(drawObject);
                                }
                            }
                        }
                        list = list4;
                    }
                    else
                    {
                        if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint { CutEdgeNotCutEdgeLeadPoints: not null } cutEdgeNotCutEdgeCloseShapeLeadPoint2)
                        {
                            list = cutEdgeNotCutEdgeCloseShapeLeadPoint2.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
                        }
                        if (list == null || list.Count == 0)
                        {
                            list = leadPoint.DrawObjects;
                        }
                    }
                }
                else if (leadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_)
                {
                    List<List<IDrawObject>>? list5 = MicroJointHelper.Smethod_9(microJointCloseShapeLeadPoint_, this, bool_0: true);
                    if (list5 != null && list5.Count > 0)
                    {
                        List<IDrawObject> list_0 = [];
                        list5.ForEach(list_0.AddRange);
                        list = list_0;
                    }
                }
                else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                {
                    List<AutoOrderedCommonCutLeadPoint> autoOrderedCommonCutLeadPoints = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints;
                    if (autoOrderedCommonCutLeadPoints.Count > 0)
                    {
                        _ = LoopHelper.GetLoops(this);
                        List<IDrawObject> list6 = [.. CloseShapeParam.DrawingObjects];
                        list = list6;
                    }
                }
                else
                {
                    list = leadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
                }
            }
            else
            {
                list = CloseShapeParam.DrawingObjects;
            }
            return list ?? [];
        }

        private static List<IShapeParameter> Smethod13(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IShapeParameter> list = [];
            List<IDrawObject> list2 = [.. ienumerable_0.OrderByDescending(idrawObject_0 => idrawObject_0.Maximum().YWhole - idrawObject_0.Minimum().YWhole)];
            for (int num = 0; num < list2.Count; num++)
            {
                IDrawObject drawObject = list2[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Spline:
                        {
                            UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> unitPoints = (!polylinePoints2[0].IsConnected(polylinePoints2[^1])) ? [.. polylinePoints2.Distinct()] : [.. polylinePoints2.Take(polylinePoints2.Length - 1).Distinct()];
                            IEnumerable<LineParameter> lines2 = LineParameter.GetLines(unitPoints);
                            list.AddRange(lines2.Cast<IShapeParameter>());
                            break;
                        }
                    case CommonEnums.EShape.Line:
                    case CommonEnums.EShape.Circle:
                    case CommonEnums.EShape.Curve:
                        list.Add(drawObject.ShapeParam);
                        break;
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            list.Add(arcParameter.GetCurveParameter());
                            break;
                        }
                    case CommonEnums.EShape.Rectangle or CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or
                        CommonEnums.EShape.Text or CommonEnums.EShape.ClosedShape or
                        CommonEnums.EShape.LeadInLeadOut or CommonEnums.EShape.CAMShape or
                        CommonEnums.EShape.CuttingTool or CommonEnums.EShape.Arc2 or CommonEnums.EShape.Arc3 or
                        CommonEnums.EShape.BezierCurve or CommonEnums.EShape.PolyBezierCurve or
                        CommonEnums.EShape.Remnant or CommonEnums.EShape.Dimension or CommonEnums.EShape.Insert or
                        CommonEnums.EShape.MText or CommonEnums.EShape.RectangleUsingHeightWidth or
                        CommonEnums.EShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.EShape.LineUsingInputDialog or CommonEnums.EShape.CircleUsingInputDialog or
                        CommonEnums.EShape.PolygonUsingInputDialog or CommonEnums.EShape.EllipseUsingInputDialog or
                        CommonEnums.EShape.ErrorTool or CommonEnums.EShape.Point or CommonEnums.EShape.Oval or
                        CommonEnums.EShape.RadiusSlot or CommonEnums.EShape.CommonCutGuide or
                        CommonEnums.EShape.CommonCutLeadGuide or CommonEnums.EShape.CommonCutLeadDirectionGuide or
                        CommonEnums.EShape.JoinTool or CommonEnums.EShape.Square or
                        CommonEnums.EShape.EquilateralTriangle or CommonEnums.EShape.Triangle or
                        CommonEnums.EShape.IrregularShape or CommonEnums.EShape.Image or
                        CommonEnums.EShape.TextMark:
                    default:
                        {
                            UnitPoint[] polylinePoints3 = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list4;
                            if (polylinePoints3[0].IsConnected(polylinePoints3[^1]))
                            {
                                list4 = [.. polylinePoints3.Take(polylinePoints3.Length - 1).Distinct()];
                                list4.Add(polylinePoints3[0]);
                            }
                            else
                            {
                                list4 = [.. polylinePoints3.Distinct()];
                            }
                            IEnumerable<LineParameter> lines3 = LineParameter.GetLines(list4);
                            list.AddRange(lines3.Cast<IShapeParameter>());
                            break;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list3;
                            if (polylinePoints[0].IsConnected(polylinePoints[^1]))
                            {
                                list3 = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                list3.Add(polylinePoints[0]);
                            }
                            else
                            {
                                list3 = [.. polylinePoints.Distinct()];
                                list3.Add(polylinePoints[0]);
                            }
                            IEnumerable<LineParameter> lines = LineParameter.GetLines(list3);
                            list.AddRange(lines.Cast<IShapeParameter>());
                            break;
                        }
                }
            }
            return list;
        }
    }
}
