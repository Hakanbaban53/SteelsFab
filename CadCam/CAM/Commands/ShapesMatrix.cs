using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsFab.CadCam.CAM.Parts;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ShapesMatrix
    {
        private List<IDrawObject>? commonCutObjects;

        [field: CompilerGenerated]
        public List<ShapesMatrixEntry> ShapesMatrixEntries
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CloseShapeTool? OuterCloseshape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public List<IDrawObject> CommonCutObjects
        {
            get => commonCutObjects ?? throw new UnreachableException("CommonCutObjects has no value."); set => commonCutObjects = value;
        }

        public IEnumerable<CloseShapeTool> InnerCloseShapes => ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects);

        public IEnumerable<CloseShapeTool> MarkingShapes => ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.MarkingShapes);

        public IEnumerable<CloseShapeTool> OpenShapes => ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.OpenShapes);

        public IEnumerable<CommonCutType> CommonCutTypes => ShapesMatrixEntries.Select(shapesMatrixEntry_0 => shapesMatrixEntry_0.CommonCutType);

        [field: CompilerGenerated]
        public string? DrawingFillColor
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        } = string.Empty;

        [field: CompilerGenerated]
        public List<CloseShapeTool> Holes
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<CloseShapeTool> TempHoles
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public List<UnitPoint> GetOriginalShapeLocations => [.. ShapesMatrixEntries.Select(shapesMatrixEntry_0 => new UnitPoint(shapesMatrixEntry_0.AssociatedCloseShape.CurrentLocation.Location))];

        public List<CAMShapeTool> AllCamShapes => [.. ShapesMatrixEntries.Select(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape)];

        public ShapesMatrix()
        {
            ShapesMatrixEntries = [];
            Holes = [];
            TempHoles = [];
        }

        public void AddShapesMatrixEntry(UnitPoint unitPoint0, List<string> list4, CloseShapeTool closeShapeTool1, CAMShapeTool camshapeTool0, CommonCutType commonCutType0, List<string>? list5 = null)
        {
            ShapesMatrixEntries.Add(new ShapesMatrixEntry(unitPoint0, list4, closeShapeTool1, camshapeTool0, commonCutType0, list5));
        }

        public bool CheckIsAllotedCenterPoint(UnitPoint unitPoint0)
        {
            int num = ShapesMatrixEntries.FindIndex(shapesMatrixEntry_0 => shapesMatrixEntry_0.AllotedCenterPoint.EqualsInPrecision(unitPoint0, 0.09));
            return num > -1;
        }

        public bool CheckIsAllotedLocation(UnitPoint unitPoint0)
        {
            int num = GetOriginalShapeLocations.FindIndex(unitPoint_1 => unitPoint_1.EqualsInPrecision(unitPoint0, 0.09));
            return num > -1;
        }

        public bool IsIntersectWithEntries(CloseShapeTool closeShapeTool1)
        {
            System.ArgumentNullException.ThrowIfNull(closeShapeTool1);
            UnitPoint[] ienumerable_ = [.. closeShapeTool1.CloseShapeParam.DrawingObjects.Select(idrawObject_0 =>
            {
                if (idrawObject_0 is LineTool line)
                {
                    LineParameter lineParam = line.LineParam;
                    return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
                }
                return idrawObject_0 is CurveTool curveTool
                    ? curveTool.CurveParam.ArcCenter
                    : (idrawObject_0 is ArcTool arcTool) ? arcTool.ArcParam.ArcCenter : idrawObject_0.GetPolylinePoints(isAllPoints: false).Last();
            })];
            return IsIntersectWithEntries(ienumerable_);
        }

        public bool IsIntersectWithEntries(IEnumerable<UnitPoint> ienumerable0)
        {
            return ShapesMatrixEntries.Select(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()).Any(closeShapeTool_0 => ienumerable0.Any(unitPoint_0 => !closeShapeTool_0.IsPointOn(unitPoint_0, bool0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0)));
        }

    }
}
