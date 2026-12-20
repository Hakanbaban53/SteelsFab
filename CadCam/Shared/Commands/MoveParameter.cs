using System.Collections.Generic;

namespace SteelsCAM.CadCam.Command.CommandParameter
{
    public class MoveParameter : ICommandParameter
    {
        public string StatusBarMessage { get; set; }

        public UnitPoint MousePoint { get; set; }

        public List<IDrawObject> Objects { get; set; }
    }
}
