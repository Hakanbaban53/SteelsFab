using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam
{
    public class LeadSettingsHelper
    {
        public static LeadValues GetLeadSettingsFromFormulas(int int_0, bool bool_0)
        {
            LeadValues leadValues = new();
            MaterialThickness materialThickness = new();
            double num = (int_0 > 0) ? materialThickness.GetOffSetValueforSelectedThicknessId(int_0).ConvertToDouble() : 1.0;
            double double_ = num;
            double double_2 = num;
            if (bool_0)
            {
                double_ = Class208.smethod_2(bool_0: true);
                double_2 = Class208.smethod_2(bool_0: false);
            }
            LeadFormulaOutput leadFormulaOutput = Class208.smethod_3(new Class209(CommonEnums.LeadFormulaType.OnlyLine, double_, 0.0, bool_2: true, bool_0));
            if (leadFormulaOutput != null && leadFormulaOutput.LeadIn != null)
            {
                LeadFormulaOutput leadFormulaOutput2 = Class208.smethod_3(new Class209(CommonEnums.LeadFormulaType.OnlyArc, double_, 0.0, bool_2: true, bool_0));
                if (leadFormulaOutput2 != null && leadFormulaOutput2.LeadIn != null)
                {
                    leadValues.OuterLeadInAngle = 0.0;
                    leadValues.OuterLeadInLength = leadFormulaOutput.LeadIn.Length;
                    leadValues.OuterLeadInArcRadius = leadFormulaOutput2.LeadIn.Radius;
                    leadValues.OuterLeadInArcLength = leadFormulaOutput2.LeadIn.Length;
                    LeadFormulaOutput leadFormulaOutput3 = Class208.smethod_4(new Class209(CommonEnums.LeadFormulaType.OnlyLine, double_, 0.0, bool_2: true, bool_0));
                    if (leadFormulaOutput3 != null && leadFormulaOutput3.LeadOut != null)
                    {
                        LeadFormulaOutput leadFormulaOutput4 = Class208.smethod_4(new Class209(CommonEnums.LeadFormulaType.OnlyArc, double_, 0.0, bool_2: true, bool_0));
                        if (leadFormulaOutput4 != null && leadFormulaOutput4.LeadOut != null)
                        {
                            leadValues.OuterLeadOutAngle = 0.0;
                            leadValues.OuterLeadOutLength = leadFormulaOutput3.LeadOut.Length;
                            leadValues.OuterLeadOutArcRadius = leadFormulaOutput4.LeadOut.Radius;
                            leadValues.OuterLeadOutArcLength = leadFormulaOutput4.LeadOut.Length;
                            if (bool_0)
                            {
                                leadValues.OuterLeadOutLength = 0.0;
                                leadValues.OuterLeadOutArcRadius = 0.0;
                                leadValues.OuterLeadOutArcLength = 0.0;
                            }
                            LeadFormulaOutput leadFormulaOutput5 = Class208.smethod_3(new Class209(CommonEnums.LeadFormulaType.OnlyLine, double_2, 0.0, bool_2: false, bool_0));
                            if (leadFormulaOutput5 != null && leadFormulaOutput5.LeadIn != null)
                            {
                                LeadFormulaOutput leadFormulaOutput6 = Class208.smethod_3(new Class209(CommonEnums.LeadFormulaType.OnlyArc, double_2, 0.0, bool_2: false, bool_0));
                                if (leadFormulaOutput6 != null && leadFormulaOutput6.LeadIn != null)
                                {
                                    leadValues.InnerLeadInAngle = 0.0;
                                    leadValues.InnerLeadInLength = leadFormulaOutput5.LeadIn.Length;
                                    leadValues.InnerLeadInArcRadius = leadFormulaOutput6.LeadIn.Radius;
                                    leadValues.InnerLeadInArcLength = leadFormulaOutput6.LeadIn.Length;
                                    LeadFormulaOutput leadFormulaOutput7 = Class208.smethod_4(new Class209(CommonEnums.LeadFormulaType.OnlyLine, double_2, 0.0, bool_2: false, bool_0));
                                    if (leadFormulaOutput7 != null && leadFormulaOutput7.LeadOut != null)
                                    {
                                        LeadFormulaOutput leadFormulaOutput8 = Class208.smethod_4(new Class209(CommonEnums.LeadFormulaType.OnlyArc, double_2, 0.0, bool_2: false, bool_0));
                                        if (leadFormulaOutput8 != null && leadFormulaOutput8.LeadOut != null)
                                        {
                                            leadValues.InnerLeadOutAngle = 0.0;
                                            leadValues.InnerLeadOutLength = leadFormulaOutput7.LeadOut.Length;
                                            leadValues.InnerLeadOutArcRadius = leadFormulaOutput8.LeadOut.Radius;
                                            leadValues.InnerLeadOutArcLength = leadFormulaOutput8.LeadOut.Length;
                                            if (bool_0)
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
