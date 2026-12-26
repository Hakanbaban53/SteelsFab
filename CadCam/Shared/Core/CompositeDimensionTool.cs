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
            return ScreenUtils.GetObjectsEnvelope(DimensionParameter.DimensionObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return !DimensionParameter.DimensionObjects.IsNullOrEmpty() && DimensionParameter.DimensionObjects.Any(drawObject => drawObject.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            int hitIndex = -1;
            if (DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                return hitIndex;
            }
            _ = DimensionParameter.DimensionObjects.Any(drawObject => (hitIndex = drawObject.IsHitPoint(canvas, pointToCheck)) != -1);
            return hitIndex;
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
                List<UnitPoint> unitPoints = [];
                foreach (IDrawObject dimensionObject in DimensionParameter.DimensionObjects)
                {
                    if (dimensionObject.ObjectType != CommonEnums.EShape.Text)
                    {
                        unitPoints.Add(ShapeHelper.GetStartPoint(dimensionObject));
                        unitPoints.Add(ShapeHelper.GetEndPoint(dimensionObject));
                    }
                }
                unitPoints = [.. unitPoints.Distinct()];
                {
                    foreach (UnitPoint item in unitPoints)
                    {
                        list.Add(new VertexSnapPoint(this, item));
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
            List<UnitPoint> unitPoints = [];
            foreach (IDrawObject dimensionObject in DimensionParameter.DimensionObjects)
            {
                if (dimensionObject.ObjectType != CommonEnums.EShape.Text)
                {
                    unitPoints.Add(ShapeHelper.GetStartPoint(dimensionObject));
                    unitPoints.Add(ShapeHelper.GetEndPoint(dimensionObject));
                }
            }
            unitPoints = [.. unitPoints.Distinct()];
            foreach (UnitPoint item in unitPoints)
            {
                list.Add(new VertexSnapPoint(this, item));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
        }

        protected void SetDimensionType(CommonEnums.DimensionType dimensionType)
        {
            DimensionType = dimensionType;
        }

        public virtual void UpdateDimensionTool(UnitPoint mousePoint)
        {
        }

        public bool IsAssociated(IDrawObject drawObject)
        {
            DimensionOwnerDetail? dimensionOwnerDetail = FindOwnerDetail(drawObject);
            return dimensionOwnerDetail != null;
        }

        public void UpdateOwnerObject(IDrawObject drawObject, IDrawObject? ownerObject)
        {
            if (ownerObject != null)
            {
                DimensionOwnerDetail? dimensionOwnerDetail = FindOwnerDetail(drawObject);
                if (dimensionOwnerDetail != null)
                {
                    dimensionOwnerDetail.OwnerObject = ownerObject;
                }
            }
        }

        public void UpdateOwnerObjects(IDrawObject drawObject, IDrawObject? ownerObject)
        {
            if (ownerObject == null)
            {
                return;
            }
            if (DimensionParameter.DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                List<DimensionOwnerDetail>? list = FindOwnerDetails(drawObject);
                if (!list.IsNullOrEmpty())
                {
                    list.ForEach(otherDimensionOwnerDetail =>
                    {
                        otherDimensionOwnerDetail.OwnerObject = ownerObject;
                    });
                }
            }
            else
            {
                DimensionOwnerDetail? dimensionOwnerDetail = FindOwnerDetail(drawObject);
                if (dimensionOwnerDetail != null)
                {
                    dimensionOwnerDetail.OwnerObject = ownerObject;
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

        protected netDxf.Blocks.Block? GetDimensionBlock(string blockName)
        {
            if (DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                return null;
            }

            ArgumentNullException.ThrowIfNull(blockName);
            netDxf.Blocks.Block block = DxfExportCompatibility.CreateDimensionBlock(blockName);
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

        private DimensionOwnerDetail? FindOwnerDetail(IDrawObject drawObject)
        {
            if (drawObject != null && !DimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                List<DimensionOwnerDetail> dimensionOwnerDetails = DimensionParameter.DimensionOwnerDetails;
                int num = 0;
                DimensionOwnerDetail dimensionOwnerDetail;
                while (true)
                {
                    if (num < dimensionOwnerDetails.Count)
                    {
                        dimensionOwnerDetail = dimensionOwnerDetails[num];
                        if (dimensionOwnerDetail != null && dimensionOwnerDetail.OwnerObject != null && dimensionOwnerDetail.OwnerObject == drawObject)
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

        private List<DimensionOwnerDetail>? FindOwnerDetails(IDrawObject drawObject)
        {
            return drawObject != null && !DimensionParameter.DimensionOwnerDetails.IsNullOrEmpty()
                ? [.. DimensionParameter.DimensionOwnerDetails.Where((DimensionOwnerDetail dimensionOwnerDetail) => dimensionOwnerDetail.OwnerObject == drawObject)]
                : null;
        }
    }
}
