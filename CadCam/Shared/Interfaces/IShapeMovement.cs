using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.Shared.Interfaces
{
    internal interface IShapeMovement
    {
        void Rotate(double degree, UnitPoint referencePoint);

        void AddOffset(UnitPoint referencePoint);

        void Mirror(double axisForFlip, CommonEnums.EFlipType flipType);
    }
}
