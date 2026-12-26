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
        public AutoCommonCutLeadPoint(LeadPoint leadPoint)
            : base(leadPoint)
        {
        }

        public AutoCommonCutLeadPoint(NewLeadPointInput newLeadPointInput)
            : base((newLeadPointInput ?? throw new ArgumentNullException(nameof(newLeadPointInput))).GetLeadSettings())
        {
            CAMShapeTool targetCamShape = newLeadPointInput.RequireTargetCamShape();
            IDrawObject targetShape = newLeadPointInput.RequireTargetShape();
            Configuration configuration = newLeadPointInput.Configuration;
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
            if (newLeadPointInput.IsAllowedToValidate)
            {
                LeadPoint leadPoint = this;
                newLeadPointInput.IsValid = LeadValidationHelper.IsValidLeadInOutPoints(closeShapeTool, ref leadPoint, allowIntersection: false);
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
            int firstShapeIndex = -1;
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
                    firstShapeIndex = j;
                    num = j;
                    break;
                }
            }
            int secondShapeIndex = -1;
            UnitPoint endPoint = lineParameter.EndPoint;
            for (int k = 0; k < shapesToLinesAndCurves.Count; k++)
            {
                IDrawObject thirdDrawObject = shapesToLinesAndCurves[k];
                bool isConnected = false;
                switch (thirdDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter otherCurveParameter = (CurveParameter)thirdDrawObject.ShapeParam;
                            isConnected = endPoint.EqualsInPrecision(otherCurveParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter thirdLineParameter = (LineParameter)thirdDrawObject.ShapeParam;
                            isConnected = endPoint.EqualsInPrecision(thirdLineParameter.StartPoint, 0.001);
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
                if (isConnected)
                {
                    secondShapeIndex = k;
                    break;
                }
            }
            if ((firstShapeIndex == -1 && secondShapeIndex > -1) || (firstShapeIndex > -1 && secondShapeIndex == -1))
            {
                firstShapeIndex = (firstShapeIndex != -1 || secondShapeIndex <= -1) ? firstShapeIndex : secondShapeIndex;
                secondShapeIndex = (secondShapeIndex != -1 || firstShapeIndex <= -1) ? secondShapeIndex : firstShapeIndex;
                num = firstShapeIndex;
            }
            if (num == -1)
            {
                return false;
            }
            if (secondShapeIndex == -1)
            {
                secondShapeIndex = (shapesToLinesAndCurves.Count / 2) + firstShapeIndex;
                if (secondShapeIndex > shapesToLinesAndCurves.Count - 1)
                {
                    secondShapeIndex = secondShapeIndex - shapesToLinesAndCurves.Count - 1;
                }
            }
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> otherDrawObjects = [];
            if (firstShapeIndex > secondShapeIndex)
            {
                drawObjects.AddRange([.. shapesToLinesAndCurves.Skip(firstShapeIndex)]);
                drawObjects.AddRange([.. shapesToLinesAndCurves.Take(secondShapeIndex)]);
                otherDrawObjects.AddRange([.. shapesToLinesAndCurves.Skip(secondShapeIndex).Take(firstShapeIndex - secondShapeIndex)]);
            }
            else if (firstShapeIndex == secondShapeIndex)
            {
                for (int l = secondShapeIndex; l < shapesToLinesAndCurves.Count; l++)
                {
                    drawObjects.Add(shapesToLinesAndCurves[l]);
                }
                for (int m = 0; m < secondShapeIndex; m++)
                {
                    drawObjects.Add(shapesToLinesAndCurves[m]);
                }
            }
            else
            {
                drawObjects.AddRange([.. shapesToLinesAndCurves.Skip(firstShapeIndex).Take(secondShapeIndex - firstShapeIndex)]);
                otherDrawObjects.AddRange([.. shapesToLinesAndCurves.Skip(secondShapeIndex)]);
                otherDrawObjects.AddRange([.. shapesToLinesAndCurves.Take(firstShapeIndex)]);
            }
            if (firstShapeIndex == secondShapeIndex)
            {
                if (ShapeHelper.GetDirection(drawObjects) == CommonEnums.EArc3PDirection.kCW)
                {
                    drawObjects.Reverse();
                }
                UnitPoint firstPoint = drawObjects[0].ShapeParam.Points.First();
                IDrawObject fourthDrawObject = (!firstPoint.EqualsInPrecision(lineParameter.EndPoint, 0.001)) ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                drawObjects.Insert(0, fourthDrawObject);
                bool isStartOfAnyShape = IsStartOfAnyShape(fourthDrawObject.ShapeParam.Points[0], drawObjects);
                bool isEndStart = IsStartOfAnyShape(fourthDrawObject.ShapeParam.Points.Last(), drawObjects);
                if (isStartOfAnyShape && !isEndStart)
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
                IDrawObject secondDrawObject = (!drawObjects[0].ShapeParam.Points.First().IsEqual(lineParameter.EndPoint)) ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                drawObjects.Add(secondDrawObject);
                drawObjects.AddRange(otherDrawObjects);
                leadPoint.LiPointOnShape = secondDrawObject.ShapeParam.Points.Last();
                leadPoint.LoPointOnShape = secondDrawObject.ShapeParam.Points[0];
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
            int firstShapeIndex = -1;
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
                    firstShapeIndex = j;
                    num = j;
                    break;
                }
            }
            int secondShapeIndex = -1;
            UnitPoint endPoint = lineParameter.EndPoint;
            for (int k = 0; k < shapesToLinesAndCurves.Count; k++)
            {
                IDrawObject thirdDrawObject = shapesToLinesAndCurves[k];
                bool isConnected = false;
                switch (thirdDrawObject.ObjectType)
                {
                    case CommonEnums.EShape.Curve:
                        {
                            CurveParameter otherCurveParameter = (CurveParameter)thirdDrawObject.ShapeParam;
                            isConnected = endPoint.EqualsInPrecision(otherCurveParameter.StartPoint, 0.001);
                            break;
                        }
                    case CommonEnums.EShape.Line:
                        {
                            LineParameter thirdLineParameter = (LineParameter)thirdDrawObject.ShapeParam;
                            isConnected = endPoint.EqualsInPrecision(thirdLineParameter.StartPoint, 0.001);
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
                if (isConnected)
                {
                    secondShapeIndex = k;
                    break;
                }
            }
            if ((firstShapeIndex == -1 && secondShapeIndex > -1) || (firstShapeIndex > -1 && secondShapeIndex == -1))
            {
                firstShapeIndex = (firstShapeIndex != -1 || secondShapeIndex <= -1) ? firstShapeIndex : secondShapeIndex;
                secondShapeIndex = (secondShapeIndex != -1 || firstShapeIndex <= -1) ? secondShapeIndex : firstShapeIndex;
                num = firstShapeIndex;
            }
            if (num == -1)
            {
                return false;
            }
            List<IDrawObject> drawObjects = [];
            List<IDrawObject> source = [.. shapesToLinesAndCurves];
            secondShapeIndex++;
            if (secondShapeIndex <= shapesToLinesAndCurves.Count)
            {
                drawObjects.AddRange([.. source.Skip(secondShapeIndex - 1)]);
                drawObjects.AddRange(source.Take(secondShapeIndex - 1));
            }
            else if (firstShapeIndex == secondShapeIndex)
            {
                for (int l = secondShapeIndex; l < shapesToLinesAndCurves.Count; l++)
                {
                    drawObjects.Add(shapesToLinesAndCurves[l]);
                }
                for (int m = 0; m < secondShapeIndex; m++)
                {
                    drawObjects.Add(shapesToLinesAndCurves[m]);
                }
            }
            if (firstShapeIndex == secondShapeIndex)
            {
                if (ShapeHelper.GetDirection(drawObjects) == CommonEnums.EArc3PDirection.kCW)
                {
                    drawObjects.Reverse();
                }
                UnitPoint firstPoint = drawObjects[0].ShapeParam.Points.First();
                IDrawObject fourthDrawObject = (!firstPoint.EqualsInPrecision(lineParameter.EndPoint, 0.001)) ? ShapeFactory.CreateShape(CommonEnums.EShape.Line, new LineParameter(lineParameter.EndPoint, lineParameter.StartPoint)) : ShapeFactory.CreateShape(CommonEnums.EShape.Line, lineParameter);
                drawObjects.Insert(0, fourthDrawObject);
                bool isStartOfAnyShape = IsStartOfAnyShape(fourthDrawObject.ShapeParam.Points[0], drawObjects);
                bool isEndStart = IsStartOfAnyShape(fourthDrawObject.ShapeParam.Points.Last(), drawObjects);
                if (isStartOfAnyShape && !isEndStart)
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
