namespace SteelsCAM.CadCam.Command
{
    public class PossibleConnectionObject
    {
        public IDrawObject DrawObject;

        public UnitPoint IntersectingPoint;

        public PossibleConnectionObject(IDrawObject idrawObject_0, UnitPoint unitPoint_0)
        {
            DrawObject = idrawObject_0;
            IntersectingPoint = unitPoint_0;
        }
    }
}
