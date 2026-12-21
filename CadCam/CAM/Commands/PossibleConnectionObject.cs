namespace SteelsCAM.CadCam.Command
{
    public class PossibleConnectionObject(IDrawObject idrawObject0, UnitPoint unitPoint0)
    {
        public IDrawObject DrawObject { get; set; } = idrawObject0;

        public UnitPoint IntersectingPoint { get; set; } = unitPoint0;
    }
}
