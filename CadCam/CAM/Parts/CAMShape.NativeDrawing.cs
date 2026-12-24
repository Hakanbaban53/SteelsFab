using SteelsCAM.CadCam.Shared.Core;
using System.Collections.Generic;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using ProtoBuf;

namespace SteelsCAM.CadCam.CAM.Parts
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

        [ProtoMember(8)]
        private string? _DrawingFillColor = TransparentFill;

        [ProtoMember(9)]
        private int mRotation = 1;

        [ProtoMember(10)]
        private double _rotationAngle;

        [ProtoMember(11)]
        private double _RotationAngleAdjusted;

        [ProtoMember(12)]
        private int mShapeIndex = -1;

        [ProtoMember(13)]
        private int mHoleIndex = -1;

        [ProtoMember(14)]
        private int mIDIndex = -1;

        [ProtoMember(15)]
        private string mUniqueID = string.Empty;

        [ProtoMember(16, AsReference = true)]
        public CloseShapeTool? OffsettedPart;

        [ProtoMember(17)]
        private int mGroupId = -1;

        [ProtoMember(18)]
        private int mCommoncutGroupId = DefaultCommonCutGroupId;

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
        [ProtoMember(1, AsReference = true)]
        private CloseShapeTool? mClosedShapeOuterLayer;

        [ProtoMember(2, AsReference = true)]
        private List<CloseShapeTool> mClosedShapeInnerObjects = [];

        [ProtoMember(3, AsReference = true)]
        private List<CloseShapeTool> mMarkingShapes = [];

        [ProtoMember(4, AsReference = true)]
        private List<CloseShapeTool> mOpenShapes = [];

        [ProtoMember(5, AsReference = true)]
        private List<IDrawObject> mCommonCutObjects = [];

        public CloseShapeTool? ClosedShapeOuterLayer
        {
            get => mClosedShapeOuterLayer; set => mClosedShapeOuterLayer = value;
        }

        public CloseShapeTool RequireClosedShapeOuterLayer()
        {
            return ClosedShapeOuterLayer ?? throw new InvalidOperationException("The CAM shape does not have an outer closed shape.");
        }

        public List<CloseShapeTool> ClosedShapeInnerObjects
        {
            get => mClosedShapeInnerObjects; set => mClosedShapeInnerObjects = value;
        }

        public List<CloseShapeTool> MarkingShapes
        {
            get => mMarkingShapes; private set => mMarkingShapes = value;
        }

        public List<CloseShapeTool> OpenShapes
        {
            get => mOpenShapes; private set => mOpenShapes = value;
        }

        public List<IDrawObject> CommonCutObjects
        {
            get => mCommonCutObjects; private set => mCommonCutObjects = value;
        }
    }
}
