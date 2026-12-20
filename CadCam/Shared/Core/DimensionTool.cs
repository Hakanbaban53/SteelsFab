using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SteelsCAM.CadCam.ShapeHelpers;
using netDxf;
using netDxf.Entities;
using DXFLibrary;
using ProtoBuf;
using Avalonia;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    // The original CCA dimension type is still supported alongside CompositeDimensionTool.
    public class DimensionTool : IDrawObject
    {
        private static int blockID = -1;

        [ProtoMember(1)]
        public UnitPoint Point1 { get; set; }

        [ProtoMember(2)]
        public UnitPoint Point2 { get; set; }

        [ProtoMember(3)]
        public UnitPoint PointOfDirection { get; set; }

        public DimensionParameter DimensionParam => (DimensionParameter)ShapeParam;

        public override bool IsCloseShape => false;

        public override CommonEnums.eShape ObjectType => CommonEnums.eShape.Dimension;

        public DimensionTool()
        {
        }

        public override int MaxDrawingPoints
        {
            get => 3;
        }

        private DimensionTool(DimensionParameter dimensionParameter_0)
        {
            switch (dimensionParameter_0.DimensionType)
            {
                case CommonEnums.DimensionType.Horizontal:
                case CommonEnums.DimensionType.Vertical:
                case CommonEnums.DimensionType.Align:
                    ShapeParam = new DimensionParameter(dimensionParameter_0)
                    {
                        AssociatedIDrawObjects = dimensionParameter_0.AssociatedIDrawObjects
                    };
                    break;
                case CommonEnums.DimensionType.Angular:
                    ShapeParam = new DimensionParameter(dimensionParameter_0.Object1, dimensionParameter_0.Object2, dimensionParameter_0.DimensionLocationPoint, dimensionParameter_0.DimensionType, dimensionParameter_0.DimensionObjects, dimensionParameter_0.DimensionText)
                    {
                        AssociatedIDrawObjects = dimensionParameter_0.AssociatedIDrawObjects,
                        ArcCenterPoint = dimensionParameter_0.ArcCenterPoint,
                        ReferencedLine1 = dimensionParameter_0.ReferencedLine1,
                        ReferencedLine2 = dimensionParameter_0.ReferencedLine2
                    };
                    break;
                case CommonEnums.DimensionType.Diameter:
                    ShapeParam = new DimensionParameter(dimensionParameter_0.Object1, dimensionParameter_0.DimensionLocationPoint, dimensionParameter_0.DimensionType, dimensionParameter_0.DimensionObjects, dimensionParameter_0.DimensionText)
                    {
                        AssociatedIDrawObjects = dimensionParameter_0.AssociatedIDrawObjects
                    };
                    break;
                case CommonEnums.DimensionType.Diagonal:
                    break;
            }
        }

        public static DimensionTool GetDimesion(DimensionParameter dimensionParameter_0)
        {
            return new DimensionTool(dimensionParameter_0);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            // Dimensions are annotations and do not expose a machinable endpoint path.
            return new List<EndPointsInfo>();
        }

        protected override IDrawObject CloneMembers()
        {
            return new DimensionTool(DimensionParam);
        }

        public override CommonEnums.eDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.eDrawObjectMouseDown.Done;
        }

        public override string GetInfoAsString()
        {
            return $"{DimensionParam.DimensionType}: First Point:{DimensionParam.DimensionReferencePoint1} Second Point: {DimensionParam.DimensionReferencePoint2} Dimension Value: {DimensionParam.DimensionText}";
        }

        public override DrawingGeometry.RectangleF GetRectangle()
        {
            return RectangleHelper.GetFullBoundingRectangle(DimensionParam.DimensionObjects);
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.smethod_5(DimensionParam.DimensionObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return DimensionParam.DimensionObjects.Any((IDrawObject idrawObject_0) => idrawObject_0.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            int int_0 = -1;
            DimensionParam.DimensionObjects.Any((IDrawObject idrawObject_0) => (int_0 = idrawObject_0.IsHitPoint(canvas, pointToCheck)) != -1);
            return int_0;
        }

        public override UnitPoint GetCenterPoint()
        {
            return UnitPoint.Empty;
        }

        public Block GetDXFBlock()
        {
            Block block = new();
            block.SetHandle(blockID.ToString());
            block.AddData(100, "AcDbEntity");
            block.SetLayer("Dimensions");
            block.AddData(100, "AcDbBlockBegin");
            block.SetName("*D" + blockID);
            block.AddData(70, (short)65);
            block.AddData(10, 0.0);
            block.AddData(20, 0.0);
            foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
            {
                if (dimensionObject is TextTool)
                {
                    TextTool textTool = (TextTool)dimensionObject;
                    block.method_0(textTool.GetDimensionDXFEntity());
                }
                else
                {
                    block.method_0(dimensionObject.GetDXFEntity());
                }
            }
            StringBuilder stringBuilder = new();
            stringBuilder.Append("ENDBLK\n");
            stringBuilder.Append("5\n");
            stringBuilder.Append(blockID.ToString());
            stringBuilder.Append("\n100\n");
            stringBuilder.Append("AcDbEntity\n");
            stringBuilder.Append("8\n");
            stringBuilder.Append("0\n");
            stringBuilder.Append("100\n");
            stringBuilder.Append("AcDbBlockEnd");
            block.data_1 = new DXFLibrary.Data(0, stringBuilder.ToString());
            return block;
        }

        public override Entity GetDXFEntity()
        {
            blockID++;
            System.Drawing.PointF pointF_ = new((float)DimensionParam.DimensionReferencePoint1.XWhole, (float)DimensionParam.DimensionReferencePoint1.YWhole);
            System.Drawing.PointF pointF_2 = new((float)DimensionParam.DimensionReferencePoint2.XWhole, (float)DimensionParam.DimensionReferencePoint2.YWhole);
            System.Drawing.PointF pointF_3 = new((float)DimensionParam.DimensionLocationPoint.XWhole, (float)DimensionParam.DimensionLocationPoint.YWhole);
            System.Drawing.PointF pointF_4 = new(0f, 0f);
            string string_ = "*D" + blockID;
            DXFLibrary.Dimension dimension = new("Dimensions", string_, pointF_, pointF_2, pointF_3, pointF_4, DimensionParam.DimensionType, OperationMode.ToColorCode(), DimensionParam.DimensionText, bool_1: false);
            if (DimensionParam.DimensionType == CommonEnums.DimensionType.Angular)
            {
                if (DimensionParam.Object1 is LineTool && DimensionParam.Object2 is LineTool)
                {
                    LineTool @object = DimensionParam.Object1 as LineTool;
                    LineTool object2 = DimensionParam.Object2 as LineTool;
                    dimension.Object1 = @object;
                    dimension.Object2 = object2;
                    dimension.ArcDefinitionPoint = new DrawingGeometry.PointF(DimensionParam.ArcCenterPoint.XWhole, DimensionParam.ArcCenterPoint.YWhole);
                    dimension.SetData(DimensionParam.DimensionType);
                }
            }
            else if (DimensionParam.DimensionType == CommonEnums.DimensionType.Diameter)
            {
                if (DimensionParam.DimensionObjects == null || DimensionParam.DimensionObjects.Count < 5)
                {
                    return null;
                }
                LineTool lineTool;
                if (DimensionParam.DimensionObjects[0] is LineTool)
                {
                    lineTool = (LineTool)DimensionParam.DimensionObjects[0];
                }
                else
                {
                    if (!(DimensionParam.DimensionObjects[1] is LineTool))
                    {
                        return null;
                    }
                    lineTool = (LineTool)DimensionParam.DimensionObjects[1];
                }

                new UnitPoint(0.0, 0.0);
                double num;
                UnitPoint unitPoint;
                if (DimensionParam.Object1 is CircleTool)
                {
                    CircleTool circleTool = (CircleTool)DimensionParam.Object1;
                    unitPoint = circleTool.CircleParam.CenterPoint;
                    num = circleTool.CircleParam.Radius;
                }
                else if (DimensionParam.Object1 is ArcTool)
                {
                    ArcTool arcTool = (ArcTool)DimensionParam.Object1;
                    unitPoint = arcTool.ArcParam.CenterPoint;
                    num = arcTool.ArcParam.Radius;
                }
                else
                {
                    if (!(DimensionParam.Object1 is CurveTool))
                    {
                        return null;
                    }
                    CurveTool curveTool = (CurveTool)DimensionParam.Object1;
                    unitPoint = curveTool.CurveParam.CenterPoint;
                    num = curveTool.CurveParam.Radius;
                }
                UnitPoint unitPoint2 = CircleHelper.PointOnCircleAtAngle(unitPoint, 0.0 - num, lineTool.LineParam.Angle);
                dimension.CircumferencePoint = new DrawingGeometry.PointF(lineTool.LineParam.EndPoint.XWhole, lineTool.LineParam.EndPoint.YWhole);
                dimension.OppositeCircumferencePoint = new DrawingGeometry.PointF(unitPoint2.XWhole, unitPoint2.YWhole);
                dimension.SetData(DimensionParam.DimensionType);
            }
            return dimension;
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

        public override EntityObject GetNetDXFEntity()
        {
            return null;
        }

        public EntityObject GetNetDxfDimension(string string_0)
        {
            netDxf.Blocks.Block block = DxfExportCompatibility.CreateDimensionBlock(string_0);
            foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
            {
                if (dimensionObject is TextTool)
                {
                    TextTool textTool = (TextTool)dimensionObject;
                    block.Entities.Add(textTool.GetNetDimensionDXFEntity());
                }
                else
                {
                    block.Entities.Add(dimensionObject.GetNetDXFEntity());
                }
            }
            switch (DimensionParam.DimensionType)
            {
                case CommonEnums.DimensionType.Horizontal:
                case CommonEnums.DimensionType.Vertical:
                    {
                        LinearDimension linearDimension = new();
                        linearDimension.FirstReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint1.XWhole, DimensionParam.DimensionReferencePoint1.YWhole);
                        linearDimension.SecondReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint2.XWhole, DimensionParam.DimensionReferencePoint2.YWhole);
                        linearDimension.SetDxfDefinitionPoint(new Vector3(DimensionParam.DimensionLocationPoint.XWhole, DimensionParam.DimensionLocationPoint.YWhole, 0.0));
                        linearDimension.Rotation = (DimensionParam.DimensionType == CommonEnums.DimensionType.Vertical) ? 90 : 0;
                        linearDimension.Block = block;
                        return linearDimension;
                    }
                case CommonEnums.DimensionType.Align:
                    {
                        AlignedDimension alignedDimension = new();
                        alignedDimension.FirstReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint1.XWhole, DimensionParam.DimensionReferencePoint1.YWhole);
                        alignedDimension.SecondReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint2.XWhole, DimensionParam.DimensionReferencePoint2.YWhole);
                        alignedDimension.SetDxfDefinitionPoint(new Vector3(DimensionParam.DimensionLocationPoint.XWhole, DimensionParam.DimensionLocationPoint.YWhole, 0.0));
                        alignedDimension.Block = block;
                        return alignedDimension;
                    }
                case CommonEnums.DimensionType.Angular:
                    if (DimensionParam.Object1 is LineTool && DimensionParam.Object2 is LineTool)
                    {
                        LineTool lineTool2 = DimensionParam.Object1 as LineTool;
                        LineTool lineTool3 = DimensionParam.Object2 as LineTool;
                        Angular2LineDimension angular2LineDimension = new(new netDxf.Entities.Line(new Vector2(lineTool2.LineParam.StartPoint.XWhole, lineTool2.LineParam.StartPoint.YWhole), new Vector2(lineTool2.LineParam.EndPoint.XWhole, lineTool2.LineParam.EndPoint.YWhole)), new netDxf.Entities.Line(new Vector2(lineTool3.LineParam.StartPoint.XWhole, lineTool3.LineParam.StartPoint.YWhole), new Vector2(lineTool3.LineParam.EndPoint.XWhole, lineTool3.LineParam.EndPoint.YWhole)), 1.0);
                        angular2LineDimension.SetDxfArcDefinitionPoint(new Vector3(DimensionParam.ArcCenterPoint.XWhole, DimensionParam.ArcCenterPoint.YWhole, 0.0));
                        angular2LineDimension.SetDxfDefinitionPoint(new Vector3(lineTool3.LineParam.EndPoint.XWhole, lineTool3.LineParam.EndPoint.YWhole, 0.0));
                        angular2LineDimension.Block = block;
                        return angular2LineDimension;
                    }
                    goto default;
                default:
                    return null;
                case CommonEnums.DimensionType.Diameter:
                    if (DimensionParam.DimensionObjects != null && DimensionParam.DimensionObjects.Count >= 5)
                    {
                        LineTool lineTool;
                        if (DimensionParam.DimensionObjects[0] is LineTool)
                        {
                            lineTool = (LineTool)DimensionParam.DimensionObjects[0];
                        }
                        else
                        {
                            if (!(DimensionParam.DimensionObjects[1] is LineTool))
                            {
                                return null;
                            }
                            lineTool = (LineTool)DimensionParam.DimensionObjects[1];
                        }

                        new UnitPoint(0.0, 0.0);
                        double num;
                        UnitPoint unitPoint;
                        if (DimensionParam.Object1 is CircleTool)
                        {
                            CircleTool circleTool = (CircleTool)DimensionParam.Object1;
                            unitPoint = circleTool.CircleParam.CenterPoint;
                            num = circleTool.CircleParam.Radius;
                        }
                        else if (DimensionParam.Object1 is ArcTool)
                        {
                            ArcTool arcTool = (ArcTool)DimensionParam.Object1;
                            unitPoint = arcTool.ArcParam.CenterPoint;
                            num = arcTool.ArcParam.Radius;
                        }
                        else
                        {
                            if (!(DimensionParam.Object1 is CurveTool))
                            {
                                return null;
                            }
                            CurveTool curveTool = (CurveTool)DimensionParam.Object1;
                            unitPoint = curveTool.CurveParam.CenterPoint;
                            num = curveTool.CurveParam.Radius;
                        }
                        UnitPoint unitPoint2 = CircleHelper.PointOnCircleAtAngle(unitPoint, 0.0 - num, lineTool.LineParam.Angle);
                        DiametricDimension diametricDimension = new();
                        diametricDimension.SetDxfDefinitionPoint(new Vector3(unitPoint2.XWhole, unitPoint2.YWhole, 0.0));
                        diametricDimension.SetDxfCircumferencePoint(new Vector3(lineTool.LineParam.EndPoint.XWhole, lineTool.LineParam.EndPoint.YWhole, 0.0));
                        diametricDimension.Block = block;
                        return diametricDimension;
                    }
                    return null;
            }
        }

        private UnitPoint method_1()
        {
            if (DimensionParam.DimensionObjects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Text) is TextTool textTool && !string.IsNullOrEmpty(textTool.TextParam.Text.Trim()))
            {
                TextParameter textParam = textTool.TextParam;
                double dimensionTextSize = CommonDimensionHelper.GetDimensionTextSize();
                Size textBoundingBox = DimensionParam.GetTextSize(textParam.Text, dimensionTextSize);
                UnitPoint unitPoint = new(textParam.FirstPoint.X + textBoundingBox.Width / 2.0, textParam.FirstPoint.Y - textBoundingBox.Height / 2.0);
                if (!(DimensionParam.DimensionObjects.FirstOrDefault((IDrawObject idrawObject_0) => idrawObject_0.ObjectType == CommonEnums.eShape.Curve) is CurveTool curveTool))
                {
                    return unitPoint;
                }
                double double_ = LineHelper.LineAngleR(curveTool.CurveParam.CenterPoint, unitPoint, 0.0);
                return HitUtil.LineEndpointFloating(curveTool.CurveParam.CenterPoint, double_, curveTool.CurveParam.Radius, bool_0: false);
            }
            return UnitPoint.Null;
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject newDrawingObject)
        {
            if (DimensionParam != null && DimensionParam.DimensionObjects != null)
            {
                List<ISnapPoint> list = new();
                List<UnitPoint> list2 = new();
                foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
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
            if (DimensionParam == null || DimensionParam.DimensionObjects == null)
            {
                return;
            }
            List<ISnapPoint> list = new();
            List<UnitPoint> list2 = new();
            foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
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

    }
}
