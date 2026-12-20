namespace SteelsCAM.CadCam.Command
{
    public class PossibleConnectionObject(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
    {
        public IDrawObject DrawObject = idrawObject_0;

        public UnitPoint IntersectingPoint = unitPoint_0;
    }
}
