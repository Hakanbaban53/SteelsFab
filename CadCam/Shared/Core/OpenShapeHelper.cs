using SteelsFab.CadCam.Shared.ShapeHelpers;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.Core
{
    internal static class OpenShapeHelper
    {
        public static List<CloseShapeTool> GetOpenShapes(List<IDrawObject> list0)
        {
            list0 = [.. list0.Where(idrawObject_0 => idrawObject_0.OperationMode.Mode == CommonEnums.EOperationMode.OpenShape)];
            List<CloseShapeTool> connectedShapes = MarkingHelper.GetConnectedShapes(list0, CommonConstants.CheckCloseShapeTolerance);
            connectedShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
            });
            return connectedShapes;
        }

        public static List<CloseShapeTool> GetOpenCloseShapes(IReadOnlyList<IDrawObject> list0)
        {
            List<CloseShapeTool> connectedShapes = MarkingHelper.GetConnectedShapes(list0, CommonConstants.CheckCloseShapeTolerance);
            if (connectedShapes.IsNullOrEmpty())
            {
                return [];
            }
            connectedShapes.ForEach(closeShapeTool_0 =>
            {
                closeShapeTool_0.OperationMode.Mode = CommonEnums.EOperationMode.OpenShape;
            });
            return connectedShapes;
        }

        public static List<CloseShapeTool>? GetOpenShapesForPointTool(IReadOnlyList<CloseShapeTool> list0)
        {
            if (list0.IsNullOrEmpty())
            {
                return null;
            }
            List<CloseShapeTool> list = [];
            foreach (CloseShapeTool item in list0)
            {
                if (item.CloseShapeParam.DrawingObjects.Count == 1)
                {
                    IDrawObject idrawObject_ = item.CloseShapeParam.DrawingObjects[0];
                    if (Smethod0(idrawObject_))
                    {
                        list.Add(item);
                    }
                }
            }
            return list;
        }

        public static List<CloseShapeTool>? GetOpenShapesWithoutPointTool(IReadOnlyList<CloseShapeTool> list0)
        {
            if (list0.IsNullOrEmpty())
            {
                return null;
            }
            List<CloseShapeTool> list = [.. list0];
            for (int i = 0; i < list.Count; i++)
            {
                CloseShapeTool closeShapeTool = list[i];
                if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1)
                {
                    IDrawObject idrawObject_ = closeShapeTool.CloseShapeParam.DrawingObjects[0];
                    if (Smethod0(idrawObject_))
                    {
                        list.RemoveAt(i);
                        i--;
                    }
                }
            }
            return list;
        }

        private static bool Smethod0(IDrawObject idrawObject_0)
        {
            return idrawObject_0.ObjectTypePresentingFor == CommonEnums.EShape.Point && idrawObject_0.ObjectType == CommonEnums.EShape.Circle;
        }

    }
}
