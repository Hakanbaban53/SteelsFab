using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ManuallyAutoToolPathForPartCommand : BaseCommand
    {
        public ManuallyAutoToolPathForPartCommand()
        {
            CaptureSnapPoint = true;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
                {
                    CurrentOperationStatus = CommandEnums.CommandStatus.ManuallyAutotoolpathForPart;
                }
                if (CaptureSnapPoint)
                {
                    CurrentCanvas.DoInvalidate();
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                if (commandSenderType == CommandEnums.CommandSenderType.MouseUp)
                {
                    PlaceLeadOnHitPart(mousePoint, hitList);
                    CurrentOperationStatus = CommandEnums.CommandStatus.ManuallyAutotoolpathForPart;
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        private void PlaceLeadOnHitPart(UnitPoint mousePoint, List<IDrawObject> hits)
        {
            List<CAMShapeTool> parts = [.. hits.OfType<CAMShapeTool>()];
            if (parts.Count == 0)
            {
                return;
            }
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.MCurrentShape != CommonEnums.EShape.LeadInLeadOut)
            {
                return;
            }
            _ = wPFCamCanvas.GetCurrentCamShapes();
            CAMShapeTool part = parts[0];
            if (LeadHelper.IsSlicingCommoncut(wPFCamCanvas.ConfigurationSettings))
            {
                foreach (CAMShapeTool item in parts)
                {
                    UnitPoint unitPoint = FindContourEntryPoint(item.CAMShapeParam.RequireClosedShapeOuterLayer(), mousePoint);
                    if (!(unitPoint == UnitPoint.Empty))
                    {
                        mousePoint = unitPoint;
                        part = item;
                        break;
                    }
                }
            }
            LeadHelper.SetLeadValidationParameters();
            UnitPoint otherUnitPoint = FindContourEntryPoint(part.CAMShapeParam.RequireClosedShapeOuterLayer(), mousePoint);
            if (!(otherUnitPoint == UnitPoint.Empty))
            {
                wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                try
                {
                    _ = LeadHelper.SetLeadPointsForPartManually(part, otherUnitPoint, wPFCamCanvas);
                }
                finally
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
                LeadHelper.ShowLeadDistortionWarning();
                CurrentCanvas.DoInvalidate();
            }
        }

        private static UnitPoint FindContourEntryPoint(CloseShapeTool closeShape, UnitPoint unitPoint)
        {
            RectangleF boundingBox = closeShape.BoundingBox;
            double length = (boundingBox.Height > boundingBox.Width) ? boundingBox.Height : boundingBox.Width;
            double num = LineHelper.LineAngleR(closeShape.CenterOfGravityPoint, unitPoint, 0.0);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint, num, length, roundToWhole: true);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint, num + Math.PI, length, roundToWhole: true);
            LightLineParameter lightLineParameter = new(p, p2);
            return IntersectContour(closeShape, lightLineParameter)
                .OrderBy(point => PointHelper.Distance(point, unitPoint)).FirstOrDefault(UnitPoint.Empty);
        }

        private static IEnumerable<UnitPoint> IntersectContour(CloseShapeTool closeShape, LightLineParameter line)
        {
            double tolerance = CommonConstants.LineIntersectionTolerance;
            List<UnitPoint> list = [];
            UnitPoint iP = default;
            UnitPoint iP2 = default;
            if (closeShape.IsCircle)
            {
                UnitPoint ciP = default;
                UnitPoint ciP2 = default;
                CircleParameter? circle = closeShape.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
                switch (ShapeIntersectionHelper.CircleLineIntersectionExtended(circle, line, tolerance, ref iP, ref iP2, ref ciP, ref ciP2))
                {
                    case 0:
                        return [];
                    case 1:
                        list.Add(iP);
                        break;
                    default:
                        break;
                }
                list.Add(iP);
                list.Add(iP2);
            }
            List<IShapeParameter> lineCurvesLightWeightWithoutOrder = closeShape.GetLineCurvesLightWeightWithoutOrder();
            foreach (IShapeParameter item in lineCurvesLightWeightWithoutOrder)
            {
                if (item is LightCurveParameter curve)
                {
                    switch (ShapeIntersectionHelper.CurveLineIntersectionExtended(curve, line, tolerance, ref iP, ref iP2))
                    {
                        case 1:
                            list.Add(iP);
                            break;
                        case 2:
                            list.Add(iP);
                            list.Add(iP2);
                            break;
                        default:
                            break;
                    }
                }
                else if (item is LightLineParameter lightLineParameter)
                {
                    switch (ShapeIntersectionHelper.LineLineIntersectionExtended(lightLineParameter, line, tolerance, ref iP))
                    {
                        case 1:
                            list.Add(iP);
                            break;
                        default:
                            list.Add((lightLineParameter.Y1 > lightLineParameter.Y2) ? new UnitPoint(lightLineParameter.X1, lightLineParameter.Y1) : new UnitPoint(lightLineParameter.X2, lightLineParameter.Y2));
                            break;
                        case 0:
                            break;
                    }
                }
            }
            return [.. list.Distinct(new UnitPointComparer(0.0001))];
        }
    }
}
