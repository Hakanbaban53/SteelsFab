using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Lead;
using MessageBoxButtons = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxIcon;
using MessageBoxResult = SteelsFab.CadCam.Shared.Core.CommonEnums.MessageBoxResult;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ModifyLeadWithDialogBoxOnCanvasCommand : BaseCommand
    {
        private class LeadPointEditInput
        {
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [CompilerGenerated]
            private UnitPoint unitPoint_1;

            [ReadOnly(true)]
            [LocalizedDisplayName("LeadPointOnShape")]
            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
            }

            [LocalizedDisplayName("OtherLeadPoint")]
            public UnitPoint UnitPoint_1
            {
                [CompilerGenerated]
                get => unitPoint_1; [CompilerGenerated]
                set => unitPoint_1 = value;
            }

            [field: CompilerGenerated]
            [ReadOnly(true)]
            [LocalizedDisplayName("IsLeadIn")]
            public bool Boolean_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }
        }

        private class LeadInOutEditInput
        {
            private double double_0;

            private double double_1;
            [CompilerGenerated]
            private UnitPoint unitPoint_0;

            [field: CompilerGenerated]
            [LocalizedDisplayName("IsLeadIn")]
            [ReadOnly(true)]
            public bool Boolean_0
            {
                [CompilerGenerated]
                get; [CompilerGenerated]
                set;
            }

            [LocalizedDisplayName("LeadPointOnShape")]
            [ReadOnly(true)]
            public UnitPoint UnitPoint_0
            {
                [CompilerGenerated]
                get => unitPoint_0; [CompilerGenerated]
                set => unitPoint_0 = value;
            }

            [LocalizedDisplayName("Radius")]
            public double Radius
            {
                get => double_0; set => double_0 = value.ConvertToDoubleSafe().RoundToThreePrecision();
            }

            [LocalizedDisplayName("Length")]
            public double Double_0
            {
                get => double_1; set => double_1 = value.ConvertToDoubleSafe().RoundToThreePrecision();
            }
        }

        private LeadPoint? leadPoint_0;

        private LeadPoint? leadPoint_1;

        private int int_0 = -1;

        private bool bool_3 = true;

        [field: CompilerGenerated]
        private IDrawObject? SelectedLead
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
                {
                    Method4();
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
                    Method4();
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
                CurrentCanvas.DoInvalidate();
            }
        }

        [MemberNotNullWhen(true, nameof(leadPoint_0), nameof(SelectedLead))]
        private bool Method0()
        {
            if (CurrentCanvas is not CamCanvas wPFCamCanvas)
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
                        if (leadPoint.RequireLeadInObject().PointInObject(wPFCamCanvas, MousePoint))
                        {
                            leadPoint_0 = leadPoint;
                            SelectedLead = leadPoint.LeadInObject;
                            bool_3 = false;
                            int_0 = num;
                            Method_1(leadPoint_0);
                            return true;
                        }
                        if (leadPoint.RequireLeadOutObject().PointInObject(wPFCamCanvas, MousePoint))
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
            Method_1(leadPoint_0);
            return true;
        }

        private void Method_1(LeadPoint leadPoint_2)
        {
            leadPoint_1 = leadPoint_2.Clone() as LeadPoint;
        }

        private void Method2()
        {
            if (int_0 != -1)
            {
                Method3();
            }
        }

        private void Method3()
        {
            LeadPoint leadPoint = leadPoint_0 ?? throw new UnreachableException("leadPoint_0 has no value.");
            if (bool_3)
            {
                leadPoint.LeadOutObject = SelectedLead;
            }
            else
            {
                leadPoint.LeadInObject = SelectedLead;
            }
            CloseShapeTool? closeShapeTool_ = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeTool_ is null)
            {
                return;
            }
            bool bool_ = leadPoint is not OuterCloseShapeLeadPoint;
            if (Smethod0(closeShapeTool_, leadPoint, bool_))
            {
                List<CAMShapeTool> ienumerable_ = [.. from CAMShapeTool camshapeTool_0 in CurrentCanvas.DataModel.DrawingObjects
                                                   where camshapeTool_0.UniqueID != leadPoint.RequireCamShape().UniqueID
                                                   select camshapeTool_0];
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, ienumerable_))
                {
                    ((CamCanvas)CurrentCanvas).ToolPath[int_0] = leadPoint;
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
                ((CamCanvas)CurrentCanvas).ToolPath[int_0] = leadPoint;
            }
        }

        private static bool Smethod0(CloseShapeTool closeShapeTool_0, LeadPoint leadPoint_2, bool bool_4)
        {
            LeadSettings defaultLeadSettings = Configuration.GetConfiguration().DefaultLeadSettings;
            bool flag = (defaultLeadSettings.IsInnerLeadOutAsArcSelected ? defaultLeadSettings.InnerLeadOutArcLength : defaultLeadSettings.InnerLeadOutLength) > 0.0;
            bool flag2 = (defaultLeadSettings.IsInnerLeadInAsArcSelected ? defaultLeadSettings.InnerLeadInArcLength : defaultLeadSettings.InnerLeadInLength) > 0.0;
            bool flag3 = (defaultLeadSettings.IsOuterLeadOutAsArcSelected ? defaultLeadSettings.OuterLeadOutArcLength : defaultLeadSettings.OuterLeadOutLength) > 0.0;
            bool flag4 = (defaultLeadSettings.IsOuterLeadInAsArcSelected ? defaultLeadSettings.OuterLeadInArcLength : defaultLeadSettings.OuterLeadInLength) > 0.0;
            bool flag5;
            if (bool_4)
            {
                flag5 = !flag2 || closeShapeTool_0.IsLeadPointValid(leadPoint_2.LeadInPoint, leadPoint_2.IsOuterLead);
                if (flag5 && flag)
                {
                    flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_2.LeadOutPoint, leadPoint_2.IsOuterLead);
                }
            }
            else
            {
                flag5 = !flag4 || closeShapeTool_0.IsLeadPointValid(leadPoint_2.LeadInPoint, leadPoint_2.IsOuterLead);
                if (flag5 && flag3)
                {
                    flag5 = closeShapeTool_0.IsLeadPointValid(leadPoint_2.LeadOutPoint, leadPoint_2.IsOuterLead);
                }
            }
            return flag5 && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint_2, (CloseShapeTool)closeShapeTool_0.Clone());
        }

        private void Method4()
        {
            if (!Method0())
            {
                return;
            }
            if (SelectedLead is LineTool)
            {
                if (bool_3)
                {
                    LeadPointEditInput @class = new()
                    {
                        Boolean_0 = false,
                        UnitPoint_1 = leadPoint_0.LeadOutPoint,
                        UnitPoint_0 = leadPoint_0.LiloPointOnShape
                    };
                    LeadPointEditInput? dialogInput = DialogHelper.GetDialogInput(@class);
                    if (dialogInput == null)
                    {
                        return;
                    }
                    SelectedLead.ShapeParam = new LineParameter(dialogInput.UnitPoint_0, dialogInput.UnitPoint_1);
                }
                else
                {
                    LeadPointEditInput class2 = new()
                    {
                        Boolean_0 = true,
                        UnitPoint_1 = leadPoint_0.LeadInPoint,
                        UnitPoint_0 = leadPoint_0.LiloPointOnShape
                    };
                    LeadPointEditInput? dialogInput2 = DialogHelper.GetDialogInput(class2);
                    if (dialogInput2 == null)
                    {
                        return;
                    }
                    SelectedLead.ShapeParam = new LineParameter(dialogInput2.UnitPoint_1, dialogInput2.UnitPoint_0);
                }
            }
            else if (bool_3)
            {
                ArcTool? arcTool = SelectedLead as ArcTool;
                LeadInOutEditInput class3 = new()
                {
                    Boolean_0 = !bool_3,
                    Double_0 = ArcHelper.GetArcLenght((arcTool ?? throw new UnreachableException("arcTool has no value.")).ArcParam),
                    Radius = arcTool.ArcParam.Radius,
                    UnitPoint_0 = leadPoint_0.LiloPointOnShape
                };
                LeadInOutEditInput? dialogInput3 = DialogHelper.GetDialogInput(class3);
                if (dialogInput3 == null)
                {
                    return;
                }
                double double_ = ConversionHelper.DegressToRadians(arcTool.ArcParam.StartAngle + 180.0);
                UnitPoint c = HitUtil.LineEndpointFloating(leadPoint_0.LiloPointOnShape, double_, dialogInput3.Radius, bool0: false);
                double arcSweepAngle = ArcHelper.GetArcSweepAngle(dialogInput3.Radius, dialogInput3.Double_0);
                double double_2 = (arcTool.ArcParam.StartAngle + arcSweepAngle) % 360.0;
                UnitPoint a = CircleHelper.PointOnCircle(c, dialogInput3.Radius, double_2, bool0: true);
                SelectedLead.ShapeParam = new ArcParameter(c, dialogInput3.Radius, arcTool.ArcParam.StartPoint, a, arcTool.ArcParam.Direction);
            }
            else
            {
                ArcTool? arcTool2 = SelectedLead as ArcTool;
                LeadInOutEditInput class4 = new()
                {
                    Boolean_0 = !bool_3,
                    Double_0 = ArcHelper.GetArcLenght((arcTool2 ?? throw new UnreachableException("arcTool2 has no value.")).ArcParam),
                    Radius = arcTool2.ArcParam.Radius,
                    UnitPoint_0 = leadPoint_0.LiloPointOnShape
                };
                LeadInOutEditInput? dialogInput4 = DialogHelper.GetDialogInput(class4);
                if (dialogInput4 == null)
                {
                    return;
                }
                double double_3 = ConversionHelper.DegressToRadians(arcTool2.ArcParam.EndAngle + 180.0);
                UnitPoint c2 = HitUtil.LineEndpointFloating(leadPoint_0.LiloPointOnShape, double_3, dialogInput4.Radius, bool0: false);
                double arcSweepAngle2 = ArcHelper.GetArcSweepAngle(dialogInput4.Radius, dialogInput4.Double_0);
                double double_4 = (360.0 + arcTool2.ArcParam.EndAngle - arcSweepAngle2) % 360.0;
                UnitPoint a2 = CircleHelper.PointOnCircle(c2, dialogInput4.Radius, double_4, bool0: true);
                SelectedLead.ShapeParam = new ArcParameter(c2, dialogInput4.Radius, a2, arcTool2.ArcParam.EndPoint, arcTool2.ArcParam.Direction);
            }
            Method2();
        }

    }
}
