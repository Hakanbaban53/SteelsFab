using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LeadSettingsHelper
    {
        public static LeadValues? GetLeadSettingsFromFormulas(int int0, bool bool0)
        {
            LeadValues leadValues = new();
            double num = (int0 > 0) ? MaterialThickness.GetOffSetValueforSelectedThicknessId(int0).ConvertToDouble() : 1.0;
            double double_ = num;
            double double_2 = num;
            if (bool0)
            {
                double_ = LeadFormulas.Smethod2(bool_0: true);
                double_2 = LeadFormulas.Smethod2(bool_0: false);
            }
            LeadFormulaOutput? leadFormulaOutput = LeadFormulas.Smethod_3(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, double_, 0.0, isOuter: true, bool0));
            if (leadFormulaOutput != null && leadFormulaOutput.LeadIn != null)
            {
                LeadFormulaOutput? leadFormulaOutput2 = LeadFormulas.Smethod_3(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, double_, 0.0, isOuter: true, bool0));
                if (leadFormulaOutput2 != null && leadFormulaOutput2.LeadIn != null)
                {
                    leadValues.OuterLeadInAngle = 0.0;
                    leadValues.OuterLeadInLength = leadFormulaOutput.LeadIn.Length;
                    leadValues.OuterLeadInArcRadius = leadFormulaOutput2.LeadIn.Radius;
                    leadValues.OuterLeadInArcLength = leadFormulaOutput2.LeadIn.Length;
                    LeadFormulaOutput? leadFormulaOutput3 = LeadFormulas.Smethod_4(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, double_, 0.0, isOuter: true, bool0));
                    if (leadFormulaOutput3 != null && leadFormulaOutput3.LeadOut != null)
                    {
                        LeadFormulaOutput? leadFormulaOutput4 = LeadFormulas.Smethod_4(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, double_, 0.0, isOuter: true, bool0));
                        if (leadFormulaOutput4 != null && leadFormulaOutput4.LeadOut != null)
                        {
                            leadValues.OuterLeadOutAngle = 0.0;
                            leadValues.OuterLeadOutLength = leadFormulaOutput3.LeadOut.Length;
                            leadValues.OuterLeadOutArcRadius = leadFormulaOutput4.LeadOut.Radius;
                            leadValues.OuterLeadOutArcLength = leadFormulaOutput4.LeadOut.Length;
                            if (bool0)
                            {
                                leadValues.OuterLeadOutLength = 0.0;
                                leadValues.OuterLeadOutArcRadius = 0.0;
                                leadValues.OuterLeadOutArcLength = 0.0;
                            }
                            LeadFormulaOutput? leadFormulaOutput5 = LeadFormulas.Smethod_3(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, double_2, 0.0, isOuter: false, bool0));
                            if (leadFormulaOutput5 != null && leadFormulaOutput5.LeadIn != null)
                            {
                                LeadFormulaOutput? leadFormulaOutput6 = LeadFormulas.Smethod_3(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, double_2, 0.0, isOuter: false, bool0));
                                if (leadFormulaOutput6 != null && leadFormulaOutput6.LeadIn != null)
                                {
                                    leadValues.InnerLeadInAngle = 0.0;
                                    leadValues.InnerLeadInLength = leadFormulaOutput5.LeadIn.Length;
                                    leadValues.InnerLeadInArcRadius = leadFormulaOutput6.LeadIn.Radius;
                                    leadValues.InnerLeadInArcLength = leadFormulaOutput6.LeadIn.Length;
                                    LeadFormulaOutput? leadFormulaOutput7 = LeadFormulas.Smethod_4(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, double_2, 0.0, isOuter: false, bool0));
                                    if (leadFormulaOutput7 != null && leadFormulaOutput7.LeadOut != null)
                                    {
                                        LeadFormulaOutput? leadFormulaOutput8 = LeadFormulas.Smethod_4(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, double_2, 0.0, isOuter: false, bool0));
                                        if (leadFormulaOutput8 != null && leadFormulaOutput8.LeadOut != null)
                                        {
                                            leadValues.InnerLeadOutAngle = 0.0;
                                            leadValues.InnerLeadOutLength = leadFormulaOutput7.LeadOut.Length;
                                            leadValues.InnerLeadOutArcRadius = leadFormulaOutput8.LeadOut.Radius;
                                            leadValues.InnerLeadOutArcLength = leadFormulaOutput8.LeadOut.Length;
                                            if (bool0)
                                            {
                                                leadValues.InnerLeadOutLength = 0.0;
                                                leadValues.InnerLeadOutArcRadius = 0.0;
                                                leadValues.InnerLeadOutArcLength = 0.0;
                                            }
                                            return leadValues;
                                        }
                                        return null;
                                    }
                                    return null;
                                }
                                return null;
                            }
                            return null;
                        }
                        return null;
                    }
                    return null;
                }
                return null;
            }
            return null;
        }
    }
}
