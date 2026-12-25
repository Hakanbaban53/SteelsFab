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

        internal static LeadPoint? CreateInnerCloseShapeLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput_1 =>
                {
                    InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new(newLeadPointInput_1);
                    innerCloseShapeLeadPoint.SetLeadObject();
                    return innerCloseShapeLeadPoint;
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

        internal static LeadPoint? CreateInnerCloseShapeLeadAt(NewLeadPointInput newLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput_1 =>
                {
                    InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new(newLeadPointInput_1, int_0, unitPoint_0);
                    innerCloseShapeLeadPoint.SetLeadObject();
                    return innerCloseShapeLeadPoint;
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

        internal static LeadPoint? RecreateInnerCloseShapeLeadAt(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 =>
                {
                    InnerCloseShapeLeadPoint innerCloseShapeLeadPoint = new(updateLeadPointInput_1, int_0, unitPoint_0);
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

        internal static LeadPoint? CreateOuterCloseShapeLeadAt(NewLeadPointInput newLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput_1 =>
                {
                    OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1, int_0, unitPoint_0);
                    outerCloseShapeLeadPoint.SetLeadObject();
                    return outerCloseShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (newLeadPointInput_0.CanUseAlternativeLeadSettings)
                {
                    LeadPoint? leadPoint = CreateWithIntersectionWarning(newLeadPointInput_1 =>
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = false;
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1, int_0, unitPoint_0);
                        outerCloseShapeLeadPoint.SetLeadObject();
                        return outerCloseShapeLeadPoint;
                    }, newLeadPointInput_0);
                    return leadPoint ?? CreateWithIntersectionWarning(newLeadPointInput_1 =>
                    {
                        if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                        {
                            newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        }
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1, int_0, unitPoint_0);
                        outerCloseShapeLeadPoint.SetLeadObject();
                        return outerCloseShapeLeadPoint;
                    }, newLeadPointInput_0);
                }
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.RequireTargetCamShape());
                }
                return null;
            }
        }

        internal static LeadPoint? RecreateOuterCloseShapeLeadAt(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint_0, double double_0 = 0.0)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 =>
                {
                    OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(updateLeadPointInput_1, int_0, unitPoint_0, double_0);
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

        internal static LeadPoint? CreateManualCloseShapeLead(NewLeadPointManuallyInput newLeadPointManuallyInput_0, double double_0, bool bool_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointManuallyInput_1 =>
                {
                    LeadPoint leadPoint = (!bool_0) ? new OuterCloseShapeLeadPoint(newLeadPointManuallyInput_1, double_0) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(newLeadPointManuallyInput_1, double_0));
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

        internal static LeadPoint? ReverseCloseShapeLead(UpdateLeadPointInput updateLeadPointInput_0, double double_0, bool bool_0)
        {
            try
            {
                return RecreateWithIntersectionWarning(updateLeadPointInput =>
                {
                    LeadPoint? leadPoint = (!bool_0) ? new OuterCloseShapeLeadPoint(updateLeadPointInput, double_0, true) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(updateLeadPointInput, bool0: true));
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

        internal static LeadPoint? CreateManualCommonCutLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput_1 => new ManualCommonCutLeadPoint(newLeadPointInput_1), newLeadPointInput_0);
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

        internal static LeadPoint? CreateGroupedCommonCutLead(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new GroupedCommonCutLeadPoint(newLeadPointInput_1, idrawObject_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateAutoOrderedCommonCutLead(bool bool_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, List<IDrawObject>? list_0 = null)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, list_0), newLeadPointInput_0);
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
                            return new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, list_0);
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

        internal static LeadPoint? CreateAutoOrderedCommonCutChildLead(bool bool_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0), newLeadPointInput_0);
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
                            return new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0);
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

        internal static LeadPoint? CreateAutoOrderedCommonCutLeadFrom(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, List<IDrawObject>? list_0 = null)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(newLeadPointInput_1, leadPoint_0, bool_0, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, list_0), newLeadPointInput_0);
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
                            return new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0);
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

        internal static LeadPoint? CreateAutoOrderedCommonCutLeadOnCanvas(CamCanvas wpfcamCanvas_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject? idrawObject_0, UnitPoint unitPoint_0, List<IDrawObject>? list_0 = null)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(wpfcamCanvas_0, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, unitPoint_0, list_0), newLeadPointInput_0);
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
                            return new AutoOrderedCommonCutLeadPoint(wpfcamCanvas_0, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, unitPoint_0, list_0);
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

        internal static LeadPoint? CreateAutoOrderedCommonCutCloseShapeLeadAt(NewLeadPointInput newLeadPointInput_0, UnitPoint unitPoint_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool bool_ = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, bool_, unitPoint_0);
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
                            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, bool_, unitPoint_0);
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

        internal static LeadPoint? RecreateBevelCloseShapeLead(UpdateLeadPointInput updateLeadPointInput_0, double double_0)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 =>
                {
                    BevelCloseShapeLeadPoint bevelCloseShapeLeadPoint = new(updateLeadPointInput_1, double_0);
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

        internal static LeadPoint? CreateBevelLead(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new BevelLeadPoint(newLeadPointInput_1, idrawObject_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateBevelLead(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 => new BevelLeadPoint(updateLeadPointInput_1, idrawObject_0, bool_0), updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? ReverseBevelLead(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0, bool bool_1)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 => (!bool_0) ? new BevelLeadPoint(updateLeadPointInput_1, idrawObject_0, bool_1, !((CloseShapeTool)idrawObject_0).IsOuterShape) : new BevelLeadPoint(updateLeadPointInput_1, idrawObject_0, bool_0, bool_1, !((CloseShapeTool)idrawObject_0).IsOuterShape), updateLeadPointInput_0);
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

        internal static LeadPoint? CreateLastCutEdgeLead(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0 = false)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new LastCutEdgeLeadPoint(newLeadPointInput_1, idrawObject_0, bool_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateLastCutEdgeLeadFrom(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0, LeadPoint leadPoint_0, bool bool_0 = false)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new LastCutEdgeLeadPoint(newLeadPointInput_1, idrawObject_0, leadPoint_0, bool_0), newLeadPointInput_0);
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

        internal static LeadPoint? CreateCutEdgeNotCutEdgeCloseShapeLead(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput =>
                {
                    bool bool_ = !newLeadPointInput.RequireTargetCloseShape().IsOuterShape;
                    CutEdgeNotCutEdgeCloseShapeLeadPoint cutEdgeNotCutEdgeCloseShapeLeadPoint = new(newLeadPointInput, bool_);
                    cutEdgeNotCutEdgeCloseShapeLeadPoint.SetLeadObject();
                    return cutEdgeNotCutEdgeCloseShapeLeadPoint;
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

        internal static LeadPoint? CreateCutEdgeNotCutEdgeLead(NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput_1, bool_0, bool_1), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? CreateCutEdgeNotCutEdgeLeadFrom(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, bool bool_1)
        {
            try
            {
                return CreateDirectly(newLeadPointInput_1 => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput_1, leadPoint_0, bool_0, bool_1), newLeadPointInput_0);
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

        internal static LeadPoint? CreateMicroJointLead(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, bool bool_0 = false)
        {
            try
            {
                return CreateWithIntersectionWarning(newLeadPointInput_1 =>
                {
                    bool bool_1 = !closeShapeTool_0.IsOuterShape;
                    MicroJointLeadPoint microJointLeadPoint = new(newLeadPointInput_1, bool_1, closeShapeTool_0, bool_0);
                    microJointLeadPoint.SetLeadObject();
                    return microJointLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? RecreateMicroJointLead(UpdateLeadPointInput updateLeadPointInput_0, CloseShapeTool closeShapeTool_0, bool bool_0 = false)
        {
            try
            {
                return RecreateRequiringValidLead(updateLeadPointInput_1 =>
                {
                    bool bool_1 = !closeShapeTool_0.IsOuterShape;
                    MicroJointLeadPoint microJointLeadPoint = new(updateLeadPointInput_1, bool_1, closeShapeTool_0, bool_0);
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

        private static LeadPoint? CreateWithIntersectionWarning<T>(Func<T, LeadPoint?> func_19, T gparam_0) where T : NewLeadPointInput
        {
            gparam_0.IsValid = null;
            if (!gparam_0.Validity.IsAllowedToContinue)
            {
                return null;
            }
            LeadPoint? leadPoint;
            try
            {
                gparam_0.CanUseAlternativeLeadSettings = false;
                gparam_0.Validity.IsCheckIntersectionWithOtherShapes = true;
                leadPoint = func_19(gparam_0);
                if (((!gparam_0.IsValid) ?? false) || !gparam_0.IsValid.HasValue)
                {
                    throw new LeadPointFailedException();
                }
            }
            catch (Exception)
            {
                try
                {
                    if (!gparam_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        throw;
                    }
                    gparam_0.CanUseAlternativeLeadSettings = true;
                    leadPoint = func_19(gparam_0);
                }
                catch (LeadPointFailedException)
                {
                    if (gparam_0.AllBevelObjectsAreOccupiedForTransit)
                    {
                        gparam_0.AllBevelObjectsAreOccupiedForTransit = false;
                        throw;
                    }

                    throw;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
            if ((((!gparam_0.IsValid) ?? false) || !gparam_0.IsValid.HasValue) && gparam_0.IsAllowedToValidate)
            {
                if ((gparam_0.WarnIntersectionAction
                    ?? throw new InvalidOperationException("The lead input has no intersection warning."))())
                {
                    gparam_0.IsAllowedToValidate = false;
                    return leadPoint;
                }
                gparam_0.Validity.IsAllowedToContinue = false;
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
