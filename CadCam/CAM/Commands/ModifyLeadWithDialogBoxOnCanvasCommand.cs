using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsCAM.CadCam.CommonEnums.MessageBoxResult;

namespace SteelsCAM.CadCam.Command
{
    public class ModifyLeadWithDialogBoxOnCanvasCommand : BaseCommand
    {
        private class Class2034
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [CompilerGenerated]
            private UnitPoint unitPoint_1;

            [CompilerGenerated]
            private bool bool_0;

            [ReadOnly(true)]
            [LocalizedDisplayName("LeadPointOnShape")]
            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_0;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_0 = value;
                }
            }

            [LocalizedDisplayName("OtherLeadPoint")]
            public UnitPoint UnitPoint_1
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_1;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_1 = value;
                }
            }

            [ReadOnly(true)]
            [LocalizedDisplayName("IsLeadIn")]
            public bool Boolean_0
            {
                [CompilerGenerated]
                get
                {
                    return bool_0;
                }
                [CompilerGenerated]
                set
                {
                    bool_0 = value;
                }
            }
        }

        private class Class2035
        {
            private double double_0;

            private double double_1;

            [CompilerGenerated]
            private bool bool_0;

            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [LocalizedDisplayName("IsLeadIn")]
            [ReadOnly(true)]
            public bool Boolean_0
            {
                [CompilerGenerated]
                get
                {
                    return bool_0;
                }
                [CompilerGenerated]
                set
                {
                    bool_0 = value;
                }
            }

            [LocalizedDisplayName("LeadPointOnShape")]
            [ReadOnly(true)]
            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get
                {
                    return unitPoint_0;
                }
                [CompilerGenerated]
                set
                {
                    unitPoint_0 = value;
                }
            }

            [LocalizedDisplayName("Radius")]
            public double Radius
            {
                get
                {
                    return double_0;
                }
                set
                {
                    double_0 = value.ConvertToDoubleSafe().RoundToThreePrecision();
                }
            }

            [LocalizedDisplayName("Length")]
            public double Double_0
            {
                get
                {
                    return double_1;
                }
                set
                {
                    double_1 = value.ConvertToDoubleSafe().RoundToThreePrecision();
                }
            }
        }

        private LeadPoint leadPoint_0;

        private LeadPoint leadPoint_1;

        private int int_0 = -1;

        private bool bool_3 = true;

        [CompilerGenerated]
        private IDrawObject idrawObject_0;

        private IDrawObject SelectedLead
        {
            [CompilerGenerated]
            get
            {
                return idrawObject_0;
            }
            [CompilerGenerated]
            set
            {
                idrawObject_0 = value;
            }
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
                {
                    method_4();
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
                CurrentCanvas.DoInvalidate();
            }
        }

        public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
                {
                    method_4();
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
                CurrentCanvas.DoInvalidate();
            }
        }

        private bool method_0()
        {
            if (!(CurrentCanvas is CamCanvas wPFCamCanvas))
            {
                return false;
            }
            if (wPFCamCanvas.ToolPath.Count < 2)
            {
                return false;
            }
            int num = 1;
            LeadPoint leadPoint;
            while (true)
            {
                if (num < wPFCamCanvas.ToolPath.Count)
                {
                    leadPoint = wPFCamCanvas.ToolPath[num];
                    if (leadPoint.LeadInObject != null && leadPoint.LeadOutObject != null)
                    {
                        if (leadPoint.LeadInObject.PointInObject(wPFCamCanvas, MousePoint))
                        {
                            leadPoint_0 = leadPoint;
                            SelectedLead = leadPoint.LeadInObject;
                            bool_3 = false;
                            int_0 = num;
                            method_1(leadPoint_0);
                            return true;
                        }
                        if (leadPoint.LeadOutObject.PointInObject(wPFCamCanvas, MousePoint))
                        {
                            break;
                        }
                    }
                    num++;
                    continue;
                }
                return false;
            }
            leadPoint_0 = leadPoint;
            SelectedLead = leadPoint.LeadOutObject;
            bool_3 = true;
            int_0 = num;
            method_1(leadPoint_0);
            return true;
        }

        private void method_1(LeadPoint leadPoint_2)
        {
            leadPoint_1 = leadPoint_2.Clone() as LeadPoint;
        }

        private void method_2()
        {
            if (int_0 != -1)
            {
                method_3();
            }
        }

        private void method_3()
        {
            if (bool_3)
            {
                leadPoint_0.LeadOutObject = SelectedLead;
            }
            else
            {
                leadPoint_0.LeadInObject = SelectedLead;
            }
            CloseShapeTool closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
            bool bool_ = !(leadPoint_0 is OuterCloseShapeLeadPoint);
            if (smethod_0(closeShapeTool_, ref leadPoint_0, bool_))
            {
                List<CAMShapeTool> ienumerable_ = (from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects
                                                   where camshapeTool_0.UniqueID != leadPoint_0.CamShape.UniqueID
                                                   select camshapeTool_0).ToList();
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint_0, ienumerable_))
                {
                    (CurrentCanvas as CamCanvas).ToolPath[int_0] = leadPoint_0;
                    return;
                }
            }
            MessageBoxResult dialogResult = Common.ShowMessage(Localization.LocalizedText.Get("Cam.ContinueWithInvalidLead"), Localization.LocalizedText.Get("Cam.InvalidLead"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult == MessageBoxResult.No)
            {
                leadPoint_0 = leadPoint_1;
            }
            else
            {
                (CurrentCanvas as CamCanvas).ToolPath[int_0] = leadPoint_0;
            }
        }

        private static bool smethod_0(CloseShapeTool closeShapeTool_0, ref LeadPoint leadPoint_2, bool bool_4)
        {
            LeadSettings defaultLeadSettings = Configuration.GetConfiguration().DefaultLeadSettings;
            bool flag = (defaultLeadSettings.IsInnerLeadOutAsArcSelected ? defaultLeadSettings.InnerLeadOutArcLength : defaultLeadSettings.InnerLeadOutLength) > 0.0;
            bool flag2 = (defaultLeadSettings.IsInnerLeadInAsArcSelected ? defaultLeadSettings.InnerLeadInArcLength : defaultLeadSettings.InnerLeadInLength) > 0.0;
            bool flag3 = (defaultLeadSettings.IsOuterLeadOutAsArcSelected ? defaultLeadSettings.OuterLeadOutArcLength : defaultLeadSettings.OuterLeadOutLength) > 0.0;
            bool flag4 = (defaultLeadSettings.IsOuterLeadInAsArcSelected ? defaultLeadSettings.OuterLeadInArcLength : defaultLeadSettings.OuterLeadInLength) > 0.0;
            bool flag5;
            if (bool_4)
            {
                flag5 = !flag2 || closeShapeTool_0.IsLeadPointValid(leadPoint_2.LeadInPoint, leadPoint_2.IsOuterLead, bool_1: true);
                if (flag5 && flag)
                {
                    flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_2.LeadOutPoint, leadPoint_2.IsOuterLead, bool_1: true);
                }
            }
            else
            {
                flag5 = !flag4 || closeShapeTool_0.IsLeadPointValid(leadPoint_2.LeadInPoint, leadPoint_2.IsOuterLead, bool_1: true);
                if (flag5 && flag3)
                {
                    flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_2.LeadOutPoint, leadPoint_2.IsOuterLead, bool_1: true);
                }
            }
            if (!flag5)
            {
                return false;
            }
            return !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint_2, (CloseShapeTool)closeShapeTool_0.Clone());
        }

        private void method_4()
        {
            if (!method_0())
            {
                return;
            }
            if (SelectedLead is LineTool)
            {
                if (bool_3)
                {
                    Class2034 @class = new();
                    @class.Boolean_0 = false;
                    @class.UnitPoint_1 = leadPoint_0.LeadOutPoint;
                    @class.UnitPoint_0 = leadPoint_0.LiloPointOnShape;
                    Class2034 dialogInput = DialogHelper.GetDialogInput(@class);
                    if (dialogInput == null)
                    {
                        return;
                    }
                    SelectedLead.ShapeParam = new LineParameter(dialogInput.UnitPoint_0, dialogInput.UnitPoint_1);
                }
                else
                {
                    Class2034 class2 = new();
                    class2.Boolean_0 = true;
                    class2.UnitPoint_1 = leadPoint_0.LeadInPoint;
                    class2.UnitPoint_0 = leadPoint_0.LiloPointOnShape;
                    Class2034 dialogInput2 = DialogHelper.GetDialogInput(class2);
                    if (dialogInput2 == null)
                    {
                        return;
                    }
                    SelectedLead.ShapeParam = new LineParameter(dialogInput2.UnitPoint_1, dialogInput2.UnitPoint_0);
                }
            }
            else if (bool_3)
            {
                ArcTool arcTool = SelectedLead as ArcTool;
                Class2035 class3 = new();
                class3.Boolean_0 = !bool_3;
                class3.Double_0 = ArcHelper.GetArcLenght(arcTool.ArcParam);
                class3.Radius = arcTool.ArcParam.Radius;
                class3.UnitPoint_0 = leadPoint_0.LiloPointOnShape;
                Class2035 dialogInput3 = DialogHelper.GetDialogInput(class3);
                if (dialogInput3 == null)
                {
                    return;
                }
                double double_ = ConversionHelper.DegressToRadians(arcTool.ArcParam.StartAngle + 180.0);
                UnitPoint c = HitUtil.LineEndpointFloating(leadPoint_0.LiloPointOnShape, double_, dialogInput3.Radius, bool_0: false);
                double arcSweepAngle = ArcHelper.GetArcSweepAngle(dialogInput3.Radius, dialogInput3.Double_0);
                double double_2 = (arcTool.ArcParam.StartAngle + arcSweepAngle) % 360.0;
                UnitPoint a = CircleHelper.PointOnCircle(c, dialogInput3.Radius, double_2, bool_0: true);
                SelectedLead.ShapeParam = new ArcParameter(c, dialogInput3.Radius, arcTool.ArcParam.StartPoint, a, arcTool.ArcParam.Direction);
            }
            else
            {
                ArcTool arcTool2 = SelectedLead as ArcTool;
                Class2035 class4 = new();
                class4.Boolean_0 = !bool_3;
                class4.Double_0 = ArcHelper.GetArcLenght(arcTool2.ArcParam);
                class4.Radius = arcTool2.ArcParam.Radius;
                class4.UnitPoint_0 = leadPoint_0.LiloPointOnShape;
                Class2035 dialogInput4 = DialogHelper.GetDialogInput(class4);
                if (dialogInput4 == null)
                {
                    return;
                }
                double double_3 = ConversionHelper.DegressToRadians(arcTool2.ArcParam.EndAngle + 180.0);
                UnitPoint c2 = HitUtil.LineEndpointFloating(leadPoint_0.LiloPointOnShape, double_3, dialogInput4.Radius, bool_0: false);
                double arcSweepAngle2 = ArcHelper.GetArcSweepAngle(dialogInput4.Radius, dialogInput4.Double_0);
                double double_4 = (360.0 + arcTool2.ArcParam.EndAngle - arcSweepAngle2) % 360.0;
                UnitPoint a2 = CircleHelper.PointOnCircle(c2, dialogInput4.Radius, double_4, bool_0: true);
                SelectedLead.ShapeParam = new ArcParameter(c2, dialogInput4.Radius, a2, arcTool2.ArcParam.EndPoint, arcTool2.ArcParam.Direction);
            }
            method_2();
        }

    }
}
