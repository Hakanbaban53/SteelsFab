using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.UndoRedo;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class JoinCommand : BaseCommand
{
	[CompilerGenerated]
	private sealed class Class1012
	{
		public IDrawObject idrawObject_0;

		public bool method_0(IDrawObject idrawObject_1)
		{
			return idrawObject_1.Id == idrawObject_0.Id;
		}
	}

	[CompilerGenerated]
	private static Converter<JoinTool, IDrawObject> converter_0;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_0;

	public override void Execute()
	{
		CurrentCanvas.ClearStatusBarMessage();
		if (CanExecute())
		{
			method_0();
			CurrentCanvas.DoInvalidate();
			CurrentCanvas.SetCommand(new NoneCommand());
		}
	}

	private void method_0()
	{
		List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
		if (list.Count == 0)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECTION_ERROR_SELECTSHAPE"), CommonFunction.GetUIMessage("SELECT_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			CurrentCanvas.SetCommand(new NoneCommand());
			return;
		}
		CurrentCanvas.DataModel.RemoveSelectedObjects();
		List<IDrawObject> list2 = Class822.smethod_0(list);
		if (list2.IsNullOrEmpty())
		{
			return;
		}
		List<JoinTool> list3 = Class822.Join(list2);
		if (list3.IsNullOrEmpty())
		{
			return;
		}
		lock (CurrentCanvas.DataModel.UndoRedoBuffer)
		{
			CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = false;
			CurrentCanvas.DataModel.DeleteObjects(list2);
			list3.ForEach(CurrentCanvas.DataModel.AddObject);
			CurrentCanvas.DataModel.RemoveFromSelectedObjectList(list3.ConvertAll((Converter<JoinTool, IDrawObject>)((JoinTool joinTool_0) => joinTool_0)));
			CurrentCanvas.DataModel.UndoRedoBuffer.CanCapture = true;
		}
		UndoRedoBunch undoRedoBunch = new UndoRedoBunch();
		undoRedoBunch.AddUndoRedoCommand(new UndoRedoRemove(CurrentCanvas.DataModel.ActiveLayer, list2));
		undoRedoBunch.AddUndoRedoCommand(new UndoRedoAdd(CurrentCanvas.DataModel.ActiveLayer, list3.OfType<IDrawObject>().ToList()));
		CurrentCanvas.DataModel.UndoRedoBuffer.AddCommand(undoRedoBunch);
		method_2();
	}

	private List<IDrawObject> method_1(List<IDrawObject> list_0, List<JoinTool> list_1)
	{
		if (list_0 != null && list_0.Count != 0)
		{
			if (list_1 != null && list_1.Count != 0)
			{
				List<IDrawObject> list = new List<IDrawObject>();
				for (int i = 0; i < list_1.Count; i++)
				{
					JoinTool joinTool = list_1[i];
					if (joinTool == null)
					{
						continue;
					}
					List<IDrawObject> drawingObjects = joinTool.JointToolParameter.DrawingObjects;
					if (drawingObjects == null || drawingObjects.Count == 0)
					{
						continue;
					}
					for (int j = 0; j < drawingObjects.Count; j++)
					{
						IDrawObject idrawObject_0 = drawingObjects[j];
						if (idrawObject_0 != null)
						{
							IDrawObject drawObject = list_0.FirstOrDefault((IDrawObject drawObject2) => drawObject2.Id == idrawObject_0.Id);
							if (drawObject != null)
							{
								list.Add(drawObject);
							}
						}
					}
				}
				return list;
			}
			return null;
		}
		return null;
	}

	private void method_2()
	{
		IEnumerable<IDrawObject> enumerable = CurrentCanvas.DataModel.DrawingObjects.Where((IDrawObject idrawObject_0) => idrawObject_0.IsSelected);
		foreach (IDrawObject item in enumerable)
		{
			item.IsSelected = false;
		}
	}

	[CompilerGenerated]
	private static IDrawObject smethod_0(JoinTool joinTool_0)
	{
		return joinTool_0;
	}

	[CompilerGenerated]
	private static bool smethod_1(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsSelected;
	}
}
