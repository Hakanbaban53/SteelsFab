using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.Rendering;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;
using ProtoBuf;
using Avalonia.Media;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract]
    internal class CompositeDimensionTool : IDrawObject
    {
        public CompositeDimensionParameter DimensionParameter => (CompositeDimensionParameter)ShapeParam;

        [field: ProtoMember(1)]
        [LegacyName("_DimensionType")]
        public CommonEnums.DimensionType DimensionType { get; private set; }

        public override bool IsCloseShape => false;

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Dimension;

        public override int MaxDrawingPoints => 1;

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            return [];
        }

        public override EntityObject? GetNetDXFEntity()
        {
            return null;
        }

        protected override IDrawObject CloneMembers()
        {
            CompositeDimensionTool clone = new()
            {
                ShapeParam = (CompositeDimensionParameter)DimensionParameter.CloneParameter(),
                DimensionType = DimensionType
            };
            return clone;
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.Done;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, IBrush lineBrush, IDashStyle? strokeStyle, float strokeWidth)
        {
            ArgumentNullException.ThrowIfNull(target);
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            DrawingGroup drawing = CanvasObjectDrawing.Record([this], colors.GetBrush(colors.DimensionColor), strokeWidth);
            target.DrawAvaloniaLayer(drawing, strokeWidth, EdgeMode.Antialias);
        }

        public override string GetInfoAsString()
        {
            return string.Empty;
        }

        public override RectangleF GetRectangle()
        {
            return RectangleHelper.GetFullBoundingRectangle(DimensionParameter.DimensionObjects ?? throw new UnreachableException("DimensionObjects has no value."));
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod5(DimensionParameter.DimensionObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return !DimensionParameter.DimensionObjects.IsNullOrEmpty() && DimensionParameter.DimensionObjects.Any(idrawObject_0 => idrawObject_0.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            int int_0 = -1;
            if (DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                return int_0;
            }
            _ = DimensionParameter.DimensionObjects.Any(idrawObject_0 => (int_0 = idrawObject_0.IsHitPoint(canvas, pointToCheck)) != -1);
            return int_0;
        }

        public override UnitPoint GetCenterPoint()
        {
            return UnitPoint.Empty;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool hasBevelLead = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return [];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.ENearestPointType type)
        {
            return UnitPoint.Null;
        }

        public override UnitPoint Minimum()
        {
            return UnitPoint.Null;
        }

        public override UnitPoint Maximum()
        {
            return UnitPoint.Null;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            if (DimensionParameter != null && !DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                List<ISnapPoint> list = [];
                List<UnitPoint> list2 = [];
                foreach (IDrawObject dimensionObject in DimensionParameter.DimensionObjects)
                {
                    if (dimensionObject.ObjectType != CommonEnums.EShape.Text)
                    {
                        list2.Add(ShapeHelper.GetStartPoint(dimensionObject));
                        list2.Add(ShapeHelper.GetEndPoint(dimensionObject));
                    }
                }
                list2 = [.. list2.Distinct()];
                {
                    foreach (UnitPoint item in list2)
                    {
                        list.Add(new VertextSnapPoint(this, item));
                    }
                    return list;
                }
            }
            return [];
        }

        protected override void NonCalculativeSnapPoints(ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            if (DimensionParameter == null || DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                return;
            }
            List<ISnapPoint> list = [];
            List<UnitPoint> list2 = [];
            foreach (IDrawObject dimensionObject in DimensionParameter.DimensionObjects)
            {
                if (dimensionObject.ObjectType != CommonEnums.EShape.Text)
                {
                    list2.Add(ShapeHelper.GetStartPoint(dimensionObject));
                    list2.Add(ShapeHelper.GetEndPoint(dimensionObject));
                }
            }
            list2 = [.. list2.Distinct()];
            foreach (UnitPoint item in list2)
            {
                list.Add(new VertextSnapPoint(this, item));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
        }

        protected void SetDimensionType(CommonEnums.DimensionType dimensionType0)
        {
            DimensionType = dimensionType0;
        }

        public virtual void UpdateDimensionTool(UnitPoint mousePoint)
        {
        }

        public bool IsAssociated(IDrawObject idrawObject0)
        {
            DimensionOwnerDetail? dimensionOwnerDetail = Method0(idrawObject0);
            return dimensionOwnerDetail != null;
        }

        public void UpdateOwnerObject(IDrawObject idrawObject0, IDrawObject? idrawObject1)
        {
            if (idrawObject1 != null)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = Method0(idrawObject0);
                if (dimensionOwnerDetail != null)
                {
                    dimensionOwnerDetail.OwnerObject = idrawObject1;
                }
            }
        }

        public void UpdateOwnerObjects(IDrawObject idrawObject0, IDrawObject? idrawObject1)
        {
            if (idrawObject1 == null)
            {
                return;
            }
            if (DimensionParameter.DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                List<DimensionOwnerDetail>? list = Method_1(idrawObject0);
                if (!list.IsNullOrEmpty())
                {
                    list.ForEach(dimensionOwnerDetail_0 =>
                    {
                        dimensionOwnerDetail_0.OwnerObject = idrawObject1;
                    });
                }
            }
            else
            {
                DimensionOwnerDetail? dimensionOwnerDetail = Method0(idrawObject0);
                if (dimensionOwnerDetail != null)
                {
                    dimensionOwnerDetail.OwnerObject = idrawObject1;
                }
            }
        }

        public virtual void MoveDimension(UnitPoint offSet, bool moveForcefully = false)
        {
        }

        public virtual void MoveDimension(UnitPoint offSet, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
        }

        public virtual void RotateDimension(double degree, UnitPoint referencePoint)
        {
        }

        public virtual void RotateDimension(double degree, UnitPoint referencePoint, List<DimensionOwnerDetail> participatedOwnerDetails)
        {
        }

        public virtual void ScaleDimension(double xFactor, double yFactor)
        {
        }

        internal override Entity? GetDXFEntity()
        {
            return null;
        }

        public virtual EntityObject? GetNetDxfDimension(string blockName)
        {
            return null;
        }

        protected netDxf.Blocks.Block? GetDimensionBlock(string string0)
        {
            if (DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                return null;
            }

            ArgumentNullException.ThrowIfNull(string0);
            netDxf.Blocks.Block block = DxfExportCompatibility.CreateDimensionBlock(string0);
            foreach (IDrawObject shape in DimensionParameter.DimensionObjects)
            {
                if (shape is CloseShapeTool contour)
                {
                    foreach (IDrawObject edge in contour.CloseShapeParam.DrawingObjects)
                    {
                        if (edge.GetNetDXFEntity() is { } entity)
                        {
                            block.Entities.Add(entity);
                        }
                    }
                }
                else
                {
                    DxfExportCompatibility.AddDimensionGeometry(block, shape);
                }
            }
            return block;
        }

        public virtual void UpdateDimensionPropertiesForOpenedDXF(List<IDrawObject> objectList)
        {
        }

        private DimensionOwnerDetail? Method0(IDrawObject idrawObject_0)
        {
            if (idrawObject_0 != null && !DimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                List<DimensionOwnerDetail> dimensionOwnerDetails = DimensionParameter.DimensionOwnerDetails;
                int num = 0;
                DimensionOwnerDetail dimensionOwnerDetail;
                while (true)
                {
                    if (num < dimensionOwnerDetails.Count)
                    {
                        dimensionOwnerDetail = dimensionOwnerDetails[num];
                        if (dimensionOwnerDetail != null && dimensionOwnerDetail.OwnerObject != null && dimensionOwnerDetail.OwnerObject == idrawObject_0)
                        {
                            break;
                        }
                        num++;
                        continue;
                    }
                    return null;
                }
                return dimensionOwnerDetail;
            }
            return null;
        }

        private List<DimensionOwnerDetail>? Method_1(IDrawObject idrawObject_0)
        {
            return idrawObject_0 != null && !DimensionParameter.DimensionOwnerDetails.IsNullOrEmpty()
                ? [.. DimensionParameter.DimensionOwnerDetails.Where((DimensionOwnerDetail dimensionOwnerDetail_0) => dimensionOwnerDetail_0.OwnerObject == idrawObject_0)]
                : null;
        }
    }
}
