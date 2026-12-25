using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal enum BevelMode
    {
        [LocalizedDescription("Selected_IdrawObject")]
        SelectIDrawObject,
        [LocalizedDescription("Selected_CloseShape")]
        SelectedCloseShape,
        [LocalizedDescription("Selected_CamShape")]
        SelectedCamShape
    }
}
