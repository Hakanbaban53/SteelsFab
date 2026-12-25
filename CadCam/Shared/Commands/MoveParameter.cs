using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class MoveParameter : ICommandParameter
    {
        public string? StatusBarMessage { get; set; }

        public UnitPoint MousePoint { get; set; }

        public List<IDrawObject>? Objects { get; set; }
    }
}
