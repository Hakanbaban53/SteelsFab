using System;
using System.Collections.Generic;
using ProtoBuf;

namespace SteelsCAM.CadCam.UndoRedo;

[Serializable]
[ProtoContract(SkipConstructor = true)]
public class UndoRedoOperationMode : IUndoRedoBase
{
	[ProtoMember(1, AsReference = true)]
	private List<IDrawObject> _DrawingObjects;

	[ProtoMember(2)]
	private List<CommonEnums.eOperationMode> _OldOperationModes;

	[ProtoMember(3)]
	private List<CommonEnums.eOperationMode> _NewOperationModes;

	public UndoRedoOperationMode(List<IDrawObject> list_0, List<CommonEnums.eOperationMode> list_1)
	{
		_DrawingObjects = list_0;
		_OldOperationModes = list_1;
	}

	public bool DoUndo(ICanvas canvas)
	{
		return method_0(canvas.DataModel);
	}

	public bool DoRedo(ICanvas canvas)
	{
		return method_1(canvas.DataModel);
	}

	private bool method_0(IModel imodel_0)
	{
		_NewOperationModes = new List<CommonEnums.eOperationMode>();
		for (int i = 0; i < _DrawingObjects.Count; i++)
		{
			IDrawObject drawObject = _DrawingObjects[i];
			_NewOperationModes.Add(drawObject.OperationMode.Mode);
			drawObject.SetOperationMode(_OldOperationModes[i]);
		}
		return true;
	}

	private bool method_1(IModel imodel_0)
	{
		for (int i = 0; i < _DrawingObjects.Count; i++)
		{
			IDrawObject drawObject = _DrawingObjects[i];
			drawObject.SetOperationMode(_NewOperationModes[i]);
		}
		return true;
	}
}
