using System;
using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using SteelsCAM.DrawingGeometry;

namespace SteelsCAM.CadCam.Command
{
    public class ManuallyAutoToolPathForPartCommand : BaseCommand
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

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> HitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                if (commandSenderType == CommandEnums.CommandSenderType.MouseUp)
                {
                    method_0(mousePoint, HitList);
                    CurrentOperationStatus = CommandEnums.CommandStatus.ManuallyAutotoolpathForPart;
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
            }
        }

        private void method_0(UnitPoint unitPoint_1, IEnumerable<IDrawObject> ienumerable_0)
        {
            if (ienumerable_0.OfType<CAMShapeTool>().Count() == 0)
            {
                return;
            }
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.MCurrentShape != CommonEnums.eShape.LeadInLeadOut)
            {
                return;
            }
            wPFCamCanvas.GetCurrentCamShapes();
            CAMShapeTool cAMShapeTool = ienumerable_0.First() as CAMShapeTool;
            if (LeadHelper.IsSlicingCommoncut(wPFCamCanvas.ConfigurationSettings))
            {
                foreach (CAMShapeTool item in ienumerable_0)
                {
                    UnitPoint unitPoint = smethod_0(item.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_1);
                    if (!(unitPoint == UnitPoint.Empty))
                    {
                        unitPoint_1 = unitPoint;
                        cAMShapeTool = item;
                        break;
                    }
                }
            }
            if (cAMShapeTool != null)
            {
                LeadHelper.SetLeadValidationParameters();
                UnitPoint unitPoint2 = smethod_0(cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer, unitPoint_1);
                if (!(unitPoint2 == UnitPoint.Empty))
                {
                    wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
                    LeadHelper.SetLeadPointsForPartManually(cAMShapeTool, unitPoint2, wPFCamCanvas);
                    wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
                    CAxisHelper.ShowInvalidCAxisWarningMessage(CurrentCanvas);
                    LeadHelper.smethod_5();
                    CurrentCanvas.DoInvalidate();
                }
            }
        }

        private static UnitPoint smethod_0(CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_1)
        {
            RectangleF boundingBox = closeShapeTool_0.BoundingBox;
            double double_ = (boundingBox.Height > boundingBox.Width) ? boundingBox.Height : boundingBox.Width;
            double num = LineHelper.LineAngleR(closeShapeTool_0.CenterOfGravityPoint, unitPoint_1, 0.0);
            UnitPoint p = HitUtil.LineEndpointFloating(unitPoint_1, num, double_, bool_0: true);
            UnitPoint p2 = HitUtil.LineEndpointFloating(unitPoint_1, num + Math.PI, double_, bool_0: true);
            LightLineParameter lightLineParameter_ = new(p, p2);
            IEnumerable<UnitPoint> source = smethod_1(closeShapeTool_0, lightLineParameter_);
            if (source.Count() == 0)
            {
                return UnitPoint.Empty;
            }
            return source.OrderBy((UnitPoint unitPoint) => PointHelper.Distance(unitPoint, unitPoint_1)).First();
        }

        private static IEnumerable<UnitPoint> smethod_1(CloseShapeTool closeShapeTool_0, LightLineParameter lightLineParameter_0)
        {
            double tolerance = CommonConstants.LineIntersectionTolerance;
            List<UnitPoint> list = new();
            UnitPoint iP = default;
            UnitPoint iP2 = default;
            if (closeShapeTool_0.IsCircle)
            {
                UnitPoint ciP = default;
                UnitPoint ciP2 = default;
                CircleParameter circle = closeShapeTool_0.CloseShapeParam.DrawingObjects[0].ShapeParam as CircleParameter;
                switch (ShapeIntersectionHelperExtended.CircleLineIntersectionExtended(circle, lightLineParameter_0, tolerance, ref iP, ref iP2, ref ciP, ref ciP2))
                {
                    case 0:
                        return new List<UnitPoint>();
                    case 1:
                        list.Add(iP);
                        break;
                }
                list.Add(iP);
                list.Add(iP2);
            }
            List<IShapeParameter> lineCurvesLightWeightWithoutOrder = closeShapeTool_0.GetLineCurvesLightWeightWithoutOrder();
            foreach (IShapeParameter item in lineCurvesLightWeightWithoutOrder)
            {
                if (item is LightCurveParameter)
                {
                    LightCurveParameter curve = item as LightCurveParameter;
                    switch (ShapeIntersectionHelperExtended.CurveLineIntersectionExtended(curve, lightLineParameter_0, tolerance, ref iP, ref iP2))
                    {
                        case 1:
                            list.Add(iP);
                            break;
                        case 2:
                            list.Add(iP);
                            list.Add(iP2);
                            break;
                    }
                }
                else if (item is LightLineParameter)
                {
                    LightLineParameter lightLineParameter = item as LightLineParameter;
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
            return list.Distinct(new UnitPointComparer(0.0001)).ToList();
        }
    }
}
