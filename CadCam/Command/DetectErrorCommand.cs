using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
#if WINDOWS
using System.Windows;
#else
using Avalonia;
#endif
using SteelsCAM.CadCam.Directx2D;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class DetectErrorCommand : ErrorBaseCommand
{
	[CompilerGenerated]
	private sealed class Class993
	{
		public List<IDrawObject> list_0;

		public DetectErrorResult detectErrorResult_0;

		public DetectErrorCommand detectErrorCommand_0;

		public void method_0()
		{
			Avalonia.Controls.Window parentWindow = detectErrorCommand_0.GetParentWindow();
			if (detectErrorResult_0.IsPassed)
			{
				detectErrorCommand_0.CurrentCanvas.DataModel.DeselectedAllShapes();
				DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("SHAPE_IS_CLOSED"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
				return;
			}
			if (!detectErrorResult_0.ErrorTools.HasErrorTools())
			{
				if (!detectErrorResult_0.IsCloseShapeTestPassed)
				{
					detectErrorCommand_0.CurrentCanvas.DataModel.DeselectedAllShapes();
					DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("CLOSE_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				}
				else if (!detectErrorResult_0.IsCamShapeTestPassed)
				{
					detectErrorCommand_0.CurrentCanvas.DataModel.DeselectedAllShapes();
					DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				}
				return;
			}
			for (int i = 0; i < list_0.Count; i++)
			{
				IDrawObject drawObject = list_0[i];
				if (drawObject.ObjectType != CommonEnums.eShape.Curve)
				{
					continue;
				}
				if (drawObject.ShapeParam.OriginalDrawing != null)
				{
					list_0[i] = drawObject.ShapeParam.OriginalDrawing;
					continue;
				}
				CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
				if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
				{
					curveParameter.ChangeParameterOrder();
				}
				IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
				drawObject.ShapeParam.OriginalDrawing = drawObject2;
				list_0[i] = drawObject2;
			}
			detectErrorCommand_0.CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
			detectErrorCommand_0.DeleteSelectedObjects();
			foreach (IDrawObject item in list_0)
			{
				item.IsSelected = false;
			}
			detectErrorCommand_0.CurrentCanvas.DataModel.AddObjects(detectErrorCommand_0.CurrentCanvas.DataModel.ActiveLayer, list_0);
			List<IDrawObject> list = new List<IDrawObject>();
			list.AddRange(detectErrorResult_0.ErrorTools.IntersectionErrorTools.Cast<IDrawObject>());
			list.AddRange(detectErrorResult_0.ErrorTools.OverlapErrorTools.Cast<IDrawObject>());
			list.AddRange(detectErrorResult_0.ErrorTools.ConnectionErrorTools.Cast<IDrawObject>());
			list.AddRange(detectErrorResult_0.ErrorTools.MultipleParentErrorTools.Cast<IDrawObject>());
			detectErrorCommand_0.AddErrorToolsToCanvas(list);
			detectErrorCommand_0.CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			DialogHelper.ShowMessage(parentWindow, detectErrorCommand_0.string_5, detectErrorCommand_0.string_4, MessageBoxButtons.Ok, MessageBoxIcon.Information);
		}
	}

	[CompilerGenerated]
	private sealed class Class994
	{
		private sealed class Class995
		{
			public Class994 class994_0;

			public IDrawObject idrawObject_0;

			public bool method_0(IDrawObject idrawObject_1)
			{
				return idrawObject_1 == idrawObject_0;
			}
		}

		public List<IDrawObject> list_0;

		public bool method_0(IDrawObject idrawObject_0)
		{
			return list_0.Exists((IDrawObject drawObject) => drawObject == idrawObject_0);
		}
	}

	private string string_4 = CommonFunction.GetUIMessage("DETECT_ERROR");

	private string string_5 = CommonFunction.GetUIMessage("ERRORS_ARE_HILIGHTED_PLEASE_CORRECT_ERRORS");

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_4;

	[CompilerGenerated]
	private static Func<IDrawObject, bool> func_5;

	public DetectErrorCommand(double double_2, IBusyIndicator ibusyIndicator_0)
	{
		_Tolerance = double_2;
		_BusyIndicator = ibusyIndicator_0;
	}

	public override void Execute()
	{
		if (CanExecute())
		{
			method_39();
		}
	}

	private void method_39()
	{
		_BusyIndicator.IsBusy = true;
		ErrorDisplayTaskContext.ReportProgress(0.0, null, null);
		ErrorDisplayTaskContext.StartNestingTask(() =>
		{
			method_40();
			CurrentCanvas.Dispatcher.EnsureUIThread(() =>
			{
				_BusyIndicator.IsBusy = false;
				CurrentCanvas.DoInvalidate();
				CurrentCanvas.SetCommand(new SelectCommand());
			});
		});
	}

	private void method_40()
	{
		method_41();
		List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
		List<IDrawObject> validDrawingObjectsToErrorCheck = GetValidDrawingObjectsToErrorCheck(list);
		list.Clear();
		List<IDrawObject> list2 = ExplodeDrawingObjects(validDrawingObjectsToErrorCheck);
		validDrawingObjectsToErrorCheck.Clear();
		List<IDrawObject> list_0 = ConvertArcsToCurves(list2);
		list2.Clear();
		DetectErrorResult detectErrorResult_0 = GetErrorTools(_OverlappingTolerance, list_0);
		CurrentCanvas.Dispatcher.EnsureUIThread(() =>
		{
			Avalonia.Controls.Window parentWindow = GetParentWindow();
			if (detectErrorResult_0.IsPassed)
			{
				CurrentCanvas.DataModel.DeselectedAllShapes();
				DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("SHAPE_IS_CLOSED"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			}
			else if (!detectErrorResult_0.ErrorTools.HasErrorTools())
			{
				if (!detectErrorResult_0.IsCloseShapeTestPassed)
				{
					CurrentCanvas.DataModel.DeselectedAllShapes();
					DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("CLOSE_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				}
				else if (!detectErrorResult_0.IsCamShapeTestPassed)
				{
					CurrentCanvas.DataModel.DeselectedAllShapes();
					DialogHelper.ShowMessage(parentWindow, CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
				}
			}
			else
			{
				for (int i = 0; i < list_0.Count; i++)
				{
					IDrawObject drawObject = list_0[i];
					if (drawObject.ObjectType == CommonEnums.eShape.Curve)
					{
						if (drawObject.ShapeParam.OriginalDrawing != null)
						{
							list_0[i] = drawObject.ShapeParam.OriginalDrawing;
						}
						else
						{
							CurveParameter curveParameter = (CurveParameter)drawObject.ShapeParam;
							if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
							{
								curveParameter.ChangeParameterOrder();
							}
							IDrawObject drawObject2 = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
							drawObject.ShapeParam.OriginalDrawing = drawObject2;
							list_0[i] = drawObject2;
						}
					}
				}
				CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
				DeleteSelectedObjects();
				foreach (IDrawObject item in list_0)
				{
					item.IsSelected = false;
				}
				CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list_0);
				List<IDrawObject> list3 = new List<IDrawObject>();
				list3.AddRange(detectErrorResult_0.ErrorTools.IntersectionErrorTools.Cast<IDrawObject>());
				list3.AddRange(detectErrorResult_0.ErrorTools.OverlapErrorTools.Cast<IDrawObject>());
				list3.AddRange(detectErrorResult_0.ErrorTools.ConnectionErrorTools.Cast<IDrawObject>());
				list3.AddRange(detectErrorResult_0.ErrorTools.MultipleParentErrorTools.Cast<IDrawObject>());
				AddErrorToolsToCanvas(list3);
				CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
				DialogHelper.ShowMessage(parentWindow, string_5, string_4, MessageBoxButtons.Ok, MessageBoxIcon.Information);
			}
		});
	}

	private void method_41()
	{
		List<ErrorToolV7> list = CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorToolV7>().ToList();
		if (list.IsNullOrEmpty())
		{
			return;
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		List<IDrawObject> source = CurrentCanvas.DataModel.ActiveDrawingObjects.Where((IDrawObject idrawObject_0) => !idrawObject_0.IsSelected).ToList();
		List<ErrorToolV7> list2 = new List<ErrorToolV7>();
		for (int num = 0; num < list.Count; num++)
		{
			ErrorToolV7 errorToolV = list[num];
			if (errorToolV == null)
			{
				continue;
			}
			List<IDrawObject> list_0 = errorToolV.ErrorParameter.ErrorDrawingObjects;
			if (!list_0.IsNullOrEmpty())
			{
				if (list_0.Any((IDrawObject idrawObject_0) => idrawObject_0.IsSelected))
				{
					list2.Add(errorToolV);
				}
				else if (!source.Any((IDrawObject idrawObject_0) => list_0.Exists((IDrawObject drawObject) => drawObject == idrawObject_0)))
				{
					list2.Add(errorToolV);
				}
			}
		}
		DeleteErrorToolsFromCanvas(list2);
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
	}

	[CompilerGenerated]
	private void method_42()
	{
		method_40();
		CurrentCanvas.Dispatcher.EnsureUIThread(() =>
		{
			_BusyIndicator.IsBusy = false;
			CurrentCanvas.DoInvalidate();
			CurrentCanvas.SetCommand(new SelectCommand());
		});
	}

	[CompilerGenerated]
	private void method_43()
	{
		_BusyIndicator.IsBusy = false;
		CurrentCanvas.DoInvalidate();
		CurrentCanvas.SetCommand(new SelectCommand());
	}

	[CompilerGenerated]
	private static bool smethod_4(IDrawObject idrawObject_0)
	{
		return !idrawObject_0.IsSelected;
	}

	[CompilerGenerated]
	private static bool smethod_5(IDrawObject idrawObject_0)
	{
		return idrawObject_0.IsSelected;
	}
}
