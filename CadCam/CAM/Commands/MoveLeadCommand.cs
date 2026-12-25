using SteelsFab.CadCam.CAM.Bevel;
using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Commands;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class MoveLeadCommand : BaseCommand
    {
        private CommonEnums.ApplyOperationMode applyOperationMode_0 = CommonEnums.ApplyOperationMode.OnlyCurrentPart;

        public override async void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
        {
            if (CanExecute() && commandSenderType == CommandEnums.CommandSenderType.MouseDown && CurrentCommandStatusExtended == CommandEnums.CommandStatusExtended.Step1)
            {
                await MoveAt(mousePoint).ConfigureAwait(true);
            }
        }

        public override void ShowCommandStatus()
        {
            string string_ = string.Empty;
            string empty = string.Empty;
            switch (CurrentCommandStatusExtended)
            {
                case CommandEnums.CommandStatusExtended.Step1:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD");
                    break;
                case CommandEnums.CommandStatusExtended.Step2:
                    string_ = CurrentCanvas.GetStatusBarMessage("SELECT_APPLICATION_ON_THE_WINDOW");
                    break;
                case CommandEnums.CommandStatusExtended.None:
                case CommandEnums.CommandStatusExtended.Select:
                case CommandEnums.CommandStatusExtended.OperationFailed:
                case CommandEnums.CommandStatusExtended.EditProperty:
                case CommandEnums.CommandStatusExtended.Step3:
                case CommandEnums.CommandStatusExtended.Step4:
                default:
                    break;
            }
            CurrentCanvas.SetStatusBarMessage(empty, string_);
        }

        public MoveLeadCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public MoveLeadCommand(CommonEnums.ApplyOperationMode applyOperationMode1)
        {
            applyOperationMode_0 = applyOperationMode1;
        }

        internal async Task MoveAt(UnitPoint unitPoint_1)
        {
            bool bool_ = true;
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.CurrentShape != CommonEnums.EShape.LeadInLeadOut)
            {
                return;
            }
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint_1);
            if (@class == null)
            {
                return;
            }
            IDrawObject idrawObject_ = @class.IDrawObject_0;
            CAMShapeTool cAMShapeTool_ = @class.CAMShapeTool_0;
            bool boolean_ = @class.Boolean_0;
            LeadPoint? leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(idrawObject_);
            leadPoint ??= wPFCamCanvas.ToolPath.FindSlicingLeadPoint(cAMShapeTool_);
            if (leadPoint == null && @class.BevelCuttingType_0 != BevelCuttingType.Side && @class.IDrawObject_1 != null)
            {
                leadPoint = wPFCamCanvas.ToolPath.FindLeadPoint(@class.IDrawObject_1);
                if (leadPoint != null)
                {
                    idrawObject_ = @class.IDrawObject_1;
                }
            }
            if (!Method8(leadPoint))
            {
                return;
            }
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step2);
            CommonEnums.ApplyOperationMode mode = await wPFCamCanvas.SelectPartScope(applyOperationMode_0).ConfigureAwait(true);
            ShowCommandStatus(CommandEnums.CommandStatusExtended.Step1);
            if (mode == CommonEnums.ApplyOperationMode.Cancel)
            {
                return;
            }

            applyOperationMode_0 = mode;
            if (CurrentCanvas.CurrentCommand is ModifyLeadParentCommand parent)
            {
                parent.OperationMode = mode;
            }

            LeadHelper.SetLeadValidationParameters();
            wPFCamCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
            switch (applyOperationMode_0)
            {
                case CommonEnums.ApplyOperationMode.OnlyCurrentPart:
                    _ = Method2(wPFCamCanvas, cAMShapeTool_, idrawObject_, unitPoint_1, boolean_, ref bool_);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    Method4(wPFCamCanvas, cAMShapeTool_, idrawObject_, unitPoint_1, @class.Boolean_0, bool_4: true);
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    Method4(wPFCamCanvas, cAMShapeTool_, idrawObject_, unitPoint_1, @class.Boolean_0, bool_4: false);
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CAxisHelper.ShowInvalidCAxisWarningMessage(wPFCamCanvas);
        }

        private static bool Method2(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, IDrawObject? idrawObject_0, UnitPoint unitPoint_1, bool bool_3, ref bool bool_4)
        {
            return LeadHelper.MoveLeadPointManually(idrawObject_0, camshapeTool_0, unitPoint_1, wpfcamCanvas_0, bool_3, ref bool_4);
        }

        private static void Method4(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, IDrawObject idrawObject_0, UnitPoint unitPoint_1, bool bool_3, bool bool_4)
        {
            Configuration configuration = Configuration.GetConfiguration();
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            bool flag = camshapeTool_0.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
            camshapeTool_0.UpdateMeasurementsAndLocation();
            UnitPoint centerOfGravityPoint = camshapeTool_0.CenterOfGravityPoint;
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint unitPoint2 = UnitPoint.Empty;
            UnitPoint unitPoint3 = UnitPoint.Empty;
            UnitPoint unitPoint4 = UnitPoint.Empty;
            double num = 0.0;
            if (camshapeTool_0.RotationAngle != 0.0)
            {
                num = camshapeTool_0.RotationAngle;
                unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.FirstRotation - num);
                unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.SecondRotation - num);
                unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
                unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.FourthRotation - num);
            }
            else
            {
                switch (camshapeTool_0.Rotation)
                {
                    case 0:
                    case 1:
                        num = configuration.FirstRotation;
                        unitPoint = unitPoint_1;
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                        unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                        unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                        break;
                    case 2:
                        num = configuration.SecondRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                        unitPoint2 = unitPoint_1;
                        unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                        unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                        break;
                    case 3:
                        num = configuration.ThirdRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                        unitPoint3 = unitPoint_1;
                        unitPoint4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                        break;
                    case 4:
                        num = configuration.FourthRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                        unitPoint3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                        unitPoint4 = unitPoint_1;
                        break;
                    default:
                        break;
                }
            }
            if (!flag)
            {
                List<CloseShapeTool>? list = null;
                if (idrawObject_0 is CloseShapeTool closeShapeTool_)
                {
                    list = ShapeHelper.GetOtherInnerContours(camshapeTool_0, closeShapeTool_, BevelCuttingType.Side);
                    Method7(wpfcamCanvas_0, toolPath, list, closeShapeTool_, unitPoint_1, leadPointValidityInput.IsCheckIntersectionWithOtherShapes, bool_3);
                }
                if (BevelShapeHelper.HasAnyBevelCloseShape(camshapeTool_0))
                {
                    bool bool_5 = false;
                    _ = Method2(wpfcamCanvas_0, camshapeTool_0, idrawObject_0 as CloseShapeTool, unitPoint_1, bool_3, ref bool_5);
                }
                List<LeadPoint> list2 = [.. toolPath.Where(leadPoint_0 => leadPoint_0 is not AutoOrderedCommonCutCloseShapeLeadPoint)];
                for (int num2 = 1; num2 < list2.Count; num2++)
                {
                    LeadPoint leadPoint = list2[num2];
                    if (ReferenceEquals(camshapeTool_0, leadPoint.CamShape))
                    {
                        continue;
                    }
                    if (!leadPointValidityInput.IsAllowedToContinue)
                    {
                        break;
                    }
                    if (!Method8(leadPoint))
                    {
                        continue;
                    }
                    if (bool_4)
                    {
                        double double_ = leadPoint.RequireCamShape().RotationAngle + leadPoint.RequireCamShape().RotationAngleAdjusted;
                        double double_2 = camshapeTool_0.RotationAngle + camshapeTool_0.RotationAngleAdjusted;
                        if (!double_.EqualsInPrecision4Rounded(double_2))
                        {
                            continue;
                        }
                    }
                    if (leadPoint.RequireOriginalDrawObject().FamilyId != idrawObject_0.FamilyId)
                    {
                        continue;
                    }
                    int num3 = toolPath.FindLeadPointIndex(leadPoint.OriginalDrawObject);
                    if (num3 != -1)
                    {
                        leadPoint.RequireCamShape().UpdateMeasurementsAndLocation();
                        UnitPoint unitPoint_2 = LeadHelper.MapPointBetweenParts(camshapeTool_0, leadPoint.RequireCamShape(), centerOfGravityPoint, unitPoint_1, unitPoint, unitPoint2, unitPoint3, unitPoint4, num);
                        if (idrawObject_0 is CloseShapeTool)
                        {
                            _ = Method2(wpfcamCanvas_0, leadPoint.RequireCamShape(), leadPoint.OriginalDrawObject, unitPoint_2, bool_3, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                        }
                        if (list != null)
                        {
                            List<CloseShapeTool>? list_ = ShapeHelper.ApplyRotationToInnerContours(leadPoint.RequireCamShape(), list, BevelCuttingType.Side);
                            CloseShapeTool? closeShapeTool_2 = leadPoint.OriginalDrawObject as CloseShapeTool;
                            Method7(wpfcamCanvas_0, toolPath, list_, closeShapeTool_2, unitPoint_2, leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                            ShapeHelper.ResetRotationAngles(list_);
                        }
                    }
                }
                ShapeHelper.ResetRotationAngles(list);
            }
            if (!flag)
            {
                return;
            }
            List<AutoOrderedCommonCutCloseShapeLeadPoint> source = [.. toolPath.OfType<AutoOrderedCommonCutCloseShapeLeadPoint>()];
            List<AutoOrderedCommonCutCloseShapeLeadPoint> list3 = [.. source.Where(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut)];
            if (list3 != null && list3.Count > 0)
            {
                if (bool_3)
                {
                    Method6(wpfcamCanvas_0, camshapeTool_0, idrawObject_0, centerOfGravityPoint, unitPoint_1, unitPoint, unitPoint2, unitPoint3, unitPoint4, num, leadPointValidityInput, bool_4);
                }
                if (!bool_3)
                {
                    Method5(wpfcamCanvas_0, list3, camshapeTool_0, idrawObject_0, unitPoint_1, leadPointValidityInput, bool_4);
                }
            }
            List<AutoOrderedCommonCutCloseShapeLeadPoint> list4 = [.. source.Where(autoOrderedCommonCutCloseShapeLeadPoint_0 => !autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut)];
            if (list4 == null || list4.Count <= 0)
            {
                return;
            }
            if (bool_3)
            {
                Method6(wpfcamCanvas_0, camshapeTool_0, idrawObject_0, centerOfGravityPoint, unitPoint_1, unitPoint, unitPoint2, unitPoint3, unitPoint4, num, leadPointValidityInput, bool_4);
            }
            if (bool_3)
            {
                return;
            }
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list5 = [.. from autoOrderedCommonCutCloseShapeLeadPoint_0 in list4
                                                                         group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId into igrouping_0
                                                                         select igrouping_0.ToList()];
            List<AutoOrderedCommonCutCloseShapeLeadPoint>? list6 = list5.FirstOrDefault(list8 => list8?.Exists(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape == camshapeTool_0) ?? false);
            if (list6 != null && list6.Count > 0)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint = list6.FirstOrDefault(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape == camshapeTool_0);
                if (autoOrderedCommonCutCloseShapeLeadPoint != null && !bool_3)
                {
                    _ = Method2(wpfcamCanvas_0, autoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape(), autoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer(), unitPoint_1, bool_3: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                    _ = list5.Remove(list6);
                }
            }
            for (int num4 = 0; num4 < list5.Count; num4++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> list7 = list5[num4];
                if (list7 == null || list7.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint2 = list7.FirstOrDefault();
                if (autoOrderedCommonCutCloseShapeLeadPoint2 == null)
                {
                    continue;
                }
                if (!leadPointValidityInput.IsAllowedToContinue)
                {
                    break;
                }
                if ((!(autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().UniqueID != camshapeTool_0.UniqueID) || !(autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().Id != camshapeTool_0.Id) || !(Convert.ToString(autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camshapeTool_0.Data, CultureInfo.CurrentCulture))) && (!bool_4 || ShapeHelper.HasSameRotation(camshapeTool_0, autoOrderedCommonCutCloseShapeLeadPoint2.CamShape)) && !(autoOrderedCommonCutCloseShapeLeadPoint2.RequireOriginalDrawObject().FamilyId != idrawObject_0.FamilyId))
                {
                    int num5 = toolPath.FindLeadPointIndex(autoOrderedCommonCutCloseShapeLeadPoint2.OriginalDrawObject);
                    if (num5 != -1)
                    {
                        autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().UpdateMeasurementsAndLocation();
                        UnitPoint unitPoint_3 = LeadHelper.MapPointBetweenParts(camshapeTool_0, autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape(), centerOfGravityPoint, unitPoint_1, unitPoint, unitPoint2, unitPoint3, unitPoint4, num);
                        _ = Method2(wpfcamCanvas_0, autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape(), autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer(), unitPoint_3, bool_3: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                    }
                }
            }
        }

        private static void Method5(CamCanvas wpfcamCanvas_0, List<AutoOrderedCommonCutCloseShapeLeadPoint> list_0, CAMShapeTool camshapeTool_0, IDrawObject idrawObject_0, UnitPoint unitPoint_1, LeadPointValidityInput leadPointValidityInput_0, bool bool_3)
        {
            Configuration configurationSettings = wpfcamCanvas_0.ConfigurationSettings;
            camshapeTool_0.UpdateMeasurementsAndLocation();
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list = [.. from autoOrderedCommonCutCloseShapeLeadPoint_0 in list_0
                                                                        group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId into igrouping_0
                                                                        select igrouping_0.ToList()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> list_1 = [.. wpfcamCanvas_0.GetCamShapes()];
            int num = -1;
            CloseShapeTool? closeShapeTool = null;
            AutoOrderedCommonCutLeadPoint? autoOrderedCommonCutLeadPoint = null;
            Tuple<UnitPoint, UnitPoint, UnitPoint, UnitPoint>? tuple = null;
            List<AutoOrderedCommonCutCloseShapeLeadPoint>? list2 = list.FirstOrDefault(list7 => list7?.Exists(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId == camshapeTool_0.CommoncutGroupId) ?? false);
            if (list2 != null && list2.Count > 0)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint = list2.FirstOrDefault(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId == camshapeTool_0.CommoncutGroupId);
                if (autoOrderedCommonCutCloseShapeLeadPoint != null)
                {
                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint;
                    for (int num2 = 0; num2 < autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints.Count; num2++)
                    {
                        AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint2 = autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints[num2];
                        if (autoOrderedCommonCutLeadPoint2 == null)
                        {
                            continue;
                        }
                        CloseShapeTool? closeShapeTool2 = autoOrderedCommonCutLeadPoint2.OriginalSideCloseShape;
                        closeShapeTool2 ??= autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool;
                        if (closeShapeTool2 == null || !closeShapeTool2.PointInObject(wpfcamCanvas_0, unitPoint_1) || MicroJointHelper.HasMicroJoint(closeShapeTool2))
                        {
                            continue;
                        }
                        for (int num3 = 0; num3 < autoOrderedCommonCutLeadPoint2.DrawObjects.Count; num3++)
                        {
                            IDrawObject drawObject = autoOrderedCommonCutLeadPoint2.DrawObjects[num3];
                            if (drawObject != null && drawObject.PointInObject(wpfcamCanvas_0, unitPoint_1) && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                            {
                                autoOrderedCommonCutLeadPoint = autoOrderedCommonCutLeadPoint2;
                                break;
                            }
                        }
                        if (autoOrderedCommonCutLeadPoint != null)
                        {
                            num = num2;
                            break;
                        }
                    }
                    if (autoOrderedCommonCutLeadPoint == null || num < 0)
                    {
                        return;
                    }
                    closeShapeTool = autoOrderedCommonCutLeadPoint.OriginalSideCloseShape;
                    if (closeShapeTool == null)
                    {
                        return;
                    }
                    tuple = Method10(configurationSettings, closeShapeTool, unitPoint_1, camshapeTool_0.RotationAngle, camshapeTool_0.Rotation);
                    List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> list3 = [Tuple.Create(autoOrderedCommonCutLeadPoint, unitPoint_1, num)];
                    List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> list4 = list3;
                    if (!autoOrderedCommonCutLeadPoint.IsOuterLead)
                    {
                        for (int num4 = 0; num4 < autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints.Count; num4++)
                        {
                            AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint3 = autoOrderedCommonCutCloseShapeLeadPoint2.AutoOrderedCommonCutLeadPoints[num4];
                            if (autoOrderedCommonCutLeadPoint3 == null || autoOrderedCommonCutLeadPoint3 == autoOrderedCommonCutLeadPoint || autoOrderedCommonCutLeadPoint.IsOuterLead != autoOrderedCommonCutLeadPoint3.IsOuterLead)
                            {
                                continue;
                            }
                            CloseShapeTool? closeShapeTool3 = autoOrderedCommonCutLeadPoint3.OriginalSideCloseShape;
                            closeShapeTool3 ??= autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool;
                            if (closeShapeTool3 == null || !ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool) || MicroJointHelper.HasMicroJoint(closeShapeTool3))
                            {
                                continue;
                            }
                            UnitPoint unitPoint = LeadHelper.MapPointBetweenContours(closeShapeTool, autoOrderedCommonCutLeadPoint3.OriginalSideCloseShape, closeShapeTool.CenterOfGravityPoint, unitPoint_1, tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4, camshapeTool_0.RotationAngle, camshapeTool_0.RotationAngle, camshapeTool_0.Rotation);
                            if (unitPoint.IsEmpty)
                            {
                                continue;
                            }
                            for (int num5 = 0; num5 < autoOrderedCommonCutLeadPoint3.DrawObjects.Count; num5++)
                            {
                                IDrawObject drawObject2 = autoOrderedCommonCutLeadPoint3.DrawObjects[num5];
                                if (drawObject2 != null && drawObject2.PointInObject(wpfcamCanvas_0, unitPoint) && drawObject2.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && drawObject2.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                                {
                                    list4.Add(Tuple.Create(autoOrderedCommonCutLeadPoint3, unitPoint, num4));
                                    break;
                                }
                            }
                        }
                    }
                    if (!LeadHelper.TryApplyCommonCutLeadEdits(wpfcamCanvas_0, autoOrderedCommonCutCloseShapeLeadPoint2, list4, toolPath, list_1, leadPointValidityInput_0))
                    {
                        return;
                    }
                    _ = list.Remove(list2);
                }
            }
            for (int num6 = 0; num6 < list.Count; num6++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> list5 = list[num6];
                if (list5 == null || list5.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint3 = list5.FirstOrDefault();
                if (autoOrderedCommonCutCloseShapeLeadPoint3 == null)
                {
                    continue;
                }
                if (!leadPointValidityInput_0.IsAllowedToContinue)
                {
                    break;
                }
                if ((autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().UniqueID != camshapeTool_0.UniqueID && autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().Id != camshapeTool_0.Id && Convert.ToString(autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camshapeTool_0.Data, CultureInfo.CurrentCulture)) || (bool_3 && !ShapeHelper.HasSameRotation(camshapeTool_0, autoOrderedCommonCutCloseShapeLeadPoint3.CamShape)) || autoOrderedCommonCutCloseShapeLeadPoint3.RequireOriginalDrawObject().FamilyId != idrawObject_0.FamilyId)
                {
                    continue;
                }
                autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().UpdateMeasurementsAndLocation();
                List<Tuple<AutoOrderedCommonCutLeadPoint, UnitPoint, int>> list6 = [];
                for (int num7 = 0; num7 < autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints.Count; num7++)
                {
                    AutoOrderedCommonCutLeadPoint autoOrderedCommonCutLeadPoint4 = autoOrderedCommonCutCloseShapeLeadPoint3.AutoOrderedCommonCutLeadPoints[num7];
                    if (autoOrderedCommonCutLeadPoint4 == null || (autoOrderedCommonCutLeadPoint ?? throw new UnreachableException("autoOrderedCommonCutLeadPoint has no value.")).IsOuterLead != autoOrderedCommonCutLeadPoint4.IsOuterLead)
                    {
                        continue;
                    }
                    CloseShapeTool? closeShapeTool4 = autoOrderedCommonCutLeadPoint4.OriginalSideCloseShape;
                    closeShapeTool4 ??= autoOrderedCommonCutLeadPoint4.OriginalDrawObject as CloseShapeTool;
                    if (closeShapeTool4 == null || !ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint4.OriginalDrawObject as CloseShapeTool) || MicroJointHelper.HasMicroJoint(closeShapeTool4))
                    {
                        continue;
                    }
                    UnitPoint unitPoint2 = LeadHelper.MapPointBetweenContours(closeShapeTool, autoOrderedCommonCutLeadPoint4.OriginalSideCloseShape, (closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).CenterOfGravityPoint, unitPoint_1, (tuple ?? throw new UnreachableException("tuple has no value.")).Item1, tuple.Item2, tuple.Item3, tuple.Item4, camshapeTool_0.RotationAngle, autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().RotationAngle, autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().Rotation);
                    if (unitPoint2.IsEmpty)
                    {
                        continue;
                    }
                    for (int num8 = 0; num8 < autoOrderedCommonCutLeadPoint4.DrawObjects.Count; num8++)
                    {
                        IDrawObject drawObject3 = autoOrderedCommonCutLeadPoint4.DrawObjects[num8];
                        if (drawObject3 != null && drawObject3.PointInObject(wpfcamCanvas_0, unitPoint2) && drawObject3.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && drawObject3.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                        {
                            list6.Add(Tuple.Create(autoOrderedCommonCutLeadPoint4, unitPoint2, num7));
                            break;
                        }
                    }
                }
                if (list6 != null && list6.Count != 0 && !LeadHelper.TryApplyCommonCutLeadEdits(wpfcamCanvas_0, autoOrderedCommonCutCloseShapeLeadPoint3, list6, toolPath, list_1, leadPointValidityInput_0))
                {
                    break;
                }
            }
        }

        private static void Method6(CamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_0, IDrawObject idrawObject_0, UnitPoint unitPoint_1, UnitPoint unitPoint_2, UnitPoint unitPoint_3, UnitPoint unitPoint_4, UnitPoint unitPoint_5, UnitPoint unitPoint_6, double double_0, LeadPointValidityInput leadPointValidityInput_0, bool bool_3)
        {
            ToolPath toolPath = wpfcamCanvas_0.ToolPath;
            List<CloseShapeTool>? list = null;
            if (idrawObject_0 is not CloseShapeTool closeShapeTool)
            {
                return;
            }
            list = ShapeHelper.GetOtherInnerContours(camshapeTool_0, closeShapeTool, BevelCuttingType.Side);
            if (list != null && list.Count > 0)
            {
                list.Add(closeShapeTool);
            }
            Method7(wpfcamCanvas_0, toolPath, list, closeShapeTool, unitPoint_2, leadPointValidityInput_0.IsCheckIntersectionWithOtherShapes);
            List<LeadPoint> list2 = [.. toolPath.Where(leadPoint_0 => leadPoint_0 is not OriginLeadPoint && leadPoint_0.RequireCamShape().CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !leadPoint_0.IsOuterLead)];
            for (int num = 0; num < list2.Count; num++)
            {
                if (!leadPointValidityInput_0.IsAllowedToContinue)
                {
                    break;
                }
                LeadPoint leadPoint = list2[num];
                if (Method8(leadPoint) && (!(leadPoint.RequireCamShape().UniqueID != camshapeTool_0.UniqueID) || !(leadPoint.RequireCamShape().Id != camshapeTool_0.Id) || !(Convert.ToString(leadPoint.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camshapeTool_0.Data, CultureInfo.CurrentCulture))) && (!bool_3 || ShapeHelper.HasSameRotation(camshapeTool_0, leadPoint.CamShape)) && !(leadPoint.RequireOriginalDrawObject().FamilyId != idrawObject_0.FamilyId))
                {
                    leadPoint.RequireCamShape().UpdateMeasurementsAndLocation();
                    UnitPoint unitPoint_7 = LeadHelper.MapPointBetweenParts(camshapeTool_0, leadPoint.RequireCamShape(), unitPoint_1, unitPoint_2, unitPoint_3, unitPoint_4, unitPoint_5, unitPoint_6, double_0);
                    if (idrawObject_0 is CloseShapeTool)
                    {
                        _ = Method2(wpfcamCanvas_0, leadPoint.RequireCamShape(), leadPoint.RequireOriginalDrawObject(), unitPoint_7, bool_3: true, ref leadPointValidityInput_0.IsCheckIntersectionWithOtherShapes);
                    }
                    if (list != null)
                    {
                        List<CloseShapeTool>? list_ = ShapeHelper.ApplyRotationToInnerContours(leadPoint.RequireCamShape(), list, BevelCuttingType.Side);
                        CloseShapeTool? closeShapeTool_ = leadPoint.OriginalDrawObject as CloseShapeTool;
                        Method7(wpfcamCanvas_0, toolPath, list_, closeShapeTool_, unitPoint_7, leadPointValidityInput_0.IsCheckIntersectionWithOtherShapes);
                        ShapeHelper.ResetRotationAngles(list_);
                    }
                }
            }
            ShapeHelper.ResetRotationAngles(list);
        }

        private static void Method7(CamCanvas wpfcamCanvas_0, ToolPath toolPath_0, List<CloseShapeTool>? list_0, CloseShapeTool? closeShapeTool_0, UnitPoint unitPoint_1, bool bool_3, bool bool_4 = true)
        {
            if (closeShapeTool_0 == null)
            {
                return;
            }
            CloseShapeTool closeShapeTool = closeShapeTool_0;
            LeadPoint? leadPoint = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool.Id, BevelCuttingType.Side);
            if (leadPoint == null)
            {
                return;
            }
            UnitPoint unitPoint = closeShapeTool.CenterOfGravityPoint - closeShapeTool_0.CenterOfGravityPoint;
            UnitPoint unitPoint_2 = unitPoint_1 + unitPoint;
            if (!Method2(wpfcamCanvas_0, leadPoint.RequireCamShape(), leadPoint.RequireOriginalDrawObject(), unitPoint_2, bool_4, ref bool_3) || list_0 == null || list_0.Count == 0)
            {
                return;
            }
            for (int i = 0; i < list_0.Count; i++)
            {
                closeShapeTool = list_0[i];
                if (closeShapeTool == null || ReferenceEquals(closeShapeTool, closeShapeTool_0))
                {
                    continue;
                }
                leadPoint = toolPath_0.FindLeadPointByCloseShapeID(closeShapeTool.Id, BevelCuttingType.Side);
                if (leadPoint != null)
                {
                    UnitPoint unitPoint2 = unitPoint_1;
                    if (!closeShapeTool.RotationAngle.EqualsInPrecision4(0.0))
                    {
                        unitPoint2 = PointHelper.GetRotatedPoint(unitPoint2, closeShapeTool_0.CenterOfGravityPoint, 0.0 - closeShapeTool.RotationAngle);
                    }
                    unitPoint = closeShapeTool.CenterOfGravityPoint - closeShapeTool_0.CenterOfGravityPoint;
                    unitPoint_2 = unitPoint2 + unitPoint;
                    _ = Method2(wpfcamCanvas_0, leadPoint.RequireCamShape(), leadPoint.RequireOriginalDrawObject(), unitPoint_2, bool_3: true, ref bool_3);
                }
            }
        }

        private static bool Method8(LeadPoint? leadPoint_0)
        {
            if (leadPoint_0 == null)
            {
                return false;
            }
            if (leadPoint_0 is not RemnantLeadPoint and not MicroJointCloseShapeLeadPoint and not OpenShapeLeadPoint and not MarkingShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                if (leadPoint_0 is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    return Method9(bevelCloseShapeLeadPoint);
                }
                if (leadPoint_0 is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                {
                    if (autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.Any(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint))
                    {
                        return false;
                    }
                }
                return leadPoint_0.Type == BevelCuttingType.Side;
            }
            return false;
        }

        private static bool Method9(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint_0)
        {
            return bevelCloseShapeLeadPoint_0 != null && !BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint_0.OriginalSideCloseShape);
        }

        private static Tuple<UnitPoint, UnitPoint, UnitPoint, UnitPoint> Method10(Configuration configuration_0, CloseShapeTool closeShapeTool_0, UnitPoint unitPoint_1, double double_0, int int_0)
        {
            closeShapeTool_0.UpdateMeasurementsAndLocation();
            UnitPoint centerOfGravityPoint = closeShapeTool_0.CenterOfGravityPoint;
            UnitPoint item = UnitPoint.Empty;
            UnitPoint item2 = UnitPoint.Empty;
            UnitPoint item3 = UnitPoint.Empty;
            UnitPoint item4 = UnitPoint.Empty;
            double num;
            if (double_0 != 0.0)
            {
                num = double_0;
                item = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration_0.FirstRotation - num);
                item2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration_0.SecondRotation - num);
                item3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration_0.ThirdRotation - num);
                item4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration_0.FourthRotation - num);
            }
            else
            {
                switch (int_0)
                {
                    case 0:
                    case 1:
                        _ = configuration_0.FirstRotation;
                        item = unitPoint_1;
                        item2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.SecondRotation - configuration_0.FirstRotation);
                        item3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.ThirdRotation - configuration_0.FirstRotation);
                        item4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FourthRotation - configuration_0.FirstRotation);
                        break;
                    case 2:
                        _ = configuration_0.SecondRotation;
                        item = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FirstRotation - configuration_0.SecondRotation);
                        item2 = unitPoint_1;
                        item3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.ThirdRotation - configuration_0.SecondRotation);
                        item4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FourthRotation - configuration_0.SecondRotation);
                        break;
                    case 3:
                        _ = configuration_0.ThirdRotation;
                        item = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FirstRotation - configuration_0.ThirdRotation);
                        item2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.SecondRotation - configuration_0.ThirdRotation);
                        item3 = unitPoint_1;
                        item4 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FourthRotation - configuration_0.ThirdRotation);
                        break;
                    case 4:
                        _ = configuration_0.FourthRotation;
                        item = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.FirstRotation - configuration_0.FourthRotation);
                        item2 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.SecondRotation - configuration_0.FourthRotation);
                        item3 = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration_0.ThirdRotation - configuration_0.FourthRotation);
                        item4 = unitPoint_1;
                        break;
                    default:
                        break;
                }
            }
            return Tuple.Create(item, item2, item3, item4);
        }

    }
}
