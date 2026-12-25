using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Canvases;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ExtendBevelCommand : BaseCommand
    {
        [field: CompilerGenerated]
        private CAMShapeTool? CamShape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private ExtendBevelObjectDetail? FirstObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        private ExtendBevelObjectDetail? SecondObject
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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
            if (commandSenderType != CommandEnums.CommandSenderType.MouseUp || hitList == null || hitList.Count == 0 || hitList.First() is not CAMShapeTool cAMShapeTool || !Method_1())
            {
                return;
            }
            if (CamShape != null && cAMShapeTool.UniqueID != CamShape.UniqueID)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_BEVEL_OBJECTS_FROM_A_SAME_PART"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                Method0();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            CamShape = cAMShapeTool;
            Method3(CurrentCanvas, cAMShapeTool, mousePoint);
            if (!Method2())
            {
                SecondObject = null;
                return;
            }
            ShowCommandStatus(CurrentCommandStatusExtended);
            CurrentCanvas.DoInvalidate();
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_FIRST_BEVEL_OBJECT");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_SECOND_BEVEL_OBJECT") + " | " + CurrentCanvas.GetStatusBarMessage("PRESS_PLUS_MINUS_TO_MODIFY_OBJECT_LENGTH");
                    break;
                case CommandEnums.CommandStatusExtended.Step3:
                    string_ = CurrentCanvas.GetStatusBarMessage("PRESS_PLUS_MINUS_TO_MODIFY_OBJECT_LENGTH") + " | " + CurrentCanvas.GetStatusBarMessage("PRESS_CTRL_PLUS_TO_MEET_OBJECTS");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private void Method0()
        {
            CamShape = null;
            FirstObject = null;
            SecondObject = null;
        }

        private bool Method_1()
        {
            return FirstObject == null || SecondObject == null;
        }

        private bool Method2()
        {
            if (FirstObject != null && SecondObject != null)
            {
                if (FirstObject.Object == SecondObject.Object)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_DIFFERENT_BEVEL_OBJECTS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                    Method0();
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    return false;
                }
                if (FirstObject.BevelCuttingType != SecondObject.BevelCuttingType)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_BEVEL_OBJECTS_OF_SAME_BEVEL_CUTTING_TYPE"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                    Method0();
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    return false;
                }
            }
            return true;
        }

        private void Method3(CommonCanvas wpfcommonCanvas_0, CAMShapeTool camshapeTool_1, UnitPoint unitPoint_1)
        {
            CloseShapeTool closedShapeOuterLayer = camshapeTool_1.CAMShapeParam.RequireClosedShapeOuterLayer();
            if ((closedShapeOuterLayer.TopBevelCloseShape != null && Method4(wpfcommonCanvas_0, closedShapeOuterLayer.TopBevelCloseShape, unitPoint_1, BevelCuttingType.Top)) || (closedShapeOuterLayer.BottomBevelCloseShape != null && Method4(wpfcommonCanvas_0, closedShapeOuterLayer.BottomBevelCloseShape, unitPoint_1, BevelCuttingType.Bottom)))
            {
                return;
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if ((closedShapeInnerObject.TopBevelCloseShape != null && Method4(wpfcommonCanvas_0, closedShapeInnerObject.TopBevelCloseShape, unitPoint_1, BevelCuttingType.Top)) || (closedShapeInnerObject.BottomBevelCloseShape != null && Method4(wpfcommonCanvas_0, closedShapeInnerObject.BottomBevelCloseShape, unitPoint_1, BevelCuttingType.Bottom)))
                {
                    break;
                }
            }
        }

        private bool Method4(CommonCanvas wpfcommonCanvas_0, CloseShapeTool closeShapeTool_1, UnitPoint unitPoint_1, BevelCuttingType bevelCuttingType_0)
        {
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            UnitPoint unitPoint_3 = UnitPoint.Empty;
            bool bool_ = false;
            foreach (IDrawObject drawingObject in closeShapeTool_1.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ObjectType != CommonEnums.EShape.Circle && drawingObject.PointInObject(wpfcommonCanvas_0, unitPoint_1))
                {
                    Method5(drawingObject, unitPoint_1, ref unitPoint_2, ref unitPoint_3, ref bool_);
                    if (FirstObject == null)
                    {
                        FirstObject = new ExtendBevelObjectDetail
                        {
                            BevelCuttingType = bevelCuttingType_0,
                            FixedPoint = unitPoint_2,
                            MovingPoint = unitPoint_3,
                            Object = drawingObject,
                            IsMovingPointStartPoint = bool_
                        };
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
                        return true;
                    }
                    if (SecondObject == null)
                    {
                        SecondObject = new ExtendBevelObjectDetail
                        {
                            BevelCuttingType = bevelCuttingType_0,
                            FixedPoint = unitPoint_2,
                            MovingPoint = unitPoint_3,
                            Object = drawingObject,
                            IsMovingPointStartPoint = bool_
                        };
                        CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
                        return true;
                    }
                }
            }
            return false;
        }

        private static void Method5(IDrawObject idrawObject_0, UnitPoint unitPoint_1, ref UnitPoint unitPoint_2, ref UnitPoint unitPoint_3, ref bool bool_3)
        {
            switch (idrawObject_0)
            {
                case CurveTool curve when curve.ObjectType == CommonEnums.EShape.Curve:
                    {
                        CurveTool curveTool = curve;
                        double num = PointHelper.Distance(curveTool.CurveParam.StartPoint, unitPoint_1);
                        double num2 = PointHelper.Distance(curveTool.CurveParam.EndPoint, unitPoint_1);
                        if (num < num2)
                        {
                            unitPoint_2 = curveTool.CurveParam.EndPoint;
                            unitPoint_3 = curveTool.CurveParam.StartPoint;
                            bool_3 = true;
                        }
                        else
                        {
                            unitPoint_2 = curveTool.CurveParam.StartPoint;
                            unitPoint_3 = curveTool.CurveParam.EndPoint;
                            bool_3 = false;
                        }
                        break;
                    }
                case { ObjectType: CommonEnums.EShape.Line }:
                    {
                        LineTool lineTool = (LineTool)idrawObject_0;
                        double num = PointHelper.Distance(lineTool.LineParam.StartPoint, unitPoint_1);
                        double num2 = PointHelper.Distance(lineTool.LineParam.EndPoint, unitPoint_1);
                        if (num < num2)
                        {
                            unitPoint_2 = lineTool.LineParam.EndPoint;
                            unitPoint_3 = lineTool.LineParam.StartPoint;
                            bool_3 = true;
                        }
                        else
                        {
                            unitPoint_2 = lineTool.LineParam.StartPoint;
                            unitPoint_3 = lineTool.LineParam.EndPoint;
                            bool_3 = false;
                        }
                        break;
                    }
                case ArcTool arc when arc.ObjectType == CommonEnums.EShape.Arc:
                    {
                        ArcTool arcTool = arc;
                        double num = PointHelper.Distance(arcTool.ArcParam.StartPoint, unitPoint_1);
                        double num2 = PointHelper.Distance(arcTool.ArcParam.EndPoint, unitPoint_1);
                        if (num < num2)
                        {
                            unitPoint_2 = arcTool.ArcParam.EndPoint;
                            unitPoint_3 = arcTool.ArcParam.StartPoint;
                            bool_3 = true;
                        }
                        else
                        {
                            unitPoint_2 = arcTool.ArcParam.StartPoint;
                            unitPoint_3 = arcTool.ArcParam.EndPoint;
                            bool_3 = false;
                        }
                        break;
                    }
                default:
                    break;
            }
        }
    }
}
