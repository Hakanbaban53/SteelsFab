using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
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
            private UnitPoint unitPoint;

            private UnitPoint point;

            [ReadOnly(true)]
            [LocalizedDisplayName("LeadPointOnShape")]
            public UnitPoint LeadPointOnShape
            {
                get => unitPoint;
                set => unitPoint = value;
            }

            [LocalizedDisplayName("OtherLeadPoint")]
            public UnitPoint OtherLeadPoint
            {
                get => point;
                set => point = value;
            }

            [ReadOnly(true)]
            [LocalizedDisplayName("IsLeadIn")]
            public bool IsLeadIn { get; set; }
        }

        private class LeadInOutEditInput
        {
            private double leadInLength;

            private double leadOutLength;
            private UnitPoint unitPoint;

            [LocalizedDisplayName("IsLeadIn")]
            [ReadOnly(true)]
            public bool IsLeadIn { get; set; }

            [LocalizedDisplayName("LeadPointOnShape")]
            [ReadOnly(true)]
            public UnitPoint LeadPointOnShape
            {
                get => unitPoint;
                set => unitPoint = value;
            }

            [LocalizedDisplayName("Radius")]
            public double Radius
            {
                get => leadInLength; set => leadInLength = value.ConvertToDoubleSafe().RoundToThreePrecision();
            }

            [LocalizedDisplayName("Length")]
            public double Length
            {
                get => leadOutLength; set => leadOutLength = value.ConvertToDoubleSafe().RoundToThreePrecision();
            }
        }

        private LeadPoint? otherLeadPoint;

        private LeadPoint? secondLeadPoint;

        private int index = -1;

        private bool isLeadOut = true;

        private IDrawObject? SelectedLead { get; set; }

        public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute())
            {
                MousePoint = mousePoint;
                if (commandSenderType == CommandEnums.CommandSenderType.MouseDown)
                {
                    ShowLeadDialog();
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
                    ShowLeadDialog();
                }
                CurrentCanvas.SetCurrentOperationStatus(CurrentOperationStatus);
                CurrentCanvas.DoInvalidate();
            }
        }

        [MemberNotNullWhen(true, nameof(otherLeadPoint), nameof(SelectedLead))]
        private bool SelectLeadPoint()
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
                            otherLeadPoint = leadPoint;
                            SelectedLead = leadPoint.LeadInObject;
                            isLeadOut = false;
                            index = num;
                            RememberOriginalLeadPoint(otherLeadPoint);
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
            otherLeadPoint = leadPoint;
            SelectedLead = leadPoint.LeadOutObject;
            isLeadOut = true;
            index = num;
            RememberOriginalLeadPoint(otherLeadPoint);
            return true;
        }

        private void RememberOriginalLeadPoint(LeadPoint leadPoint)
        {
            secondLeadPoint = leadPoint.Clone() as LeadPoint;
        }

        private void ApplyIfSelected()
        {
            if (index != -1)
            {
                ApplySelectedLead();
            }
        }

        private void ApplySelectedLead()
        {
            LeadPoint leadPoint = otherLeadPoint ?? throw new UnreachableException("leadPoint2 has no value.");
            if (isLeadOut)
            {
                leadPoint.LeadOutObject = SelectedLead;
            }
            else
            {
                leadPoint.LeadInObject = SelectedLead;
            }
            CloseShapeTool? closeShapeFromShapes = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint.DrawObjects);
            if (closeShapeFromShapes is null)
            {
                return;
            }
            bool isInner = leadPoint is not OuterCloseShapeLeadPoint;
            if (MatchesDefaultLead(closeShapeFromShapes, leadPoint, isInner))
            {
                List<CAMShapeTool> camShapes = [.. from CAMShapeTool camShape in CurrentCanvas.DataModel.DrawingObjects
                                                   where camShape.UniqueID != leadPoint.RequireCamShape().UniqueID
                                                   select camShape];
                if (!LeadValidationHelper.CheckLeadPointCamShapeIntersection(leadPoint, camShapes))
                {
                    ((CamCanvas)CurrentCanvas).ToolPath[index] = leadPoint;
                    return;
                }
            }
            MessageBoxResult dialogResult = Common.ShowMessage(Localization.LocalizedText.Get("Cam.ContinueWithInvalidLead"), Localization.LocalizedText.Get("Cam.InvalidLead"), MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult == MessageBoxResult.No)
            {
                otherLeadPoint = secondLeadPoint;
            }
            else
            {
                ((CamCanvas)CurrentCanvas).ToolPath[index] = leadPoint;
            }
        }

        private static bool MatchesDefaultLead(CloseShapeTool closeShape, LeadPoint leadPoint, bool isInner)
        {
            LeadSettings defaultLeadSettings = Configuration.GetConfiguration().DefaultLeadSettings;
            bool flag = (defaultLeadSettings.IsInnerLeadOutAsArcSelected ? defaultLeadSettings.InnerLeadOutArcLength : defaultLeadSettings.InnerLeadOutLength) > 0.0;
            bool leadInFits = (defaultLeadSettings.IsInnerLeadInAsArcSelected ? defaultLeadSettings.InnerLeadInArcLength : defaultLeadSettings.InnerLeadInLength) > 0.0;
            bool leadOutFits = (defaultLeadSettings.IsOuterLeadOutAsArcSelected ? defaultLeadSettings.OuterLeadOutArcLength : defaultLeadSettings.OuterLeadOutLength) > 0.0;
            bool leadInArcFits = (defaultLeadSettings.IsOuterLeadInAsArcSelected ? defaultLeadSettings.OuterLeadInArcLength : defaultLeadSettings.OuterLeadInLength) > 0.0;
            bool isLeadPointValid;
            if (isInner)
            {
                isLeadPointValid = !leadInFits || closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead);
                if (isLeadPointValid && flag)
                {
                    isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead);
                }
            }
            else
            {
                isLeadPointValid = !leadInArcFits || closeShape.IsLeadPointValid(leadPoint.LeadInPoint, leadPoint.IsOuterLead);
                if (isLeadPointValid && leadOutFits)
                {
                    isLeadPointValid = closeShape.IsLeadPointValid(leadPoint.LeadOutPoint, leadPoint.IsOuterLead);
                }
            }
            return isLeadPointValid && !LeadValidationHelper.CheckLeadPointCloseShapeIntersection(leadPoint, (CloseShapeTool)closeShape.Clone());
        }

        private void ShowLeadDialog()
        {
            if (!SelectLeadPoint())
            {
                return;
            }
            if (SelectedLead is LineTool)
            {
                if (isLeadOut)
                {
                    LeadPointEditInput @class = new()
                    {
                        IsLeadIn = false,
                        OtherLeadPoint = otherLeadPoint.LeadOutPoint,
                        LeadPointOnShape = otherLeadPoint.LiloPointOnShape
                    };
                    LeadPointEditInput? dialogInput = DialogHelper.GetDialogInput(@class);
                    if (dialogInput == null)
                    {
                        return;
                    }
                    SelectedLead.ShapeParam = new LineParameter(dialogInput.LeadPointOnShape, dialogInput.OtherLeadPoint);
                }
                else
                {
                    LeadPointEditInput class2 = new()
                    {
                        IsLeadIn = true,
                        OtherLeadPoint = otherLeadPoint.LeadInPoint,
                        LeadPointOnShape = otherLeadPoint.LiloPointOnShape
                    };
                    LeadPointEditInput? otherDialogInput = DialogHelper.GetDialogInput(class2);
                    if (otherDialogInput == null)
                    {
                        return;
                    }
                    SelectedLead.ShapeParam = new LineParameter(otherDialogInput.OtherLeadPoint, otherDialogInput.LeadPointOnShape);
                }
            }
            else if (isLeadOut)
            {
                ArcTool? arcTool = SelectedLead as ArcTool;
                LeadInOutEditInput class3 = new()
                {
                    IsLeadIn = !isLeadOut,
                    Length = ArcHelper.GetArcLenght((arcTool ?? throw new UnreachableException("arcTool has no value.")).ArcParam),
                    Radius = arcTool.ArcParam.Radius,
                    LeadPointOnShape = otherLeadPoint.LiloPointOnShape
                };
                LeadInOutEditInput? secondDialogInput = DialogHelper.GetDialogInput(class3);
                if (secondDialogInput == null)
                {
                    return;
                }
                double otherAngle = ConversionHelper.DegressToRadians(arcTool.ArcParam.StartAngle + 180.0);
                UnitPoint c = HitUtil.LineEndpointFloating(otherLeadPoint.LiloPointOnShape, otherAngle, secondDialogInput.Radius, roundToWhole: false);
                double arcSweepAngle = ArcHelper.GetArcSweepAngle(secondDialogInput.Radius, secondDialogInput.Length);
                double endAngle = (arcTool.ArcParam.StartAngle + arcSweepAngle) % 360.0;
                UnitPoint a = CircleHelper.PointOnCircle(c, secondDialogInput.Radius, endAngle, isDegrees: true);
                SelectedLead.ShapeParam = new ArcParameter(c, secondDialogInput.Radius, arcTool.ArcParam.StartPoint, a, arcTool.ArcParam.Direction);
            }
            else
            {
                ArcTool? otherArcTool = SelectedLead as ArcTool;
                LeadInOutEditInput class4 = new()
                {
                    IsLeadIn = !isLeadOut,
                    Length = ArcHelper.GetArcLenght((otherArcTool ?? throw new UnreachableException("arcTool2 has no value.")).ArcParam),
                    Radius = otherArcTool.ArcParam.Radius,
                    LeadPointOnShape = otherLeadPoint.LiloPointOnShape
                };
                LeadInOutEditInput? thirdDialogInput = DialogHelper.GetDialogInput(class4);
                if (thirdDialogInput == null)
                {
                    return;
                }
                double angle = ConversionHelper.DegressToRadians(otherArcTool.ArcParam.EndAngle + 180.0);
                UnitPoint c2 = HitUtil.LineEndpointFloating(otherLeadPoint.LiloPointOnShape, angle, thirdDialogInput.Radius, roundToWhole: false);
                double otherArcSweepAngle = ArcHelper.GetArcSweepAngle(thirdDialogInput.Radius, thirdDialogInput.Length);
                double startAngle = (360.0 + otherArcTool.ArcParam.EndAngle - otherArcSweepAngle) % 360.0;
                UnitPoint a2 = CircleHelper.PointOnCircle(c2, thirdDialogInput.Radius, startAngle, isDegrees: true);
                SelectedLead.ShapeParam = new ArcParameter(c2, thirdDialogInput.Radius, a2, otherArcTool.ArcParam.EndPoint, otherArcTool.ArcParam.Direction);
            }
            ApplyIfSelected();
        }

    }
}
