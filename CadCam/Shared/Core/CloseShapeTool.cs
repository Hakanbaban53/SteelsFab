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
                    mLineCurvesParameters.AddRange(ToShapeParameters(CloseShapeParam.DrawingObjects));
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

        public CloseShapeTool? TopBevelCloseShape => GetTopBevelContour();

        public CloseShapeTool? BottomBevelCloseShape => GetBottomBevelContour();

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

        public List<IShapeParameter> LineCurves
        {
            get
            {
                if (mLinesCurvesList.Count == 0)
                {
                    mLinesCurvesList.AddRange(ToLineCurveCopies(CloseShapeParam.DrawingObjects));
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
                    mLinesCurvesLightList.AddRange(ToLightParameters(CloseShapeParam.DrawingObjects));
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
                    mEdges.AddRange(CreateEdges(GetPolylinePoints(isAllPoints: false)));
                }
                return !_geometryOffset.IsZero
                    ? [.. mEdges.Select(edge => new Edge
                    {
                        StartPoint = new UnitPoint(edge.StartPoint.XWhole + _geometryOffset.XWhole, edge.StartPoint.YWhole + _geometryOffset.YWhole),
                        EndPoint = new UnitPoint(edge.EndPoint.XWhole + _geometryOffset.XWhole, edge.EndPoint.YWhole + _geometryOffset.YWhole)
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

        private CloseShapeTool(CloseShapeParameter closeShapeParameter)
        {
            ShapeParam = closeShapeParameter;
        }

        public static CloseShapeTool GetClosedShape(CloseShapeParameter closeShapeParameter)
        {
            return new CloseShapeTool(closeShapeParameter);
        }

        protected override IDrawObject CloneMembers()
        {
            CloseShapeParameter closeShapeParameter = new();
            CloseShapeParam.DrawingObjects.ForEach(otherDrawObject =>
            {
                IDrawObject item = otherDrawObject.Clone();
                closeShapeParameter.DrawingObjects.Add(item);
            });
            Dictionary<int, string> originalDrawingObjectMapping = [];
            closeShapeParameter.OriginalDrawingObjectMapping = originalDrawingObjectMapping;
            for (int num = 0; num < closeShapeParameter.DrawingObjects.Count; num++)
            {
                IDrawObject drawObject = closeShapeParameter.DrawingObjects[num];
                if (!originalDrawingObjectMapping.ContainsKey(num))
                {
                    originalDrawingObjectMapping.Add(num, drawObject.Id);
                }
            }
            CloseShapeTool closeShapeTool = new(closeShapeParameter)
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
            return ScreenUtils.GetPointsEnvelope(PolylinePoints);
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
                List<UnitPoint> unitPoints = [.. CloseShapeParam.DrawingObjects[i].GetPolylinePoints(isAllPoints)];
                if (i == 0)
                {
                    list.AddRange(unitPoints);
                    continue;
                }
                bool flag = false;
                if (IsSameWholeNumberPoint(list[^1], unitPoints[0]))
                {
                    flag = true;
                }
                else if (IsSameWholeNumberPoint(list[^1], unitPoints[^1]))
                {
                    unitPoints.Reverse();
                    flag = true;
                }
                else if (IsSameWholeNumberPoint(list[0], unitPoints[0]))
                {
                    list.Reverse();
                    flag = true;
                }
                else if (IsSameWholeNumberPoint(list[0], unitPoints[^1]))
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

        public override UnitPoint[]? GetPolyLinePointsForDirection()
        {
            List<UnitPoint> list = [];
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                List<UnitPoint> unitPoints = [.. CloseShapeParam.DrawingObjects[i].GetPolyLinePointsForDirection() ?? []];
                if (i == 0)
                {
                    list.AddRange(unitPoints);
                    continue;
                }
                bool flag = false;
                if (IsSameWholeNumberPoint(list[^1], unitPoints[0]))
                {
                    flag = true;
                }
                else if (IsSameWholeNumberPoint(list[^1], unitPoints[^1]))
                {
                    unitPoints.Reverse();
                    flag = true;
                }
                else if (IsSameWholeNumberPoint(list[0], unitPoints[0]))
                {
                    list.Reverse();
                    flag = true;
                }
                else if (IsSameWholeNumberPoint(list[0], unitPoints[^1]))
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

        private static bool IsSameWholeNumberPoint(UnitPoint firstUnitPoint, UnitPoint secondUnitPoint)
        {
            return Convert.ToInt32(firstUnitPoint.X) == Convert.ToInt32(secondUnitPoint.X) && Convert.ToInt32(firstUnitPoint.Y) == Convert.ToInt32(secondUnitPoint.Y);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            CloseShapeParam.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.RotateShape(degree, referencePoint);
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
            double y = 0.0;
            UnitPoint[] polylinePoints = GetPolylinePoints(isAllPoints: false);
            int segmentCount = polylinePoints.Length - 1;
            if (segmentCount <= 0)
            {
                return UnitPoint.Empty;
            }

            for (int i = 0; i < segmentCount; i++)
            {
                num += polylinePoints[i].X;
                y += polylinePoints[i].Y;
            }
            return new UnitPoint(num / segmentCount, y / segmentCount);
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
            CloseShapeParam.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.GetGCodeEntity(sr, hasBevelLead);
            });
        }

        public bool IsPointOnOrInside(UnitPoint unitPoint, bool isAllPoints, double pointTolerance = 0.0001)
        {
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = CloseShapeParam.DrawingObjects[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint, pointTolerance, curveTool.CurveParam.Direction))
                            {
                                return true;
                            }
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint, pointTolerance))
                            {
                                return true;
                            }
                            continue;
                        }
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        {
                            CircleTool circleTool = circle;
                            if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, pointTolerance))
                            {
                                return true;
                            }
                            continue;
                        }
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = arc;
                            if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle, arcTool.ArcParam.EndAngle, unitPoint, pointTolerance))
                            {
                                return true;
                            }
                            continue;
                        }
                    default:
                        break;
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints);
                List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, skipDuplicates: true);
                if (lines.Cast<LineTool>().Any(line => LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, unitPoint, pointTolerance)))
                {
                    return true;
                }
            }
            return IsPointInside(unitPoint);
        }

        public bool IsPointOn(UnitPoint unitPoint, bool isAllPoints, double hitWidth = 0.001)
        {
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = CloseShapeParam.DrawingObjects[i];
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint, hitWidth, curveTool.CurveParam.Direction))
                            {
                                return true;
                            }
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint, hitWidth))
                            {
                                return true;
                            }
                            continue;
                        }
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        {
                            CircleTool circleTool = circle;
                            if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, hitWidth))
                            {
                                return true;
                            }
                            continue;
                        }
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = arc;
                            if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle.RoundToThreePrecision(), arcTool.ArcParam.EndAngle.RoundToThreePrecision(), unitPoint, hitWidth))
                            {
                                return true;
                            }
                            continue;
                        }
                    default:
                        break;
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints);
                List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, skipDuplicates: true);
                if (lines.Cast<LineTool>().Any(line => LineHelper.IsPointInLine(line.LineParam.StartPoint, line.LineParam.EndPoint, unitPoint, hitWidth)))
                {
                    return true;
                }
            }
            return false;
        }

        public UnitPoint GetExactPointOnShapeBorder(UnitPoint unitPoint, bool isAllPoints, ref double lineAngle, double arrangeTolerance = 0.001, bool cuttingShapesOnly = false)
        {
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = CloseShapeParam.DrawingObjects[i];
                if (cuttingShapesOnly && !drawObject.OperationMode.IsApplicableForCutting())
                {
                    continue;
                }
                switch (drawObject)
                {
                    case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                        {
                            CurveTool curveTool = curve;
                            if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint, arrangeTolerance, curveTool.CurveParam.Direction))
                            {
                                double curveAngle = LineHelper.LineAngleR(curveTool.CurveParam.CenterPoint, unitPoint, 0.0);
                                lineAngle = ConversionHelper.RadiansToDegrees(curveAngle);
                                return CircleHelper.PointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveAngle);
                            }
                            continue;
                        }
                    case { ObjectType: CommonEnums.EShape.Line }:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint, arrangeTolerance))
                            {
                                lineAngle = ConversionHelper.RadiansToDegrees(lineTool.LineParam.Angle);
                                return LineHelper.NearestPointOnLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint, isUnbounded: false);
                            }
                            continue;
                        }
                    case CircleTool circle when circle.ObjectType == CommonEnums.EShape.Circle:
                        {
                            CircleTool circleTool = circle;
                            if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint, arrangeTolerance))
                            {
                                double num = LineHelper.LineAngleR(circleTool.CircleParam.CenterPoint, unitPoint, 0.0);
                                lineAngle = ConversionHelper.RadiansToDegrees(num);
                                return CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num);
                            }
                            continue;
                        }
                    case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                        {
                            ArcTool arcTool = arc;
                            if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle.RoundToThreePrecision(), arcTool.ArcParam.EndAngle.RoundToThreePrecision(), unitPoint, arrangeTolerance))
                            {
                                double arcAngle = LineHelper.LineAngleR(arcTool.ArcParam.CenterPoint, unitPoint, 0.0);
                                lineAngle = ConversionHelper.RadiansToDegrees(arcAngle);
                                return CircleHelper.PointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcAngle);
                            }
                            continue;
                        }
                    case EllipseTool ellipse when ellipse.ObjectType == CommonEnums.EShape.Ellipse:
                        {
                            EllipseTool ellipseTool = ellipse;
                            UnitPoint[] polylinePoints = ellipseTool.GetPolylinePoints(isAllPoints);
                            for (int j = 0; j < polylinePoints.Length - 1; j++)
                            {
                                if (LineHelper.IsPointInLine(polylinePoints[j], polylinePoints[j + 1], unitPoint, arrangeTolerance))
                                {
                                    lineAngle = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint);
                                    return LineHelper.NearestPointOnLine(polylinePoints[j], polylinePoints[j + 1], unitPoint, isUnbounded: false);
                                }
                            }
                            continue;
                        }
                    default:
                        break;
                }
                UnitPoint[] otherPolylinePoints = drawObject.GetPolylinePoints(isAllPoints);
                for (int k = 0; k < otherPolylinePoints.Length - 1; k++)
                {
                    if (LineHelper.IsPointInLine(otherPolylinePoints[k], otherPolylinePoints[k + 1], unitPoint, arrangeTolerance))
                    {
                        lineAngle = LineHelper.LineAngle(otherPolylinePoints[k], otherPolylinePoints[k + 1]);
                        return LineHelper.NearestPointOnLine(otherPolylinePoints[k], otherPolylinePoints[k + 1], unitPoint, isUnbounded: false);
                    }
                }
            }
            return UnitPoint.Empty;
        }

        public bool IsPointOnOrInside(UnitPoint unitPoint)
        {
            return IsPointOnOrInside(unitPoint, isAllPoints: false);
        }

        public bool IsPointInside(UnitPoint unitPoint)
        {
            return CloseShapeParam.DrawingObjects.Count == 1 && CloseShapeParam.DrawingObjects.First() is CircleTool circleTool
                ? CircleHelper.IsPointInsideCircle(circleTool.CircleParam, unitPoint)
                : IsPointInsideContour(unitPoint);
        }

        public bool IsLeadPointValid(UnitPoint unitPoint, bool isOuterLead)
        {
            if (CloseShapeParam.DrawingObjects.Count == 1 && CloseShapeParam.DrawingObjects.First() is CircleTool circleTool)
            {
                bool flag = CircleHelper.IsPointInsideCircle(circleTool.CircleParam, unitPoint);
                return isOuterLead ? !flag : flag;
            }
            ContourRelation intersectionDetail = ClassifyPoint(unitPoint);
            return isOuterLead ? intersectionDetail == ContourRelation.Disjoint : intersectionDetail == ContourRelation.Contains;
        }

        private ContourRelation ClassifyPoint(UnitPoint unitPoint)
        {
            lock (ContourLock)
            {
                double num = 0.0005;
                double radius = CommonConstants.IntersectionTestTolerance.Round(4);
                if (radius.EqualsInPrecision(0.0, 1E-05))
                {
                    radius = num;
                }
                Avalonia.Point center = new(Math.Round(unitPoint.XWhole, 6), Math.Round(-unitPoint.YWhole, 6));
                ContourRegion region = GetContourRegion(0.000001);
                return ShapeClippingHelper.Classify(region, ShapeClippingHelper.CircleRegion(center, radius));
            }
        }

        public bool IsPointInsideExtended(UnitPoint unitPoint)
        {
            return IsPointInsideUsingRayCast(unitPoint);
        }

        public bool IsPointInsideUsingRayCast(UnitPoint unitPoint, RayCastScanType rayCastScanType = RayCastScanType.Vertical)
        {
            double tolerance = CommonConstants.LineIntersectionTolerance;
            UnitPoint p = rayCastScanType switch
            {
                RayCastScanType.Diagonal => new UnitPoint(BoundingBox.Left - 10.0, BoundingBox.Top - 10.0),
                RayCastScanType.Vertical => new UnitPoint(unitPoint.XWhole, BoundingBox.Top - 10.0),
                RayCastScanType.Horizontal => new UnitPoint(BoundingBox.Left - 10.0, unitPoint.YWhole),
                _ => new UnitPoint(0.0, 0.0),
            };
            LightLineParameter lightLineParameter = new(p, unitPoint);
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
                else if (item is LightLineParameter otherLightLineParameter)
                {
                    switch (ShapeIntersectionHelper.LineLineIntersectionExtended(otherLightLineParameter, lightLineParameter, tolerance, ref iP))
                    {
                        case 1:
                            list.Add(iP);
                            break;
                        default:
                            list.Add((otherLightLineParameter.Y1 > otherLightLineParameter.Y2) ? new UnitPoint(otherLightLineParameter.X1, otherLightLineParameter.Y1) : new UnitPoint(otherLightLineParameter.X2, otherLightLineParameter.Y2));
                            break;
                        case 0:
                            break;
                    }
                }
            }
            return list.Distinct(new UnitPointComparer(0.0001)).Count() % 2 != 0;
        }

        public bool IsPointInsideContour(UnitPoint unitPoint)
        {
            lock (ContourLock)
            {
                if (!CurrentLocation.Contains(new PointF(unitPoint.XWhole, unitPoint.YWhole)))
                {
                    return false;
                }
                Avalonia.Point point = new(Math.Round(unitPoint.XWhole, 6), Math.Round(-unitPoint.YWhole, 6));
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

        public bool IsIntersectWithAndSetParent(CloseShapeTool closeShape, CAMShapeToolOptions? camshapeToolOptions = null)
        {
            ArgumentNullException.ThrowIfNull(closeShape);
            switch (CompareContour(closeShape))
            {
                case ContourRelation.Overlaps:
                    if (ShareFirstParent(this, closeShape))
                    {
                        closeShape.mlstParentObjects.Add(this);
                        if (camshapeToolOptions != null)
                        {
                            camshapeToolOptions.IsSelfIntersectionFound = true;
                        }
                    }
                    return true;
                case ContourRelation.Contains:
                    closeShape.mlstParentObjects.Add(this);
                    return false;
                case ContourRelation.Disjoint:
                case ContourRelation.Within:
                default:
                    return false;
            }
        }

        private static bool ShareFirstParent(CloseShapeTool firstCloseShape, CloseShapeTool secondCloseShape)
        {
            IDrawObject? drawObject = null;
            IDrawObject? objB = null;
            if (!firstCloseShape.mlstParentObjects.IsNullOrEmpty())
            {
                drawObject = firstCloseShape.mlstParentObjects.First();
            }
            if (!secondCloseShape.mlstParentObjects.IsNullOrEmpty())
            {
                objB = secondCloseShape.mlstParentObjects.First();
            }
            return drawObject != null && ReferenceEquals(drawObject, objB);
        }

        public bool IsIntersectWith(CloseShapeTool closeShape)
        {
            UnitPoint unitPoint = default;
            UnitPoint otherUnitPoint = default;
            bool flag = false;
            bool isInside = false;
            PolyLineTool polyLine = GetPolyLine();
            UnitPoint[] points = polyLine.ShapeParam.Points;
            ArgumentNullException.ThrowIfNull(closeShape);
            PolyLineTool otherPolyLine = closeShape.GetPolyLine();
            UnitPoint[] otherPoints = otherPolyLine.ShapeParam.Points;
            int num = 0;
            while (true)
            {
                if (num < otherPoints.Length)
                {
                    UnitPoint thirdUnitPoint = otherPoints[num];
                    double angleSum = 0.0;
                    for (int i = 0; i < points.Length; i++)
                    {
                        unitPoint.X = points[i].X - thirdUnitPoint.X;
                        unitPoint.Y = points[i].Y - thirdUnitPoint.Y;
                        otherUnitPoint.X = points[(i + 1) % points.Length].X - thirdUnitPoint.X;
                        otherUnitPoint.Y = points[(i + 1) % points.Length].Y - thirdUnitPoint.Y;
                        angleSum += HitUtil.Angle2D(unitPoint.X, unitPoint.Y, otherUnitPoint.X, otherUnitPoint.Y);
                    }
                    if (Math.Abs(angleSum) < Math.PI)
                    {
                        isInside = true;
                        if (flag)
                        {
                            return true;
                        }
                    }
                    else
                    {
                        flag = true;
                        if (isInside)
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

        /// <summary>The area inside the points; <paramref name="anticlockwise"/> tells which way they run.</summary>
        internal static double PolygonArea(IReadOnlyList<UnitPoint> points, out bool anticlockwise)
        {
            double twice = 0.0;
            for (int i = 0; i < points.Count; i++)
            {
                UnitPoint next = points[(i + 1) % points.Count];
                twice += (points[i].X * next.Y) - (points[i].Y * next.X);
            }
            anticlockwise = twice >= 0.0;
            return Math.Abs(twice / 2.0);
        }

        public override double Area()
        {
            return CloseShapeParam.DrawingObjects.Count != 1 ? PolygonArea(PolylinePoints, out mIsCogAreaPositive) : CloseShapeParam.DrawingObjects[0].Area();
        }

        public override UnitPoint Minimum()
        {
            return CloseShapeParam.DrawingObjects.Min(drawObject => drawObject.Minimum());
        }

        public override UnitPoint Maximum()
        {
            return CloseShapeParam.DrawingObjects.Max(drawObject => drawObject.Maximum());
        }

        public double GetNetArea()
        {
            return CloseShapeParam.DrawingObjects.Count != 1 ? OutlineNetArea() : CloseShapeParam.DrawingObjects[0].Area();
        }

        private double OutlineNetArea()
        {
            List<IDrawObject> drawingObjects = CloseShapeParam.DrawingObjects;
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(drawingObjects);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            List<UnitPoint> list = [.. ShapeHelper.GetShapePoints(shapesToLinesAndCurves)];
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

        internal static UnitPoint PolygonCenterOfGravity(IReadOnlyList<UnitPoint> points, double area, bool anticlockwise)
        {
            double x = 0.0;
            double y = 0.0;
            for (int i = 0; i < points.Count; i++)
            {
                UnitPoint next = points[(i + 1) % points.Count];
                double cross = (points[i].X * next.Y) - (next.X * points[i].Y);
                x += (points[i].X + next.X) * cross;
                y += (points[i].Y + next.Y) * cross;
            }
            double scale = 1.0 / ((anticlockwise ? area : -area) * 6.0);
            return new UnitPoint(x * scale, y * scale);
        }

        public override UnitPoint CenterOfGravity()
        {
            return CloseShapeParam.DrawingObjects.Count != 1 ? PolygonCenterOfGravity(PolylinePoints, BoundingArea, mIsCogAreaPositive) : CloseShapeParam.DrawingObjects[0].CenterOfGravity();
        }

        public static CloseShapeTool CreateCloseShapeFromDrawObject(IDrawObject drawObject)
        {
            ArgumentNullException.ThrowIfNull(drawObject);
            CloseShapeParameter closeShapeParameter = new();
            closeShapeParameter.DrawingObjects.Add(drawObject);
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.EShape.ClosedShape, closeShapeParameter);
            closeShapeTool.OperationMode = drawObject.OperationMode;
            return closeShapeTool;
        }

        public static CloseShapeTool? CreateCloseShapeFromShapes(List<IDrawObject>? drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count == 0)
            {
                return null;
            }
            CloseShapeParameter closeShapeParameter = new();
            drawObjects.ForEach(otherDrawObject =>
            {
                IDrawObject drawObject = otherDrawObject.Clone();
                drawObject.Id = otherDrawObject.Id;
                closeShapeParameter.DrawingObjects.Add(drawObject);
            });
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.EShape.ClosedShape, closeShapeParameter);
            closeShapeTool.OperationMode = drawObjects[0].OperationMode;
            closeShapeTool.MarkingGroupId = drawObjects[0].MarkingGroupId;
            return closeShapeTool;
        }

        public static CloseShapeTool? CreateCloseShapeFromShapes(bool isSilent, List<IDrawObject> drawObjects)
        {
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count == 0)
            {
                return null;
            }
            CloseShapeParameter closeShapeParameter = new();
            if (isSilent)
            {
                drawObjects.ForEach(otherDrawObject =>
                {
                    IDrawObject drawObject = otherDrawObject.Clone();
                    drawObject.Id = otherDrawObject.Id;
                    closeShapeParameter.DrawingObjects.Add(drawObject);
                });
            }
            else
            {
                closeShapeParameter.DrawingObjects.AddRange([.. drawObjects]);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.EShape.ClosedShape, closeShapeParameter);
            closeShapeTool.OperationMode = drawObjects[0].OperationMode;
            return closeShapeTool;
        }

        public static CloseShapeTool? CreateCloseShapeFromShapes(List<IDrawObject> drawObjects, bool isSilent)
        {
            if (!isSilent)
            {
                return CreateCloseShapeFromShapes(drawObjects);
            }
            ArgumentNullException.ThrowIfNull(drawObjects);
            if (drawObjects.Count == 0)
            {
                return null;
            }
            CloseShapeParameter closeShapeParameter = new();
            List<IDrawObject> collection = drawObjects.CloneWithSameId();
            closeShapeParameter.DrawingObjects.AddRange(collection);
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.EShape.ClosedShape, closeShapeParameter);
            closeShapeTool.OperationMode = drawObjects[0].OperationMode;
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

        public static List<CloseShapeTool> GetClosedShapes(List<IDrawObject> drawObjects)
        {
            Configuration configuration = Configuration.GetConfiguration();
            return GetClosedShape(drawObjects, configuration.ToleranceValue, keepOpenShapes: false, keepOriginals: false);
        }

        public static List<CloseShapeTool> GetClosedShapes(List<IDrawObject> drawObjects, double tolerance, ref List<IShapeParameter> shapeParameters)
        {
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Marking)];
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)];
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.ObjectType != CommonEnums.EShape.Dimension)];
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.ObjectType != CommonEnums.EShape.Insert)];
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.ObjectType != CommonEnums.EShape.MText)];
            List<CloseShapeTool> closeShapes = [];
            List<IDrawObject> list = [.. drawObjects];
            for (int num = 0; num < drawObjects.Count; num++)
            {
                IDrawObject drawObject = drawObjects[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Arc3:
                        {
                            Arc3Parameter arc3Parameter = (Arc3Parameter)drawObject.ShapeParam;
                            drawObjects[num] = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, arc3Parameter.GetCurveParameter());
                            drawObjects[num].ShapeParam.OriginalDrawing = list[num];
                            break;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            CurveParameter shapeParam = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.Direction);
                            drawObjects[num] = ShapeFactory.CreateShape(CommonEnums.EShape.Curve, shapeParam);
                            drawObjects[num].ShapeParam.OriginalDrawing = list[num];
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
            List<PointOfShape> pointOfShapes = [];
            drawObjects.ForEach(secondDrawObject =>
            {
                if (secondDrawObject.IsCloseShape)
                {
                    closeShapes.Add(CreateCloseShapeFromDrawObject(secondDrawObject));
                }
                else if (secondDrawObject.ObjectType != CommonEnums.EShape.Line || PointHelper.Distance(secondDrawObject.ShapeParam.Points[0], secondDrawObject.ShapeParam.Points[1]) != 0.0)
                {
                    AddEndPoints(pointOfShapes, secondDrawObject);
                }
            });
            IDrawObject? otherDrawObject = null;
            UnitPoint unitPoint = UnitPoint.Empty;
            CommonEnums.EShapePoints eShapePoints = CommonEnums.EShapePoints.Start;
            CloseShapeTool? closeShapeTool = null;
            while (pointOfShapes.Count > 0)
            {
                if (otherDrawObject == null)
                {
                    otherDrawObject = pointOfShapes[0].DrawObject;
                    unitPoint = pointOfShapes[0].PointOfObject;
                    eShapePoints = pointOfShapes[0].WhichPoint;
                    pointOfShapes.RemoveAt(0);
                    CloseShapeTool newCloseShapeTool = CreateCloseShapeFromDrawObject(otherDrawObject);
                    closeShapeTool = newCloseShapeTool;
                    closeShapes.Add(newCloseShapeTool);
                }
                CloseShapeTool activeCloseShapeTool = closeShapeTool ?? throw new InvalidOperationException("The current close shape must be initialized before adding connected objects.");
                int vertexIndex = pointOfShapes.FindIndex(otherPointOfShape => otherPointOfShape.PointOfObject.IsConnected(unitPoint));
                if (vertexIndex == -1)
                {
                    List<ShapeHelper.VertexConnection2> points = [];
                    for (int index = 0; index < pointOfShapes.Count; index++)
                    {
                        PointOfShape pointOfShape = pointOfShapes[index];
                        double distance = double.NaN;
                        if (pointOfShape.PointOfObject.IsConnected(unitPoint, tolerance, ref distance))
                        {
                            points.Add(new ShapeHelper.VertexConnection2
                            {
                                Index = index,
                                Distance = distance
                            });
                        }
                    }
                    ShapeHelper.VertexConnection2? vertexConnection = points.FirstOrDefault(otherVertexConnection => otherVertexConnection.Distance == points.Min(secondVertexConnection => secondVertexConnection.Distance));
                    if (vertexConnection != null)
                    {
                        vertexIndex = vertexConnection.Index;
                    }
                }
                if (vertexIndex != -1)
                {
                    IDrawObject thirdDrawObject = pointOfShapes[vertexIndex].DrawObject;
                    if (eShapePoints == pointOfShapes[vertexIndex].WhichPoint)
                    {
                        thirdDrawObject.ShapeParam.ChangeParameterOrder();
                    }
                    pointOfShapes.RemoveAt(vertexIndex);
                    if (pointOfShapes.Count == 0)
                    {
                        break;
                    }
                    int connectedIndex = pointOfShapes.FindIndex(secondPointOfShape => secondPointOfShape.DrawObject == thirdDrawObject);
                    if (connectedIndex < 0)
                    {
                        otherDrawObject = null;
                        continue;
                    }
                    activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, thirdDrawObject);
                    PointOfShape thirdPointOfShape = pointOfShapes[connectedIndex];
                    otherDrawObject = thirdPointOfShape.DrawObject;
                    unitPoint = thirdPointOfShape.PointOfObject;
                    _ = pointOfShapes.Remove(thirdPointOfShape);
                }
                else
                {
                    ArgumentNullException.ThrowIfNull(shapeParameters);
                    if (!shapeParameters.Contains(otherDrawObject.ShapeParam))
                    {
                        shapeParameters.Add(otherDrawObject.ShapeParam);
                    }
                    otherDrawObject = pointOfShapes[0].DrawObject;
                    unitPoint = pointOfShapes[0].PointOfObject;
                    eShapePoints = pointOfShapes[0].WhichPoint;
                    pointOfShapes.RemoveAt(0);
                    if (pointOfShapes.Count == 0)
                    {
                        break;
                    }
                }
            }
            List<IShapeParameter> secondShapeParameters = [];
            int containerIndex = closeShapes.FindIndex(closeShape =>
            {
                List<PointOfShape> otherPointOfShapes = [];
                closeShape.CloseShapeParam.DrawingObjects.ForEach(secondDrawObject =>
                {
                    if (!secondDrawObject.IsCloseShape)
                    {
                        AddEndPoints(otherPointOfShapes, secondDrawObject);
                    }
                });
                return (closeShape.CloseShapeParam.DrawingObjects.Count != 1 || !closeShape.CloseShapeParam.DrawingObjects[0].IsCloseShape) && HitUtil.IsShapeSelfIntersectsForAllExtended(closeShape.GetLineCurvesLightWeightWithoutOrder(), ref secondShapeParameters, tolerance);
            });
            if (containerIndex >= 0)
            {
                shapeParameters = secondShapeParameters;
                return [];
            }
            foreach (CloseShapeTool item in closeShapes)
            {
                for (int edgeIndex = 0; edgeIndex < item.CloseShapeParam.DrawingObjects.Count; edgeIndex++)
                {
                    IDrawObject fourthDrawObject = item.CloseShapeParam.DrawingObjects[edgeIndex];
                    if (fourthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)fourthDrawObject.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.EArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        item.CloseShapeParam.DrawingObjects[edgeIndex] = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                    }
                }
            }
            return closeShapes;
        }

        public static List<CloseShapeTool> GetClosedShapes(List<IDrawObject> drawObjects, double toleranceValue)
        {
            return GetClosedShape(drawObjects, toleranceValue, keepOpenShapes: false, keepOriginals: false);
        }

        public static List<CloseShapeTool> GetClosedShape(List<IDrawObject> drawObjects, double toleranceValue, bool keepOpenShapes, bool keepOriginals)
        {
            double num = 0.1 * CommonConstants.MMScan;
            if (toleranceValue <= num)
            {
                toleranceValue = num;
            }
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            drawObjects = [.. drawObjects];
            for (int objectIndex = drawObjects.Count - 1; objectIndex >= 0; objectIndex--)
            {
                IDrawObject drawObject = drawObjects[objectIndex];
                if ((!keepOpenShapes && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.Marking) || (!keepOriginals && drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape))
                {
                    drawObjects.RemoveAt(objectIndex);
                }
                else
                {
                    switch (drawObject)
                    {
                        case Arc3Tool otherArc when otherArc.ObjectType == CommonEnums.EShape.Arc3:
                            {
                                Arc3Tool arc3Tool = otherArc;
                                drawObjects[objectIndex] = CurveTool.GetCurve(arc3Tool.Arc3Param.GetCurveParameter());
                                break;
                            }
                        case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                            drawObjects[objectIndex] = ArcHelper.ConvertArcToCurve(arc);
                            break;
                        case PointTool point when point.ObjectType == CommonEnums.EShape.Point:
                            drawObjects[objectIndex] = point.GetIDrawForCAM();
                            break;
                        case { ObjectType: CommonEnums.EShape.Dimension }:
                        case { ObjectType: CommonEnums.EShape.Insert }:
                        case { ObjectType: CommonEnums.EShape.MText }:
                            drawObjects.RemoveAt(objectIndex);
                            break;
                        default:
                            break;
                    }
                }
            }
            Dictionary<int, PointOfShape> lookup = [];
            List<CloseShapeTool> closeShapes = [];
            List<PointOfShape> points = [];
            int pointId = 0;
            foreach (IDrawObject otherDrawObject in drawObjects)
            {
                if (otherDrawObject.IsCloseShape)
                {
                    closeShapes.Add(CreateCloseShapeFromDrawObject(otherDrawObject));
                }
                else if (otherDrawObject.ObjectType != CommonEnums.EShape.Line || PointHelper.Distance(otherDrawObject.ShapeParam.Points[0], otherDrawObject.ShapeParam.Points[1]) != 0.0)
                {
                    PointOfShape[] array = CreateLinkedEndPoints(otherDrawObject.Clone(), ++pointId, ++pointId);
                    PointOfShape pointOfShape = array[0];
                    points.Add(pointOfShape);
                    lookup.Add(pointOfShape.Id, pointOfShape);
                    PointOfShape secondPointOfShape = array[1];
                    points.Add(secondPointOfShape);
                    lookup.Add(secondPointOfShape.Id, secondPointOfShape);
                }
            }
            IDrawObject? thirdDrawObject = null;
            UnitPoint unitPoint = UnitPoint.Empty;
            CommonEnums.EShapePoints eShapePoints = CommonEnums.EShapePoints.Start;
            CloseShapeTool? closeShapeTool = null;
            bool flag = true;
            PointOfShapeIndex? pointIndex = null;
            if (lookup.Count > 0)
            {
                pointIndex = new PointOfShapeIndex(points);
            }
            while (lookup.Count > 0)
            {
                if (thirdDrawObject == null)
                {
                    foreach (PointOfShape value in lookup.Values)
                    {
                        if (value.DrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            thirdDrawObject = value.DrawObject;
                            unitPoint = value.PointOfObject;
                            eShapePoints = value.WhichPoint;
                            _ = lookup.Remove(value.Id);
                            break;
                        }
                    }
                    if (thirdDrawObject == null)
                    {
                        break;
                    }
                    CloseShapeTool newCloseShapeTool = CreateCloseShapeFromDrawObject(thirdDrawObject);
                    closeShapeTool = newCloseShapeTool;
                    closeShapes.Add(newCloseShapeTool);
                }
                CloseShapeTool activeCloseShapeTool = closeShapeTool ?? throw new InvalidOperationException("The current close shape must be initialized before adding connected objects.");
                PointOfShape? fifthPointOfShape = null;
                int exactIndex = -1;
                int nearIndex = -1;
                if (pointIndex != null)
                {
                    PointOfShape[] pointOfShapes = pointIndex.Nearest(unitPoint.XWhole, unitPoint.YWhole, 10);
                    for (int i = 0; i < pointOfShapes.Length; i++)
                    {
                        PointOfShape item = pointOfShapes[i];
                        if (!lookup.ContainsKey(item.Id))
                        {
                            continue;
                        }
                        double distance = PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, item.PointOfObject.XWhole, item.PointOfObject.YWhole, isRounded: true);
                        if (distance <= connectionTolerance)
                        {
                            if (exactIndex == -1)
                            {
                                exactIndex = i;
                            }
                            if (item.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop && item.WhichPoint == CommonEnums.EShapePoints.End)
                            {
                                fifthPointOfShape = item;
                                break;
                            }
                        }
                        else if (distance <= toleranceValue && nearIndex == -1)
                        {
                            nearIndex = i;
                        }
                    }
                    if (fifthPointOfShape == null)
                    {
                        if (exactIndex > -1)
                        {
                            fifthPointOfShape = pointOfShapes[exactIndex];
                        }
                        else if (nearIndex > -1)
                        {
                            fifthPointOfShape = pointOfShapes[nearIndex];
                        }
                    }
                }
                if (fifthPointOfShape != null)
                {
                    IDrawObject fourthDrawObject = fifthPointOfShape.DrawObject;
                    if (eShapePoints == fifthPointOfShape.WhichPoint)
                    {
                        fourthDrawObject.ShapeParam.ChangeParameterOrder();
                    }
                    _ = lookup.Remove(fifthPointOfShape.Id);
                    if (lookup.Count == 0)
                    {
                        break;
                    }
                    if (!lookup.ContainsKey((fifthPointOfShape.OtherReference ?? throw new UnreachableException("OtherReference has no value.")).Id))
                    {
                        thirdDrawObject = null;
                        continue;
                    }
                    activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, fourthDrawObject);
                    if (fourthDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        List<PointOfShape> otherPointOfShapes = [.. from sixthPointOfShape in lookup.Values.ToArray()
                                                     where sixthPointOfShape.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop
                                                     select sixthPointOfShape];
                        PointOfShape otherPointOfShape = fifthPointOfShape.OtherReference;
                        UnitPoint otherUnitPoint = otherPointOfShape.PointOfObject;
                        _ = otherPointOfShapes.RemoveAll(sixthPointOfShape => sixthPointOfShape.DrawObject == otherPointOfShape.DrawObject);
                        _ = lookup.Remove(fifthPointOfShape.OtherReference.Id);
                        List<PointOfShape> thirdPointOfShapes = [.. otherPointOfShapes.Where(sixthPointOfShape => sixthPointOfShape.PointOfObject.IsConnected(otherUnitPoint, connectionTolerance))];
                        List<PointOfShape> fourthPointOfShapes = [];
                        int otherIndex;
                        for (otherIndex = 0; otherIndex < thirdPointOfShapes.Count; otherIndex++)
                        {
                            fourthPointOfShapes.AddRange([.. otherPointOfShapes.Where(sixthPointOfShape => sixthPointOfShape.DrawObject == thirdPointOfShapes[otherIndex].DrawObject)]);
                        }
                        fourthPointOfShapes.ForEach(visited =>
                        {
                            _ = otherPointOfShapes.Remove(visited);
                        });
                        for (int visitedIndex = 0; visitedIndex < fourthPointOfShapes.Count; visitedIndex++)
                        {
                            PointOfShape thirdPointOfShape = fourthPointOfShapes[visitedIndex];
                            List<PointOfShape> branchPoints = [.. otherPointOfShapes.Where(sixthPointOfShape => sixthPointOfShape.PointOfObject.IsConnected(thirdPointOfShape.PointOfObject, connectionTolerance))];
                            if (branchPoints.Count == 0)
                            {
                                continue;
                            }
                            branchPoints.ForEach(branchPoint =>
                            {
                                _ = otherPointOfShapes.Remove(branchPoint);
                            });
                            List<PointOfShape> secondPointOfShapes = [];
                            branchPoints.ForEach(sixthPointOfShape =>
                            {
                                secondPointOfShapes.AddRange(otherPointOfShapes.Where(seventhPointOfShape => seventhPointOfShape.DrawObject == sixthPointOfShape.DrawObject));
                            });
                            secondPointOfShapes.ForEach(usedPoint =>
                            {
                                _ = otherPointOfShapes.Remove(usedPoint);
                            });
                            branchPoints.AddRange(secondPointOfShapes);
                            fourthPointOfShapes.AddRange(branchPoints);
                            if (otherPointOfShapes.Count == 0)
                            {
                                break;
                            }
                        }
                        PointOfShape? otherOtherReference = null;
                        List<UnitPoint> unitPoints = [otherUnitPoint];
                        List<UnitPoint> otherUnitPoints = unitPoints;
                        otherUnitPoints.AddRange(fourthPointOfShapes.Select(sixthPointOfShape => sixthPointOfShape.PointOfObject));
                        for (int secondVisitedIndex = 0; secondVisitedIndex < fourthPointOfShapes.Count; secondVisitedIndex++)
                        {
                            PointOfShape fourthPointOfShape = fourthPointOfShapes[secondVisitedIndex];
                            if (Enumerable.Count(otherUnitPoints, candidate => candidate.IsConnected(fourthPointOfShape.PointOfObject, connectionTolerance)) <= 1)
                            {
                                otherOtherReference = fourthPointOfShape;
                                _ = fourthPointOfShapes.RemoveAll(sixthPointOfShape => sixthPointOfShape.DrawObject == fourthPointOfShape.DrawObject);
                                break;
                            }
                        }
                        UnitPoint thirdUnitPoint = otherUnitPoint;
                        for (int thirdVisitedIndex = 0; thirdVisitedIndex < fourthPointOfShapes.Count; thirdVisitedIndex++)
                        {
                            PointOfShape? eighthPointOfShape = fourthPointOfShapes.FirstOrDefault(sixthPointOfShape => sixthPointOfShape.PointOfObject.IsConnected(thirdUnitPoint, connectionTolerance) && sixthPointOfShape.WhichPoint == eShapePoints);
                            if (eighthPointOfShape == null)
                            {
                                eighthPointOfShape = fourthPointOfShapes.FirstOrDefault(sixthPointOfShape => sixthPointOfShape.PointOfObject.IsConnected(thirdUnitPoint, connectionTolerance));
                                if (eighthPointOfShape == null)
                                {
                                    continue;
                                }
                            }
                            _ = fourthPointOfShapes.Remove(eighthPointOfShape);
                            PointOfShape? ninthPointOfShape = fourthPointOfShapes.FirstOrDefault(sixthPointOfShape => sixthPointOfShape.DrawObject == eighthPointOfShape.DrawObject);
                            if (ninthPointOfShape != null)
                            {
                                thirdUnitPoint = ninthPointOfShape.PointOfObject;
                                _ = fourthPointOfShapes.Remove(ninthPointOfShape);
                                activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, eighthPointOfShape.DrawObject);
                            }
                            else
                            {
                                thirdUnitPoint = eighthPointOfShape.PointOfObject;
                            }
                            _ = lookup.Remove(eighthPointOfShape.Id);
                            _ = lookup.Remove((eighthPointOfShape.OtherReference ?? throw new UnreachableException("OtherReference has no value.")).Id);
                            thirdVisitedIndex = -1;
                        }
                        if (otherOtherReference == null)
                        {
                            thirdDrawObject = null;
                            continue;
                        }
                        List<PointOfShape> openEnds = [.. from sixthPointOfShape in lookup.Values.ToArray()
                                                    where sixthPointOfShape.DrawObject == otherOtherReference.DrawObject
                                                    select sixthPointOfShape];
                        _ = openEnds.Remove(otherOtherReference);
                        openEnds.ForEach(sixthPointOfShape =>
                        {
                            _ = lookup.Remove(sixthPointOfShape.Id);
                        });
                        fifthPointOfShape.OtherReference = otherOtherReference;
                        activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, otherOtherReference.DrawObject);
                    }
                    PointOfShape otherReference = fifthPointOfShape.OtherReference;
                    thirdDrawObject = otherReference.DrawObject;
                    unitPoint = otherReference.PointOfObject;
                    _ = lookup.Remove(otherReference.Id);
                    continue;
                }
                flag = false;
                break;
            }
            if (!flag)
            {
                return [];
            }
            List<IShapeParameter> shapeParameters = [];
            int index = closeShapes.FindIndex(contour =>
            {
                List<PointOfShape> fifthPointOfShapes = [];
                contour.CloseShapeParam.DrawingObjects.ForEach(secondDrawObject =>
                {
                    if (!secondDrawObject.IsCloseShape)
                    {
                        AddEndPoints(fifthPointOfShapes, secondDrawObject);
                    }
                });
                return (contour.CloseShapeParam.DrawingObjects.Count != 1 || !contour.CloseShapeParam.DrawingObjects[0].IsCloseShape) && HitUtil.IsShapeSelfIntersectsForAllExtended(contour.LineCurvesLight, ref shapeParameters, toleranceValue);
            });
            if (index >= 0)
            {
                return [];
            }
            List<CircleTool> circles = [];
            closeShapes.ForEach(otherContour =>
            {
                otherContour.CloseShapeParam.DrawingObjects.ForEach(fifthDrawObject =>
                {
                    if (fifthDrawObject.IsCloseShape && fifthDrawObject is CircleTool circle)
                    {
                        circles.Add(circle);
                    }
                });
            });
            foreach (CloseShapeTool closeShape in closeShapes)
            {
                for (int curveIndex = 0; curveIndex < closeShape.CloseShapeParam.DrawingObjects.Count; curveIndex++)
                {
                    IDrawObject sixthDrawObject = closeShape.CloseShapeParam.DrawingObjects[curveIndex];
                    if (sixthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        closeShape.CloseShapeParam.DrawingObjects[curveIndex] = ArcHelper.ConvertCurveToArc((CurveTool)sixthDrawObject);
                    }
                }
            }
            List<CloseShapeTool> otherCloseShapes = [.. closeShapes.Where(secondContour => secondContour.CloseShapeParam.DrawingObjects.Sum(seventhDrawObject => Utils.CalculatePerimeter(seventhDrawObject)) < CommonConstants.MMScan)];
            if (otherCloseShapes.Count > 0)
            {
                otherCloseShapes.ForEach(thirdContour =>
                {
                    _ = closeShapes.Remove(thirdContour);
                });
            }
            return closeShapes;
        }

        private static PointOfShape[] CreateLinkedEndPoints(IDrawObject drawObject, int firstId, int secondId)
        {
            PointOfShape pointOfShape = new()
            {
                Id = firstId,
                DrawObject = drawObject,
                PointOfObject = ShapeHelper.GetStartPoint(drawObject),
                WhichPoint = CommonEnums.EShapePoints.Start
            };
            PointOfShape otherPointOfShape = pointOfShape;
            PointOfShape secondPointOfShape = new()
            {
                Id = secondId,
                DrawObject = drawObject,
                PointOfObject = ShapeHelper.GetEndPoint(drawObject),
                WhichPoint = CommonEnums.EShapePoints.End
            };
            PointOfShape thirdPointOfShape = otherPointOfShape.OtherReference = secondPointOfShape;
            thirdPointOfShape.OtherReference = otherPointOfShape;
            return [otherPointOfShape, thirdPointOfShape];
        }

        public static List<CloseShapeTool> GetClosedShape(List<IDrawObject> drawObjects, double arrangeTolerance, bool keepOpenShapes, bool keepOriginals, bool convertCurves)
        {
            double connectionTolerance = CommonConstants.ConnectionTolerance;
            if (!keepOpenShapes)
            {
                drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Marking)];
            }
            if (!keepOriginals)
            {
                drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.OpenShape)];
            }
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.ObjectType != CommonEnums.EShape.Dimension)];
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.ObjectType != CommonEnums.EShape.Insert)];
            drawObjects = [.. drawObjects.Where(secondDrawObject => secondDrawObject.ObjectType != CommonEnums.EShape.MText)];
            List<CloseShapeTool> closeShapes = [];
            for (int num = 0; num < drawObjects.Count; num++)
            {
                IDrawObject drawObject = drawObjects[num];
                if (drawObject.ObjectType == CommonEnums.EShape.Arc)
                {
                    drawObjects[num] = ArcHelper.ConvertArcToCurve((ArcTool)drawObject);
                }
            }
            List<PointOfShape> pointOfShapes = [];
            drawObjects.ForEach(secondDrawObject =>
            {
                if (secondDrawObject.IsCloseShape)
                {
                    closeShapes.Add(CreateCloseShapeFromDrawObject(secondDrawObject));
                }
                else if (secondDrawObject.ObjectType != CommonEnums.EShape.Line || PointHelper.Distance(secondDrawObject.ShapeParam.Points[0], secondDrawObject.ShapeParam.Points[1]) != 0.0)
                {
                    AddEndPoints(pointOfShapes, secondDrawObject.Clone());
                }
            });
            IDrawObject? otherDrawObject = null;
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            CommonEnums.EShapePoints eShapePoints = CommonEnums.EShapePoints.Start;
            CloseShapeTool? closeShapeTool = null;
            bool flag = true;
            while (pointOfShapes.Count > 0)
            {
                if (otherDrawObject == null)
                {
                    int previousIndex = -1;
                    while (previousIndex < pointOfShapes.Count - 1)
                    {
                        previousIndex++;
                        if (pointOfShapes[previousIndex].DrawObject.OperationMode.Mode != CommonEnums.EOperationMode.Loop)
                        {
                            break;
                        }
                    }
                    otherDrawObject = pointOfShapes[previousIndex].DrawObject;
                    otherUnitPoint = pointOfShapes[previousIndex].PointOfObject;
                    eShapePoints = pointOfShapes[previousIndex].WhichPoint;
                    pointOfShapes.RemoveAt(previousIndex);
                    if (otherDrawObject == null)
                    {
                        break;
                    }
                    CloseShapeTool newCloseShapeTool = CreateCloseShapeFromDrawObject(otherDrawObject);
                    closeShapeTool = newCloseShapeTool;
                    closeShapes.Add(newCloseShapeTool);
                }
                CloseShapeTool activeCloseShapeTool = closeShapeTool ?? throw new InvalidOperationException("The current close shape must be initialized before adding connected objects.");
                int index = pointOfShapes.FindIndex(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(otherUnitPoint, connectionTolerance) && secondPointOfShape.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop && secondPointOfShape.WhichPoint == CommonEnums.EShapePoints.End);
                int matchIndex = index;
                if (matchIndex == -1)
                {
                    matchIndex = pointOfShapes.FindIndex(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(otherUnitPoint, connectionTolerance));
                }
                if (matchIndex == -1)
                {
                    List<ShapeHelper.VertexConnection2> points = [];
                    for (int pointIndex = 0; pointIndex < pointOfShapes.Count; pointIndex++)
                    {
                        PointOfShape pointOfShape = pointOfShapes[pointIndex];
                        double distance = double.NaN;
                        if (pointOfShape.PointOfObject.IsConnected(otherUnitPoint, arrangeTolerance, ref distance))
                        {
                            points.Add(new ShapeHelper.VertexConnection2
                            {
                                Index = pointIndex,
                                Distance = distance
                            });
                        }
                    }
                    ShapeHelper.VertexConnection2? vertexConnection = points.FirstOrDefault(otherVertexConnection => otherVertexConnection.Distance == points.Min(secondVertexConnection => secondVertexConnection.Distance));
                    if (vertexConnection != null)
                    {
                        matchIndex = vertexConnection.Index;
                    }
                }
                if (matchIndex != -1)
                {
                    IDrawObject thirdDrawObject = pointOfShapes[matchIndex].DrawObject;
                    if (eShapePoints == pointOfShapes[matchIndex].WhichPoint)
                    {
                        thirdDrawObject.ShapeParam.ChangeParameterOrder();
                    }
                    pointOfShapes.RemoveAt(matchIndex);
                    if (pointOfShapes.Count == 0)
                    {
                        break;
                    }
                    int linkedIndex = pointOfShapes.FindIndex(secondPointOfShape => secondPointOfShape.DrawObject == thirdDrawObject);
                    if (linkedIndex < 0)
                    {
                        otherDrawObject = null;
                        continue;
                    }
                    activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, thirdDrawObject);
                    if (thirdDrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)
                    {
                        List<PointOfShape> otherPointOfShapes = [.. pointOfShapes.Where(secondPointOfShape => secondPointOfShape.DrawObject.OperationMode.Mode == CommonEnums.EOperationMode.Loop)];
                        PointOfShape otherPointOfShape = pointOfShapes[linkedIndex];
                        UnitPoint thirdUnitPoint = otherPointOfShape.PointOfObject;
                        _ = otherPointOfShapes.RemoveAll(secondPointOfShape => secondPointOfShape.DrawObject == otherPointOfShape.DrawObject);
                        pointOfShapes.RemoveAt(linkedIndex);
                        List<PointOfShape> thirdPointOfShapes = [.. otherPointOfShapes.Where(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(thirdUnitPoint, connectionTolerance))];
                        List<PointOfShape> list = [];
                        int otherIndex;
                        for (otherIndex = 0; otherIndex < thirdPointOfShapes.Count; otherIndex++)
                        {
                            list.AddRange([.. otherPointOfShapes.Where(secondPointOfShape => secondPointOfShape.DrawObject == thirdPointOfShapes[otherIndex].DrawObject)]);
                        }
                        list.ForEach(item =>
                        {
                            _ = otherPointOfShapes.Remove(item);
                        });
                        for (int chainIndex = 0; chainIndex < list.Count; chainIndex++)
                        {
                            PointOfShape thirdPointOfShape = list[chainIndex];
                            List<PointOfShape> fourthPointOfShapes = [.. otherPointOfShapes.Where(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(thirdPointOfShape.PointOfObject, connectionTolerance))];
                            if (fourthPointOfShapes.Count == 0)
                            {
                                continue;
                            }
                            fourthPointOfShapes.ForEach(item =>
                            {
                                _ = otherPointOfShapes.Remove(item);
                            });
                            List<PointOfShape> secondPointOfShapes = [];
                            fourthPointOfShapes.ForEach(secondPointOfShape =>
                            {
                                secondPointOfShapes.AddRange(otherPointOfShapes.Where(fifthPointOfShape => fifthPointOfShape.DrawObject == secondPointOfShape.DrawObject));
                            });
                            secondPointOfShapes.ForEach(item =>
                            {
                                _ = otherPointOfShapes.Remove(item);
                            });
                            fourthPointOfShapes.AddRange(secondPointOfShapes);
                            list.AddRange(fourthPointOfShapes);
                            if (otherPointOfShapes.Count == 0)
                            {
                                break;
                            }
                        }
                        PointOfShape? fourthPointOfShape = null;
                        List<UnitPoint> unitPoints = [thirdUnitPoint];
                        List<UnitPoint> otherUnitPoints = unitPoints;
                        otherUnitPoints.AddRange(list.Select(secondPointOfShape => secondPointOfShape.PointOfObject));
                        for (int secondChainIndex = 0; secondChainIndex < list.Count; secondChainIndex++)
                        {
                            PointOfShape sixthPointOfShape = list[secondChainIndex];
                            if (Enumerable.Count(otherUnitPoints, unitPoint => unitPoint.IsConnected(sixthPointOfShape.PointOfObject, connectionTolerance)) <= 1)
                            {
                                fourthPointOfShape = sixthPointOfShape;
                                _ = list.RemoveAll(secondPointOfShape => secondPointOfShape.DrawObject == sixthPointOfShape.DrawObject);
                                break;
                            }
                        }
                        UnitPoint fourthUnitPoint = thirdUnitPoint;
                        for (int thirdChainIndex = 0; thirdChainIndex < list.Count; thirdChainIndex++)
                        {
                            PointOfShape? seventhPointOfShape = list.FirstOrDefault(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(fourthUnitPoint, connectionTolerance) && secondPointOfShape.WhichPoint == eShapePoints);
                            if (seventhPointOfShape == null)
                            {
                                seventhPointOfShape = list.FirstOrDefault(secondPointOfShape => secondPointOfShape.PointOfObject.IsConnected(fourthUnitPoint, connectionTolerance));
                                if (seventhPointOfShape == null)
                                {
                                    continue;
                                }
                            }
                            _ = list.Remove(seventhPointOfShape);
                            PointOfShape? eighthPointOfShape = list.FirstOrDefault(secondPointOfShape => secondPointOfShape.DrawObject == seventhPointOfShape.DrawObject);
                            if (eighthPointOfShape != null)
                            {
                                fourthUnitPoint = eighthPointOfShape.PointOfObject;
                                _ = list.Remove(eighthPointOfShape);
                                activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, seventhPointOfShape.DrawObject);
                            }
                            else
                            {
                                fourthUnitPoint = seventhPointOfShape.PointOfObject;
                            }
                            _ = pointOfShapes.RemoveAll(secondPointOfShape => secondPointOfShape.DrawObject == seventhPointOfShape.DrawObject);
                            thirdChainIndex = -1;
                        }
                        if (fourthPointOfShape == null)
                        {
                            otherDrawObject = null;
                            continue;
                        }
                        List<PointOfShape> siblingPoints = [.. pointOfShapes.Where(secondPointOfShape => secondPointOfShape.DrawObject == fourthPointOfShape.DrawObject)];
                        _ = siblingPoints.Remove(fourthPointOfShape);
                        siblingPoints.ForEach(item =>
                        {
                            _ = pointOfShapes.Remove(item);
                        });
                        linkedIndex = pointOfShapes.IndexOf(fourthPointOfShape);
                        activeCloseShapeTool.CloseShapeParam.DrawingObjects.Insert(0, fourthPointOfShape.DrawObject);
                    }
                    PointOfShape ninthPointOfShape = pointOfShapes[linkedIndex];
                    otherDrawObject = ninthPointOfShape.DrawObject;
                    otherUnitPoint = ninthPointOfShape.PointOfObject;
                    _ = pointOfShapes.Remove(ninthPointOfShape);
                    continue;
                }
                flag = false;
                break;
            }
            if (!flag)
            {
                return [];
            }
            if (convertCurves)
            {
                List<IShapeParameter> shapeParameters = [];
                int outerIndex = closeShapes.FindIndex(closeShape =>
                {
                    List<PointOfShape> fifthPointOfShapes = [];
                    closeShape.CloseShapeParam.DrawingObjects.ForEach(secondDrawObject =>
                    {
                        if (!secondDrawObject.IsCloseShape)
                        {
                            AddEndPoints(fifthPointOfShapes, secondDrawObject);
                        }
                    });
                    return (closeShape.CloseShapeParam.DrawingObjects.Count != 1 || !closeShape.CloseShapeParam.DrawingObjects[0].IsCloseShape) && HitUtil.IsShapeSelfIntersectsForAllExtended(closeShape.LineCurvesLight, ref shapeParameters, arrangeTolerance);
                });
                if (outerIndex >= 0)
                {
                    return [];
                }
            }
            foreach (CloseShapeTool item in closeShapes)
            {
                for (int innerEdgeIndex = 0; innerEdgeIndex < item.CloseShapeParam.DrawingObjects.Count; innerEdgeIndex++)
                {
                    IDrawObject fourthDrawObject = item.CloseShapeParam.DrawingObjects[innerEdgeIndex];
                    if (fourthDrawObject.ObjectType == CommonEnums.EShape.Curve)
                    {
                        item.CloseShapeParam.DrawingObjects[innerEdgeIndex] = ArcHelper.ConvertCurveToArc((CurveTool)fourthDrawObject);
                    }
                }
            }
            return closeShapes;
        }

        private static void AddEndPoints(List<PointOfShape> pointOfShapes, IDrawObject drawObject)
        {
            PointOfShape pointOfShape = new()
            {
                DrawObject = drawObject,
                PointOfObject = ShapeHelper.GetStartPoint(drawObject),
                WhichPoint = CommonEnums.EShapePoints.Start
            };
            PointOfShape item = pointOfShape;
            pointOfShapes.Add(item);
            PointOfShape secondPointOfShape = new()
            {
                DrawObject = drawObject,
                PointOfObject = ShapeHelper.GetEndPoint(drawObject),
                WhichPoint = CommonEnums.EShapePoints.End
            };
            PointOfShape otherPointOfShape = secondPointOfShape;
            pointOfShapes.Add(otherPointOfShape);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            List<UnitPoint> list = [];
            if (type == CommonEnums.ENearestPointType.NearestMidPoint)
            {
                list.AddRange(CloseShapeParam.DrawingObjects.Select(drawObject => drawObject.GetNearestPointOnShape(referencePoint, type)));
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

        public CloseShapeTool? Offset(double offsetBy, bool isInsideOffset)
        {
            return Offset(isInsideOffset, offsetBy, this);
        }

        public CloseShapeTool? Offset(double offsetBy, bool isInsideOffset, bool keepSource)
        {
            return Offset(isInsideOffset, offsetBy, keepSource ? (Clone() as CloseShapeTool) : this);
        }

        private static CloseShapeTool? Offset(bool offsetInside, double offsetBy, CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return null;
            }
            OffsetShape offsetShape = new()
            {
                OffsetBy = offsetBy,
                OffsetInside = offsetInside,
                CanResolveLoop = true
            };
            OffsetShape otherOffsetShape = offsetShape;
            return ShapeHelper.OffsetCloseShapeQuick(closeShape, otherOffsetShape);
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
            CloseShapeParam.DrawingObjects.ForEach(drawObject =>
            {
                drawObject.GetLXDEntity(list, pointOnShape);
            });
        }

        private static bool OffsetContour(double offsetBy, bool offsetInside, CloseShapeTool closeShape, bool canResolveLoop = true)
        {
            OffsetShape offsetShape = new()
            {
                OffsetBy = offsetBy,
                OffsetInside = offsetInside,
                CanResolveLoop = canResolveLoop
            };
            OffsetShape otherOffsetShape = offsetShape;
            CloseShapeTool? otherCloseShape = (CloseShapeTool)closeShape.Clone();
            ShapeHelper.OffsetCloseShape(ref otherCloseShape, otherOffsetShape);
            if (otherCloseShape != null)
            {
                List<IDrawObject> drawingObjects = otherCloseShape.CloseShapeParam.DrawingObjects;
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
                        IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                        shape.OperationMode = new OperationInfo(drawObject.OperationMode.Mode);
                        drawingObjects[i] = shape;
                    }
                }
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                return true;
            }
            return false;
        }

        /// <summary>Copies of the lines, arcs and circles; other shapes become the lines of their outline.</summary>
        private static List<IShapeParameter> ToLineCurveCopies(IEnumerable<IDrawObject> shapes)
        {
            List<IShapeParameter> parameters = [];
            foreach (IDrawObject shape in TallestFirst(shapes))
            {
                CommonEnums.EShape kind = shape.ObjectType;
                if (kind == CommonEnums.EShape.Line)
                {
                    parameters.Add(LineParameter.NewLine((LineParameter)shape.ShapeParam));
                }
                else if (kind == CommonEnums.EShape.Curve)
                {
                    parameters.Add(CurveParameter.NewCurve((CurveParameter)shape.ShapeParam));
                }
                else if (kind == CommonEnums.EShape.Circle)
                {
                    parameters.Add(CircleParameter.NewCircle((CircleParameter)shape.ShapeParam));
                }
                else if (kind == CommonEnums.EShape.Arc)
                {
                    parameters.Add(((ArcParameter)shape.ShapeParam).GetCurveParameter());
                }
                else
                {
                    parameters.AddRange(LineParameter.GetLines(OutlinePoints(shape, byShapeKind: false)));
                }
            }
            return parameters;
        }

        /// <summary>Like <see cref="ToShapeParameters"/>, with the light weight types used for intersection tests.</summary>
        private static List<IShapeParameter> ToLightParameters(IEnumerable<IDrawObject> shapes)
        {
            List<IShapeParameter> parameters = [];
            foreach (IDrawObject shape in TallestFirst(shapes))
            {
                CommonEnums.EShape kind = shape.ObjectType;
                if (kind == CommonEnums.EShape.Line)
                {
                    LightLineParameter line = LightLineParameter.NewLine((LineParameter)shape.ShapeParam);
                    line.OriginalDrawing = shape;
                    parameters.Add(line);
                }
                else if (kind == CommonEnums.EShape.Curve)
                {
                    parameters.Add(LightCurveParameter.NewCurve((CurveParameter)shape.ShapeParam));
                }
                else if (kind == CommonEnums.EShape.Circle)
                {
                    parameters.Add(CircleParameter.NewCircle((CircleParameter)shape.ShapeParam));
                }
                else if (kind == CommonEnums.EShape.Arc)
                {
                    parameters.Add(((ArcParameter)shape.ShapeParam).GetLightCurveParameter());
                }
                else
                {
                    parameters.AddRange(LightLineParameter.GetLines(OutlinePoints(shape, byShapeKind: true)));
                }
            }
            return parameters;
        }

        public static IEnumerable<IShapeParameter> GetLineCurvesLightWeightWithoutOrder(IEnumerable<IDrawObject> items)
        {
            List<IShapeParameter> list = [];
            List<IDrawObject> drawObjects = [.. items];
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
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
                            LightCurveParameter otherLightCurveParameter = arc3Parameter.GetLightCurveParameter();
                            otherLightCurveParameter.OriginalDrawing = drawObject;
                            list.Add(otherLightCurveParameter);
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
                            CircleParameter otherCircleParameter = CircleParameter.NewCircle(circleParameter);
                            otherCircleParameter.OriginalDrawing = drawObject;
                            list.Add(otherCircleParameter);
                            continue;
                        }
                    case CommonEnums.EShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            LightCurveParameter secondLightCurveParameter = arcParameter.GetLightCurveParameter();
                            secondLightCurveParameter.OriginalDrawing = drawObject;
                            list.Add(secondLightCurveParameter);
                            continue;
                        }
                    case CommonEnums.EShape.Polygon:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> unitPoints;
                            if (polylinePoints[0].IsConnected(polylinePoints[^1]))
                            {
                                unitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(polylinePoints[0]);
                            }
                            else
                            {
                                unitPoints = [.. polylinePoints.Distinct()];
                                unitPoints.Add(polylinePoints[0]);
                            }
                            IEnumerable<LightLineParameter> lines = LightLineParameter.GetLines(unitPoints);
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
                UnitPoint[] otherPolylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> otherUnitPoints;
                if (otherPolylinePoints[0].IsConnected(otherPolylinePoints[^1]))
                {
                    otherUnitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                    otherUnitPoints.Add(otherPolylinePoints[0]);
                }
                else
                {
                    otherUnitPoints = [.. otherPolylinePoints.Distinct()];
                }
                IEnumerable<LightLineParameter> otherLines = LightLineParameter.GetLines(otherUnitPoints);
                foreach (LightLineParameter otherLightLineParameter in otherLines)
                {
                    otherLightLineParameter.OriginalDrawing = drawObject;
                }
                list.AddRange(otherLines.Cast<IShapeParameter>());
            }
            return list;
        }

        public List<IShapeParameter> GetLineCurvesLightWeightWithoutOrder()
        {
            List<IShapeParameter> list = [];
            List<IDrawObject> drawObjects = [.. CloseShapeParam.DrawingObjects];
            for (int i = 0; i < drawObjects.Count; i++)
            {
                IDrawObject drawObject = drawObjects[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                            LightCurveParameter otherLightCurveParameter = LightCurveParameter.NewCurve(curveParameter);
                            otherLightCurveParameter.OriginalDrawing = curveParameter.OriginalDrawing;
                            list.Add(otherLightCurveParameter);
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
                            CircleParameter otherCircleParameter = CircleParameter.NewCircle(circleParameter);
                            otherCircleParameter.OriginalDrawing = drawObject;
                            list.Add(otherCircleParameter);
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
                            List<UnitPoint> unitPoints;
                            if (polylinePoints[0].IsConnected(polylinePoints[^1]))
                            {
                                unitPoints = [.. polylinePoints.Take(polylinePoints.Length - 1).Distinct()];
                                unitPoints.Add(polylinePoints[0]);
                            }
                            else
                            {
                                unitPoints = [.. polylinePoints.Distinct()];
                                unitPoints.Add(polylinePoints[0]);
                            }
                            IEnumerable<LightLineParameter> lines = LightLineParameter.GetLines(unitPoints);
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
                UnitPoint[] otherPolylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> otherUnitPoints;
                if (otherPolylinePoints[0].IsConnected(otherPolylinePoints[^1]))
                {
                    otherUnitPoints = [.. otherPolylinePoints.Take(otherPolylinePoints.Length - 1).Distinct()];
                    otherUnitPoints.Add(otherPolylinePoints[0]);
                }
                else
                {
                    otherUnitPoints = [.. otherPolylinePoints.Distinct()];
                }
                IEnumerable<LightLineParameter> otherLines = LightLineParameter.GetLines(otherUnitPoints);
                foreach (LightLineParameter otherLightLineParameter in otherLines)
                {
                    otherLightLineParameter.OriginalDrawing = drawObject;
                }
                list.AddRange(otherLines.Cast<IShapeParameter>());
            }
            return list;
        }

        private static IEnumerable<Edge> CreateEdges(UnitPoint[] unitPoints)
        {
            List<Edge> list = [];
            int num = unitPoints.Length - 1;
            for (int i = 1; i <= num; i++)
            {
                list.Add(new Edge
                {
                    StartPoint = unitPoints[i - 1],
                    EndPoint = unitPoints[i % num]
                });
            }
            return [.. list.OrderByDescending(edge => Math.Abs(edge.StartPoint.Y - edge.EndPoint.Y))];
        }

        private void Update()
        {
            if (!_geometryOffset.IsNaN && !_geometryOffset.IsNull && !_geometryOffset.IsZero)
            {
                ApplyGeometryOffset();
            }
        }

        private void ApplyGeometryOffset()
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

        public void MoveShape(UnitPoint unitPoint)
        {
            GeometryOffset += unitPoint;
        }


        public void MoveShape(UnitPoint unitPoint, bool isOffsetIncluded)
        {
            GeometryOffset += unitPoint;
            if (isOffsetIncluded)
            {
                MoveBevelCloseShape(unitPoint);
            }
        }

        public void MoveBevelCloseShape(UnitPoint unitPoint)
        {
            if (BevelShapeHelper.HasBevelCloseShape(this, BevelCuttingType.Top) && TopBevelCloseShape is { } topBevelCloseShape)
            {
                topBevelCloseShape.MoveShape(unitPoint);
            }
            if (BevelShapeHelper.HasBevelCloseShape(this, BevelCuttingType.Bottom) && BottomBevelCloseShape is { } bottomBevelCloseShape)
            {
                bottomBevelCloseShape.MoveShape(unitPoint);
            }
        }

        public CloseShapeTool? OffsetPartInside(double offsetBy)
        {
            CloseShapeTool closeShapeTool = (CloseShapeTool)Clone();
            return closeShapeTool.Offset(offsetBy, isInsideOffset: true, closeShapeTool) as CloseShapeTool;
        }

        public CloseShapeTool? OffsetPartInside(double num, bool skipCache)
        {
            if (!skipCache)
            {
                return OffsetPartInside(num);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)Clone();
            return closeShapeTool.ReverseOffset(num, isInsideOffset: true, closeShapeTool, handleLoops: true) as CloseShapeTool;
        }

        private CloseShapeTool? GetTopBevelContour()
        {
            if (IsTopBevelDirty)
            {
                IsTopBevelDirty = false;
                mTopBevelCloseShape = BuildBevelContour(BevelCuttingType.Top, mTopBevelCloseShape);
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
                mTopBevelCloseShape = ShapeBevelContour(BevelCuttingType.Top, distinctBevelDrawingObjects, closeShapeTool);
            }
            RemoveDisconnectedGeneratedShapes(mBottomBevelCloseShape);
            if (distinctBevelDrawingObjects.Count == 0)
            {
                IsTopBevelDirty = false;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                mTopBevelCloseShape = null;
            }
        }

        public void SetTopBevelCloseShape(CloseShapeTool? closeShape)
        {
            mTopBevelCloseShape = closeShape;
            IsTopBevelDirty = false;
        }

        private CloseShapeTool? GetBottomBevelContour()
        {
            if (IsBottomBevelDirty)
            {
                IsBottomBevelDirty = false;
                mBottomBevelCloseShape = BuildBevelContour(BevelCuttingType.Bottom, mBottomBevelCloseShape);
            }
            return mBottomBevelCloseShape;
        }

        /// <summary>The contour of one bevel side, or null when no edge is beveled on that side.</summary>
        private CloseShapeTool? BuildBevelContour(BevelCuttingType side, CloseShapeTool? previous)
        {
            List<IDrawObject> shapes = BevelShapeHelper.GetDistinctBevelDrawingObjects(CloseShapeParam.DrawingObjects, side);
            if (shapes.Count == 0)
            {
                return null;
            }
            CloseShapeTool copy = (CloseShapeTool)Clone();
            if (previous != null)
            {
                copy.Id = previous.Id;
            }
            CloseShapeTool contour = ShapeBevelContour(side, shapes, copy);
            if (side == BevelCuttingType.Top && ApplicationInfo.ApplicationMode == CommonEnums.EApplicationMode.PipeCam)
            {
                this.UpdateParameterAsPerSide(contour.CloseShapeParam.DrawingObjects);
            }
            RemoveDisconnectedGeneratedShapes(contour);
            return contour;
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
                mBottomBevelCloseShape = ShapeBevelContour(BevelCuttingType.Bottom, distinctBevelDrawingObjects, closeShapeTool);
            }
            RemoveDisconnectedGeneratedShapes(mBottomBevelCloseShape);
            if (distinctBevelDrawingObjects.Count == 0)
            {
                IsBottomBevelDirty = false;
                closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
                mBottomBevelCloseShape = null;
            }
        }

        public void SetBottomBevelCloseShape(CloseShapeTool? closeShape)
        {
            mBottomBevelCloseShape = closeShape;
            IsBottomBevelDirty = false;
        }

        private CloseShapeTool ShapeBevelContour(BevelCuttingType bevelCuttingType, List<IDrawObject> drawObjects, CloseShapeTool closeShape)
        {
            foreach (IDrawObject item in drawObjects)
            {
                if (item.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint)
                {
                    item.OperationMode = new OperationInfo(CommonEnums.EOperationMode.Cutting);
                }
            }
            bool flag;
            if (!(flag = BevelShapeHelper.IsBevelAppliedOnEdges(this)))
            {
                flag = BevelShapeHelper.IsBevelExistOnEdgesOnly(this, bevelCuttingType);
            }
            bool isReversed;
            bool isSameDirection = !(isReversed = !flag);
            if (!isReversed)
            {
                isReversed = BevelShapeHelper.CanBevelEdgesMakeCloseShapeBasedOnParameters(this, bevelCuttingType);
            }
            if (isReversed)
            {
                flag = false;
                CommonEnums.EArc3PDirection eArc3PDirection = (!IsOuterShape) ? CommonEnums.EArc3PDirection.kCCW : CommonEnums.EArc3PDirection.kCW;
                drawObjects = ShapeHelper.ArrangeShapesInContinuousOrderExtended(drawObjects, eArc3PDirection);
                ShapeHelper.ConvertCurveToArc(drawObjects, keepIds: true);
            }
            closeShape.CloseShapeParam.DrawingObjects.Clear();
            closeShape.CloseShapeParam.DrawingObjects.AddRange(drawObjects);
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(bevelCuttingType, closeShape, flag, skipLoops: true);
            if (isSameDirection)
            {
                OneBlastingHelper.BuildOneBlastingContour(this, closeShape, bevelCuttingType);
            }
            return closeShape;
        }

        private static void RemoveDisconnectedGeneratedShapes(CloseShapeTool? closeShape)
        {
            if (closeShape == null)
            {
                return;
            }
            List<IDrawObject> list = closeShape.CloseShapeParam.DrawingObjects.CloneWithSameId();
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
                List<string> texts = [];
                if (list.Count == 2 && generated.Count == 1)
                {
                    texts.Add(generated[0].Id);
                }
                else
                {
                    list = ShapeHelper.ConvertShapesToLinesAndCurves(list, keepArcIds: true);
                    ShapeHelper.ArrangeShapesInStartEndFormat(ref list);
                    for (int num = 0; num < list.Count; num++)
                    {
                        IDrawObject drawObject = list[num];
                        IDrawObject? previousNonLoopShape = ShapeHelper.GetPreviousNonLoopShape(drawObject, list, skipLoops: false);
                        IDrawObject? nextNonLoopShape = ShapeHelper.GetNextNonLoopShape(drawObject, list, skipLoops: false);
                        if (drawObject.ShapeParam.IsGeneratedObject() && (!ShapeHelper.IsObjectsConnected(drawObject, nextNonLoopShape) || !ShapeHelper.IsObjectsConnected(drawObject, previousNonLoopShape)))
                        {
                            texts.Add(drawObject.Id);
                        }
                    }
                }
                if (!texts.IsNullOrEmpty())
                {
                    _ = closeShape.CloseShapeParam.DrawingObjects.RemoveAll(otherDrawObject => texts.Contains(otherDrawObject.Id));
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
        }

        [OnDeserialized]
        private void ResetDerivedGeometry(StreamingContext streamingContext)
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
            if (!TryOffsetInPlace(offsetBy, isInsideOffset, isReversedOffset: false, closeShape, canResolveLoop: true))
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
            if (!TryOffsetInPlace(offsetBy, isInsideOffset, handleLoops, closeShape, canResolveLoop: false))
            {
                CAMShapeTool? cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShape);
                if (cAMShapeTool == null)
                {
                    return null;
                }
            }
            return closeShape;
        }

        private static bool TryOffsetInPlace(double offsetBy, bool offsetInside, bool isReversedOffset, CloseShapeTool closeShape, bool canResolveLoop)
        {
            try
            {
                OffsetShape offsetShape = new()
                {
                    OffsetBy = offsetBy,
                    OffsetInside = offsetInside,
                    CanResolveLoop = canResolveLoop
                };
                OffsetShape otherOffsetShape = offsetShape;
                CloseShapeTool? otherCloseShape = ShapeHelper.CloneCloseShapeWithSameId(closeShape);
                ShapeHelper.ReverseOffsetCloseShape(ref otherCloseShape, otherOffsetShape, isReversedOffset);
                if (otherCloseShape != null)
                {
                    List<IDrawObject> drawingObjects = otherCloseShape.CloseShapeParam.DrawingObjects;
                    IBevel? bevel = null;
                    bool flag = false;
                    IDrawObject? drawObject = drawingObjects.FirstOrDefault(otherDrawObject => otherDrawObject.ShapeParam.Bevel != null);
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
                        IDrawObject firstDrawObject = drawingObjects[num];
                        if ((firstDrawObject.ShapeParam.IsGenerated || firstDrawObject.ShapeParam.Bevel == null) && flag)
                        {
                            firstDrawObject.ShapeParam.Bevel = BevelShapeHelper.CloneBevelParameters(bevel);
                        }
                        if (firstDrawObject.ObjectType == CommonEnums.EShape.Curve)
                        {
                            ArcTool arcTool = ArcHelper.ConvertCurveToArc((CurveTool)firstDrawObject);
                            ShapeHelper.AssignExistingObjectId(firstDrawObject, arcTool);
                            drawingObjects[num] = arcTool;
                        }
                    }
                    closeShape.CloseShapeParam.DrawingObjects.Clear();
                    closeShape.CloseShapeParam.DrawingObjects.AddRange(drawingObjects);
                    closeShape.InvalidateContourRegion();
                    closeShape.ForceUpdate();
                    return true;
                }
            }
            catch (Exception exception) when (ErrorPolicy.IsRecoverable(exception))
            {
                ExceptionHelper.LogError(exception);
            }
            return false;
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
                    List<LeadPoint> leadPoints = CamCanvas.CurrentInstance is { } currentCanvas
                        ? [.. currentCanvas.ToolPath.Where(otherLeadPoint => otherLeadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint && otherLeadPoint.RequireOriginalDrawObject().Id == Id)]
                        : [];
                    if (!leadPoints.IsNullOrEmpty() && leadPoints.Count > 1)
                    {
                        list = [];
                        foreach (LeadPoint item in leadPoints)
                        {
                            if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint { CutEdgeNotCutEdgeLeadPoints: not null } cutEdgeNotCutEdgeCloseShapeLeadPoint)
                            {
                                List<IDrawObject>? leadPointDrawingObjectsToDraw = cutEdgeNotCutEdgeCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
                                if (leadPointDrawingObjectsToDraw == null || leadPointDrawingObjectsToDraw.Count == 0)
                                {
                                    leadPointDrawingObjectsToDraw = leadPoint.DrawObjects;
                                }
                                if (!leadPointDrawingObjectsToDraw.IsNullOrEmpty())
                                {
                                    list.AddRange(leadPointDrawingObjectsToDraw);
                                }
                            }
                        }
                        List<IDrawObject> drawObjects = [];
                        using (List<IDrawObject>.Enumerator enumerator = CloseShapeParam.DrawingObjects.GetEnumerator())
                        {
                            while (enumerator.MoveNext())
                            {
                                Func<IDrawObject, bool>? func = null;
                                IDrawObject otherDrawObject = enumerator.Current;
                                List<IDrawObject> source = list;
                                func = secondDrawObject => secondDrawObject.Id == otherDrawObject.Id;
                                IDrawObject? drawObject = source.FirstOrDefault(func);
                                if (drawObject != null)
                                {
                                    drawObjects.Add(drawObject);
                                }
                            }
                        }
                        list = drawObjects;
                    }
                    else
                    {
                        if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint { CutEdgeNotCutEdgeLeadPoints: not null } otherCutEdgeNotCutEdgeCloseShapeLeadPoint)
                        {
                            list = otherCutEdgeNotCutEdgeCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
                        }
                        if (list == null || list.Count == 0)
                        {
                            list = leadPoint.DrawObjects;
                        }
                    }
                }
                else if (leadPoint is MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint)
                {
                    List<List<IDrawObject>>? otherDrawObjects = MicroJointHelper.SplitByLeadPoints(microJointCloseShapeLeadPoint, this, keepMicroJoints: true);
                    if (otherDrawObjects != null && otherDrawObjects.Count > 0)
                    {
                        List<IDrawObject> thirdDrawObjects = [];
                        otherDrawObjects.ForEach(thirdDrawObjects.AddRange);
                        list = thirdDrawObjects;
                    }
                }
                else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                {
                    List<AutoOrderedCommonCutLeadPoint> autoOrderedCommonCutLeadPoints = autoOrderedCommonCutCloseShapeLeadPoint.AutoOrderedCommonCutLeadPoints;
                    if (autoOrderedCommonCutLeadPoints.Count > 0)
                    {
                        _ = LoopHelper.GetLoops(this);
                        List<IDrawObject> fourthDrawObjects = [.. CloseShapeParam.DrawingObjects];
                        list = fourthDrawObjects;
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

        /// <summary>The shapes' own lines, arcs and circles; other shapes become the lines of their outline.</summary>
        private static List<IShapeParameter> ToShapeParameters(IEnumerable<IDrawObject> shapes)
        {
            List<IShapeParameter> parameters = [];
            foreach (IDrawObject shape in TallestFirst(shapes))
            {
                if (shape.ObjectType is CommonEnums.EShape.Line or CommonEnums.EShape.Circle or CommonEnums.EShape.Curve)
                {
                    parameters.Add(shape.ShapeParam);
                }
                else if (shape.ObjectType == CommonEnums.EShape.Arc)
                {
                    parameters.Add(((ArcParameter)shape.ShapeParam).GetCurveParameter());
                }
                else
                {
                    parameters.AddRange(LineParameter.GetLines(OutlinePoints(shape, byShapeKind: true)));
                }
            }
            return parameters;
        }

        private static IEnumerable<IDrawObject> TallestFirst(IEnumerable<IDrawObject> shapes)
        {
            return shapes.OrderByDescending(shape => shape.Maximum().YWhole - shape.Minimum().YWhole);
        }

        /// <summary>
        /// The corner points of a shape's outline; a closed outline ends on its first point again.
        /// With <paramref name="byShapeKind"/>, a closed spline does not, and a polygon always does.
        /// </summary>
        private static List<UnitPoint> OutlinePoints(IDrawObject shape, bool byShapeKind)
        {
            UnitPoint[] points = shape.GetPolylinePoints(isAllPoints: true);
            bool closed = points[0].IsConnected(points[^1]);
            List<UnitPoint> outline = [.. (closed ? points.Take(points.Length - 1) : points).Distinct()];
            bool returnToStart = byShapeKind
                ? shape.ObjectType == CommonEnums.EShape.Polygon || (closed && shape.ObjectType != CommonEnums.EShape.Spline)
                : closed;
            if (returnToStart)
            {
                outline.Add(points[0]);
            }
            return outline;
        }
    }
}
