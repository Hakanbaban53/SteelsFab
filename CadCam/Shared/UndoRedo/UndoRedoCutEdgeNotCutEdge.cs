using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract(SkipConstructor = true)]
    internal class UndoRedoCutEdgeNotCutEdge(string string0, string string1, List<IDrawObject> list0) : IUndoRedoBase
    {
        [ProtoMember(1)]
        private readonly string _camShapeUniqId = string0;

        [ProtoMember(2)]
        private readonly string _closeShapeId = string1;

        [ProtoMember(3, AsReference = true)]
        private List<IDrawObject>? _modifiedShapes;

        [ProtoMember(4, AsReference = true)]
        private List<IDrawObject> _originalShapes = list0;

        public bool DoUndo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method0(canvas.DataModel);
        }

        public bool DoRedo(ICanvas canvas)
        {
            ArgumentNullException.ThrowIfNull(canvas);
            return Method_1(canvas.DataModel);
        }

        private bool Method0(IModel model)
        {
            CloseShapeTool? closeShapeTool = Method3(model, _camShapeUniqId, _closeShapeId);
            if (closeShapeTool == null)
            {
                return false;
            }
            if (_originalShapes.Count > 0)
            {
                CAMShapeTool? camShape = Method2(model, _camShapeUniqId);
                _modifiedShapes = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
                Method4(camShape, closeShapeTool, _originalShapes);
            }
            return true;
        }

        private bool Method_1(IModel model)
        {
            CloseShapeTool? closeShapeTool = Method3(model, _camShapeUniqId, _closeShapeId);
            if (closeShapeTool == null)
            {
                return false;
            }
            if ((_modifiedShapes ?? throw new UnreachableException("_modifiedShapes has no value.")).Count > 0)
            {
                CAMShapeTool? camShape = Method2(model, _camShapeUniqId);
                _originalShapes = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
                Method4(camShape, closeShapeTool, _modifiedShapes);
            }
            return true;
        }

        private static CAMShapeTool? Method2(IModel model, string camShapeUniqId)
        {
            return model.DrawingObjects.Find(drawObject => drawObject is CAMShapeTool camShapeTool && camShapeTool.UniqueID.Equals(camShapeUniqId, StringComparison.OrdinalIgnoreCase)) as CAMShapeTool;
        }

        private static CloseShapeTool? Method3(IModel model, string camShapeUniqId, string closeShapeId)
        {
            CAMShapeTool? cAMShapeTool = Method2(model, camShapeUniqId);
            if (cAMShapeTool != null)
            {
                CloseShapeTool? result = null;
                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id == closeShapeId)
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                }
                else if (cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any(contour => contour.Id == closeShapeId))
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Find(contour2 => contour2.Id == closeShapeId);
                }
                else if (cAMShapeTool.CAMShapeParam.MarkingShapes.Any(contour3 => contour3.Id == closeShapeId))
                {
                    result = cAMShapeTool.CAMShapeParam.MarkingShapes.Find(contour4 => contour4.Id == closeShapeId);
                }
                else if (cAMShapeTool.CAMShapeParam.OpenShapes.Any(contour5 => contour5.Id == closeShapeId))
                {
                    result = cAMShapeTool.CAMShapeParam.OpenShapes.Find(contour6 => contour6.Id == closeShapeId);
                }
                return result;
            }
            return null;
        }

        private static void Method4(CAMShapeTool? camShape, CloseShapeTool closeShape, List<IDrawObject>? drawObjects)
        {
            if (camShape != null && closeShape != null && drawObjects != null)
            {
                closeShape.CloseShapeParam.DrawingObjects.Clear();
                closeShape.CloseShapeParam.DrawingObjects.AddRange([.. drawObjects]);
                closeShape.ForceUpdate();
                camShape.InvalidateOverlayGeometry();
                camShape.ShapeParam.SetDirty(isDirty: true);
            }
        }
    }
}
