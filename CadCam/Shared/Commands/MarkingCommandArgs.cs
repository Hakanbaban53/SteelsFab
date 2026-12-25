using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.DrawingDialogs;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Commands
{
    internal class MarkingCommandArgs
    {
        public bool IsCAD { get; set; }

        public OperationType CurrentOperationType { get; set; }

        public double SelectedMarkingValue { get; set; }

        public MarkingOptions SelectedMarkingOption { get; set; }

        public bool IsOverWrite { get; set; }

        public required List<IDrawObject> ShapesToPerformMarking { get; set; }
    }
}
