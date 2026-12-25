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
        internal static LeadPoint? CreateMarkingShapeLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 =>
                {
                    MarkingShapeLeadPoint markingShapeLeadPoint = new(newLeadPointInput_1);
                    markingShapeLeadPoint.SetLeadObject();
                    return markingShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateMarkingShapeLead(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return CreateDirectly(updateLeadPointInput_1 =>
                {
                    MarkingShapeLeadPoint markingShapeLeadPoint = new(updateLeadPointInput_1);
                    markingShapeLeadPoint.SetLeadObject();
                    return markingShapeLeadPoint;
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? ReverseMarkingShapeLead(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0)
        {
            try
            {
                return CreateDirectly(updateLeadPointInput_1 =>
                {
                    MarkingShapeLeadPoint markingShapeLeadPoint = new(updateLeadPointInput_1, bool_0);
                    markingShapeLeadPoint.SetLeadObject();
                    return markingShapeLeadPoint;
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateOpenShapeLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 =>
                {
                    OpenShapeLeadPoint openShapeLeadPoint = new(newLeadPointInput_1);
                    openShapeLeadPoint.SetLeadObject();
                    return openShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateOpenShapeLead(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return CreateDirectly(updateLeadPointInput_1 =>
                {
                    OpenShapeLeadPoint openShapeLeadPoint = new(updateLeadPointInput_1);
                    openShapeLeadPoint.SetLeadObject();
                    return openShapeLeadPoint;
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? ReverseOpenShapeLead(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0)
        {
            try
            {
                return CreateDirectly(updateLeadPointInput_1 =>
                {
                    OpenShapeLeadPoint openShapeLeadPoint = new(updateLeadPointInput_1, bool_0);
                    openShapeLeadPoint.SetLeadObject();
                    return openShapeLeadPoint;
                }, updateLeadPointInput_0);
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

        internal static LeadPoint? CreateInnerCloseShapeLeadAt(NewLeadPointInput newLeadPointManuallyInput, int int_0, UnitPoint unitPoint)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new(newLeadPointInput, int_0, unitPoint);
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

        internal static LeadPoint? RecreateInnerCloseShapeLead(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 =>
                {
                    InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new(updateLeadPointInput_1);
                    innerCloseShapeLeadPoint.SetLeadObject();
                    return innerCloseShapeLeadPoint;
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? RecreateInnerCloseShapeLeadAt(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 =>
                {
                    InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new(updateLeadPointInput_1, int_0, unitPoint);
                    innerCloseShapeLeadPoint.SetLeadObject();
                    return innerCloseShapeLeadPoint;
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateOuterCloseShapeLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput_1 =>
                {
                    OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1);
                    outerCloseShapeLeadPoint.SetLeadObject();
                    return outerCloseShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (newLeadPointInput_0.CanUseAlternativeLeadSettings)
                {
                    LeadPoint? leadPoint = null;
                    try
                    {
                        leadPoint = CreateWithIntersectionWarning(newLeadPointInput_1 =>
                        {
                            newLeadPointInput_0.CanUseAlternativeLeadSettings = false;
                            newLeadPointInput_0.TryLeadAt = CommonEnums.TryLeadAt.IntersectionPoint;
                            OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1);
                            outerCloseShapeLeadPoint.SetLeadObject();
                            return outerCloseShapeLeadPoint;
                        }, newLeadPointInput_0);
                        if (leadPoint != null)
                        {
                            return leadPoint;
                        }
                    }
                    catch (LeadPointFailedException)
                    {
                        try
                        {
                            leadPoint = CreateWithIntersectionWarning(newLeadPointInput_1 =>
                            {
                                if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                                {
                                    newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                                }
                                newLeadPointInput_0.TryLeadAt = CommonEnums.TryLeadAt.MidPoint;
                                OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1);
                                outerCloseShapeLeadPoint.SetLeadObject();
                                return outerCloseShapeLeadPoint;
                            }, newLeadPointInput_0);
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
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateOuterCloseShapeLeadAt(NewLeadPointInput newLeadPointManuallyInput, int int_0, UnitPoint unitPoint)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput_1 =>
                {
                    OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1, int_0, unitPoint);
                    outerCloseShapeLeadPoint.SetLeadObject();
                    return outerCloseShapeLeadPoint;
                }, newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                if (newLeadPointManuallyInput.CanUseAlternativeLeadSettings)
                {
                    LeadPoint? leadPoint = CreateWithIntersectionWarning(newLeadPointInput_1 =>
                    {
                        newLeadPointManuallyInput.CanUseAlternativeLeadSettings = false;
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1, int_0, unitPoint);
                        outerCloseShapeLeadPoint.SetLeadObject();
                        return outerCloseShapeLeadPoint;
                    }, newLeadPointManuallyInput);
                    return leadPoint ?? CreateWithIntersectionWarning(newLeadPointInput_1 =>
                    {
                        if (newLeadPointManuallyInput.Configuration.UseManualLeadInLeadOutSettings)
                        {
                            newLeadPointManuallyInput.CanUseAlternativeLeadSettings = true;
                        }
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1, int_0, unitPoint);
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

        internal static LeadPoint? RecreateOuterCloseShapeLeadAt(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint, double hitWidth = 0.0)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 =>
                {
                    OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(updateLeadPointInput_1, int_0, unitPoint, hitWidth);
                    outerCloseShapeLeadPoint.SetLeadObject();
                    return outerCloseShapeLeadPoint;
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateManualCloseShapeLead(NewLeadPointManuallyInput newLeadPointManuallyInput_0, double hitWidth, bool bool_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointManuallyInput_1 =>
                {
                    LeadPoint leadPoint = (!bool_0) ? new OuterCloseShapeLeadPoint(newLeadPointManuallyInput_1, hitWidth) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(newLeadPointManuallyInput_1, hitWidth));
                    leadPoint.SetLeadObject();
                    return leadPoint;
                }, newLeadPointManuallyInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointManuallyInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? RecreateCloseShapeLeadAtAngle(UpdateLeadPointInput updateLeadPointInput_0, double double_0, bool bool_0)
        {
            try
            {
                return RecreateWithIntersectionWarning(updateLeadPointInput =>
                {
                    LeadPoint? leadPoint = (!bool_0) ? new OuterCloseShapeLeadPoint(updateLeadPointInput, double_0) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(updateLeadPointInput, double_0));
                    if (leadPoint != null && !((!updateLeadPointInput.IsValid) ?? false))
                    {
                        leadPoint.SetLeadObject();
                    }
                    else
                    {
                        leadPoint = null;
                    }
                    return leadPoint;
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? ReverseCloseShapeLead(UpdateLeadPointInput updateLeadPointInput_0, double hitWidth, bool bool_0)
        {
            try
            {
                return RecreateWithIntersectionWarning(updateLeadPointInput =>
                {
                    LeadPoint? leadPoint = (!bool_0) ? new OuterCloseShapeLeadPoint(updateLeadPointInput, hitWidth, true) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(updateLeadPointInput, bool0: true));
                    if (leadPoint != null && !((!updateLeadPointInput.IsValid) ?? false))
                    {
                        leadPoint.SetLeadObject();
                    }
                    else
                    {
                        leadPoint = null;
                    }
                    return leadPoint;
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateAutoCommonCutLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput_1 =>
                {
                    AutoCommonCutLeadPoint autoCommonCutLeadPoint = new(newLeadPointInput_1);
                    autoCommonCutLeadPoint.SetLeadObject();
                    return autoCommonCutLeadPoint;
                }, newLeadPointInput_0);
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

        internal static LeadPoint? RecreateManualCommonCutLead(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0 = false)
        {
            try
            {
                return RecreateWithIntersectionWarning(updateLeadPointInput_1 => new ManualCommonCutLeadPoint(updateLeadPointInput_1, bool_0), updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateGroupedCommonCutLead(NewLeadPointInput newLeadPointInput_0, IDrawObject drawObject)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new GroupedCommonCutLeadPoint(newLeadPointInput_1, drawObject), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutLead(bool isSliceCut, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject, List<IDrawObject>? drawObjects = null)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, drawObjects), newLeadPointInput_0);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return CreateDirectly(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, drawObjects);
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutChildLead(bool isSliceCut, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint, drawObject), newLeadPointInput_0);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return CreateDirectly(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject);
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutLeadFrom(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint, bool isSliceCut, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject drawObject, List<IDrawObject>? drawObjects = null)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(newLeadPointInput_1, leadPoint, isSliceCut, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, drawObjects), newLeadPointInput_0);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return CreateDirectly(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(isSliceCut, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject);
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutLeadOnCanvas(CamCanvas camCanvas, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint, IDrawObject? drawObject, UnitPoint unitPoint, List<IDrawObject>? drawObjects = null)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(camCanvas, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, unitPoint, drawObjects), newLeadPointInput_0);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return CreateDirectly(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(camCanvas, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint, drawObject, unitPoint, drawObjects);
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutCloseShapeLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool bool_ = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, bool_);
                    autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                    return autoOrderedCommonCutCloseShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return CreateWithIntersectionWarning(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            bool bool_ = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, bool_);
                            autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                            return autoOrderedCommonCutCloseShapeLeadPoint;
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutCloseShapeLeadAt(NewLeadPointInput newLeadPointInput_0, UnitPoint unitPoint)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool bool_ = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, bool_, unitPoint);
                    autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                    return autoOrderedCommonCutCloseShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return CreateWithIntersectionWarning(newLeadPointInput =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            bool bool_ = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, bool_, unitPoint);
                            autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                            return autoOrderedCommonCutCloseShapeLeadPoint;
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {

                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint? CreateBevelCloseShapeLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool bool_ = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = new(newLeadPointInput, bool_);
                    bevelCloseShapeLeadPoint.SetLeadObject();
                    return bevelCloseShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? RecreateBevelCloseShapeLead(UpdateLeadPointInput updateLeadPointInput_0, double num)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 =>
                {
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = new(updateLeadPointInput_1, num);
                    bevelCloseShapeLeadPoint.SetLeadObject();
                    return bevelCloseShapeLeadPoint;
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateBevelLead(NewLeadPointInput newLeadPointInput_0, IDrawObject drawObject)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new BevelLeadPoint(newLeadPointInput_1, drawObject), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateBevelLead(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject drawObject, bool bool_0)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 => new BevelLeadPoint(updateLeadPointInput_1, drawObject, bool_0), updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? ReverseBevelLead(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject drawObject, bool bool_0, bool bool_1)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 => (!bool_0) ? new BevelLeadPoint(updateLeadPointInput_1, drawObject, bool_1, !((CloseShapeTool)drawObject).IsOuterShape) : new BevelLeadPoint(updateLeadPointInput_1, drawObject, bool_0, bool_1, !((CloseShapeTool)drawObject).IsOuterShape), updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateLastCutCloseShapeLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool bool_ = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    LastCutCloseShapeLeadPoint lastCutCloseShapeLeadPoint = new(newLeadPointInput, bool_);
                    lastCutCloseShapeLeadPoint.SetLeadObject();
                    return lastCutCloseShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateLastCutEdgeLead(NewLeadPointInput newLeadPointInput_0, IDrawObject drawObject, bool bool_0 = false)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new LastCutEdgeLeadPoint(newLeadPointInput_1, drawObject, bool_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateLastCutEdgeLeadFrom(NewLeadPointInput newLeadPointInput_0, IDrawObject drawObject, LeadPoint leadPoint, bool bool_0 = false)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new LastCutEdgeLeadPoint(newLeadPointInput_1, drawObject, leadPoint, bool_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.RequireTargetCamShape());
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
                    bool bool_ = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = new(newLeadPointInput, bool_);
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

        internal static LeadPoint? CreateCutEdgeNotCutEdgeLead(NewLeadPointInput newLeadPointInput_0, bool hasMicroJoint, bool bool_1)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput_1, hasMicroJoint, bool_1), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateCutEdgeNotCutEdgeLeadFrom(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint, bool bool_0, bool hasCommonCut)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput_1, leadPoint, bool_0, hasCommonCut), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateRemnantLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateDirectly(newLeadPointInput =>
                {
                    RemnantTool remnantTool_ = newLeadPointInput.TargetShape as RemnantTool ?? throw new LeadPointFailedException();
                    return new RemnantLeadPoint(remnantTool_);
                }, newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateRemnantLead(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return CreateDirectly(updateLeadPointInput =>
                {
                    RemnantTool remnantTool_ = updateLeadPointInput.TargetShape as RemnantTool ?? throw new LeadPointFailedException();
                    return new RemnantLeadPoint(remnantTool_, updateLeadPointInput);
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateMicroJointCloseShapeLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool bool_ = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    MicroJointCloseShapeLeadPoint microJointCloseShapeLeadPoint = new(newLeadPointInput, bool_);
                    microJointCloseShapeLeadPoint.SetLeadObject();
                    return microJointCloseShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateManualMicroJointCloseShapeLead(NewLeadPointManuallyInput newLeadPointManuallyInput_0, double double_0, bool bool_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointManuallyInput_1 =>
                {
                    LeadPoint leadPoint = new MicroJointCloseShapeLeadPoint(newLeadPointManuallyInput_1, bool_0, double_0);
                    leadPoint.SetLeadObject();
                    return leadPoint;
                }, newLeadPointManuallyInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointManuallyInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? CreateMicroJointLead(NewLeadPointInput newLeadPointManuallyInput, CloseShapeTool closeShape, bool bool_0 = false)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool bool_1 = !closeShape.IsOuterShape;
                    MicroJointLeadPoint microJointLeadPoint = new(newLeadPointInput, bool_1, closeShape, bool_0);
                    microJointLeadPoint.SetLeadObject();
                    return microJointLeadPoint;
                }, newLeadPointManuallyInput);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateMicroJointLead(UpdateLeadPointInput updateLeadPointInput_0, CloseShapeTool closeShape, bool bool_0 = false)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 =>
                {
                    bool bool_1 = !closeShape.IsOuterShape;
                    MicroJointLeadPoint microJointLeadPoint = new(updateLeadPointInput_1, bool_1, closeShape, bool_0);
                    microJointLeadPoint.SetLeadObject();
                    return microJointLeadPoint;
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        private static LeadPoint? CreateDirectly<T>(Func<T, LeadPoint> func_19, T gparam_0) where T : LeadPointInput
        {
            gparam_0.IsValid = null;
            if (!gparam_0.Validity.IsAllowedToContinue)
            {
                return null;
            }
            if (gparam_0 is NewLeadPointInput newLeadPointInput)
            {
                newLeadPointInput.CanUseAlternativeLeadSettings = false;
            }
            return func_19(gparam_0);
        }

        private static LeadPoint? RecreateWithIntersectionWarning<T>(Func<T, LeadPoint?> func_19, T gparam_0) where T : LeadPointInput
        {
            gparam_0.IsValid = null;
            if (!gparam_0.Validity.IsAllowedToContinue)
            {
                return null;
            }
            if (gparam_0 is NewLeadPointInput newLeadPointInput)
            {
                newLeadPointInput.CanUseAlternativeLeadSettings = false;
            }
            LeadPoint? result;
            try
            {
                result = func_19(gparam_0);
            }
            catch (LeadPointFailedException)
            {
                throw;
            }
            catch (Exception exception_)
            {
                throw new LeadPointFailedException(exception_);
            }
            bool? isValid = gparam_0.IsValid;
            if (isValid.HasValue && isValid != true && gparam_0.IsAllowedToValidate)
            {
                if ((gparam_0.WarnIntersectionAction
                    ?? throw new InvalidOperationException("The lead input has no intersection warning."))())
                {
                    gparam_0.IsAllowedToValidate = false;
                    return result;
                }
                gparam_0.Validity.IsAllowedToContinue = false;
                return null;
            }
            return result;
        }

        private static LeadPoint? CreateWithIntersectionWarning<T>(Func<T, LeadPoint?> func_19, T newLeadPointManuallyInput) where T : NewLeadPointInput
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
                leadPoint = func_19(newLeadPointManuallyInput);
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
                    leadPoint = func_19(newLeadPointManuallyInput);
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
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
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

        private static LeadPoint? RecreateRequiringValidLead<T>(Func<T, LeadPoint?> func_19, T gparam_0) where T : LeadPointInput
        {
            gparam_0.IsValid = null;
            if (!gparam_0.Validity.IsAllowedToContinue)
            {
                return null;
            }
            LeadPoint? result;
            try
            {
                gparam_0.Validity.IsCheckIntersectionWithOtherShapes = true;
                result = func_19(gparam_0);
                if (((!gparam_0.IsValid) ?? false) || !gparam_0.IsValid.HasValue)
                {
                    throw new LeadPointFailedException();
                }
            }
            catch (Exception exception_)
            {
                throw new LeadPointFailedException(exception_);
            }
            if ((((!gparam_0.IsValid) ?? false) || !gparam_0.IsValid.HasValue) && gparam_0.IsAllowedToValidate)
            {
                if ((gparam_0.WarnIntersectionAction
                    ?? throw new InvalidOperationException("The lead input has no intersection warning."))())
                {
                    gparam_0.IsAllowedToValidate = false;
                    return result;
                }
                gparam_0.Validity.IsAllowedToContinue = false;
                return null;
            }
            return result;
        }

    }
}
