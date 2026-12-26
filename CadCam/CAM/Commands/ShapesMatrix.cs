using SteelsFab.CadCam.Shared.Core;
using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using SteelsFab.CadCam.CAM.Parts;

namespace SteelsFab.CadCam.CAM.Commands
{
    internal class ShapesMatrix
    {
        private List<IDrawObject>? commonCutObjects;

        public List<ShapesMatrixEntry> ShapesMatrixEntries { get; set; }

        public CloseShapeTool? OuterCloseshape { get; set; }

        public List<IDrawObject> CommonCutObjects
        {
            get => commonCutObjects ?? throw new UnreachableException("CommonCutObjects has no value."); set => commonCutObjects = value;
        }

        public IEnumerable<CloseShapeTool> InnerCloseShapes => ShapesMatrixEntries.SelectMany(shapesMatrixEntry => shapesMatrixEntry.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects);

        public IEnumerable<CloseShapeTool> MarkingShapes => ShapesMatrixEntries.SelectMany(shapesMatrixEntry => shapesMatrixEntry.AssociatedCamShape.CAMShapeParam.MarkingShapes);

        public IEnumerable<CloseShapeTool> OpenShapes => ShapesMatrixEntries.SelectMany(shapesMatrixEntry => shapesMatrixEntry.AssociatedCamShape.CAMShapeParam.OpenShapes);

        public IEnumerable<CommonCutType> CommonCutTypes => ShapesMatrixEntries.Select(shapesMatrixEntry => shapesMatrixEntry.CommonCutType);

        public string? DrawingFillColor { get; set; } = string.Empty;

        public List<CloseShapeTool> Holes { get; set; }

        public List<CloseShapeTool> TempHoles { get; set; }

        public List<UnitPoint> GetOriginalShapeLocations => [.. ShapesMatrixEntries.Select(shapesMatrixEntry => new UnitPoint(shapesMatrixEntry.AssociatedCloseShape.CurrentLocation.Location))];

        public List<CAMShapeTool> AllCamShapes => [.. ShapesMatrixEntries.Select(shapesMatrixEntry => shapesMatrixEntry.AssociatedCamShape)];

        public ShapesMatrix()
        {
            ShapesMatrixEntries = [];
            Holes = [];
            TempHoles = [];
        }

        public void AddShapesMatrixEntry(UnitPoint unitPoint, List<string> sameLineIds, CloseShapeTool closeShape, CAMShapeTool camshapeTool0, CommonCutType commonCutType0, List<string>? intesectedEdgesIds = null)
        {
            ShapesMatrixEntries.Add(new ShapesMatrixEntry(unitPoint, sameLineIds, closeShape, camshapeTool0, commonCutType0, intesectedEdgesIds));
        }

        public bool CheckIsAllotedCenterPoint(UnitPoint unitPoint)
        {
            int num = ShapesMatrixEntries.FindIndex(shapesMatrixEntry => shapesMatrixEntry.AllotedCenterPoint.EqualsInPrecision(unitPoint, 0.09));
            return num > -1;
        }

        public bool CheckIsAllotedLocation(UnitPoint secondUnitPoint)
        {
            int num = GetOriginalShapeLocations.FindIndex(unitPoint => unitPoint.EqualsInPrecision(secondUnitPoint, 0.09));
            return num > -1;
        }

        public bool IsIntersectWithEntries(CloseShapeTool closeShape)
        {
            System.ArgumentNullException.ThrowIfNull(closeShape);
            UnitPoint[] points3 = [.. closeShape.CloseShapeParam.DrawingObjects.Select(drawObject =>
            {
                if (drawObject is LineTool line)
                {
                    LineParameter lineParam = line.LineParam;
                    return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
                }
                return drawObject is CurveTool curveTool
                    ? curveTool.CurveParam.ArcCenter
                    : (drawObject is ArcTool arcTool) ? arcTool.ArcParam.ArcCenter : drawObject.GetPolylinePoints(isAllPoints: false).Last();
            })];
            return IsIntersectWithEntries(points3);
        }

        public bool IsIntersectWithEntries(IEnumerable<UnitPoint> ienumerable0)
        {
            return ShapesMatrixEntries.Select(shapesMatrixEntry => shapesMatrixEntry.AssociatedCamShape.CAMShapeParam.RequireClosedShapeOuterLayer()).Any(closeShape => ienumerable0.Any(unitPoint => !closeShape.IsPointOn(unitPoint, isAllPoints: false, 0.1) && closeShape.IsPointInside(unitPoint)));
        }

    }
}
