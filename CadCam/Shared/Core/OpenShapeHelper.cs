using System.Collections.Generic;
using System.Linq;
using SteelsCAM.CadCam.ShapeHelpers;

namespace SteelsCAM.CadCam
{
    public class OpenShapeHelper
    {
        public static List<CloseShapeTool> GetOpenShapes(List<IDrawObject> list_0)
        {
            list_0 = list_0.Where((IDrawObject idrawObject_0) => idrawObject_0.OperationMode.Mode == CommonEnums.eOperationMode.OpenShape).ToList();
            List<CloseShapeTool> connectedShapes = MarkingHelper.GetConnectedShapes(list_0, CommonConstants.CheckCloseShapeTolerance);
            connectedShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
            });
            return connectedShapes;
        }

        public static List<CloseShapeTool> GetOpenCloseShapes(List<IDrawObject> list_0)
        {
            List<CloseShapeTool> connectedShapes = MarkingHelper.GetConnectedShapes(list_0, CommonConstants.CheckCloseShapeTolerance);
            if (connectedShapes.IsNullOrEmpty())
            {
                return new List<CloseShapeTool>();
            }
            connectedShapes.ForEach((CloseShapeTool closeShapeTool_0) =>
            {
                closeShapeTool_0.OperationMode.Mode = CommonEnums.eOperationMode.OpenShape;
            });
            return connectedShapes;
        }

        public static List<CloseShapeTool> GetOpenShapesForPointTool(List<CloseShapeTool> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<CloseShapeTool> list = new();
            foreach (CloseShapeTool item in list_0)
            {
                if (item.CloseShapeParam.DrawingObjects.Count == 1)
                {
                    IDrawObject idrawObject_ = item.CloseShapeParam.DrawingObjects[0];
                    if (smethod_0(idrawObject_))
                    {
                        list.Add(item);
                    }
                }
            }
            return list;
        }

        public static List<CloseShapeTool> GetOpenShapesWithoutPointTool(List<CloseShapeTool> list_0)
        {
            if (list_0.IsNullOrEmpty())
            {
                return null;
            }
            List<CloseShapeTool> list = list_0.ToList();
            for (int i = 0; i < list.Count; i++)
            {
                CloseShapeTool closeShapeTool = list[i];
                if (closeShapeTool.CloseShapeParam.DrawingObjects.Count == 1)
                {
                    IDrawObject idrawObject_ = closeShapeTool.CloseShapeParam.DrawingObjects[0];
                    if (smethod_0(idrawObject_))
                    {
                        list.RemoveAt(i);
                        i--;
                    }
                }
            }
            return list;
        }

        private static bool smethod_0(IDrawObject idrawObject_0)
        {
            if (idrawObject_0.ObjectTypePresentingFor == CommonEnums.eShape.Point)
            {
                return idrawObject_0.ObjectType == CommonEnums.eShape.Circle;
            }
            return false;
        }

    }
}
