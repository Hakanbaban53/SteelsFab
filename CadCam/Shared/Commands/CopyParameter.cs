using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.Commands
{
    public class CopyParameter : BaseCommandParameter
    {

        public string? StatusBarMessage { get; set; }

        public UnitPoint MousePoint { get; set; }

        public List<IDrawObject>? Objects { get; set; }
    }
}
