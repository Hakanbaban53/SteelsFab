using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    [ProtoContract]
    internal class UndoRedoBunch : IUndoRedoBase
    {

        [ProtoMember(1, AsReference = true)]
        private readonly List<IUndoRedoBase> _lstUndoRedoCommands;

        public UndoRedoBunch()
        {
            _lstUndoRedoCommands = [];
        }

        public UndoRedoBunch(IEnumerable<IUndoRedoBase> ienumerable0)
        {
            _lstUndoRedoCommands = [.. ienumerable0];
        }

        internal IReadOnlyList<IUndoRedoBase> Commands => _lstUndoRedoCommands;

        public void AddUndoRedoCommand(IUndoRedoBase iundoRedoBase0)
        {
            _lstUndoRedoCommands.Add(iundoRedoBase0);
        }

        public void InsertUndoRedoCommand(int int0, IUndoRedoBase iundoRedoBase0)
        {
            if (int0 >= 0)
            {
                if (_lstUndoRedoCommands.Count > int0)
                {
                    _lstUndoRedoCommands.Insert(int0, iundoRedoBase0);
                }
                else
                {
                    _lstUndoRedoCommands.Add(iundoRedoBase0);
                }
            }
        }

        public bool DoUndo(ICanvas canvas)
        {
            _lstUndoRedoCommands.Reverse();
            ArgumentNullException.ThrowIfNull(canvas);
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: false);
            bool flag9 = true;
            _lstUndoRedoCommands.ForEach(undoRedoBase =>
            {
                flag9 = undoRedoBase.DoUndo(canvas) && flag9;
            });
            canvas.DataModel.UpdateAllLayerGeometries();
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: true);
            _lstUndoRedoCommands.Reverse();
            return flag9;
        }

        public bool DoRedo(ICanvas canvas)
        {
            bool flag9 = true;
            ArgumentNullException.ThrowIfNull(canvas);
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: false);
            _lstUndoRedoCommands.ForEach(undoRedoBase =>
            {
                flag9 = undoRedoBase.DoRedo(canvas) && flag9;
            });
            canvas.DataModel.UpdateAllLayerGeometries();
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: true);
            return flag9;
        }

        public List<IUndoRedoBase> GetMarkingCommands()
        {
            return [.. _lstUndoRedoCommands.Where(undoRedoBase => undoRedoBase.GetType() == typeof(UndoRedoAddMarkingOption) || undoRedoBase.GetType() == typeof(UndoRedoRemoveMarkingOption))];
        }

    }
}
