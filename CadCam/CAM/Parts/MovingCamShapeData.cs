using SteelsFab.CadCam.Shared.Core;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal class MovingCamShapeData
    {
        public UnitPoint MovingStartPoint { get; set; }

        public UnitPoint ShadowOffset { get; set; }

        public UnitPoint Offset { get; set; }

        public double RotationAngle { get; set; }

        public UnitPoint ShadowRotationReferencePoint { get; set; }

        public UnitPoint RotationReferencePoint { get; set; }

        public MovingCamShapeData()
        {
            Reset();
        }

        internal void Reset()
        {
            MovingStartPoint = new UnitPoint(0.0, 0.0);
            ClearMovement();
        }

        /// <summary>Moves the start point by the current offset and clears the rest.</summary>
        internal void CommitOffset()
        {
            MovingStartPoint += Offset;
            ClearMovement();
        }

        private void ClearMovement()
        {
            UnitPoint zero = new(0.0, 0.0);
            ShadowOffset = zero;
            Offset = zero;
            RotationAngle = 0.0;
            ShadowRotationReferencePoint = zero;
            RotationReferencePoint = zero;
        }
    }
}
