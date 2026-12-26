using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Lead
{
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
            CloseShapeTool closeShape = CloseShapeTool.CreateCloseShapeFromShapes(targetCamShape.CAMShapeParam.CommonCutObjects)
                ?? throw new LeadPointFailedException();
            closeShape.Id = targetShape.Id;
            DrawObjects = [targetShape.Clone()];
            OriginalDrawObject = targetShape;
            if (!((configuration.CommonCutStrategy != CommonEnums.CommonCutType.Type2) ? TryBuildCommonCutLead(this, closeShapeTool) : TryBuildType2CommonCutLead(this, closeShapeTool)))
            {
                throw new LeadPointFailedException();
            }
            SetLeadObject();
            if (newLeadPointInput0.IsAllowedToValidate)
            {
                LeadPoint leadPoint = this;
                newLeadPointInput0.IsValid = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint, bool0: false);
            }
        }

        private static bool TryBuildCommonCutLead(LeadPoint leadPoint, CloseShapeTool closeShape)
        {
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(closeShape.CloseShapeParam.DrawingObjects);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(shapesToLinesAndCurves);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref shapesToLinesAndCurves);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShape.Clone();
            closeShapeTool.Id = closeShape.Id;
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
            for (int j = 0; j < shapesToLinesAndCurves.Count; j++)
            {
                IDrawObject otherDrawObject = shapesToLinesAndCurves[j];
                bool flag = false;
                switch (otherDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)otherDrawObject.ShapeParam;
                            flag = startPoint.EqualsInPrecision(curveParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter otherLineParameter = (LineParameter)otherDrawObject.ShapeParam;
                            flag = startPoint.EqualsInPrecision(otherLineParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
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
                if (flag)
                {
                    num2 = j;
                    num = j;
                    break;
                }
            }
            int num3 = -1;
            UnitPoint endPoint = lineParameter.EndPoint;
            for (int k = 0; k < shapesToLinesAndCurves.Count; k++)
            {
                IDrawObject thirdDrawObject = shapesToLinesAndCurves[k];
                bool flag2 = false;
                switch (thirdDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter otherCurveParameter = (CurveParameter)thirdDrawObject.ShapeParam;
                            flag2 = endPoint.EqualsInPrecision(otherCurveParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter thirdLineParameter = (LineParameter)thirdDrawObject.ShapeParam;
                            flag2 = endPoint.EqualsInPrecision(thirdLineParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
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
                num3 = (shapesToLinesAndCurves.Count / 2) + num2;
                if (num3 > shapesToLinesAndCurves.Count - 1)
                {
                    num3 = num3 - shapesToLinesAndCurves.Count - 1;
                }
            }
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> otherDrawObjects = [];
            if (num2 > num3)
            {
                drawObjects.AddRange([.. shapesToLinesAndCurves.Skip(num2)]);
                drawObjects.AddRange([.. shapesToLinesAndCurves.Take(num3)]);
                otherDrawObjects.AddRange([.. shapesToLinesAndCurves.Skip(num3).Take(num2 - num3)]);
            }
            else if (num2 == num3)
            {
                for (int l = num3; l < shapesToLinesAndCurves.Count; l++)
                {
                    drawObjects.Add(shapesToLinesAndCurves[l]);
                }
                for (int m = 0; m < num3; m++)
                {
                    drawObjects.Add(shapesToLinesAndCurves[m]);
                }
            }
            else
            {
                drawObjects.AddRange([.. shapesToLinesAndCurves.Skip(num2).Take(num3 - num2)]);
                otherDrawObjects.AddRange([.. shapesToLinesAndCurves.Skip(num3)]);
                otherDrawObjects.AddRange([.. shapesToLinesAndCurves.Take(num2)]);
            }
            if (num2 == num3)
            {
                if (ShapeHelper.GetDirection(drawObjects) == CommonEnums.EArc3PDirection.kCW)
                {
                    drawObjects.Reverse();
                }
                UnitPoint point4 = drawObjects[0].ShapeParam.Points.First();
                IDrawObject fourthDrawObject = (!point4.EqualsInPrecision(lineParameter.EndPoint, 0.001)) ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                drawObjects.Insert(0, fourthDrawObject);
                bool isStartOfAnyShape = IsStartOfAnyShape(fourthDrawObject.ShapeParam.Points[0], drawObjects);
                bool flag4 = IsStartOfAnyShape(fourthDrawObject.ShapeParam.Points.Last(), drawObjects);
                if (isStartOfAnyShape && !flag4)
                {
                    leadPoint.LiPointOnShape = fourthDrawObject.ShapeParam.Points.Last();
                    leadPoint.LoPointOnShape = fourthDrawObject.ShapeParam.Points[0];
                }
                else
                {
                    leadPoint.LiPointOnShape = fourthDrawObject.ShapeParam.Points[0];
                    leadPoint.LoPointOnShape = fourthDrawObject.ShapeParam.Points.Last();
                }
            }
            else
            {
                if (ShapeHelper.GetDirection(otherDrawObjects) == CommonEnums.EArc3PDirection.kCW)
                {
                    otherDrawObjects.Reverse();
                }
                IDrawObject drawObject5 = (!drawObjects[0].ShapeParam.Points.First().IsEqual(lineParameter.EndPoint)) ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                drawObjects.Add(drawObject5);
                drawObjects.AddRange(otherDrawObjects);
                leadPoint.LiPointOnShape = drawObject5.ShapeParam.Points.Last();
                leadPoint.LoPointOnShape = drawObject5.ShapeParam.Points[0];
            }
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(drawObjects);
            return true;
        }

        private static bool IsStartOfAnyShape(UnitPoint unitPoint, List<IDrawObject> drawObjects)
        {
            bool result = false;
            foreach (IDrawObject item in drawObjects)
            {
                switch (item.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)item.ShapeParam;
                            result = unitPoint.EqualsInPrecision(curveParameter.StartPoint, 0.001 * CommonConstants.MMScan);
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter lineParameter = (LineParameter)item.ShapeParam;
                            result = unitPoint.EqualsInPrecision(lineParameter.StartPoint, 0.001 * CommonConstants.MMScan);
                            break;
                        }
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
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
            }
            return result;
        }

        private static bool TryBuildType2CommonCutLead(LeadPoint leadPoint, CloseShapeTool closeShape)
        {
            IDrawObject drawObject = leadPoint.DrawObjects.First();
            List<IDrawObject> shapesToLinesAndCurves = ShapeHelper.ConvertShapesToLinesAndCurves(closeShape.CloseShapeParam.DrawingObjects);
            ShapeHelper.ConnectShapes(ref shapesToLinesAndCurves);
            CommonEnums.EArc3PDirection direction = ShapeHelper.GetDirection(shapesToLinesAndCurves);
            if (direction == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref shapesToLinesAndCurves);
            }
            CloseShapeTool closeShapeTool = (CloseShapeTool)closeShape.Clone();
            closeShapeTool.Id = closeShape.Id;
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
            for (int j = 0; j < shapesToLinesAndCurves.Count; j++)
            {
                IDrawObject otherDrawObject = shapesToLinesAndCurves[j];
                bool flag = false;
                switch (otherDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter curveParameter = (CurveParameter)otherDrawObject.ShapeParam;
                            flag = startPoint.EqualsInPrecision(curveParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter otherLineParameter = (LineParameter)otherDrawObject.ShapeParam;
                            flag = startPoint.EqualsInPrecision(otherLineParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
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
                if (flag)
                {
                    num2 = j;
                    num = j;
                    break;
                }
            }
            int num3 = -1;
            UnitPoint endPoint = lineParameter.EndPoint;
            for (int k = 0; k < shapesToLinesAndCurves.Count; k++)
            {
                IDrawObject thirdDrawObject = shapesToLinesAndCurves[k];
                bool flag2 = false;
                switch (thirdDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter otherCurveParameter = (CurveParameter)thirdDrawObject.ShapeParam;
                            flag2 = endPoint.EqualsInPrecision(otherCurveParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter thirdLineParameter = (LineParameter)thirdDrawObject.ShapeParam;
                            flag2 = endPoint.EqualsInPrecision(thirdLineParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.EShape.Circle or CommonEnums.EShape.Arc or CommonEnums.EShape.Rectangle or
                        CommonEnums.EShape.Ellipse or CommonEnums.EShape.PolyLine or CommonEnums.EShape.Polygon or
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
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> source = [.. shapesToLinesAndCurves];
            num3++;
            if (num3 <= shapesToLinesAndCurves.Count)
            {
                drawObjects.AddRange([.. source.Skip(num3 - 1)]);
                drawObjects.AddRange(source.Take(num3 - 1));
            }
            else if (num2 == num3)
            {
                for (int l = num3; l < shapesToLinesAndCurves.Count; l++)
                {
                    drawObjects.Add(shapesToLinesAndCurves[l]);
                }
                for (int m = 0; m < num3; m++)
                {
                    drawObjects.Add(shapesToLinesAndCurves[m]);
                }
            }
            if (num2 == num3)
            {
                if (ShapeHelper.GetDirection(drawObjects) == CommonEnums.EArc3PDirection.kCW)
                {
                    drawObjects.Reverse();
                }
                UnitPoint point4 = drawObjects[0].ShapeParam.Points.First();
                IDrawObject fourthDrawObject = (!point4.EqualsInPrecision(lineParameter.EndPoint, 0.001)) ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                drawObjects.Insert(0, fourthDrawObject);
                bool isStartOfAnyShape = IsStartOfAnyShape(fourthDrawObject.ShapeParam.Points[0], drawObjects);
                bool flag4 = IsStartOfAnyShape(fourthDrawObject.ShapeParam.Points.Last(), drawObjects);
                if (isStartOfAnyShape && !flag4)
                {
                    leadPoint.LiPointOnShape = fourthDrawObject.ShapeParam.Points.Last();
                    leadPoint.LoPointOnShape = fourthDrawObject.ShapeParam.Points[0];
                }
                else
                {
                    leadPoint.LiPointOnShape = fourthDrawObject.ShapeParam.Points[0];
                    leadPoint.LoPointOnShape = fourthDrawObject.ShapeParam.Points.Last();
                }
            }
            else
            {
                _ = drawObjects[0].ShapeParam.Points.First();
                IDrawObject shape = ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint));
                drawObjects.Insert(0, shape);
                leadPoint.LiPointOnShape = shape.ShapeParam.Points.Last();
                leadPoint.LoPointOnShape = shape.ShapeParam.Points[0];
            }
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(drawObjects);
            return true;
        }

        protected override LeadPoint CloneMember()
        {
            return new AutoCommonCutLeadPoint(this);
        }
    }
}
