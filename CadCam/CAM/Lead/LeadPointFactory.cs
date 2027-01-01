using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Remnants;
using SteelsFab.CadCam.CAM.Toolpaths;
using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;
using System;
using System.Collections.Generic;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LeadPointFactory
    {
        /// <summary>Null when no lead fits. A shape given to report is marked as one the C axis cannot cut.</summary>
        private static LeadPoint? NullIfFailed(Func<LeadPoint?> create, LeadPointInput? reportedInput = null)
        {
            try
            {
                return create();
            }
            catch (LeadPointFailedException)
            {
                if (reportedInput != null)
                {
                    ReportInvalidCAxisShape(reportedInput);
                }
                return null;
            }
        }

        private static void ReportInvalidCAxisShape(LeadPointInput input)
        {
            if (!CAxisHelper.GetCAxisStatus())
            {
                CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                CAxisHelper.SetInvalidShape(input.RequireTargetCamShape());
            }
        }

        private static LeadPoint WithLeadObject(LeadPoint leadPoint)
        {
            leadPoint.SetLeadObject();
            return leadPoint;
        }

        internal static LeadPoint? CreateMarkingShapeLead(NewLeadPointInput otherNewLeadPointInput)
        {
            return NullIfFailed(() => CreateDirectly(newLeadPointInput => WithLeadObject(new MarkingShapeLeadPoint(newLeadPointInput)), otherNewLeadPointInput));
        }

        internal static LeadPoint? RecreateMarkingShapeLead(UpdateLeadPointInput updateLeadPointInput)
        {
            return NullIfFailed(() => CreateDirectly(otherUpdateLeadPointInput => WithLeadObject(new MarkingShapeLeadPoint(otherUpdateLeadPointInput)), updateLeadPointInput));
        }

        internal static LeadPoint? ReverseMarkingShapeLead(UpdateLeadPointInput otherNewLeadPointInput, bool isInner)
        {
            return NullIfFailed(() => CreateDirectly(updateLeadPointInput => WithLeadObject(new MarkingShapeLeadPoint(updateLeadPointInput, isInner)), otherNewLeadPointInput));
        }

        internal static LeadPoint? CreateOpenShapeLead(NewLeadPointInput otherNewLeadPointInput)
        {
            return NullIfFailed(() => CreateDirectly(newLeadPointInput => WithLeadObject(new OpenShapeLeadPoint(newLeadPointInput)), otherNewLeadPointInput));
        }

        internal static LeadPoint? RecreateOpenShapeLead(UpdateLeadPointInput updateLeadPointInput)
        {
            return NullIfFailed(() => CreateDirectly(otherUpdateLeadPointInput => WithLeadObject(new OpenShapeLeadPoint(otherUpdateLeadPointInput)), updateLeadPointInput));
        }

        internal static LeadPoint? ReverseOpenShapeLead(UpdateLeadPointInput otherNewLeadPointInput, bool isInner)
        {
            return NullIfFailed(() => CreateDirectly(updateLeadPointInput => WithLeadObject(new OpenShapeLeadPoint(updateLeadPointInput, isInner)), otherNewLeadPointInput));
        }

        internal static LeadPoint? CreateInnerCloseShapeLead(NewLeadPointInput newLeadPointManuallyInput)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(newLeadPointInput => WithLeadObject(new InnerCloseShapeLeadPoint(newLeadPointInput)), newLeadPointManuallyInput), newLeadPointManuallyInput);
        }

        internal static LeadPoint? CreateInnerCloseShapeLeadAt(NewLeadPointInput newLeadPointManuallyInput, int index, UnitPoint unitPoint)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(newLeadPointInput => WithLeadObject(new InnerCloseShapeLeadPoint(newLeadPointInput, index, unitPoint)), newLeadPointManuallyInput), newLeadPointManuallyInput);
        }

        internal static LeadPoint? RecreateInnerCloseShapeLead(UpdateLeadPointInput otherUpdateLeadPointInput)
        {
            return NullIfFailed(() => RecreateRequiringValidLead(updateLeadPointInput => WithLeadObject(new InnerCloseShapeLeadPoint(updateLeadPointInput)), otherUpdateLeadPointInput), otherUpdateLeadPointInput);
        }

        internal static LeadPoint? RecreateInnerCloseShapeLeadAt(UpdateLeadPointInput updateLeadPointInput, int index, UnitPoint unitPoint)
        {
            return NullIfFailed(() => RecreateRequiringValidLead(otherUpdateLeadPointInput => WithLeadObject(new InnerCloseShapeLeadPoint(otherUpdateLeadPointInput, index, unitPoint)), updateLeadPointInput), updateLeadPointInput);
        }

        internal static LeadPoint? CreateOuterCloseShapeLead(NewLeadPointInput newLeadPointInput)
        {
            try
            {
                return CreateWithIntersectionWarning(otherNewLeadPointInput => WithLeadObject(new OuterCloseShapeLeadPoint(otherNewLeadPointInput)), newLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (newLeadPointInput.CanUseAlternativeLeadSettings)
                {
                    LeadPoint? leadPoint = null;
                    try
                    {
                        leadPoint = CreateWithIntersectionWarning(secondNewLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = false;
                            newLeadPointInput.TryLeadAt = CommonEnums.TryLeadAt.IntersectionPoint;
                            return WithLeadObject(new OuterCloseShapeLeadPoint(secondNewLeadPointInput));
                        }, newLeadPointInput);
                        if (leadPoint != null)
                        {
                            return leadPoint;
                        }
                    }
                    catch (LeadPointFailedException)
                    {
                        try
                        {
                            leadPoint = CreateWithIntersectionWarning(thirdNewLeadPointInput =>
                            {
                                if (newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings)
                                {
                                    newLeadPointInput.CanUseAlternativeLeadSettings = true;
                                }
                                newLeadPointInput.TryLeadAt = CommonEnums.TryLeadAt.MidPoint;
                                return WithLeadObject(new OuterCloseShapeLeadPoint(thirdNewLeadPointInput));
                            }, newLeadPointInput);
                            if (leadPoint != null)
                            {
                                return leadPoint;
                            }
                        }
                        catch (LeadPointFailedException)
                        {
                        }
                        catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
                        {
                        }
                    }
                }
                ReportInvalidCAxisShape(newLeadPointInput);
                return null;
            }
        }

        internal static LeadPoint? CreateOuterCloseShapeLeadAt(NewLeadPointInput newLeadPointManuallyInput, int shapeIndexAtPoint, UnitPoint unitPoint)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput => WithLeadObject(new OuterCloseShapeLeadPoint(newLeadPointInput, shapeIndexAtPoint, unitPoint)), newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                if (newLeadPointManuallyInput.CanUseAlternativeLeadSettings)
                {
                    LeadPoint? leadPoint = CreateWithIntersectionWarning(otherNewLeadPointInput =>
                    {
                        newLeadPointManuallyInput.CanUseAlternativeLeadSettings = false;
                        return WithLeadObject(new OuterCloseShapeLeadPoint(otherNewLeadPointInput, shapeIndexAtPoint, unitPoint));
                    }, newLeadPointManuallyInput);
                    return leadPoint ?? CreateWithIntersectionWarning(secondNewLeadPointInput =>
                    {
                        if (newLeadPointManuallyInput.Configuration.UseManualLeadInLeadOutSettings)
                        {
                            newLeadPointManuallyInput.CanUseAlternativeLeadSettings = true;
                        }
                        return WithLeadObject(new OuterCloseShapeLeadPoint(secondNewLeadPointInput, shapeIndexAtPoint, unitPoint));
                    }, newLeadPointManuallyInput);
                }
                ReportInvalidCAxisShape(newLeadPointManuallyInput);
                return null;
            }
        }

        internal static LeadPoint? RecreateOuterCloseShapeLeadAt(UpdateLeadPointInput updateLeadPointInput, int shapeIndexAtPoint, UnitPoint unitPoint, double hitWidth = 0.0)
        {
            return NullIfFailed(() => RecreateRequiringValidLead(otherUpdateLeadPointInput => WithLeadObject(new OuterCloseShapeLeadPoint(otherUpdateLeadPointInput, shapeIndexAtPoint, unitPoint, hitWidth)), updateLeadPointInput), updateLeadPointInput);
        }

        internal static LeadPoint? CreateManualCloseShapeLead(NewLeadPointManuallyInput newLeadPointManuallyInput, double hitWidth, bool isInner)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(otherNewLeadPointManuallyInput =>
            {
                LeadPoint leadPoint = (!isInner) ? new OuterCloseShapeLeadPoint(otherNewLeadPointManuallyInput, hitWidth) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(otherNewLeadPointManuallyInput, hitWidth));
                leadPoint.SetLeadObject();
                return leadPoint;
            }, newLeadPointManuallyInput), newLeadPointManuallyInput);
        }

        internal static LeadPoint? RecreateCloseShapeLeadAtAngle(UpdateLeadPointInput otherUpdateLeadPointInput, double hitWidth, bool isInnerContour)
        {
            return NullIfFailed(() => RecreateWithIntersectionWarning(updateLeadPointInput =>
            {
                LeadPoint leadPoint = (!isInnerContour) ? new OuterCloseShapeLeadPoint(updateLeadPointInput, hitWidth) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(updateLeadPointInput, hitWidth));
                return updateLeadPointInput.IsValid == false ? null : WithLeadObject(leadPoint);
            }, otherUpdateLeadPointInput), otherUpdateLeadPointInput);
        }

        internal static LeadPoint? ReverseCloseShapeLead(UpdateLeadPointInput otherUpdateLeadPointInput, double hitWidth, bool isInner)
        {
            return NullIfFailed(() => RecreateWithIntersectionWarning(updateLeadPointInput =>
            {
                LeadPoint leadPoint = (!isInner) ? new OuterCloseShapeLeadPoint(updateLeadPointInput, hitWidth, true) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(updateLeadPointInput, isInner: true));
                return updateLeadPointInput.IsValid == false ? null : WithLeadObject(leadPoint);
            }, otherUpdateLeadPointInput), otherUpdateLeadPointInput);
        }

        internal static LeadPoint? CreateAutoCommonCutLead(NewLeadPointInput newLeadPointInput)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(otherNewLeadPointInput => WithLeadObject(new AutoCommonCutLeadPoint(otherNewLeadPointInput)), newLeadPointInput));
        }

        internal static LeadPoint? CreateManualCommonCutLead(NewLeadPointInput newLeadPointManuallyInput)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(newLeadPointInput => new ManualCommonCutLeadPoint(newLeadPointInput), newLeadPointManuallyInput));
        }

        internal static LeadPoint? RecreateManualCommonCutLead(UpdateLeadPointInput updateLeadPointInput, bool isInner = false)
        {
            return NullIfFailed(() => RecreateWithIntersectionWarning(otherUpdateLeadPointInput => new ManualCommonCutLeadPoint(otherUpdateLeadPointInput, isInner), updateLeadPointInput));
        }

        internal static LeadPoint? CreateGroupedCommonCutLead(NewLeadPointInput otherNewLeadPointInput, IDrawObject drawObject)
        {
            return NullIfFailed(() => CreateDirectly(newLeadPointInput => new GroupedCommonCutLeadPoint(newLeadPointInput, drawObject), otherNewLeadPointInput));
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutLead(bool isSliceCut, NewLeadPointInput otherNewLeadPointInput, AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject, List<IDrawObject>? drawObjects = null)
        {
            try
            {
                return CreateDirectly(secondNewLeadPointInput => new AutoOrderedCommonCutLeadPoint(isSliceCut, secondNewLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, drawObjects), otherNewLeadPointInput);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (otherNewLeadPointInput.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        otherNewLeadPointInput.CanUseAlternativeLeadSettings = true;
                        return CreateDirectly(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, drawObjects);
                        }, otherNewLeadPointInput);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception)
                {
                    throw new LeadPointFailedException(exception);
                }
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutChildLead(bool isSliceCut, NewLeadPointInput otherNewLeadPointInput, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject)
        {
            try
            {
                return CreateDirectly(secondNewLeadPointInput => new AutoOrderedCommonCutLeadPoint(isSliceCut, secondNewLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject), otherNewLeadPointInput);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (otherNewLeadPointInput.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        otherNewLeadPointInput.CanUseAlternativeLeadSettings = true;
                        return CreateDirectly(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject);
                        }, otherNewLeadPointInput);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception)
                {
                    throw new LeadPointFailedException(exception);
                }
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutLeadFrom(NewLeadPointInput otherNewLeadPointInput, LeadPoint leadPoint, bool isSliceCut, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject, List<IDrawObject>? drawObjects = null)
        {
            try
            {
                return CreateDirectly(secondNewLeadPointInput => new AutoOrderedCommonCutLeadPoint(secondNewLeadPointInput, leadPoint, isSliceCut, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, drawObjects), otherNewLeadPointInput);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (otherNewLeadPointInput.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        otherNewLeadPointInput.CanUseAlternativeLeadSettings = true;
                        return CreateDirectly(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject);
                        }, otherNewLeadPointInput);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception)
                {
                    throw new LeadPointFailedException(exception);
                }
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutLeadOnCanvas(CamCanvas camCanvas, NewLeadPointInput otherNewLeadPointInput, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject? drawObject, UnitPoint unitPoint, List<IDrawObject>? drawObjects = null)
        {
            try
            {
                return CreateDirectly(secondNewLeadPointInput => new AutoOrderedCommonCutLeadPoint(camCanvas, secondNewLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, unitPoint, drawObjects), otherNewLeadPointInput);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (otherNewLeadPointInput.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        otherNewLeadPointInput.CanUseAlternativeLeadSettings = true;
                        return CreateDirectly(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(camCanvas, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, unitPoint, drawObjects);
                        }, otherNewLeadPointInput);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception)
                {
                    throw new LeadPointFailedException(exception);
                }
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutCloseShapeLead(NewLeadPointInput otherNewLeadPointInput)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    return WithLeadObject(new AutoOrderedCommonCutCloseShapeLeadPoint(newLeadPointInput, isInner));
                }, otherNewLeadPointInput);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (otherNewLeadPointInput.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        otherNewLeadPointInput.CanUseAlternativeLeadSettings = true;
                        return CreateWithIntersectionWarning(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            bool innerFlag = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                            return WithLeadObject(new AutoOrderedCommonCutCloseShapeLeadPoint(newLeadPointInput, innerFlag));
                        }, otherNewLeadPointInput);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception)
                {
                    throw new LeadPointFailedException(exception);
                }
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutCloseShapeLeadAt(NewLeadPointInput otherNewLeadPointInput, UnitPoint unitPoint)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    return WithLeadObject(new AutoOrderedCommonCutCloseShapeLeadPoint(newLeadPointInput, isInner, unitPoint));
                }, otherNewLeadPointInput);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (otherNewLeadPointInput.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        otherNewLeadPointInput.CanUseAlternativeLeadSettings = true;
                        return CreateWithIntersectionWarning(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            bool innerFlag = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                            return WithLeadObject(new AutoOrderedCommonCutCloseShapeLeadPoint(newLeadPointInput, innerFlag, unitPoint));
                        }, otherNewLeadPointInput);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception)
                {
                    throw new LeadPointFailedException(exception);
                }
            }
        }

        internal static LeadPoint? CreateBevelCloseShapeLead(NewLeadPointInput otherNewLeadPointInput)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(newLeadPointInput =>
            {
                bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                return WithLeadObject(new BevelCloseShapeLeadPoint(newLeadPointInput, isInner));
            }, otherNewLeadPointInput), otherNewLeadPointInput);
        }

        internal static LeadPoint? RecreateBevelCloseShapeLead(UpdateLeadPointInput otherUpdateLeadPointInput, double num)
        {
            return NullIfFailed(() => RecreateRequiringValidLead(updateLeadPointInput => WithLeadObject(new BevelCloseShapeLeadPoint(updateLeadPointInput, num)), otherUpdateLeadPointInput), otherUpdateLeadPointInput);
        }

        internal static LeadPoint? CreateBevelLead(NewLeadPointInput otherNewLeadPointInput, IDrawObject drawObject)
        {
            return NullIfFailed(() => CreateDirectly(newLeadPointInput => new BevelLeadPoint(newLeadPointInput, drawObject), otherNewLeadPointInput));
        }

        internal static LeadPoint? RecreateBevelLead(UpdateLeadPointInput otherUpdateLeadPointInput, IDrawObject drawObject, bool isInner)
        {
            return NullIfFailed(() => RecreateRequiringValidLead(updateLeadPointInput => new BevelLeadPoint(updateLeadPointInput, drawObject, isInner), otherUpdateLeadPointInput));
        }

        internal static LeadPoint? ReverseBevelLead(UpdateLeadPointInput otherUpdateLeadPointInput, IDrawObject drawObject, bool onEdgesOnly, bool edgesOnly)
        {
            return NullIfFailed(() => RecreateRequiringValidLead(updateLeadPointInput => (!onEdgesOnly) ? new BevelLeadPoint(updateLeadPointInput, drawObject, edgesOnly, !((CloseShapeTool)drawObject).IsOuterShape) : new BevelLeadPoint(updateLeadPointInput, drawObject, onEdgesOnly, edgesOnly, !((CloseShapeTool)drawObject).IsOuterShape), otherUpdateLeadPointInput), otherUpdateLeadPointInput);
        }

        internal static LeadPoint? CreateLastCutCloseShapeLead(NewLeadPointInput otherNewLeadPointInput)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(newLeadPointInput =>
            {
                bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                return WithLeadObject(new LastCutCloseShapeLeadPoint(newLeadPointInput, isInner));
            }, otherNewLeadPointInput), otherNewLeadPointInput);
        }

        internal static LeadPoint? CreateLastCutEdgeLead(NewLeadPointInput otherNewLeadPointInput, IDrawObject drawObject, bool isNonTransitBevelEdgesCase = false)
        {
            return NullIfFailed(() => CreateDirectly(newLeadPointInput => new LastCutEdgeLeadPoint(newLeadPointInput, drawObject, isNonTransitBevelEdgesCase), otherNewLeadPointInput));
        }

        internal static LeadPoint? CreateLastCutEdgeLeadFrom(NewLeadPointInput newLeadPointInput, IDrawObject drawObject, LeadPoint leadPoint, bool isNonTransitBevelEdgesCase = false)
        {
            return NullIfFailed(() => CreateDirectly(otherNewLeadPointInput => new LastCutEdgeLeadPoint(otherNewLeadPointInput, drawObject, leadPoint, isNonTransitBevelEdgesCase), newLeadPointInput), newLeadPointInput);
        }

        internal static LeadPoint? CreateCutEdgeNotCutEdgeCloseShapeLead(NewLeadPointInput newLeadPointManuallyInput)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(newLeadPointInput =>
            {
                bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                return WithLeadObject(new CutEdgeNotCutEdgeCloseShapeLeadPoint(newLeadPointInput, isInner));
            }, newLeadPointManuallyInput), newLeadPointManuallyInput);
        }

        internal static LeadPoint? CreateCutEdgeNotCutEdgeLead(NewLeadPointInput otherNewLeadPointInput, bool hasMicroJoint, bool microJoint)
        {
            return NullIfFailed(() => CreateDirectly(newLeadPointInput => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput, hasMicroJoint, microJoint), otherNewLeadPointInput));
        }

        internal static LeadPoint? CreateCutEdgeNotCutEdgeLeadFrom(NewLeadPointInput otherNewLeadPointInput, LeadPoint leadPoint, bool hasMicroJoint, bool hasCommonCut)
        {
            return NullIfFailed(() => CreateDirectly(newLeadPointInput => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput, leadPoint, hasMicroJoint, hasCommonCut), otherNewLeadPointInput));
        }

        internal static LeadPoint? CreateRemnantLead(NewLeadPointInput otherNewLeadPointInput)
        {
            return NullIfFailed(() => CreateDirectly(newLeadPointInput =>
            {
                RemnantTool remnantTool = newLeadPointInput.TargetShape as RemnantTool ?? throw new LeadPointFailedException();
                return new RemnantLeadPoint(remnantTool);
            }, otherNewLeadPointInput));
        }

        internal static LeadPoint? RecreateRemnantLead(UpdateLeadPointInput otherUpdateLeadPointInput)
        {
            return NullIfFailed(() => CreateDirectly(updateLeadPointInput =>
            {
                RemnantTool remnantTool = updateLeadPointInput.TargetShape as RemnantTool ?? throw new LeadPointFailedException();
                return new RemnantLeadPoint(remnantTool, updateLeadPointInput);
            }, otherUpdateLeadPointInput));
        }

        internal static LeadPoint? CreateMicroJointCloseShapeLead(NewLeadPointInput otherNewLeadPointInput)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(newLeadPointInput =>
            {
                bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                return WithLeadObject(new MicroJointCloseShapeLeadPoint(newLeadPointInput, isInner));
            }, otherNewLeadPointInput), otherNewLeadPointInput);
        }

        internal static LeadPoint? CreateManualMicroJointCloseShapeLead(NewLeadPointManuallyInput newLeadPointManuallyInput, double hitWidth, bool isInner)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(otherNewLeadPointManuallyInput =>
            {
                LeadPoint leadPoint = new MicroJointCloseShapeLeadPoint(otherNewLeadPointManuallyInput, isInner, hitWidth);
                leadPoint.SetLeadObject();
                return leadPoint;
            }, newLeadPointManuallyInput), newLeadPointManuallyInput);
        }

        internal static LeadPoint? CreateMicroJointLead(NewLeadPointInput newLeadPointManuallyInput, CloseShapeTool closeShape, bool isInner = false)
        {
            return NullIfFailed(() => CreateWithIntersectionWarning(newLeadPointInput =>
            {
                bool innerContour = !closeShape.IsOuterShape;
                return WithLeadObject(new MicroJointLeadPoint(newLeadPointInput, innerContour, closeShape, isInner));
            }, newLeadPointManuallyInput));
        }

        internal static LeadPoint? RecreateMicroJointLead(UpdateLeadPointInput updateLeadPointInput, CloseShapeTool closeShape, bool isInner = false)
        {
            return NullIfFailed(() => RecreateRequiringValidLead(otherUpdateLeadPointInput =>
            {
                bool innerContour = !closeShape.IsOuterShape;
                return WithLeadObject(new MicroJointLeadPoint(otherUpdateLeadPointInput, innerContour, closeShape, isInner));
            }, updateLeadPointInput));
        }

        private static LeadPoint? CreateDirectly<T>(Func<T, LeadPoint> callback, T otherNewLeadPointInput) where T : LeadPointInput
        {
            otherNewLeadPointInput.IsValid = null;
            if (!otherNewLeadPointInput.Validity.IsAllowedToContinue)
            {
                return null;
            }
            if (otherNewLeadPointInput is NewLeadPointInput newLeadPointInput)
            {
                newLeadPointInput.CanUseAlternativeLeadSettings = false;
            }
            return callback(otherNewLeadPointInput);
        }

        private static LeadPoint? RecreateWithIntersectionWarning<T>(Func<T, LeadPoint?> callback, T t) where T : LeadPointInput
        {
            t.IsValid = null;
            if (!t.Validity.IsAllowedToContinue)
            {
                return null;
            }
            if (t is NewLeadPointInput newLeadPointInput)
            {
                newLeadPointInput.CanUseAlternativeLeadSettings = false;
            }
            LeadPoint? result;
            try
            {
                result = callback(t);
            }
            catch (LeadPointFailedException)
            {
                throw;
            }
            catch (Exception exception)
            {
                throw new LeadPointFailedException(exception);
            }
            bool? isValid = t.IsValid;
            if (isValid.HasValue && isValid != true && t.IsAllowedToValidate)
            {
                if ((t.WarnIntersectionAction
                    ?? throw new InvalidOperationException("The lead input has no intersection warning."))())
                {
                    t.IsAllowedToValidate = false;
                    return result;
                }
                t.Validity.IsAllowedToContinue = false;
                return null;
            }
            return result;
        }

        private static LeadPoint? CreateWithIntersectionWarning<T>(Func<T, LeadPoint?> callback, T newLeadPointManuallyInput) where T : NewLeadPointInput
        {
            newLeadPointManuallyInput.IsValid = null;
            if (!newLeadPointManuallyInput.Validity.IsAllowedToContinue)
            {
                return null;
            }
            LeadPoint? leadPoint;
            try
            {
                newLeadPointManuallyInput.CanUseAlternativeLeadSettings = false;
                newLeadPointManuallyInput.Validity.IsCheckIntersectionWithOtherShapes = true;
                leadPoint = callback(newLeadPointManuallyInput);
                if (((!newLeadPointManuallyInput.IsValid) ?? false) || !newLeadPointManuallyInput.IsValid.HasValue)
                {
                    throw new LeadPointFailedException();
                }
            }
            catch (Exception)
            {
                try
                {
                    if (!newLeadPointManuallyInput.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        throw;
                    }
                    newLeadPointManuallyInput.CanUseAlternativeLeadSettings = true;
                    leadPoint = callback(newLeadPointManuallyInput);
                }
                catch (LeadPointFailedException)
                {
                    if (newLeadPointManuallyInput.AllBevelObjectsAreOccupiedForTransit)
                    {
                        newLeadPointManuallyInput.AllBevelObjectsAreOccupiedForTransit = false;
                        throw;
                    }

                    throw;
                }
                catch (Exception exception)
                {
                    throw new LeadPointFailedException(exception);
                }
            }
            if ((((!newLeadPointManuallyInput.IsValid) ?? false) || !newLeadPointManuallyInput.IsValid.HasValue) && newLeadPointManuallyInput.IsAllowedToValidate)
            {
                if ((newLeadPointManuallyInput.WarnIntersectionAction
                    ?? throw new InvalidOperationException("The lead input has no intersection warning."))())
                {
                    newLeadPointManuallyInput.IsAllowedToValidate = false;
                    return leadPoint;
                }
                newLeadPointManuallyInput.Validity.IsAllowedToContinue = false;
                return null;
            }
            return leadPoint;
        }

        private static LeadPoint? RecreateRequiringValidLead<T>(Func<T, LeadPoint?> callback, T otherUpdateLeadPointInput) where T : LeadPointInput
        {
            otherUpdateLeadPointInput.IsValid = null;
            if (!otherUpdateLeadPointInput.Validity.IsAllowedToContinue)
            {
                return null;
            }
            LeadPoint? result;
            try
            {
                otherUpdateLeadPointInput.Validity.IsCheckIntersectionWithOtherShapes = true;
                result = callback(otherUpdateLeadPointInput);
                if (((!otherUpdateLeadPointInput.IsValid) ?? false) || !otherUpdateLeadPointInput.IsValid.HasValue)
                {
                    throw new LeadPointFailedException();
                }
            }
            catch (Exception exception)
            {
                throw new LeadPointFailedException(exception);
            }
            if ((((!otherUpdateLeadPointInput.IsValid) ?? false) || !otherUpdateLeadPointInput.IsValid.HasValue) && otherUpdateLeadPointInput.IsAllowedToValidate)
            {
                if ((otherUpdateLeadPointInput.WarnIntersectionAction
                    ?? throw new InvalidOperationException("The lead input has no intersection warning."))())
                {
                    otherUpdateLeadPointInput.IsAllowedToValidate = false;
                    return result;
                }
                otherUpdateLeadPointInput.Validity.IsAllowedToContinue = false;
                return null;
            }
            return result;
        }

    }
}
