using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace SteelsFab.CadCam.CAM.Parts
{
    internal partial class CAMShapeTool : IDrawObject
    {
        internal const int DefaultCommonCutGroupId = 0;
        internal const string TransparentFill = "#00FFFFFF";

        private string? _shapeName = string.Empty;

#pragma warning disable CS0414 // Persisted by the compiled drawing-contract accessors.
        internal bool isDirty = true;
#pragma warning restore CS0414

        private UnitPoint _drawingOffset = new(0.0, 0.0);

        public bool IsShadowShape;

        public bool IsEditShape;
        private double _rotationAngle;

        private double _RotationAngleAdjusted;
        public CloseShapeTool? OffsettedPart;

        public object? Data { get; set; }

        public bool NeedToPreviewBevel { get; set; }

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

    internal partial class CAMShapeParameter : IShapeParameter
    {
        public CloseShapeTool? ClosedShapeOuterLayer { get; set; }

        public CloseShapeTool RequireClosedShapeOuterLayer()
        {
            return ClosedShapeOuterLayer ?? throw new InvalidOperationException("The CAM shape does not have an outer closed shape.");
        }

        public List<CloseShapeTool> ClosedShapeInnerObjects { get; set; } = [];

        public List<CloseShapeTool> MarkingShapes { get; private set; } = [];

        public List<CloseShapeTool> OpenShapes { get; private set; } = [];

        public List<IDrawObject> CommonCutObjects { get; private set; } = [];
    }
}
