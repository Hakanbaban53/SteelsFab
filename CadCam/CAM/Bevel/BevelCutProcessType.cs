using System;
using System.ComponentModel;

namespace SteelsCAM.CadCam.CAM.Bevel
{
    [Serializable]
    [DefaultValue(FewPiercing)]
    internal enum BevelCutProcessType
    {
        FewPiercing,
        OnePiercing
    }
}
