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
        internal static LeadPoint? CreateMarkingShapeLead(NewLeadPointInput otherNewLeadPointInput)
        {
            try
            {
                return CreateDirectly(newLeadPointInput =>
                {
                    MarkingShapeLeadPoint markingShapeLeadPoint = new(newLeadPointInput);
                    markingShapeLeadPoint.SetLeadObject();
                    return markingShapeLeadPoint;
                }, otherNewLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateMarkingShapeLead(UpdateLeadPointInput updateLeadPointInput)
        {
            try
            {
                return CreateDirectly(updateLeadPointInput2 =>
                {
                    MarkingShapeLeadPoint markingShapeLeadPoint = new(updateLeadPointInput2);
                    markingShapeLeadPoint.SetLeadObject();
                    return markingShapeLeadPoint;
                }, updateLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? ReverseMarkingShapeLead(UpdateLeadPointInput otherNewLeadPointInput, bool isInner)
        {
            try
            {
                return CreateDirectly(updateLeadPointInput =>
                {
                    MarkingShapeLeadPoint markingShapeLeadPoint = new(updateLeadPointInput, isInner);
                    markingShapeLeadPoint.SetLeadObject();
                    return markingShapeLeadPoint;
                }, otherNewLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateOpenShapeLead(NewLeadPointInput otherNewLeadPointInput)
        {
            try
            {
                return CreateDirectly(newLeadPointInput =>
                {
                    OpenShapeLeadPoint openShapeLeadPoint = new(newLeadPointInput);
                    openShapeLeadPoint.SetLeadObject();
                    return openShapeLeadPoint;
                }, otherNewLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateOpenShapeLead(UpdateLeadPointInput updateLeadPointInput)
        {
            try
            {
                return CreateDirectly(updateLeadPointInput2 =>
                {
                    OpenShapeLeadPoint openShapeLeadPoint = new(updateLeadPointInput2);
                    openShapeLeadPoint.SetLeadObject();
                    return openShapeLeadPoint;
                }, updateLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? ReverseOpenShapeLead(UpdateLeadPointInput otherNewLeadPointInput, bool isInner)
        {
            try
            {
                return CreateDirectly(updateLeadPointInput =>
                {
                    OpenShapeLeadPoint openShapeLeadPoint = new(updateLeadPointInput, isInner);
                    openShapeLeadPoint.SetLeadObject();
                    return openShapeLeadPoint;
                }, otherNewLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateInnerCloseShapeLead(NewLeadPointInput newLeadPointManuallyInput)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new(newLeadPointInput);
                    innerCloseShapeLeadPoint.SetLeadObject();
                    return innerCloseShapeLeadPoint;
                }, newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointManuallyInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateInnerCloseShapeLeadAt(NewLeadPointInput newLeadPointManuallyInput, int index, UnitPoint unitPoint)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new(newLeadPointInput, index, unitPoint);
                    innerCloseShapeLeadPoint.SetLeadObject();
                    return innerCloseShapeLeadPoint;
                }, newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointManuallyInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? RecreateInnerCloseShapeLead(UpdateLeadPointInput otherUpdateLeadPointInput)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput =>
                {
                    InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new(updateLeadPointInput);
                    innerCloseShapeLeadPoint.SetLeadObject();
                    return innerCloseShapeLeadPoint;
                }, otherUpdateLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(otherUpdateLeadPointInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? RecreateInnerCloseShapeLeadAt(UpdateLeadPointInput updateLeadPointInput, int index, UnitPoint unitPoint)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput2 =>
                {
                    InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new(updateLeadPointInput2, index, unitPoint);
                    innerCloseShapeLeadPoint.SetLeadObject();
                    return innerCloseShapeLeadPoint;
                }, updateLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateOuterCloseShapeLead(NewLeadPointInput newLeadPointInput)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput2 =>
                {
                    OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput2);
                    outerCloseShapeLeadPoint.SetLeadObject();
                    return outerCloseShapeLeadPoint;
                }, newLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (newLeadPointInput.CanUseAlternativeLeadSettings)
                {
                    LeadPoint? leadPoint = null;
                    try
                    {
                        leadPoint = CreateWithIntersectionWarning(newLeadPointInput3 =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = false;
                            newLeadPointInput.TryLeadAt = CommonEnums.TryLeadAt.IntersectionPoint;
                            OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput3);
                            outerCloseShapeLeadPoint.SetLeadObject();
                            return outerCloseShapeLeadPoint;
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
                            leadPoint = CreateWithIntersectionWarning(newLeadPointInput4 =>
                            {
                                if (newLeadPointInput.Configuration.UseManualLeadInLeadOutSettings)
                                {
                                    newLeadPointInput.CanUseAlternativeLeadSettings = true;
                                }
                                newLeadPointInput.TryLeadAt = CommonEnums.TryLeadAt.MidPoint;
                                OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput4);
                                outerCloseShapeLeadPoint.SetLeadObject();
                                return outerCloseShapeLeadPoint;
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
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateOuterCloseShapeLeadAt(NewLeadPointInput newLeadPointManuallyInput, int shapeIndexAtPoint, UnitPoint unitPoint)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput, shapeIndexAtPoint, unitPoint);
                    outerCloseShapeLeadPoint.SetLeadObject();
                    return outerCloseShapeLeadPoint;
                }, newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                if (newLeadPointManuallyInput.CanUseAlternativeLeadSettings)
                {
                    LeadPoint? leadPoint = CreateWithIntersectionWarning(newLeadPointInput2 =>
                    {
                        newLeadPointManuallyInput.CanUseAlternativeLeadSettings = false;
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput2, shapeIndexAtPoint, unitPoint);
                        outerCloseShapeLeadPoint.SetLeadObject();
                        return outerCloseShapeLeadPoint;
                    }, newLeadPointManuallyInput);
                    return leadPoint ?? CreateWithIntersectionWarning(newLeadPointInput3 =>
                    {
                        if (newLeadPointManuallyInput.Configuration.UseManualLeadInLeadOutSettings)
                        {
                            newLeadPointManuallyInput.CanUseAlternativeLeadSettings = true;
                        }
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput3, shapeIndexAtPoint, unitPoint);
                        outerCloseShapeLeadPoint.SetLeadObject();
                        return outerCloseShapeLeadPoint;
                    }, newLeadPointManuallyInput);
                }
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointManuallyInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? RecreateOuterCloseShapeLeadAt(UpdateLeadPointInput updateLeadPointInput, int shapeIndexAtPoint, UnitPoint unitPoint, double hitWidth = 0.0)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput2 =>
                {
                    OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(updateLeadPointInput2, shapeIndexAtPoint, unitPoint, hitWidth);
                    outerCloseShapeLeadPoint.SetLeadObject();
                    return outerCloseShapeLeadPoint;
                }, updateLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateManualCloseShapeLead(NewLeadPointManuallyInput newLeadPointManuallyInput, double hitWidth, bool isInner)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointManuallyInput2 =>
                {
                    LeadPoint leadPoint = (!isInner) ? new OuterCloseShapeLeadPoint(newLeadPointManuallyInput2, hitWidth) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(newLeadPointManuallyInput2, hitWidth));
                    leadPoint.SetLeadObject();
                    return leadPoint;
                }, newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointManuallyInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? RecreateCloseShapeLeadAtAngle(UpdateLeadPointInput updateLeadPointInput2, double hitWidth, bool isInnerContour)
        {
            try
            {
                return RecreateWithIntersectionWarning(updateLeadPointInput =>
                {
                    LeadPoint? leadPoint = (!isInnerContour) ? new OuterCloseShapeLeadPoint(updateLeadPointInput, hitWidth) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(updateLeadPointInput, hitWidth));
                    if (leadPoint != null && !((!updateLeadPointInput.IsValid) ?? false))
                    {
                        leadPoint.SetLeadObject();
                    }
                    else
                    {
                        leadPoint = null;
                    }
                    return leadPoint;
                }, updateLeadPointInput2);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput2.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? ReverseCloseShapeLead(UpdateLeadPointInput updateLeadPointInput2, double hitWidth, bool isInner)
        {
            try
            {
                return RecreateWithIntersectionWarning(updateLeadPointInput =>
                {
                    LeadPoint? leadPoint = (!isInner) ? new OuterCloseShapeLeadPoint(updateLeadPointInput, hitWidth, true) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(updateLeadPointInput, isInner: true));
                    if (leadPoint != null && !((!updateLeadPointInput.IsValid) ?? false))
                    {
                        leadPoint.SetLeadObject();
                    }
                    else
                    {
                        leadPoint = null;
                    }
                    return leadPoint;
                }, updateLeadPointInput2);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput2.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateAutoCommonCutLead(NewLeadPointInput newLeadPointInput)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput2 =>
                {
                    AutoCommonCutLeadPoint autoCommonCutLeadPoint = new(newLeadPointInput2);
                    autoCommonCutLeadPoint.SetLeadObject();
                    return autoCommonCutLeadPoint;
                }, newLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateManualCommonCutLead(NewLeadPointInput newLeadPointManuallyInput)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput => new ManualCommonCutLeadPoint(newLeadPointInput), newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateManualCommonCutLead(UpdateLeadPointInput updateLeadPointInput, bool isInner = false)
        {
            try
            {
                return RecreateWithIntersectionWarning(updateLeadPointInput2 => new ManualCommonCutLeadPoint(updateLeadPointInput2, isInner), updateLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateGroupedCommonCutLead(NewLeadPointInput otherNewLeadPointInput, IDrawObject drawObject)
        {
            try
            {
                return CreateDirectly(newLeadPointInput => new GroupedCommonCutLeadPoint(newLeadPointInput, drawObject), otherNewLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutLead(bool isSliceCut, NewLeadPointInput otherNewLeadPointInput, AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject, List<IDrawObject>? drawObjects = null)
        {
            try
            {
                return CreateDirectly(newLeadPointInput2 => new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput2, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, drawObjects), otherNewLeadPointInput);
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
                return CreateDirectly(newLeadPointInput2 => new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput2, autoOrderedCommonCutCloseShapeLeadPoint, drawObject), otherNewLeadPointInput);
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

        internal static LeadPoint? CreateAutoOrderedCommonCutLeadFrom(NewLeadPointInput newLeadPointInput2, LeadPoint leadPoint, bool isSliceCut, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject, List<IDrawObject>? drawObjects = null)
        {
            try
            {
                return CreateDirectly(newLeadPointInput3 => new AutoOrderedCommonCutLeadPoint(newLeadPointInput3, leadPoint, isSliceCut, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, drawObjects), newLeadPointInput2);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput2.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput2.CanUseAlternativeLeadSettings = true;
                        return CreateDirectly(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject);
                        }, newLeadPointInput2);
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
                return CreateDirectly(newLeadPointInput2 => new AutoOrderedCommonCutLeadPoint(camCanvas, newLeadPointInput2, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, unitPoint, drawObjects), otherNewLeadPointInput);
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

        internal static LeadPoint? CreateAutoOrderedCommonCutCloseShapeLead(NewLeadPointInput newLeadPointInput2)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, isInner);
                    autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                    return autoOrderedCommonCutCloseShapeLeadPoint;
                }, newLeadPointInput2);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput2.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput2.CanUseAlternativeLeadSettings = true;
                        return CreateWithIntersectionWarning(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            bool innerFlag = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, innerFlag);
                            autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                            return autoOrderedCommonCutCloseShapeLeadPoint;
                        }, newLeadPointInput2);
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

        internal static LeadPoint? CreateAutoOrderedCommonCutCloseShapeLeadAt(NewLeadPointInput newLeadPointInput2, UnitPoint unitPoint)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, isInner, unitPoint);
                    autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                    return autoOrderedCommonCutCloseShapeLeadPoint;
                }, newLeadPointInput2);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput2.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput2.CanUseAlternativeLeadSettings = true;
                        return CreateWithIntersectionWarning(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            bool innerFlag = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, innerFlag, unitPoint);
                            autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                            return autoOrderedCommonCutCloseShapeLeadPoint;
                        }, newLeadPointInput2);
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

        internal static LeadPoint? CreateBevelCloseShapeLead(NewLeadPointInput newLeadPointInput2)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = new(newLeadPointInput, isInner);
                    bevelCloseShapeLeadPoint.SetLeadObject();
                    return bevelCloseShapeLeadPoint;
                }, newLeadPointInput2);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput2.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? RecreateBevelCloseShapeLead(UpdateLeadPointInput otherUpdateLeadPointInput, double num)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput =>
                {
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = new(updateLeadPointInput, num);
                    bevelCloseShapeLeadPoint.SetLeadObject();
                    return bevelCloseShapeLeadPoint;
                }, otherUpdateLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(otherUpdateLeadPointInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateBevelLead(NewLeadPointInput otherNewLeadPointInput, IDrawObject drawObject)
        {
            try
            {
                return CreateDirectly(newLeadPointInput => new BevelLeadPoint(newLeadPointInput, drawObject), otherNewLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateBevelLead(UpdateLeadPointInput otherUpdateLeadPointInput, IDrawObject drawObject, bool isInner)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput => new BevelLeadPoint(updateLeadPointInput, drawObject, isInner), otherUpdateLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? ReverseBevelLead(UpdateLeadPointInput otherUpdateLeadPointInput, IDrawObject drawObject, bool onEdgesOnly, bool edgesOnly)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput => (!onEdgesOnly) ? new BevelLeadPoint(updateLeadPointInput, drawObject, edgesOnly, !((CloseShapeTool)drawObject).IsOuterShape) : new BevelLeadPoint(updateLeadPointInput, drawObject, onEdgesOnly, edgesOnly, !((CloseShapeTool)drawObject).IsOuterShape), otherUpdateLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(otherUpdateLeadPointInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateLastCutCloseShapeLead(NewLeadPointInput newLeadPointInput2)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = new(newLeadPointInput, isInner);
                    lastCutCloseShapeLeadPoint.SetLeadObject();
                    return lastCutCloseShapeLeadPoint;
                }, newLeadPointInput2);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput2.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateLastCutEdgeLead(NewLeadPointInput otherNewLeadPointInput, IDrawObject drawObject, bool isNonTransitBevelEdgesCase = false)
        {
            try
            {
                return CreateDirectly(newLeadPointInput => new LastCutEdgeLeadPoint(newLeadPointInput, drawObject, isNonTransitBevelEdgesCase), otherNewLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateLastCutEdgeLeadFrom(NewLeadPointInput newLeadPointInput, IDrawObject drawObject, LeadPoint leadPoint, bool isNonTransitBevelEdgesCase = false)
        {
            try
            {
                return CreateDirectly(newLeadPointInput2 => new LastCutEdgeLeadPoint(newLeadPointInput2, drawObject, leadPoint, isNonTransitBevelEdgesCase), newLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateCutEdgeNotCutEdgeCloseShapeLead(NewLeadPointInput newLeadPointManuallyInput)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = new(newLeadPointInput, isInner);
                    cutEdgeNotCutEdgeCloseShapeLeadPoint.SetLeadObject();
                    return cutEdgeNotCutEdgeCloseShapeLeadPoint;
                }, newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointManuallyInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateCutEdgeNotCutEdgeLead(NewLeadPointInput otherNewLeadPointInput, bool hasMicroJoint, bool microJoint)
        {
            try
            {
                return CreateDirectly(newLeadPointInput => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput, hasMicroJoint, microJoint), otherNewLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateCutEdgeNotCutEdgeLeadFrom(NewLeadPointInput otherNewLeadPointInput, LeadPoint leadPoint, bool hasMicroJoint, bool hasCommonCut)
        {
            try
            {
                return CreateDirectly(newLeadPointInput => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput, leadPoint, hasMicroJoint, hasCommonCut), otherNewLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateRemnantLead(NewLeadPointInput otherNewLeadPointInput)
        {
            try
            {
                return CreateDirectly(newLeadPointInput =>
                {
                    RemnantTool remnantTool = newLeadPointInput.TargetShape as RemnantTool ?? throw new LeadPointFailedException();
                    return new RemnantLeadPoint(remnantTool);
                }, otherNewLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateRemnantLead(UpdateLeadPointInput updateLeadPointInput2)
        {
            try
            {
                return CreateDirectly(updateLeadPointInput =>
                {
                    RemnantTool remnantTool = updateLeadPointInput.TargetShape as RemnantTool ?? throw new LeadPointFailedException();
                    return new RemnantLeadPoint(remnantTool, updateLeadPointInput);
                }, updateLeadPointInput2);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateMicroJointCloseShapeLead(NewLeadPointInput newLeadPointInput2)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool isInner = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = new(newLeadPointInput, isInner);
                    microJointCloseShapeLeadPoint.SetLeadObject();
                    return microJointCloseShapeLeadPoint;
                }, newLeadPointInput2);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput2.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateManualMicroJointCloseShapeLead(NewLeadPointManuallyInput newLeadPointManuallyInput, double hitWidth, bool isInner)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointManuallyInput2 =>
                {
                    LeadPoint leadPoint = new MicroJointCloseShapeLeadPoint(newLeadPointManuallyInput2, isInner, hitWidth);
                    leadPoint.SetLeadObject();
                    return leadPoint;
                }, newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointManuallyInput.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateMicroJointLead(NewLeadPointInput newLeadPointManuallyInput, CloseShapeTool closeShape, bool isInner = false)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool innerContour = !closeShape.IsOuterShape;
                    MicroJointLeadPoint microJointLeadPoint = new(newLeadPointInput, innerContour, closeShape, isInner);
                    microJointLeadPoint.SetLeadObject();
                    return microJointLeadPoint;
                }, newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateMicroJointLead(UpdateLeadPointInput updateLeadPointInput, CloseShapeTool closeShape, bool isInner = false)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput2 =>
                {
                    bool innerContour = !closeShape.IsOuterShape;
                    MicroJointLeadPoint microJointLeadPoint = new(updateLeadPointInput2, innerContour, closeShape, isInner);
                    microJointLeadPoint.SetLeadObject();
                    return microJointLeadPoint;
                }, updateLeadPointInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static LeadPoint? CreateDirectly<T>(Func<T, LeadPoint> callback2, T otherNewLeadPointInput) where T : LeadPointInput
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
            return callback2(otherNewLeadPointInput);
        }

        private static LeadPoint? RecreateWithIntersectionWarning<T>(Func<T, LeadPoint?> callback2, T t) where T : LeadPointInput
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
                result = callback2(t);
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

        private static LeadPoint? CreateWithIntersectionWarning<T>(Func<T, LeadPoint?> callback2, T newLeadPointManuallyInput) where T : NewLeadPointInput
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
                leadPoint = callback2(newLeadPointManuallyInput);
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
                    leadPoint = callback2(newLeadPointManuallyInput);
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

        private static LeadPoint? RecreateRequiringValidLead<T>(Func<T, LeadPoint?> callback2, T otherUpdateLeadPointInput) where T : LeadPointInput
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
                result = callback2(otherUpdateLeadPointInput);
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
