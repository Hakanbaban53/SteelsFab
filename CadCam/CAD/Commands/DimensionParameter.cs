namespace SteelsCAM.CadCam.Command
{
    public class DimensionParameter : BaseCommandParameter
    {
        public UnitPoint Point1 { get; set; }

        public UnitPoint Point2 { get; set; }

        public IDrawObject Object1 { get; set; }

        public IDrawObject Object2 { get; set; }

        public CommandEnums.CommandType DimensionType { get; set; }
    }
}
