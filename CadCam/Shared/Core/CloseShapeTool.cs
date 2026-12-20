using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.CAMHelper;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;
using Supercluster.KDTree;
using NetTopologySuite.Geometries.Utilities;
using ContourRegion = NetTopologySuite.Geometries.Geometry;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class CloseShapeTool : IDrawObject
    {
        public enum RayCastScanType
        {
            Diagonal,
            Vertical,
            Horizontal
        }

        [CompilerGenerated]
        private sealed class Class2485
        {
            private sealed class Class2486
            {
                public Class2485 class2485_0;

                public List<PointOfShape> list_0;

                public void method_0(IDrawObject idrawObject_0)
                {
                    if (!idrawObject_0.IsCloseShape)
                    {
                        smethod_8(list_0, idrawObject_0);
                    }
                }
            }

            public List<CloseShapeTool> list_0;

            public List<PointOfShape> list_1;

            public UnitPoint unitPoint_0;

            public List<IShapeParameter> list_2;

            public double double_0;

            public void method_0(IDrawObject idrawObject_0)
            {
                if (idrawObject_0.IsCloseShape)
                {
                    list_0.Add(CreateCloseShapeFromDrawObject(idrawObject_0));
                }
                else if (idrawObject_0.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(idrawObject_0.ShapeParam.Points[0], idrawObject_0.ShapeParam.Points[1]) != 0.0)
                {
                    smethod_8(list_1, idrawObject_0);
                }
            }

            public bool method_1(PointOfShape pointOfShape_0)
            {
                return pointOfShape_0.PointOfObject.IsConnected(unitPoint_0);
            }
        }

        [CompilerGenerated]
        private sealed class Class2489
        {
            private sealed class Class2490
            {
                public Class2489 class2489_0;

                public List<PointOfShape> list_0;

                public void method_0(IDrawObject idrawObject_0)
                {
                    if (!idrawObject_0.IsCloseShape)
                    {
                        smethod_8(list_0, idrawObject_0);
                    }
                }
            }

            public double double_0;

            public Dictionary<int, PointOfShape> dictionary_0;

            public List<CloseShapeTool> list_0;

            public CommonEnums.eShapePoints eShapePoints_0;

            public List<IShapeParameter> list_1;

            public List<CircleTool> list_2;

            public double double_1;

            public void method_0(PointOfShape pointOfShape_0)
            {
                dictionary_0.Remove(pointOfShape_0.Id);
            }

            public bool method_1(CloseShapeTool closeShapeTool_0)
            {
                List<PointOfShape> list_0 = new();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
                {
                    if (!idrawObject_0.IsCloseShape)
                    {
                        smethod_8(list_0, idrawObject_0);
                    }
                });
                if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape)
                {
                    return false;
                }
                return HitUtil.IsShapeSelfIntersectsForAllExtended(closeShapeTool_0.LineCurvesLight, ref list_1, double_1);
            }
        }

        [CompilerGenerated]
        private sealed class Class2491
        {
            public Class2489 class2489_0;

            public List<PointOfShape> list_0;

            public PointOfShape pointOfShape_0;

            public UnitPoint unitPoint_0;

            public List<PointOfShape> list_1;

            public PointOfShape pointOfShape_1;

            public UnitPoint unitPoint_1;

            public bool method_0(PointOfShape pointOfShape_2)
            {
                return pointOfShape_2.DrawObject == pointOfShape_0.DrawObject;
            }

            public bool method_1(PointOfShape pointOfShape_2)
            {
                return pointOfShape_2.PointOfObject.IsConnected(unitPoint_0, class2489_0.double_0);
            }
        }

        [CompilerGenerated]
        private sealed class Class2493
        {
            private sealed class Class2494
            {
                public Class2493 class2493_0;

                public Class2491 class2491_0;

                public Class2489 class2489_0;

                public PointOfShape pointOfShape_0;

                public bool method_0(PointOfShape pointOfShape_1)
                {
                    return pointOfShape_1.DrawObject == pointOfShape_0.DrawObject;
                }
            }

            public Class2491 class2491_0;

            public Class2489 class2489_0;

            public PointOfShape pointOfShape_0;

            public List<PointOfShape> list_0;

            public bool method_0(PointOfShape pointOfShape_1)
            {
                return pointOfShape_1.PointOfObject.IsConnected(pointOfShape_0.PointOfObject, class2489_0.double_0);
            }

            public void method_1(PointOfShape pointOfShape_1)
            {
                Class2491 class2491_0 = this.class2491_0;
                Class2489 class2489_0 = this.class2489_0;
                list_0.AddRange(this.class2491_0.list_0.Where((PointOfShape pointOfShape) => pointOfShape.DrawObject == pointOfShape_1.DrawObject));
            }
        }

        [CompilerGenerated]
        private sealed class Class2497
        {
            public double double_0;

            public List<CloseShapeTool> list_0;

            public List<PointOfShape> list_1;

            public UnitPoint unitPoint_0;

            public CommonEnums.eShapePoints eShapePoints_0;

            public double double_1;

            public void method_0(IDrawObject idrawObject_0)
            {
                if (idrawObject_0.IsCloseShape)
                {
                    list_0.Add(CreateCloseShapeFromDrawObject(idrawObject_0));
                }
                else if (idrawObject_0.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(idrawObject_0.ShapeParam.Points[0], idrawObject_0.ShapeParam.Points[1]) != 0.0)
                {
                    smethod_8(list_1, idrawObject_0.Clone());
                }
            }

            public bool method_1(PointOfShape pointOfShape_0)
            {
                if (pointOfShape_0.PointOfObject.IsConnected(unitPoint_0, double_0) && pointOfShape_0.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                {
                    return pointOfShape_0.WhichPoint == CommonEnums.eShapePoints.End;
                }
                return false;
            }
        }

        [CompilerGenerated]
        private sealed class Class2499
        {
            public Class2497 class2497_0;

            public IDrawObject idrawObject_0;

            public bool method_0(PointOfShape pointOfShape_0)
            {
                return pointOfShape_0.DrawObject == idrawObject_0;
            }
        }

        [CompilerGenerated]
        private sealed class Class2500
        {
            public Class2499 class2499_0;

            public Class2497 class2497_0;

            public List<PointOfShape> list_0;

            public PointOfShape pointOfShape_0;

            public UnitPoint unitPoint_0;

            public List<PointOfShape> list_1;

            public PointOfShape pointOfShape_1;

            public UnitPoint unitPoint_1;

            public bool method_0(PointOfShape pointOfShape_2)
            {
                return pointOfShape_2.DrawObject == pointOfShape_0.DrawObject;
            }

            public bool method_1(PointOfShape pointOfShape_2)
            {
                return pointOfShape_2.PointOfObject.IsConnected(unitPoint_0, class2497_0.double_0);
            }
        }

        [CompilerGenerated]
        private sealed class Class2502
        {
            private sealed class Class2503
            {
                public Class2502 class2502_0;

                public Class2500 class2500_0;

                public Class2499 class2499_0;

                public Class2497 class2497_0;

                public PointOfShape pointOfShape_0;

                public bool method_0(PointOfShape pointOfShape_1)
                {
                    return pointOfShape_1.DrawObject == pointOfShape_0.DrawObject;
                }
            }

            public Class2500 class2500_0;

            public Class2499 class2499_0;

            public Class2497 class2497_0;

            public PointOfShape pointOfShape_0;

            public List<PointOfShape> list_0;

            public bool method_0(PointOfShape pointOfShape_1)
            {
                return pointOfShape_1.PointOfObject.IsConnected(pointOfShape_0.PointOfObject, class2497_0.double_0);
            }

            public void method_1(PointOfShape pointOfShape_1)
            {
                Class2500 class2500_0 = this.class2500_0;
                Class2499 class2499_0 = this.class2499_0;
                Class2497 class2497_0 = this.class2497_0;
                list_0.AddRange(this.class2500_0.list_0.Where((PointOfShape pointOfShape) => pointOfShape.DrawObject == pointOfShape_1.DrawObject));
            }
        }

        [CompilerGenerated]
        private sealed class Class2506
        {
            private sealed class Class2507
            {
                public Class2506 class2506_0;

                public Class2497 class2497_0;

                public List<PointOfShape> list_0;

                public void method_0(IDrawObject idrawObject_0)
                {
                    if (!idrawObject_0.IsCloseShape)
                    {
                        smethod_8(list_0, idrawObject_0);
                    }
                }
            }

            public Class2497 class2497_0;

            public List<IShapeParameter> list_0;

            public bool method_0(CloseShapeTool closeShapeTool_0)
            {
                Class2497 class2497_0 = this.class2497_0;
                List<PointOfShape> list_0 = new();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
                {
                    if (!idrawObject_0.IsCloseShape)
                    {
                        smethod_8(list_0, idrawObject_0);
                    }
                });
                if (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count == 1 && closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape)
                {
                    return false;
                }
                return HitUtil.IsShapeSelfIntersectsForAllExtended(closeShapeTool_0.LineCurvesLight, ref this.list_0, this.class2497_0.double_1);
            }
        }

        private object _geomSyncLock = new();

        [ProtoMember(8, AsReference = true)]
        private LeadPoint mLeadPoint;

        [NonSerialized]
        private List<IShapeParameter> mLineCurvesParameters = new();

        [NonSerialized]
        private RectangleF mBoundingBox = RectangleF.Null;

        [NonSerialized]
        private UnitPoint mCenter = UnitPoint.Null;

        [NonSerialized]
        private double mArea = double.PositiveInfinity;

        [NonSerialized]
        private CanvasContour analysisContour;

        [NonSerialized]
        private Dictionary<double, ContourRegion> analysisRegions;

        [NonSerialized]
        private List<UnitPoint> mPolylinePoints = new();

        [NonSerialized]
        private List<UnitPoint> _mPolylinePointsAll = new();

        [NonSerialized]
        private List<IShapeParameter> mLinesCurvesList = new();

        [NonSerialized]
        private List<IShapeParameter> mLinesCurvesLightList = new();

        [NonSerialized]
        private List<Edge> mEdges = new();

        public List<IShapeParameter> LineCurvesParameters
        {
            get
            {
                if (mLineCurvesParameters == null)
                {
                    mLineCurvesParameters = new List<IShapeParameter>();
                }
                if (mLineCurvesParameters.Count == 0)
                {
                    mLineCurvesParameters.AddRange(smethod_13(CloseShapeParam.DrawingObjects));
                }
                return mLineCurvesParameters;
            }
            set
            {
                mLineCurvesParameters = value;
            }
        }

        public LeadPoint LeadPoint
        {
            get
            {
                return mLeadPoint;
            }
            set
            {
                if (value != null && value.CamShape != null)
                {
                    value.CamShape.CAMShapeParam.SetDirty(isDirty: true);
                }
                else if (mLeadPoint != null && mLeadPoint.CamShape != null)
                {
                    mLeadPoint.CamShape.CAMShapeParam.SetDirty(isDirty: true);
                }
                mLeadPoint = value;
            }
        }

        public CloseShapeParameter CloseShapeParam => (CloseShapeParameter)ShapeParam;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.ClosedShape;

        public override int MaxDrawingPoints => -1;

        public override bool IsCloseShape => true;

        public bool IsOuterShape
        {
            get
            {
                return isOuterShape;
            }
            set
            {
                isOuterShape = value;
            }
        }

        public bool IsTopBevelDirty
        {
            get
            {
                return mIsTopBevelDirty;
            }
            set
            {
                mIsTopBevelDirty = value;
                ShapeParam.SetDirty(isDirty: true);
            }
        }

        public bool IsBottomBevelDirty
        {
            get
            {
                return mIsBottomBevelDirty;
            }
            set
            {
                mIsBottomBevelDirty = value;
                ShapeParam.SetDirty(isDirty: true);
            }
        }

        public CloseShapeTool TopBevelCloseShape => method_8();

        public CloseShapeTool BottomBevelCloseShape => method_9();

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
                    mFirstShapePoint = CloseShapeParam.DrawingObjects[0].ShapeParam.Points[0];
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

        public bool IsCircle
        {
            get
            {
                if (IsCircleFlag == -1 && CloseShapeParam.DrawingObjects.Count > 0)
                {
                    mIsCircle = CloseShapeParam.DrawingObjects[0].ObjectType == CommonEnums.eShape.Circle;
                }
                return mIsCircle;
            }
        }

        public List<CAMShapeTool> Children => mChildren;

        public RectangleF CurrentLocation => BoundingBox;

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

        public List<IShapeParameter> LineCurves
        {
            get
            {
                if (mLinesCurvesList.Count == 0)
                {
                    mLinesCurvesList.AddRange(smethod_9(CloseShapeParam.DrawingObjects));
                }
                if (!_geometryOffset.IsZero)
                {
                    List<IShapeParameter> list = new();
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
                    mLinesCurvesLightList.AddRange(smethod_10(CloseShapeParam.DrawingObjects));
                }
                if (!_geometryOffset.IsZero)
                {
                    List<IShapeParameter> list = new();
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
                    mEdges.AddRange(smethod_11(GetPolylinePoints(isAllPoints: false)));
                }
                if (!_geometryOffset.IsZero)
                {
                    return mEdges.Select((Edge edge_0) => new Edge
                    {
                        StartPoint = new UnitPoint(edge_0.StartPoint.XWhole + _geometryOffset.XWhole, edge_0.StartPoint.YWhole + _geometryOffset.YWhole),
                        EndPoint = new UnitPoint(edge_0.EndPoint.XWhole + _geometryOffset.XWhole, edge_0.EndPoint.YWhole + _geometryOffset.YWhole)
                    }).ToList();
                }
                return mEdges;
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
                analysisRegions ??= new Dictionary<double, ContourRegion>();
                if (!analysisRegions.TryGetValue(tolerance, out ContourRegion region))
                {
                    analysisRegions.Add(tolerance, region = ShapeClippingHelper.CreateRegion(analysisContour, tolerance));
                }

                if (_geometryOffset.IsZero)
                {
                    return region;
                }

                return AffineTransformation.TranslationInstance(_geometryOffset.XWhole, -_geometryOffset.YWhole).Transform(region);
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

        public static CloseShapeTool GetClosedShape(CloseShapeParameter closeShapeParameter_0)
        {
            return new CloseShapeTool(closeShapeParameter_0);
        }

        protected override IDrawObject CloneMembers()
        {
            CloseShapeParameter closeShapeParameter_0 = new();
            CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                IDrawObject item = idrawObject_0.Clone();
                closeShapeParameter_0.DrawingObjects.Add(item);
            });
            closeShapeParameter_0.OriginalDrawingObjectMapping = new Dictionary<int, string>();
            for (int num = 0; num < closeShapeParameter_0.DrawingObjects.Count; num++)
            {
                IDrawObject drawObject = closeShapeParameter_0.DrawingObjects[num];
                if (!closeShapeParameter_0.OriginalDrawingObjectMapping.ContainsKey(num))
                {
                    closeShapeParameter_0.OriginalDrawingObjectMapping.Add(num, drawObject.Id);
                }
            }
            CloseShapeTool closeShapeTool = new(closeShapeParameter_0);
            closeShapeTool.IsOuterShape = IsOuterShape;
            closeShapeTool.BoundingArea = BoundingArea;
            closeShapeTool.CenterOfGravityPoint = CenterOfGravityPoint - GeometryOffset;
            closeShapeTool.GeometryOffset = GeometryOffset;
            closeShapeTool.CloseShapeCuttingSequence = (mCloseShapeCuttingSequence == null) ? null : mCloseShapeCuttingSequence.Clone();
            return closeShapeTool;
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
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
            return ScreenUtils.smethod_4(PolylinePoints);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            PolyLineTool polyLine = GetPolyLine();
            return polyLine.GetPointInShape(canvas, point);
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            if (canvas == null)
            {
                throw new ArgumentNullException("canvas");
            }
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
            List<UnitPoint> list = new();
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                List<UnitPoint> list2 = new(CloseShapeParam.DrawingObjects[i].GetPolylinePoints(isAllPoints));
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
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                List<UnitPoint> list2 = new(CloseShapeParam.DrawingObjects[i].GetPolyLinePointsForDirection());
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
            CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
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

        public override Entity GetDXFEntity()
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
            CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.GetGCodeEntity(sr, hasBevelLead);
            });
        }

        public bool IsPointOnOrInside(UnitPoint unitPoint_0, bool bool_0, double double_0 = 0.0001)
        {
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = CloseShapeParam.DrawingObjects[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveTool curveTool = (CurveTool)drawObject;
                            if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint_0, double_0, curveTool.CurveParam.Direction))
                            {
                                return true;
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint_0, double_0))
                            {
                                return true;
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleTool circleTool = (CircleTool)drawObject;
                            if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint_0, double_0))
                            {
                                return true;
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject;
                            if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle, arcTool.ArcParam.EndAngle, unitPoint_0, double_0))
                            {
                                return true;
                            }
                            continue;
                        }
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(bool_0);
                List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool_0: true);
                if (lines.Cast<LineTool>().Any((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, double_0)))
                {
                    return true;
                }
            }
            return IsPointInside(unitPoint_0, bool_0);
        }

        public bool IsPointOn(UnitPoint unitPoint_0, bool bool_0, double double_0 = 0.001)
        {
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = CloseShapeParam.DrawingObjects[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveTool curveTool = (CurveTool)drawObject;
                            if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint_0, double_0, curveTool.CurveParam.Direction))
                            {
                                return true;
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint_0, double_0))
                            {
                                return true;
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleTool circleTool = (CircleTool)drawObject;
                            if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint_0, double_0))
                            {
                                return true;
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject;
                            if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle.RoundToThreePrecision(), arcTool.ArcParam.EndAngle.RoundToThreePrecision(), unitPoint_0, double_0))
                            {
                                return true;
                            }
                            continue;
                        }
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(bool_0);
                List<IDrawObject> lines = PolyLineTool.GetLines(polylinePoints, bool_0: true);
                if (lines.Cast<LineTool>().Any((LineTool lineTool_0) => LineHelper.IsPointInLine(lineTool_0.LineParam.StartPoint, lineTool_0.LineParam.EndPoint, unitPoint_0, double_0)))
                {
                    return true;
                }
            }
            return false;
        }

        public UnitPoint GetExactPointOnShapeBorder(UnitPoint unitPoint_0, bool bool_0, ref double double_0, double double_1 = 0.001, bool bool_1 = false)
        {
            for (int i = 0; i < CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = CloseShapeParam.DrawingObjects[i];
                if (bool_1 && !drawObject.OperationMode.IsApplicableForCutting())
                {
                    continue;
                }
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveTool curveTool = (CurveTool)drawObject;
                            if (ArcHelper.IsPointInCurve(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, curveTool.CurveParam.StartAngle, curveTool.CurveParam.EndAngle, unitPoint_0, double_1, curveTool.CurveParam.Direction))
                            {
                                double num2 = LineHelper.LineAngleR(curveTool.CurveParam.CenterPoint, unitPoint_0, 0.0);
                                double_0 = ConversionHelper.RadiansToDegrees(num2);
                                return CircleHelper.PointOnCircle(curveTool.CurveParam.CenterPoint, curveTool.CurveParam.Radius, num2);
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineTool lineTool = (LineTool)drawObject;
                            if (LineHelper.IsPointInLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint_0, double_1))
                            {
                                double_0 = ConversionHelper.RadiansToDegrees(lineTool.LineParam.Angle);
                                return LineHelper.NearestPointOnLine(lineTool.LineParam.StartPoint, lineTool.LineParam.EndPoint, unitPoint_0, bool_0: false);
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleTool circleTool = (CircleTool)drawObject;
                            if (CircleHelper.IsPointInCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, unitPoint_0, double_1))
                            {
                                double num = LineHelper.LineAngleR(circleTool.CircleParam.CenterPoint, unitPoint_0, 0.0);
                                double_0 = ConversionHelper.RadiansToDegrees(num);
                                return CircleHelper.PointOnCircle(circleTool.CircleParam.CenterPoint, circleTool.CircleParam.Radius, num);
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcTool arcTool = (ArcTool)drawObject;
                            if (ArcHelper.IsPointInArc(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, arcTool.ArcParam.StartAngle.RoundToThreePrecision(), arcTool.ArcParam.EndAngle.RoundToThreePrecision(), unitPoint_0, double_1))
                            {
                                double num3 = LineHelper.LineAngleR(arcTool.ArcParam.CenterPoint, unitPoint_0, 0.0);
                                double_0 = ConversionHelper.RadiansToDegrees(num3);
                                return CircleHelper.PointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, num3);
                            }
                            continue;
                        }
                    case CommonEnums.eShape.Ellipse:
                        {
                            EllipseTool ellipseTool = (EllipseTool)drawObject;
                            UnitPoint[] polylinePoints = ellipseTool.GetPolylinePoints(bool_0);
                            for (int j = 0; j < polylinePoints.Count() - 1; j++)
                            {
                                if (LineHelper.IsPointInLine(polylinePoints[j], polylinePoints[j + 1], unitPoint_0, double_1))
                                {
                                    double_0 = LineHelper.LineAngle(ellipseTool.EllipseParam.CenterPoint, unitPoint_0);
                                    return LineHelper.NearestPointOnLine(polylinePoints[j], polylinePoints[j + 1], unitPoint_0, bool_0: false);
                                }
                            }
                            continue;
                        }
                }
                UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(bool_0);
                for (int k = 0; k < polylinePoints2.Count() - 1; k++)
                {
                    if (LineHelper.IsPointInLine(polylinePoints2[k], polylinePoints2[k + 1], unitPoint_0, double_1))
                    {
                        double_0 = LineHelper.LineAngle(polylinePoints2[k], polylinePoints2[k + 1]);
                        return LineHelper.NearestPointOnLine(polylinePoints2[k], polylinePoints2[k + 1], unitPoint_0, bool_0: false);
                    }
                }
            }
            return UnitPoint.Empty;
        }

        public bool IsPointOnOrInside(UnitPoint unitPoint_0)
        {
            return IsPointOnOrInside(unitPoint_0, bool_0: false);
        }

        public bool IsPointInside(UnitPoint unitPoint_0)
        {
            return IsPointInside(unitPoint_0, bool_0: false);
        }

        public bool IsPointInside(UnitPoint unitPoint_0, bool bool_0)
        {
            if (CloseShapeParam.DrawingObjects.Count == 1 && CloseShapeParam.DrawingObjects.First() is CircleTool)
            {
                CircleTool circleTool = CloseShapeParam.DrawingObjects.First() as CircleTool;
                return CircleHelper.IsPointInsideCircle(circleTool.CircleParam, unitPoint_0);
            }
            return IsPointInsideContour(unitPoint_0);
        }

        public bool IsLeadPointValid(UnitPoint unitPoint_0, bool bool_0)
        {
            return IsLeadPointValid(unitPoint_0, bool_0, bool_1: false);
        }

        public bool IsLeadPointValid(UnitPoint unitPoint_0, bool bool_0, bool bool_1)
        {
            if (CloseShapeParam.DrawingObjects.Count == 1 && CloseShapeParam.DrawingObjects.First() is CircleTool)
            {
                CircleTool circleTool = CloseShapeParam.DrawingObjects.First() as CircleTool;
                bool flag = CircleHelper.IsPointInsideCircle(circleTool.CircleParam, unitPoint_0);
                if (bool_0)
                {
                    if (flag)
                    {
                        return false;
                    }
                    return true;
                }
                if (flag)
                {
                    return true;
                }
                return false;
            }
            ContourRelation intersectionDetail = method_0(unitPoint_0);
            if (bool_0)
            {
                if (intersectionDetail != ContourRelation.Disjoint)
                {
                    return false;
                }
                return true;
            }
            if (intersectionDetail == ContourRelation.Contains)
            {
                return true;
            }
            return false;
        }

        private ContourRelation method_0(UnitPoint unitPoint_0)
        {
            lock (this)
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

        public bool IsPointInsideExtended(UnitPoint unitPoint_0)
        {
            return IsPointInsideUsingRayCast(unitPoint_0);
        }

        public bool IsPointInsideUsingRayCast(UnitPoint unitPoint_0, RayCastScanType rayCastScanType_0 = RayCastScanType.Vertical)
        {
            double tolerance = CommonConstants.LineIntersectionTolerance;
            UnitPoint p = rayCastScanType_0 switch
            {
                RayCastScanType.Diagonal => new UnitPoint(BoundingBox.Left - 10.0, BoundingBox.Top - 10.0),
                RayCastScanType.Vertical => new UnitPoint(unitPoint_0.XWhole, BoundingBox.Top - 10.0),
                RayCastScanType.Horizontal => new UnitPoint(BoundingBox.Left - 10.0, unitPoint_0.YWhole),
                _ => new UnitPoint(0.0, 0.0),
            };
            LightLineParameter lightLineParameter = new(p, unitPoint_0);
            List<UnitPoint> list = new();
            UnitPoint iP = default;
            UnitPoint iP2 = default;
            if (IsCircle)
            {
                UnitPoint ciP = default;
                UnitPoint ciP2 = default;
                CircleParameter circle = CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
                return ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(circle, lightLineParameter, tolerance, ref iP, ref iP2, ref ciP, ref ciP2) switch
                {
                    0 => false,
                    1 => true,
                    _ => false,
                };
            }
            List<IShapeParameter> lineCurvesLight = LineCurvesLight;
            foreach (IShapeParameter item in lineCurvesLight)
            {
                if (item is LightCurveParameter)
                {
                    LightCurveParameter curve = item as LightCurveParameter;
                    int num = ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, lightLineParameter, tolerance, ref iP, ref iP2);
                    if (num != 0 && num != 2 && num == 1)
                    {
                        list.Add(iP);
                    }
                }
                else if (item is LightLineParameter)
                {
                    LightLineParameter lightLineParameter2 = item as LightLineParameter;
                    switch (ShapeIntersectionHelperExtended.LineLineIntersectionExtended(lightLineParameter2, lightLineParameter, tolerance, ref iP))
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

        public bool IsPointInsideContour(UnitPoint unitPoint_0)
        {
            lock (this)
            {
                if (!CurrentLocation.Contains(new PointF(unitPoint_0.XWhole, unitPoint_0.YWhole)))
                {
                    return false;
                }
                Avalonia.Point point = new(Math.Round(unitPoint_0.XWhole, 6), Math.Round(-unitPoint_0.YWhole, 6));
                return ShapeClippingHelper.ContainsPoint(GetContourRegion(0.001), point, boundaryTolerance: 0.01);
            }
        }

        public bool IsIntersectWithAndSetParent(CloseShapeTool closeShapeTool_0, CAMShapeToolOptions camshapeToolOptions_0 = null)
        {
            switch (CompareContour(closeShapeTool_0))
            {
                case ContourRelation.Overlaps:
                    if (smethod_3(this, closeShapeTool_0))
                    {
                        closeShapeTool_0.mlstParentObjects.Add(this);
                        if (camshapeToolOptions_0 != null)
                        {
                            camshapeToolOptions_0.IsSelfIntersectionFound = true;
                        }
                    }
                    return true;
                case ContourRelation.Contains:
                    closeShapeTool_0.mlstParentObjects.Add(this);
                    return false;
                default:
                    return false;
            }
        }

        private static bool smethod_3(CloseShapeTool closeShapeTool_0, CloseShapeTool closeShapeTool_1)
        {
            IDrawObject drawObject = null;
            IDrawObject objB = null;
            if (!closeShapeTool_0.mlstParentObjects.IsNullOrEmpty())
            {
                drawObject = closeShapeTool_0.mlstParentObjects.First();
            }
            if (!closeShapeTool_1.mlstParentObjects.IsNullOrEmpty())
            {
                objB = closeShapeTool_1.mlstParentObjects.First();
            }
            if (drawObject != null && ReferenceEquals(drawObject, objB))
            {
                return true;
            }
            return false;
        }

        public bool IsIntersectWith(CloseShapeTool closeShapeTool_0)
        {
            UnitPoint unitPoint = default;
            UnitPoint unitPoint2 = default;
            bool flag = false;
            bool flag2 = false;
            PolyLineTool polyLine = GetPolyLine();
            UnitPoint[] points = polyLine.ShapeParam.Points;
            PolyLineTool polyLine2 = closeShapeTool_0.GetPolyLine();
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

        private double method_1()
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

        public override double Area()
        {
            if (CloseShapeParam.DrawingObjects.Count != 1)
            {
                return method_1();
            }
            return CloseShapeParam.DrawingObjects[0].Area();
        }

        public override UnitPoint Minimum()
        {
            return CloseShapeParam.DrawingObjects.Min((IDrawObject idrawObject_0) => idrawObject_0.Minimum());
        }

        public override UnitPoint Maximum()
        {
            return CloseShapeParam.DrawingObjects.Max((IDrawObject idrawObject_0) => idrawObject_0.Maximum());
        }

        public double GetNetArea()
        {
            if (CloseShapeParam.DrawingObjects.Count != 1)
            {
                return method_2();
            }
            return CloseShapeParam.DrawingObjects[0].Area();
        }

        private double method_2()
        {
            List<IDrawObject> drawingObjects = CloseShapeParam.DrawingObjects;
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
            if (CloseShapeParam.DrawingObjects.Count != 1)
            {
                return method_3();
            }
            return CloseShapeParam.DrawingObjects[0].CenterOfGravity();
        }

        public static CloseShapeTool CreateCloseShapeFromDrawObject(IDrawObject idrawObject_0)
        {
            CloseShapeParameter closeShapeParameter = new();
            closeShapeParameter.DrawingObjects.Add(idrawObject_0);
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.eShape.ClosedShape, closeShapeParameter);
            closeShapeTool.OperationMode = idrawObject_0.OperationMode;
            return closeShapeTool;
        }

        public static CloseShapeTool CreateCloseShapeFromShapes(List<IDrawObject> list_0)
        {
            if (list_0.Count == 0)
            {
                return null;
            }
            CloseShapeParameter closeShapeParameter_0 = new();
            list_0.ForEach((IDrawObject idrawObject_0) =>
            {
                IDrawObject drawObject = idrawObject_0.Clone();
                drawObject.Id = idrawObject_0.Id;
                closeShapeParameter_0.DrawingObjects.Add(drawObject);
            });
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.eShape.ClosedShape, closeShapeParameter_0);
            closeShapeTool.OperationMode = list_0[0].OperationMode;
            closeShapeTool.MarkingGroupId = list_0[0].MarkingGroupId;
            return closeShapeTool;
        }

        public static CloseShapeTool CreateCloseShapeFromShapes(bool bool_0, List<IDrawObject> list_0)
        {
            if (list_0.Count == 0)
            {
                return null;
            }
            CloseShapeParameter closeShapeParameter_0 = new();
            if (bool_0)
            {
                list_0.ForEach((IDrawObject idrawObject_0) =>
                {
                    IDrawObject drawObject = idrawObject_0.Clone();
                    drawObject.Id = idrawObject_0.Id;
                    closeShapeParameter_0.DrawingObjects.Add(drawObject);
                });
            }
            else
            {
                closeShapeParameter_0.DrawingObjects.AddRange(list_0.ToList());
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.eShape.ClosedShape, closeShapeParameter_0);
            closeShapeTool.OperationMode = list_0[0].OperationMode;
            return closeShapeTool;
        }

        public static CloseShapeTool CreateCloseShapeFromShapes(List<IDrawObject> list_0, bool bool_0)
        {
            if (!bool_0)
            {
                return CreateCloseShapeFromShapes(list_0);
            }
            if (list_0.Count == 0)
            {
                return null;
            }
            CloseShapeParameter closeShapeParameter = new();
            List<IDrawObject> collection = list_0.CloneWithSameId();
            closeShapeParameter.DrawingObjects.AddRange(collection);
            CloseShapeTool closeShapeTool = (CloseShapeTool)ShapeFactory.CreateShape(CommonEnums.eShape.ClosedShape, closeShapeParameter);
            closeShapeTool.OperationMode = list_0[0].OperationMode;
            return closeShapeTool;
        }

        internal static List<CloseShapeTool> CreateCloseShapesFromContours(IEnumerable<List<UnitPoint>> contours, float simplifyTolerance = 0)
        {
            List<CloseShapeTool> shapes = new();
            foreach (List<UnitPoint> contour in contours)
            {
                List<UnitPoint> points = contour;
                if (simplifyTolerance > 0)
                {
                    UnitPoint origin = contour[0];
                    List<UnitPoint> relativePoints = contour.Select(point => point - origin).ToList();
                    List<UnitPoint> simplified = FPSimplifyHelper.Simplify(relativePoints, simplifyTolerance).Select(point => point + origin).ToList();
                    if (simplified.Count >= 4)
                    {
                        points = simplified;
                    }
                }

                PolyLineTool polyline = PolyLineTool.GetPolyLine(points.ToArray());
                shapes.Add(CreateCloseShapeFromShapes([polyline]));
            }
            return shapes;
        }

        public static List<CloseShapeTool> GetClosedShapes(List<IDrawObject> list_0)
        {
            Configuration configuration = Configuration.GetConfiguration();
            return smethod_5(list_0, configuration.ToleranceValue);
        }

        public static List<CloseShapeTool> GetClosedShapes(List<IDrawObject> list_0, double double_0, ref List<IShapeParameter> list_1)
        {
            list_0 = list_0.Where((IDrawObject drawObject4) => drawObject4.OperationMode.Mode != CommonEnums.eOperationMode.Marking).ToList();
            list_0 = list_0.Where((IDrawObject drawObject4) => drawObject4.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape).ToList();
            list_0 = list_0.Where((IDrawObject drawObject4) => drawObject4.ObjectType != CommonEnums.eShape.Dimension).ToList();
            list_0 = list_0.Where((IDrawObject drawObject4) => drawObject4.ObjectType != CommonEnums.eShape.Insert).ToList();
            list_0 = list_0.Where((IDrawObject drawObject4) => drawObject4.ObjectType != CommonEnums.eShape.MText).ToList();
            List<CloseShapeTool> list_2 = new();
            List<IDrawObject> list = new();
            list.AddRange(list_0);
            for (int num = 0; num < list_0.Count; num++)
            {
                IDrawObject drawObject = list_0[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Arc3:
                        {
                            Arc3Parameter arc3Parameter = (Arc3Parameter)drawObject.ShapeParam;
                            list_0[num] = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, arc3Parameter.GetCurveParameter());
                            list_0[num].ShapeParam.OriginalDrawing = list[num];
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            CurveParameter shapeParam = new(arcParameter.CenterPoint, arcParameter.Radius, arcParameter.StartPoint, arcParameter.EndPoint, arcParameter.Direction);
                            list_0[num] = ShapeFactory.CreateShape(CommonEnums.eShape.Curve, shapeParam);
                            list_0[num].ShapeParam.OriginalDrawing = list[num];
                            break;
                        }
                }
            }
            List<PointOfShape> list_3 = new();
            list_0.ForEach((IDrawObject drawObject4) =>
            {
                if (drawObject4.IsCloseShape)
                {
                    list_2.Add(CreateCloseShapeFromDrawObject(drawObject4));
                }
                else if (drawObject4.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(drawObject4.ShapeParam.Points[0], drawObject4.ShapeParam.Points[1]) != 0.0)
                {
                    smethod_8(list_3, drawObject4);
                }
            });
            IDrawObject drawObject2 = null;
            UnitPoint unitPoint_0 = UnitPoint.Empty;
            CommonEnums.eShapePoints eShapePoints = CommonEnums.eShapePoints.Start;
            CloseShapeTool closeShapeTool = null;
            while (list_3.Count > 0)
            {
                if (drawObject2 == null)
                {
                    drawObject2 = list_3[0].DrawObject;
                    unitPoint_0 = list_3[0].PointOfObject;
                    eShapePoints = list_3[0].WhichPoint;
                    list_3.RemoveAt(0);
                    closeShapeTool = CreateCloseShapeFromDrawObject(drawObject2);
                    list_2.Add(closeShapeTool);
                }
                int num2 = list_3.FindIndex((PointOfShape pointOfShape_0) => pointOfShape_0.PointOfObject.IsConnected(unitPoint_0));
                if (num2 == -1)
                {
                    List<ShapeHelper.VertexConnection2> points = new();
                    for (int num3 = 0; num3 < list_3.Count; num3++)
                    {
                        PointOfShape pointOfShape = list_3[num3];
                        double double_1 = double.NaN;
                        if (pointOfShape.PointOfObject.IsConnected(unitPoint_0, double_0, ref double_1))
                        {
                            points.Add(new ShapeHelper.VertexConnection2
                            {
                                Index = num3,
                                Distance = double_1
                            });
                        }
                    }
                    ShapeHelper.VertexConnection2 vertexConnection = points.FirstOrDefault((ShapeHelper.VertexConnection2 vertexConnection2_0) => vertexConnection2_0.Distance == points.Min((ShapeHelper.VertexConnection2 vertexConnection2) => vertexConnection2.Distance));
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
                    int num4 = list_3.FindIndex((PointOfShape pointOfShape_0) => pointOfShape_0.DrawObject == idrawObject_0);
                    if (num4 < 0)
                    {
                        drawObject2 = null;
                        continue;
                    }
                    closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, idrawObject_0);
                    PointOfShape pointOfShape2 = list_3[num4];
                    drawObject2 = pointOfShape2.DrawObject;
                    unitPoint_0 = pointOfShape2.PointOfObject;
                    list_3.Remove(pointOfShape2);
                }
                else
                {
                    if (!list_1.Contains(drawObject2.ShapeParam))
                    {
                        list_1.Add(drawObject2.ShapeParam);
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
            List<IShapeParameter> list_4 = new();
            int num5 = list_2.FindIndex((CloseShapeTool closeShapeTool_0) =>
            {
                List<PointOfShape> list_5 = new();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject drawObject4) =>
                {
                    if (!drawObject4.IsCloseShape)
                    {
                        smethod_8(list_5, drawObject4);
                    }
                });
                return (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count != 1 || !closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape) && HitUtil.IsShapeSelfIntersectsForAllExtended(closeShapeTool_0.GetLineCurvesLightWeightWithoutOrder(), ref list_4, double_0);
            });
            if (num5 >= 0)
            {
                list_1 = list_4;
                Tracing.WriteLine(101, ">>>  Self Intersect ");
                return new List<CloseShapeTool>();
            }
            foreach (CloseShapeTool item in list_2)
            {
                for (int num6 = 0; num6 < item.CloseShapeParam.DrawingObjects.Count; num6++)
                {
                    IDrawObject drawObject3 = item.CloseShapeParam.DrawingObjects[num6];
                    if (drawObject3.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject3.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        item.CloseShapeParam.DrawingObjects[num6] = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
                    }
                }
            }
            return list_2;
        }

        public static List<CloseShapeTool> GetClosedShapes(List<IDrawObject> list_0, double double_0)
        {
            return smethod_5(list_0, double_0);
        }

        private static List<CloseShapeTool> smethod_5(List<IDrawObject> list_0, double double_0)
        {
            return GetClosedShape(list_0, double_0, bool_0: false, bool_1: false);
        }

        public static List<CloseShapeTool> GetClosedShape(List<IDrawObject> list_0, double double_0, bool bool_0, bool bool_1)
        {
            double num = 0.1 * CommonConstants.MMScan;
            if (double_0 <= num)
            {
                double_0 = num;
            }
            double double_1 = CommonConstants.ConnectionTolerance;
            list_0 = list_0.ToList();
            for (int num2 = list_0.Count - 1; num2 >= 0; num2--)
            {
                IDrawObject drawObject = list_0[num2];
                if ((!bool_0 && drawObject.OperationMode.Mode == CommonEnums.eOperationMode.Marking) || (!bool_1 && drawObject.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape))
                {
                    list_0.RemoveAt(num2);
                }
                else
                {
                    switch (drawObject.ObjectType)
                    {
                        case CommonEnums.eShape.Arc3:
                            {
                                Arc3Tool arc3Tool = drawObject as Arc3Tool;
                                list_0[num2] = CurveTool.GetCurve(arc3Tool.Arc3Param.GetCurveParameter());
                                break;
                            }
                        case CommonEnums.eShape.Arc:
                            list_0[num2] = ArcHelper.ConvertArcToCurve(drawObject as ArcTool);
                            break;
                        case CommonEnums.eShape.Point:
                            list_0[num2] = (drawObject as PointTool).GetIDrawForCAM();
                            break;
                        case CommonEnums.eShape.Dimension:
                        case CommonEnums.eShape.Insert:
                        case CommonEnums.eShape.MText:
                            list_0.RemoveAt(num2);
                            break;
                    }
                }
            }
            Dictionary<int, PointOfShape> dictionary_0 = new();
            List<CloseShapeTool> list_1 = new();
            List<double[]> list = new();
            List<PointOfShape> list2 = new();
            int num3 = 0;
            foreach (IDrawObject item3 in list_0)
            {
                if (item3.IsCloseShape)
                {
                    list_1.Add(CreateCloseShapeFromDrawObject(item3));
                }
                else if (item3.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(item3.ShapeParam.Points[0], item3.ShapeParam.Points[1]) != 0.0)
                {
                    PointOfShape[] array = smethod_6(item3.Clone(), ++num3, ++num3);
                    PointOfShape pointOfShape = array[0];
                    list.Add(new double[2]
                    {
                        pointOfShape.PointOfObject.XWhole,
                        pointOfShape.PointOfObject.YWhole
                    });
                    list2.Add(pointOfShape);
                    dictionary_0.Add(pointOfShape.Id, pointOfShape);
                    PointOfShape pointOfShape2 = array[1];
                    list.Add(new double[2]
                    {
                        pointOfShape2.PointOfObject.XWhole,
                        pointOfShape2.PointOfObject.YWhole
                    });
                    list2.Add(pointOfShape2);
                    dictionary_0.Add(pointOfShape2.Id, pointOfShape2);
                }
            }
            IDrawObject drawObject2 = null;
            UnitPoint unitPoint = UnitPoint.Empty;
            CommonEnums.eShapePoints eShapePoints_0 = CommonEnums.eShapePoints.Start;
            CloseShapeTool closeShapeTool = null;
            bool flag = true;
            KDTree<double, PointOfShape> kDTree = null;
            if (dictionary_0.Count > 0)
            {
                kDTree = new KDTree<double, PointOfShape>(2, list.ToArray(), list2.ToArray(), PointHelper.L2Norm_Squared_Double, 0.0, 0.0);
            }
            while (dictionary_0.Count > 0)
            {
                if (drawObject2 == null)
                {
                    foreach (PointOfShape value in dictionary_0.Values)
                    {
                        if (value.DrawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
                        {
                            drawObject2 = value.DrawObject;
                            unitPoint = value.PointOfObject;
                            eShapePoints_0 = value.WhichPoint;
                            dictionary_0.Remove(value.Id);
                            break;
                        }
                    }
                    closeShapeTool = CreateCloseShapeFromDrawObject(drawObject2);
                    list_1.Add(closeShapeTool);
                }
                PointOfShape pointOfShape3 = null;
                int num4 = -1;
                int num5 = -1;
                if (kDTree != null)
                {
                    Tuple<double[], PointOfShape>[] array2 = kDTree.NearestNeighbors(new double[2] { unitPoint.XWhole, unitPoint.YWhole }, 10);
                    for (int i = 0; i < array2.Length; i++)
                    {
                        PointOfShape item = array2[i].Item2;
                        if (!dictionary_0.ContainsKey(item.Id))
                        {
                            continue;
                        }
                        double[] item2 = array2[i].Item1;
                        double num6 = PointHelper.Distance(unitPoint.XWhole, unitPoint.YWhole, item2[0], item2[1], bool_0: true);
                        if (num6 <= double_1)
                        {
                            if (num4 == -1)
                            {
                                num4 = i;
                            }
                            if (item.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop && item.WhichPoint == CommonEnums.eShapePoints.End)
                            {
                                pointOfShape3 = item;
                                break;
                            }
                        }
                        else if (num6 <= double_0 && num5 == -1)
                        {
                            num5 = i;
                        }
                    }
                    if (pointOfShape3 == null)
                    {
                        if (num4 > -1)
                        {
                            pointOfShape3 = array2[num4].Item2;
                        }
                        else if (num5 > -1)
                        {
                            pointOfShape3 = array2[num5].Item2;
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
                    dictionary_0.Remove(pointOfShape3.Id);
                    if (dictionary_0.Count == 0)
                    {
                        break;
                    }
                    if (!dictionary_0.ContainsKey(pointOfShape3.OtherReference.Id))
                    {
                        drawObject2 = null;
                        continue;
                    }
                    closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, drawObject3);
                    if (drawObject3.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                    {
                        List<PointOfShape> list_2 = (from pointOfShape5 in dictionary_0.Values.ToArray()
                                                     where pointOfShape5.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop
                                                     select pointOfShape5).ToList();
                        PointOfShape pointOfShape_0 = pointOfShape3.OtherReference;
                        UnitPoint unitPoint_0 = pointOfShape_0.PointOfObject;
                        list_2.RemoveAll((PointOfShape pointOfShape5) => pointOfShape5.DrawObject == pointOfShape_0.DrawObject);
                        dictionary_0.Remove(pointOfShape3.OtherReference.Id);
                        List<PointOfShape> list_3 = list_2.Where((PointOfShape pointOfShape5) => pointOfShape5.PointOfObject.IsConnected(unitPoint_0, double_1)).ToList();
                        List<PointOfShape> list3 = new();
                        int int_0;
                        for (int_0 = 0; int_0 < list_3.Count; int_0++)
                        {
                            list3.AddRange(list_2.Where((PointOfShape pointOfShape5) => pointOfShape5.DrawObject == list_3[int_0].DrawObject).ToList());
                        }
                        list3.ForEach((PointOfShape item3) =>
                        {
                            list_2.Remove(item3);
                        });
                        for (int num7 = 0; num7 < list3.Count; num7++)
                        {
                            PointOfShape pointOfShape_1 = list3[num7];
                            List<PointOfShape> list4 = list_2.Where((PointOfShape pointOfShape5) => pointOfShape5.PointOfObject.IsConnected(pointOfShape_1.PointOfObject, double_1)).ToList();
                            if (list4.Count == 0)
                            {
                                continue;
                            }
                            list4.ForEach((PointOfShape item3) =>
                            {
                                list_2.Remove(item3);
                            });
                            List<PointOfShape> list_4 = new();
                            list4.ForEach((PointOfShape pointOfShape5) =>
                            {
                                list_4.AddRange(list_2.Where((PointOfShape pointOfShape6) => pointOfShape6.DrawObject == pointOfShape5.DrawObject));
                            });
                            list_4.ForEach((PointOfShape item3) =>
                            {
                                list_2.Remove(item3);
                            });
                            list4.AddRange(list_4);
                            list3.AddRange(list4);
                            if (list_2.Count == 0)
                            {
                                break;
                            }
                        }
                        PointOfShape pointOfShape_2 = null;
                        List<UnitPoint> list5 = new();
                        list5.Add(unitPoint_0);
                        List<UnitPoint> list6 = list5;
                        list6.AddRange(list3.Select((PointOfShape pointOfShape5) => pointOfShape5.PointOfObject));
                        for (int num8 = 0; num8 < list3.Count; num8++)
                        {
                            PointOfShape pointOfShape_3 = list3[num8];
                            if (Enumerable.Count(list6, (UnitPoint unitPoint2) => unitPoint2.IsConnected(pointOfShape_3.PointOfObject, double_1)) <= 1)
                            {
                                pointOfShape_2 = pointOfShape_3;
                                list3.RemoveAll((PointOfShape pointOfShape5) => pointOfShape5.DrawObject == pointOfShape_3.DrawObject);
                                break;
                            }
                        }
                        UnitPoint unitPoint_1 = unitPoint_0;
                        for (int num9 = 0; num9 < list3.Count; num9++)
                        {
                            PointOfShape pointOfShape_4 = list3.FirstOrDefault((PointOfShape pointOfShape5) => pointOfShape5.PointOfObject.IsConnected(unitPoint_1, double_1) && pointOfShape5.WhichPoint == eShapePoints_0);
                            if (pointOfShape_4 == null)
                            {
                                pointOfShape_4 = list3.FirstOrDefault((PointOfShape pointOfShape5) => pointOfShape5.PointOfObject.IsConnected(unitPoint_1, double_1));
                                if (pointOfShape_4 == null)
                                {
                                    continue;
                                }
                            }
                            list3.Remove(pointOfShape_4);
                            PointOfShape pointOfShape4 = list3.FirstOrDefault((PointOfShape pointOfShape5) => pointOfShape5.DrawObject == pointOfShape_4.DrawObject);
                            if (pointOfShape4 != null)
                            {
                                unitPoint_1 = pointOfShape4.PointOfObject;
                                list3.Remove(pointOfShape4);
                                closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_4.DrawObject);
                            }
                            else
                            {
                                unitPoint_1 = pointOfShape_4.PointOfObject;
                            }
                            dictionary_0.Remove(pointOfShape_4.Id);
                            dictionary_0.Remove(pointOfShape_4.OtherReference.Id);
                            num9 = -1;
                        }
                        if (pointOfShape_2 == null)
                        {
                            drawObject2 = null;
                            continue;
                        }
                        List<PointOfShape> list7 = (from pointOfShape5 in dictionary_0.Values.ToArray()
                                                    where pointOfShape5.DrawObject == pointOfShape_2.DrawObject
                                                    select pointOfShape5).ToList();
                        list7.Remove(pointOfShape_2);
                        list7.ForEach((PointOfShape pointOfShape5) =>
                        {
                            dictionary_0.Remove(pointOfShape5.Id);
                        });
                        pointOfShape3.OtherReference = pointOfShape_2;
                        closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_2.DrawObject);
                    }
                    PointOfShape otherReference = pointOfShape3.OtherReference;
                    drawObject2 = otherReference.DrawObject;
                    unitPoint = otherReference.PointOfObject;
                    dictionary_0.Remove(otherReference.Id);
                    continue;
                }
                flag = false;
                break;
            }
            if (!flag)
            {
                return new List<CloseShapeTool>();
            }
            List<IShapeParameter> list_5 = new();
            int num10 = list_1.FindIndex((CloseShapeTool closeShapeTool_0) =>
            {
                List<PointOfShape> list_7 = new();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
                {
                    if (!idrawObject_0.IsCloseShape)
                    {
                        smethod_8(list_7, idrawObject_0);
                    }
                });
                return (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count != 1 || !closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape) && HitUtil.IsShapeSelfIntersectsForAllExtended(closeShapeTool_0.LineCurvesLight, ref list_5, double_0);
            });
            if (num10 >= 0)
            {
                Tracing.WriteLine(101, ">>>  Self Intersect ");
                return new List<CloseShapeTool>();
            }
            List<CircleTool> list_6 = new();
            list_1.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
                {
                    if (idrawObject_0.IsCloseShape && idrawObject_0 is CircleTool)
                    {
                        list_6.Add(idrawObject_0 as CircleTool);
                    }
                });
            });
            foreach (CloseShapeTool item4 in list_1)
            {
                for (int num11 = 0; num11 < item4.CloseShapeParam.DrawingObjects.Count; num11++)
                {
                    IDrawObject drawObject4 = item4.CloseShapeParam.DrawingObjects[num11];
                    if (drawObject4.ObjectType == CommonEnums.eShape.Curve)
                    {
                        item4.CloseShapeParam.DrawingObjects[num11] = ArcHelper.ConvertCurveToArc(drawObject4 as CurveTool);
                    }
                }
            }
            List<CloseShapeTool> list8 = list_1.Where((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects.Sum((IDrawObject idrawObject_0) => Utils.CalculatePerimeter(idrawObject_0)) < CommonConstants.MMScan).ToList();
            if (list8.Count > 0)
            {
                list8.ForEach((CloseShapeTool closeShapeTool_0) =>
                {
                    list_1.Remove(closeShapeTool_0);
                });
            }
            return list_1;
        }

        private static PointOfShape[] smethod_6(IDrawObject idrawObject_0, int int_0, int int_1)
        {
            PointOfShape pointOfShape = new();
            pointOfShape.Id = int_0;
            pointOfShape.DrawObject = idrawObject_0;
            pointOfShape.PointOfObject = ShapeHelper.GetStartPoint(idrawObject_0);
            pointOfShape.WhichPoint = CommonEnums.eShapePoints.Start;
            PointOfShape pointOfShape2 = pointOfShape;
            PointOfShape pointOfShape3 = new();
            pointOfShape3.Id = int_1;
            pointOfShape3.DrawObject = idrawObject_0;
            pointOfShape3.PointOfObject = ShapeHelper.GetEndPoint(idrawObject_0);
            pointOfShape3.WhichPoint = CommonEnums.eShapePoints.End;
            PointOfShape pointOfShape4 = pointOfShape2.OtherReference = pointOfShape3;
            pointOfShape4.OtherReference = pointOfShape2;
            return new PointOfShape[2] { pointOfShape2, pointOfShape4 };
        }

        public static List<CloseShapeTool> GetClosedShape(List<IDrawObject> list_0, double double_0, bool bool_0, bool bool_1, bool bool_2)
        {
            double double_1 = CommonConstants.ConnectionTolerance;
            if (!bool_0)
            {
                list_0 = list_0.Where((IDrawObject drawObject4) => drawObject4.OperationMode.Mode != CommonEnums.eOperationMode.Marking).ToList();
            }
            if (!bool_1)
            {
                list_0 = list_0.Where((IDrawObject drawObject4) => drawObject4.OperationMode.Mode != CommonEnums.eOperationMode.OpenShape).ToList();
            }
            list_0 = list_0.Where((IDrawObject drawObject4) => drawObject4.ObjectType != CommonEnums.eShape.Dimension).ToList();
            list_0 = list_0.Where((IDrawObject drawObject4) => drawObject4.ObjectType != CommonEnums.eShape.Insert).ToList();
            list_0 = list_0.Where((IDrawObject drawObject4) => drawObject4.ObjectType != CommonEnums.eShape.MText).ToList();
            List<CloseShapeTool> list_1 = new();
            for (int num = 0; num < list_0.Count; num++)
            {
                IDrawObject drawObject = list_0[num];
                if (drawObject.ObjectType == CommonEnums.eShape.Arc)
                {
                    list_0[num] = ArcHelper.ConvertArcToCurve(drawObject as ArcTool);
                }
            }
            List<PointOfShape> list_2 = new();
            list_0.ForEach((IDrawObject drawObject4) =>
            {
                if (drawObject4.IsCloseShape)
                {
                    list_1.Add(CreateCloseShapeFromDrawObject(drawObject4));
                }
                else if (drawObject4.ObjectType != CommonEnums.eShape.Line || PointHelper.Distance(drawObject4.ShapeParam.Points[0], drawObject4.ShapeParam.Points[1]) != 0.0)
                {
                    smethod_8(list_2, drawObject4.Clone());
                }
            });
            IDrawObject drawObject2 = null;
            UnitPoint unitPoint_0 = UnitPoint.Empty;
            CommonEnums.eShapePoints eShapePoints_0 = CommonEnums.eShapePoints.Start;
            CloseShapeTool closeShapeTool = null;
            bool flag = true;
            while (list_2.Count > 0)
            {
                if (drawObject2 == null)
                {
                    int num2 = -1;
                    while (num2 < list_2.Count - 1)
                    {
                        num2++;
                        if (list_2[num2].DrawObject.OperationMode.Mode != CommonEnums.eOperationMode.Loop)
                        {
                            break;
                        }
                    }
                    drawObject2 = list_2[num2].DrawObject;
                    unitPoint_0 = list_2[num2].PointOfObject;
                    eShapePoints_0 = list_2[num2].WhichPoint;
                    list_2.RemoveAt(num2);
                    closeShapeTool = CreateCloseShapeFromDrawObject(drawObject2);
                    list_1.Add(closeShapeTool);
                }
                int num3 = list_2.FindIndex((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double_1) && pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop && pointOfShape4.WhichPoint == CommonEnums.eShapePoints.End);
                int num4 = num3;
                if (num4 == -1)
                {
                    num4 = list_2.FindIndex((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_0, double_1));
                }
                if (num4 == -1)
                {
                    List<ShapeHelper.VertexConnection2> points = new();
                    for (int num5 = 0; num5 < list_2.Count; num5++)
                    {
                        PointOfShape pointOfShape = list_2[num5];
                        double double_2 = double.NaN;
                        if (pointOfShape.PointOfObject.IsConnected(unitPoint_0, double_0, ref double_2))
                        {
                            points.Add(new ShapeHelper.VertexConnection2
                            {
                                Index = num5,
                                Distance = double_2
                            });
                        }
                    }
                    ShapeHelper.VertexConnection2 vertexConnection = points.FirstOrDefault((ShapeHelper.VertexConnection2 vertexConnection2_0) => vertexConnection2_0.Distance == points.Min((ShapeHelper.VertexConnection2 vertexConnection2) => vertexConnection2.Distance));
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
                    int num6 = list_2.FindIndex((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == idrawObject_0);
                    if (num6 < 0)
                    {
                        drawObject2 = null;
                        continue;
                    }
                    closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, idrawObject_0);
                    if (idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.Loop)
                    {
                        List<PointOfShape> list_3 = list_2.Where((PointOfShape pointOfShape4) => pointOfShape4.DrawObject.OperationMode.Mode == CommonEnums.eOperationMode.Loop).ToList();
                        PointOfShape pointOfShape_0 = list_2[num6];
                        UnitPoint unitPoint_1 = pointOfShape_0.PointOfObject;
                        list_3.RemoveAll((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_0.DrawObject);
                        list_2.RemoveAt(num6);
                        List<PointOfShape> list_4 = list_3.Where((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_1, double_1)).ToList();
                        List<PointOfShape> list = new();
                        int int_0;
                        for (int_0 = 0; int_0 < list_4.Count; int_0++)
                        {
                            list.AddRange(list_3.Where((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == list_4[int_0].DrawObject).ToList());
                        }
                        list.ForEach((PointOfShape item) =>
                        {
                            list_3.Remove(item);
                        });
                        for (int num7 = 0; num7 < list.Count; num7++)
                        {
                            PointOfShape pointOfShape_1 = list[num7];
                            List<PointOfShape> list2 = list_3.Where((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(pointOfShape_1.PointOfObject, double_1)).ToList();
                            if (list2.Count == 0)
                            {
                                continue;
                            }
                            list2.ForEach((PointOfShape item) =>
                            {
                                list_3.Remove(item);
                            });
                            List<PointOfShape> list_5 = new();
                            list2.ForEach((PointOfShape pointOfShape4) =>
                            {
                                list_5.AddRange(list_3.Where((PointOfShape pointOfShape5) => pointOfShape5.DrawObject == pointOfShape4.DrawObject));
                            });
                            list_5.ForEach((PointOfShape item) =>
                            {
                                list_3.Remove(item);
                            });
                            list2.AddRange(list_5);
                            list.AddRange(list2);
                            if (list_3.Count == 0)
                            {
                                break;
                            }
                        }
                        PointOfShape pointOfShape_2 = null;
                        List<UnitPoint> list3 = new();
                        list3.Add(unitPoint_1);
                        List<UnitPoint> list4 = list3;
                        list4.AddRange(list.Select((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject));
                        for (int num8 = 0; num8 < list.Count; num8++)
                        {
                            PointOfShape pointOfShape_3 = list[num8];
                            if (Enumerable.Count(list4, (UnitPoint unitPoint) => unitPoint.IsConnected(pointOfShape_3.PointOfObject, double_1)) <= 1)
                            {
                                pointOfShape_2 = pointOfShape_3;
                                list.RemoveAll((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_3.DrawObject);
                                break;
                            }
                        }
                        UnitPoint unitPoint_2 = unitPoint_1;
                        for (int num9 = 0; num9 < list.Count; num9++)
                        {
                            PointOfShape pointOfShape_4 = list.FirstOrDefault((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double_1) && pointOfShape4.WhichPoint == eShapePoints_0);
                            if (pointOfShape_4 == null)
                            {
                                pointOfShape_4 = list.FirstOrDefault((PointOfShape pointOfShape4) => pointOfShape4.PointOfObject.IsConnected(unitPoint_2, double_1));
                                if (pointOfShape_4 == null)
                                {
                                    continue;
                                }
                            }
                            list.Remove(pointOfShape_4);
                            PointOfShape pointOfShape2 = list.FirstOrDefault((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
                            if (pointOfShape2 != null)
                            {
                                unitPoint_2 = pointOfShape2.PointOfObject;
                                list.Remove(pointOfShape2);
                                closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_4.DrawObject);
                            }
                            else
                            {
                                unitPoint_2 = pointOfShape_4.PointOfObject;
                            }
                            list_2.RemoveAll((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_4.DrawObject);
                            num9 = -1;
                        }
                        if (pointOfShape_2 == null)
                        {
                            drawObject2 = null;
                            continue;
                        }
                        List<PointOfShape> list5 = list_2.Where((PointOfShape pointOfShape4) => pointOfShape4.DrawObject == pointOfShape_2.DrawObject).ToList();
                        list5.Remove(pointOfShape_2);
                        list5.ForEach((PointOfShape item) =>
                        {
                            list_2.Remove(item);
                        });
                        num6 = list_2.IndexOf(pointOfShape_2);
                        closeShapeTool.CloseShapeParam.DrawingObjects.Insert(0, pointOfShape_2.DrawObject);
                    }
                    PointOfShape pointOfShape3 = list_2[num6];
                    drawObject2 = pointOfShape3.DrawObject;
                    unitPoint_0 = pointOfShape3.PointOfObject;
                    list_2.Remove(pointOfShape3);
                    continue;
                }
                flag = false;
                break;
            }
            if (!flag)
            {
                return new List<CloseShapeTool>();
            }
            if (bool_2)
            {
                List<IShapeParameter> list_6 = new();
                int num10 = list_1.FindIndex((CloseShapeTool closeShapeTool_0) =>
                {
                    List<PointOfShape> list_7 = new();
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.ForEach((IDrawObject drawObject4) =>
                    {
                        if (!drawObject4.IsCloseShape)
                        {
                            smethod_8(list_7, drawObject4);
                        }
                    });
                    return (closeShapeTool_0.CloseShapeParam.DrawingObjects.Count != 1 || !closeShapeTool_0.CloseShapeParam.DrawingObjects[0].IsCloseShape) && HitUtil.IsShapeSelfIntersectsForAllExtended(closeShapeTool_0.LineCurvesLight, ref list_6, double_0);
                });
                if (num10 >= 0)
                {
                    Tracing.WriteLine(101, ">>>  Self Intersect ");
                    return new List<CloseShapeTool>();
                }
            }
            foreach (CloseShapeTool item in list_1)
            {
                for (int num11 = 0; num11 < item.CloseShapeParam.DrawingObjects.Count; num11++)
                {
                    IDrawObject drawObject3 = item.CloseShapeParam.DrawingObjects[num11];
                    if (drawObject3.ObjectType == CommonEnums.eShape.Curve)
                    {
                        item.CloseShapeParam.DrawingObjects[num11] = ArcHelper.ConvertCurveToArc(drawObject3 as CurveTool);
                    }
                }
            }
            return list_1;
        }

        private static void smethod_8(List<PointOfShape> list_0, IDrawObject idrawObject_0)
        {
            PointOfShape pointOfShape = new();
            pointOfShape.DrawObject = idrawObject_0;
            pointOfShape.PointOfObject = ShapeHelper.GetStartPoint(idrawObject_0);
            pointOfShape.WhichPoint = CommonEnums.eShapePoints.Start;
            PointOfShape item = pointOfShape;
            list_0.Add(item);
            PointOfShape pointOfShape2 = new();
            pointOfShape2.DrawObject = idrawObject_0;
            pointOfShape2.PointOfObject = ShapeHelper.GetEndPoint(idrawObject_0);
            pointOfShape2.WhichPoint = CommonEnums.eShapePoints.End;
            PointOfShape item2 = pointOfShape2;
            list_0.Add(item2);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            List<UnitPoint> list = new();
            if (type == CommonEnums.eNearestPointType.NearestMidPoint)
            {
                list.AddRange(CloseShapeParam.DrawingObjects.Select((IDrawObject idrawObject_0) => idrawObject_0.GetNearestPointOnShape(referencePoint, type)));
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

            List<EndPointsInfo> endpoints = new();
            foreach (IDrawObject drawingObject in CloseShapeParam.DrawingObjects)
            {
                if (drawingObject?.GetEndPointsInfo() is { } childEndpoints)
                {
                    endpoints.AddRange(childEndpoints);
                }
            }
            return endpoints;
        }

        public CloseShapeTool Offset(double double_0, bool bool_0)
        {
            return Offset(bool_0, double_0, this);
        }

        public CloseShapeTool Offset(double double_0, bool bool_0, bool bool_1)
        {
            return Offset(bool_0, double_0, bool_1 ? (Clone() as CloseShapeTool) : this);
        }

        private CloseShapeTool Offset(bool bool_0, double double_0, CloseShapeTool closeShapeTool_0)
        {
            OffsetShape offsetShape = new();
            offsetShape.OffsetBy = double_0;
            offsetShape.OffsetInside = bool_0;
            offsetShape.CanResolveLoop = true;
            OffsetShape offsetShape_ = offsetShape;
            closeShapeTool_0 = ShapeHelper.OffsetCloseShapeQuick(closeShapeTool_0, offsetShape_);
            if (closeShapeTool_0 == null)
            {
                return null;
            }
            return closeShapeTool_0;
        }

        public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            if (!Offset(offsetBy, isInsideOffset, closeShape, closeShape.IsOuterShape, canResolveLoops))
            {
                CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShape);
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
            CloseShapeParam.DrawingObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.GetLXDEntity(list, pointOnShape);
            });
        }

        private bool Offset(double double_0, bool bool_0, CloseShapeTool closeShapeTool_0, bool bool_1, bool bool_2 = true)
        {
            OffsetShape offsetShape = new();
            offsetShape.OffsetBy = double_0;
            offsetShape.OffsetInside = bool_0;
            offsetShape.CanResolveLoop = bool_2;
            OffsetShape offsetShape_ = offsetShape;
            CloseShapeTool closeShapeTool_1 = (CloseShapeTool)closeShapeTool_0.Clone();
            ShapeHelper.OffsetCloseShape(ref closeShapeTool_1, offsetShape_);
            if (closeShapeTool_1 != null)
            {
                List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                for (int i = 0; i < drawingObjects.Count; i++)
                {
                    IDrawObject drawObject = drawingObjects[i];
                    if (drawObject.ObjectType == CommonEnums.eShape.Curve)
                    {
                        CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                        if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
                        {
                            curveParameter.ChangeParameterOrder();
                        }
                        IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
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

        private static IEnumerable<IShapeParameter> smethod_9(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IShapeParameter> list = new();
            List<IDrawObject> list2 = ienumerable_0.OrderByDescending((IDrawObject idrawObject_0) => idrawObject_0.Maximum().YWhole - idrawObject_0.Minimum().YWhole).ToList();
            for (int num = 0; num < list2.Count; num++)
            {
                IDrawObject drawObject = list2[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curve = (CurveParameter)drawObject.ShapeParam;
                            list.Add(CurveParameter.NewCurve(curve));
                            continue;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter line = (LineParameter)drawObject.ShapeParam;
                            list.Add(LineParameter.NewLine(line));
                            continue;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                            list.Add(CircleParameter.NewCircle(circleParameter));
                            continue;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            list.Add(arcParameter.GetCurveParameter());
                            continue;
                        }
                }
                UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> list3;
                if (polylinePoints[0].IsConnected(polylinePoints[polylinePoints.Length - 1]))
                {
                    list3 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
                    list3.Add(polylinePoints[0]);
                }
                else
                {
                    list3 = polylinePoints.Distinct().ToList();
                }
                IEnumerable<LineParameter> lines = LineParameter.GetLines(list3);
                list.AddRange(lines.Cast<IShapeParameter>());
            }
            return list;
        }

        private static IEnumerable<IShapeParameter> smethod_10(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IShapeParameter> list = new();
            List<IDrawObject> list2 = ienumerable_0.OrderByDescending((IDrawObject idrawObject_0) => idrawObject_0.Maximum().YWhole - idrawObject_0.Minimum().YWhole).ToList();
            for (int num = 0; num < list2.Count; num++)
            {
                IDrawObject drawObject = list2[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Spline:
                        {
                            UnitPoint[] polylinePoints3 = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> unitPoints = (!polylinePoints3[0].IsConnected(polylinePoints3[polylinePoints3.Length - 1])) ? polylinePoints3.Distinct().ToList() : polylinePoints3.Take(polylinePoints3.Length - 1).Distinct().ToList();
                            IEnumerable<LightLineParameter> lines3 = LightLineParameter.GetLines(unitPoints);
                            list.AddRange(lines3.Cast<IShapeParameter>());
                            break;
                        }
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curve = (CurveParameter)drawObject.ShapeParam;
                            list.Add(LightCurveParameter.NewCurve(curve));
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter line = (LineParameter)drawObject.ShapeParam;
                            LightLineParameter lightLineParameter = LightLineParameter.NewLine(line);
                            lightLineParameter.OriginalDrawing = drawObject;
                            list.Add(lightLineParameter);
                            break;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                            list.Add(CircleParameter.NewCircle(circleParameter));
                            break;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            list.Add(arcParameter.GetLightCurveParameter());
                            break;
                        }
                    default:
                        {
                            UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list4;
                            if (polylinePoints2[0].IsConnected(polylinePoints2[polylinePoints2.Length - 1]))
                            {
                                list4 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
                                list4.Add(polylinePoints2[0]);
                            }
                            else
                            {
                                list4 = polylinePoints2.Distinct().ToList();
                            }
                            IEnumerable<LightLineParameter> lines2 = LightLineParameter.GetLines(list4);
                            list.AddRange(lines2.Cast<IShapeParameter>());
                            break;
                        }
                    case CommonEnums.eShape.Polygon:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list3;
                            if (polylinePoints[0].IsConnected(polylinePoints[polylinePoints.Length - 1]))
                            {
                                list3 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
                                list3.Add(polylinePoints[0]);
                            }
                            else
                            {
                                list3 = polylinePoints.Distinct().ToList();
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

        public static IEnumerable<IShapeParameter> GetLineCurvesLightWeightWithoutOrder(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IShapeParameter> list = new();
            List<IDrawObject> list2 = ienumerable_0.ToList();
            for (int i = 0; i < list2.Count; i++)
            {
                IDrawObject drawObject = list2[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curve = (CurveParameter)drawObject.ShapeParam;
                            LightCurveParameter lightCurveParameter = LightCurveParameter.NewCurve(curve);
                            lightCurveParameter.OriginalDrawing = drawObject;
                            list.Add(lightCurveParameter);
                            continue;
                        }
                    case CommonEnums.eShape.Arc3:
                        {
                            Arc3Parameter arc3Parameter = (Arc3Parameter)drawObject.ShapeParam;
                            LightCurveParameter lightCurveParameter2 = arc3Parameter.GetLightCurveParameter();
                            lightCurveParameter2.OriginalDrawing = drawObject;
                            list.Add(lightCurveParameter2);
                            continue;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter line = (LineParameter)drawObject.ShapeParam;
                            LightLineParameter lightLineParameter = LightLineParameter.NewLine(line);
                            lightLineParameter.OriginalDrawing = drawObject;
                            list.Add(lightLineParameter);
                            continue;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                            CircleParameter circleParameter2 = CircleParameter.NewCircle(circleParameter);
                            circleParameter2.OriginalDrawing = drawObject;
                            list.Add(circleParameter2);
                            continue;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            LightCurveParameter lightCurveParameter3 = arcParameter.GetLightCurveParameter();
                            lightCurveParameter3.OriginalDrawing = drawObject;
                            list.Add(lightCurveParameter3);
                            continue;
                        }
                    case CommonEnums.eShape.Polygon:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list3;
                            if (polylinePoints[0].IsConnected(polylinePoints[polylinePoints.Length - 1]))
                            {
                                list3 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
                                list3.Add(polylinePoints[0]);
                            }
                            else
                            {
                                list3 = polylinePoints.Distinct().ToList();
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
                }
                UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> list4;
                if (polylinePoints2[0].IsConnected(polylinePoints2[polylinePoints2.Length - 1]))
                {
                    list4 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
                    list4.Add(polylinePoints2[0]);
                }
                else
                {
                    list4 = polylinePoints2.Distinct().ToList();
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
            List<IShapeParameter> list = new();
            List<IDrawObject> list2 = CloseShapeParam.DrawingObjects.ToList();
            for (int i = 0; i < list2.Count; i++)
            {
                IDrawObject drawObject = list2[i];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
                            LightCurveParameter lightCurveParameter2 = LightCurveParameter.NewCurve(curveParameter);
                            lightCurveParameter2.OriginalDrawing = curveParameter.OriginalDrawing;
                            list.Add(lightCurveParameter2);
                            continue;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter line = (LineParameter)drawObject.ShapeParam;
                            LightLineParameter lightLineParameter = LightLineParameter.NewLine(line);
                            lightLineParameter.OriginalDrawing = drawObject;
                            list.Add(lightLineParameter);
                            continue;
                        }
                    case CommonEnums.eShape.Circle:
                        {
                            CircleParameter circleParameter = (CircleParameter)drawObject.ShapeParam;
                            CircleParameter circleParameter2 = CircleParameter.NewCircle(circleParameter);
                            circleParameter2.OriginalDrawing = drawObject;
                            list.Add(circleParameter2);
                            continue;
                        }
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            LightCurveParameter lightCurveParameter = arcParameter.GetLightCurveParameter();
                            lightCurveParameter.OriginalDrawing = drawObject;
                            list.Add(lightCurveParameter);
                            continue;
                        }
                    case CommonEnums.eShape.Polygon:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list3;
                            if (polylinePoints[0].IsConnected(polylinePoints[polylinePoints.Length - 1]))
                            {
                                list3 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
                                list3.Add(polylinePoints[0]);
                            }
                            else
                            {
                                list3 = polylinePoints.Distinct().ToList();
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
                }
                UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                List<UnitPoint> list4;
                if (polylinePoints2[0].IsConnected(polylinePoints2[polylinePoints2.Length - 1]))
                {
                    list4 = polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
                    list4.Add(polylinePoints2[0]);
                }
                else
                {
                    list4 = polylinePoints2.Distinct().ToList();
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

        private static IEnumerable<Edge> smethod_11(IList<UnitPoint> ilist_0)
        {
            List<Edge> list = new();
            int num = ilist_0.Count - 1;
            for (int i = 1; i <= num; i++)
            {
                list.Add(new Edge
                {
                    StartPoint = ilist_0[i - 1],
                    EndPoint = ilist_0[i % num]
                });
            }
            return list.OrderByDescending((Edge edge_0) => Math.Abs(edge_0.StartPoint.Y - edge_0.EndPoint.Y)).ToList();
        }

        private void Update()
        {
            if (!_geometryOffset.IsNaN && !_geometryOffset.IsNull && !_geometryOffset.IsZero)
            {
                method_5();
            }
        }

        private void method_5()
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

        public void MoveShape(UnitPoint unitPoint_0)
        {
            GeometryOffset += unitPoint_0;
        }


        public void MoveShape(UnitPoint unitPoint_0, bool bool_0)
        {
            GeometryOffset += unitPoint_0;
            if (bool_0)
            {
                MoveBevelCloseShape(unitPoint_0);
            }
        }

        public void MoveBevelCloseShape(UnitPoint unitPoint_0)
        {
            if (BevelShapeHelper.HasBevelCloseShape(this, BevelCuttingType.Top))
            {
                TopBevelCloseShape.MoveShape(unitPoint_0);
            }
            if (BevelShapeHelper.HasBevelCloseShape(this, BevelCuttingType.Bottom))
            {
                BottomBevelCloseShape.MoveShape(unitPoint_0);
            }
        }

        public CloseShapeTool OffsetPartInside(double double_0)
        {
            CloseShapeTool closeShapeTool = (CloseShapeTool)Clone();
            return (CloseShapeTool)closeShapeTool.Offset(double_0, isInsideOffset: true, closeShapeTool);
        }

        public CloseShapeTool OffsetPartInside(double double_0, bool bool_0)
        {
            if (!bool_0)
            {
                return OffsetPartInside(double_0);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)Clone();
            return (CloseShapeTool)closeShapeTool.ReverseOffset(double_0, isInsideOffset: true, closeShapeTool, handleLoops: true);
        }

        private CloseShapeTool method_8()
        {
            if (IsTopBevelDirty)
            {
                List<IDrawObject> distinctBevelDrawingObjects = BevelShapeHelper.GetDistinctBevelDrawingObjects(CloseShapeParam.DrawingObjects, BevelCuttingType.Top);
                CloseShapeTool closeShapeTool = Clone() as CloseShapeTool;
                if (mTopBevelCloseShape != null)
                {
                    closeShapeTool.Id = mTopBevelCloseShape.Id;
                }
                if (closeShapeTool != null && distinctBevelDrawingObjects.Count > 0)
                {
                    IsTopBevelDirty = false;
                    mTopBevelCloseShape = method_10(BevelCuttingType.Top, distinctBevelDrawingObjects, closeShapeTool);
                    if (ApplicationInfo.ApplicationMode == CommonEnums.eApplicationMode.PipeCam)
                    {
                        this.UpdateParameterAsPerSide(mTopBevelCloseShape.CloseShapeParam.DrawingObjects);
                    }
                }
                smethod_12(mTopBevelCloseShape);
                if (closeShapeTool == null || distinctBevelDrawingObjects.Count == 0)
                {
                    IsTopBevelDirty = false;
                    closeShapeTool?.CloseShapeParam.DrawingObjects.Clear();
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
            CloseShapeTool closeShapeTool = Clone() as CloseShapeTool;
            List<IDrawObject> distinctBevelDrawingObjects = BevelShapeHelper.GetDistinctBevelDrawingObjects(CloseShapeParam.DrawingObjects, BevelCuttingType.Top);
            if (!string.IsNullOrEmpty(text))
            {
                closeShapeTool.Id = text;
            }
            if (closeShapeTool != null && distinctBevelDrawingObjects.Count > 0)
            {
                mTopBevelCloseShape = method_10(BevelCuttingType.Top, distinctBevelDrawingObjects, closeShapeTool);
            }
            smethod_12(mBottomBevelCloseShape);
            if (closeShapeTool == null || distinctBevelDrawingObjects.Count == 0)
            {
                IsTopBevelDirty = false;
                closeShapeTool?.CloseShapeParam.DrawingObjects.Clear();
                mTopBevelCloseShape = null;
            }
        }

        public void SetTopBevelCloseShape(CloseShapeTool closeShapeTool_0)
        {
            mTopBevelCloseShape = closeShapeTool_0;
            IsTopBevelDirty = false;
        }

        private CloseShapeTool method_9()
        {
            if (IsBottomBevelDirty)
            {
                List<IDrawObject> distinctBevelDrawingObjects = BevelShapeHelper.GetDistinctBevelDrawingObjects(CloseShapeParam.DrawingObjects, BevelCuttingType.Bottom);
                CloseShapeTool closeShapeTool = Clone() as CloseShapeTool;
                if (mBottomBevelCloseShape != null)
                {
                    closeShapeTool.Id = mBottomBevelCloseShape.Id;
                }
                if (closeShapeTool != null && distinctBevelDrawingObjects.Count > 0)
                {
                    IsBottomBevelDirty = false;
                    mBottomBevelCloseShape = method_10(BevelCuttingType.Bottom, distinctBevelDrawingObjects, closeShapeTool);
                }
                smethod_12(mBottomBevelCloseShape);
                if (closeShapeTool == null || distinctBevelDrawingObjects.Count == 0)
                {
                    IsBottomBevelDirty = false;
                    closeShapeTool?.CloseShapeParam.DrawingObjects.Clear();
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
            CloseShapeTool closeShapeTool = Clone() as CloseShapeTool;
            List<IDrawObject> distinctBevelDrawingObjects = BevelShapeHelper.GetDistinctBevelDrawingObjects(CloseShapeParam.DrawingObjects, BevelCuttingType.Bottom);
            if (!string.IsNullOrEmpty(text))
            {
                closeShapeTool.Id = text;
            }
            if (closeShapeTool != null && distinctBevelDrawingObjects.Count > 0)
            {
                mBottomBevelCloseShape = method_10(BevelCuttingType.Bottom, distinctBevelDrawingObjects, closeShapeTool);
            }
            smethod_12(mBottomBevelCloseShape);
            if (closeShapeTool == null || distinctBevelDrawingObjects.Count == 0)
            {
                IsBottomBevelDirty = false;
                closeShapeTool?.CloseShapeParam.DrawingObjects.Clear();
                mBottomBevelCloseShape = null;
            }
        }

        public void SetBottomBevelCloseShape(CloseShapeTool closeShapeTool_0)
        {
            mBottomBevelCloseShape = closeShapeTool_0;
            IsBottomBevelDirty = false;
        }

        private CloseShapeTool method_10(BevelCuttingType bevelCuttingType_0, List<IDrawObject> list_0, CloseShapeTool closeShapeTool_0)
        {
            foreach (IDrawObject item in list_0)
            {
                if (item.OperationMode.Mode == CommonEnums.eOperationMode.MicroJoint)
                {
                    item.OperationMode = new OperationInfo(CommonEnums.eOperationMode.Cutting);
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
                CommonEnums.eArc3PDirection eArc3PDirection_ = (!IsOuterShape) ? CommonEnums.eArc3PDirection.kCCW : CommonEnums.eArc3PDirection.kCW;
                list_0 = ShapeHelper.ArrangeShapesInContinuousOrderExtended(list_0, eArc3PDirection_, bool_0: true);
                ShapeHelper.ConvertCurveToArc(list_0, bool_0: true);
            }
            closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
            closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange(list_0);
            GeneratedCurveAddRemoveHelper.RemoveReplaceGeneratedCurves(bevelCuttingType_0, closeShapeTool_0, flag, bool_1: true);
            if (flag2)
            {
                OneBlastingHelper.smethod_0(this, closeShapeTool_0, bevelCuttingType_0);
            }
            return closeShapeTool_0;
        }

        private static void smethod_12(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.CloneWithSameId();
            try
            {
                if (list.Count == 1 && list.FirstOrDefault().ObjectType == CommonEnums.eShape.Circle)
                {
                    return;
                }
                IEnumerable<IDrawObject> source = list.Where((IDrawObject drawObject2) => drawObject2.ShapeParam.IsGeneratedObject());
                if (source.Count() < 1)
                {
                    return;
                }
                List<string> list_0 = new();
                if (list.Count == 2 && source.Count() == 1)
                {
                    list_0.AddRange(source.Select((IDrawObject drawObject2) => drawObject2.Id));
                }
                else
                {
                    list = ShapeHelper.ConvertShapesToLinesAndCurves(list, bool_0: true);
                    ShapeHelper.ArrangeShapesInStartEndFormat(ref list);
                    for (int num = 0; num < list.Count; num++)
                    {
                        IDrawObject drawObject = list[num];
                        IDrawObject idrawObject_ = ShapeHelper.smethod_64(drawObject, list, bool_0: false);
                        IDrawObject idrawObject_2 = ShapeHelper.smethod_65(drawObject, list, bool_0: false);
                        if (drawObject.ShapeParam.IsGeneratedObject() && (!ShapeHelper.IsObjectsConnected(drawObject, idrawObject_2) || !ShapeHelper.IsObjectsConnected(drawObject, idrawObject_)))
                        {
                            list_0.Add(drawObject.Id);
                        }
                    }
                }
                if (!list_0.IsNullOrEmpty())
                {
                    closeShapeTool_0.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject drawObject2) => list_0.Contains(drawObject2.Id));
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        [OnDeserialized]
        private void method_11(StreamingContext streamingContext_0)
        {
            mEdges = new List<Edge>();
            mLinesCurvesLightList = new List<IShapeParameter>();
            mLinesCurvesList = new List<IShapeParameter>();
            mPolylinePoints = new List<UnitPoint>();
            _mPolylinePointsAll = new List<UnitPoint>();
            mBoundingBox = RectangleF.Null;
            mArea = double.PositiveInfinity;
            mCenter = UnitPoint.Null;
            _geomSyncLock = new object();
        }

        [ProtoAfterDeserialization]
        private void method_12()
        {
            if (mEdges == null)
            {
                mEdges = new List<Edge>();
            }
            if (mLinesCurvesLightList == null)
            {
                mLinesCurvesLightList = new List<IShapeParameter>();
            }
            if (mLinesCurvesList == null)
            {
                mLinesCurvesList = new List<IShapeParameter>();
            }
            if (mPolylinePoints == null)
            {
                mPolylinePoints = new List<UnitPoint>();
            }
            if (_mPolylinePointsAll == null)
            {
                _mPolylinePointsAll = new List<UnitPoint>();
            }
            if (mChildren == null)
            {
                mChildren = new List<CAMShapeTool>();
            }
            mBoundingBox = RectangleF.Null;
            mArea = double.PositiveInfinity;
            mCenter = UnitPoint.Null;
            _geomSyncLock = new object();
        }

        public override EntityObject GetNetDXFEntity()
        {
            UnitPoint[] points = GetExportPoints();
            if (points.Length < 2)
            {
                return null;
            }

            return new Polyline2D(points.Select(DxfGeometry.ToVector), isClosed: true)
            {
                Color = new netDxf.AciColor(OperationMode.ToColorCode())
            };
        }

        private UnitPoint[] GetExportPoints()
        {
            UnitPoint[] points = GetPolylinePoints(isAllPoints: false) ?? [];
            if (points.Length > 1 && points[0].IsConnected(points[^1]))
            {
                return points[..^1];
            }

            return points;
        }

        public override IDrawObject ReverseOffset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape)
        {
            if (!method_13(offsetBy, isInsideOffset, bool_1: false, closeShape, bool_2: true))
            {
                CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShape);
                if (cAMShapeTool == null)
                {
                    return null;
                }
            }
            return closeShape;
        }

        public override IDrawObject ReverseOffset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool handleLoops)
        {
            if (!method_13(offsetBy, isInsideOffset, handleLoops, closeShape, bool_2: false))
            {
                CAMShapeTool cAMShapeTool = CAMShapeTool.CreateCAMShape(closeShape);
                if (cAMShapeTool == null)
                {
                    return null;
                }
            }
            return closeShape;
        }

        private bool method_13(double double_0, bool bool_0, bool bool_1, CloseShapeTool closeShapeTool_0, bool bool_2)
        {
            try
            {
                OffsetShape offsetShape = new();
                offsetShape.OffsetBy = double_0;
                offsetShape.OffsetInside = bool_0;
                offsetShape.CanResolveLoop = bool_2;
                OffsetShape offsetShape_ = offsetShape;
                CloseShapeTool closeShapeTool_1 = ShapeHelper.CloneCloseShapeWithSameId(closeShapeTool_0);
                ShapeHelper.ReverseOffsetCloseShape(ref closeShapeTool_1, offsetShape_, bool_1);
                if (closeShapeTool_1 != null)
                {
                    List<IDrawObject> drawingObjects = closeShapeTool_1.CloseShapeParam.DrawingObjects;
                    IBevel bevel = null;
                    bool flag = false;
                    IDrawObject drawObject = drawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.ShapeParam.Bevel != null).FirstOrDefault();
                    if (drawObject != null)
                    {
                        bevel = drawObject.ShapeParam.Bevel;
                        if (bevel.AppliedOn == 1 || bevel.AppliedOn == 2)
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
                        if (drawObject2.ObjectType == CommonEnums.eShape.Curve)
                        {
                            ArcTool arcTool = ArcHelper.ConvertCurveToArc(drawObject2 as CurveTool);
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
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
            return false;
        }

        public void SetParentCloseShape(CloseShapeTool closeShapeTool_0)
        {
            if (closeShapeTool_0 != null)
            {
                mlstParentObjects.Add(closeShapeTool_0);
            }
        }

        public List<IDrawObject> GetCloseShapeDrawingObjectsToRender()
        {
            List<IDrawObject> list = null;
            if (LeadPoint != null && LeadPoint.DrawObjects != null && LeadPoint.DrawObjects.Count > 0)
            {
                LeadPoint leadPoint = LeadPoint;
                if (leadPoint is LastCutCloseShapeLeadPoint)
                {
                    if (leadPoint is LastCutCloseShapeLeadPoint { LastCutEdgeLeadPoints: not null } lastCutCloseShapeLeadPoint)
                    {
                        list = lastCutCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
                    }
                    if (list == null || list.Count == 0)
                    {
                        list = LeadPoint.DrawObjects;
                    }
                }
                else if (leadPoint is CutEdgeNotCutEdgeCloseShapeLeadPoint)
                {
                    List<LeadPoint> list2 = CamCanvas.CurrentInstance.ToolPath.Where((LeadPoint leadPoint_0) => leadPoint_0 is CutEdgeNotCutEdgeCloseShapeLeadPoint && leadPoint_0.OriginalDrawObject.Id == Id).ToList();
                    if (!list2.IsNullOrEmpty() && list2.Count > 1)
                    {
                        list = new List<IDrawObject>();
                        foreach (LeadPoint item in list2)
                        {
                            if (item is CutEdgeNotCutEdgeCloseShapeLeadPoint { CutEdgeNotCutEdgeLeadPoints: not null } cutEdgeNotCutEdgeCloseShapeLeadPoint)
                            {
                                List<IDrawObject> list3 = cutEdgeNotCutEdgeCloseShapeLeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
                                if (list3 == null || list3.Count == 0)
                                {
                                    list3 = LeadPoint.DrawObjects;
                                }
                                if (!list3.IsNullOrEmpty())
                                {
                                    list.AddRange(list3);
                                }
                            }
                        }
                        List<IDrawObject> list4 = new();
                        using (List<IDrawObject>.Enumerator enumerator2 = CloseShapeParam.DrawingObjects.GetEnumerator())
                        {
                            while (enumerator2.MoveNext())
                            {
                                Func<IDrawObject, bool> func = null;
                                IDrawObject idrawObject_0 = enumerator2.Current;
                                List<IDrawObject> source = list;
                                func = (IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id;
                                IDrawObject drawObject = source.FirstOrDefault(func);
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
                            list = LeadPoint.DrawObjects;
                        }
                    }
                }
                else if (leadPoint is MicroJointCloseShapeLeadPoint)
                {
                    MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint_ = leadPoint as MicroJointCloseShapeLeadPoint;
                    List<List<IDrawObject>> list5 = MicroJointHelper.smethod_9(microJointCloseShapeLeadPoint_, this, bool_0: true);
                    if (list5 != null && list5.Count > 0)
                    {
                        List<IDrawObject> list_0 = new();
                        list5.ForEach((List<IDrawObject> collection) =>
                        {
                            list_0.AddRange(collection);
                        });
                        list = list_0;
                    }
                }
                else if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint)
                {
                    List<AutoOrderedCommonCutLeadPoint> autoOrderedCommonCutLeadPoints = (leadPoint as AutoOrderedCommonCutCloseShapeLeadPoint).AutoOrderedCommonCutLeadPoints;
                    if (autoOrderedCommonCutLeadPoints.Count > 0)
                    {
                        LoopHelper.GetLoops(this);
                        List<IDrawObject> list6 = CloseShapeParam.DrawingObjects.ToList();
                        list = list6;
                    }
                }
                else
                {
                    list = LeadPoint.GetLeadPointDrawingObjectsToDraw(BevelCuttingType.Side);
                }
            }
            else
            {
                list = CloseShapeParam.DrawingObjects;
            }
            return list;
        }

        private static IEnumerable<IShapeParameter> smethod_13(IEnumerable<IDrawObject> ienumerable_0)
        {
            List<IShapeParameter> list = new();
            List<IDrawObject> list2 = ienumerable_0.OrderByDescending((IDrawObject idrawObject_0) => idrawObject_0.Maximum().YWhole - idrawObject_0.Minimum().YWhole).ToList();
            for (int num = 0; num < list2.Count; num++)
            {
                IDrawObject drawObject = list2[num];
                switch (drawObject.ObjectType)
                {
                    case CommonEnums.eShape.Spline:
                        {
                            UnitPoint[] polylinePoints2 = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> unitPoints = (!polylinePoints2[0].IsConnected(polylinePoints2[polylinePoints2.Length - 1])) ? polylinePoints2.Distinct().ToList() : polylinePoints2.Take(polylinePoints2.Length - 1).Distinct().ToList();
                            IEnumerable<LineParameter> lines2 = LineParameter.GetLines(unitPoints);
                            list.AddRange(lines2.Cast<IShapeParameter>());
                            break;
                        }
                    case CommonEnums.eShape.Line:
                    case CommonEnums.eShape.Circle:
                    case CommonEnums.eShape.Curve:
                        list.Add(drawObject.ShapeParam);
                        break;
                    case CommonEnums.eShape.Arc:
                        {
                            ArcParameter arcParameter = (ArcParameter)drawObject.ShapeParam;
                            list.Add(arcParameter.GetCurveParameter());
                            break;
                        }
                    default:
                        {
                            UnitPoint[] polylinePoints3 = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list4;
                            if (polylinePoints3[0].IsConnected(polylinePoints3[polylinePoints3.Length - 1]))
                            {
                                list4 = polylinePoints3.Take(polylinePoints3.Length - 1).Distinct().ToList();
                                list4.Add(polylinePoints3[0]);
                            }
                            else
                            {
                                list4 = polylinePoints3.Distinct().ToList();
                            }
                            IEnumerable<LineParameter> lines3 = LineParameter.GetLines(list4);
                            list.AddRange(lines3.Cast<IShapeParameter>());
                            break;
                        }
                    case CommonEnums.eShape.Polygon:
                        {
                            UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
                            List<UnitPoint> list3;
                            if (polylinePoints[0].IsConnected(polylinePoints[polylinePoints.Length - 1]))
                            {
                                list3 = polylinePoints.Take(polylinePoints.Length - 1).Distinct().ToList();
                                list3.Add(polylinePoints[0]);
                            }
                            else
                            {
                                list3 = polylinePoints.Distinct().ToList();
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
