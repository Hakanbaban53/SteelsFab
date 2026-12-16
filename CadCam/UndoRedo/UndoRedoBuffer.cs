using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract]
public class UndoRedoBuffer : INotifyPropertyChanged
{
#if FULL_CADCAM
	[CompilerGenerated]
	private sealed class Class2206
	{
		public bool bool_0;

		public UndoRedoBuffer undoRedoBuffer_0;

		public ICanvas icanvas_0;

		public void method_0()
		{
			IUndoRedoBase undoRedoBase = undoRedoBuffer_0._undoBuffer[undoRedoBuffer_0._undoBuffer.Count - 1];
			bool_0 = undoRedoBase.DoUndo(icanvas_0);
			undoRedoBuffer_0._undoBuffer.RemoveAt(undoRedoBuffer_0._undoBuffer.Count - 1);
			undoRedoBuffer_0._redoBuffer.Add(undoRedoBase);
		}
	}

	[CompilerGenerated]
	private sealed class Class2207
	{
		public bool bool_0;

		public UndoRedoBuffer undoRedoBuffer_0;

		public ICanvas icanvas_0;

		public void method_0()
		{
			IUndoRedoBase undoRedoBase = undoRedoBuffer_0._redoBuffer[undoRedoBuffer_0._redoBuffer.Count - 1];
			bool_0 = undoRedoBase.DoRedo(icanvas_0);
			undoRedoBuffer_0._redoBuffer.RemoveAt(undoRedoBuffer_0._redoBuffer.Count - 1);
			undoRedoBuffer_0._undoBuffer.Add(undoRedoBase);
		}
	}
#endif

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
	private List<IUndoRedoBase> _undoBuffer = new List<IUndoRedoBase>();

	[ProtoMember(7, AsReference = true)]
	private List<IUndoRedoBase> _redoBuffer = new List<IUndoRedoBase>();

	[ProtoMember(8, AsReference = true)]
	private List<IUndoRedoBase> _commandBunchBuffer = new List<IUndoRedoBase>();

	private object syncObj = new object();

	public bool CanCapture
	{
		get
		{
			return _canCapture;
		}
		set
		{
			_canCapture = value;
		}
	}

	public bool Dirty
	{
		get
		{
			return _dirty;
		}
		set
		{
			_dirty = value;
		}
	}

	public bool IsCommandBunchStarted => _isCommandBunchStarted;

	public bool CanUndo
	{
		get
		{
			return _canUndo;
		}
		set
		{
			_canUndo = value;
			method_3("CanUndo");
		}
	}

	public bool CanRedo
	{
		get
		{
			return _canRedo;
		}
		set
		{
			_canRedo = value;
			method_3("CanRedo");
		}
	}

	[field: NonSerialized]
	public event PropertyChangedEventHandler PropertyChanged;

	public UndoRedoBuffer()
	{
		method_2();
	}

	public void Clear()
	{
		_undoBuffer = new List<IUndoRedoBase>();
		_redoBuffer = new List<IUndoRedoBase>();
		method_2();
	}

#if FULL_CADCAM
	public void ClearAllLeads()
	{
		UndoRedoHelper.RemoveLeadDetailsFromCommands(ref _undoBuffer);
		UndoRedoHelper.RemoveLeadDetailsFromCommands(ref _redoBuffer);
	}
#endif

	public void DisableCapture()
	{
		_canCapture = false;
	}

	public void EnableCapture()
	{
		_canCapture = true;
	}

	public void AddCommand(IUndoRedoBase iundoRedoBase_0)
	{
		if (_canCapture && iundoRedoBase_0 != null)
		{
			if (_isCommandBunchStarted)
			{
				_commandBunchBuffer.Add(iundoRedoBase_0);
			}
			else
			{
				_undoBuffer.Add(iundoRedoBase_0);
				_redoBuffer = new List<IUndoRedoBase>();
				method_2();
			}
			Dirty = true;
		}
	}

	public void AddRedoCommand(IUndoRedoBase iundoRedoBase_0)
	{
		if (_canCapture && iundoRedoBase_0 != null)
		{
			if (_isCommandBunchStarted)
			{
				_commandBunchBuffer.Add(iundoRedoBase_0);
			}
			else
			{
				_redoBuffer.Add(iundoRedoBase_0);
				method_2();
			}
			Dirty = true;
		}
	}

	public void AddUndoCommand(IUndoRedoBase iundoRedoBase_0)
	{
		if (_canCapture && iundoRedoBase_0 != null)
		{
			if (_isCommandBunchStarted)
			{
				_commandBunchBuffer.Add(iundoRedoBase_0);
			}
			else
			{
				_undoBuffer.Add(iundoRedoBase_0);
				method_2();
			}
			Dirty = true;
		}
	}

	public IUndoRedoBase GetLastUndoCommand()
	{
		return _undoBuffer.LastOrDefault();
	}

	public IUndoRedoBase GetLastRedoCommand()
	{
		return _redoBuffer.LastOrDefault();
	}

#if !FULL_CADCAM
	internal bool TryApply(bool undo, Predicate<IUndoRedoBase> apply)
	{
		var source = undo ? _undoBuffer : _redoBuffer;
		var destination = undo ? _redoBuffer : _undoBuffer;
		if (source.Count == 0 || !apply(source[^1]))
			return false;
		destination.Add(source[^1]);
		source.RemoveAt(source.Count - 1);
		method_2();
		Dirty = true;
		return true;
	}
#endif

#if FULL_CADCAM
	public IList<IUndoRedoBase> GetAllMarkingCommandsFromUndoRedoBunch()
	{
		List<UndoRedoBunch> list = _undoBuffer.OfType<UndoRedoBunch>().ToList();
		List<IUndoRedoBase> list2 = new List<IUndoRedoBase>();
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
#endif

	public List<IUndoRedoBase> GetAllCommandsFromUndoRedoBunch<T>(T gparam_0) where T : class
	{
		List<UndoRedoBunch> list = _undoBuffer.OfType<UndoRedoBunch>().ToList();
		List<IUndoRedoBase> list2 = new List<IUndoRedoBase>();
		foreach (UndoRedoBunch item in list)
		{
			IList<IUndoRedoBase> commandType = item.GetCommandType2(gparam_0 as Type);
			if (commandType != null)
			{
				list2.AddRange(commandType);
			}
		}
		return list2;
	}

#if FULL_CADCAM
	public bool DoUndo(ICanvas icanvas_0)
	{
		if (_undoBuffer.Count == 0)
		{
			return false;
		}
		bool bool_0 = false;
		method_0(() =>
		{
			IUndoRedoBase undoRedoBase = _undoBuffer[_undoBuffer.Count - 1];
			bool_0 = undoRedoBase.DoUndo(icanvas_0);
			_undoBuffer.RemoveAt(_undoBuffer.Count - 1);
			_redoBuffer.Add(undoRedoBase);
		});
		return bool_0;
	}

	public bool DoRedo(ICanvas icanvas_0)
	{
		if (_redoBuffer.Count == 0)
		{
			return false;
		}
		bool bool_0 = false;
		method_0(() =>
		{
			IUndoRedoBase undoRedoBase = _redoBuffer[_redoBuffer.Count - 1];
			bool_0 = undoRedoBase.DoRedo(icanvas_0);
			_redoBuffer.RemoveAt(_redoBuffer.Count - 1);
			_undoBuffer.Add(undoRedoBase);
		});
		return bool_0;
	}

	private void method_0(Action action_0)
	{
		_canCapture = false;
		action_0();
		_canCapture = true;
		method_2();
		Dirty = true;
	}
#endif

	public void StartNewCommandBunch()
	{
		if (_canCapture)
		{
			_isCommandBunchStarted = true;
			_commandBunchBuffer = new List<IUndoRedoBase>();
		}
	}

	public void FlushCommandBunch()
	{
		if (_canCapture && _isCommandBunchStarted)
		{
			_isCommandBunchStarted = false;
			method_1();
		}
	}

	public void CompleteCommandBunch(bool bool_0 = false)
	{
		if (!_canCapture)
		{
			return;
		}
		_isCommandBunchStarted = false;
		if (_commandBunchBuffer.Count > 0)
		{
			if (bool_0)
			{
				_commandBunchBuffer.Reverse();
			}
			AddCommand(new UndoRedoBunch(_commandBunchBuffer));
			method_1();
		}
	}

	private void method_1()
	{
		_commandBunchBuffer = new List<IUndoRedoBase>();
	}

	public void ExecuteUnnotifiable(Action action_0)
	{
		lock (syncObj)
		{
			CanCapture = false;
			action_0();
			CanCapture = true;
		}
	}

	private void method_2()
	{
		CanUndo = _undoBuffer.Count > 0;
		CanRedo = _redoBuffer.Count > 0;
	}

	private void method_3(string string_0)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(string_0));
		}
	}
}
