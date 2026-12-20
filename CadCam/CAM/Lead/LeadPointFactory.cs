using System;
using System.Collections.Generic;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.Canvases;

namespace SteelsCAM.CadCam.CAM.Lead
{
    public class LeadPointFactory
    {
        internal static LeadPoint smethod_0(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) =>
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

        internal static LeadPoint smethod_1(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return smethod_47((UpdateLeadPointInput updateLeadPointInput_1) =>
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

        internal static LeadPoint smethod_2(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0)
        {
            try
            {
                return smethod_47((UpdateLeadPointInput updateLeadPointInput_1) =>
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

        internal static LeadPoint smethod_3(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) =>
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

        internal static LeadPoint smethod_4(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return smethod_47((UpdateLeadPointInput updateLeadPointInput_1) =>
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

        internal static LeadPoint smethod_5(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0)
        {
            try
            {
                return smethod_47((UpdateLeadPointInput updateLeadPointInput_1) =>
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

        internal static LeadPoint smethod_6(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput_1) =>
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
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_7(NewLeadPointInput newLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput_1) =>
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
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_8(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return smethod_50((UpdateLeadPointInput updateLeadPointInput_1) =>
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
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_9(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
        {
            try
            {
                return smethod_50((UpdateLeadPointInput updateLeadPointInput_1) =>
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
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_10(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput_1) =>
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
                    LeadPoint leadPoint = null;
                    try
                    {
                        leadPoint = smethod_49((NewLeadPointInput newLeadPointInput_1) =>
                        {
                            newLeadPointInput_0.CanUseAlternativeLeadSettings = false;
                            newLeadPointInput_0.TryLeadAt = CommonEnums.TryLeadAt.IntersectionPoint;
                            OuterCloseShapeLeadPoint.TryAtBisectionalAngle = true;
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
                            leadPoint = smethod_49((NewLeadPointInput newLeadPointInput_1) =>
                            {
                                if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                                {
                                    newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                                }
                                newLeadPointInput_0.TryLeadAt = CommonEnums.TryLeadAt.MidPoint;
                                OuterCloseShapeLeadPoint.TryAtBisectionalAngle = true;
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
                        catch (Exception)
                        {
                        }
                    }
                }
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_11(NewLeadPointInput newLeadPointInput_0, int int_0, UnitPoint unitPoint_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput_1) =>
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
                    LeadPoint leadPoint = smethod_49((NewLeadPointInput newLeadPointInput_1) =>
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = false;
                        OuterCloseShapeLeadPoint.TryAtBisectionalAngle = true;
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1, int_0, unitPoint_0);
                        outerCloseShapeLeadPoint.SetLeadObject();
                        return outerCloseShapeLeadPoint;
                    }, newLeadPointInput_0);
                    if (leadPoint != null)
                    {
                        return leadPoint;
                    }
                    return smethod_49((NewLeadPointInput newLeadPointInput_1) =>
                    {
                        if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                        {
                            newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        }
                        OuterCloseShapeLeadPoint.TryAtBisectionalAngle = true;
                        OuterCloseShapeLeadPoint outerCloseShapeLeadPoint = new(newLeadPointInput_1, int_0, unitPoint_0);
                        outerCloseShapeLeadPoint.SetLeadObject();
                        return outerCloseShapeLeadPoint;
                    }, newLeadPointInput_0);
                }
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_12(UpdateLeadPointInput updateLeadPointInput_0, int int_0, UnitPoint unitPoint_0, double double_0 = 0.0)
        {
            try
            {
                return smethod_50((UpdateLeadPointInput updateLeadPointInput_1) =>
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
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_13(NewLeadPointManuallyInput newLeadPointManuallyInput_0, double double_0, bool bool_0)
        {
            try
            {
                return smethod_49((NewLeadPointManuallyInput newLeadPointManuallyInput_1) =>
                {
                    LeadPoint leadPoint = (!bool_0) ? new OuterCloseShapeLeadPoint(newLeadPointManuallyInput_1, double_0) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(newLeadPointManuallyInput_1, double_0));
                    leadPoint?.SetLeadObject();
                    return leadPoint;
                }, newLeadPointManuallyInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointManuallyInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_14(UpdateLeadPointInput updateLeadPointInput_0, double double_0, bool bool_0)
        {
            try
            {
                return smethod_48((UpdateLeadPointInput updateLeadPointInput) =>
                {
                    LeadPoint leadPoint = (!bool_0) ? new OuterCloseShapeLeadPoint(updateLeadPointInput, double_0) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(updateLeadPointInput, double_0));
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
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_15(UpdateLeadPointInput updateLeadPointInput_0, double double_0, bool bool_0)
        {
            try
            {
                return smethod_48((UpdateLeadPointInput updateLeadPointInput) =>
                {
                    LeadPoint leadPoint = (!bool_0) ? new OuterCloseShapeLeadPoint(updateLeadPointInput, double_0, bool_0: true) : ((CloseShapeLeadPoint)new InnerCloseShapeLeadPoint(updateLeadPointInput, bool_0: true));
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
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_16(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput_1) =>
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

        internal static LeadPoint smethod_17(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput_1) => new ManualCommonCutLeadPoint(newLeadPointInput_1), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_18(UpdateLeadPointInput updateLeadPointInput_0, bool bool_0 = false)
        {
            try
            {
                return smethod_48((UpdateLeadPointInput updateLeadPointInput_1) => new ManualCommonCutLeadPoint(updateLeadPointInput_1, bool_0), updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_19(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) => new GroupedCommonCutLeadPoint(newLeadPointInput_1, idrawObject_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_20(bool bool_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, List<IDrawObject> list_0 = null)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) => new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, list_0), newLeadPointInput_0);
            }
            catch (Exception)
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return smethod_47((NewLeadPointInput newLeadPointInput) =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, list_0);
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {
                    LeadHelper.smethod_112(bool_2: true);
                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint smethod_21(bool bool_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) => new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0), newLeadPointInput_0);
            }
            catch (Exception)
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return smethod_47((NewLeadPointInput newLeadPointInput) =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0);
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {
                    LeadHelper.smethod_112(bool_2: true);
                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint smethod_22(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, List<IDrawObject> list_0 = null)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) => new AutoOrderedCommonCutLeadPoint(newLeadPointInput_1, leadPoint_0, bool_0, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, list_0), newLeadPointInput_0);
            }
            catch (Exception)
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return smethod_47((NewLeadPointInput newLeadPointInput) =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(bool_0, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0);
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {
                    LeadHelper.smethod_112(bool_2: true);
                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint smethod_23(CamCanvas wpfcamCanvas_0, NewLeadPointInput newLeadPointInput_0, AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint_0, IDrawObject idrawObject_0, UnitPoint unitPoint_0, List<IDrawObject> list_0 = null)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) => new AutoOrderedCommonCutLeadPoint(wpfcamCanvas_0, newLeadPointInput_1, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, unitPoint_0, list_0), newLeadPointInput_0);
            }
            catch (Exception)
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return smethod_47((NewLeadPointInput newLeadPointInput) =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            return new AutoOrderedCommonCutLeadPoint(wpfcamCanvas_0, newLeadPointInput, autoOrderedCommonCutCloseShapeLeadPoint_0, idrawObject_0, unitPoint_0, list_0);
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {
                    LeadHelper.smethod_112(bool_2: true);
                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint smethod_25(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput) =>
                {
                    bool bool_ = !(newLeadPointInput.TargetShape as CloseShapeTool).IsOuterShape;
                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, bool_);
                    autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                    return autoOrderedCommonCutCloseShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (Exception)
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return smethod_49((NewLeadPointInput newLeadPointInput) =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            bool bool_ = !(newLeadPointInput.TargetShape as CloseShapeTool).IsOuterShape;
                            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, bool_);
                            autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                            return autoOrderedCommonCutCloseShapeLeadPoint;
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {
                    LeadHelper.smethod_112(bool_2: true);
                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint smethod_27(NewLeadPointInput newLeadPointInput_0, UnitPoint unitPoint_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput) =>
                {
                    bool bool_ = !(newLeadPointInput.TargetShape as CloseShapeTool).IsOuterShape;
                    AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, bool_, unitPoint_0);
                    autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                    return autoOrderedCommonCutCloseShapeLeadPoint;
                }, newLeadPointInput_0);
            }
            catch (Exception)
            {
                try
                {
                    if (newLeadPointInput_0.Configuration.UseManualLeadInLeadOutSettings)
                    {
                        newLeadPointInput_0.CanUseAlternativeLeadSettings = true;
                        return smethod_49((NewLeadPointInput newLeadPointInput) =>
                        {
                            newLeadPointInput.CanUseAlternativeLeadSettings = true;
                            bool bool_ = !(newLeadPointInput.TargetShape as CloseShapeTool).IsOuterShape;
                            AutoOrderedCommonCutCloseShapeLeadPoint autoOrderedCommonCutCloseShapeLeadPoint = new(newLeadPointInput, bool_, unitPoint_0);
                            autoOrderedCommonCutCloseShapeLeadPoint.SetLeadObject();
                            return autoOrderedCommonCutCloseShapeLeadPoint;
                        }, newLeadPointInput_0);
                    }
                    return null;
                }
                catch (LeadPointFailedException)
                {
                    LeadHelper.smethod_112(bool_2: true);
                    return null;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
        }

        internal static LeadPoint smethod_28(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput) =>
                {
                    bool bool_ = !(newLeadPointInput.TargetShape as CloseShapeTool).IsOuterShape;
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
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_29(UpdateLeadPointInput updateLeadPointInput_0, double double_0)
        {
            try
            {
                return smethod_50((UpdateLeadPointInput updateLeadPointInput_1) =>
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
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_30(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) => new BevelLeadPoint(newLeadPointInput_1, idrawObject_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_31(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0)
        {
            try
            {
                return smethod_50((UpdateLeadPointInput updateLeadPointInput_1) => new BevelLeadPoint(updateLeadPointInput_1, idrawObject_0, bool_0), updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_32(UpdateLeadPointInput updateLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0, bool bool_1)
        {
            try
            {
                return smethod_50((UpdateLeadPointInput updateLeadPointInput_1) => (!bool_0) ? new BevelLeadPoint(updateLeadPointInput_1, idrawObject_0, bool_1, !(idrawObject_0 as CloseShapeTool).IsOuterShape) : new BevelLeadPoint(updateLeadPointInput_1, idrawObject_0, bool_0, bool_1, !(idrawObject_0 as CloseShapeTool).IsOuterShape), updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(updateLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_34(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput) =>
                {
                    bool bool_ = !(newLeadPointInput.TargetShape as CloseShapeTool).IsOuterShape;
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
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_35(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0, bool bool_0 = false)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) => new LastCutEdgeLeadPoint(newLeadPointInput_1, idrawObject_0, bool_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_36(NewLeadPointInput newLeadPointInput_0, IDrawObject idrawObject_0, LeadPoint leadPoint_0, bool bool_0 = false)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) => new LastCutEdgeLeadPoint(newLeadPointInput_1, idrawObject_0, leadPoint_0, bool_0), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_37(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput) =>
                {
                    bool bool_ = !(newLeadPointInput.TargetShape as CloseShapeTool).IsOuterShape;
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
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_38(NewLeadPointInput newLeadPointInput_0, bool bool_0, bool bool_1)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput_1, bool_0, bool_1), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_39(NewLeadPointInput newLeadPointInput_0, LeadPoint leadPoint_0, bool bool_0, bool bool_1)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput_1) => new CutEdgeNotCutEdgeLeadPoint(newLeadPointInput_1, leadPoint_0, bool_0, bool_1), newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_40(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_47((NewLeadPointInput newLeadPointInput) =>
                {
                    RemnantTool remnantTool_ = newLeadPointInput.TargetShape as RemnantTool;
                    return new RemnantLeadPoint(remnantTool_);
                }, newLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_41(UpdateLeadPointInput updateLeadPointInput_0)
        {
            try
            {
                return smethod_47((UpdateLeadPointInput updateLeadPointInput) =>
                {
                    RemnantTool remnantTool_ = updateLeadPointInput.TargetShape as RemnantTool;
                    return new RemnantLeadPoint(remnantTool_, updateLeadPointInput);
                }, updateLeadPointInput_0);
            }
            catch (LeadPointFailedException)
            {
                return null;
            }
        }

        internal static LeadPoint smethod_42(NewLeadPointInput newLeadPointInput_0)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput) =>
                {
                    bool bool_ = !(newLeadPointInput.TargetShape as CloseShapeTool).IsOuterShape;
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
                    CAxisHelper.SetInvalidShape(newLeadPointInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_44(NewLeadPointManuallyInput newLeadPointManuallyInput_0, double double_0, bool bool_0)
        {
            try
            {
                return smethod_49((NewLeadPointManuallyInput newLeadPointManuallyInput_1) =>
                {
                    LeadPoint leadPoint = new MicroJointCloseShapeLeadPoint(newLeadPointManuallyInput_1, bool_0, double_0);
                    leadPoint?.SetLeadObject();
                    return leadPoint;
                }, newLeadPointManuallyInput_0);
            }
            catch (LeadPointFailedException)
            {
                if (!CAxisHelper.GetCAxisStatus())
                {
                    CAxisHelper.SetInvalidCAxisWarningMessageStatus();
                    CAxisHelper.SetInvalidShape(newLeadPointManuallyInput_0.TargetCamShape);
                }
                return null;
            }
        }

        internal static LeadPoint smethod_45(NewLeadPointInput newLeadPointInput_0, CloseShapeTool closeShapeTool_0, bool bool_0 = false)
        {
            try
            {
                return smethod_49((NewLeadPointInput newLeadPointInput_1) =>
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

        internal static LeadPoint smethod_46(UpdateLeadPointInput updateLeadPointInput_0, CloseShapeTool closeShapeTool_0, bool bool_0 = false)
        {
            try
            {
                return smethod_50((UpdateLeadPointInput updateLeadPointInput_1) =>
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

        private static LeadPoint smethod_47<T>(Func<T, LeadPoint> func_19, T gparam_0) where T : LeadPointInput
        {
            gparam_0.IsValid = null;
            if (!gparam_0.Validity.IsAllowedToContinue)
            {
                return null;
            }
            if (gparam_0 is NewLeadPointInput)
            {
                (gparam_0 as NewLeadPointInput).CanUseAlternativeLeadSettings = false;
            }
            return func_19(gparam_0);
        }

        private static LeadPoint smethod_48<T>(Func<T, LeadPoint> func_19, T gparam_0) where T : LeadPointInput
        {
            gparam_0.IsValid = null;
            if (!gparam_0.Validity.IsAllowedToContinue)
            {
                return null;
            }
            if (gparam_0 is NewLeadPointInput)
            {
                (gparam_0 as NewLeadPointInput).CanUseAlternativeLeadSettings = false;
            }
            LeadPoint result;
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
                if (gparam_0.WarnIntersectionAction())
                {
                    gparam_0.IsAllowedToValidate = false;
                    return result;
                }
                gparam_0.Validity.IsAllowedToContinue = false;
                return null;
            }
            return result;
        }

        private static LeadPoint smethod_49<T>(Func<T, LeadPoint> func_19, T gparam_0) where T : NewLeadPointInput
        {
            gparam_0.IsValid = null;
            if (!gparam_0.Validity.IsAllowedToContinue)
            {
                return null;
            }
            LeadPoint leadPoint;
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
                    LeadHelper.smethod_112(bool_2: true);
                    throw;
                }
                catch (Exception exception_)
                {
                    throw new LeadPointFailedException(exception_);
                }
            }
            if ((((!gparam_0.IsValid) ?? false) || !gparam_0.IsValid.HasValue) && gparam_0.IsAllowedToValidate)
            {
                if (gparam_0.WarnIntersectionAction())
                {
                    gparam_0.IsAllowedToValidate = false;
                    return leadPoint;
                }
                gparam_0.Validity.IsAllowedToContinue = false;
                return null;
            }
            return leadPoint;
        }

        private static LeadPoint smethod_50<T>(Func<T, LeadPoint> func_19, T gparam_0) where T : LeadPointInput
        {
            gparam_0.IsValid = null;
            if (!gparam_0.Validity.IsAllowedToContinue)
            {
                return null;
            }
            LeadPoint result;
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
                if (gparam_0.WarnIntersectionAction())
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
