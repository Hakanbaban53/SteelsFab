using SteelsFab.CadCam.Shared.Core;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoOperationMode(List<IDrawObject> drawObjects, List<CommonEnums.EOperationMode> eOperationModes) : IUndoRedoBase
    {
        private readonly List<IDrawObject> _DrawingObjects = drawObjects;

        private readonly List<CommonEnums.EOperationMode> _OldOperationModes = eOperationModes;

        private List<CommonEnums.EOperationMode>? _NewOperationModes;

        private readonly List<ProductionRole>? oldProductionRoles;

        private List<ProductionRole>? newProductionRoles;

        internal UndoRedoOperationMode(List<IDrawObject> shapes)
            : this(shapes, [.. shapes.Select(shape => shape.OperationMode.Mode)])
        {
            oldProductionRoles = [.. shapes.Select(shape => shape.ProductionRole)];
        }

        public bool DoUndo(ICanvas canvas)
        {
            return ApplyUndo();
        }

        public bool DoRedo(ICanvas canvas)
        {
            return ApplyRedo();
        }

        private bool ApplyUndo()
        {
            _NewOperationModes = [];
            if (oldProductionRoles != null)
            {
                newProductionRoles = [.. _DrawingObjects.Select(shape => shape.ProductionRole)];
            }

            for (int i = 0; i < _DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = _DrawingObjects[i];
                _NewOperationModes.Add(drawObject.OperationMode.Mode);
                drawObject.SetOperationMode(_OldOperationModes[i]);
                if (oldProductionRoles != null)
                {
                    drawObject.ProductionRole = oldProductionRoles[i];
                }
            }
            return true;
        }

        private bool ApplyRedo()
        {
            for (int i = 0; i < _DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = _DrawingObjects[i];
                drawObject.SetOperationMode((_NewOperationModes ?? throw new UnreachableException("_NewOperationModes has no value."))[i]);
                if (newProductionRoles != null)
                {
                    drawObject.ProductionRole = newProductionRoles[i];
                }
            }
            return true;
        }
    }
}
