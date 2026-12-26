using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using netDxf;
using netDxf.Entities;
using SteelsFab.CadCam.Shared.DXFLibrary;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    // The original CCA dimension type is still supported alongside CompositeDimensionTool.
    internal class DimensionTool : IDrawObject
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

        public override CommonEnums.EShape ObjectType => CommonEnums.EShape.Dimension;

        public DimensionTool()
        {
        }

        public override int MaxDrawingPoints => 3;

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
                case CommonEnums.DimensionType.Radius:
                default:
                    break;
            }
        }

        public static DimensionTool GetDimesion(DimensionParameter dimensionParameter0)
        {
            ArgumentNullException.ThrowIfNull(dimensionParameter0);
            return new DimensionTool(dimensionParameter0);
        }

        public override List<EndPointsInfo> GetEndPointsInfo()
        {
            // Dimensions are annotations and do not expose a machinable endpoint path.
            return [];
        }

        protected override IDrawObject CloneMembers()
        {
            return new DimensionTool(DimensionParam);
        }

        public override CommonEnums.EDrawObjectMouseDown GetMouseDownDrawingStatus()
        {
            return CommonEnums.EDrawObjectMouseDown.Done;
        }

        public override string GetInfoAsString()
        {
            return $"{DimensionParam.DimensionType}: First Point:{DimensionParam.DimensionReferencePoint1} Second Point: {DimensionParam.DimensionReferencePoint2} Dimension Value: {DimensionParam.DimensionText}";
        }

        public override SteelsFab.CadCam.Shared.Graphics.Geometry.RectangleF GetRectangle()
        {
            return RectangleHelper.GetFullBoundingRectangle(DimensionParam.DimensionObjects ?? throw new UnreachableException("DimensionObjects has no value."));
        }

        public override Envelope GetEnvelope()
        {
            return ScreenUtils.Smethod5(DimensionParam.DimensionObjects);
        }

        public override bool GetPointInShape(ICanvas canvas, UnitPoint point)
        {
            return (DimensionParam.DimensionObjects ?? throw new UnreachableException("DimensionObjects has no value.")).Any(drawObject => drawObject.GetPointInShape(canvas, point));
        }

        public override int IsHitPoint(ICanvas canvas, UnitPoint pointToCheck)
        {
            int int_0 = -1;
            _ = (DimensionParam.DimensionObjects ?? throw new UnreachableException("DimensionObjects has no value.")).Any(drawObject => (int_0 = drawObject.IsHitPoint(canvas, pointToCheck)) != -1);
            return int_0;
        }

        public override UnitPoint GetCenterPoint()
        {
            return UnitPoint.Empty;
        }

        internal Block GetDXFBlock()
        {
            Block block = new();
            block.SetHandle(blockID.ToString(System.Globalization.CultureInfo.CurrentCulture));
            block.AddData(100, "AcDbEntity");
            block.SetLayer("Dimensions");
            block.AddData(100, "AcDbBlockBegin");
            block.SetName("*D" + blockID);
            block.AddData(70, (short)65);
            block.AddData(10, 0.0);
            block.AddData(20, 0.0);
            foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects ?? throw new UnreachableException("DimensionObjects has no value."))
            {
                _ = dimensionObject is TextTool textTool
                    ? block.AddChild(textTool.GetDimensionDXFEntity())
                    : block.AddChild(dimensionObject.GetDXFEntity());
            }
            StringBuilder stringBuilder = new();
            _ = stringBuilder.Append("ENDBLK\n");
            _ = stringBuilder.Append("5\n");
            _ = stringBuilder.Append(blockID);
            _ = stringBuilder.Append("\n100\n");
            _ = stringBuilder.Append("AcDbEntity\n");
            _ = stringBuilder.Append("8\n");
            _ = stringBuilder.Append("0\n");
            _ = stringBuilder.Append("100\n");
            _ = stringBuilder.Append("AcDbBlockEnd");
            block.EndGroup = new DXFLibrary.DxfGroup(0, stringBuilder.ToString());
            return block;
        }

        internal override Entity? GetDXFEntity()
        {
            blockID++;
            System.Drawing.PointF pointF_ = new((float)DimensionParam.DimensionReferencePoint1.XWhole, (float)DimensionParam.DimensionReferencePoint1.YWhole);
            System.Drawing.PointF pointF = new((float)DimensionParam.DimensionReferencePoint2.XWhole, (float)DimensionParam.DimensionReferencePoint2.YWhole);
            System.Drawing.PointF otherPointF = new((float)DimensionParam.DimensionLocationPoint.XWhole, (float)DimensionParam.DimensionLocationPoint.YWhole);
            System.Drawing.PointF thirdPointF = new(0f, 0f);
            string string_ = "*D" + blockID;
            DXFLibrary.Dimension dimension = new("Dimensions", string_, pointF_, pointF, otherPointF, thirdPointF, DimensionParam.DimensionType, OperationMode.ToColorCode(), DimensionParam.DimensionText ?? throw new UnreachableException("DimensionText has no value."), bool1: false);
            if (DimensionParam.DimensionType == CommonEnums.DimensionType.Angular)
            {
                if (DimensionParam.Object1 is LineTool && DimensionParam.Object2 is LineTool)
                {
                    LineTool? @object = DimensionParam.Object1 as LineTool;
                    LineTool? object2 = DimensionParam.Object2 as LineTool;
                    dimension.Object1 = @object;
                    dimension.Object2 = object2;
                    dimension.ArcDefinitionPoint = new SteelsFab.CadCam.Shared.Graphics.Geometry.PointF(DimensionParam.ArcCenterPoint.XWhole, DimensionParam.ArcCenterPoint.YWhole);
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
                    if (DimensionParam.DimensionObjects[1] is not LineTool)
                    {
                        return null;
                    }
                    lineTool = (LineTool)DimensionParam.DimensionObjects[1];
                }

                _ = new UnitPoint(0.0, 0.0);
                double num;
                UnitPoint unitPoint;
                if (DimensionParam.Object1 is CircleTool circleTool)
                {
                    unitPoint = circleTool.CircleParam.CenterPoint;
                    num = circleTool.CircleParam.Radius;
                }
                else if (DimensionParam.Object1 is ArcTool arcTool)
                {
                    unitPoint = arcTool.ArcParam.CenterPoint;
                    num = arcTool.ArcParam.Radius;
                }
                else
                {
                    if (DimensionParam.Object1 is not CurveTool)
                    {
                        return null;
                    }
                    CurveTool curveTool = (CurveTool)DimensionParam.Object1;
                    unitPoint = curveTool.CurveParam.CenterPoint;
                    num = curveTool.CurveParam.Radius;
                }
                UnitPoint otherUnitPoint = CircleHelper.PointOnCircleAtAngle(unitPoint, 0.0 - num, lineTool.LineParam.Angle);
                dimension.CircumferencePoint = new SteelsFab.CadCam.Shared.Graphics.Geometry.PointF(lineTool.LineParam.EndPoint.XWhole, lineTool.LineParam.EndPoint.YWhole);
                dimension.OppositeCircumferencePoint = new SteelsFab.CadCam.Shared.Graphics.Geometry.PointF(otherUnitPoint.XWhole, otherUnitPoint.YWhole);
                dimension.SetData(DimensionParam.DimensionType);
            }
            return dimension;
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

        public override EntityObject? GetNetDXFEntity()
        {
            return null;
        }

        public EntityObject? GetNetDxfDimension(string name)
        {
            ArgumentNullException.ThrowIfNull(name);
            netDxf.Blocks.Block block = DxfExportCompatibility.CreateDimensionBlock(name);
            foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects ?? [])
            {
                DxfExportCompatibility.AddDimensionGeometry(block, dimensionObject);
            }
            switch (DimensionParam.DimensionType)
            {
                case CommonEnums.DimensionType.Horizontal:
                case CommonEnums.DimensionType.Vertical:
                    {
                        LinearDimension linearDimension = new()
                        {
                            FirstReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint1.XWhole, DimensionParam.DimensionReferencePoint1.YWhole),
                            SecondReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint2.XWhole, DimensionParam.DimensionReferencePoint2.YWhole)
                        };
                        linearDimension.SetDxfDefinitionPoint(new Vector3(DimensionParam.DimensionLocationPoint.XWhole, DimensionParam.DimensionLocationPoint.YWhole, 0.0));
                        linearDimension.Rotation = (DimensionParam.DimensionType == CommonEnums.DimensionType.Vertical) ? 90 : 0;
                        linearDimension.Block = block;
                        return linearDimension;
                    }
                case CommonEnums.DimensionType.Align:
                    {
                        AlignedDimension alignedDimension = new()
                        {
                            FirstReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint1.XWhole, DimensionParam.DimensionReferencePoint1.YWhole),
                            SecondReferencePoint = new Vector2(DimensionParam.DimensionReferencePoint2.XWhole, DimensionParam.DimensionReferencePoint2.YWhole)
                        };
                        alignedDimension.SetDxfDefinitionPoint(new Vector3(DimensionParam.DimensionLocationPoint.XWhole, DimensionParam.DimensionLocationPoint.YWhole, 0.0));
                        alignedDimension.Block = block;
                        return alignedDimension;
                    }
                case CommonEnums.DimensionType.Angular:
                    if (DimensionParam.Object1 is LineTool line && DimensionParam.Object2 is LineTool otherLine)
                    {
                        Angular2LineDimension angular2LineDimension = new(new netDxf.Entities.Line(new Vector2(line.LineParam.StartPoint.XWhole, line.LineParam.StartPoint.YWhole), new Vector2(line.LineParam.EndPoint.XWhole, line.LineParam.EndPoint.YWhole)), new netDxf.Entities.Line(new Vector2(otherLine.LineParam.StartPoint.XWhole, otherLine.LineParam.StartPoint.YWhole), new Vector2(otherLine.LineParam.EndPoint.XWhole, otherLine.LineParam.EndPoint.YWhole)), 1.0);
                        angular2LineDimension.SetDxfArcDefinitionPoint(new Vector3(DimensionParam.ArcCenterPoint.XWhole, DimensionParam.ArcCenterPoint.YWhole, 0.0));
                        angular2LineDimension.SetDxfDefinitionPoint(new Vector3(otherLine.LineParam.EndPoint.XWhole, otherLine.LineParam.EndPoint.YWhole, 0.0));
                        angular2LineDimension.Block = block;
                        return angular2LineDimension;
                    }
                    return null;
                case CommonEnums.DimensionType.Diagonal:
                case CommonEnums.DimensionType.Radius:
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
                            if (DimensionParam.DimensionObjects[1] is not LineTool)
                            {
                                return null;
                            }
                            lineTool = (LineTool)DimensionParam.DimensionObjects[1];
                        }

                        double num;
                        UnitPoint unitPoint;
                        if (DimensionParam.Object1 is CircleTool circleTool)
                        {
                            unitPoint = circleTool.CircleParam.CenterPoint;
                            num = circleTool.CircleParam.Radius;
                        }
                        else if (DimensionParam.Object1 is ArcTool arcTool)
                        {
                            unitPoint = arcTool.ArcParam.CenterPoint;
                            num = arcTool.ArcParam.Radius;
                        }
                        else
                        {
                            if (DimensionParam.Object1 is not CurveTool)
                            {
                                return null;
                            }
                            CurveTool curveTool = (CurveTool)DimensionParam.Object1;
                            unitPoint = curveTool.CurveParam.CenterPoint;
                            num = curveTool.CurveParam.Radius;
                        }
                        UnitPoint otherUnitPoint = CircleHelper.PointOnCircleAtAngle(unitPoint, 0.0 - num, lineTool.LineParam.Angle);
                        DiametricDimension diametricDimension = new();
                        diametricDimension.SetDxfDefinitionPoint(new Vector3(otherUnitPoint.XWhole, otherUnitPoint.YWhole, 0.0));
                        diametricDimension.SetDxfCircumferencePoint(new Vector3(lineTool.LineParam.EndPoint.XWhole, lineTool.LineParam.EndPoint.YWhole, 0.0));
                        diametricDimension.Block = block;
                        return diametricDimension;
                    }
                    return null;
            }
        }

        protected override List<ISnapPoint> CalculateSnapPoints(CommonEnums.SnapPointMode snapPointMode, ICanvas? canvas, SnapPointSettings snapPointSettings, UnitPoint mousePoint, IDrawObject? newDrawingObject)
        {
            if (DimensionParam != null && DimensionParam.DimensionObjects != null)
            {
                List<ISnapPoint> list = [];
                List<UnitPoint> unitPoints = [];
                foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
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
            if (DimensionParam == null || DimensionParam.DimensionObjects == null)
            {
                return;
            }
            List<ISnapPoint> list = [];
            List<UnitPoint> unitPoints = [];
            foreach (IDrawObject dimensionObject in DimensionParam.DimensionObjects)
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

    }
}
