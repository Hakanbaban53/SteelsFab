using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;
using AvMedia = Avalonia.Media;
using Avalonia.Media;

namespace SteelsCAM.CadCam
{
    [Serializable]
    public partial class CAMShapeTool : IDrawObject
    {
        [CompilerGenerated]
        private sealed class Class1391
        {
            private sealed class Class1392
            {

                public IDrawObject idrawObject_0;

                public bool method_0(ArcTool arcTool_0)
                {
                    return arcTool_0.Id.Equals(idrawObject_0.Id);
                }
            }

            public List<ArcTool> list_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                return list_0.Any((ArcTool arcTool_0) => arcTool_0.Id.Equals(idrawObject_0.Id));
            }
        }

        [CompilerGenerated]
        private sealed class Class1393
        {
            private sealed class Class1394
            {

                public IDrawObject idrawObject_0;

                public bool method_0(CurveTool curveTool_0)
                {
                    return curveTool_0.Id.Equals(idrawObject_0.Id);
                }
            }

            public List<CurveTool> list_0;

            public bool method_0(IDrawObject idrawObject_0)
            {
                return list_0.Any((CurveTool curveTool_0) => curveTool_0.Id.Equals(idrawObject_0.Id));
            }
        }

        private readonly object _geomSyncLock = new();

        [NonSerialized]
        private AvMedia.Geometry overlayOutline;

        [NonSerialized]
        private AvMedia.Geometry overlayMarking;

        [NonSerialized]
        private AvMedia.Geometry overlayOpen;

        [NonSerialized]
        private AvMedia.Geometry overlayCommonCut;

        public override bool IsCloseShape => true;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.CAMShape;

        public override int MaxDrawingPoints => -1;

        public RectangleF CurrentLocation => CAMShapeParam.ClosedShapeOuterLayer.CurrentLocation;

        public string DrawingFillColor
        {
            get
            {
                return _DrawingFillColor;
            }
            set
            {
                _DrawingFillColor = value;
            }
        }

        public UnitPoint DrawingOffset
        {
            get
            {
                return _drawingOffset;
            }
            set
            {
                _drawingOffset = value;
            }
        }

        public UnitPoint GeometryOffset
        {
            get
            {
                return CAMShapeParam.ClosedShapeOuterLayer.GeometryOffset;
            }
            set
            {
                CAMShapeParam.ClosedShapeOuterLayer.GeometryOffset = value;
            }
        }

        public UnitPoint BoundingBoxCenter => RectangleHelper.RectangleCenterPoint(CurrentLocation);

        public RectangleF BoundingBox
        {
            get
            {
                return CAMShapeParam.ClosedShapeOuterLayer.BoundingBox;
            }
            set
            {
                CAMShapeParam.ClosedShapeOuterLayer.BoundingBox = value;
            }
        }

        public UnitPoint CenterOfGravityPoint
        {
            get
            {
                return CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint;
            }
            set
            {
                CAMShapeParam.ClosedShapeOuterLayer.CenterOfGravityPoint = value;
            }
        }

        public double BoundingArea
        {
            get
            {
                return CAMShapeParam.ClosedShapeOuterLayer.BoundingArea;
            }
            set
            {
                CAMShapeParam.ClosedShapeOuterLayer.BoundingArea = value;
            }
        }

        public UnitPoint DistanceOffset
        {
            get
            {
                return CAMShapeParam.ClosedShapeOuterLayer.DistanceOffset;
            }
            set
            {
                CAMShapeParam.ClosedShapeOuterLayer.DistanceOffset = value;
            }
        }

        public int Rotation
        {
            get
            {
                return mRotation;
            }
            set
            {
                mRotation = value;
            }
        }

        public double RotationAngle
        {
            get
            {
                return _rotationAngle % 360.0;
            }
            set
            {
                _rotationAngle = value;
            }
        }

        public double RotationAngleAdjusted
        {
            get
            {
                return _RotationAngleAdjusted % 360.0;
            }
            set
            {
                _RotationAngleAdjusted = value;
            }
        }

        public bool HasHoles => CAMShapeParam.ClosedShapeInnerObjects.Count > 0;

        public int ShapeIndex
        {
            get
            {
                return mShapeIndex;
            }
            set
            {
                mShapeIndex = value;
            }
        }

        public int HoleIndex
        {
            get
            {
                return mHoleIndex;
            }
            set
            {
                mHoleIndex = value;
            }
        }

        public string UniqueID
        {
            get
            {
                return mUniqueID;
            }
            set
            {
                mUniqueID = value;
            }
        }

        public int GroupId
        {
            get
            {
                return mGroupId;
            }
            set
            {
                mGroupId = value;
            }
        }

        public int CommoncutGroupId
        {
            get
            {
                return mCommoncutGroupId;
            }
            set
            {
                mCommoncutGroupId = value;
            }
        }

        public void UpdateMeasurements()
        {
            Update();
        }

        public void UpdateShapeLocation()
        {
            CAMShapeParam.ClosedShapeOuterLayer.UpdateShapeLocation();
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
                CAMShapeParam.ClosedShapeOuterLayer.UpdateMeasurementsAndLocation();
                Parallel.ForEach(CAMShapeParam.ClosedShapeInnerObjects, (CloseShapeTool closeShapeTool_0) =>
                {
                    closeShapeTool_0.UpdateMeasurementsAndLocation();
                });
                Parallel.ForEach(CAMShapeParam.MarkingShapes, (CloseShapeTool closeShapeTool_0) =>
                {
                    closeShapeTool_0.UpdateMeasurementsAndLocation();
                });
                Parallel.ForEach(CAMShapeParam.OpenShapes, (CloseShapeTool closeShapeTool_0) =>
                {
                    closeShapeTool_0.UpdateMeasurementsAndLocation();
                });
                Parallel.ForEach(CAMShapeParam.CommonCutObjects, (IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.ShapeParam.AddOffset(GeometryOffset);
                });
                if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
                {
                    CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.UpdateMeasurementsAndLocation();
                }
                if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                {
                    CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.UpdateMeasurementsAndLocation();
                }
                foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
                {
                    if (closedShapeInnerObject.TopBevelCloseShape != null)
                    {
                        closedShapeInnerObject.TopBevelCloseShape.UpdateMeasurementsAndLocation();
                    }
                    if (closedShapeInnerObject.BottomBevelCloseShape != null)
                    {
                        closedShapeInnerObject.BottomBevelCloseShape.UpdateMeasurementsAndLocation();
                    }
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


        public void MoveShape(UnitPoint unitPoint_0)
        {
            if (unitPoint_0.X != 0.0 || unitPoint_0.Y != 0.0)
            {
                DrawingOffset += unitPoint_0;
                CAMShapeParam.ClosedShapeOuterLayer.MoveShape(unitPoint_0);
                for (int i = 0; i < CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
                {
                    CAMShapeParam.ClosedShapeInnerObjects[i].MoveShape(unitPoint_0);
                }
                for (int j = 0; j < CAMShapeParam.MarkingShapes.Count; j++)
                {
                    CAMShapeParam.MarkingShapes[j].MoveShape(unitPoint_0);
                }
                for (int k = 0; k < CAMShapeParam.OpenShapes.Count; k++)
                {
                    CAMShapeParam.OpenShapes[k].MoveShape(unitPoint_0);
                }
                for (int l = 0; l < CAMShapeParam.CommonCutObjects.Count; l++)
                {
                    CAMShapeParam.CommonCutObjects[l].Move(unitPoint_0);
                }
            }
        }

        public void MoveShape(PointF pointF_0)
        {
            UnitPoint unitPoint = new UnitPoint(BoundingBox.Location) - GeometryOffset;
            RectangleF rectangleF = new(new PointF(unitPoint.XWhole, unitPoint.YWhole), BoundingBox.Size);
            if (rectangleF.Location.X != pointF_0.X || rectangleF.Location.Y != pointF_0.Y)
            {
                UnitPoint unitPoint_ = new(0.0 - rectangleF.Location.X + pointF_0.X, 0.0 - rectangleF.Location.Y + pointF_0.Y);
                MoveShape(unitPoint_);
            }
        }

        public void MoveShape(PointF pointF_0, RectangleF rectangleF_0)
        {
            if (rectangleF_0.Location.X != pointF_0.X || rectangleF_0.Location.Y != pointF_0.Y)
            {
                UnitPoint offSet = new(0.0 - rectangleF_0.Location.X, 0.0 - rectangleF_0.Location.Y);
                offSet += new UnitPoint(pointF_0.X, pointF_0.Y);
                Move(offSet);
            }
        }

        public void MoveShape(PointF pointF_0, RectangleLight rectangleLight_0)
        {
            if (rectangleLight_0.Left != pointF_0.X || rectangleLight_0.Top != pointF_0.Y)
            {
                UnitPoint unitPoint_ = new(0.0 - rectangleLight_0.Left, 0.0 - rectangleLight_0.Top);
                unitPoint_ += new UnitPoint(pointF_0.X, pointF_0.Y);
                MoveShape(unitPoint_);
            }
        }

        public CAMShapeTool()
        {
        }

        public CAMShapeTool(List<IDrawObject> list_0, bool bool_0 = false, CAMShapeToolOptions camshapeToolOptions_0 = null)
            : this(CloseShapeTool.GetClosedShapes(list_0), MarkingHelper.GetMarkingShapes(list_0), OpenShapeHelper.GetOpenShapes(list_0), null, bool_0, camshapeToolOptions_0)
        {
        }

        public CAMShapeTool(List<IDrawObject> list_0, double double_0, bool bool_0 = false)
            : this(bool_0, double_0, list_0)
        {
        }

        private CAMShapeTool(bool bool_0, double double_0, List<IDrawObject> list_0, CAMShapeToolOptions camshapeToolOptions_0 = null)
        {
            list_0.FilterShapes(out List<IDrawObject> list_1, out List<IDrawObject> list_2, out List<IDrawObject> list_3);
            method_0(double_0, list_1, list_2, list_3, null, bool_0, camshapeToolOptions_0);
        }

        public CAMShapeTool(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1, IEnumerable<IDrawObject> ienumerable_2 = null, bool bool_0 = false, CAMShapeToolOptions camshapeToolOptions_0 = null)
        {
            smethod_0(list_0);
            method_1(list_0, ienumerable_0, ienumerable_1, ienumerable_2, bool_0, camshapeToolOptions_0);
        }

        private static void smethod_0(List<CloseShapeTool> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return;
            }
            try
            {
                foreach (CloseShapeTool item in list_0)
                {
                    List<IDrawObject> list = item.CloseShapeParam.DrawingObjects.CloneWithSameId();
                    if (list.Count != 2)
                    {
                        continue;
                    }
                    if (list.Any((IDrawObject idrawObject_0) => idrawObject_0 is ArcTool))
                    {
                        List<ArcTool> list_1 = list.Where((IDrawObject idrawObject_0) => idrawObject_0 is ArcTool).OfType<ArcTool>().ToList();
                        List<IDrawObject> list2 = new();
                        foreach (ArcTool item2 in list_1)
                        {
                            List<ArcTool> list3 = ArcHelper.BreakArcAtBisectionalAngle(item2);
                            if (!list3.IsNullOrEmpty())
                            {
                                list2.AddRange(list3);
                            }
                        }
                        if (!list2.IsNullOrEmpty())
                        {
                            item.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_1.Any((ArcTool arcTool_0) => arcTool_0.Id.Equals(idrawObject_0.Id)));
                            item.CloseShapeParam.DrawingObjects.AddRange(list2);
                        }
                    }
                    if (!list.Any((IDrawObject idrawObject_0) => idrawObject_0 is CurveTool))
                    {
                        continue;
                    }
                    List<CurveTool> list_2 = list.Where((IDrawObject idrawObject_0) => idrawObject_0 is CurveTool).OfType<CurveTool>().ToList();
                    List<IDrawObject> list4 = new();
                    foreach (CurveTool item3 in list_2)
                    {
                        List<CurveTool> list5 = ArcHelper.BreakCurveAtBisectionalAngle(item3);
                        if (!list5.IsNullOrEmpty())
                        {
                            list4.AddRange(list5);
                        }
                    }
                    if (list4.IsNullOrEmpty())
                    {
                        continue;
                    }
                    item.CloseShapeParam.DrawingObjects.RemoveAll((IDrawObject idrawObject_0) => list_2.Any((CurveTool curveTool_0) => curveTool_0.Id.Equals(idrawObject_0.Id)));
                    item.CloseShapeParam.DrawingObjects.AddRange(list4);
                }
            }
            catch (Exception exception_)
            {
                ExceptionHelper.LogError(exception_);
            }
        }

        private void method_0(double double_0, List<IDrawObject> list_0, List<IDrawObject> list_1, List<IDrawObject> list_2, List<IDrawObject> list_3 = null, bool bool_0 = false, CAMShapeToolOptions camshapeToolOptions_0 = null)
        {
            ContourChainBuilder closeShapeHelperV = new();
            List<CloseShapeTool> markingCloseShapes = MarkingHelper.GetMarkingCloseShapes(list_1);
            List<CloseShapeTool> openCloseShapes = OpenShapeHelper.GetOpenCloseShapes(list_2);
            List<CloseShapeTool> list_4 = double.IsNaN(double_0) ? closeShapeHelperV.GetCloseShapes(list_0) : closeShapeHelperV.GetCloseShapes(double_0, list_0);
            method_1(list_4, markingCloseShapes, openCloseShapes, list_3, bool_0, camshapeToolOptions_0);
        }

        private void method_1(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1, IEnumerable<IDrawObject> ienumerable_2 = null, bool bool_0 = false, CAMShapeToolOptions camshapeToolOptions_0 = null)
        {
            if (list_0.IsNullOrEmpty())
            {
                CAMShapeParam.ClosedShapeOuterLayer = null;
                return;
            }
            try
            {
                int num = 0;
                Utils.CheckInsterSectionAndSetParentQuick(list_0, camshapeToolOptions_0);
                foreach (CloseShapeTool item in list_0)
                {
                    if (item.mlstParentObjects.Count > 0)
                    {
                        if (item.mlstParentObjects.Count > 1)
                        {
                            CAMShapeParam.ClosedShapeOuterLayer = null;
                            if (!bool_0)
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
                        num++;
                    }
                }
                if (num > 1)
                {
                    CAMShapeParam.ClosedShapeOuterLayer = null;
                    return;
                }
                if (!ienumerable_0.IsNullOrEmpty())
                {
                    method_2(ienumerable_0);
                    CAMShapeParam.MarkingShapes.AddRange(ienumerable_0);
                }
                if (!ienumerable_1.IsNullOrEmpty())
                {
                    method_2(ienumerable_1);
                    CAMShapeParam.OpenShapes.AddRange(ienumerable_1);
                }
                if (!ienumerable_2.IsNullOrEmpty())
                {
                    CAMShapeParam.CommonCutObjects.AddRange(ienumerable_2);
                }
                ShowNodePoint = false;
                UniqueID = GenerateNewID("CAM");
            }
            catch
            {
                CAMShapeParam.ClosedShapeOuterLayer = null;
            }
        }

        private void method_2(IEnumerable<CloseShapeTool> ienumerable_0)
        {
            foreach (CloseShapeTool item in ienumerable_0)
            {
                method_3(item);
            }
        }

        private void method_3(CloseShapeTool closeShapeTool_0)
        {
            for (int i = 0; i < closeShapeTool_0.CloseShapeParam.DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = closeShapeTool_0.CloseShapeParam.DrawingObjects[i];
                if (drawObject.ObjectType == CommonEnums.eShape.Point)
                {
                    closeShapeTool_0.CloseShapeParam.DrawingObjects[i] = (drawObject as PointTool).GetIDrawForCAM();
                }
            }
        }

        public static CAMShapeTool New(string string_0, CloseShapeTool closeShapeTool_0, List<CloseShapeTool> list_0, List<CloseShapeTool> list_1, List<CloseShapeTool> list_2, List<IDrawObject> list_3 = null)
        {
            CAMShapeTool cAMShapeTool = new();
            cAMShapeTool.Id = string_0;
            CAMShapeTool cAMShapeTool2 = cAMShapeTool;
            cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer = closeShapeTool_0.Clone() as CloseShapeTool;
            cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects = list_0.Select((CloseShapeTool closeShapeTool) => closeShapeTool.Clone() as CloseShapeTool).ToList();
            cAMShapeTool2.CAMShapeParam.MarkingShapes.AddRange(list_1.Select((CloseShapeTool closeShapeTool) => closeShapeTool.Clone() as CloseShapeTool));
            cAMShapeTool2.CAMShapeParam.OpenShapes.AddRange(list_2.Select((CloseShapeTool closeShapeTool) => closeShapeTool.Clone() as CloseShapeTool));
            if (list_3 != null)
            {
                cAMShapeTool2.CAMShapeParam.CommonCutObjects.AddRange(list_3.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()));
            }
            return cAMShapeTool2;
        }

        public static CAMShapeTool NewRotation(CAMShapeTool camshapeTool_0, double double_0, UnitPoint unitPoint_0, int int_0)
        {
            CAMShapeTool cAMShapeTool = (CAMShapeTool)camshapeTool_0.Clone();
            cAMShapeTool.Id = camshapeTool_0.Id;
            cAMShapeTool.Rotation = int_0;
            cAMShapeTool.RotateShape(double_0, unitPoint_0);
            return cAMShapeTool;
        }

        public static CAMShapeTool CreateCAMShape(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1, IEnumerable<IDrawObject> ienumerable_2 = null)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            try
            {
                CAMShapeTool cAMShapeTool = new(list_0, ienumerable_0, ienumerable_1, ienumerable_2);
                if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    return cAMShapeTool;
                }
                return null;
            }
            catch
            {
            }
            return null;
        }

        public static CAMShapeTool CreateCAMShapeV2(List<CloseShapeTool> list_0, IEnumerable<CloseShapeTool> ienumerable_0, IEnumerable<CloseShapeTool> ienumerable_1, IEnumerable<IDrawObject> ienumerable_2 = null)
        {
            return CreateCAMShape(list_0, ienumerable_0, ienumerable_1, ienumerable_2);
        }

        public static CAMShapeTool CreateCAMShape(List<IDrawObject> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            try
            {
                CAMShapeTool cAMShapeTool = new(list_0);
                if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                {
                    return cAMShapeTool;
                }
                return null;
            }
            catch
            {
            }
            return null;
        }

        public static CAMShapeTool CreateCAMShape(CloseShapeTool closeShapeTool_0)
        {
            return CreateCAMShape(closeShapeTool_0.CloseShapeParam.DrawingObjects);
        }

        public static CAMShapeTool CreateDirectCAMShape(CloseShapeTool closeShapeTool_0)
        {
            List<CloseShapeTool> list = new();
            list.Add(closeShapeTool_0);
            return new CAMShapeTool(list, null, null);
        }

        public override void RotateShape(double degree, UnitPoint referencePoint)
        {
            CAMShapeParam.ClosedShapeOuterLayer.RotateShape(degree, referencePoint);
            CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.RotateShape(degree, referencePoint);
            });
            CAMShapeParam.MarkingShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.RotateShape(degree, referencePoint);
            });
            CAMShapeParam.OpenShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.RotateShape(degree, referencePoint);
            });
            CAMShapeParam.CommonCutObjects.ForEach((IDrawObject idrawObject_0) =>
            {
                idrawObject_0.RotateShape(degree, referencePoint);
            });
            if (!CAMShapeParam.ConnectionDataContainer.IsNullOrEmpty())
            {
                CAMShapeParam.ConnectionDataContainer.Rotate(degree, referencePoint);
            }
            if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
            {
                CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.RotateShape(degree, referencePoint);
            }
            if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
            {
                CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.RotateShape(degree, referencePoint);
            }
            foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (closedShapeInnerObject.TopBevelCloseShape != null)
                {
                    closedShapeInnerObject.TopBevelCloseShape.RotateShape(degree, referencePoint);
                }
                if (closedShapeInnerObject.BottomBevelCloseShape != null)
                {
                    closedShapeInnerObject.BottomBevelCloseShape.RotateShape(degree, referencePoint);
                }
            }
            RotationAngle += degree;
            ResetDrawingGeometry();
        }

        protected override IDrawObject CloneMembers()
        {
            CAMShapeTool camshapeTool_0 = new();
            camshapeTool_0.ShapeParam = ShapeParam.CloneParameter();
            camshapeTool_0.Id = Id;
            camshapeTool_0.UniqueID = GenerateNewID("CAM");
            camshapeTool_0.GroupId = GroupId;
            camshapeTool_0.CommoncutGroupId = CommoncutGroupId;
            camshapeTool_0.Data = Data;
            camshapeTool_0.ShapeName = ShapeName;
            camshapeTool_0.ShowNodePoint = ShowNodePoint;
            camshapeTool_0.OperationMode = OperationMode;
            camshapeTool_0.Rotation = Rotation;
            camshapeTool_0.RotationAngle = RotationAngle;
            camshapeTool_0.RotationAngleAdjusted = RotationAngleAdjusted;
            camshapeTool_0.DrawingFillColor = DrawingFillColor;
            camshapeTool_0.DrawingOffset = DrawingOffset;
            return camshapeTool_0;
        }

        public override RectangleF GetBoundingRectWOThreshold()
        {
            return CAMShapeParam.ClosedShapeOuterLayer.BoundingBox;
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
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

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, AvMedia.IBrush lineBrush,
            AvMedia.IDashStyle strokeStyle, float strokeWidth)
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

            AvMedia.Geometry outline, marking, open, commonCutGeometry;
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

            DisplayColors colors = target.DisplayBrush.DisplayColor;
            DrawingGroup drawing = new();
            using (DrawingContext context = drawing.Open())
            {
                if (outline != null)
                {
                    if (canvas.ConfigurationSettings.IsFillPartsWithColor)
                    {
                        context.DrawGeometry(IsShadowShape ? AvMedia.Brushes.Transparent : CamGeometry.PartBrush(colors.PartFillBrushes, DrawingFillColor), null, outline);
                    }
                    else
                    {
                        DrawContour(outline, colors.DrawingColor);
                    }
                }
                DrawContour(marking, colors.MarkingColor);
                DrawContour(open, colors.OpenShapeColor);
                DrawContour(commonCutGeometry, colors.CommonCutColor);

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

                void DrawContour(AvMedia.Geometry geometry, AvMedia.Color color)
                {
                    if (geometry != null)
                    {
                        context.DrawGeometry(null, new AvMedia.Pen(colors.GetBrush(color), strokeWidth), geometry);
                    }
                }
            }
            target.DrawAvaloniaLayer(drawing, strokeWidth, AvMedia.EdgeMode.Antialias);
        }

        private static void DrawMicroJoints(AvMedia.DrawingContext context, CloseShapeTool shape, AvMedia.IPen gapPen, AvMedia.IPen arrowPen)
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

        private static void DrawMicroJoint(AvMedia.DrawingContext context, IDrawObject item, AvMedia.IPen pen)
        {
            if (LeadHelper.HasMicroJoint(item))
            {
                CanvasObjectDrawing.Draw(context, item, pen);
            }
        }

        private static void DrawMicroJointArrows(AvMedia.DrawingContext context, CloseShapeTool closeShapeTool_0, AvMedia.IPen pen)
        {
            List<IDrawObject> list = closeShapeTool_0.CloseShapeParam.DrawingObjects.ToList();
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                List<IDrawObject> list2 = new();
                if (i == 0 && LeadHelper.HasMicroJoint(drawObject))
                {
                    int num = list.Count - 1;
                    IDrawObject drawObject2 = list[num];
                    while (LeadHelper.HasMicroJoint(drawObject2))
                    {
                        list2.Add(drawObject2);
                        list.RemoveAt(num);
                        num--;
                        if (num == 0 || list.Count == 0)
                        {
                            break;
                        }
                        drawObject2 = list[num];
                    }
                    list2.Reverse();
                }
                while (LeadHelper.HasMicroJoint(drawObject))
                {
                    list2.Add(drawObject);
                    i++;
                    if (i >= list.Count)
                    {
                        break;
                    }
                    drawObject = list[i];
                }
                if (list2.Count == 0)
                {
                    continue;
                }
                UnitPoint[] polylinePoints = list2.First().GetPolylinePoints(isAllPoints: false);
                UnitPoint unitPoint = polylinePoints[0];
                UnitPoint unitPoint_ = polylinePoints[1];
                if (list2.Count > 1)
                {
                    UnitPoint[] polylinePoints2 = list2[1].GetPolylinePoints(isAllPoints: false);
                    if (polylinePoints2.First().EqualsInPrecision4(unitPoint) || polylinePoints2.Last().EqualsInPrecision4(unitPoint))
                    {
                        unitPoint = polylinePoints.Last();
                        unitPoint_ = polylinePoints[polylinePoints.Length - 2];
                    }
                }
                DrawMicroJointArrow(context, pen, unitPoint, unitPoint_);
                polylinePoints = list2.Last().GetPolylinePoints(isAllPoints: false);
                unitPoint = polylinePoints.Last();
                unitPoint_ = polylinePoints[polylinePoints.Length - 2];
                if (list2.Count > 1)
                {
                    UnitPoint[] polylinePoints3 = list2[list2.Count - 2].GetPolylinePoints(isAllPoints: false);
                    if (polylinePoints3.First().EqualsInPrecision4(unitPoint) || polylinePoints3.Last().EqualsInPrecision4(unitPoint))
                    {
                        unitPoint = polylinePoints[0];
                        unitPoint_ = polylinePoints[1];
                    }
                }
                DrawMicroJointArrow(context, pen, unitPoint, unitPoint_);
            }
        }

        private static void DrawMicroJointArrow(AvMedia.DrawingContext context, AvMedia.IPen pen, UnitPoint unitPoint_0, UnitPoint unitPoint_1)
        {
            double double_ = 5.0 * CommonConstants.MMScan;
            double num = ConversionHelper.DegressToRadians(45.0);
            double num2 = LineHelper.LineAngleR(unitPoint_0, unitPoint_1, 0.0);
            UnitPoint unitPoint_2 = HitUtil.LineEndpointFloating(unitPoint_0, num2 + num + Math.PI, double_, bool_0: false);
            UnitPoint unitPoint_3 = HitUtil.LineEndpointFloating(unitPoint_0, num2 - num + Math.PI, double_, bool_0: false);
            context.DrawLine(pen, CanvasContour.ToContourPoint(unitPoint_0), CanvasContour.ToContourPoint(unitPoint_2));
            context.DrawLine(pen, CanvasContour.ToContourPoint(unitPoint_0), CanvasContour.ToContourPoint(unitPoint_3));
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
                CAMShapeParam.ClosedShapeOuterLayer.InvalidateContourRegion();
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
            return CAMShapeParam.ClosedShapeOuterLayer.GetEnvelope();
        }

        public UnitPoint GetPointOnShapeBorder(ICanvas icanvas_0, UnitPoint unitPoint_0, ref IDrawObject idrawObject_0, ref double double_0, bool bool_0 = true)
        {
            UnitPoint result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
            if (!result.IsEmpty)
            {
                idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer;
                return result;
            }
            if (bool_0)
            {
                if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
                {
                    result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape;
                        return result;
                    }
                }
                if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                {
                    result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape;
                        return result;
                    }
                }
            }
            if (!BoundingBox.ContainsIn4Precision(unitPoint_0.XWhole, unitPoint_0.YWhole))
            {
                return UnitPoint.Empty;
            }
            foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
            {
                result = smethod_1(closedShapeInnerObject.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                if (result.IsEmpty)
                {
                    if (!bool_0)
                    {
                        continue;
                    }
                    if (closedShapeInnerObject.TopBevelCloseShape != null)
                    {
                        result = smethod_1(closedShapeInnerObject.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                        if (!result.IsEmpty)
                        {
                            idrawObject_0 = closedShapeInnerObject.TopBevelCloseShape;
                            return result;
                        }
                    }
                    if (closedShapeInnerObject.BottomBevelCloseShape != null)
                    {
                        result = smethod_1(closedShapeInnerObject.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                        if (!result.IsEmpty)
                        {
                            idrawObject_0 = closedShapeInnerObject.BottomBevelCloseShape;
                            return result;
                        }
                    }
                    continue;
                }
                idrawObject_0 = closedShapeInnerObject;
                return result;
            }
            foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
            {
                result = smethod_1(markingShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                if (!result.IsEmpty)
                {
                    idrawObject_0 = markingShape;
                    return result;
                }
            }
            foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
            {
                result = smethod_1(openShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                if (!result.IsEmpty)
                {
                    idrawObject_0 = openShape;
                    return result;
                }
            }
            foreach (IDrawObject commonCutObject in CAMShapeParam.CommonCutObjects)
            {
                result = smethod_1(commonCutObject.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                if (!result.IsEmpty)
                {
                    idrawObject_0 = commonCutObject;
                    return result;
                }
            }
            return UnitPoint.Empty;
        }

        public UnitPoint GetPointOnShapeBorder(ICanvas icanvas_0, UnitPoint unitPoint_0, ref IDrawObject idrawObject_0, ref double double_0, ref int int_0, bool bool_0 = true)
        {
            UnitPoint result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
            if (!result.IsEmpty)
            {
                idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer;
                return result;
            }
            if (bool_0)
            {
                if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
                {
                    result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape;
                        return result;
                    }
                }
                if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                {
                    result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape;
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
                    result = smethod_1(closeShapeTool.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (result.IsEmpty)
                    {
                        if (bool_0)
                        {
                            if (closeShapeTool.TopBevelCloseShape != null)
                            {
                                result = smethod_1(closeShapeTool.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                                if (!result.IsEmpty)
                                {
                                    int_0 = num;
                                    idrawObject_0 = closeShapeTool.TopBevelCloseShape;
                                    return result;
                                }
                            }
                            if (closeShapeTool.BottomBevelCloseShape != null)
                            {
                                result = smethod_1(closeShapeTool.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                                if (!result.IsEmpty)
                                {
                                    break;
                                }
                            }
                        }
                        num++;
                        continue;
                    }
                    idrawObject_0 = closeShapeTool;
                    int_0 = num;
                    return result;
                }
                foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
                {
                    result = smethod_1(markingShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_0 = markingShape;
                        return result;
                    }
                }
                foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
                {
                    result = smethod_1(openShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_0 = openShape;
                        return result;
                    }
                }
                foreach (IDrawObject commonCutObject in CAMShapeParam.CommonCutObjects)
                {
                    result = smethod_1(commonCutObject.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_0 = commonCutObject;
                        return result;
                    }
                }
                return UnitPoint.Empty;
            }
            int_0 = num;
            idrawObject_0 = closeShapeTool.BottomBevelCloseShape;
            return result;
        }

        public UnitPoint GetPointOnShapeBorder(ICanvas icanvas_0, UnitPoint unitPoint_0, ref IDrawObject idrawObject_0, ref IDrawObject idrawObject_1, ref double double_0, ref int int_0, ref BevelCuttingType bevelCuttingType_0, bool bool_0 = true, bool bool_1 = false)
        {
            UnitPoint result = smethod_2(CAMShapeParam.ClosedShapeOuterLayer, unitPoint_0, icanvas_0, ref double_0, bool_1);
            if (!result.IsEmpty)
            {
                idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer;
                return result;
            }
            if (bool_0)
            {
                if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null)
                {
                    result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_1 = CAMShapeParam.ClosedShapeOuterLayer;
                        idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape;
                        bevelCuttingType_0 = BevelCuttingType.Top;
                        return result;
                    }
                }
                if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null)
                {
                    result = smethod_1(CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_1 = CAMShapeParam.ClosedShapeOuterLayer;
                        idrawObject_0 = CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape;
                        bevelCuttingType_0 = BevelCuttingType.Bottom;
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
                    result = smethod_2(closeShapeTool, unitPoint_0, icanvas_0, ref double_0, bool_1);
                    if (result.IsEmpty)
                    {
                        if (bool_0)
                        {
                            if (closeShapeTool.TopBevelCloseShape != null)
                            {
                                result = smethod_1(closeShapeTool.TopBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                                if (!result.IsEmpty)
                                {
                                    int_0 = num;
                                    idrawObject_1 = closeShapeTool;
                                    idrawObject_0 = closeShapeTool.TopBevelCloseShape;
                                    bevelCuttingType_0 = BevelCuttingType.Top;
                                    return result;
                                }
                            }
                            if (closeShapeTool.BottomBevelCloseShape != null)
                            {
                                result = smethod_1(closeShapeTool.BottomBevelCloseShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                                if (!result.IsEmpty)
                                {
                                    break;
                                }
                            }
                        }
                        num++;
                        continue;
                    }
                    idrawObject_0 = closeShapeTool;
                    int_0 = num;
                    return result;
                }
                foreach (CloseShapeTool markingShape in CAMShapeParam.MarkingShapes)
                {
                    result = smethod_1(markingShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_0 = markingShape;
                        return result;
                    }
                }
                foreach (CloseShapeTool openShape in CAMShapeParam.OpenShapes)
                {
                    result = smethod_1(openShape.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_0 = openShape;
                        return result;
                    }
                }
                foreach (IDrawObject commonCutObject in CAMShapeParam.CommonCutObjects)
                {
                    result = smethod_1(commonCutObject.GetPolylinePoints(isAllPoints: true), unitPoint_0, icanvas_0, ref double_0);
                    if (!result.IsEmpty)
                    {
                        idrawObject_0 = commonCutObject;
                        return result;
                    }
                }
                return UnitPoint.Empty;
            }
            int_0 = num;
            idrawObject_1 = closeShapeTool;
            idrawObject_0 = closeShapeTool.BottomBevelCloseShape;
            bevelCuttingType_0 = BevelCuttingType.Bottom;
            return result;
        }

        private static UnitPoint smethod_1(IList<UnitPoint> ilist_0, UnitPoint unitPoint_0, ICanvas icanvas_0, ref double double_0)
        {
            if (ilist_0 == null)
            {
                return UnitPoint.Empty;
            }
            int num = ilist_0.Count - 1;
            double num2 = icanvas_0.CoOrdinateSys.GetHitWidth();
            if (num2 > 3.0)
            {
                num2 = 3.0;
            }
            int num3 = 0;
            while (true)
            {
                if (num3 < num)
                {
                    if (LineHelper.IsPointInLine(ilist_0[num3], ilist_0[num3 + 1], unitPoint_0, num2))
                    {
                        break;
                    }
                    num3++;
                    continue;
                }
                return UnitPoint.Empty;
            }
            double_0 = LineHelper.LineAngle(ilist_0[num3], ilist_0[num3 + 1]);
            return LineHelper.NearestPointOnLine(ilist_0[num3], ilist_0[num3 + 1], unitPoint_0, bool_0: false);
        }

        private static UnitPoint smethod_2(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_0, ICanvas icanvas_0, ref double double_0, bool bool_0 = false)
        {
            double num = icanvas_0.CoOrdinateSys.GetHitWidth();
            if (num > 3.0)
            {
                num = 3.0;
            }
            return closeShapeTool_0.GetExactPointOnShapeBorder(unitPoint_0, bool_0: true, ref double_0, num, bool_0);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            if (method_35(canvas))
            {
                return method_34(point, canvas);
            }
            if (method_36(canvas))
            {
                return method_37(point, canvas);
            }
            return ContainsMaterialPoint(point);
        }

        internal bool ContainsMaterialPoint(UnitPoint point) =>
            CAMShapeParam.ClosedShapeOuterLayer.IsPointInside(point) &&
            CAMShapeParam.ClosedShapeInnerObjects.All(hole => !hole.IsPointInside(point));

        private bool method_34(UnitPoint unitPoint_0, ICanvas icanvas_0)
        {
            if (CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
            {
                return true;
            }
            foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (closedShapeInnerObject.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
                {
                    return true;
                }
            }
            return false;
        }

        private bool method_35(ICanvas icanvas_0)
        {
            if (!(icanvas_0 is CommonCanvas wPFCommonCanvas))
            {
                return false;
            }
            if (!(wPFCommonCanvas.CurrentCommand is BevelCommand))
            {
                return wPFCommonCanvas.CurrentCommand is DeleteBevelCommand;
            }
            return true;
        }

        private bool method_36(ICanvas icanvas_0)
        {
            if (!(icanvas_0 is CommonCanvas wPFCommonCanvas))
            {
                return false;
            }
            return wPFCommonCanvas.CurrentCommand is ExtendBevelCommand;
        }

        private bool method_37(UnitPoint unitPoint_0, ICanvas icanvas_0)
        {
            if (CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null && CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
            {
                return true;
            }
            if (CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null && CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
            {
                return true;
            }
            foreach (CloseShapeTool closedShapeInnerObject in CAMShapeParam.ClosedShapeInnerObjects)
            {
                if (closedShapeInnerObject.TopBevelCloseShape == null || !closedShapeInnerObject.TopBevelCloseShape.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
                {
                    if (closedShapeInnerObject.BottomBevelCloseShape != null && closedShapeInnerObject.BottomBevelCloseShape.CloseShapeParam.DrawingObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(icanvas_0, unitPoint_0)))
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

        public override Entity GetDXFEntity()
        {
            return null;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
            CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.GetGCodeEntity(sr, hasBevelLead, bevelCutting);
            });
            CAMShapeParam.ClosedShapeOuterLayer.GetGCodeEntity(sr, hasBevelLead, bevelCutting);
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            List<UnitPoint> list_0 = new();
            list_0.AddRange(CAMShapeParam.ClosedShapeOuterLayer.GetPolylinePoints(isAllPoints: false));
            CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                list_0.AddRange(closeShapeTool_0.GetPolylinePoints(isAllPoints: false));
            });
            return list_0.ToArray();
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            List<UnitPoint> list_0 = new();
            list_0.AddRange(CAMShapeParam.ClosedShapeOuterLayer.GetPolyLinePointsForDirection());
            CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                list_0.AddRange(closeShapeTool_0.GetPolyLinePointsForDirection());
            });
            return list_0.ToArray();
        }

        public bool IsIntersectWith(CAMShapeTool camshapeTool_0)
        {
            return CAMShapeParam.ClosedShapeOuterLayer.IsIntersectWith(camshapeTool_0.CAMShapeParam.ClosedShapeOuterLayer);
        }

        public List<IDrawObject> GetDrawingObjects()
        {
            List<IDrawObject> list = new();
            if (CAMShapeParam.ClosedShapeOuterLayer != null)
            {
                list.AddRange(CAMShapeParam.ClosedShapeOuterLayer.CloseShapeParam.DrawingObjects);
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
                List<IDrawObject> list2 = CAMShapeParam.MarkingShapes.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList();
                list2.ForEach((IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Marking;
                });
                list.AddRange(list2);
            }
            if (!CAMShapeParam.OpenShapes.IsNullOrEmpty())
            {
                List<IDrawObject> list3 = CAMShapeParam.OpenShapes.SelectMany((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.CloseShapeParam.DrawingObjects).ToList();
                list3.ForEach((IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
                });
                list.AddRange(list3);
            }
            if (!CAMShapeParam.CommonCutObjects.IsNullOrEmpty())
            {
                List<IDrawObject> list4 = CAMShapeParam.CommonCutObjects.ToList();
                list4.ForEach((IDrawObject idrawObject_0) =>
                {
                    idrawObject_0.OperationMode.Mode = CommonEnums.eOperationMode.Cutting;
                });
                list.AddRange(list4);
            }
            return list;
        }

        public override double Area()
        {
            double num = CAMShapeParam.ClosedShapeOuterLayer.Area();
            double num2 = CAMShapeParam.ClosedShapeInnerObjects.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.Area());
            return num - num2;
        }

        public override UnitPoint Minimum()
        {
            return CAMShapeParam.ClosedShapeOuterLayer.Minimum();
        }

        public override UnitPoint Maximum()
        {
            return CAMShapeParam.ClosedShapeOuterLayer.Maximum();
        }

        public double GetNetArea()
        {
            double netArea = CAMShapeParam.ClosedShapeOuterLayer.GetNetArea();
            double num = CAMShapeParam.ClosedShapeInnerObjects.Sum((CloseShapeTool closeShapeTool_0) => closeShapeTool_0.GetNetArea());
            return netArea - num;
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
        {
            List<UnitPoint> candidates = GetContourTools()
                .Select(contour => contour.GetNearestPointOnShape(referencePoint, type))
                .Where(point => !point.IsEmpty && !point.IsNull)
                .ToList();
            return candidates.Count == 0 ? UnitPoint.Empty : PointHelper.GetNearestPoint(referencePoint, candidates);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            List<EndPointsInfo> endpoints = new();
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

        public CAMShapeTool Offset(double double_0, bool bool_0, bool bool_1 = false)
        {
            CloseShapeTool closeShapeTool = bool_1 ? (CAMShapeParam.ClosedShapeOuterLayer.Clone() as CloseShapeTool) : CAMShapeParam.ClosedShapeOuterLayer;
            CloseShapeTool closeShapeTool2 = closeShapeTool.Offset(double_0, bool_0, bool_1);
            if (closeShapeTool2 == null)
            {
                return null;
            }
            double double_1 = double_0 * 2.0;
            int int_0 = CAMShapeParam.ClosedShapeInnerObjects.Count;
            List<CloseShapeTool> list_0 = bool_1 ? CAMShapeParam.ClosedShapeInnerObjects.Select((CloseShapeTool closeShapeTool3) => closeShapeTool3.Clone() as CloseShapeTool).ToList() : CAMShapeParam.ClosedShapeInnerObjects;
            List<CloseShapeTool> list = new();
            list.Add(closeShapeTool2);
            List<CloseShapeTool> list2 = list;
            bool_0 = !bool_0;
            CloseShapeTool[] closeShapeTool_0 = new CloseShapeTool[int_0];
            Parallel.For(0, int_0, (int num) =>
            {
                CloseShapeTool closeShapeTool3 = list_0[num];
                RectangleF boundingBox = closeShapeTool3.BoundingBox;
                if (!boundingBox.Height.LessOrEqualsInPrecision(double_1, 0.001) && !boundingBox.Width.LessOrEqualsInPrecision(double_1, 0.001))
                {
                    if (Data == null && int_0 > 1 && closeShapeTool3.IsOuterShape)
                    {
                        closeShapeTool3.IsOuterShape = true;
                    }
                    else
                    {
                        closeShapeTool3.IsOuterShape = false;
                    }
                    CloseShapeTool closeShapeTool4 = closeShapeTool3.Offset(double_0, bool_0);
                    if (closeShapeTool4 != null)
                    {
                        closeShapeTool_0[num] = closeShapeTool4;
                    }
                }
            });
            list2.AddRange(closeShapeTool_0.ToList());
            List<CloseShapeTool> list3 = CAMShapeParam.MarkingShapes;
            if (bool_1 && !list3.IsNullOrEmpty())
            {
                list3 = list3.Select((CloseShapeTool closeShapeTool3) => closeShapeTool3.Clone() as CloseShapeTool).ToList();
            }
            List<CloseShapeTool> list4 = CAMShapeParam.OpenShapes;
            if (bool_1 && !list4.IsNullOrEmpty())
            {
                list4 = list4.Select((CloseShapeTool closeShapeTool3) => closeShapeTool3.Clone() as CloseShapeTool).ToList();
            }
            List<IDrawObject> list5 = CAMShapeParam.CommonCutObjects;
            if (bool_1 && !list5.IsNullOrEmpty())
            {
                list5 = list5.Select((IDrawObject idrawObject_0) => idrawObject_0.Clone()).ToList();
            }
            CAMShapeTool cAMShapeTool = CreateCAMShape(list2, list3, list4, list5);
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

        public override IDrawObject Offset(double offsetBy, bool isInsideOffset, CloseShapeTool closeShape, bool canResolveLoops = true)
        {
            CloseShapeTool closeShapeTool = (CloseShapeTool)CAMShapeParam.ClosedShapeOuterLayer.Offset(offsetBy, isInsideOffset, closeShape.Clone() as CloseShapeTool, canResolveLoops);
            if (closeShapeTool == null)
            {
                return null;
            }
            List<CloseShapeTool> list = new();
            bool isInsideOffset2 = !isInsideOffset;
            for (int i = 0; i < CAMShapeParam.ClosedShapeInnerObjects.Count; i++)
            {
                CloseShapeTool closeShapeTool2 = CAMShapeParam.ClosedShapeInnerObjects[i];
                if (closeShapeTool2.BoundingBox.Height.LessOrEqualsInPrecision(offsetBy * 2.0, 0.001) || closeShapeTool2.BoundingBox.Width.LessOrEqualsInPrecision(offsetBy * 2.0, 0.001))
                {
                    continue;
                }
                if (Data == null && CAMShapeParam.ClosedShapeInnerObjects.Count > 1 && CAMShapeParam.ClosedShapeInnerObjects[i].IsOuterShape)
                {
                    closeShapeTool2.IsOuterShape = true;
                }
                else
                {
                    closeShapeTool2.IsOuterShape = false;
                }
                CloseShapeTool closeShape2 = (CloseShapeTool)closeShapeTool2.Clone();
                IDrawObject drawObject = closeShapeTool2.Offset(offsetBy, isInsideOffset2, closeShape2, canResolveLoops: false);
                if (drawObject != null)
                {
                    CAMShapeTool cAMShapeTool = new((drawObject as CloseShapeTool).CloseShapeParam.DrawingObjects);
                    if (cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
                    {
                        list.Add((CloseShapeTool)drawObject);
                    }
                }
            }
            CAMShapeTool camshapeTool_0 = New(Id, closeShapeTool, list, CAMShapeParam.MarkingShapes, CAMShapeParam.OpenShapes, CAMShapeParam.CommonCutObjects);
            camshapeTool_0.Id = Id;
            camshapeTool_0.UniqueID = UniqueID;
            camshapeTool_0.DrawingFillColor = DrawingFillColor;
            camshapeTool_0.Rotation = Rotation;
            camshapeTool_0.RotationAngle = RotationAngle;
            camshapeTool_0.RotationAngleAdjusted = RotationAngleAdjusted;
            CAMShapeTool cAMShapeTool2 = (CAMShapeTool)camshapeTool_0.Clone();
            List<CloseShapeTool> list2 = new();
            list2.Add(cAMShapeTool2.CAMShapeParam.ClosedShapeOuterLayer);
            List<CloseShapeTool> list3 = list2;
            list3.AddRange(cAMShapeTool2.CAMShapeParam.ClosedShapeInnerObjects.ToArray());
            CAMShapeTool cAMShapeTool3 = CreateCAMShapeV2(list3, cAMShapeTool2.CAMShapeParam.MarkingShapes, cAMShapeTool2.CAMShapeParam.OpenShapes, cAMShapeTool2.CAMShapeParam.CommonCutObjects);
            if (cAMShapeTool3 != null)
            {
                return camshapeTool_0;
            }
            return null;
        }

        public override void GetLXDEntity(List<LXDEntity> list, UnitPoint pointOnShape)
        {
            CAMShapeParam.ClosedShapeInnerObjects.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.GetLXDEntity(list, pointOnShape);
            });
            CAMShapeParam.ClosedShapeOuterLayer.GetLXDEntity(list, pointOnShape);
        }

        public CloseShapeTool OffsetPart(double double_0)
        {
            CAMShapeTool cAMShapeTool = (CAMShapeTool)Clone();
            CloseShapeTool closeShapeTool = (CloseShapeTool)cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.Offset(double_0, isInsideOffset: false, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, canResolveLoops: false);
            if (closeShapeTool == null)
            {
                return null;
            }
            if (!closeShapeTool.GeometryOffset.IsZero)
            {
                closeShapeTool.SetBoundingBox();
            }
            return closeShapeTool;
        }

        public CloseShapeTool OffsetPart(double double_0, bool bool_0)
        {
            if (!bool_0)
            {
                return OffsetPart(double_0);
            }
            CAMShapeTool cAMShapeTool = (CAMShapeTool)Clone();
            CloseShapeTool closeShapeTool = (CloseShapeTool)cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer.ReverseOffset(double_0, isInsideOffset: false, cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, handleLoops: true);
            if (!closeShapeTool.GeometryOffset.IsZero)
            {
                closeShapeTool.SetBoundingBox();
            }
            return closeShapeTool;
        }

        public override EntityObject GetNetDXFEntity()
        {
            return null;
        }

        [ProtoAfterDeserialization]
        [OnDeserialized]
        private void method_38(StreamingContext streamingContext_0)
        {
            if (CommoncutGroupId == -1)
            {
                CommoncutGroupId = CommonConstants.DefaultCommonCutGroupId;
            }
        }

    }
}
