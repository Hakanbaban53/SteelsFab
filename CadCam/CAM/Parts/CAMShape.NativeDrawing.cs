using SteelsFab.CadCam.Shared.ImportExport;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using ProtoBuf;

namespace SteelsFab.CadCam.CAM.Parts
{
    [ProtoContract]
    internal partial class CAMShapeTool : IDrawObject
    {
        internal const int DefaultCommonCutGroupId = 0;
        internal const string TransparentFill = "#00FFFFFF";

        [ProtoMember(3)]
        private string? _shapeName = string.Empty;

#pragma warning disable CS0414 // Written to and read back by protobuf-net only.
        [ProtoMember(4)]
        internal bool isDirty = true;
#pragma warning restore CS0414

        [ProtoMember(5)]
        private UnitPoint _drawingOffset = new(0.0, 0.0);

        [ProtoMember(6)]
        public bool IsShadowShape;

        [ProtoMember(7)]
        public bool IsEditShape;
        [ProtoMember(10)]
        private double _rotationAngle;

        [ProtoMember(11)]
        private double _RotationAngleAdjusted;
        [ProtoMember(16, AsReference = true)]
        public CloseShapeTool? OffsettedPart;

        [ProtoMember(1, AsReference = true, DynamicType = true)]
        public object? Data { get; set; }

        [ProtoMember(2)]
        public bool NeedToPreviewBevel { get; set; }

        [ProtoMember(19, AsReference = true)]
        public CAMShapeParameter CAMShapeParam
        {
            get
            {
                ShapeParam ??= new CAMShapeParameter();
                return (CAMShapeParameter)ShapeParam;
            }
        }

        [AllowNull]
        public string ShapeName
        {
            get
            {
                if (string.IsNullOrEmpty(_shapeName) && !string.IsNullOrEmpty(Data as string))
                {
                    _shapeName = Path.GetFileNameWithoutExtension(Data as string) ?? string.Empty;
                }
                return _shapeName ?? string.Empty;
            }

            set => _shapeName = value;
        }
    }

    [ProtoContract]
    internal partial class CAMShapeParameter : IShapeParameter
    {
        [field: ProtoMember(1, AsReference = true)]
        [LegacyName("mClosedShapeOuterLayer")]
        public CloseShapeTool? ClosedShapeOuterLayer { get; set; }

        public CloseShapeTool RequireClosedShapeOuterLayer()
        {
            return ClosedShapeOuterLayer ?? throw new InvalidOperationException("The CAM shape does not have an outer closed shape.");
        }

        [field: ProtoMember(2, AsReference = true)]
        [LegacyName("mClosedShapeInnerObjects")]
        public List<CloseShapeTool> ClosedShapeInnerObjects { get; set; } = [];

        [field: ProtoMember(3, AsReference = true)]
        [LegacyName("mMarkingShapes")]
        public List<CloseShapeTool> MarkingShapes { get; private set; } = [];

        [field: ProtoMember(4, AsReference = true)]
        [LegacyName("mOpenShapes")]
        public List<CloseShapeTool> OpenShapes { get; private set; } = [];

        [field: ProtoMember(5, AsReference = true)]
        [LegacyName("mCommonCutObjects")]
        public List<IDrawObject> CommonCutObjects { get; private set; } = [];
    }
}
