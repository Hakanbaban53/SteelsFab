using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.CAM.Lead
{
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
            if (!TryFindCut(leadPoint, closeShape, out List<IDrawObject> contour, out LineParameter cut, out int first, out int second))
            {
                return false;
            }
            if (first == second)
            {
                SetContourFromOneEnd(leadPoint, StartingAt(contour, second), cut);
                return true;
            }

            List<IDrawObject> drawObjects = StartingAt(contour, first);
            int length = (second - first + contour.Count) % contour.Count;
            List<IDrawObject> rest = drawObjects.GetRange(length, contour.Count - length);
            drawObjects.RemoveRange(length, contour.Count - length);
            if (ShapeHelper.GetDirection(rest) == CommonEnums.EArc3PDirection.kCW)
            {
                rest.Reverse();
            }
            IDrawObject line = CreateLine(drawObjects[0].ShapeParam.Points.First().IsEqual(cut.EndPoint) ? cut : new LineParameter(cut.EndPoint, cut.StartPoint));
            drawObjects.Add(line);
            drawObjects.AddRange(rest);
            leadPoint.LiPointOnShape = line.ShapeParam.Points.Last();
            leadPoint.LoPointOnShape = line.ShapeParam.Points[0];
            ReplaceDrawObjects(leadPoint, drawObjects);
            return true;
        }

        private static bool TryBuildType2CommonCutLead(LeadPoint leadPoint, CloseShapeTool closeShape)
        {
            if (!TryFindCut(leadPoint, closeShape, out List<IDrawObject> contour, out LineParameter cut, out int first, out int second))
            {
                return false;
            }
            List<IDrawObject> drawObjects = StartingAt(contour, second);
            if (first == second + 1)
            {
                SetContourFromOneEnd(leadPoint, drawObjects, cut);
                return true;
            }

            IDrawObject line = CreateLine(new LineParameter(cut.EndPoint, cut.StartPoint));
            drawObjects.Insert(0, line);
            leadPoint.LiPointOnShape = line.ShapeParam.Points.Last();
            leadPoint.LoPointOnShape = line.ShapeParam.Points[0];
            ReplaceDrawObjects(leadPoint, drawObjects);
            return true;
        }

        /// <summary>Finds the shapes of the clockwise contour that start at either end of the common cut. An end that meets none takes the other's.</summary>
        private static bool TryFindCut(LeadPoint leadPoint, CloseShapeTool closeShape, out List<IDrawObject> contour, out LineParameter cut, out int first, out int second)
        {
            contour = ShapeHelper.ConvertShapesToLinesAndCurves(closeShape.CloseShapeParam.DrawingObjects);
            ShapeHelper.ConnectShapes(ref contour);
            if (ShapeHelper.GetDirection(contour) == CommonEnums.EArc3PDirection.kCCW)
            {
                ShapeHelper.ReverseShapes(ref contour);
            }
            IReadOnlyList<UnitPoint> points = leadPoint.DrawObjects.First().ShapeParam switch
            {
                PolyLineParameter polyline => polyline.PolylinePoints,
                LineParameter line => line.Points,
                _ => throw new UnreachableException("A common cut is a line or a polyline.")
            };
            cut = new LineParameter(points[^2], points[^1]);
            UnitPoint start = cut.StartPoint, end = cut.EndPoint;
            first = contour.FindIndex(shape => StartOf(shape)?.EqualsInPrecision(start, 0.001) == true);
            second = contour.FindIndex(shape => StartOf(shape)?.EqualsInPrecision(end, 0.001) == true);
            first = first < 0 ? second : first;
            second = second < 0 ? first : second;
            return first >= 0;
        }

        private static List<IDrawObject> StartingAt(List<IDrawObject> contour, int index)
        {
            return [.. contour.Skip(index), .. contour.Take(index)];
        }

        private static void SetContourFromOneEnd(LeadPoint leadPoint, List<IDrawObject> drawObjects, LineParameter cut)
        {
            if (ShapeHelper.GetDirection(drawObjects) == CommonEnums.EArc3PDirection.kCW)
            {
                drawObjects.Reverse();
            }
            IDrawObject line = CreateLine(drawObjects[0].ShapeParam.Points.First().EqualsInPrecision(cut.EndPoint, 0.001) ? cut : new LineParameter(cut.EndPoint, cut.StartPoint));
            drawObjects.Insert(0, line);
            UnitPoint from = line.ShapeParam.Points[0], to = line.ShapeParam.Points.Last();
            UnitPoint lastStart = drawObjects.Select(StartOf).Last(point => point != null)!.Value;
            double tolerance = 0.001 * CommonConstants.MMScan;
            (leadPoint.LiPointOnShape, leadPoint.LoPointOnShape) = from.EqualsInPrecision(lastStart, tolerance) && !to.EqualsInPrecision(lastStart, tolerance)
                ? (to, from)
                : (from, to);
            ReplaceDrawObjects(leadPoint, drawObjects);
        }

        private static IDrawObject CreateLine(LineParameter line)
        {
            return ShapeFactory.CreateShape(CommonEnums.EShape.Line, line);
        }

        private static void ReplaceDrawObjects(LeadPoint leadPoint, List<IDrawObject> drawObjects)
        {
            leadPoint.DrawObjects.Clear();
            leadPoint.DrawObjects.AddRange(drawObjects);
        }

        private static UnitPoint? StartOf(IDrawObject shape)
        {
            return shape.ObjectType switch
            {
                CommonEnums.EShape.Curve => ((CurveParameter)shape.ShapeParam).StartPoint,
                CommonEnums.EShape.Line => ((LineParameter)shape.ShapeParam).StartPoint,
                _ => null
            };
        }

        protected override LeadPoint CloneMember()
        {
            return new AutoCommonCutLeadPoint(this);
        }
    }
}
