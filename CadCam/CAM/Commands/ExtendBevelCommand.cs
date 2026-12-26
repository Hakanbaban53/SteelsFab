using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ExtendBevelCommand : BaseCommand
    {
        private CAMShapeTool? CamShape { get; set; }

        private ExtendBevelObjectDetail? FirstObject { get; set; }

        private ExtendBevelObjectDetail? SecondObject { get; set; }

        public ExtendBevelCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            ShowCommandStatus(CurrentCommandStatusExtended);
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (commandSenderType != CommandEnums.CommandSenderType.MouseUp || hitList == null || hitList.Count == 0 || hitList.First() is not CAMShapeTool cAMShapeTool || !IsSelectionIncomplete())
            {
                return;
            }
            if (CamShape != null && cAMShapeTool.UniqueID != CamShape.UniqueID)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_BEVEL_OBJECTS_FROM_A_SAME_PART"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                ResetSelection();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            CamShape = cAMShapeTool;
            SelectBevelObject(CurrentCanvas, cAMShapeTool, mousePoint);
            if (!ValidateSelection())
            {
                SecondObject = null;
                return;
            }
            ShowCommandStatus(CurrentCommandStatusExtended);
            CurrentCanvas.DoInvalidate();
        }

        public override void ShowCommandStatus()
        {
            string secondEmpty = string.Empty;
            string empty = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    secondEmpty = CurrentCanvas.GetStatusBarMessage("SELECT_FIRST_BEVEL_OBJECT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    secondEmpty = CurrentCanvas.GetStatusBarMessage("SELECT_SECOND_BEVEL_OBJECT") + " | " + CurrentCanvas.GetStatusBarMessage("PRESS_PLUS_MINUS_TO_MODIFY_OBJECT_LENGTH");
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    secondEmpty = CurrentCanvas.GetStatusBarMessage("PRESS_PLUS_MINUS_TO_MODIFY_OBJECT_LENGTH") + " | " + CurrentCanvas.GetStatusBarMessage("PRESS_CTRL_PLUS_TO_MEET_OBJECTS");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, secondEmpty);
        }

        private void ResetSelection()
        {
            CamShape = null;
            FirstObject = null;
            SecondObject = null;
        }

        private bool IsSelectionIncomplete()
        {
            return FirstObject == null || SecondObject == null;
        }

        private bool ValidateSelection()
        {
            if (FirstObject != null && SecondObject != null)
            {
                if (FirstObject.Object == SecondObject.Object)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_DIFFERENT_BEVEL_OBJECTS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                    ResetSelection();
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    return false;
                }
                if (FirstObject.BevelCuttingType != SecondObject.BevelCuttingType)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_BEVEL_OBJECTS_OF_SAME_BEVEL_CUTTING_TYPE"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                    ResetSelection();
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    return false;
                }
            }
            return true;
        }

        private void SelectBevelObject(CommonCanvas commonCanvas, CAMShapeTool camShape, UnitPoint unitPoint)
        {
            CloseShapeTool closedShapeOuterLayer = camShape.CAMShapeParam.RequireClosedShapeOuterLayer();
            if ((closedShapeOuterLayer.TopBevelCloseShape != null && TrySelectBevelObject(commonCanvas, closedShapeOuterLayer.TopBevelCloseShape, unitPoint, BevelCuttingType.Top)) || (closedShapeOuterLayer.BottomBevelCloseShape != null && TrySelectBevelObject(commonCanvas, closedShapeOuterLayer.BottomBevelCloseShape, unitPoint, BevelCuttingType.Bottom)))
            {
                return;
            }
            foreach (CloseShapeTool closedShapeInnerObject in camShape.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if ((closedShapeInnerObject.TopBevelCloseShape != null && TrySelectBevelObject(commonCanvas, closedShapeInnerObject.TopBevelCloseShape, unitPoint, BevelCuttingType.Top)) || (closedShapeInnerObject.BottomBevelCloseShape != null && TrySelectBevelObject(commonCanvas, closedShapeInnerObject.BottomBevelCloseShape, unitPoint, BevelCuttingType.Bottom)))
                {
                    break;
                }
            }
        }

        private bool TrySelectBevelObject(CommonCanvas commonCanvas, CloseShapeTool closeShape, UnitPoint unitPoint, BevelCuttingType bevelCuttingType)
        {
            UnitPoint fixedPoint = UnitPoint.Empty;
            UnitPoint movingPoint = UnitPoint.Empty;
            bool isMovingPointStartPoint = false;
            foreach (IDrawObject drawingObject in closeShape.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ObjectType != CommonEnums.EShape.Circle && drawingObject.PointInObject(commonCanvas, unitPoint))
                {
                    FindFixedAndMovingPoints(drawingObject, unitPoint, ref fixedPoint, ref movingPoint, ref isMovingPointStartPoint);
                    if (FirstObject == null)
                    {
                        FirstObject = new ExtendBevelObjectDetail
                        {
                            BevelCuttingType = bevelCuttingType,
                            FixedPoint = fixedPoint,
                            MovingPoint = movingPoint,
                            Object = drawingObject,
                            IsMovingPointStartPoint = isMovingPointStartPoint
                        };
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        return true;
                    }
                    if (SecondObject == null)
                    {
                        SecondObject = new ExtendBevelObjectDetail
                        {
                            BevelCuttingType = bevelCuttingType,
                            FixedPoint = fixedPoint,
                            MovingPoint = movingPoint,
                            Object = drawingObject,
                            IsMovingPointStartPoint = isMovingPointStartPoint
                        };
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                        return true;
                    }
                }
            }
            return false;
        }

        private static void FindFixedAndMovingPoints(IDrawObject drawObject, UnitPoint unitPoint, ref UnitPoint fixedPoint, ref UnitPoint movingPoint, ref bool isMovingPointStartPoint)
        {
            switch (drawObject)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        double num = PointHelper.Distance(curveTool.CurveParam.StartPoint, unitPoint);
                        double endDistance = PointHelper.Distance(curveTool.CurveParam.EndPoint, unitPoint);
                        if (num < endDistance)
                        {
                            fixedPoint = curveTool.CurveParam.EndPoint;
                            movingPoint = curveTool.CurveParam.StartPoint;
                            isMovingPointStartPoint = true;
                        }
                        else
                        {
                            fixedPoint = curveTool.CurveParam.StartPoint;
                            movingPoint = curveTool.CurveParam.EndPoint;
                            isMovingPointStartPoint = false;
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        LineTool lineTool = (LineTool)drawObject;
                        double num = PointHelper.Distance(lineTool.LineParam.StartPoint, unitPoint);
                        double endDistance = PointHelper.Distance(lineTool.LineParam.EndPoint, unitPoint);
                        if (num < endDistance)
                        {
                            fixedPoint = lineTool.LineParam.EndPoint;
                            movingPoint = lineTool.LineParam.StartPoint;
                            isMovingPointStartPoint = true;
                        }
                        else
                        {
                            fixedPoint = lineTool.LineParam.StartPoint;
                            movingPoint = lineTool.LineParam.EndPoint;
                            isMovingPointStartPoint = false;
                        }
                        break;
                    }
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    {
                        ArcTool arcTool = arc;
                        double num = PointHelper.Distance(arcTool.ArcParam.StartPoint, unitPoint);
                        double endDistance = PointHelper.Distance(arcTool.ArcParam.EndPoint, unitPoint);
                        if (num < endDistance)
                        {
                            fixedPoint = arcTool.ArcParam.EndPoint;
                            movingPoint = arcTool.ArcParam.StartPoint;
                            isMovingPointStartPoint = true;
                        }
                        else
                        {
                            fixedPoint = arcTool.ArcParam.StartPoint;
                            movingPoint = arcTool.ArcParam.EndPoint;
                            isMovingPointStartPoint = false;
                        }
                        break;
                    }
                default:
                    break;
            }
        }
    }
}
