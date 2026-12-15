using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SteelsCAM.CadCam.ShapeHelpers;
using SteelsCAM.CadCam.WPFCanvas;
using MessageBoxButtons = SteelsCAM.CadCam.CommonEnums.MessageBoxButtons;
using MessageBoxIcon = SteelsCAM.CadCam.CommonEnums.MessageBoxIcon;

namespace SteelsCAM.CadCam.Command;

public class ExtendBevelCommand : BaseCommand
{
	private string string_0 = string.Empty;

	[CompilerGenerated]
	private CAMShapeTool camshapeTool_0;

	[CompilerGenerated]
	private CloseShapeTool closeShapeTool_0;

	[CompilerGenerated]
	private ExtendBevelObjectDetail extendBevelObjectDetail_0;

	[CompilerGenerated]
	private ExtendBevelObjectDetail extendBevelObjectDetail_1;

	private CAMShapeTool CamShape
	{
		[CompilerGenerated]
		get
		{
			return camshapeTool_0;
		}
		[CompilerGenerated]
		set
		{
			camshapeTool_0 = value;
		}
	}

	private CloseShapeTool CloseShape
	{
		[CompilerGenerated]
		get
		{
			return closeShapeTool_0;
		}
		[CompilerGenerated]
		set
		{
			closeShapeTool_0 = value;
		}
	}

	private ExtendBevelObjectDetail FirstObject
	{
		[CompilerGenerated]
		get
		{
			return extendBevelObjectDetail_0;
		}
		[CompilerGenerated]
		set
		{
			extendBevelObjectDetail_0 = value;
		}
	}

	private ExtendBevelObjectDetail SecondObject
	{
		[CompilerGenerated]
		get
		{
			return extendBevelObjectDetail_1;
		}
		[CompilerGenerated]
		set
		{
			extendBevelObjectDetail_1 = value;
		}
	}

	public ExtendBevelCommand()
	{
		CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
	}

	public override void Execute(UnitPoint mousePoint, CommandEnums.CommandSenderType commandSenderType)
	{
		ShowCommandStatus(CurrentCommandStatusExtended);
	}

	public override void Execute(UnitPoint mousePoint, List<IDrawObject> hitList, CommandEnums.CommandSenderType commandSenderType)
	{
		if (commandSenderType != CommandEnums.CommandSenderType.MouseUp || hitList == null || hitList.Count == 0 || !(hitList.First() is CAMShapeTool cAMShapeTool) || !method_1())
		{
			return;
		}
		if (CamShape != null && cAMShapeTool.UniqueID != CamShape.UniqueID)
		{
			Common.ShowMessage(CommonFunction.GetUIMessage("SELECT_BEVEL_OBJECTS_FROM_A_SAME_PART"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
			method_0();
			CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
			return;
		}
		CamShape = cAMShapeTool;
		WPFCamCanvas wpfcamCanvas_ = CurrentCanvas as WPFCamCanvas;
		method_3(wpfcamCanvas_, cAMShapeTool, mousePoint);
		if (!method_2())
		{
			SecondObject = null;
			return;
		}
		ShowCommandStatus(CurrentCommandStatusExtended);
		CurrentCanvas.DoInvalidate();
	}

	public override void ShowCommandStatus()
	{
		string string_ = string.Empty;
		string empty = string.Empty;
		switch (CurrentCommandStatusExtended)
		{
		case CommandEnums.CommandStatusExtended.Step1:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_FIRST_BEVEL_OBJECT");
			break;
		case CommandEnums.CommandStatusExtended.Step2:
			string_ = CurrentCanvas.GetStatusBarMessage("SELECT_SECOND_BEVEL_OBJECT") + " | " + CurrentCanvas.GetStatusBarMessage("PRESS_PLUS_MINUS_TO_MODIFY_OBJECT_LENGTH");
			break;
		case CommandEnums.CommandStatusExtended.Step3:
			string_ = CurrentCanvas.GetStatusBarMessage("PRESS_PLUS_MINUS_TO_MODIFY_OBJECT_LENGTH") + " | " + CurrentCanvas.GetStatusBarMessage("PRESS_CTRL_PLUS_TO_MEET_OBJECTS");
			break;
		}
		CurrentCanvas.SetStatusBarMessage(empty, string_);
	}

	public void IncreaseObjectGradually()
	{
		method_6(bool_3: true);
		CurrentCanvas.DoInvalidate();
	}

	public void DecreaseObjectGradually()
	{
		method_6(bool_3: false);
		CurrentCanvas.DoInvalidate();
	}

	public void IncreaseObjectInstantly()
	{
		if (FirstObject != null && SecondObject != null)
		{
			method_11();
			method_0();
			CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
			CurrentCanvas.DoInvalidate();
		}
	}

	private void method_0()
	{
		CamShape = null;
		FirstObject = null;
		SecondObject = null;
	}

	private bool method_1()
	{
		if (FirstObject != null && SecondObject != null)
		{
			return false;
		}
		return true;
	}

	private bool method_2()
	{
		if (FirstObject != null && SecondObject != null)
		{
			if (FirstObject.Object == SecondObject.Object)
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("SELECT_DIFFERENT_BEVEL_OBJECTS"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
				method_0();
				CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
				return false;
			}
			if (FirstObject.BevelCuttingType != SecondObject.BevelCuttingType)
			{
				Common.ShowMessage(CommonFunction.GetUIMessage("SELECT_BEVEL_OBJECTS_OF_SAME_BEVEL_CUTTING_TYPE"), CommonFunction.GetUIMessage("BEVEL"), MessageBoxButtons.Ok, MessageBoxIcon.Warning);
				method_0();
				CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step1;
				return false;
			}
		}
		return true;
	}

	private void method_3(WPFCamCanvas wpfcamCanvas_0, CAMShapeTool camshapeTool_1, UnitPoint unitPoint_1)
	{
		if ((camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape != null && method_4(wpfcamCanvas_0, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.TopBevelCloseShape, unitPoint_1, BevelCuttingType.Top)) || (camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape != null && method_4(wpfcamCanvas_0, camshapeTool_1.CAMShapeParam.ClosedShapeOuterLayer.BottomBevelCloseShape, unitPoint_1, BevelCuttingType.Bottom)))
		{
			return;
		}
		foreach (CloseShapeTool closedShapeInnerObject in camshapeTool_1.CAMShapeParam.ClosedShapeInnerObjects)
		{
			if ((closedShapeInnerObject.TopBevelCloseShape != null && method_4(wpfcamCanvas_0, closedShapeInnerObject.TopBevelCloseShape, unitPoint_1, BevelCuttingType.Top)) || (closedShapeInnerObject.BottomBevelCloseShape != null && method_4(wpfcamCanvas_0, closedShapeInnerObject.BottomBevelCloseShape, unitPoint_1, BevelCuttingType.Bottom)))
			{
				break;
			}
		}
	}

	private bool method_4(WPFCamCanvas wpfcamCanvas_0, CloseShapeTool closeShapeTool_1, UnitPoint unitPoint_1, BevelCuttingType bevelCuttingType_0)
	{
		UnitPoint unitPoint_2 = UnitPoint.Empty;
		UnitPoint unitPoint_3 = UnitPoint.Empty;
		bool bool_ = false;
		foreach (IDrawObject drawingObject in closeShapeTool_1.CloseShapeParam.DrawingObjects)
		{
			if (drawingObject.ObjectType != CommonEnums.eShape.Circle && drawingObject.PointInObject(wpfcamCanvas_0, unitPoint_1))
			{
				method_5(drawingObject, unitPoint_1, ref unitPoint_2, ref unitPoint_3, ref bool_);
				if (FirstObject == null)
				{
					FirstObject = new ExtendBevelObjectDetail
					{
						BevelCuttingType = bevelCuttingType_0,
						FixedPoint = unitPoint_2,
						MovingPoint = unitPoint_3,
						Object = drawingObject,
						IsMovingPointStartPoint = bool_
					};
					CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step2;
					return true;
				}
				if (SecondObject == null)
				{
					SecondObject = new ExtendBevelObjectDetail
					{
						BevelCuttingType = bevelCuttingType_0,
						FixedPoint = unitPoint_2,
						MovingPoint = unitPoint_3,
						Object = drawingObject,
						IsMovingPointStartPoint = bool_
					};
					CurrentCommandStatusExtended = CommandEnums.CommandStatusExtended.Step3;
					return true;
				}
			}
		}
		return false;
	}

	private void method_5(IDrawObject idrawObject_0, UnitPoint unitPoint_1, ref UnitPoint unitPoint_2, ref UnitPoint unitPoint_3, ref bool bool_3)
	{
		switch (idrawObject_0.ObjectType)
		{
		case CommonEnums.eShape.Curve:
		{
			CurveTool curveTool = idrawObject_0 as CurveTool;
			double num = PointHelper.Distance(curveTool.CurveParam.StartPoint, unitPoint_1);
			double num2 = PointHelper.Distance(curveTool.CurveParam.EndPoint, unitPoint_1);
			if (num < num2)
			{
				unitPoint_2 = curveTool.CurveParam.EndPoint;
				unitPoint_3 = curveTool.CurveParam.StartPoint;
				bool_3 = true;
			}
			else
			{
				unitPoint_2 = curveTool.CurveParam.StartPoint;
				unitPoint_3 = curveTool.CurveParam.EndPoint;
				bool_3 = false;
			}
			break;
		}
		case CommonEnums.eShape.Line:
		{
			LineTool lineTool = idrawObject_0 as LineTool;
			double num = PointHelper.Distance(lineTool.LineParam.StartPoint, unitPoint_1);
			double num2 = PointHelper.Distance(lineTool.LineParam.EndPoint, unitPoint_1);
			if (num < num2)
			{
				unitPoint_2 = lineTool.LineParam.EndPoint;
				unitPoint_3 = lineTool.LineParam.StartPoint;
				bool_3 = true;
			}
			else
			{
				unitPoint_2 = lineTool.LineParam.StartPoint;
				unitPoint_3 = lineTool.LineParam.EndPoint;
				bool_3 = false;
			}
			break;
		}
		case CommonEnums.eShape.Arc:
		{
			ArcTool arcTool = idrawObject_0 as ArcTool;
			double num = PointHelper.Distance(arcTool.ArcParam.StartPoint, unitPoint_1);
			double num2 = PointHelper.Distance(arcTool.ArcParam.EndPoint, unitPoint_1);
			if (num < num2)
			{
				unitPoint_2 = arcTool.ArcParam.EndPoint;
				unitPoint_3 = arcTool.ArcParam.StartPoint;
				bool_3 = true;
			}
			else
			{
				unitPoint_2 = arcTool.ArcParam.StartPoint;
				unitPoint_3 = arcTool.ArcParam.EndPoint;
				bool_3 = false;
			}
			break;
		}
		}
	}

	private bool method_6(bool bool_3)
	{
		bool flag = false;
		bool flag2 = false;
		double double_ = (bool_3 ? CommonConstants.MMScan : (0.0 - CommonConstants.MMScan));
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		flag = method_7(FirstObject, double_);
		flag2 = method_7(SecondObject, double_);
		if (flag)
		{
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		if (!flag)
		{
			return flag2;
		}
		return true;
	}

	private bool method_7(ExtendBevelObjectDetail extendBevelObjectDetail_2, double double_0)
	{
		if (extendBevelObjectDetail_2 == null)
		{
			return false;
		}
		return extendBevelObjectDetail_2.Object.ObjectType switch
		{
			CommonEnums.eShape.Curve => method_10(extendBevelObjectDetail_2, double_0), 
			CommonEnums.eShape.Line => method_8(extendBevelObjectDetail_2, double_0), 
			CommonEnums.eShape.Arc => method_9(extendBevelObjectDetail_2, double_0), 
			_ => false, 
		};
	}

	private bool method_8(ExtendBevelObjectDetail extendBevelObjectDetail_2, double double_0)
	{
		LineTool lineTool = extendBevelObjectDetail_2.Object as LineTool;
		double num = lineTool.LineParam.Length + double_0;
		if (num <= CommonConstants.MMScan)
		{
			return false;
		}
		double double_1 = LineHelper.LineAngle(extendBevelObjectDetail_2.FixedPoint, extendBevelObjectDetail_2.MovingPoint);
		UnitPoint unitPoint = (extendBevelObjectDetail_2.MovingPoint = HitUtil.LineEndpointFloating(extendBevelObjectDetail_2.FixedPoint, ConversionHelper.DegressToRadians(double_1), num, bool_0: false));
		if (extendBevelObjectDetail_2.IsMovingPointStartPoint)
		{
			lineTool.LineParam.StartPoint = unitPoint;
		}
		else
		{
			lineTool.LineParam.EndPoint = unitPoint;
		}
		return true;
	}

	private bool method_9(ExtendBevelObjectDetail extendBevelObjectDetail_2, double double_0)
	{
		ArcTool arcTool = extendBevelObjectDetail_2.Object as ArcTool;
		double arcLenght = ArcHelper.GetArcLenght(arcTool.ArcParam);
		if (arcLenght <= CommonConstants.MMScan)
		{
			return false;
		}
		double arcSweepAngle = ArcHelper.GetArcSweepAngle(arcTool.ArcParam.Radius, Math.Abs(double_0));
		double num = 0.0;
		if (extendBevelObjectDetail_2.IsMovingPointStartPoint)
		{
			num = ((!(double_0 > 0.0)) ? (arcTool.ArcParam.StartAngle + arcSweepAngle) : (arcTool.ArcParam.StartAngle - arcSweepAngle));
			double sweep = arcTool.ArcParam.GetSweep(num, arcTool.ArcParam.EndAngle, arcTool.ArcParam.Direction);
			if (sweep >= 359.0)
			{
				return false;
			}
			arcLenght = Math.PI * 2.0 * arcTool.ArcParam.Radius * sweep / 360.0;
			if (arcLenght <= CommonConstants.MMScan)
			{
				return false;
			}
			UnitPoint unitPoint = CircleHelper.PointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, ConversionHelper.DegressToRadians(num));
			arcTool.ArcParam.StartPoint = unitPoint;
			extendBevelObjectDetail_2.MovingPoint = unitPoint;
		}
		else
		{
			num = ((!(double_0 > 0.0)) ? (arcTool.ArcParam.EndAngle - arcSweepAngle) : (arcTool.ArcParam.EndAngle + arcSweepAngle));
			double sweep2 = arcTool.ArcParam.GetSweep(arcTool.ArcParam.StartAngle, num, arcTool.ArcParam.Direction);
			if (sweep2 >= 359.0)
			{
				return false;
			}
			arcLenght = Math.PI * 2.0 * arcTool.ArcParam.Radius * sweep2 / 360.0;
			if (arcLenght <= CommonConstants.MMScan)
			{
				return false;
			}
			UnitPoint unitPoint2 = CircleHelper.PointOnCircle(arcTool.ArcParam.CenterPoint, arcTool.ArcParam.Radius, ConversionHelper.DegressToRadians(num));
			arcTool.ArcParam.EndPoint = unitPoint2;
			extendBevelObjectDetail_2.MovingPoint = unitPoint2;
		}
		return true;
	}

	private bool method_10(ExtendBevelObjectDetail extendBevelObjectDetail_2, double double_0)
	{
		CurveTool curveTool = extendBevelObjectDetail_2.Object as CurveTool;
		double curveLenght = ArcHelper.GetCurveLenght(curveTool.CurveParam);
		if (curveLenght <= CommonConstants.MMScan)
		{
			return false;
		}
		double arcSweepAngle = ArcHelper.GetArcSweepAngle(curveTool.CurveParam.Radius, Math.Abs(double_0));
		double num = 0.0;
		if (extendBevelObjectDetail_2.IsMovingPointStartPoint)
		{
			UnitPoint startPoint = CircleHelper.PointOnCircle(double_1: ConversionHelper.DegressToRadians((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? ((!(double_0 > 0.0)) ? (curveTool.CurveParam.StartAngle - arcSweepAngle) : (curveTool.CurveParam.StartAngle + arcSweepAngle)) : ((!(double_0 > 0.0)) ? (curveTool.CurveParam.StartAngle - arcSweepAngle) : (curveTool.CurveParam.StartAngle + arcSweepAngle))), unitPoint_0: curveTool.CurveParam.CenterPoint, double_0: curveTool.CurveParam.Radius);
			curveTool.CurveParam.StartPoint = startPoint;
		}
		else
		{
			UnitPoint endPoint = CircleHelper.PointOnCircle(double_1: ConversionHelper.DegressToRadians((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? ((!(double_0 > 0.0)) ? (curveTool.CurveParam.EndAngle + arcSweepAngle) : (curveTool.CurveParam.EndAngle - arcSweepAngle)) : ((!(double_0 > 0.0)) ? (curveTool.CurveParam.EndAngle + arcSweepAngle) : (curveTool.CurveParam.EndAngle - arcSweepAngle))), unitPoint_0: curveTool.CurveParam.CenterPoint, double_0: curveTool.CurveParam.Radius);
			curveTool.CurveParam.EndPoint = endPoint;
		}
		return true;
	}

	private bool method_11()
	{
		bool result = false;
		CurrentCanvas.DataModel.UndoRedoBuffer.StartNewCommandBunch();
		if (FirstObject.Object.ObjectType == CommonEnums.eShape.Line && SecondObject.Object.ObjectType == CommonEnums.eShape.Line)
		{
			result = method_12(FirstObject, SecondObject);
		}
		else if (FirstObject.Object.ObjectType == CommonEnums.eShape.Line && SecondObject.Object.ObjectType == CommonEnums.eShape.Arc)
		{
			result = method_13(FirstObject, SecondObject);
		}
		else if (FirstObject.Object.ObjectType == CommonEnums.eShape.Arc && SecondObject.Object.ObjectType == CommonEnums.eShape.Line)
		{
			result = method_13(SecondObject, FirstObject);
		}
		else if (FirstObject.Object.ObjectType == CommonEnums.eShape.Arc && SecondObject.Object.ObjectType == CommonEnums.eShape.Arc)
		{
			result = method_15(SecondObject, FirstObject);
		}
		CurrentCanvas.DataModel.UndoRedoBuffer.CompleteCommandBunch();
		return result;
	}

	private bool method_12(ExtendBevelObjectDetail extendBevelObjectDetail_2, ExtendBevelObjectDetail extendBevelObjectDetail_3)
	{
		LineTool line = LineTool.GetLine(new LineParameter(extendBevelObjectDetail_2.FixedPoint, extendBevelObjectDetail_2.MovingPoint));
		LineTool line2 = LineTool.GetLine(new LineParameter(extendBevelObjectDetail_3.FixedPoint, extendBevelObjectDetail_3.MovingPoint));
		UnitPoint unitPoint = LineHelper.FindApparentIntersectPoint(line, line2, bool_0: true, bool_1: true);
		if (unitPoint == UnitPoint.Empty)
		{
			return false;
		}
		LineTool lineTool = extendBevelObjectDetail_2.Object as LineTool;
		double num = PointHelper.Distance(unitPoint, lineTool.LineParam.StartPoint);
		double num2 = PointHelper.Distance(unitPoint, lineTool.LineParam.EndPoint);
		if (num < num2)
		{
			lineTool.LineParam.StartPoint = unitPoint;
		}
		else
		{
			lineTool.LineParam.EndPoint = unitPoint;
		}
		LineTool lineTool2 = extendBevelObjectDetail_3.Object as LineTool;
		num = PointHelper.Distance(unitPoint, lineTool2.LineParam.StartPoint);
		num2 = PointHelper.Distance(unitPoint, lineTool2.LineParam.EndPoint);
		if (num < num2)
		{
			lineTool2.LineParam.StartPoint = unitPoint;
		}
		else
		{
			lineTool2.LineParam.EndPoint = unitPoint;
		}
		return true;
	}

	private bool method_13(ExtendBevelObjectDetail extendBevelObjectDetail_2, ExtendBevelObjectDetail extendBevelObjectDetail_3)
	{
		LineTool lineTool = extendBevelObjectDetail_2.Object as LineTool;
		LineTool line = LineTool.GetLine(new LineParameter(extendBevelObjectDetail_2.FixedPoint, extendBevelObjectDetail_2.MovingPoint));
		ArcTool arcTool = extendBevelObjectDetail_3.Object as ArcTool;
		CurveTool curve = CurveTool.GetCurve(arcTool.ArcParam.GetCurveParameter());
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint unitPoint_ = UnitPoint.Empty;
		if (IntersectionHelper.CurveLineIntersection(curve, line, ref empty, ref unitPoint_, bool_0: false) == 0)
		{
			return false;
		}
		double num = PointHelper.Distance(empty, lineTool.LineParam.StartPoint);
		double num2 = PointHelper.Distance(empty, lineTool.LineParam.EndPoint);
		if (num < num2)
		{
			lineTool.LineParam.StartPoint = empty;
		}
		else
		{
			lineTool.LineParam.EndPoint = empty;
		}
		num = PointHelper.Distance(empty, arcTool.ArcParam.StartPoint);
		num2 = PointHelper.Distance(empty, arcTool.ArcParam.EndPoint);
		if (num < num2)
		{
			arcTool.ArcParam.StartPoint = empty;
		}
		else
		{
			arcTool.ArcParam.EndPoint = empty;
		}
		return true;
	}

	[Obsolete]
	private bool method_14(ExtendBevelObjectDetail extendBevelObjectDetail_2, ExtendBevelObjectDetail extendBevelObjectDetail_3)
	{
		ArcTool arcTool = extendBevelObjectDetail_2.Object as ArcTool;
		CurveTool curve = CurveTool.GetCurve(arcTool.ArcParam.GetCurveParameter());
		LineTool lineTool = extendBevelObjectDetail_3.Object as LineTool;
		LineTool line = LineTool.GetLine(new LineParameter(extendBevelObjectDetail_3.FixedPoint, extendBevelObjectDetail_2.MovingPoint));
		UnitPoint empty = UnitPoint.Empty;
		UnitPoint unitPoint_ = UnitPoint.Empty;
		if (IntersectionHelper.CurveLineIntersection(curve, line, ref empty, ref unitPoint_, bool_0: true) == 0)
		{
			return false;
		}
		double num = PointHelper.Distance(empty, arcTool.ArcParam.StartPoint);
		double num2 = PointHelper.Distance(empty, arcTool.ArcParam.EndPoint);
		if (num < num2)
		{
			arcTool.ArcParam.StartPoint = empty;
		}
		else
		{
			arcTool.ArcParam.EndPoint = empty;
		}
		num = PointHelper.Distance(empty, lineTool.LineParam.StartPoint);
		num2 = PointHelper.Distance(empty, lineTool.LineParam.EndPoint);
		if (num < num2)
		{
			lineTool.LineParam.StartPoint = empty;
		}
		else
		{
			lineTool.LineParam.EndPoint = empty;
		}
		return true;
	}

	private bool method_15(ExtendBevelObjectDetail extendBevelObjectDetail_2, ExtendBevelObjectDetail extendBevelObjectDetail_3)
	{
		ArcTool arcTool = extendBevelObjectDetail_2.Object as ArcTool;
		CurveTool curve = CurveTool.GetCurve(arcTool.ArcParam.GetCurveParameter());
		ArcTool arcTool2 = extendBevelObjectDetail_3.Object as ArcTool;
		CurveTool curve2 = CurveTool.GetCurve(arcTool2.ArcParam.GetCurveParameter());
		UnitPoint p = UnitPoint.Empty;
		UnitPoint p2 = UnitPoint.Empty;
		if (IntersectionHelper.CircleCircleIntersection(new CircleParameter(curve.CurveParam.CenterPoint, curve.CurveParam.Radius), new CircleParameter(curve2.CurveParam.CenterPoint, curve2.CurveParam.Radius), ref p, ref p2) == 0)
		{
			return false;
		}
		double num = PointHelper.Distance(p, arcTool.ArcParam.StartPoint);
		double num2 = PointHelper.Distance(p, arcTool.ArcParam.EndPoint);
		if (num < num2)
		{
			arcTool.ArcParam.StartPoint = p;
		}
		else
		{
			arcTool.ArcParam.EndPoint = p;
		}
		num = PointHelper.Distance(p, arcTool2.ArcParam.StartPoint);
		num2 = PointHelper.Distance(p, arcTool2.ArcParam.EndPoint);
		if (num < num2)
		{
			arcTool2.ArcParam.StartPoint = p;
		}
		else
		{
			arcTool2.ArcParam.EndPoint = p;
		}
		return true;
	}

	[Obsolete]
	private void method_16(IDrawObject idrawObject_0, UnitPoint unitPoint_1, bool bool_3)
	{
		if (idrawObject_0.ObjectType == CommonEnums.eShape.Line)
		{
			if (bool_3)
			{
				(idrawObject_0 as LineTool).LineParam.StartPoint = unitPoint_1;
			}
			else
			{
				(idrawObject_0 as LineTool).LineParam.EndPoint = unitPoint_1;
			}
		}
	}
}
