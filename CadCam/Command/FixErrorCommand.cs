using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.Directx2D;
using SteelsCAM.CadCam.ShapeHelpers;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class FixErrorCommand : ErrorBaseCommand
{
	private class Class990
	{
		[CompilerGenerated]
		private bool bool_0;

		[CompilerGenerated]
		private IDrawObject idrawObject_0;

		[CompilerGenerated]
		private IDrawObject idrawObject_1;

		public bool Boolean_0
		{
			[CompilerGenerated]
			get
			{
				return bool_0;
			}
			[CompilerGenerated]
			set
			{
				bool_0 = value;
			}
		}

		public IDrawObject IDrawObject_0
		{
			[CompilerGenerated]
			get
			{
				return idrawObject_0;
			}
			[CompilerGenerated]
			set
			{
				idrawObject_0 = value;
			}
		}

		public IDrawObject IDrawObject_1
		{
			[CompilerGenerated]
			get
			{
				return idrawObject_1;
			}
			[CompilerGenerated]
			set
			{
				idrawObject_1 = value;
			}
		}
	}

	[CompilerGenerated]
	private sealed class Class991
	{
		public FixErrorCommand fixErrorCommand_0;

		public List<IDrawObject> list_0;

		public void method_0(IDrawObject idrawObject_0)
		{
			fixErrorCommand_0.CurrentCanvas.DataModel.DeleteObject(idrawObject_0);
			list_0.Remove(idrawObject_0);
		}
	}

	[CompilerGenerated]
	private sealed class Class992
	{
		public UnitPoint unitPoint_0;

		public double method_0(UnitPoint unitPoint_1)
		{
			return PointHelper.Distance(unitPoint_1, unitPoint_0);
		}

		public double method_1(UnitPoint unitPoint_1)
		{
			return PointHelper.Distance(unitPoint_1, unitPoint_0);
		}

		public double method_2(UnitPoint unitPoint_1)
		{
			return PointHelper.Distance(unitPoint_1, unitPoint_0);
		}
	}

	private string string_4 = CommonFunction.GetUIMessage("FIX_ERROR");

	private string string_5 = CommonFunction.GetUIMessage("ResolvingIntersections");

	private string string_6 = CommonFunction.GetUIMessage("ResolvingOverlapping");

	private string string_7 = CommonFunction.GetUIMessage("ResolvingConnection");

	private Dictionary<IDrawObject, IDrawObject> dictionary_3;

	private Dictionary<ErrorToolV7, object> dictionary_4;

	public FixErrorCommand(double double_2, IBusyIndicator ibusyIndicator_0)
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
				_BusyIndicator.IsBusy = true;
				CurrentCanvas.DoInvalidate();
				CurrentCanvas.SetCommand(new SelectCommand());
			});
		});
	}

	private void method_40()
	{
		List<IDrawObject> list = CurrentCanvas.DataModel.SelectedObjects.ToList();
		List<IDrawObject> validDrawingObjectsToErrorCheck = GetValidDrawingObjectsToErrorCheck(list);
		list.Clear();
		ErrorTools errorTools = method_62(validDrawingObjectsToErrorCheck);
		List<IDrawObject> list2 = ExplodeDrawingObjects(validDrawingObjectsToErrorCheck);
		validDrawingObjectsToErrorCheck.Clear();
		List<IDrawObject> list3 = list2.ToList();
		list2.Clear();
		int num = 0;
		for (int i = 0; i < list3.Count; i++)
		{
			IDrawObject drawObject = list3[i];
			if (drawObject.ObjectType != CommonEnums.eShape.Point && Utils.CalculatePerimeter(drawObject) == 0.0)
			{
				num++;
				list3.RemoveAt(i);
				i--;
			}
		}
		if (!errorTools.HasErrorTools())
		{
			list3 = ConvertArcsToCurves(list3);
			DetectErrorResult errorTools2 = GetErrorTools(_OverlappingTolerance, list3);
			if (errorTools2.IsPassed)
			{
				CurrentCanvas.Dispatcher.EnsureUIThread(() =>
				{
					CurrentCanvas.DataModel.DeselectedAllShapes();
					DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("SHAPE_IS_CLOSED"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
				});
				return;
			}
			errorTools = errorTools2.ErrorTools;
		}
		dictionary_3 = new Dictionary<IDrawObject, IDrawObject>();
		dictionary_4 = new Dictionary<ErrorToolV7, object>();
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		method_42(errorTools.IntersectionErrorTools);
		method_45(list3, errorTools.OverlapErrorTools);
		method_47(_Tolerance, errorTools.ConnectionErrorTools);
		method_41(_Tolerance, list3, errorTools.MultipleParentErrorTools);
		method_54(list3);
		if (errorTools.HasErrorTools())
		{
			method_55(list3);
			method_58();
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CurrentCanvas.Dispatcher.EnsureUIThread(() =>
			{
				DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("ERROR_SIZE_IS_BIGGER_THAN_GIVEN_TOLERANCE") + Environment.NewLine + CommonFunction.GetUIMessage("PLEASE_INCREASE_TOLERANCE_VALUE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			});
			return;
		}
		list3 = ConvertArcsToCurves(list3);
		double toleranceValue = Configuration.GetConfiguration().ToleranceValue;
		List<QuadrantDrawingObject> list4 = QuadrantDrawingObjectHelper.ConvertDrawingObjectsToQuadrantDrawingObjects(CommonEnums.QuadrantWiseOperationType.CreateCloseShape, list3);
		if (list4.IsNullOrEmpty())
		{
			method_55(list3);
			method_58();
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CurrentCanvas.Dispatcher.EnsureUIThread(() =>
			{
				DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			});
			return;
		}
		QuadrantMatrix quadrantMatrix = QuadrantMatrixHelper.DistributeDrawingObjects(toleranceValue, list4);
		if (quadrantMatrix == null)
		{
			method_55(list3);
			method_58();
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CurrentCanvas.Dispatcher.EnsureUIThread(() =>
			{
				DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			});
			return;
		}
		CloseShapeHelperV7 closeShapeHelperV = new CloseShapeHelperV7();
		CloseShapeTestResult closeShapeTestResult = closeShapeHelperV.IsCloseShape(toleranceValue, quadrantMatrix);
		if (!closeShapeTestResult.IsPassed)
		{
			method_55(list3);
			method_58();
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CurrentCanvas.Dispatcher.EnsureUIThread(() =>
			{
				DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			});
			return;
		}
		CAMShapeTool cAMShapeTool = new CAMShapeTool(closeShapeTestResult.CloseShapes, MarkingHelper.GetMarkingShapes(list3.ToList()), OpenShapeHelper.GetOpenShapes(list3.ToList()), null, bool_0: true);
		if (cAMShapeTool != null && cAMShapeTool.CAMShapeParam.ClosedShapeOuterLayer != null)
		{
			method_55(list3);
			method_58();
			dictionary_4 = null;
			dictionary_3 = null;
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CurrentCanvas.Dispatcher.EnsureUIThread(() =>
			{
				DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("SHAPE_IS_CLOSED"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
			});
		}
		else
		{
			method_55(list3);
			CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
			CurrentCanvas.Dispatcher.EnsureUIThread(() =>
			{
				DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
			});
		}
	}

	private void method_41(double double_2, List<IDrawObject> list_0, List<MultipleParentErrorTool> list_1)
	{
		if (list_1.IsNullOrEmpty())
		{
			return;
		}
		int num;
		for (num = 0; num < list_1.Count; num++)
		{
			MultipleParentErrorTool multipleParentErrorTool = list_1[num];
			multipleParentErrorTool.ErrorParameter.ErrorDrawingObjects.ForEach((IDrawObject idrawObject_0) =>
			{
				CurrentCanvas.DataModel.DeleteObject(idrawObject_0);
				list_0.Remove(idrawObject_0);
			});
			list_1.RemoveAt(num);
			DeleteErrorToolFromCanvas(multipleParentErrorTool);
			num--;
		}
	}

	private void method_42(List<IntersectionErrorTool> list_0)
	{
		int num = 0;
		int count = list_0.Count;
		List<ErrorToolV7> list = new List<ErrorToolV7>();
		for (int i = 0; i < list_0.Count; i++)
		{
			IsCancellationRequested(ErrorDisplayTaskContext);
			ErrorDisplayTaskContext.ReportProgress((num + 1) * 100 / count, string_5, string_4);
			IntersectionErrorTool intersectionErrorTool = list_0[i];
			if (method_43(intersectionErrorTool))
			{
				list_0.RemoveAt(i);
				list.Add(intersectionErrorTool);
				method_57(intersectionErrorTool);
				i--;
			}
			else
			{
				method_56(intersectionErrorTool);
			}
			num++;
		}
		DeleteErrorToolsFromCanvas(list);
	}

	private bool method_43(IntersectionErrorTool intersectionErrorTool_0)
	{
		if (!intersectionErrorTool_0.IntersectionErrorParameter.CanResolveIntersection())
		{
			return false;
		}
		IntersectionErrorParameter intersectionErrorParameter = intersectionErrorTool_0.IntersectionErrorParameter;
		IDrawObject drawingObject = intersectionErrorParameter.DrawingObject;
		IDrawObject intersectingDrawingObject = intersectionErrorParameter.IntersectingDrawingObject;
		UnitPoint intersectionPoint = intersectionErrorParameter.IntersectionPoint;
		if (!method_44(drawingObject, intersectingDrawingObject))
		{
			return false;
		}
		Class990 @class = method_51(drawingObject);
		Class990 class2 = method_51(intersectingDrawingObject);
		UpdatePoint(intersectionPoint, @class.IDrawObject_1.ShapeParam, intersectionErrorTool_0.IntersectionErrorParameter.DrawingObjectConnectionStatus);
		UpdatePoint(intersectionPoint, class2.IDrawObject_1.ShapeParam, intersectionErrorTool_0.IntersectionErrorParameter.IntersectingDrawingObjectConnectionStatus);
		method_52(@class);
		method_52(class2);
		return true;
	}

	private bool method_44(IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Circle && idrawObject_1.ObjectType != CommonEnums.eShape.Circle)
		{
			if ((idrawObject_0.ObjectType == CommonEnums.eShape.Ellipse && (idrawObject_0.ShapeParam as EllipseParameter).IsFullEllipse) || (idrawObject_1.ObjectType == CommonEnums.eShape.Ellipse && (idrawObject_1.ShapeParam as EllipseParameter).IsFullEllipse))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private void method_45(List<IDrawObject> list_0, List<OverlapErrorTool> list_1)
	{
		int num = 0;
		int count = list_1.Count;
		List<ErrorToolV7> list = new List<ErrorToolV7>();
		for (int i = 0; i < list_1.Count; i++)
		{
			IsCancellationRequested(ErrorDisplayTaskContext);
			ErrorDisplayTaskContext.ReportProgress((num + 1) * 100 / count, string_6, string_4);
			OverlapErrorTool overlapErrorTool = list_1[i];
			if (method_46(overlapErrorTool, list_0))
			{
				list_1.RemoveAt(i);
				list.Add(overlapErrorTool);
				method_57(overlapErrorTool);
				i--;
			}
			else
			{
				method_56(overlapErrorTool);
			}
			num++;
		}
		DeleteErrorToolsFromCanvas(list);
	}

	private bool method_46(OverlapErrorTool overlapErrorTool_0, List<IDrawObject> list_0)
	{
		if (overlapErrorTool_0.OverlapErrorParameter.IsFullOverlap)
		{
			int num = 0;
			while (true)
			{
				if (num < list_0.Count)
				{
					IDrawObject drawObject = list_0[num];
					if (drawObject != overlapErrorTool_0.OverlapErrorParameter.OverlappingDrawingObject)
					{
						if (drawObject == overlapErrorTool_0.OverlapErrorParameter.OverlappingDrawingObject.ShapeParam.OriginalDrawing)
						{
							break;
						}
						num++;
						continue;
					}
					list_0.RemoveAt(num);
					return true;
				}
				return false;
			}
			list_0.RemoveAt(num);
			return true;
		}
		OverlapErrorParameter overlapErrorParameter = overlapErrorTool_0.OverlapErrorParameter;
		IDrawObject drawingObject = overlapErrorParameter.DrawingObject;
		IDrawObject overlappingDrawingObject = overlapErrorParameter.OverlappingDrawingObject;
		UnitPoint overlappingPoint = overlapErrorParameter.OverlappingPoint;
		Class990 @class = method_51(drawingObject);
		Class990 class2 = method_51(overlappingDrawingObject);
		UpdatePoint(overlappingPoint, @class.IDrawObject_1.ShapeParam);
		UpdatePoint(overlappingPoint, class2.IDrawObject_1.ShapeParam);
		method_52(@class);
		method_52(class2);
		return true;
	}

	private void method_47(double double_2, List<ConnectionErrorTool> list_0)
	{
		int num = 0;
		int count = list_0.Count;
		List<ErrorToolV7> list = new List<ErrorToolV7>();
		for (int i = 0; i < list_0.Count; i++)
		{
			IsCancellationRequested(ErrorDisplayTaskContext);
			ErrorDisplayTaskContext.ReportProgress((num + 1) * 100 / count, string_7, string_4);
			ConnectionErrorTool connectionErrorTool = list_0[i];
			if (method_49(double_2, connectionErrorTool))
			{
				list.Add(connectionErrorTool);
				list_0.RemoveAt(i);
				i--;
				num++;
				continue;
			}
			bool flag = false;
			for (int j = i + 1; j < list_0.Count; j++)
			{
				ConnectionErrorTool connectionErrorTool2 = list_0[j];
				if (method_49(double_2, connectionErrorTool2))
				{
					list.Add(connectionErrorTool2);
					list_0.RemoveAt(j);
					j--;
				}
				else if (flag = method_50(double_2, connectionErrorTool, connectionErrorTool2))
				{
					list.Add(connectionErrorTool);
					method_57(connectionErrorTool);
					list.Add(connectionErrorTool2);
					method_57(connectionErrorTool2);
					list_0.RemoveAt(j);
					list_0.RemoveAt(i);
					i--;
					break;
				}
			}
			if (!flag)
			{
				if (flag = method_48(connectionErrorTool))
				{
					list.Add(connectionErrorTool);
					method_57(connectionErrorTool);
					list_0.RemoveAt(i);
					i--;
				}
				else
				{
					method_56(connectionErrorTool);
				}
			}
			num++;
		}
		DeleteErrorToolsFromCanvas(list);
	}

	private bool method_48(ConnectionErrorTool connectionErrorTool_0)
	{
		switch (connectionErrorTool_0.ConnectionErrorParameter.DisConnectedPointType)
		{
		case CommonEnums.DisConnectedPoint.FirstPoint:
			if (connectionErrorTool_0.ConnectionErrorParameter.ConnectionStatus.IsFirstPointConnected)
			{
				return true;
			}
			break;
		case CommonEnums.DisConnectedPoint.LastPoint:
			if (connectionErrorTool_0.ConnectionErrorParameter.ConnectionStatus.IsLastPointConnected)
			{
				return true;
			}
			break;
		}
		UnitPoint targetPoint = connectionErrorTool_0.ConnectionErrorParameter.TargetPoint;
		IDrawObject drawingObject = connectionErrorTool_0.ConnectionErrorParameter.DrawingObject;
		if (drawingObject.ObjectType == CommonEnums.eShape.Line)
		{
			Class990 @class = method_51(drawingObject);
			if (!@class.Boolean_0)
			{
				return false;
			}
			LineParameter lineParameter = @class.IDrawObject_1.ShapeParam as LineParameter;
			if (lineParameter.StartPoint.EqualsInPrecision4(targetPoint))
			{
				return false;
			}
			if (lineParameter.EndPoint.EqualsInPrecision4(targetPoint))
			{
				return false;
			}
			return true;
		}
		if (drawingObject.ObjectType == CommonEnums.eShape.Curve)
		{
			Class990 class2 = method_51(drawingObject);
			if (!class2.Boolean_0)
			{
				return false;
			}
			CurveParameter curveParameter = class2.IDrawObject_1.ShapeParam as CurveParameter;
			if (curveParameter.StartPoint.EqualsInPrecision4(targetPoint))
			{
				return false;
			}
			if (curveParameter.EndPoint.EqualsInPrecision4(targetPoint))
			{
				return false;
			}
			return true;
		}
		if (drawingObject.ObjectType == CommonEnums.eShape.Ellipse)
		{
			Class990 class3 = method_51(drawingObject);
			if (!class3.Boolean_0)
			{
				return false;
			}
			EllipseParameter ellipseParameter = class3.IDrawObject_1.ShapeParam as EllipseParameter;
			if (ellipseParameter.StartPoint.EqualsInPrecision4(targetPoint))
			{
				return false;
			}
			if (ellipseParameter.EndPoint.EqualsInPrecision4(targetPoint))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private bool method_49(double double_2, ConnectionErrorTool connectionErrorTool_0)
	{
		IDrawObject drawingObject = connectionErrorTool_0.ConnectionErrorParameter.DrawingObject;
		if (drawingObject.ObjectType != CommonEnums.eShape.Curve)
		{
			return false;
		}
		Class990 @class = method_51(drawingObject);
		CurveParameter curveParameter = @class.IDrawObject_1.ShapeParam as CurveParameter;
		double num = Math.Abs(curveParameter.SweepAngle) % 360.0;
		if (!num.EqualsInPrecision(360.0, 0.5))
		{
			return false;
		}
		return curveParameter.StartPoint.IsConnected(curveParameter.EndPoint, double_2);
	}

	private bool method_50(double double_2, ConnectionErrorTool connectionErrorTool_0, ConnectionErrorTool connectionErrorTool_1)
	{
		CommonEnums.DisConnectedPoint disConnectedPointType = connectionErrorTool_0.ConnectionErrorParameter.DisConnectedPointType;
		IDrawObject drawingObject = connectionErrorTool_0.ConnectionErrorParameter.DrawingObject;
		CommonEnums.DisConnectedPoint disConnectedPointType2 = connectionErrorTool_1.ConnectionErrorParameter.DisConnectedPointType;
		IDrawObject drawingObject2 = connectionErrorTool_1.ConnectionErrorParameter.DrawingObject;
		if (drawingObject == drawingObject2)
		{
			return false;
		}
		Class990 @class = method_51(drawingObject);
		Class990 class2 = method_51(drawingObject2);
		UnitPoint[] polylinePoints = @class.IDrawObject_1.GetPolylinePoints(isAllPoints: false);
		UnitPoint[] polylinePoints2 = class2.IDrawObject_1.GetPolylinePoints(isAllPoints: false);
		if (disConnectedPointType == CommonEnums.DisConnectedPoint.FirstPoint && disConnectedPointType2 == CommonEnums.DisConnectedPoint.FirstPoint)
		{
			UnitPoint unitPoint_ = polylinePoints.First();
			UnitPoint unitPoint = polylinePoints2.First();
			if (!unitPoint_.IsConnected(unitPoint, double_2))
			{
				return false;
			}
			UnitPoint newPoint = method_53(double_2, unitPoint_, @class.IDrawObject_1, class2.IDrawObject_1);
			if (newPoint.IsEmpty)
			{
				return false;
			}
			UpdatePoint(updateFirstPoint: true, newPoint, @class.IDrawObject_1.ShapeParam);
			UpdatePoint(updateFirstPoint: true, newPoint, class2.IDrawObject_1.ShapeParam);
			method_52(@class);
			method_52(class2);
			return true;
		}
		if (disConnectedPointType == CommonEnums.DisConnectedPoint.FirstPoint && disConnectedPointType2 == CommonEnums.DisConnectedPoint.LastPoint)
		{
			UnitPoint unitPoint_2 = polylinePoints.First();
			UnitPoint unitPoint2 = polylinePoints2.Last();
			if (!unitPoint_2.IsConnected(unitPoint2, double_2))
			{
				return false;
			}
			UnitPoint newPoint2 = method_53(double_2, unitPoint_2, @class.IDrawObject_1, class2.IDrawObject_1);
			if (newPoint2.IsEmpty)
			{
				return false;
			}
			UpdatePoint(updateFirstPoint: true, newPoint2, @class.IDrawObject_1.ShapeParam);
			UpdatePoint(updateFirstPoint: false, newPoint2, class2.IDrawObject_1.ShapeParam);
			method_52(@class);
			method_52(class2);
			return true;
		}
		if (disConnectedPointType == CommonEnums.DisConnectedPoint.LastPoint && disConnectedPointType2 == CommonEnums.DisConnectedPoint.FirstPoint)
		{
			UnitPoint unitPoint_3 = polylinePoints.Last();
			UnitPoint unitPoint3 = polylinePoints2.First();
			if (!unitPoint_3.IsConnected(unitPoint3, double_2))
			{
				return false;
			}
			UnitPoint newPoint3 = method_53(double_2, unitPoint_3, @class.IDrawObject_1, class2.IDrawObject_1);
			if (newPoint3.IsEmpty)
			{
				return false;
			}
			UpdatePoint(updateFirstPoint: false, newPoint3, @class.IDrawObject_1.ShapeParam);
			UpdatePoint(updateFirstPoint: true, newPoint3, class2.IDrawObject_1.ShapeParam);
			method_52(@class);
			method_52(class2);
			return true;
		}
		UnitPoint unitPoint_4 = polylinePoints.Last();
		UnitPoint unitPoint4 = polylinePoints2.Last();
		if (!unitPoint_4.IsConnected(unitPoint4, double_2))
		{
			return false;
		}
		UnitPoint newPoint4 = method_53(double_2, unitPoint_4, @class.IDrawObject_1, class2.IDrawObject_1);
		if (newPoint4.IsEmpty)
		{
			return false;
		}
		UpdatePoint(updateFirstPoint: false, newPoint4, @class.IDrawObject_1.ShapeParam);
		UpdatePoint(updateFirstPoint: false, newPoint4, class2.IDrawObject_1.ShapeParam);
		method_52(@class);
		method_52(class2);
		return true;
	}

	private Class990 method_51(IDrawObject idrawObject_0)
	{
		IDrawObject value = null;
		IDrawObject key = ((idrawObject_0.ShapeParam.OriginalDrawing == null) ? idrawObject_0 : idrawObject_0.ShapeParam.OriginalDrawing);
		if (dictionary_3.TryGetValue(key, out value))
		{
			Class990 @class = new Class990();
			@class.Boolean_0 = true;
			@class.IDrawObject_0 = idrawObject_0;
			@class.IDrawObject_1 = value;
			return @class;
		}
		Class990 class2 = new Class990();
		class2.Boolean_0 = false;
		class2.IDrawObject_0 = idrawObject_0;
		class2.IDrawObject_1 = idrawObject_0.Clone();
		return class2;
	}

	private void method_52(Class990 class990_0)
	{
		if (!class990_0.Boolean_0)
		{
			IDrawObject key = ((class990_0.IDrawObject_0.ShapeParam.OriginalDrawing == null) ? class990_0.IDrawObject_0 : class990_0.IDrawObject_0.ShapeParam.OriginalDrawing);
			dictionary_3.Add(key, class990_0.IDrawObject_1);
		}
	}

	private void UpdatePoint(UnitPoint newPoint, IShapeParameter shapeParameter, ConnectionStatus connectionStatus)
	{
		if (connectionStatus.IsFirstPointConnected && !connectionStatus.IsLastPointConnected)
		{
			UpdatePoint(updateFirstPoint: false, newPoint, shapeParameter);
			connectionStatus.IsLastPointConnected = true;
			return;
		}
		if (!connectionStatus.IsFirstPointConnected && connectionStatus.IsLastPointConnected)
		{
			UpdatePoint(updateFirstPoint: true, newPoint, shapeParameter);
			connectionStatus.IsFirstPointConnected = true;
			return;
		}
		bool flag = false;
		if (shapeParameter is LineParameter)
		{
			LineParameter lineParameter = shapeParameter as LineParameter;
			if (PointHelper.Distance(lineParameter.StartPoint, newPoint) < PointHelper.Distance(lineParameter.EndPoint, newPoint))
			{
				flag = true;
			}
		}
		else if (shapeParameter is CurveParameter)
		{
			CurveParameter curveParameter = shapeParameter as CurveParameter;
			if (PointHelper.Distance(curveParameter.StartPoint, newPoint) < PointHelper.Distance(curveParameter.EndPoint, newPoint))
			{
				flag = true;
			}
		}
		else if (shapeParameter is EllipseParameter)
		{
			EllipseParameter ellipseParameter = shapeParameter as EllipseParameter;
			if (PointHelper.Distance(ellipseParameter.StartPoint, newPoint) < PointHelper.Distance(ellipseParameter.EndPoint, newPoint))
			{
				flag = true;
			}
		}
		if (flag)
		{
			UpdatePoint(updateFirstPoint: true, newPoint, shapeParameter);
			connectionStatus.IsFirstPointConnected = true;
		}
		else
		{
			UpdatePoint(updateFirstPoint: false, newPoint, shapeParameter);
			connectionStatus.IsLastPointConnected = true;
		}
	}

	private void UpdatePoint(UnitPoint newPoint, IShapeParameter shapeParameter)
	{
		if (shapeParameter is LineParameter)
		{
			LineParameter lineParameter = shapeParameter as LineParameter;
			if (PointHelper.Distance(lineParameter.StartPoint, newPoint) < PointHelper.Distance(lineParameter.EndPoint, newPoint))
			{
				lineParameter.StartPoint = newPoint;
			}
			else
			{
				lineParameter.EndPoint = newPoint;
			}
		}
		else if (shapeParameter is CurveParameter)
		{
			CurveParameter curveParameter = shapeParameter as CurveParameter;
			if (PointHelper.Distance(curveParameter.StartPoint, newPoint) < PointHelper.Distance(curveParameter.EndPoint, newPoint))
			{
				curveParameter.StartPoint = newPoint;
			}
			else
			{
				curveParameter.EndPoint = newPoint;
			}
		}
		else if (shapeParameter is EllipseParameter)
		{
			EllipseParameter ellipseParameter = shapeParameter as EllipseParameter;
			if (PointHelper.Distance(ellipseParameter.StartPoint, newPoint) < PointHelper.Distance(ellipseParameter.EndPoint, newPoint))
			{
				ellipseParameter.StartAngleR = LineHelper.LineAngleR(ellipseParameter.CenterPoint, newPoint, 0.0);
			}
			else
			{
				ellipseParameter.EndAngleR = LineHelper.LineAngleR(ellipseParameter.CenterPoint, newPoint, 0.0);
			}
		}
	}

	private void UpdatePoint(bool updateFirstPoint, UnitPoint newPoint, IShapeParameter shapeParameter)
	{
		if (shapeParameter is LineParameter)
		{
			LineParameter lineParameter = shapeParameter as LineParameter;
			if (updateFirstPoint)
			{
				lineParameter.StartPoint = newPoint;
			}
			else
			{
				lineParameter.EndPoint = newPoint;
			}
		}
		else if (shapeParameter is CurveParameter)
		{
			CurveParameter curveParameter = shapeParameter as CurveParameter;
			if (updateFirstPoint)
			{
				curveParameter.StartPoint = newPoint;
			}
			else
			{
				curveParameter.EndPoint = newPoint;
			}
		}
		else if (shapeParameter is EllipseParameter)
		{
			EllipseParameter ellipseParameter = shapeParameter as EllipseParameter;
			if (updateFirstPoint)
			{
				ellipseParameter.StartAngleR = LineHelper.LineAngleR(ellipseParameter.CenterPoint, newPoint, 0.0);
			}
			else
			{
				ellipseParameter.EndAngleR = LineHelper.LineAngleR(ellipseParameter.CenterPoint, newPoint, 0.0);
			}
		}
	}

	private UnitPoint method_53(double double_2, UnitPoint unitPoint_1, IDrawObject idrawObject_0, IDrawObject idrawObject_1)
	{
		if (idrawObject_0.ObjectType != CommonEnums.eShape.Circle && idrawObject_1.ObjectType != CommonEnums.eShape.Circle)
		{
			double double_3 = 0.0;
			double double_4 = 0.0;
			double double_5 = 0.0;
			double double_6 = 0.0;
			if (idrawObject_0 is CurveTool)
			{
				CurveParameter curveParam = (idrawObject_0 as CurveTool).CurveParam;
				if (idrawObject_1 is LineTool)
				{
					LineParameter lineParam = (idrawObject_1 as LineTool).LineParam;
					UnitPoint empty = UnitPoint.Empty;
					UnitPoint empty2 = UnitPoint.Empty;
					if (CircleHelper.FindLineCircleIntersections(curveParam.CenterPoint.XWhole, curveParam.CenterPoint.YWhole, curveParam.Radius, lineParam.StartPoint.XWhole, lineParam.StartPoint.YWhole, lineParam.EndPoint.XWhole, lineParam.EndPoint.YWhole, ref double_3, ref double_4, ref double_5, ref double_6) == 0)
					{
						if (LineHelper.IsFloatingPointInLine(lineParam, curveParam.StartPoint, double_2))
						{
							return curveParam.StartPoint;
						}
						if (LineHelper.IsFloatingPointInLine(lineParam, curveParam.EndPoint, double_2))
						{
							return curveParam.EndPoint;
						}
						return UnitPoint.Empty;
					}
					empty = new UnitPoint(double_3, double_4);
					empty2 = new UnitPoint(double_5, double_6);
					if (PointHelper.Distance(empty, unitPoint_1) < PointHelper.Distance(empty2, unitPoint_1))
					{
						return empty;
					}
					return empty2;
				}
				if (idrawObject_1 is CurveTool)
				{
					CurveParameter curveParam2 = (idrawObject_1 as CurveTool).CurveParam;
					UnitPoint iP = UnitPoint.Empty;
					UnitPoint iP2 = UnitPoint.Empty;
					if (IntersectionHelper.CurveCurveIntersection(curveParam, curveParam2, double_2, ref iP, ref iP2) == 0)
					{
						if (ArcHelper.IsPointOnCurve(curveParam, curveParam2.StartPoint, double_2))
						{
							double angle = curveParam.PointToAngle(curveParam.CenterPoint, curveParam2.StartPoint);
							UnitPoint unitPoint = curveParam.AnglePoint(angle);
							double angle2 = curveParam2.PointToAngle(curveParam2.CenterPoint, unitPoint);
							UnitPoint unitPoint2 = curveParam2.AnglePoint(angle2);
							if (!unitPoint.IsConnected(unitPoint2, 0.001))
							{
								return UnitPoint.Empty;
							}
							return unitPoint;
						}
						if (ArcHelper.IsPointOnCurve(curveParam, curveParam2.EndPoint, double_2))
						{
							double angle3 = curveParam.PointToAngle(curveParam.CenterPoint, curveParam2.EndPoint);
							UnitPoint unitPoint3 = curveParam.AnglePoint(angle3);
							double angle4 = curveParam2.PointToAngle(curveParam2.CenterPoint, unitPoint3);
							UnitPoint unitPoint4 = curveParam2.AnglePoint(angle4);
							if (!unitPoint3.IsConnected(unitPoint4, 0.001))
							{
								return UnitPoint.Empty;
							}
							return unitPoint3;
						}
					}
					if (PointHelper.Distance(iP, unitPoint_1) < PointHelper.Distance(iP2, unitPoint_1))
					{
						return iP;
					}
					return iP2;
				}
				if (idrawObject_1 is EllipseTool)
				{
					List<UnitPoint> intersectionPoint = EllipseHelper.GetIntersectionPoint(idrawObject_1 as EllipseTool, idrawObject_1, bool_0: false, bool_1: false);
					if (intersectionPoint.Count > 0)
					{
						return intersectionPoint.OrderBy((UnitPoint unitPoint5) => PointHelper.Distance(unitPoint5, unitPoint_1)).First();
					}
				}
			}
			else if (idrawObject_0 is LineTool)
			{
				LineParameter lineParam2 = (idrawObject_0 as LineTool).LineParam;
				if (idrawObject_1 is LineTool)
				{
					LineParameter lineParam3 = (idrawObject_1 as LineTool).LineParam;
					UnitPoint unitPoint_2 = UnitPoint.Empty;
					if (!LineHelper.LinesIntersect(lineParam2.StartPoint, lineParam2.EndPoint, lineParam3.StartPoint, lineParam3.EndPoint, ref unitPoint_2, bool_0: true, bool_1: true))
					{
						if (LineHelper.IsFloatingPointInLine(lineParam2, lineParam3.StartPoint, double_2))
						{
							return lineParam2.StartPoint;
						}
						if (LineHelper.IsFloatingPointInLine(lineParam2, lineParam3.EndPoint, double_2))
						{
							return lineParam2.EndPoint;
						}
						return UnitPoint.Empty;
					}
					return unitPoint_2;
				}
				if (idrawObject_1 is CurveTool)
				{
					CurveParameter curveParam3 = (idrawObject_1 as CurveTool).CurveParam;
					UnitPoint empty3 = UnitPoint.Empty;
					UnitPoint empty4 = UnitPoint.Empty;
					if (CircleHelper.FindLineCircleIntersections(curveParam3.CenterPoint.XWhole, curveParam3.CenterPoint.YWhole, curveParam3.Radius, lineParam2.StartPoint.XWhole, lineParam2.StartPoint.YWhole, lineParam2.EndPoint.XWhole, lineParam2.EndPoint.YWhole, ref double_3, ref double_4, ref double_5, ref double_6) == 0)
					{
						if (LineHelper.IsFloatingPointInLine(lineParam2, curveParam3.StartPoint, double_2))
						{
							return curveParam3.StartPoint;
						}
						if (LineHelper.IsFloatingPointInLine(lineParam2, curveParam3.EndPoint, double_2))
						{
							return curveParam3.EndPoint;
						}
						return UnitPoint.Empty;
					}
					empty3 = new UnitPoint(double_3, double_4);
					empty4 = new UnitPoint(double_5, double_6);
					if (PointHelper.Distance(empty3, unitPoint_1) < PointHelper.Distance(empty4, unitPoint_1))
					{
						return empty3;
					}
					return empty4;
				}
				if (idrawObject_1 is EllipseTool)
				{
					List<UnitPoint> intersectionPoint2 = EllipseHelper.GetIntersectionPoint(idrawObject_1 as EllipseTool, idrawObject_1, bool_0: false, bool_1: false);
					if (intersectionPoint2.Count > 0)
					{
						return intersectionPoint2.OrderBy((UnitPoint unitPoint5) => PointHelper.Distance(unitPoint5, unitPoint_1)).First();
					}
				}
			}
			else if (idrawObject_0 is EllipseTool)
			{
				List<UnitPoint> intersectionPoint3 = EllipseHelper.GetIntersectionPoint(idrawObject_0 as EllipseTool, idrawObject_1, bool_0: false, bool_1: false);
				if (intersectionPoint3.Count > 0)
				{
					return intersectionPoint3.OrderBy((UnitPoint unitPoint5) => PointHelper.Distance(unitPoint5, unitPoint_1)).First();
				}
			}
			return UnitPoint.Empty;
		}
		return UnitPoint.Empty;
	}

	private void method_54(List<IDrawObject> list_0)
	{
		for (int i = 0; i < list_0.Count; i++)
		{
			IDrawObject value = null;
			IDrawObject drawObject = list_0[i];
			IDrawObject key = ((drawObject.ShapeParam.OriginalDrawing == null) ? drawObject : drawObject.ShapeParam.OriginalDrawing);
			if (dictionary_3.TryGetValue(key, out value))
			{
				list_0[i] = value;
			}
		}
	}

	private void method_55(List<IDrawObject> list_0)
	{
		if (list_0.IsNullOrEmpty())
		{
			return;
		}
		DeleteSelectedObjects();
		List<IDrawObject> list = new List<IDrawObject>();
		foreach (IDrawObject item in list_0)
		{
			if (item.ObjectType == CommonEnums.eShape.Curve)
			{
				CurveParameter curveParameter = item.ShapeParam as CurveParameter;
				if (curveParameter.Direction == CommonEnums.eArc3PDirection.kCW)
				{
					curveParameter.ChangeParameterOrder();
				}
				IDrawObject drawObject = ShapeFactory.CreateShape(CommonEnums.eShape.Arc, new ArcParameter(curveParameter.CenterPoint, curveParameter.Radius, curveParameter.StartAngle, curveParameter.EndAngle));
				drawObject.IsSelected = false;
				item.ShapeParam.OriginalDrawing = drawObject;
				drawObject.Id = item.Id;
				drawObject.ShapeParam.DAngle = curveParameter.DAngle;
				list.Add(drawObject);
			}
			else
			{
				item.IsSelected = false;
				list.Add(item);
			}
		}
		CurrentCanvas.DataModel.AddObjects(CurrentCanvas.DataModel.ActiveLayer, list);
	}

	private void method_56(ErrorToolV7 errorToolV7_0)
	{
		if (!dictionary_4.ContainsKey(errorToolV7_0))
		{
			dictionary_4.Add(errorToolV7_0, null);
		}
	}

	private void method_57(ErrorToolV7 errorToolV7_0)
	{
		dictionary_4.Remove(errorToolV7_0);
	}

	private void method_58()
	{
		if (dictionary_4.IsNullOrEmpty())
		{
			return;
		}
		List<IDrawObject> list = new List<IDrawObject>();
		List<ErrorToolV7> list2 = new List<ErrorToolV7>();
		foreach (KeyValuePair<ErrorToolV7, object> item in dictionary_4)
		{
			ErrorToolV7 errorToolV = null;
			switch (item.Key.ErrorToolType)
			{
			case ErrorToolType.Intersection:
				errorToolV = method_59(item.Key as IntersectionErrorTool);
				break;
			case ErrorToolType.NotConnectedPoint:
				errorToolV = method_60(item.Key as ConnectionErrorTool);
				break;
			case ErrorToolType.Overlapping:
				errorToolV = method_61(item.Key as OverlapErrorTool);
				break;
			}
			if (errorToolV != null)
			{
				list2.Add(item.Key);
				list.Add(errorToolV);
			}
		}
		DeleteErrorToolsFromCanvas(list2);
		AddErrorToolsToCanvas(list);
	}

	private ErrorToolV7 method_59(IntersectionErrorTool intersectionErrorTool_0)
	{
		Class990 @class = method_51(intersectionErrorTool_0.IntersectionErrorParameter.DrawingObject);
		Class990 class2 = method_51(intersectionErrorTool_0.IntersectionErrorParameter.IntersectingDrawingObject);
		if (!@class.Boolean_0 && !class2.Boolean_0)
		{
			return null;
		}
		IntersectionErrorParameter intersectionErrorParameter = intersectionErrorTool_0.IntersectionErrorParameter;
		IDrawObject idrawObject_ = (@class.Boolean_0 ? @class.IDrawObject_1 : @class.IDrawObject_0);
		IDrawObject idrawObject_2 = (class2.Boolean_0 ? class2.IDrawObject_1 : class2.IDrawObject_0);
		List<IntersectionErrorTool> list = ErrorToolFactory.CreateIntersectionErrorToolsV7(new IntersectionErrorToolData(idrawObject_, idrawObject_2, new List<UnitPoint> { intersectionErrorParameter.IntersectionPoint }));
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		return list.First();
	}

	private ErrorToolV7 method_60(ConnectionErrorTool connectionErrorTool_0)
	{
		Class990 @class = method_51(connectionErrorTool_0.ConnectionErrorParameter.DrawingObject);
		if (!@class.Boolean_0)
		{
			return null;
		}
		ConnectionErrorParameter connectionErrorParameter = connectionErrorTool_0.ConnectionErrorParameter;
		List<ConnectionErrorTool> list = ErrorToolFactory.CreateConnectionErrorToolV7(new ConnectionErrorToolData(connectionErrorParameter.DisConnectedPointType, connectionErrorParameter.TargetPoint, @class.IDrawObject_1, connectionErrorParameter.ConnectionStatus));
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		return list.First();
	}

	private ErrorToolV7 method_61(OverlapErrorTool overlapErrorTool_0)
	{
		Class990 @class = method_51(overlapErrorTool_0.OverlapErrorParameter.DrawingObject);
		Class990 class2 = method_51(overlapErrorTool_0.OverlapErrorParameter.OverlappingDrawingObject);
		if (!@class.Boolean_0 && !class2.Boolean_0)
		{
			return null;
		}
		OverlapErrorParameter overlapErrorParameter = overlapErrorTool_0.OverlapErrorParameter;
		IDrawObject idrawObject_ = (@class.Boolean_0 ? @class.IDrawObject_1 : @class.IDrawObject_0);
		IDrawObject idrawObject_2 = (class2.Boolean_0 ? class2.IDrawObject_1 : class2.IDrawObject_0);
		List<OverlapErrorTool> list = ErrorToolFactory.CreateOverlappingErrorToolV7(new OverlapErrorToolData(overlapErrorParameter.IsFullOverlap, overlapErrorParameter.OverlappingPoint, idrawObject_, idrawObject_2));
		if (list.IsNullOrEmpty())
		{
			return null;
		}
		return list.First();
	}

	private ErrorTools method_62(IEnumerable<IDrawObject> ienumerable_0)
	{
		ErrorTools errorTools = new ErrorTools();
		List<ErrorToolV7> list = CurrentCanvas.DataModel.BackgroundLayer.Objects.OfType<ErrorToolV7>().ToList();
		if (!list.IsNullOrEmpty())
		{
			Dictionary<IDrawObject, object> dictionary = new Dictionary<IDrawObject, object>();
			foreach (IDrawObject item in ienumerable_0)
			{
				dictionary.Add(item, null);
			}
			bool flag = false;
			int num;
			for (num = 0; num < list.Count; num++)
			{
				ErrorToolV7 errorToolV = list[num];
				flag = false;
				foreach (IDrawObject errorDrawingObject in errorToolV.ErrorParameter.ErrorDrawingObjects)
				{
					IDrawObject key = ((errorDrawingObject.ShapeParam.OriginalDrawing == null) ? errorDrawingObject : errorDrawingObject.ShapeParam.OriginalDrawing);
					if (dictionary.ContainsKey(key))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					switch (errorToolV.ErrorToolType)
					{
					case ErrorToolType.Intersection:
						errorTools.IntersectionErrorTools.Add(errorToolV as IntersectionErrorTool);
						break;
					case ErrorToolType.NotConnectedPoint:
						errorTools.ConnectionErrorTools.Add(errorToolV as ConnectionErrorTool);
						break;
					case ErrorToolType.Overlapping:
						errorTools.OverlapErrorTools.Add(errorToolV as OverlapErrorTool);
						break;
					case ErrorToolType.MultipleParent:
						errorTools.MultipleParentErrorTools.Add(errorToolV as MultipleParentErrorTool);
						break;
					}
				}
				list.RemoveAt(num);
				num--;
			}
		}
		return errorTools;
	}

	[CompilerGenerated]
	private void method_63()
	{
		method_40();
		CurrentCanvas.Dispatcher.EnsureUIThread(() =>
		{
			_BusyIndicator.IsBusy = true;
			CurrentCanvas.DoInvalidate();
			CurrentCanvas.SetCommand(new SelectCommand());
		});
	}

	[CompilerGenerated]
	private void method_64()
	{
		_BusyIndicator.IsBusy = true;
		CurrentCanvas.DoInvalidate();
		CurrentCanvas.SetCommand(new SelectCommand());
	}

	[CompilerGenerated]
	private void method_65()
	{
		CurrentCanvas.DataModel.DeselectedAllShapes();
		DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("SHAPE_IS_CLOSED"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}

	[CompilerGenerated]
	private void method_66()
	{
		DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("ERROR_SIZE_IS_BIGGER_THAN_GIVEN_TOLERANCE") + Environment.NewLine + CommonFunction.GetUIMessage("PLEASE_INCREASE_TOLERANCE_VALUE"), CommonFunction.GetUIMessage("ERROR_IN_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}

	[CompilerGenerated]
	private void method_67()
	{
		DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
	}

	[CompilerGenerated]
	private void method_68()
	{
		DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
	}

	[CompilerGenerated]
	private void method_69()
	{
		DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
	}

	[CompilerGenerated]
	private void method_70()
	{
		DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("CAM_SHAPE_CHECK_EEROR"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Error);
	}

	[CompilerGenerated]
	private void method_71()
	{
		DialogHelper.ShowMessage(GetParentWindow(), CommonFunction.GetUIMessage("SHAPE_IS_CLOSED"), CommonFunction.GetUIMessage("CHECK_CLOSED_SHAPE"), MessageBoxButtons.Ok, MessageBoxIcon.Information);
	}
}
