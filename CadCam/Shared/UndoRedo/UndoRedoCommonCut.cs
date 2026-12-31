using SteelsFab.CadCam.CAM.Canvases;
using SteelsFab.CadCam.CAM.Parts;
using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Linq;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoCommonCut(UnitPoint offset, IEnumerable<IDrawObject> items, IEnumerable<IDrawObject> otherItems, IEnumerable<IDrawObject> secondItems, int oldGroupId, int newGroupId) : IUndoRedoBase
    {
        private readonly int _oldGroupId = oldGroupId;

        private readonly int _newGroupId = newGroupId;

        private readonly List<IDrawObject> _drawObjects = [.. items];

        private readonly List<IDrawObject> _commonObjectsConsider = [.. otherItems];

        private readonly List<IDrawObject> _commonObjectsIgnore = [.. secondItems];

        private UnitPoint _offset = offset;

        public bool DoUndo(ICanvas canvas)
        {
            if (ApplyUndo())
            {
                UnitPoint unitPoint = default;
                ref UnitPoint reference = ref unitPoint;
                reference = new UnitPoint(0.0 - _offset.X, 0.0 - _offset.Y);
                if (canvas is CamCanvas camCanvas)
                {
                    List<CAMShapeTool> list = [.. _drawObjects.OfType<CAMShapeTool>()];
                    list.ForEach(camShape =>
                    {
                        camCanvas.ToolPath.MoveLeadPoint(camShape, unitPoint);
                    });
                    list.ForEach(otherCamShape =>
                    {
                        otherCamShape.CommoncutGroupId = _oldGroupId;
                    });
                    _commonObjectsConsider.ToList().ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    });
                    _commonObjectsIgnore.ToList().ForEach(otherDrawObject =>
                    {
                        otherDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.Cutting;
                    });
                }
                return true;
            }
            return false;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (ApplyRedo())
            {
                if (canvas is CamCanvas camCanvas)
                {
                    List<CAMShapeTool> list = [.. _drawObjects.OfType<CAMShapeTool>()];
                    list.ForEach(camShape =>
                    {
                        camCanvas.ToolPath.MoveLeadPoint(camShape, _offset);
                    });
                    list.ForEach(otherCamShape =>
                    {
                        otherCamShape.CommoncutGroupId = _newGroupId;
                    });
                    _commonObjectsConsider.ToList().ForEach(drawObject =>
                    {
                        drawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommonCutConsider;
                    });
                    _commonObjectsIgnore.ToList().ForEach(otherDrawObject =>
                    {
                        otherDrawObject.OperationMode.Mode = CommonEnums.EOperationMode.CommoncutIgnore;
                    });
                }
                return true;
            }
            return false;
        }

        private bool ApplyUndo()
        {
            UnitPoint offSet = new(0.0 - _offset.X, 0.0 - _offset.Y);
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(offSet);
            }
            return true;
        }

        private bool ApplyRedo()
        {
            foreach (IDrawObject drawObject in _drawObjects)
            {
                drawObject.Move(_offset);
            }
            return true;
        }

    }
}
