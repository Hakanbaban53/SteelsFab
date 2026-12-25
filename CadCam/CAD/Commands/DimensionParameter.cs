using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.Commands;
namespace SteelsFab.CadCam.CAD.Commands
{
    internal class DimensionParameter : BaseCommandParameter
    {
        public UnitPoint Point1 { get; set; }

        public UnitPoint Point2 { get; set; }

        public IDrawObject? Object1 { get; set; }

        public IDrawObject? Object2 { get; set; }

        public CommandEnums.CommandType DimensionType { get; set; }
    }
}
