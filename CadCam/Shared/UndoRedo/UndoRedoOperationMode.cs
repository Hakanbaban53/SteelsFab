using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract(SkipConstructor = true)]
    public class UndoRedoOperationMode(List<IDrawObject> list_0, List<CommonEnums.eOperationMode> list_1) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _DrawingObjects = list_0;

        [ProtoMember(2)]
        private readonly List<CommonEnums.eOperationMode> _OldOperationModes = list_1;

        [ProtoMember(3)]
        private List<CommonEnums.eOperationMode> _NewOperationModes;

        [ProtoMember(4)]
        private readonly List<ProductionRole> oldProductionRoles;

        [ProtoMember(5)]
        private List<ProductionRole> newProductionRoles;

        internal UndoRedoOperationMode(List<IDrawObject> shapes)
            : this(shapes, [.. shapes.Select(shape => shape.OperationMode.Mode)])
        {
            oldProductionRoles = [.. shapes.Select(shape => shape.ProductionRole)];
        }

        public bool DoUndo(ICanvas canvas)
        {
            return method_0();
        }

        public bool DoRedo(ICanvas canvas)
        {
            return method_1();
        }

        private bool method_0()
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

        private bool method_1()
        {
            for (int i = 0; i < _DrawingObjects.Count; i++)
            {
                IDrawObject drawObject = _DrawingObjects[i];
                drawObject.SetOperationMode(_NewOperationModes[i]);
                if (newProductionRoles != null)
                {
                    drawObject.ProductionRole = newProductionRoles[i];
                }
            }
            return true;
        }
    }
}
