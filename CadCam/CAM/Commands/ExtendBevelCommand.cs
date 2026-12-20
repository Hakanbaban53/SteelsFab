using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command
{
    public class ExtendBevelCommand : BaseCommand
    {

        [CompilerGenerated]
        private CAMShapeTool camshapeTool_0;
        [CompilerGenerated]
        private ExtendBevelObjectDetail extendBevelObjectDetail_0;

        [CompilerGenerated]
        private ExtendBevelObjectDetail extendBevelObjectDetail_1;

        private CAMShapeTool CamShape
        {
            [CompilerGenerated]
            get
            {
                return camshapeTool_0;
            }
            [CompilerGenerated]
            set
            {
                camshapeTool_0 = value;
            }
        }

        private ExtendBevelObjectDetail FirstObject
        {
            [CompilerGenerated]
            get
            {
                return extendBevelObjectDetail_0;
            }
            [CompilerGenerated]
            set
            {
                extendBevelObjectDetail_0 = value;
            }
        }

        private ExtendBevelObjectDetail SecondObject
        {
            [CompilerGenerated]
            get
            {
                return extendBevelObjectDetail_1;
            }
            [CompilerGenerated]
            set
            {
                extendBevelObjectDetail_1 = value;
            }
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
            if (commandSenderType != CommandEnums.CommandSenderType.MouseUp || hitList == null || hitList.Count == 0 || !(hitList.First() is CAMShapeTool cAMShapeTool) || !method_1())
            {
                return;
            }
            if (CamShape != null && cAMShapeTool.UniqueID != CamShape.UniqueID)
            {
                _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_BEVEL_OBJECTS_FROM_A_SAME_PART"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                method_0();
                CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                return;
            }
            CamShape = cAMShapeTool;
            CamCanvas wpfcamCanvas_ = CurrentCanvas as CamCanvas;
            method_3(wpfcamCanvas_, cAMShapeTool, mousePoint);
            if (!method_2())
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
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        private void method_0()
        {
            CamShape = null;
            FirstObject = null;
            SecondObject = null;
        }

        private bool method_1()
        {
            if (FirstObject != null && SecondObject != null)
            {
                return false;
            }
            return true;
        }

        private bool method_2()
        {
            if (FirstObject != null && SecondObject != null)
            {
                if (FirstObject.Object == SecondObject.Object)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_DIFFERENT_BEVEL_OBJECTS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                    method_0();
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    return false;
                }
                if (FirstObject.BevelCuttingType != SecondObject.BevelCuttingType)
                {
                    _ = CurrentCanvas.ShowCommandDialog(CommonFunction.GetUIMessage("SELECT_BEVEL_OBJECTS_OF_SAME_BEVEL_CUTTING_TYPE"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
                    method_0();
                    CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
                    return false;
                }
            }
            return true;
        }

        private void method_3(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_1, UnitPoint unitPoint_1)
        {
            if ((camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null && method_4(wpfcamCanvas_0, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, unitPoint_1, BevelCuttingType.Top)) || (camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null && method_4(wpfcamCanvas_0, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, unitPoint_1, BevelCuttingType.Bottom)))
            {
                return;
            }
            foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects)
            {
                if ((closedShapeInnerObject.TopBevelCloseShape != null && method_4(wpfcamCanvas_0, closedShapeInnerObject.TopBevelCloseShape, unitPoint_1, BevelCuttingType.Top)) || (closedShapeInnerObject.BottomBevelCloseShape != null && method_4(wpfcamCanvas_0, closedShapeInnerObject.BottomBevelCloseShape, unitPoint_1, BevelCuttingType.Bottom)))
                {
                    break;
                }
            }
        }

        private bool method_4(CamCanvas wpfcamCanvas_0, CloseShapeTool closeShapeTool_1, UnitPoint unitPoint_1, BevelCuttingType bevelCuttingType_0)
        {
            UnitPoint unitPoint_2 = UnitPoint.Empty;
            UnitPoint unitPoint_3 = UnitPoint.Empty;
            bool bool_ = false;
            foreach (IDrawObject drawingObject in closeShapeTool_1.CloseShapeParam.DrawingObjects)
            {
                if (drawingObject.ObjectType != CommonEnums.eShape.Circle && drawingObject.PointInObject(wpfcamCanvas_0, unitPoint_1))
                {
                    method_5(drawingObject, unitPoint_1, ref unitPoint_2, ref unitPoint_3, ref bool_);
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

        private void method_5(IDrawObject idrawObject_0, UnitPoint unitPoint_1, ref UnitPoint unitPoint_2, ref UnitPoint unitPoint_3, ref bool bool_3)
        {
            switch (idrawObject_0.ObjectType)
            {
                case CommonEnums.eShape.Curve:
                    {
                        CurveTool curveTool = idrawObject_0 as CurveTool;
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
                case CommonEnums.eShape.Line:
                    {
                        LineTool lineTool = idrawObject_0 as LineTool;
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
                case CommonEnums.eShape.Arc:
                    {
                        ArcTool arcTool = idrawObject_0 as ArcTool;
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
            }
        }
    }
}
