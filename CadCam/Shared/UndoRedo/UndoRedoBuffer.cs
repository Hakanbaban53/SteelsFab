using SteelsCAM.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using ProtoBuf;

namespace SteelsCAM.CadCam.Shared.UndoRedo
{
    [Serializable]
    [ProtoContract]
    internal class UndoRedoBuffer : INotifyPropertyChanged
    {
        [ProtoMember(1)]
        private bool _canCapture = true;

        [ProtoMember(2)]
        private bool _dirty;

        [ProtoMember(3)]
        private bool _isCommandBunchStarted;

        [ProtoMember(4)]
        private bool _canUndo;

        [ProtoMember(5)]
        private bool _canRedo;

        [ProtoMember(6, AsReference = true)]
        private List<IUndoRedoBase> _undoBuffer = [];

        [ProtoMember(7, AsReference = true)]
        private List<IUndoRedoBase> _redoBuffer = [];

        [ProtoMember(8, AsReference = true)]
        private List<IUndoRedoBase> _commandBunchBuffer = [];

        private readonly object syncObj = new();

        [field: NonSerialized]
        private long geometryRevision;

        internal long GeometryRevision => geometryRevision;

        public bool CanCapture
        {
            get => _canCapture; set => _canCapture = value;
        }

        public bool Dirty
        {
            get => _dirty; set => _dirty = value;
        }

        public bool IsCommandBunchStarted => _isCommandBunchStarted;

        public bool CanUndo
        {
            get => _canUndo;
            set
            {
                _canUndo = value;
                Method3("CanUndo");
            }
        }

        public bool CanRedo
        {
            get => _canRedo;
            set
            {
                _canRedo = value;
                Method3("CanRedo");
            }
        }

        [field: NonSerialized]
        public event PropertyChangedEventHandler? PropertyChanged;

        public UndoRedoBuffer()
        {
            Method2();
        }

        public void Clear()
        {
            _undoBuffer = [];
            _redoBuffer = [];
            geometryRevision++;
            Method2();
        }

        public void EnableCapture()
        {
            _canCapture = true;
        }

        public void AddCommand(IUndoRedoBase? iundoRedoBase0)
        {
            if (_canCapture && iundoRedoBase0 != null)
            {
                if (_isCommandBunchStarted)
                {
                    _commandBunchBuffer.Add(iundoRedoBase0);
                }
                else
                {
                    _undoBuffer.Add(iundoRedoBase0);
                    _redoBuffer = [];
                    Method2();
                }
                Dirty = true;
                RecordGeometryChange(iundoRedoBase0);
            }
        }

        public void AddRedoCommand(IUndoRedoBase iundoRedoBase0)
        {
            if (_canCapture && iundoRedoBase0 != null)
            {
                if (_isCommandBunchStarted)
                {
                    _commandBunchBuffer.Add(iundoRedoBase0);
                }
                else
                {
                    _redoBuffer.Add(iundoRedoBase0);
                    Method2();
                }
                Dirty = true;
                RecordGeometryChange(iundoRedoBase0);
            }
        }

        public void AddUndoCommand(IUndoRedoBase iundoRedoBase0)
        {
            if (_canCapture && iundoRedoBase0 != null)
            {
                if (_isCommandBunchStarted)
                {
                    _commandBunchBuffer.Add(iundoRedoBase0);
                }
                else
                {
                    _undoBuffer.Add(iundoRedoBase0);
                    Method2();
                }
                Dirty = true;
                RecordGeometryChange(iundoRedoBase0);
            }
        }

        public IUndoRedoBase? GetLastUndoCommand()
        {
            return _undoBuffer.LastOrDefault();
        }

        public IUndoRedoBase? GetLastRedoCommand()
        {
            return _redoBuffer.LastOrDefault();
        }

        internal bool TryApply(bool undo, Predicate<IUndoRedoBase> apply)
        {
            List<IUndoRedoBase> source = undo ? _undoBuffer : _redoBuffer;
            List<IUndoRedoBase> destination = undo ? _redoBuffer : _undoBuffer;
            if (source.Count == 0)
            {
                return false;
            }

            IUndoRedoBase command = source[^1];
            if (!apply(command))
            {
                return false;
            }

            destination.Add(command);
            source.RemoveAt(source.Count - 1);
            Method2();
            Dirty = true;
            RecordGeometryChange(command);
            return true;
        }

        public IList<IUndoRedoBase> GetAllMarkingCommandsFromUndoRedoBunch()
        {
            List<UndoRedoBunch> list = [.. _undoBuffer.OfType<UndoRedoBunch>()];
            List<IUndoRedoBase> list2 = [];
            foreach (UndoRedoBunch item in list)
            {
                List<IUndoRedoBase> markingCommands = item.GetMarkingCommands();
                if (markingCommands != null)
                {
                    list2.AddRange(markingCommands);
                }
            }
            return list2;
        }

        public bool DoUndo(ICanvas icanvas0)
        {
            if (_undoBuffer.Count == 0)
            {
                return false;
            }
            bool bool_0 = false;
            IUndoRedoBase command = _undoBuffer[^1];
            Method0(() =>
            {
                bool_0 = command.DoUndo(icanvas0);
                _undoBuffer.RemoveAt(_undoBuffer.Count - 1);
                _redoBuffer.Add(command);
            });
            if (bool_0)
            {
                RecordGeometryChange(command);
            }

            return bool_0;
        }

        public bool DoRedo(ICanvas icanvas0)
        {
            if (_redoBuffer.Count == 0)
            {
                return false;
            }
            bool bool_0 = false;
            IUndoRedoBase command = _redoBuffer[^1];
            Method0(() =>
            {
                bool_0 = command.DoRedo(icanvas0);
                _redoBuffer.RemoveAt(_redoBuffer.Count - 1);
                _undoBuffer.Add(command);
            });
            if (bool_0)
            {
                RecordGeometryChange(command);
            }

            return bool_0;
        }

        private void Method0(Action action_0)
        {
            _canCapture = false;
            action_0();
            _canCapture = true;
            Method2();
            Dirty = true;
        }

        public void StartNewCommandBunch()
        {
            if (_canCapture)
            {
                _isCommandBunchStarted = true;
                _commandBunchBuffer = [];
            }
        }

        public void FlushCommandBunch()
        {
            if (_canCapture && _isCommandBunchStarted)
            {
                _isCommandBunchStarted = false;
                Method_1();
            }
        }

        public void CompleteCommandBunch(bool bool0 = false)
        {
            if (!_canCapture)
            {
                return;
            }
            _isCommandBunchStarted = false;
            if (_commandBunchBuffer.Count > 0)
            {
                if (bool0)
                {
                    _commandBunchBuffer.Reverse();
                }
                AddCommand(new UndoRedoBunch(_commandBunchBuffer));
                Method_1();
            }
        }

        private void Method_1()
        {
            _commandBunchBuffer = [];
        }

        public void ExecuteUnnotifiable(Action action0)
        {
            ArgumentNullException.ThrowIfNull(action0);
            lock (syncObj)
            {
                CanCapture = false;
                action0();
                CanCapture = true;
            }
        }

        private void Method2()
        {
            CanUndo = _undoBuffer.Count > 0;
            CanRedo = _redoBuffer.Count > 0;
        }

        private void Method3(string string_0)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(string_0));
        }

        private void RecordGeometryChange(IUndoRedoBase command)
        {
            if (!IsToolPathOnly(command))
            {
                geometryRevision++;
            }
        }

        private static bool IsToolPathOnly(IUndoRedoBase command)
        {
            return command switch
            {
                UndoRedoLeadAdd or UndoRedoLeadUpdate or UndoRedoLeadRemove => true,
                UndoRedoBunch bunch when bunch.Commands.Count > 0 => bunch.Commands.All(IsToolPathOnly),
                _ => false
            };
        }
    }
}
