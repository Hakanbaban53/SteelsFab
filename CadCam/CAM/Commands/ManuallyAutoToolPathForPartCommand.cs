using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.CAM.Toolpaths;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.CadCam.Shared.Graphics.Geometry;
using SteelsCAM.CadCam.Shared.ShapeHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Shared.Commands;

namespace SteelsCAM.CadCam.CAM.Commands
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

        private void PlaceLeadOnHitPart(UnitPoint unitPoint_1, List<IDrawObject> hits)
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
                    UnitPoint unitPoint = Smethod0(item.CAMShapeParam.RequireClosedShapeOuterLayer(), unitPoint_1);
                    if (!(unitPoint == UnitPoint.Empty))
                    {
                        unitPoint_1 = unitPoint;
                        part = item;
                        break;
                    }
                }
            }
            LeadHelper.SetLeadValidationParameters();
            UnitPoint unitPoint2 = Smethod0(part.CAMShapeParam.RequireClosedShapeOuterLayer(), unitPoint_1);
            if (!(unitPoint2 == UnitPoint.Empty))
            {
                wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                try
                {
                    _ = LeadHelper.SetLeadPointsForPartManually(part, unitPoint2, wPFCamCanvas);
                }
                finally
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                }
                CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
                LeadHelper.Smethod5();
                CurrentCanvas.DoInvalidate();
            }
        }

        private static UnitPoint Smethod0(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_1)
        {
            RectangleF boundingBox = closeShapeTool_0.BoundingBox;
            double double_ = (boundingBox.Height > boundingBox.Width) ? boundingBox.Height : boundingBox.Width;
            double num = LineHelper.LineAngleR(closeShapeTool_0.CenterOfGravityPoint, unitPoint_1, 0.0);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_1, num, double_, bool0: true);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_1, num + Math.PI, double_, bool0: true);
            LightLineParameter lightLineParameter_ = new(p, p2);
            return Smethod1(closeShapeTool_0, lightLineParameter_)
                .OrderBy(point => PointHelper.Distance(point, unitPoint_1)).FirstOrDefault(UnitPoint.Empty);
        }

        private static IEnumerable<UnitPoint> Smethod1(CloseShapeTool closeShapeTool_0, LightLineParameter lightLineParameter_0)
        {
            double tolerance = CommonConstants.LineIntersectionTolerance;
            List<UnitPoint> list = [];
            UnitPoint iP = default;
            UnitPoint iP2 = default;
            if (closeShapeTool_0.IsCircle)
            {
                UnitPoint ciP = default;
                UnitPoint ciP2 = default;
                CircleParameter? circle = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
                switch (ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(circle, lightLineParameter_0, tolerance, ref iP, ref iP2, ref ciP, ref ciP2))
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
            List<IShapeParameter> lineCurvesLightWeightWithoutOrder = closeShapeTool_0.GetLineCurvesLightWeightWithoutOrder();
            foreach (IShapeParameter item in lineCurvesLightWeightWithoutOrder)
            {
                if (item is LightCurveParameter curve)
                {
                    switch (ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, lightLineParameter_0, tolerance, ref iP, ref iP2))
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
                    switch (ShapeIntersectionHelperExtended.LineLineIntersectionExtended(lightLineParameter, lightLineParameter_0, tolerance, ref iP))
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
