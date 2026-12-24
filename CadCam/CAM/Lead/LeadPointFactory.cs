using SteelsCAM.CadCam.CAM.Canvases;
using SteelsCAM.CadCam.CAM.Remnants;
using SteelsCAM.CadCam.CAM.Toolpaths;
using SteelsCAM.CadCam.Shared.Core;
using SteelsCAM.Data;
using System;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.CAM.Lead
{
    internal static class LeadPointFactory
    {
        internal static LeadPoint? Smethod_0(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod1(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return Smethod47(updateLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod2(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0)
        {
            try
            {
                return Smethod47(updateLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod_3(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod_4(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return Smethod47(updateLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod5(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0)
        {
            try
            {
                return Smethod47(updateLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod_6(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod49(newLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod7(NewLeadPointInput newLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
        {
            try
            {
                return Smethod49(newLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod8(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return Smethod50(updateLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod_9(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
        {
            try
            {
                return Smethod50(updateLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod10(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod49(newLeadPointInput_1 =>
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
                        leadPoint = Smethod49(newLeadPointInput_1 =>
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
                            leadPoint = Smethod49(newLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod11(NewLeadPointInput newLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
        {
            try
            {
                return Smethod49(newLeadPointInput_1 =>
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
                    LeadPoint? leadPoint = Smethod49(newLeadPointInput_1 =>
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = false;
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1, int_0, unitPoint_0);
                        outerCloseShapeLeadPoint.SetLeadObject();
                        return outerCloseShapeLeadPoint;
                    }, newLeadPointInput_0);
                    return leadPoint ?? Smethod49(newLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod12(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint_0, double double_0 = 0.0)
        {
            try
            {
                return Smethod50(updateLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod13(NewLeadPointManuallyInput newLeadPointManuallyInput_0, double double_0, bool bool_0)
        {
            try
            {
                return Smethod49(newLeadPointManuallyInput_1 =>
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

        internal static LeadPoint? Smethod14(UpdateLeadPointInput updateLeadPointInput_0, double double_0, bool bool_0)
        {
            try
            {
                return Smethod48(updateLeadPointInput =>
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

        internal static LeadPoint? Smethod15(UpdateLeadPointInput updateLeadPointInput_0, double double_0, bool bool_0)
        {
            try
            {
                return Smethod48(updateLeadPointInput =>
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

        internal static LeadPoint? Smethod16(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod49(newLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod17(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod49(newLeadPointInput_1 => new ManualCommonCutLeadPoint(newLeadPointInput_1), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? Smethod18(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0 = false)
        {
            try
            {
                return Smethod48(updateLeadPointInput_1 => new ManualCommonCutLeadPoint(updateLeadPointInput_1, bool_0), updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? Smethod19(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 => new GroupedCommonCutLeadPoint(newLeadPointInput_1, idrawObject_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? Smethod20(bool bool_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint? autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, List<IDrawObject>? list_0 = null)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, list_0), newLeadPointInput_0);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return Smethod47(newLeadPointInput =>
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

        internal static LeadPoint? Smethod21(bool bool_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0), newLeadPointInput_0);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return Smethod47(newLeadPointInput =>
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

        internal static LeadPoint? Smethod22(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, List<IDrawObject>? list_0 = null)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(newLeadPointInput_1, leadPoint_0, bool_0, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, list_0), newLeadPointInput_0);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return Smethod47(newLeadPointInput =>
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

        internal static LeadPoint? Smethod23(CamCanvas wpfcamCanvas_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject? idrawObject_0, UnitPoint unitPoint_0, List<IDrawObject>? list_0 = null)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 => new AutoOrderedCommonCutLeadPoint(wpfcamCanvas_0, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, unitPoint_0, list_0), newLeadPointInput_0);
            }
            catch (Exception caught) when (ErrorPolicy.IsRecoverable(caught))
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return Smethod47(newLeadPointInput =>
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

        internal static LeadPoint? Smethod25(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod49(newLeadPointInput =>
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
                        return Smethod49(newLeadPointInput =>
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

        internal static LeadPoint? Smethod27(NewLeadPointInput newLeadPointInput_0, UnitPoint unitPoint_0)
        {
            try
            {
                return Smethod49(newLeadPointInput =>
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
                        return Smethod49(newLeadPointInput =>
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

        internal static LeadPoint? Smethod28(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod49(newLeadPointInput =>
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

        internal static LeadPoint? Smethod29(UpdateLeadPointInput updateLeadPointInput_0, double double_0)
        {
            try
            {
                return Smethod50(updateLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod30(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 => new BevelLeadPoint(newLeadPointInput_1, idrawObject_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? Smethod31(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0)
        {
            try
            {
                return Smethod50(updateLeadPointInput_1 => new BevelLeadPoint(updateLeadPointInput_1, idrawObject_0, bool_0), updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? Smethod32(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0, bool bool_1)
        {
            try
            {
                return Smethod50(updateLeadPointInput_1 => (!bool_0) ? new BevelLeadPoint(updateLeadPointInput_1, idrawObject_0, bool_1, !((CloseShapeTool)idrawObject_0).IsOuterShape) : new BevelLeadPoint(updateLeadPointInput_1, idrawObject_0, bool_0, bool_1, !((CloseShapeTool)idrawObject_0).IsOuterShape), updateLeadPointInput_0);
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

        internal static LeadPoint? Smethod34(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod49(newLeadPointInput =>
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

        internal static LeadPoint? Smethod35(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0 = false)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 => new LastCutEdgeLeadPoint(newLeadPointInput_1, idrawObject_0, bool_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? Smethod36(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0, LeadPoint leadPoint_0, bool bool_0 = false)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 => new LastCutEdgeLeadPoint(newLeadPointInput_1, idrawObject_0, leadPoint_0, bool_0), newLeadPointInput_0);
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

        internal static LeadPoint? Smethod37(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod49(newLeadPointInput =>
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

        internal static LeadPoint? Smethod38(NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput_1, bool_0, bool_1), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? Smethod39(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, bool bool_1)
        {
            try
            {
                return Smethod47(newLeadPointInput_1 => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput_1, leadPoint_0, bool_0, bool_1), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint? Smethod40(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod47(newLeadPointInput =>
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

        internal static LeadPoint? Smethod41(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return Smethod47(updateLeadPointInput =>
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

        internal static LeadPoint? Smethod42(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return Smethod49(newLeadPointInput =>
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

        internal static LeadPoint? Smethod44(NewLeadPointManuallyInput newLeadPointManuallyInput_0, double double_0, bool bool_0)
        {
            try
            {
                return Smethod49(newLeadPointManuallyInput_1 =>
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

        internal static LeadPoint? Smethod45(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, bool bool_0 = false)
        {
            try
            {
                return Smethod49(newLeadPointInput_1 =>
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

        internal static LeadPoint? Smethod46(UpdateLeadPointInput updateLeadPointInput_0, CloseShapeTool closeShapeTool_0, bool bool_0 = false)
        {
            try
            {
                return Smethod50(updateLeadPointInput_1 =>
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

        private static LeadPoint? Smethod47<T>(Func<T, LeadPoint> func_19, T gparam_0) where T : LeadPointInput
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

        private static LeadPoint? Smethod48<T>(Func<T, LeadPoint?> func_19, T gparam_0) where T : LeadPointInput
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

        private static LeadPoint? Smethod49<T>(Func<T, LeadPoint?> func_19, T gparam_0) where T : NewLeadPointInput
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

        private static LeadPoint? Smethod50<T>(Func<T, LeadPoint?> func_19, T gparam_0) where T : LeadPointInput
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
