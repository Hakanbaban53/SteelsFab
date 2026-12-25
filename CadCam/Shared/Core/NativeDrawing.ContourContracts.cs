using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.CAM.Lead;
using SteelsFab.CadCam.Shared.Graphics.Geometry;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.Core
{
    [ProtoContract(SkipConstructor = true)]
    internal partial class JoinTool : IDrawObject
    {
        [ProtoMember(2)]
        private bool mIsCogAreaPositive = true;

        [ProtoMember(3)]
        private UnitPoint _geometryOffset = new(0.0, 0.0);

        [ProtoMember(4)]
        private UnitPoint mOffset;

        [ProtoMember(5)]
        private UnitPoint mFirstShapePoint = UnitPoint.Null;

        public UnitPoint GeometryOffset
        {
            get => _geometryOffset; set => _geometryOffset = value;
        }
    }

    [ProtoContract]
    internal partial class JointToolParameter : IShapeParameter
    {
        [field: ProtoMember(1, AsReference = true)]
        [LegacyName("mDrawingObjects")]
        public List<IDrawObject> DrawingObjects { get; set; } = [];
    }

    [ProtoContract(SkipConstructor = true)]
    internal partial class CloseShapeTool : IDrawObject
    {
        [ProtoMember(2)]
        public bool mIsTopBevelDirty;

        [ProtoMember(3)]
        public bool mIsBottomBevelDirty;

        [ProtoMember(4, AsReference = true)]
        private CloseShapeTool? mTopBevelCloseShape;

        [ProtoMember(5, AsReference = true)]
        private CloseShapeTool? mBottomBevelCloseShape;

        [ProtoMember(6)]
        internal RectangleF StoredLocation { get; set; } = RectangleF.Null;

        [ProtoMember(9)]
        private bool mIsCogAreaPositive = true;

        [ProtoMember(10)]
        private UnitPoint _geometryOffset = new(0.0, 0.0);

        [ProtoMember(11)]
        private UnitPoint mOffset;

        [ProtoMember(12)]
        private UnitPoint mFirstShapePoint = UnitPoint.Null;

        [ProtoMember(13)]
        private readonly short IsCircleFlag = -1;

        [ProtoMember(14)]
        private bool mIsCircle;

        [ProtoMember(7, AsReference = true)]
        public CloseShapeTool? OffsettedInner { get; set; }

        [ProtoMember(17)]
        public double RotationAngle { get; set; }

        [field: ProtoMember(18)]
        [LegacyName("mCloseShapeCuttingSequence")]
        public CloseShapeCuttingSequence? CloseShapeCuttingSequence { get; set; }

        public UnitPoint GeometryOffset
        {
            get => _geometryOffset; set => _geometryOffset = value;
        }
    }

    [ProtoContract]
    internal partial class CloseShapeParameter : IShapeParameter
    {
        [ProtoMember(2, AsReference = true)]
        public List<CloseShapeTool>? MarkingMappingShapes { get; set; }

        [field: ProtoMember(1, AsReference = true)]
        [LegacyName("mlstDrawingObjects")]
        public List<IDrawObject> DrawingObjects { get; set; } = [];
    }
}
