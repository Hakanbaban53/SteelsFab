namespace SteelsCAM.CadCam.Interfaces
{
    public interface IShapeMovement
    {
        void Rotate(double degree, UnitPoint referencePoint);

        void AddOffset(UnitPoint referencePoint);

        void Mirror(double axisForFlip, CommonEnums.eFlipType flipType);
    }
}
