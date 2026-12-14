using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SteelsCAM.CadCam.CAM.Lead;
using SteelsCAM.CadCam.Command;
using SteelsCAM.CadCam.WPFCanvas;
using SteelsCAM.Data;

namespace SteelsCAM.CadCam.ShapeHelpers;

public class ESSIHelper
{
	private static double double_0 = 0.1;

	public static void CreateEssiFileWithRoundControl(string string_0, WPFCamCanvas wpfcamCanvas_0)
	{
		if (wpfcamCanvas_0.ToolPath.Count <= 0 || wpfcamCanvas_0.CurrentSheetReplicateCount == 0)
		{
			return;
		}
		Configuration configuration = Configuration.GetConfiguration();
		StringBuilder stringBuilder = new StringBuilder();
		double_0 = configuration.EssiDistanceTolerance;
		smethod_0(stringBuilder, configuration, wpfcamCanvas_0.CurrentSheetReplicateCount);
		UnitPoint unitPoint = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		UnitPoint unitPoint_ = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		double double_ = 0.0;
		double double_2 = 0.0;
		List<LeadPoint> leadPointsForExport = LeadHelper.GetLeadPointsForExport(wpfcamCanvas_0.ToolPath);
		for (int i = 0; i < leadPointsForExport.Count; i++)
		{
			LeadPoint leadPoint = leadPointsForExport[i];
			if (leadPoint.DrawObjects != null && leadPoint.DrawObjects.Count != 0)
			{
				if (leadPoint.CamShape != null)
				{
					smethod_1(stringBuilder, leadPoint.CamShape.Id);
				}
				if (leadPoint is RemnantLeadPoint)
				{
					RemnantLeadPoint remnantLeadPoint_ = leadPoint as RemnantLeadPoint;
					smethod_2(stringBuilder, remnantLeadPoint_, ref unitPoint_, ref double_, ref double_2);
				}
				else
				{
					smethod_3(stringBuilder, leadPoint, ref unitPoint_, ref double_, ref double_2);
				}
			}
		}
		using Stream stream = new FileStream(string_0, FileMode.Create);
		if (File.Exists(string_0))
		{
			using StreamWriter streamWriter = new StreamWriter(stream);
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.Close();
		}
		stream.Close();
	}

	private static void smethod_0(StringBuilder stringBuilder_0, Configuration configuration_0, int int_0)
	{
		string value = string.Empty;
		string value2 = string.Empty;
		string value3 = string.Empty;
		string empty = string.Empty;
		if (configuration_0.MaterialId > 0)
		{
			MaterialMaster materialMaster = new MaterialMaster();
			value = materialMaster.FetchMaterialNameByMaterialID(configuration_0.MaterialId);
		}
		if (configuration_0.MaterialTypeId > 0)
		{
			MaterialType materialType = new MaterialType();
			value2 = materialType.FetchMaterialTypeNameByMaterialTypeID(configuration_0.MaterialTypeId);
		}
		if (configuration_0.MaterialThicknessId > 0)
		{
			MaterialThickness materialThickness = new MaterialThickness();
			value3 = materialThickness.FetchThicknessByMaterialThicknessID(configuration_0.MaterialThicknessId);
		}
		empty = configuration_0.CuttingOffset.ToString();
		stringBuilder_0.AppendLine("3");
		stringBuilder_0.AppendLine(ProductIdentity.Name + " V" + ProductIdentity.Version);
		stringBuilder_0.AppendFormat("Sheet {0}X{1}", configuration_0.SheetWidth, configuration_0.SheetHeight);
		stringBuilder_0.AppendLine();
		stringBuilder_0.AppendLine(value);
		stringBuilder_0.AppendLine(value2);
		stringBuilder_0.AppendLine(value3);
		stringBuilder_0.AppendLine(empty);
		if (int_0 > 1)
		{
			stringBuilder_0.AppendLine("Repeat by " + int_0 + " times");
		}
		stringBuilder_0.AppendLine("4");
	}

	private static void smethod_1(StringBuilder stringBuilder_0, string string_0)
	{
		stringBuilder_0.AppendLine("3");
		stringBuilder_0.AppendLine(string_0);
		stringBuilder_0.AppendLine("4");
	}

	private static void smethod_2(StringBuilder stringBuilder_0, RemnantLeadPoint remnantLeadPoint_0, ref UnitPoint unitPoint_0, ref double double_1, ref double double_2)
	{
		RemnantTool remnantTool = (RemnantTool)remnantLeadPoint_0.DrawObjects.First();
		stringBuilder_0.AppendLine("5");
		unitPoint_0 = new UnitPoint(double_1, double_2);
		stringBuilder_0.AppendLine(smethod_10(remnantLeadPoint_0.LeadInPoint, ref unitPoint_0, ref double_1, ref double_2));
		stringBuilder_0.AppendLine("6");
		stringBuilder_0.AppendLine("7");
		UnitPoint[] polylinePoints = remnantTool.GetPolylinePoints(isAllPoints: true);
		for (int i = 0; i < polylinePoints.Length; i++)
		{
			if (!smethod_12(polylinePoints[i], unitPoint_0))
			{
				stringBuilder_0.AppendLine(smethod_10(polylinePoints[i], ref unitPoint_0, ref double_1, ref double_2));
			}
		}
		if (!smethod_12(remnantLeadPoint_0.LeadOutPoint, unitPoint_0))
		{
			stringBuilder_0.AppendLine(smethod_10(remnantLeadPoint_0.LeadOutPoint, ref unitPoint_0, ref double_1, ref double_2));
		}
		stringBuilder_0.AppendLine("8");
	}

	private static void smethod_3(StringBuilder stringBuilder_0, LeadPoint leadPoint_0, ref UnitPoint unitPoint_0, ref double double_1, ref double double_2)
	{
		smethod_4(stringBuilder_0, leadPoint_0, ref unitPoint_0, ref double_1, ref double_2);
		if (leadPoint_0.OperationMode == CommonEnums.eOperationMode.Marking)
		{
			stringBuilder_0.AppendLine("9");
		}
		else
		{
			stringBuilder_0.AppendLine("7");
		}
		smethod_6(stringBuilder_0, leadPoint_0, ref unitPoint_0, ref double_1, ref double_2);
		smethod_8(stringBuilder_0, leadPoint_0, ref unitPoint_0, ref double_1, ref double_2);
		if (leadPoint_0.OperationMode == CommonEnums.eOperationMode.Marking)
		{
			stringBuilder_0.AppendLine("10");
			return;
		}
		smethod_7(stringBuilder_0, leadPoint_0, ref unitPoint_0, ref double_1, ref double_2);
		stringBuilder_0.AppendLine("8");
	}

	private static void smethod_4(StringBuilder stringBuilder_0, LeadPoint leadPoint_0, ref UnitPoint unitPoint_0, ref double double_1, ref double double_2)
	{
		stringBuilder_0.AppendLine("5");
		unitPoint_0 = new UnitPoint(double_1, double_2);
		if (!smethod_12(leadPoint_0.LeadInPoint, unitPoint_0))
		{
			stringBuilder_0.AppendLine(smethod_10(leadPoint_0.LeadInPoint, ref unitPoint_0, ref double_1, ref double_2));
		}
		stringBuilder_0.AppendLine("6");
	}

	private static void smethod_5(StringBuilder stringBuilder_0, LeadPoint leadPoint_0, ref UnitPoint unitPoint_0, ref double double_1, ref double double_2)
	{
		stringBuilder_0.AppendLine("5");
		smethod_7(stringBuilder_0, leadPoint_0, ref unitPoint_0, ref double_1, ref double_2);
		stringBuilder_0.AppendLine("6");
	}

	private static void smethod_6(StringBuilder stringBuilder_0, LeadPoint leadPoint_0, ref UnitPoint unitPoint_0, ref double double_1, ref double double_2)
	{
		if (leadPoint_0.OperationMode == CommonEnums.eOperationMode.OpenShape || leadPoint_0.OperationMode == CommonEnums.eOperationMode.Marking)
		{
			return;
		}
		UnitPoint unitPoint_1 = (leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape);
		if (leadPoint_0.CuttingDirection == CommonEnums.eRotationDirection.CCW)
		{
			if (leadPoint_0.IsLeadInAsArcSelected && leadPoint_0.OperationMode != CommonEnums.eOperationMode.Marking)
			{
				UnitPoint unitPoint_2 = new UnitPoint
				{
					X = unitPoint_0.XWhole,
					Y = unitPoint_0.YWhole
				};
				stringBuilder_0.AppendLine(smethod_10(unitPoint_1, ref unitPoint_0, ref double_1, ref double_2) + smethod_9(leadPoint_0.LeadInArcCenterPoint, ref unitPoint_2) + "+");
				return;
			}
			if (!smethod_12(leadPoint_0.LeadInPoint, unitPoint_0))
			{
				stringBuilder_0.AppendLine(smethod_10(leadPoint_0.LeadInPoint, ref unitPoint_0, ref double_1, ref double_2));
			}
			if (!smethod_12(leadPoint_0.LiloPointOnShape, unitPoint_0))
			{
				stringBuilder_0.AppendLine(smethod_10(leadPoint_0.LiloPointOnShape, ref unitPoint_0, ref double_1, ref double_2));
			}
		}
		else if (leadPoint_0.IsLeadInAsArcSelected && leadPoint_0.OperationMode != CommonEnums.eOperationMode.Marking)
		{
			UnitPoint unitPoint_3 = new UnitPoint
			{
				X = unitPoint_0.XWhole,
				Y = unitPoint_0.YWhole
			};
			stringBuilder_0.AppendLine(smethod_10(unitPoint_1, ref unitPoint_0, ref double_1, ref double_2) + smethod_9(leadPoint_0.LeadInArcCenterPoint, ref unitPoint_3) + "+");
		}
		else
		{
			if (!smethod_12(leadPoint_0.LeadInPoint, unitPoint_0))
			{
				stringBuilder_0.AppendLine(smethod_10(leadPoint_0.LeadInPoint, ref unitPoint_0, ref double_1, ref double_2));
			}
			if (!smethod_12(leadPoint_0.LiloPointOnShape, unitPoint_0))
			{
				stringBuilder_0.AppendLine(smethod_10(leadPoint_0.LiloPointOnShape, ref unitPoint_0, ref double_1, ref double_2));
			}
		}
	}

	private static void smethod_7(StringBuilder stringBuilder_0, LeadPoint leadPoint_0, ref UnitPoint unitPoint_0, ref double double_1, ref double double_2)
	{
		if (leadPoint_0.OperationMode == CommonEnums.eOperationMode.OpenShape || leadPoint_0.OperationMode == CommonEnums.eOperationMode.Marking)
		{
			return;
		}
		UnitPoint unitPoint_1 = (leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LoPointOnShape : leadPoint_0.LiloPointOnShape);
		if (leadPoint_0.CuttingDirection == CommonEnums.eRotationDirection.CCW)
		{
			if (leadPoint_0.IsLeadOutAsArcSelected && leadPoint_0.OperationMode != CommonEnums.eOperationMode.Marking)
			{
				if (leadPoint_0.LeadOutRadius > 0.0 && leadPoint_0.LeadOutLength > 0.0)
				{
					if (!smethod_12(unitPoint_1, unitPoint_0))
					{
						stringBuilder_0.AppendLine(smethod_10(unitPoint_1, ref unitPoint_0, ref double_1, ref double_2));
					}
					UnitPoint unitPoint_2 = new UnitPoint
					{
						X = unitPoint_0.XWhole,
						Y = unitPoint_0.YWhole
					};
					stringBuilder_0.AppendLine(smethod_10(leadPoint_0.LeadOutPoint, ref unitPoint_0, ref double_1, ref double_2) + smethod_9(leadPoint_0.LeadOutArcCenterPoint, ref unitPoint_2) + "+");
				}
			}
			else if (leadPoint_0.LeadOutLength > 0.0)
			{
				stringBuilder_0.AppendLine(smethod_10(leadPoint_0.LeadOutPoint, ref unitPoint_0, ref double_1, ref double_2));
			}
		}
		else if (leadPoint_0.IsLeadOutAsArcSelected && leadPoint_0.OperationMode != CommonEnums.eOperationMode.Marking)
		{
			if (leadPoint_0.LeadOutRadius > 0.0 && leadPoint_0.LeadOutLength > 0.0)
			{
				if (!smethod_12(unitPoint_1, unitPoint_0))
				{
					stringBuilder_0.AppendLine(smethod_10(unitPoint_1, ref unitPoint_0, ref double_1, ref double_2));
				}
				UnitPoint unitPoint_3 = new UnitPoint
				{
					X = unitPoint_0.XWhole,
					Y = unitPoint_0.YWhole
				};
				stringBuilder_0.AppendLine(smethod_10(leadPoint_0.LeadOutPoint, ref unitPoint_0, ref double_1, ref double_2) + smethod_9(leadPoint_0.LeadOutArcCenterPoint, ref unitPoint_3) + "+");
			}
		}
		else if (leadPoint_0.LeadOutLength > 0.0)
		{
			stringBuilder_0.AppendLine(smethod_10(leadPoint_0.LeadOutPoint, ref unitPoint_0, ref double_1, ref double_2));
		}
	}

	private static void smethod_8(StringBuilder stringBuilder_0, LeadPoint leadPoint_0, ref UnitPoint unitPoint_0, ref double double_1, ref double double_2)
	{
		UnitPoint unitPoint_1 = new UnitPoint
		{
			X = 0.0,
			Y = 0.0
		};
		CloseShapeTool closeShapeTool = CloseShapeTool.CreateCloseShapeFromShapes(leadPoint_0.DrawObjects);
		List<IDrawObject> drawingObjects = ((CloseShapeParameter)closeShapeTool.ShapeParam).DrawingObjects;
		for (int i = 0; i < drawingObjects.Count; i++)
		{
			IDrawObject drawObject = drawingObjects[i];
			switch (drawObject.ObjectType)
			{
			case CommonEnums.eShape.Curve:
			{
				CurveTool curveTool = (CurveTool)drawObject;
				if (!smethod_12(curveTool.CurveParam.StartPoint, unitPoint_0))
				{
					stringBuilder_0.AppendLine(smethod_10(curveTool.CurveParam.StartPoint, ref unitPoint_0, ref double_1, ref double_2));
				}
				UnitPoint unitPoint_4 = new UnitPoint
				{
					X = unitPoint_0.XWhole,
					Y = unitPoint_0.YWhole
				};
				stringBuilder_0.AppendLine(smethod_10(curveTool.CurveParam.EndPoint, ref unitPoint_0, ref double_1, ref double_2) + smethod_9(curveTool.CurveParam.CenterPoint, ref unitPoint_4) + ((curveTool.CurveParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+"));
				continue;
			}
			case CommonEnums.eShape.Circle:
			{
				CircleTool circleTool = (CircleTool)drawObject;
				UnitPoint unitPoint_3 = (leadPoint_0.IsLiloPointOnShapeDifferent ? leadPoint_0.LiPointOnShape : leadPoint_0.LiloPointOnShape);
				if (!smethod_12(unitPoint_3, unitPoint_0))
				{
					stringBuilder_0.AppendLine(smethod_10(unitPoint_3, ref unitPoint_0, ref double_1, ref double_2));
				}
				UnitPoint unitPoint = new UnitPoint
				{
					X = unitPoint_0.XWhole,
					Y = unitPoint_0.YWhole
				};
				stringBuilder_0.AppendLine(smethod_9(unitPoint_1, ref unitPoint_1) + smethod_9(circleTool.CircleParam.CenterPoint, ref unitPoint_0) + ((leadPoint_0.CuttingDirection == CommonEnums.eRotationDirection.CW) ? "-" : "+"));
				unitPoint_0 = unitPoint;
				continue;
			}
			case CommonEnums.eShape.Arc:
			{
				ArcTool arcTool = (ArcTool)drawObject;
				if (!smethod_12(arcTool.ArcParam.StartPoint, unitPoint_0))
				{
					stringBuilder_0.AppendLine(smethod_10(arcTool.ArcParam.StartPoint, ref unitPoint_0, ref double_1, ref double_2));
				}
				UnitPoint unitPoint_2 = new UnitPoint
				{
					X = unitPoint_0.XWhole,
					Y = unitPoint_0.YWhole
				};
				stringBuilder_0.AppendLine(smethod_10(arcTool.ArcParam.EndPoint, ref unitPoint_0, ref double_1, ref double_2) + smethod_9(arcTool.ArcParam.CenterPoint, ref unitPoint_2) + ((arcTool.ArcParam.Direction == CommonEnums.eArc3PDirection.kCW) ? "-" : "+"));
				continue;
			}
			}
			UnitPoint[] polylinePoints = drawObject.GetPolylinePoints(isAllPoints: true);
			if (drawObject is LineTool)
			{
				LineTool lineTool = drawObject as LineTool;
				while (i < drawingObjects.Count - 1 && drawingObjects[i + 1] is LineTool lineTool2 && lineTool2.Angle == lineTool.Angle)
				{
					drawingObjects.RemoveAt(i + 1);
				}
			}
			for (int j = 0; j < polylinePoints.Length - 1; j++)
			{
				if (!smethod_12(polylinePoints[j], unitPoint_0))
				{
					stringBuilder_0.AppendLine(smethod_10(polylinePoints[j], ref unitPoint_0, ref double_1, ref double_2));
				}
			}
			if (i == drawingObjects.Count - 1 && !smethod_12(polylinePoints[polylinePoints.Length - 1], unitPoint_0))
			{
				stringBuilder_0.AppendLine(smethod_10(polylinePoints[polylinePoints.Length - 1], ref unitPoint_0, ref double_1, ref double_2));
			}
		}
	}

	private static string smethod_9(UnitPoint unitPoint_0, ref UnitPoint unitPoint_1)
	{
		UnitPoint unitPoint = unitPoint_0 - unitPoint_1;
		unitPoint_1 = unitPoint_0;
		double x = unitPoint.X;
		double y = unitPoint.Y;
		double num = x * 10.0;
		double num2 = y * 10.0;
		string text = smethod_11(num);
		string text2 = smethod_11(num2);
		return ((num >= 0.0) ? ("+" + text) : text) + ((num2 >= 0.0) ? ("+" + text2) : text2);
	}

	private static string smethod_10(UnitPoint unitPoint_0, ref UnitPoint unitPoint_1, ref double double_1, ref double double_2)
	{
		UnitPoint unitPoint = unitPoint_0 - unitPoint_1;
		unitPoint_1 = unitPoint_0;
		double x = unitPoint.X;
		double y = unitPoint.Y;
		double num = x * 10.0;
		double num2 = y * 10.0;
		double_1 += x;
		double_2 += y;
		string text = smethod_11(num);
		string text2 = smethod_11(num2);
		return ((num >= 0.0) ? ("+" + text) : text) + ((num2 >= 0.0) ? ("+" + text2) : text2);
	}

	private static string smethod_11(double double_1)
	{
		return Math.Floor(double_1).ToString();
	}

	private static bool smethod_12(UnitPoint unitPoint_0, UnitPoint unitPoint_1)
	{
		return unitPoint_0.EqualsInPrecision(unitPoint_1, double_0);
	}
}
