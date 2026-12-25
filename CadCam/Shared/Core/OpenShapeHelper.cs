using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class OpenShapeHelper
    {
        public static List<CloseShapeTool> GetOpenShapes(List<IDrawObject> shapes)
        {
            shapes = [.. shapes.Where(drawObject => drawObject.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)];
            List<CloseShapeTool> connectedShapes = MarkingHelper.GetConnectedShapes(shapes, CommonConstants.CheckCloseShapeTolerance);
            connectedShapes.ForEach(shape =>
            {
                shape.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
            });
            return connectedShapes;
        }

        public static List<CloseShapeTool> GetOpenCloseShapes(IReadOnlyList<IDrawObject> shapes)
        {
            List<CloseShapeTool> connectedShapes = MarkingHelper.GetConnectedShapes(shapes, CommonConstants.CheckCloseShapeTolerance);
            if (connectedShapes.IsNullOrEmpty())
            {
                return [];
            }
            connectedShapes.ForEach(shape =>
            {
                shape.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
            });
            return connectedShapes;
        }

        public static List<CloseShapeTool>? GetOpenShapesForPointTool(IReadOnlyList<CloseShapeTool> shapes)
        {
            if (shapes.IsNullOrEmpty())
            {
                return null;
            }
            List<CloseShapeTool> matches = [];
            foreach (CloseShapeTool shape in shapes)
            {
                if (shape.CloseShapeParam.DrawingObjects.Count == 1)
                {
                    IDrawObject drawObject = shape.CloseShapeParam.DrawingObjects[0];
                    if (IsPointCircle(drawObject))
                    {
                        matches.Add(shape);
                    }
                }
            }
            return matches;
        }

        public static List<CloseShapeTool>? GetOpenShapesWithoutPointTool(IReadOnlyList<CloseShapeTool> shapes)
        {
            if (shapes.IsNullOrEmpty())
            {
                return null;
            }
            List<CloseShapeTool> matches = [.. shapes];
            for (int i = 0; i < matches.Count; i++)
            {
                CloseShapeTool closeShapeTool = matches[i];
                if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1)
                {
                    IDrawObject drawObject = closeShapeTool.CloseShapeParam.DrawingObjects[0];
                    if (IsPointCircle(drawObject))
                    {
                        matches.RemoveAt(i);
                        i--;
                    }
                }
            }
            return matches;
        }

        private static bool IsPointCircle(IDrawObject drawObject)
        {
            return drawObject.ObjectTypePresentingFor == CommonEnums.EShape.Point && drawObject.ObjectType == CommonEnums.EShape.Circle;
        }

    }
}
