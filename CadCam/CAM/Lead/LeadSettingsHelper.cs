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
                LeadFormulaOutput? otherLeadFormulaOutput = LeadFormulas.CreateLeadIn(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, offsetValue, 0.0, isOuter: true, isLaser));
                if (otherLeadFormulaOutput != null && otherLeadFormulaOutput.LeadIn != null)
                {
                    leadValues.OuterLeadInAngle = 0.0;
                    leadValues.OuterLeadInLength = leadFormulaOutput.LeadIn.Length;
                    leadValues.OuterLeadInArcRadius = otherLeadFormulaOutput.LeadIn.Radius;
                    leadValues.OuterLeadInArcLength = otherLeadFormulaOutput.LeadIn.Length;
                    LeadFormulaOutput? secondLeadFormulaOutput = LeadFormulas.CreateLeadOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, offsetValue, 0.0, isOuter: true, isLaser));
                    if (secondLeadFormulaOutput != null && secondLeadFormulaOutput.LeadOut != null)
                    {
                        LeadFormulaOutput? thirdLeadFormulaOutput = LeadFormulas.CreateLeadOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, offsetValue, 0.0, isOuter: true, isLaser));
                        if (thirdLeadFormulaOutput != null && thirdLeadFormulaOutput.LeadOut != null)
                        {
                            leadValues.OuterLeadOutAngle = 0.0;
                            leadValues.OuterLeadOutLength = secondLeadFormulaOutput.LeadOut.Length;
                            leadValues.OuterLeadOutArcRadius = thirdLeadFormulaOutput.LeadOut.Radius;
                            leadValues.OuterLeadOutArcLength = thirdLeadFormulaOutput.LeadOut.Length;
                            if (isLaser)
                            {
                                leadValues.OuterLeadOutLength = 0.0;
                                leadValues.OuterLeadOutArcRadius = 0.0;
                                leadValues.OuterLeadOutArcLength = 0.0;
                            }
                            LeadFormulaOutput? fourthLeadFormulaOutput = LeadFormulas.CreateLeadIn(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, leadSize, 0.0, isOuter: false, isLaser));
                            if (fourthLeadFormulaOutput != null && fourthLeadFormulaOutput.LeadIn != null)
                            {
                                LeadFormulaOutput? fifthLeadFormulaOutput = LeadFormulas.CreateLeadIn(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, leadSize, 0.0, isOuter: false, isLaser));
                                if (fifthLeadFormulaOutput != null && fifthLeadFormulaOutput.LeadIn != null)
                                {
                                    leadValues.InnerLeadInAngle = 0.0;
                                    leadValues.InnerLeadInLength = fourthLeadFormulaOutput.LeadIn.Length;
                                    leadValues.InnerLeadInArcRadius = fifthLeadFormulaOutput.LeadIn.Radius;
                                    leadValues.InnerLeadInArcLength = fifthLeadFormulaOutput.LeadIn.Length;
                                    LeadFormulaOutput? sixthLeadFormulaOutput = LeadFormulas.CreateLeadOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyLine, leadSize, 0.0, isOuter: false, isLaser));
                                    if (sixthLeadFormulaOutput != null && sixthLeadFormulaOutput.LeadOut != null)
                                    {
                                        LeadFormulaOutput? seventhLeadFormulaOutput = LeadFormulas.CreateLeadOut(new LeadFormulaInput(CommonEnums.LeadFormulaType.OnlyArc, leadSize, 0.0, isOuter: false, isLaser));
                                        if (seventhLeadFormulaOutput != null && seventhLeadFormulaOutput.LeadOut != null)
                                        {
                                            leadValues.InnerLeadOutAngle = 0.0;
                                            leadValues.InnerLeadOutLength = sixthLeadFormulaOutput.LeadOut.Length;
                                            leadValues.InnerLeadOutArcRadius = seventhLeadFormulaOutput.LeadOut.Radius;
                                            leadValues.InnerLeadOutArcLength = seventhLeadFormulaOutput.LeadOut.Length;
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
