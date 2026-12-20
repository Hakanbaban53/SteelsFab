using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SteelsCAM.CadCam.Rendering;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.DrawingGeometry;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;
using Avalonia.Media;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract]
    public class CompositeDimensionTool : IDrawObject
    {
        [ProtoMember(1)]
        private CommonEnums.DimensionType _DimensionType;

        public CompositeDimensionParameter DimensionParameter => (CompositeDimensionParameter)ShapeParam;

        public CommonEnums.DimensionType DimensionType => _DimensionType;

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Dimension;

        public override int MaxDrawingPoints
        {
            get => 1;
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            return new List<EndPointsInfo>();
        }

        public override EntityObject GetNetDXFEntity()
        {
            return null;
        }

        protected override IDrawObject CloneMembers()
        {
            CompositeDimensionTool clone = new()
            {
                ShapeParam = DimensionParameter?.CloneParameter() as CompositeDimensionParameter
            };
            clone._DimensionType = _DimensionType;
            return clone;
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override void DrawShapeDx(CanvasRenderTarget target, ICanvas canvas, Avalonia.Media.IBrush lineBrush, Avalonia.Media.IDashStyle strokeStyle, float strokeWidth)
        {
            DisplayColors colors = target.DisplayBrush.DisplayColor;
            DrawingGroup drawing = CanvasObjectDrawing.Record([this], colors.GetBrush(colors.DimensionColor), strokeWidth);
            target.DrawAvaloniaLayer(drawing, strokeWidth, Avalonia.Media.EdgeMode.Antialias);
        }

        public override string GetInfoAsString()
        {
            return string.Empty;
        }

        public override RectangleF GetRectangle()
        {
            return RectangleHelper.GetFullBoundingRectangle(DimensionParameter.DimensionObjects);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_5(DimensionParameter.DimensionObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            if (DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                return false;
            }
            return DimensionParameter.DimensionObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            int int_0 = -1;
            if (DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                return int_0;
            }
            DimensionParameter.DimensionObjects.Any((IDrawObject idrawObject_0) => (int_0 = idrawObject_0.IsHitPoint(canvas, pointToCheck)) != -1);
            return int_0;
        }

        public override UnitPoint GetCenterPoint()
        {
            return UnitPoint.Empty;
        }

        public override void GetGCodeEntity(StreamWriter sr, bool isCircle = false, BevelCuttingType bevelCutting = BevelCuttingType.Side)
        {
        }

        public override UnitPoint[] GetPolylinePoints(bool isAllPoints)
        {
            return new UnitPoint[0];
        }

        public override UnitPoint[] GetPolyLinePointsForDirection()
        {
            return GetPolylinePoints(isAllPoints: false);
        }

        public override UnitPoint GetNearestPointOnShape(UnitPoint referencePoint, CommonEnums.eNearestPointType type)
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

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            if (DimensionParameter != null && !DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                List<ISnapPoint> list = new();
                List<UnitPoint> list2 = new();
                foreach (IDrawObject dimensionObject in DimensionParameter.DimensionObjects)
                {
                    if (dimensionObject.ObjectType != CommonEnums.eShape.Text)
                    {
                        list2.Add(ShapeHelper.GetStartPoint(dimensionObject));
                        list2.Add(ShapeHelper.GetEndPoint(dimensionObject));
                    }
                }
                list2 = list2.Distinct().ToList();
                {
                    foreach (UnitPoint item in list2)
                    {
                        list.Add(new VertextSnapPoint(this, item));
                    }
                    return list;
                }
            }
            return null;
        }

        protected override void NonCalculativeSnapPoints(ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            if (DimensionParameter == null || DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                return;
            }
            List<ISnapPoint> list = new();
            List<UnitPoint> list2 = new();
            foreach (IDrawObject dimensionObject in DimensionParameter.DimensionObjects)
            {
                if (dimensionObject.ObjectType != CommonEnums.eShape.Text)
                {
                    list2.Add(ShapeHelper.GetStartPoint(dimensionObject));
                    list2.Add(ShapeHelper.GetEndPoint(dimensionObject));
                }
            }
            list2 = list2.Distinct().ToList();
            foreach (UnitPoint item in list2)
            {
                list.Add(new VertextSnapPoint(this, item));
            }
            ShapeParam.AddNonCalculativeSnapPoints(CommonEnums.SnapPointType.VertexSnapPoint, list);
        }

        protected void SetDimensionType(CommonEnums.DimensionType dimensionType_0)
        {
            _DimensionType = dimensionType_0;
        }

        public virtual void UpdateDimensionTool(UnitPoint mousePoint)
        {
        }

        public bool IsAssociated(IDrawObject idrawObject_0)
        {
            DimensionOwnerDetail dimensionOwnerDetail = method_0(idrawObject_0);
            if (dimensionOwnerDetail == null)
            {
                return false;
            }
            return true;
        }

        public void UpdateOwnerObject(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_1 != null)
            {
                DimensionOwnerDetail dimensionOwnerDetail = method_0(idrawObject_0);
                if (dimensionOwnerDetail != null)
                {
                    dimensionOwnerDetail.OwnerObject = idrawObject_1;
                }
            }
        }

        public void UpdateOwnerObjects(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
        {
            if (idrawObject_1 == null)
            {
                return;
            }
            if (DimensionParameter.DimensionOwnerType == CommonEnums.DimensionOwnerType.SingleOwner)
            {
                List<DimensionOwnerDetail> list = method_1(idrawObject_0);
                if (!list.IsNullOrEmpty())
                {
                    list.ForEach((DimensionOwnerDetail dimensionOwnerDetail_0) =>
                    {
                        dimensionOwnerDetail_0.OwnerObject = idrawObject_1;
                    });
                }
            }
            else
            {
                DimensionOwnerDetail dimensionOwnerDetail = method_0(idrawObject_0);
                if (dimensionOwnerDetail != null)
                {
                    dimensionOwnerDetail.OwnerObject = idrawObject_1;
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

        public override Entity GetDXFEntity()
        {
            return null;
        }

        public virtual EntityObject GetNetDxfDimension(string blockName)
        {
            return null;
        }

        protected netDxf.Blocks.Block GetDimensionBlock(string string_0)
        {
            if (DimensionParameter.DimensionObjects.IsNullOrEmpty())
            {
                return null;
            }
            netDxf.Blocks.Block block = DxfExportCompatibility.CreateDimensionBlock(string_0);
            List<IDrawObject> list = DimensionParameter.DimensionObjects.ToList();
            for (int i = 0; i < list.Count; i++)
            {
                IDrawObject drawObject = list[i];
                if (drawObject is TextTool)
                {
                    block.Entities.Add((drawObject as TextTool).GetNetDimensionDXFEntity());
                }
                else if (drawObject is CloseShapeTool)
                {
                    List<IDrawObject> drawingObjects = (drawObject as CloseShapeTool).CloseShapeParam.DrawingObjects;
                    for (int j = 0; j < drawingObjects.Count; j++)
                    {
                        block.Entities.Add(drawingObjects[j].GetNetDXFEntity());
                    }
                }
                else
                {
                    block.Entities.Add(drawObject.GetNetDXFEntity());
                }
            }
            return block;
        }

        public virtual void UpdateDimensionPropertiesForOpenedDXF(List<IDrawObject> objectList)
        {
        }

        private DimensionOwnerDetail method_0(IDrawObject idrawObject_0)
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

        private List<DimensionOwnerDetail> method_1(IDrawObject idrawObject_0)
        {
            if (idrawObject_0 != null && !DimensionParameter.DimensionOwnerDetails.IsNullOrEmpty())
            {
                return DimensionParameter.DimensionOwnerDetails.Where((DimensionOwnerDetail dimensionOwnerDetail_0) => dimensionOwnerDetail_0.OwnerObject == idrawObject_0).ToList();
            }
            return null;
        }
    }
}
