using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsCAM.CadCam.Shared.Commands
{
    internal class MoveParameter : ICommandParameter
    {
        public string? StatusBarMessage { get; set; }

        public UnitPoint MousePoint { get; set; }

        public List<IDrawObject>? Objects { get; set; }
    }
}
