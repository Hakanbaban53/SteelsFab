using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam.Command
{
    public class ShapesMatrix
    {
        [CompilerGenerated]
        private sealed class Class1913
        {
            private sealed class Class1914
            {

                public CloseShapeTool closeShapeTool_0;

                public bool method_0(UnitPoint unitPoint_0)
                {
                    return !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0);
                }
            }

            public IEnumerable<UnitPoint> ienumerable_0;

            public bool method_0(CloseShapeTool closeShapeTool_0)
            {
                return ienumerable_0.Any(unitPoint_0 => !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0));
            }
        }

        [field: CompilerGenerated]
        public List<ShapesMatrixEntry> ShapesMatrixEntries
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public CloseShapeTool OuterCloseshape
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        [field: CompilerGenerated]
        public List<IDrawObject> CommonCutObjects
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

        public IEnumerable<CloseShapeTool> InnerCloseShapes => ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeInnerObjects);

        public IEnumerable<CloseShapeTool> MarkingShapes => ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.MarkingShapes);

        public IEnumerable<CloseShapeTool> OpenShapes => ShapesMatrixEntries.SelectMany(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.OpenShapes);

        public IEnumerable<CommonCutType> CommonCutTypes => ShapesMatrixEntries.Select(shapesMatrixEntry_0 => shapesMatrixEntry_0.CommonCutType);

        [field: CompilerGenerated]
        public string DrawingFillColor
        {
            [CompilerGenerated]
            get; [CompilerGenerated]
            set;
        }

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

        public void AddShapesMatrixEntry(UnitPoint unitPoint_0, List<string> list_4, CloseShapeTool closeShapeTool_1, CAMShapeTool camshapeTool_0, CommonCutType commonCutType_0, List<string> list_5 = null)
        {
            ShapesMatrixEntries.Add(new ShapesMatrixEntry(unitPoint_0, list_4, closeShapeTool_1, camshapeTool_0, commonCutType_0, list_5));
        }

        public bool CheckIsAllotedCenterPoint(UnitPoint unitPoint_0)
        {
            int num = ShapesMatrixEntries.FindIndex(shapesMatrixEntry_0 => shapesMatrixEntry_0.AllotedCenterPoint.EqualsInPrecision(unitPoint_0, 0.09));
            return num > -1;
        }

        public bool CheckIsAllotedLocation(UnitPoint unitPoint_0)
        {
            int num = GetOriginalShapeLocations.FindIndex(unitPoint_1 => unitPoint_1.EqualsInPrecision(unitPoint_0, 0.09));
            return num > -1;
        }

        public bool IsIntersectWithEntries(CloseShapeTool closeShapeTool_1)
        {
            UnitPoint[] ienumerable_ = [.. closeShapeTool_1.CloseShapeParam.DrawingObjects.Select(idrawObject_0 =>
            {
                if (idrawObject_0 is LineTool)
                {
                    LineParameter lineParam = (idrawObject_0 as LineTool).LineParam;
                    return LineHelper.LineMidpointWhole(lineParam.StartPoint, lineParam.EndPoint);
                }
                return idrawObject_0 is CurveTool
                    ? (idrawObject_0 as CurveTool).CurveParam.ArcCenter
                    : (idrawObject_0 is ArcTool) ? (idrawObject_0 as ArcTool).ArcParam.ArcCenter : idrawObject_0.GetPolylinePoints(isAllPoints: false).Last();
            })];
            return IsIntersectWithEntries(ienumerable_);
        }

        public bool IsIntersectWithEntries(IEnumerable<UnitPoint> ienumerable_0)
        {
            return ShapesMatrixEntries.Select(shapesMatrixEntry_0 => shapesMatrixEntry_0.AssociatedCamShape.CAMShapeParam.ClosedShapeOuterLayer).Any(closeShapeTool_0 => ienumerable_0.Any(unitPoint_0 => !closeShapeTool_0.IsPointOn(unitPoint_0, bool_0: false, 0.1) && closeShapeTool_0.IsPointInside(unitPoint_0)));
        }

    }
}
