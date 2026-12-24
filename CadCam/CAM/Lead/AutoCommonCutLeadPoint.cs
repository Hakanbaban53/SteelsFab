using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Lead
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    internal class AutoCommonCutLeadPoint : CommonCutLeadPoint
    {
        public AutoCommonCutLeadPoint(LeadPoint leadPoint0)
            : base(leadPoint0)
        {
        }

        public AutoCommonCutLeadPoint(NewLeadPointInput newLeadPointInput0)
            : base((newLeadPointInput0 ?? throw new ArgumentNullException(nameof(newLeadPointInput0))).GetLeadSettings())
        {
            CAMShapeTool targetCamShape = newLeadPointInput0.RequireTargetCamShape();
            IDrawObject targetShape = newLeadPointInput0.RequireTargetShape();
            Configuration configuration = newLeadPointInput0.Configuration;
            CamShape = targetCamShape;
            CloseShapeTool closeShapeTool = (CloseShapeTool)targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().Clone();
            closeShapeTool.Id = targetCamShape.CAMShapeParam.RequireClosedShapeOuterLayer().Id;
            CloseShapeTool closeShapeTool2 = CloseShapeTool.CreateCloseShapeFromShapes(targetCamShape.CAMShapeParam.CommonCutObjects)
                ?? throw new LeadPointFailedException();
            closeShapeTool2.Id = targetShape.Id;
            DrawObjects = [targetShape.Clone()];
            OriginalDrawObject = targetShape;
            if (!((configuration.CommonCutStrategy != CommonEnums.CommonCutType.Type2) ? Smethod24(this, closeShapeTool) : Smethod26(this, closeShapeTool)))
            {
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            if (newLeadPointInput0.IsAllowedToValidate)
            {
                LeadPoint leadPoint_ = this;
                newLeadPointInput0.IsValid = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint_, bool0: false);
            }
        }

        private static bool Smethod24(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            ShapeHelper.ConnectShapes(ref list_);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_);
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
            closeShapeTool.Id = closeShapeTool_0.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            List<UnitPoint>? list = null;
            if (drawObject.ShapeParam is PolyLineParameter)
            {
                list = ((PolyLineParameter)drawObject.ShapeParam).PolylinePoints;
            }
            else if (drawObject.ShapeParam is LineParameter)
            {
                list = [.. ((LineParameter)drawObject.ShapeParam).Points];
            }
            LineParameter? lineParameter = null;
            for (int i = 0; i < (list ?? throw new UnreachableException("list has no value.")).Count - 1; i++)
            {
                lineParameter = new LineParameter(list[i], list[i + 1]);
            }
            int num = -1;
            int num2 = -1;
            UnitPoint startPoint = (lineParameter ?? throw new UnreachableException("lineParameter has no value.")).StartPoint;
            for (int j = 0; j < list_.Count; j++)
            {
                IDrawObject drawObject2 = list_[j];
                bool flag = false;
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject2.ShapeParam;
                            flag = startPoint.EqualsInPrecision(curveParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter2 = (LineParameter)drawObject2.ShapeParam;
                            flag = startPoint.EqualsInPrecision(lineParameter2.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or CommonEnums.eShape.Rectangle or
                        CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or
                        CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                        CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
                if (flag)
                {
                    num2 = j;
                    num = j;
                    break;
                }
            }
            int num3 = -1;
            UnitPoint endPoint = lineParameter.EndPoint;
            for (int k = 0; k < list_.Count; k++)
            {
                IDrawObject drawObject3 = list_[k];
                bool flag2 = false;
                switch (drawObject3.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter2 = (CurveParameter)drawObject3.ShapeParam;
                            flag2 = endPoint.EqualsInPrecision(curveParameter2.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter3 = (LineParameter)drawObject3.ShapeParam;
                            flag2 = endPoint.EqualsInPrecision(lineParameter3.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or CommonEnums.eShape.Rectangle or
                        CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or
                        CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                        CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
                if (flag2)
                {
                    num3 = k;
                    break;
                }
            }
            if ((num2 == -1 && num3 > -1) || (num2 > -1 && num3 == -1))
            {
                num2 = (num2 != -1 || num3 <= -1) ? num2 : num3;
                num3 = (num3 != -1 || num2 <= -1) ? num3 : num2;
                num = num2;
            }
            if (num == -1)
            {
                return false;
            }
            if (num3 == -1)
            {
                num3 = (list_.Count / 2) + num2;
                if (num3 > list_.Count - 1)
                {
                    num3 = num3 - list_.Count - 1;
                }
            }
            List<IDrawObject> list2 = [];
            List<IDrawObject> list3 = [];
            if (num2 > num3)
            {
                list2.AddRange([.. list_.Skip(num2)]);
                list2.AddRange([.. list_.Take(num3)]);
                list3.AddRange([.. list_.Skip(num3).Take(num2 - num3)]);
            }
            else if (num2 == num3)
            {
                for (int l = num3; l < list_.Count; l++)
                {
                    list2.Add(list_[l]);
                }
                for (int m = 0; m < num3; m++)
                {
                    list2.Add(list_[m]);
                }
            }
            else
            {
                list2.AddRange([.. list_.Skip(num2).Take(num3 - num2)]);
                list3.AddRange([.. list_.Skip(num3)]);
                list3.AddRange([.. list_.Take(num2)]);
            }
            if (num2 == num3)
            {
                if (ShapeHelper.GetDirection(list2) == CommonEnums.eArc3PDirection.kCW)
                {
                    list2.Reverse();
                }
                UnitPoint unitPoint_ = list2[0].ShapeParam.Points.First();
                IDrawObject drawObject4 = (!unitPoint_.EqualsInPrecision(lineParameter.EndPoint, 0.001)) ? ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                list2.Insert(0, drawObject4);
                bool flag3 = Smethod25(drawObject4.ShapeParam.Points[0], list2);
                bool flag4 = Smethod25(drawObject4.ShapeParam.Points.Last(), list2);
                if (flag3 && !flag4)
                {
                    leadPoint_0.LiPointOnShape = drawObject4.ShapeParam.Points.Last();
                    leadPoint_0.LoPointOnShape = drawObject4.ShapeParam.Points[0];
                }
                else
                {
                    leadPoint_0.LiPointOnShape = drawObject4.ShapeParam.Points[0];
                    leadPoint_0.LoPointOnShape = drawObject4.ShapeParam.Points.Last();
                }
            }
            else
            {
                if (ShapeHelper.GetDirection(list3) == CommonEnums.eArc3PDirection.kCW)
                {
                    list3.Reverse();
                }
                IDrawObject drawObject5 = (!list2[0].ShapeParam.Points.First().IsEqual(lineParameter.EndPoint)) ? ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                list2.Add(drawObject5);
                list2.AddRange(list3);
                leadPoint_0.LiPointOnShape = drawObject5.ShapeParam.Points.Last();
                leadPoint_0.LoPointOnShape = drawObject5.ShapeParam.Points[0];
            }
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list2);
            return true;
        }

        private static bool Smethod25(UnitPoint unitPoint_0, List<IDrawObject> list_0)
        {
            bool result = false;
            foreach (IDrawObject item in list_0)
            {
                switch (item.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)item.ShapeParam;
                            result = unitPoint_0.EqualsInPrecision(curveParameter.StartPoint, 0.001 * CommonConstants.MMScan);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter = (LineParameter)item.ShapeParam;
                            result = unitPoint_0.EqualsInPrecision(lineParameter.StartPoint, 0.001 * CommonConstants.MMScan);
                            break;
                        }
                    case CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or CommonEnums.eShape.Rectangle or
                        CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or
                        CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                        CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
            }
            return result;
        }

        private static bool Smethod26(LeadPoint leadPoint_0, CloseShapeTool closeShapeTool_0)
        {
            IDrawObject drawObject = leadPoint_0.DrawObjects.First();
            List<IDrawObject> list_ = ShapeHelper.ConvertShapesToLinesAndCurves(closeShapeTool_0.CloseShapeParam.DrawingObjects);
            ShapeHelper.ConnectShapes(ref list_);
            CommonEnums.eArc3PDirection direction = ShapeHelper.GetDirection(list_);
            if (direction == CommonEnums.eArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref list_);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShapeTool_0.Clone();
            closeShapeTool.Id = closeShapeTool_0.Id;
            closeShapeTool.CloseShapeParam.DrawingObjects.Clear();
            List<UnitPoint>? list = null;
            if (drawObject.ShapeParam is PolyLineParameter)
            {
                list = ((PolyLineParameter)drawObject.ShapeParam).PolylinePoints;
            }
            else if (drawObject.ShapeParam is LineParameter)
            {
                list = [.. ((LineParameter)drawObject.ShapeParam).Points];
            }
            LineParameter? lineParameter = null;
            for (int i = 0; i < (list ?? throw new UnreachableException("list has no value.")).Count - 1; i++)
            {
                lineParameter = new LineParameter(list[i], list[i + 1]);
            }
            int num = -1;
            int num2 = -1;
            UnitPoint startPoint = (lineParameter ?? throw new UnreachableException("lineParameter has no value.")).StartPoint;
            for (int j = 0; j < list_.Count; j++)
            {
                IDrawObject drawObject2 = list_[j];
                bool flag = false;
                switch (drawObject2.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)drawObject2.ShapeParam;
                            flag = startPoint.EqualsInPrecision(curveParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter2 = (LineParameter)drawObject2.ShapeParam;
                            flag = startPoint.EqualsInPrecision(lineParameter2.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or CommonEnums.eShape.Rectangle or
                        CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or
                        CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                        CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
                if (flag)
                {
                    num2 = j;
                    num = j;
                    break;
                }
            }
            int num3 = -1;
            UnitPoint endPoint = lineParameter.EndPoint;
            for (int k = 0; k < list_.Count; k++)
            {
                IDrawObject drawObject3 = list_[k];
                bool flag2 = false;
                switch (drawObject3.ObjectType)
                {
                    case CommonEnums.eShape.Curve:
                        {
                            CurveParameter curveParameter2 = (CurveParameter)drawObject3.ShapeParam;
                            flag2 = endPoint.EqualsInPrecision(curveParameter2.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Line:
                        {
                            LineParameter lineParameter3 = (LineParameter)drawObject3.ShapeParam;
                            flag2 = endPoint.EqualsInPrecision(lineParameter3.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.eShape.Circle or CommonEnums.eShape.Arc or CommonEnums.eShape.Rectangle or
                        CommonEnums.eShape.Ellipse or CommonEnums.eShape.PolyLine or CommonEnums.eShape.Polygon or
                        CommonEnums.eShape.Text or CommonEnums.eShape.ClosedShape or
                        CommonEnums.eShape.LeadInLeadOut or CommonEnums.eShape.CAMShape or
                        CommonEnums.eShape.CuttingTool or CommonEnums.eShape.Arc2 or CommonEnums.eShape.Arc3 or
                        CommonEnums.eShape.BezierCurve or CommonEnums.eShape.PolyBezierCurve or
                        CommonEnums.eShape.Remnant or CommonEnums.eShape.Dimension or CommonEnums.eShape.Insert or
                        CommonEnums.eShape.Spline or CommonEnums.eShape.MText or
                        CommonEnums.eShape.RectangleUsingHeightWidth or
                        CommonEnums.eShape.RectangleUsingStartPointEndPoint or
                        CommonEnums.eShape.LineUsingInputDialog or CommonEnums.eShape.CircleUsingInputDialog or
                        CommonEnums.eShape.PolygonUsingInputDialog or CommonEnums.eShape.EllipseUsingInputDialog or
                        CommonEnums.eShape.ErrorTool or CommonEnums.eShape.Point or CommonEnums.eShape.Oval or
                        CommonEnums.eShape.RadiusSlot or CommonEnums.eShape.CommonCutGuide or
                        CommonEnums.eShape.CommonCutLeadGuide or CommonEnums.eShape.CommonCutLeadDirectionGuide or
                        CommonEnums.eShape.JoinTool or CommonEnums.eShape.Square or
                        CommonEnums.eShape.EquilateralTriangle or CommonEnums.eShape.Triangle or
                        CommonEnums.eShape.IrregularShape or CommonEnums.eShape.Image or
                        CommonEnums.eShape.TextMark:
                    default:
                        break;
                }
                if (flag2)
                {
                    num3 = k;
                    break;
                }
            }
            if ((num2 == -1 && num3 > -1) || (num2 > -1 && num3 == -1))
            {
                num2 = (num2 != -1 || num3 <= -1) ? num2 : num3;
                num3 = (num3 != -1 || num2 <= -1) ? num3 : num2;
                num = num2;
            }
            if (num == -1)
            {
                return false;
            }
            List<IDrawObject> list2 = [];
            List<IDrawObject> source = [.. list_];
            num3++;
            if (num3 <= list_.Count)
            {
                list2.AddRange([.. source.Skip(num3 - 1)]);
                list2.AddRange(source.Take(num3 - 1));
            }
            else if (num2 == num3)
            {
                for (int l = num3; l < list_.Count; l++)
                {
                    list2.Add(list_[l]);
                }
                for (int m = 0; m < num3; m++)
                {
                    list2.Add(list_[m]);
                }
            }
            if (num2 == num3)
            {
                if (ShapeHelper.GetDirection(list2) == CommonEnums.eArc3PDirection.kCW)
                {
                    list2.Reverse();
                }
                UnitPoint unitPoint_ = list2[0].ShapeParam.Points.First();
                IDrawObject drawObject4 = (!unitPoint_.EqualsInPrecision(lineParameter.EndPoint, 0.001)) ? ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.eShape.Line, lineParameter);
                list2.Insert(0, drawObject4);
                bool flag3 = Smethod25(drawObject4.ShapeParam.Points[0], list2);
                bool flag4 = Smethod25(drawObject4.ShapeParam.Points.Last(), list2);
                if (flag3 && !flag4)
                {
                    leadPoint_0.LiPointOnShape = drawObject4.ShapeParam.Points.Last();
                    leadPoint_0.LoPointOnShape = drawObject4.ShapeParam.Points[0];
                }
                else
                {
                    leadPoint_0.LiPointOnShape = drawObject4.ShapeParam.Points[0];
                    leadPoint_0.LoPointOnShape = drawObject4.ShapeParam.Points.Last();
                }
            }
            else
            {
                _ = list2[0].ShapeParam.Points.First();
                IDrawObject drawObject5 = ShapeFactory.CreateShape(CommonEnums.eShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint));
                list2.Insert(0, drawObject5);
                leadPoint_0.LiPointOnShape = drawObject5.ShapeParam.Points.Last();
                leadPoint_0.LoPointOnShape = drawObject5.ShapeParam.Points[0];
            }
            leadPoint_0.DrawObjects.Clear();
            leadPoint_0.DrawObjects.AddRange(list2);
            return true;
        }

        protected override LeadPoint CloneMember()
        {
            return new AutoCommonCutLeadPoint(this);
        }
    }
}
