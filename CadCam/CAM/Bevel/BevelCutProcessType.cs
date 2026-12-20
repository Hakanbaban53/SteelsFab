using System;
using System.ComponentModel;

namespace SteelsCAM.CadCam
{
    [Serializable]
    [DefaultValue(FewPiercing)]
    public enum BevelCutProcessType
    {
        FewPiercing,
        OnePiercing
    }
}
