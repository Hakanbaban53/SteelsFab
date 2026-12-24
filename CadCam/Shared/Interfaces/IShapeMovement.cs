using SteelsCAM.CadCam.Shared.Core;

namespace SteelsCAM.CadCam.Shared.Interfaces
{
    internal interface IShapeMovement
    {
        void Rotate(double degree, UnitPoint referencePoint);

        void AddOffset(UnitPoint referencePoint);

        void Mirror(double axisForFlip, CommonEnums.eFlipType flipType);
    }
}
