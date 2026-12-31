using SteelsFab.CadCam.Shared.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace SteelsFab.CadCam.Shared.UndoRedo
{
    internal class UndoRedoBuffer : INotifyPropertyChanged
    {
        private bool _canUndo;

        private bool _canRedo;

        private List<IUndoRedoBase> _undoBuffer = [];

        private List<IUndoRedoBase> _redoBuffer = [];

        private List<IUndoRedoBase> _commandBunchBuffer = [];

        private readonly object syncObj = new();

        [field: NonSerialized]
        internal long GeometryRevision { get; private set; }

        public bool CanCapture { get; set; } = true;

        public bool Dirty { get; set; }

        public bool IsCommandBunchStarted { get; private set; }

        public bool CanUndo
        {
            get => _canUndo;
            set
            {
                _canUndo = value;
                OnPropertyChanged(nameof(CanUndo));
            }
        }

        public bool CanRedo
        {
            get => _canRedo;
            set
            {
                _canRedo = value;
                OnPropertyChanged(nameof(CanRedo));
            }
        }

        [field: NonSerialized]
        public event PropertyChangedEventHandler? PropertyChanged;

        public UndoRedoBuffer()
        {
            UpdateAvailability();
        }

        public void Clear()
        {
            _undoBuffer = [];
            _redoBuffer = [];
            GeometryRevision++;
            UpdateAvailability();
        }

        public void EnableCapture()
        {
            CanCapture = true;
        }

        public void AddCommand(IUndoRedoBase? command)
        {
            if (CanCapture && command != null)
            {
                if (IsCommandBunchStarted)
                {
                    _commandBunchBuffer.Add(command);
                }
                else
                {
                    _undoBuffer.Add(command);
                    _redoBuffer = [];
                    UpdateAvailability();
                }
                Dirty = true;
                RecordGeometryChange(command);
            }
        }

        public void AddRedoCommand(IUndoRedoBase command)
        {
            if (CanCapture && command != null)
            {
                if (IsCommandBunchStarted)
                {
                    _commandBunchBuffer.Add(command);
                }
                else
                {
                    _redoBuffer.Add(command);
                    UpdateAvailability();
                }
                Dirty = true;
                RecordGeometryChange(command);
            }
        }

        public void AddUndoCommand(IUndoRedoBase command)
        {
            if (CanCapture && command != null)
            {
                if (IsCommandBunchStarted)
                {
                    _commandBunchBuffer.Add(command);
                }
                else
                {
                    _undoBuffer.Add(command);
                    UpdateAvailability();
                }
                Dirty = true;
                RecordGeometryChange(command);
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
            UpdateAvailability();
            Dirty = true;
            RecordGeometryChange(command);
            return true;
        }

        public IList<IUndoRedoBase> GetAllMarkingCommandsFromUndoRedoBunch()
        {
            List<UndoRedoBunch> list = [.. _undoBuffer.OfType<UndoRedoBunch>()];
            List<IUndoRedoBase> undoRedoBases = [];
            foreach (UndoRedoBunch item in list)
            {
                List<IUndoRedoBase> markingCommands = item.GetMarkingCommands();
                if (markingCommands != null)
                {
                    undoRedoBases.AddRange(markingCommands);
                }
            }
            return undoRedoBases;
        }

        public bool DoUndo(ICanvas canvas)
        {
            if (_undoBuffer.Count == 0)
            {
                return false;
            }
            bool isApplied = false;
            IUndoRedoBase command = _undoBuffer[^1];
            Replay(() =>
            {
                isApplied = command.DoUndo(canvas);
                _undoBuffer.RemoveAt(_undoBuffer.Count - 1);
                _redoBuffer.Add(command);
            });
            if (isApplied)
            {
                RecordGeometryChange(command);
            }

            return isApplied;
        }

        public bool DoRedo(ICanvas canvas)
        {
            if (_redoBuffer.Count == 0)
            {
                return false;
            }
            bool isApplied = false;
            IUndoRedoBase command = _redoBuffer[^1];
            Replay(() =>
            {
                isApplied = command.DoRedo(canvas);
                _redoBuffer.RemoveAt(_redoBuffer.Count - 1);
                _undoBuffer.Add(command);
            });
            if (isApplied)
            {
                RecordGeometryChange(command);
            }

            return isApplied;
        }

        private void Replay(Action replay)
        {
            CanCapture = false;
            replay();
            CanCapture = true;
            UpdateAvailability();
            Dirty = true;
        }

        public void StartNewCommandBunch()
        {
            if (CanCapture)
            {
                IsCommandBunchStarted = true;
                _commandBunchBuffer = [];
            }
        }

        public void FlushCommandBunch()
        {
            if (CanCapture && IsCommandBunchStarted)
            {
                IsCommandBunchStarted = false;
                ResetCommandBunch();
            }
        }

        public void CompleteCommandBunch(bool reverse = false)
        {
            if (!CanCapture)
            {
                return;
            }
            IsCommandBunchStarted = false;
            if (_commandBunchBuffer.Count > 0)
            {
                if (reverse)
                {
                    _commandBunchBuffer.Reverse();
                }
                AddCommand(new UndoRedoBunch(_commandBunchBuffer));
                ResetCommandBunch();
            }
        }

        private void ResetCommandBunch()
        {
            _commandBunchBuffer = [];
        }

        public void ExecuteUnnotifiable(Action action)
        {
            ArgumentNullException.ThrowIfNull(action);
            lock (syncObj)
            {
                CanCapture = false;
                action();
                CanCapture = true;
            }
        }

        private void UpdateAvailability()
        {
            CanUndo = _undoBuffer.Count > 0;
            CanRedo = _redoBuffer.Count > 0;
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void RecordGeometryChange(IUndoRedoBase command)
        {
            if (!IsToolPathOnly(command))
            {
                GeometryRevision++;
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
