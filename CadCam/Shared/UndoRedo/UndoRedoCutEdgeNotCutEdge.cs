using SteelsCAM.CadCam.CAM.Parts;
using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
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

        private bool Method0(IModel imodel_0)
        {
            CloseShapeTool? closeShapeTool = Method3(imodel_0, _camShapeUniqId, _closeShapeId);
            if (closeShapeTool == null)
            {
                return false;
            }
            if (_originalShapes.Count > 0)
            {
                CAMShapeTool? camshapeTool_ = Method2(imodel_0, _camShapeUniqId);
                _modifiedShapes = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
                Method4(camshapeTool_, closeShapeTool, _originalShapes);
            }
            return true;
        }

        private bool Method_1(IModel imodel_0)
        {
            CloseShapeTool? closeShapeTool = Method3(imodel_0, _camShapeUniqId, _closeShapeId);
            if (closeShapeTool == null)
            {
                return false;
            }
            if ((_modifiedShapes ?? throw new UnreachableException("_modifiedShapes has no value.")).Count > 0)
            {
                CAMShapeTool? camshapeTool_ = Method2(imodel_0, _camShapeUniqId);
                _originalShapes = [.. closeShapeTool.CloseShapeParam.DrawingObjects];
                Method4(camshapeTool_, closeShapeTool, _modifiedShapes);
            }
            return true;
        }

        private static CAMShapeTool? Method2(IModel imodel_0, string string_0)
        {
            return imodel_0.DrawingObjects.Find(idrawObject_0 => idrawObject_0 is CAMShapeTool camShapeTool && camShapeTool.UniqueID.Equals(string_0, StringComparison.OrdinalIgnoreCase)) as CAMShapeTool;
        }

        private static CloseShapeTool? Method3(IModel imodel_0, string string_0, string string_1)
        {
            CAMShapeTool? cAMShapeTool = Method2(imodel_0, string_0);
            if (cAMShapeTool != null)
            {
                CloseShapeTool? result = null;
                if (cAMShapeTool.CAMShapeParam.RequireClosedShapeOuterLayer().Id == string_1)
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer;
                }
                else if (cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Any(closeShapeTool_0 => closeShapeTool_0.Id == string_1))
                {
                    result = cAMShapeTool.CAMShapeParam.ClosedShapeInnerObjects.Find(closeShapeTool_0 => closeShapeTool_0.Id == string_1);
                }
                else if (cAMShapeTool.CAMShapeParam.MarkingShapes.Any(closeShapeTool_0 => closeShapeTool_0.Id == string_1))
                {
                    result = cAMShapeTool.CAMShapeParam.MarkingShapes.Find(closeShapeTool_0 => closeShapeTool_0.Id == string_1);
                }
                else if (cAMShapeTool.CAMShapeParam.OpenShapes.Any(closeShapeTool_0 => closeShapeTool_0.Id == string_1))
                {
                    result = cAMShapeTool.CAMShapeParam.OpenShapes.Find(closeShapeTool_0 => closeShapeTool_0.Id == string_1);
                }
                return result;
            }
            return null;
        }

        private static void Method4(CAMShapeTool? camshapeTool_0, CloseShapeTool closeShapeTool_0, List<IDrawObject>? list_0)
        {
            if (camshapeTool_0 != null && closeShapeTool_0 != null && list_0 != null)
            {
                closeShapeTool_0.CloseShapeParam.DrawingObjects.Clear();
                closeShapeTool_0.CloseShapeParam.DrawingObjects.AddRange([.. list_0]);
                closeShapeTool_0.ForceUpdate();
                camshapeTool_0.InvalidateOverlayGeometry();
                camshapeTool_0.ShapeParam.SetDirty(isDirty: true);
            }
        }
    }
}
