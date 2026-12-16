using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract]
public class UndoRedoBunch : IUndoRedoBase
{
#if FULL_CADCAM
	[CompilerGenerated]
	private sealed class Class2208
	{
		public bool bool_0;

		public ICanvas icanvas_0;

		public void method_0(IUndoRedoBase iundoRedoBase_0)
		{
			bool_0 = ((iundoRedoBase_0.DoUndo(icanvas_0) && bool_0) ? true : false);
		}
	}

	[CompilerGenerated]
	private sealed class Class2209
	{
		public bool bool_0;

		public ICanvas icanvas_0;

		public void method_0(IUndoRedoBase iundoRedoBase_0)
		{
			bool_0 = ((iundoRedoBase_0.DoRedo(icanvas_0) && bool_0) ? true : false);
		}
	}

#endif

	[CompilerGenerated]
	private sealed class Class2210
	{
		public Type type_0;

		public bool method_0(IUndoRedoBase iundoRedoBase_0)
		{
			return iundoRedoBase_0.GetType() == type_0;
		}
	}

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

#if FULL_CADCAM
	public bool DoUndo(ICanvas canvas)
	{
		_lstUndoRedoCommands.Reverse();
		canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: false);
		bool bool_0 = true;
		_lstUndoRedoCommands.ForEach((IUndoRedoBase iundoRedoBase_0) =>
		{
			bool_0 = ((iundoRedoBase_0.DoUndo(canvas) && bool_0) ? true : false);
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
			bool_0 = ((iundoRedoBase_0.DoRedo(canvas) && bool_0) ? true : false);
		});
		canvas.DataModel.UpdateAllLayerGeometries();
		canvas.DataModel.SetLayerGeometryUpdateRequired(updateRequired: true);
		return bool_0;
	}
#endif

	public void GetCommandType(Type type_0)
	{
		foreach (IUndoRedoBase lstUndoRedoCommand in _lstUndoRedoCommands)
		{
			_ = lstUndoRedoCommand;
		}
	}

	public IList<T> GetCommandType<T>()
	{
		return _lstUndoRedoCommands.OfType<T>().ToList();
	}

	public IList<IUndoRedoBase> GetCommandType2(Type type_0)
	{
		return _lstUndoRedoCommands.Where((IUndoRedoBase iundoRedoBase_0) => iundoRedoBase_0.GetType() == type_0).ToList();
	}

#if FULL_CADCAM
	public List<IUndoRedoBase> GetMarkingCommands()
	{
		return _lstUndoRedoCommands.Where((IUndoRedoBase iundoRedoBase_0) => iundoRedoBase_0.GetType() == typeof(UndoRedoAddMarkingOption) || iundoRedoBase_0.GetType() == typeof(UndoRedoRemoveMarkingOption)).ToList();
	}

	[CompilerGenerated]
	private static bool smethod_0(IUndoRedoBase iundoRedoBase_0)
	{
		if (!(iundoRedoBase_0.GetType() == typeof(UndoRedoAddMarkingOption)))
		{
			return iundoRedoBase_0.GetType() == typeof(UndoRedoRemoveMarkingOption);
		}
		return true;
	}
#endif
}
