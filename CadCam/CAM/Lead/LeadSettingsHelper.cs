using SteelsFab.CadCam.Shared.Core;
using SteelsFab.Data;

namespace SteelsFab.CadCam.CAM.Lead
{
    internal static class LeadSettingsHelper
    {
        public static LeadValues? GetLeadSettingsFromFormulas(int materialThicknessId, bool isLaser)
        {
            LeadValues leadValues = new();
            double num = (materialThicknessId > 0) ? MaterialThickness.GetOffSetValueforSelectedThicknessId(materialThicknessId).ConvertToDouble() : 1.0;
            double offsetValue = num;
            double leadSize = num;
            if (isLaser)
            {
                offsetValue = LeadFormulas.GetLaserCuttingOffset(isOuterLead: true);
                leadSize = LeadFormulas.GetLaserCuttingOffset(isOuterLead: false);
            }
            LeadFormulaOutput? leadFormulaOutput = LeadFormulas.CreateLeadIn(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, offsetValue, 0.0, isOuter: true, isLaser));
            if (leadFormulaOutput != null && leadFormulaOutput.LeadIn != null)
            {
                LeadFormulaOutput? leadFormulaOutput2 = LeadFormulas.CreateLeadIn(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, offsetValue, 0.0, isOuter: true, isLaser));
                if (leadFormulaOutput2 != null && leadFormulaOutput2.LeadIn != null)
                {
                    leadValues.OuterLeadInAngle = 0.0;
                    leadValues.OuterLeadInLength = leadFormulaOutput.LeadIn.Length;
                    leadValues.OuterLeadInArcRadius = leadFormulaOutput2.LeadIn.Radius;
                    leadValues.OuterLeadInArcLength = leadFormulaOutput2.LeadIn.Length;
                    LeadFormulaOutput? leadFormulaOutput3 = LeadFormulas.CreateLeadOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, offsetValue, 0.0, isOuter: true, isLaser));
                    if (leadFormulaOutput3 != null && leadFormulaOutput3.LeadOut != null)
                    {
                        LeadFormulaOutput? leadFormulaOutput4 = LeadFormulas.CreateLeadOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, offsetValue, 0.0, isOuter: true, isLaser));
                        if (leadFormulaOutput4 != null && leadFormulaOutput4.LeadOut != null)
                        {
                            leadValues.OuterLeadOutAngle = 0.0;
                            leadValues.OuterLeadOutLength = leadFormulaOutput3.LeadOut.Length;
                            leadValues.OuterLeadOutArcRadius = leadFormulaOutput4.LeadOut.Radius;
                            leadValues.OuterLeadOutArcLength = leadFormulaOutput4.LeadOut.Length;
                            if (isLaser)
                            {
                                leadValues.OuterLeadOutLength = 0.0;
                                leadValues.OuterLeadOutArcRadius = 0.0;
                                leadValues.OuterLeadOutArcLength = 0.0;
                            }
                            LeadFormulaOutput? leadFormulaOutput5 = LeadFormulas.CreateLeadIn(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, leadSize, 0.0, isOuter: false, isLaser));
                            if (leadFormulaOutput5 != null && leadFormulaOutput5.LeadIn != null)
                            {
                                LeadFormulaOutput? leadFormulaOutput6 = LeadFormulas.CreateLeadIn(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, leadSize, 0.0, isOuter: false, isLaser));
                                if (leadFormulaOutput6 != null && leadFormulaOutput6.LeadIn != null)
                                {
                                    leadValues.InnerLeadInAngle = 0.0;
                                    leadValues.InnerLeadInLength = leadFormulaOutput5.LeadIn.Length;
                                    leadValues.InnerLeadInArcRadius = leadFormulaOutput6.LeadIn.Radius;
                                    leadValues.InnerLeadInArcLength = leadFormulaOutput6.LeadIn.Length;
                                    LeadFormulaOutput? leadFormulaOutput7 = LeadFormulas.CreateLeadOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, leadSize, 0.0, isOuter: false, isLaser));
                                    if (leadFormulaOutput7 != null && leadFormulaOutput7.LeadOut != null)
                                    {
                                        LeadFormulaOutput? leadFormulaOutput8 = LeadFormulas.CreateLeadOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, leadSize, 0.0, isOuter: false, isLaser));
                                        if (leadFormulaOutput8 != null && leadFormulaOutput8.LeadOut != null)
                                        {
                                            leadValues.InnerLeadOutAngle = 0.0;
                                            leadValues.InnerLeadOutLength = leadFormulaOutput7.LeadOut.Length;
                                            leadValues.InnerLeadOutArcRadius = leadFormulaOutput8.LeadOut.Radius;
                                            leadValues.InnerLeadOutArcLength = leadFormulaOutput8.LeadOut.Length;
                                            if (isLaser)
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
