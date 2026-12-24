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
    internal class UndoRedoOperationMode(List<IDrawObject> list0, List<CommonEnums.eOperationMode> list1) : IUndoRedoBase
    {
        [ProtoMember(1, AsReference = true)]
        private readonly List<IDrawObject> _DrawingObjects = list0;

        [ProtoMember(2)]
        private readonly List<CommonEnums.eOperationMode> _OldOperationModes = list1;

        [ProtoMember(3)]
        private List<CommonEnums.eOperationMode>? _NewOperationModes;

        [ProtoMember(4)]
        private readonly List<ProductionRole>? oldProductionRoles;

        [ProtoMember(5)]
        private List<ProductionRole>? newProductionRoles;

        internal UndoRedoOperationMode(List<IDrawObject> shapes)
            : this(shapes, [.. shapes.Select(shape => shape.OperationMode.Mode)])
        {
            oldProductionRoles = [.. shapes.Select(shape => shape.ProductionRole)];
        }

        public bool DoUndo(ICanvas canvas)
        {
            return Method0();
        }

        public bool DoRedo(ICanvas canvas)
        {
            return Method_1();
        }

        private bool Method0()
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

        private bool Method_1()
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
