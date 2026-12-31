using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;

namespace SteelsFab.CadCam.Shared.Core
{
    internal partial class JoinTool : IDrawObject
    {
        private bool mIsCogAreaPositive = true;

        private UnitPoint _geometryOffset = new(0.0, 0.0);

        private UnitPoint mOffset;

        private UnitPoint mFirstShapePoint = UnitPoint.Null;

        public UnitPoint GeometryOffset
        {
            get => _geometryOffset; set => _geometryOffset = value;
        }
    }

    internal partial class JointToolParameter : IShapeParameter
    {
        public List<IDrawObject> DrawingObjects { get; set; } = [];
    }

    internal partial class CloseShapeTool : IDrawObject
    {
        public bool mIsTopBevelDirty;

        public bool mIsBottomBevelDirty;

        private CloseShapeTool? mTopBevelCloseShape;

        private CloseShapeTool? mBottomBevelCloseShape;

        internal RectangleF StoredLocation { get; set; } = RectangleF.Null;

        private bool mIsCogAreaPositive = true;

        private UnitPoint _geometryOffset = new(0.0, 0.0);

        private UnitPoint mOffset;

        private UnitPoint mFirstShapePoint = UnitPoint.Null;

        private readonly short IsCircleFlag = -1;

        private bool mIsCircle;

        public CloseShapeTool? OffsettedInner { get; set; }

        public double RotationAngle { get; set; }

        public CloseShapeCuttingSequence? CloseShapeCuttingSequence { get; set; }

        public UnitPoint GeometryOffset
        {
            get => _geometryOffset; set => _geometryOffset = value;
        }
    }

    internal partial class CloseShapeParameter : IShapeParameter
    {
        public List<CloseShapeTool>? MarkingMappingShapes { get; set; }

        public List<IDrawObject> DrawingObjects { get; set; } = [];
    }
}
