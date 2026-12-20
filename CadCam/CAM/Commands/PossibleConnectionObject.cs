namespace SteelsCAM.CadCam.Command
{
    public class PossibleConnectionObject(IDrawObject idrawObject0, UnitPoint unitPoint0)
    {
        public IDrawObject DrawObject = idrawObject0;

        public UnitPoint IntersectingPoint = unitPoint0;
    }
}
