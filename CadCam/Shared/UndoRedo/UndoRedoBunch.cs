using System;
using System.Collections.Generic;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo
{
    [Serializable]
    [ProtoContract]
    public class UndoRedoBunch : IUndoRedoBase
    {

        [ProtoMember(1, AsReference = true)]
        private readonly List<IUndoRedoBase> _lstUndoRedoCommands;

        public UndoRedoBunch()
        {
            _lstUndoRedoCommands = new List<IUndoRedoBase>();
        }

        public UndoRedoBunch(IEnumerable<IUndoRedoBase> ienumerable_0)
        {
            _lstUndoRedoCommands = new List<IUndoRedoBase>(ienumerable_0);
        }

        internal IReadOnlyList<IUndoRedoBase> Commands => _lstUndoRedoCommands;

        public void AddUndoRedoCommand(IUndoRedoBase iundoRedoBase_0)
        {
            _lstUndoRedoCommands.Add(iundoRedoBase_0);
        }

        public void InsertUndoRedoCommand(int int_0, IUndoRedoBase iundoRedoBase_0)
        {
            if (int_0 >= 0)
            {
                if (_lstUndoRedoCommands.Count > int_0)
                {
                    _lstUndoRedoCommands.Insert(int_0, iundoRedoBase_0);
                }
                else
                {
                    _lstUndoRedoCommands.Add(iundoRedoBase_0);
                }
            }
        }

        public bool DoUndo(ICanvas canvas)
        {
            _lstUndoRedoCommands.Reverse();
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: false);
            bool bool_0 = true;
            _lstUndoRedoCommands.ForEach((IUndoRedoBase iundoRedoBase_0) =>
            {
                bool_0 = (iundoRedoBase_0.DoUndo(canvas) && bool_0) ? true : false;
            });
            canvas.DataModel.UpdateAllLayerGeometries();
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: true);
            _lstUndoRedoCommands.Reverse();
            return bool_0;
        }

        public bool DoRedo(ICanvas canvas)
        {
            bool bool_0 = true;
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: false);
            _lstUndoRedoCommands.ForEach((IUndoRedoBase iundoRedoBase_0) =>
            {
                bool_0 = (iundoRedoBase_0.DoRedo(canvas) && bool_0) ? true : false;
            });
            canvas.DataModel.UpdateAllLayerGeometries();
            canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: true);
            return bool_0;
        }

        public List<IUndoRedoBase> GetMarkingCommands()
        {
            return _lstUndoRedoCommands.Where((IUndoRedoBase iundoRedoBase_0) => iundoRedoBase_0.GetType() == typeof(UndoRedoAddMarkingOption) || iundoRedoBase_0.GetType() == typeof(UndoRedoRemoveMarkingOption)).ToList();
        }

    }
}
