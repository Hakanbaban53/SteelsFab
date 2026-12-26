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

        public void InsertUndoRedoCommand(int index, IUndoRedoBase iundoRedoBase0)
        {
            if (index >= 0)
            {
                if (_lstUndoRedoCommands.Count > index)
                {
                    _lstUndoRedoCommands.Insert(index, iundoRedoBase0);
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
            bool isSuccessful = true;
            _lstUndoRedoCommands.ForEach(undoRedoBase =>
            {
                isSuccessful = undoRedoBase.DoUndo(canvas) && isSuccessful;
            });
            canvas.DataModel.UpdateAllLayerGeometries();
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: true);
            _lstUndoRedoCommands.Reverse();
            return isSuccessful;
        }

        public bool DoRedo(ICanvas canvas)
        {
            bool isSuccessful = true;
            ArgumentNullException.ThrowIfNull(canvas);
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: false);
            _lstUndoRedoCommands.ForEach(undoRedoBase =>
            {
                isSuccessful = undoRedoBase.DoRedo(canvas) && isSuccessful;
            });
            canvas.DataModel.UpdateAllLayerGeometries();
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: true);
            return isSuccessful;
        }

        public List<IUndoRedoBase> GetMarkingCommands()
        {
            return [.. _lstUndoRedoCommands.Where(undoRedoBase => undoRedoBase.GetType() == typeof(UndoRedoAddMarkingOption) || undoRedoBase.GetType() == typeof(UndoRedoRemoveMarkingOption))];
        }

    }
}
