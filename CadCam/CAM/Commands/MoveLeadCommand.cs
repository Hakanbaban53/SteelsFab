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
            ShowStepStatus(null,
                (CommandEnums.CommandStatusExtended.Step1, "SELECT_A_NEW_LEADIN_LEADOUT_POSITION_ON_THE_CONTOUR_OR_CONTINUOUSLY_LEFT_CLICK_THE_MOUSE_TO_MODIFY_LEAD"),
                (CommandEnums.CommandStatusExtended.Step2, "SELECT_APPLICATION_ON_THE_WINDOW"));
        }

        public MoveLeadCommand()
        {
            CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
        }

        public MoveLeadCommand(CommonEnums.ApplyOperationMode applyOperationMode1)
        {
            applyOperationMode_0 = applyOperationMode1;
        }

        internal async Task MoveAt(UnitPoint unitPoint)
        {
            bool bool_ = true;
            CamCanvas wPFCamCanvas = (CamCanvas)CurrentCanvas;
            if (wPFCamCanvas.CurrentShape != CommonEnums.EShape.LeadInLeadOut)
            {
                return;
            }
            ShapeFinder.ShapeHit? @class = ShapeFinder.FindBorderHit(wPFCamCanvas, unitPoint);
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
                    _ = Method2(wPFCamCanvas, cAMShapeTool_, idrawObject_, unitPoint, boolean_, ref bool_);
                    break;
                case CommonEnums.ApplyOperationMode.SamePositionParts:
                    Method4(wPFCamCanvas, cAMShapeTool_, idrawObject_, unitPoint, @class.Boolean_0, bool_4: true);
                    break;
                case CommonEnums.ApplyOperationMode.AllIdenticalParts:
                    Method4(wPFCamCanvas, cAMShapeTool_, idrawObject_, unitPoint, @class.Boolean_0, bool_4: false);
                    break;
                case CommonEnums.ApplyOperationMode.Cancel:
                default:
                    break;
            }
            wPFCamCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
            CAxisHelper.ShowInvalidCAxisWarningMessage(wPFCamCanvas);
        }

        private static bool Method2(CamCanvas camCanvas, CAMShapeTool camShape, IDrawObject? drawObject, UnitPoint unitPoint, bool bool_3, ref bool isCheckIntersectionWithOtherShapes)
        {
            return LeadHelper.MoveLeadPointManually(drawObject, camShape, unitPoint, camCanvas, bool_3, ref isCheckIntersectionWithOtherShapes);
        }

        private static void Method4(CamCanvas camCanvas, CAMShapeTool camShape, IDrawObject drawObject, UnitPoint unitPoint_1, bool bool_3, bool bool_4)
        {
            Configuration configuration = Configuration.GetConfiguration();
            ToolPath toolPath = camCanvas.ToolPath;
            LeadPointValidityInput leadPointValidityInput = LeadPointValidityInput.EnableValidationConditions();
            bool flag = camShape.CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId;
            camShape.UpdateMeasurementsAndLocation();
            UnitPoint centerOfGravityPoint = camShape.CenterOfGravityPoint;
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint secondUnitPoint = UnitPoint.Empty;
            UnitPoint thirdUnitPoint = UnitPoint.Empty;
            UnitPoint fourthUnitPoint = UnitPoint.Empty;
            double num = 0.0;
            if (camShape.RotationAngle != 0.0)
            {
                num = camShape.RotationAngle;
                unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.FirstRotation - num);
                secondUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.SecondRotation - num);
                thirdUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
                fourthUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, (double)configuration.FourthRotation - num);
            }
            else
            {
                switch (camShape.Rotation)
                {
                    case 0:
                    case 1:
                        num = configuration.FirstRotation;
                        unitPoint = unitPoint_1;
                        secondUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                        thirdUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                        fourthUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                        break;
                    case 2:
                        num = configuration.SecondRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                        secondUnitPoint = unitPoint_1;
                        thirdUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                        fourthUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                        break;
                    case 3:
                        num = configuration.ThirdRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                        secondUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                        thirdUnitPoint = unitPoint_1;
                        fourthUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                        break;
                    case 4:
                        num = configuration.FourthRotation;
                        unitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                        secondUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                        thirdUnitPoint = PointHelper.GetRotatedPoint(unitPoint_1, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                        fourthUnitPoint = unitPoint_1;
                        break;
                    default:
                        break;
                }
            }
            if (!flag)
            {
                List<CloseShapeTool>? list = null;
                if (drawObject is CloseShapeTool closeShapeTool_)
                {
                    list = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool_, BevelCuttingType.Side);
                    Method7(camCanvas, toolPath, list, closeShapeTool_, unitPoint_1, leadPointValidityInput.IsCheckIntersectionWithOtherShapes, bool_3);
                }
                if (BevelShapeHelper.HasAnyBevelCloseShape(camShape))
                {
                    bool isCheckIntersectionWithOtherShapes = false;
                    _ = Method2(camCanvas, camShape, drawObject as CloseShapeTool, unitPoint_1, bool_3, ref isCheckIntersectionWithOtherShapes);
                }
                List<LeadPoint> leadPoints = [.. toolPath.Where(leadPoint_0 => leadPoint_0 is not AutoOrderedCommonCutCloseShapeLeadPoint)];
                for (int num2 = 1; num2 < leadPoints.Count; num2++)
                {
                    LeadPoint leadPoint = leadPoints[num2];
                    if (ReferenceEquals(camShape, leadPoint.CamShape))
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
                        double rotation = camShape.RotationAngle + camShape.RotationAngleAdjusted;
                        if (!double_.EqualsInPrecision4Rounded(rotation))
                        {
                            continue;
                        }
                    }
                    if (leadPoint.RequireOriginalDrawObject().FamilyId != drawObject.FamilyId)
                    {
                        continue;
                    }
                    int num3 = toolPath.FindLeadPointIndex(leadPoint.OriginalDrawObject);
                    if (num3 != -1)
                    {
                        leadPoint.RequireCamShape().UpdateMeasurementsAndLocation();
                        UnitPoint otherUnitPoint = LeadHelper.MapPointBetweenParts(camShape, leadPoint.RequireCamShape(), centerOfGravityPoint, unitPoint_1, unitPoint, secondUnitPoint, thirdUnitPoint, fourthUnitPoint, num);
                        if (drawObject is CloseShapeTool)
                        {
                            _ = Method2(camCanvas, leadPoint.RequireCamShape(), leadPoint.OriginalDrawObject, otherUnitPoint, bool_3, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                        }
                        if (list != null)
                        {
                            List<CloseShapeTool>? list_ = ShapeHelper.ApplyRotationToInnerContours(leadPoint.RequireCamShape(), list, BevelCuttingType.Side);
                            CloseShapeTool? closeShape = leadPoint.OriginalDrawObject as CloseShapeTool;
                            Method7(camCanvas, toolPath, list_, closeShape, otherUnitPoint, leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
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
            List<AutoOrderedCommonCutCloseShapeLeadPoint> autoOrderedCommonCutCloseShapeLeadPoints = [.. source.Where(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut)];
            if (autoOrderedCommonCutCloseShapeLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoints.Count > 0)
            {
                if (bool_3)
                {
                    Method6(camCanvas, camShape, drawObject, centerOfGravityPoint, unitPoint_1, unitPoint, secondUnitPoint, thirdUnitPoint, fourthUnitPoint, num, leadPointValidityInput, bool_4);
                }
                if (!bool_3)
                {
                    Method5(camCanvas, autoOrderedCommonCutCloseShapeLeadPoints, camShape, drawObject, unitPoint_1, leadPointValidityInput, bool_4);
                }
            }
            List<AutoOrderedCommonCutCloseShapeLeadPoint> otherAutoOrderedCommonCutCloseShapeLeadPoints = [.. source.Where(autoOrderedCommonCutCloseShapeLeadPoint_0 => !autoOrderedCommonCutCloseShapeLeadPoint_0.IsSliceCut)];
            if (otherAutoOrderedCommonCutCloseShapeLeadPoints == null || otherAutoOrderedCommonCutCloseShapeLeadPoints.Count <= 0)
            {
                return;
            }
            if (bool_3)
            {
                Method6(camCanvas, camShape, drawObject, centerOfGravityPoint, unitPoint_1, unitPoint, secondUnitPoint, thirdUnitPoint, fourthUnitPoint, num, leadPointValidityInput, bool_4);
            }
            if (bool_3)
            {
                return;
            }
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> thirdAutoOrderedCommonCutCloseShapeLeadPoints = [.. from autoOrderedCommonCutCloseShapeLeadPoint_0 in otherAutoOrderedCommonCutCloseShapeLeadPoints
                                                                         group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId into igrouping_0
                                                                         select igrouping_0.ToList()];
            List<AutoOrderedCommonCutCloseShapeLeadPoint>? fourthAutoOrderedCommonCutCloseShapeLeadPoints = thirdAutoOrderedCommonCutCloseShapeLeadPoints.FirstOrDefault(list8 => list8?.Exists(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape == camShape) ?? false);
            if (fourthAutoOrderedCommonCutCloseShapeLeadPoints != null && fourthAutoOrderedCommonCutCloseShapeLeadPoints.Count > 0)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint = fourthAutoOrderedCommonCutCloseShapeLeadPoints.FirstOrDefault(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.CamShape == camShape);
                if (autoOrderedCommonCutCloseShapeLeadPoint != null && !bool_3)
                {
                    _ = Method2(camCanvas, autoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape(), autoOrderedCommonCutCloseShapeLeadPoint.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer(), unitPoint_1, bool_3: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                    _ = thirdAutoOrderedCommonCutCloseShapeLeadPoints.Remove(fourthAutoOrderedCommonCutCloseShapeLeadPoints);
                }
            }
            for (int num4 = 0; num4 < thirdAutoOrderedCommonCutCloseShapeLeadPoints.Count; num4++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> list7 = thirdAutoOrderedCommonCutCloseShapeLeadPoints[num4];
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
                if ((!(autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().UniqueID != camShape.UniqueID) || !(autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().Id != camShape.Id) || !(Convert.ToString(autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture))) && (!bool_4 || ShapeHelper.HasSameRotation(camShape, autoOrderedCommonCutCloseShapeLeadPoint2.CamShape)) && !(autoOrderedCommonCutCloseShapeLeadPoint2.RequireOriginalDrawObject().FamilyId != drawObject.FamilyId))
                {
                    int num5 = toolPath.FindLeadPointIndex(autoOrderedCommonCutCloseShapeLeadPoint2.OriginalDrawObject);
                    if (num5 != -1)
                    {
                        autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().UpdateMeasurementsAndLocation();
                        UnitPoint unitPoint_3 = LeadHelper.MapPointBetweenParts(camShape, autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape(), centerOfGravityPoint, unitPoint_1, unitPoint, secondUnitPoint, thirdUnitPoint, fourthUnitPoint, num);
                        _ = Method2(camCanvas, autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape(), autoOrderedCommonCutCloseShapeLeadPoint2.RequireCamShape().CAMShapeParam.RequireClosedShapeOuterLayer(), unitPoint_3, bool_3: false, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                    }
                }
            }
        }

        private static void Method5(CamCanvas camCanvas, List<AutoOrderedCommonCutCloseShapeLeadPoint> list_0, CAMShapeTool camShape, IDrawObject idrawObject_0, UnitPoint unitPoint_1, LeadPointValidityInput leadPointValidityInput, bool bool_3)
        {
            Configuration configurationSettings = camCanvas.ConfigurationSettings;
            camShape.UpdateMeasurementsAndLocation();
            ToolPath toolPath = camCanvas.ToolPath;
            List<List<AutoOrderedCommonCutCloseShapeLeadPoint>> list = [.. from autoOrderedCommonCutCloseShapeLeadPoint_0 in list_0
                                                                        group autoOrderedCommonCutCloseShapeLeadPoint_0 by autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId into igrouping_0
                                                                        select igrouping_0.ToList()];
            if (list == null || list.Count == 0)
            {
                return;
            }
            List<CAMShapeTool> camShapes = [.. camCanvas.GetCamShapes()];
            int num = -1;
            CloseShapeTool? closeShapeTool = null;
            AutoOrderedCommonCutLeadPoint? autoOrderedCommonCutLeadPoint = null;
            Tuple<UnitPoint, UnitPoint, UnitPoint, UnitPoint>? tuple = null;
            List<AutoOrderedCommonCutCloseShapeLeadPoint>? autoOrderedCommonCutCloseShapeLeadPoints = list.FirstOrDefault(list7 => list7?.Exists(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId == camShape.CommoncutGroupId) ?? false);
            if (autoOrderedCommonCutCloseShapeLeadPoints != null && autoOrderedCommonCutCloseShapeLeadPoints.Count > 0)
            {
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint = autoOrderedCommonCutCloseShapeLeadPoints.FirstOrDefault(autoOrderedCommonCutCloseShapeLeadPoint_0 => autoOrderedCommonCutCloseShapeLeadPoint_0.RequireCamShape().CommoncutGroupId == camShape.CommoncutGroupId);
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
                        CloseShapeTool? closeShape = autoOrderedCommonCutLeadPoint2.OriginalSideCloseShape;
                        closeShape ??= autoOrderedCommonCutLeadPoint2.OriginalDrawObject as CloseShapeTool;
                        if (closeShape == null || !closeShape.PointInObject(camCanvas, unitPoint_1) || MicroJointHelper.HasMicroJoint(closeShape))
                        {
                            continue;
                        }
                        for (int num3 = 0; num3 < autoOrderedCommonCutLeadPoint2.DrawObjects.Count; num3++)
                        {
                            IDrawObject drawObject = autoOrderedCommonCutLeadPoint2.DrawObjects[num3];
                            if (drawObject != null && drawObject.PointInObject(camCanvas, unitPoint_1) && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && drawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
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
                    tuple = Method10(configurationSettings, closeShapeTool, unitPoint_1, camShape.RotationAngle, camShape.Rotation);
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
                            CloseShapeTool? otherCloseShape = autoOrderedCommonCutLeadPoint3.OriginalSideCloseShape;
                            otherCloseShape ??= autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool;
                            if (otherCloseShape == null || !ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint3.OriginalDrawObject as CloseShapeTool) || MicroJointHelper.HasMicroJoint(otherCloseShape))
                            {
                                continue;
                            }
                            UnitPoint unitPoint = LeadHelper.MapPointBetweenContours(closeShapeTool, autoOrderedCommonCutLeadPoint3.OriginalSideCloseShape, closeShapeTool.CenterOfGravityPoint, unitPoint_1, tuple.Item1, tuple.Item2, tuple.Item3, tuple.Item4, camShape.RotationAngle, camShape.RotationAngle, camShape.Rotation);
                            if (unitPoint.IsEmpty)
                            {
                                continue;
                            }
                            for (int num5 = 0; num5 < autoOrderedCommonCutLeadPoint3.DrawObjects.Count; num5++)
                            {
                                IDrawObject otherDrawObject = autoOrderedCommonCutLeadPoint3.DrawObjects[num5];
                                if (otherDrawObject != null && otherDrawObject.PointInObject(camCanvas, unitPoint) && otherDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && otherDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                                {
                                    list4.Add(Tuple.Create(autoOrderedCommonCutLeadPoint3, unitPoint, num4));
                                    break;
                                }
                            }
                        }
                    }
                    if (!LeadHelper.TryApplyCommonCutLeadEdits(camCanvas, autoOrderedCommonCutCloseShapeLeadPoint2, list4, toolPath, camShapes, leadPointValidityInput))
                    {
                        return;
                    }
                    _ = list.Remove(autoOrderedCommonCutCloseShapeLeadPoints);
                }
            }
            for (int num6 = 0; num6 < list.Count; num6++)
            {
                List<AutoOrderedCommonCutCloseShapeLeadPoint> otherAutoOrderedCommonCutCloseShapeLeadPoints = list[num6];
                if (otherAutoOrderedCommonCutCloseShapeLeadPoints == null || otherAutoOrderedCommonCutCloseShapeLeadPoints.Count == 0)
                {
                    continue;
                }
                AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint3 = otherAutoOrderedCommonCutCloseShapeLeadPoints.FirstOrDefault();
                if (autoOrderedCommonCutCloseShapeLeadPoint3 == null)
                {
                    continue;
                }
                if (!leadPointValidityInput.IsAllowedToContinue)
                {
                    break;
                }
                if ((autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().UniqueID != camShape.UniqueID && autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().Id != camShape.Id && Convert.ToString(autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture)) || (bool_3 && !ShapeHelper.HasSameRotation(camShape, autoOrderedCommonCutCloseShapeLeadPoint3.CamShape)) || autoOrderedCommonCutCloseShapeLeadPoint3.RequireOriginalDrawObject().FamilyId != idrawObject_0.FamilyId)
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
                    CloseShapeTool? thirdCloseShape = autoOrderedCommonCutLeadPoint4.OriginalSideCloseShape;
                    thirdCloseShape ??= autoOrderedCommonCutLeadPoint4.OriginalDrawObject as CloseShapeTool;
                    if (thirdCloseShape == null || !ShapeHelper.SharesAnyFamily(autoOrderedCommonCutLeadPoint.OriginalDrawObject as CloseShapeTool, autoOrderedCommonCutLeadPoint4.OriginalDrawObject as CloseShapeTool) || MicroJointHelper.HasMicroJoint(thirdCloseShape))
                    {
                        continue;
                    }
                    UnitPoint point = LeadHelper.MapPointBetweenContours(closeShapeTool, autoOrderedCommonCutLeadPoint4.OriginalSideCloseShape, (closeShapeTool ?? throw new UnreachableException("closeShapeTool has no value.")).CenterOfGravityPoint, unitPoint_1, (tuple ?? throw new UnreachableException("tuple has no value.")).Item1, tuple.Item2, tuple.Item3, tuple.Item4, camShape.RotationAngle, autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().RotationAngle, autoOrderedCommonCutCloseShapeLeadPoint3.RequireCamShape().Rotation);
                    if (point.IsEmpty)
                    {
                        continue;
                    }
                    for (int num8 = 0; num8 < autoOrderedCommonCutLeadPoint4.DrawObjects.Count; num8++)
                    {
                        IDrawObject thirdDrawObject = autoOrderedCommonCutLeadPoint4.DrawObjects[num8];
                        if (thirdDrawObject != null && thirdDrawObject.PointInObject(camCanvas, point) && thirdDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommonCutConsider && thirdDrawObject.OperationMode.Mode != CommonEnums.EOperationMode.CommoncutIgnore)
                        {
                            list6.Add(Tuple.Create(autoOrderedCommonCutLeadPoint4, point, num7));
                            break;
                        }
                    }
                }
                if (list6 != null && list6.Count != 0 && !LeadHelper.TryApplyCommonCutLeadEdits(camCanvas, autoOrderedCommonCutCloseShapeLeadPoint3, list6, toolPath, camShapes, leadPointValidityInput))
                {
                    break;
                }
            }
        }

        private static void Method6(CamCanvas camCanvas, CAMShapeTool camShape, IDrawObject drawObject, UnitPoint centerOfGravityPoint, UnitPoint firstUnitPoint, UnitPoint unitPoint, UnitPoint secondUnitPoint, UnitPoint thirdUnitPoint, UnitPoint fourthUnitPoint, double double_0, LeadPointValidityInput leadPointValidityInput, bool bool_3)
        {
            ToolPath toolPath = camCanvas.ToolPath;
            List<CloseShapeTool>? list = null;
            if (drawObject is not CloseShapeTool closeShapeTool)
            {
                return;
            }
            list = ShapeHelper.GetOtherInnerContours(camShape, closeShapeTool, BevelCuttingType.Side);
            if (list != null && list.Count > 0)
            {
                list.Add(closeShapeTool);
            }
            Method7(camCanvas, toolPath, list, closeShapeTool, firstUnitPoint, leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
            List<LeadPoint> leadPoints = [.. toolPath.Where(leadPoint_0 => leadPoint_0 is not OriginLeadPoint && leadPoint_0.RequireCamShape().CommoncutGroupId != CommonConstants.DefaultCommonCutGroupId && !leadPoint_0.IsOuterLead)];
            for (int num = 0; num < leadPoints.Count; num++)
            {
                if (!leadPointValidityInput.IsAllowedToContinue)
                {
                    break;
                }
                LeadPoint leadPoint = leadPoints[num];
                if (Method8(leadPoint) && (!(leadPoint.RequireCamShape().UniqueID != camShape.UniqueID) || !(leadPoint.RequireCamShape().Id != camShape.Id) || !(Convert.ToString(leadPoint.RequireCamShape().Data, CultureInfo.CurrentCulture) != Convert.ToString(camShape.Data, CultureInfo.CurrentCulture))) && (!bool_3 || ShapeHelper.HasSameRotation(camShape, leadPoint.CamShape)) && !(leadPoint.RequireOriginalDrawObject().FamilyId != drawObject.FamilyId))
                {
                    leadPoint.RequireCamShape().UpdateMeasurementsAndLocation();
                    UnitPoint otherUnitPoint = LeadHelper.MapPointBetweenParts(camShape, leadPoint.RequireCamShape(), centerOfGravityPoint, firstUnitPoint, unitPoint, secondUnitPoint, thirdUnitPoint, fourthUnitPoint, double_0);
                    if (drawObject is CloseShapeTool)
                    {
                        _ = Method2(camCanvas, leadPoint.RequireCamShape(), leadPoint.RequireOriginalDrawObject(), otherUnitPoint, bool_3: true, ref leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                    }
                    if (list != null)
                    {
                        List<CloseShapeTool>? list_ = ShapeHelper.ApplyRotationToInnerContours(leadPoint.RequireCamShape(), list, BevelCuttingType.Side);
                        CloseShapeTool? closeShapeTool_ = leadPoint.OriginalDrawObject as CloseShapeTool;
                        Method7(camCanvas, toolPath, list_, closeShapeTool_, otherUnitPoint, leadPointValidityInput.IsCheckIntersectionWithOtherShapes);
                        ShapeHelper.ResetRotationAngles(list_);
                    }
                }
            }
            ShapeHelper.ResetRotationAngles(list);
        }

        private static void Method7(CamCanvas camCanvas, ToolPath toolPath, List<CloseShapeTool>? closeShapes, CloseShapeTool? closeShape, UnitPoint unitPoint_1, bool isCheckIntersectionWithOtherShapes, bool bool_4 = true)
        {
            if (closeShape == null)
            {
                return;
            }
            CloseShapeTool closeShapeTool = closeShape;
            LeadPoint? leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool.Id, BevelCuttingType.Side);
            if (leadPoint == null)
            {
                return;
            }
            UnitPoint unitPoint = closeShapeTool.CenterOfGravityPoint - closeShape.CenterOfGravityPoint;
            UnitPoint otherUnitPoint = unitPoint_1 + unitPoint;
            if (!Method2(camCanvas, leadPoint.RequireCamShape(), leadPoint.RequireOriginalDrawObject(), otherUnitPoint, bool_4, ref isCheckIntersectionWithOtherShapes) || closeShapes == null || closeShapes.Count == 0)
            {
                return;
            }
            for (int i = 0; i < closeShapes.Count; i++)
            {
                closeShapeTool = closeShapes[i];
                if (closeShapeTool == null || ReferenceEquals(closeShapeTool, closeShape))
                {
                    continue;
                }
                leadPoint = toolPath.FindLeadPointByCloseShapeID(closeShapeTool.Id, BevelCuttingType.Side);
                if (leadPoint != null)
                {
                    UnitPoint firstUnitPoint = unitPoint_1;
                    if (!closeShapeTool.RotationAngle.EqualsInPrecision4(0.0))
                    {
                        firstUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, closeShape.CenterOfGravityPoint, 0.0 - closeShapeTool.RotationAngle);
                    }
                    unitPoint = closeShapeTool.CenterOfGravityPoint - closeShape.CenterOfGravityPoint;
                    otherUnitPoint = firstUnitPoint + unitPoint;
                    _ = Method2(camCanvas, leadPoint.RequireCamShape(), leadPoint.RequireOriginalDrawObject(), otherUnitPoint, bool_3: true, ref isCheckIntersectionWithOtherShapes);
                }
            }
        }

        private static bool Method8(LeadPoint? leadPoint)
        {
            if (leadPoint == null)
            {
                return false;
            }
            if (leadPoint is not RemnantLeadPoint and not MicroJointCloseShapeLeadPoint and not OpenShapeLeadPoint and not MarkingShapeLeadPoint and not CutEdgeNotCutEdgeCloseShapeLeadPoint)
            {
                if (leadPoint is BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
                {
                    return Method9(bevelCloseShapeLeadPoint);
                }
                if (leadPoint is AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint)
                {
                    if (autoOrderedCommonCutCloseShapeLeadPoint.DrawObjects.Any(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.MicroJoint))
                    {
                        return false;
                    }
                }
                return leadPoint.Type == BevelCuttingType.Side;
            }
            return false;
        }

        private static bool Method9(BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint)
        {
            return bevelCloseShapeLeadPoint != null && !BevelShapeHelper.IsBevelAppliedOnEdges(bevelCloseShapeLeadPoint.OriginalSideCloseShape);
        }

        private static Tuple<UnitPoint, UnitPoint, UnitPoint, UnitPoint> Method10(Configuration configuration, CloseShapeTool closeShape, UnitPoint firstUnitPoint, double rotationAngle, int rotation)
        {
            closeShape.UpdateMeasurementsAndLocation();
            UnitPoint centerOfGravityPoint = closeShape.CenterOfGravityPoint;
            UnitPoint item = UnitPoint.Empty;
            UnitPoint unitPoint = UnitPoint.Empty;
            UnitPoint otherUnitPoint = UnitPoint.Empty;
            UnitPoint thirdUnitPoint = UnitPoint.Empty;
            double num;
            if (rotationAngle != 0.0)
            {
                num = rotationAngle;
                item = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.FirstRotation - num);
                unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.SecondRotation - num);
                otherUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.ThirdRotation - num);
                thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, (double)configuration.FourthRotation - num);
            }
            else
            {
                switch (rotation)
                {
                    case 0:
                    case 1:
                        _ = configuration.FirstRotation;
                        item = firstUnitPoint;
                        unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.SecondRotation - configuration.FirstRotation);
                        otherUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.ThirdRotation - configuration.FirstRotation);
                        thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FourthRotation - configuration.FirstRotation);
                        break;
                    case 2:
                        _ = configuration.SecondRotation;
                        item = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FirstRotation - configuration.SecondRotation);
                        unitPoint = firstUnitPoint;
                        otherUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.ThirdRotation - configuration.SecondRotation);
                        thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FourthRotation - configuration.SecondRotation);
                        break;
                    case 3:
                        _ = configuration.ThirdRotation;
                        item = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FirstRotation - configuration.ThirdRotation);
                        unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.SecondRotation - configuration.ThirdRotation);
                        otherUnitPoint = firstUnitPoint;
                        thirdUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FourthRotation - configuration.ThirdRotation);
                        break;
                    case 4:
                        _ = configuration.FourthRotation;
                        item = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.FirstRotation - configuration.FourthRotation);
                        unitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.SecondRotation - configuration.FourthRotation);
                        otherUnitPoint = PointHelper.GetRotatedPoint(firstUnitPoint, centerOfGravityPoint, configuration.ThirdRotation - configuration.FourthRotation);
                        thirdUnitPoint = firstUnitPoint;
                        break;
                    default:
                        break;
                }
            }
            return Tuple.Create(item, unitPoint, otherUnitPoint, thirdUnitPoint);
        }

    }
}
